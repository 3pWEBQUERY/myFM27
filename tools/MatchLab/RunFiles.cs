using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace FootballLegacy.MatchLab;

public sealed record Evaluation(Run Run, Report Report, Evidence? Evidence);

public static class RunFiles
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        // Fehlende Zähler in einem unvollständigen Messprotokoll sind keine Nullmessung.
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(info =>
        {
            if (info.Type == typeof(GameHistory) || info.Type == typeof(Run) || info.Type == typeof(Game) || info.Type == typeof(Fixture)
                || info.Type == typeof(Side) || info.Type == typeof(Scenario) || info.Type == typeof(StrengthProbe))
                foreach (var prop in info.Properties)
                    // Altberichte ohne die beiden Felder beschreiben unabhängige Spiele.
                    prop.IsRequired = prop.Name is not ("history" or "tacticalMemory");
        });
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            TypeInfoResolver = resolver
        };
    }

    private static readonly JsonSerializerOptions Formatted = new(Options) { WriteIndented = true };

    private static T Read<T>(byte[] bytes) where T : class =>
        JsonSerializer.Deserialize<T>(bytes, Options) ?? throw new InvalidDataException("Leeres JSON-Dokument.");

    private static void Save(string path, byte[] data, bool replace)
    {
        string staging = path + ".tmp";
        using (var stream = new FileStream(staging, FileMode.CreateNew, FileAccess.Write))
        {
            stream.Write(data);
            stream.Flush(true);
        }
        File.Move(staging, path, replace);
    }

    public static void Write<T>(string directory, string file, T value, bool replace = true) =>
        Save(Path.Combine(directory, file), JsonSerializer.SerializeToUtf8Bytes(value, Formatted), replace);

    public static void Prepare(string directory)
    {
        Directory.CreateDirectory(directory);
        if (Directory.EnumerateFileSystemEntries(directory).Any())
            throw new IOException("Für einen neuen Lauf ein leeres Verzeichnis wählen.");
    }

    public static Evaluation Create(string directory, Run run)
    {
        Validate(run);
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(run, Options);
        string digest = LabRunner.Digest(bytes);
        Save(Path.Combine(directory, "run.json"), bytes, false);
        Write(directory, "review.json", new
        {
            RunSha256 = digest,
            Observations = Criteria.ReviewSample(run.Seed, run.Games.Length)
                .Select(point => new { point.Match, point.Tick, Plausible = (bool?)null }).ToArray()
        }, false);
        File.WriteAllText(Path.Combine(directory, "review.md"), Reports.Review(run, digest));
        return new Evaluation(run, Criteria.Evaluate(run, digest), null);
    }

    public static Evaluation Load(string directory)
    {
        var bytes = File.ReadAllBytes(Path.Combine(directory, "run.json"));
        var run = Read<Run>(bytes);
        Validate(run);
        string digest = LabRunner.Digest(bytes);
        string evidence = Path.Combine(directory, "evidence.json");
        Evidence? input = File.Exists(evidence) ? Read<Evidence>(File.ReadAllBytes(evidence)) : null;
        return new Evaluation(run, Criteria.Evaluate(run, digest, input), input);
    }

    public static Evaluation AddReview(string directory, Evaluation evaluation)
    {
        var review = Read<Evidence>(File.ReadAllBytes(Path.Combine(directory, "review.json")));
        var merged = review with
        {
            Attributes = evaluation.Evidence?.Attributes,
            Instructions = evaluation.Evidence?.Instructions,
            Tactics = evaluation.Evidence?.Tactics,
            Pressing = evaluation.Evidence?.Pressing
        };
        return Update(directory, evaluation, merged, true);
    }

    public static Evaluation Update(string directory, Evaluation current, Evidence evidence, bool requireReview = false)
    {
        var report = Criteria.Evaluate(current.Run, current.Report.RunSha256, evidence);
        if (requireReview && !report.Criteria.Single(c => c.Key == "review").Complete)
            throw new InvalidDataException("Die Sichtprüfung deckt die gezogene Stichprobe nicht ab.");
        Write(directory, "evidence.json", evidence);
        return new Evaluation(current.Run, report, evidence);
    }

    public static void Validate(Run run)
    {
        static bool Digest(string? text) => text is { Length: 64 } && text.All(char.IsAsciiHexDigitUpper);
        if (!Digest(run.BuildSha256) || !Digest(run.DataSha256) || string.IsNullOrWhiteSpace(run.Platform)
            || run.Games is not { Length: > 0 } || run.Scenes == null || run.StrengthProbes == null
            || run.Threads < 1 || run.MatchMilliseconds < 0 || run.SceneMilliseconds < 0 || run.ProbeMilliseconds < 0)
            throw new InvalidDataException("Unvollständige Angaben zum Lauf.");
        var history = new string[Fixture.Teams + 1];
        for (int i = 0; i < run.Games.Length; i++)
        {
            var g = run.Games[i];
            if (g == null || g.Input != Fixture.At(run.Seed, i) || !Digest(g.TraceHash) || !Digest(g.FastTraceHash)
                || g.FastHome < 0 || g.FastAway < 0 || !ValidTeam(g.Home) || !ValidTeam(g.Away))
                throw new InvalidDataException($"Fehlende oder widersprüchliche Messwerte in Partie {i}.");
            if ((g.History != null) != run.TacticalMemory)
                throw new InvalidDataException($"Abweichendes Erinnerungsprotokoll in Partie {i}.");
            if (g.History is { } states)
            {
                if (i % Fixture.PerSeason == 0) Array.Fill(history, "");
                states.ReadSetup(g);
                if (history[g.Input.Home] != states.HomeBefore || history[g.Input.Away] != states.AwayBefore)
                    throw new InvalidDataException($"Unterbrochene taktische Erinnerung in Partie {i}.");
                history[g.Input.Home] = states.HomeAfter;
                history[g.Input.Away] = states.AwayAfter;
            }
        }
        var ids = new HashSet<int>();
        foreach (var s in run.Scenes)
        {
            if (s == null || s.Id is < 1 or > Criteria.RequiredScenes || !ids.Add(s.Id) || s.FirstSeed != run.Seed
                || s.Minimum < 0 || s.Minimum > s.Maximum || s.Maximum > 1 || s.Trials < 1
                || s.Successes < 0 || s.Successes > s.Trials || string.IsNullOrWhiteSpace(s.Name) || string.IsNullOrWhiteSpace(s.Outcome))
                throw new InvalidDataException("Ungültige oder doppelte Szenenverteilung.");
        }
        for (int i = 0; i < run.StrengthProbes.Length; i++)
        {
            var p = run.StrengthProbes[i];
            if (p?.Input == null || p.Input.Seed != run.Seed + (ulong)run.Games.Length + (ulong)i
                || p.Input.Home is < 1 or > 288 || p.Input.Away is < 1 or > 288 || p.Input.Home == p.Input.Away
                || p.HomeStrength is < 1 or > 200 || p.AwayStrength is < 1 or > 200 || p.HomeGoals < 0 || p.AwayGoals < 0)
                throw new InvalidDataException($"Ungültige Stärkemessung {i}.");
        }
    }

    private static bool ValidTeam(Side? s) =>
        s != null && s.Goals >= 0 && s.Shots >= 0 && s.OnTarget >= 0 && s.OnTarget <= s.Shots
        && s.Completed >= 0 && s.Completed <= s.Passes && s.Fouls >= 0 && s.Yellow >= 0 && s.Red >= 0
        && s.Corners >= 0 && s.Penalties >= 0 && s.Offsides >= 0 && s.SecondHalfGoals >= 0 && s.SecondHalfGoals <= s.Goals
        && s.BoxShots >= 0 && s.BoxShots <= s.Shots && s.XgMilli >= 0 && s.SetPieceGoals >= 0 && s.SetPieceGoals <= s.Goals
        && s.PenaltyGoals >= 0 && s.PenaltyGoals <= s.SetPieceGoals && s.PenaltyGoals <= s.Penalties
        && s.HeaderGoals >= 0 && s.HeaderGoals <= s.Goals && s.Distance >= 0 && s.Strength is >= 1 and <= 200
        && s.Patterns?.Length == s.Goals && s.Patterns.All(p => !string.IsNullOrWhiteSpace(p));
}
