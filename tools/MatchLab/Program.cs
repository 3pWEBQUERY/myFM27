using System.Globalization;
using System.Text.Json;
using FootballLegacy.Simulation;

namespace FootballLegacy.MatchLab;

public static class Program
{
    private const string Usage = """
        Match-Labor · Football Legacy
        run <Laufordner> <Startwert> <Spiele> [Durchgänge je Szene] [Threads] [--strength] [--independent]
        replay <Laufordner> <Spielindex ab 0> <Ausgabedatei.flrp>
        report <Laufordner>
        probes [Durchgänge]
        effects <Laufordner> [Durchgänge]
        pressing <Laufordner> [Paare] [Threads]
        experiments <Laufordner> [Durchgänge] [Threads]
        review <Laufordner>
        compare <Basisordner> <Kandidatordner> <Ausgabeordner>
        """;

    public static int Main(string[] args)
    {
        try
        {
            if (args is ["--help"] or ["-h"])
            {
                Console.WriteLine(Usage);
                return 0;
            }
            if (args is ["probes"] or ["probes", _])
            {
                int trials = ExperimentTrials(args, 1);
                Experiments.Probe(MatchFactory.LoadDirectory(LabRunner.DirectoryName), trials);
                return 0;
            }
            bool passed = args switch
            {
                ["run", var directory, ..] => Measure(directory, args),
                ["replay", var directory, var index, var output] => Replay(directory, index, output),
                ["report", var directory] => Reports.Write(directory, RunFiles.Load(directory)),
                ["review", var directory] => Reports.Write(directory, RunFiles.AddReview(directory, LoadForEvidence(directory))),
                ["effects", var directory, ..] when args.Length <= 3 => Additional(directory, args, true),
                ["pressing", var directory, ..] when args.Length <= 4 => PressingOnly(directory, args),
                ["experiments", var directory, ..] when args.Length <= 4 => Additional(directory, args, false),
                ["compare", var baseline, var candidate, var directory] =>
                    Reports.Compare(directory, RunFiles.Load(baseline), RunFiles.Load(candidate)),
                _ => throw new ArgumentException(Usage)
            };
            return passed ? 0 : 2;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidDataException or IOException or JsonException
            or FormatException or UnauthorizedAccessException or OverflowException or AggregateException or InvalidOperationException)
        {
            Console.Error.WriteLine($"Fehler im Match-Labor. {ex.GetBaseException().Message}");
            return 1;
        }
    }

    private static int Positive(string[] args, int index, int fallback)
    {
        if (index >= args.Length) return fallback;
        if (int.TryParse(args[index], NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value > 0)
            return value;
        throw new ArgumentException($"Positive ganze Zahl an Position {index + 1} erwartet.\n{Usage}");
    }

    private static int ExperimentTrials(string[] args, int index)
    {
        int trials = Positive(args, index, Criteria.MinimumTrials);
        return trials >= Criteria.MinimumTrials ? trials :
            throw new ArgumentException($"Wirkungsmessungen benötigen mindestens {Criteria.MinimumTrials} Durchgänge.");
    }

    private static bool Measure(string directory, string[] args)
    {
        bool strength = false, independent = false;
        while (args.Length > 4 && args[^1].StartsWith("--", StringComparison.Ordinal))
        {
            if (args[^1] == "--strength" && !strength) strength = true;
            else if (args[^1] == "--independent" && !independent) independent = true;
            else throw new ArgumentException(Usage);
            args = args[..^1];
        }
        if (args.Length is < 4 or > 6 ||
            !ulong.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out ulong seed))
            throw new ArgumentException(Usage);
        int games = Positive(args, 3, 1);
        int trials = Positive(args, 4, Criteria.MinimumTrials);
        int threads = Positive(args, 5, Environment.ProcessorCount);
        RunFiles.Prepare(directory);
        var run = LabRunner.Measure(seed, games, trials, threads, strength, !independent);
        return Reports.Write(directory, RunFiles.Create(directory, run));
    }

    private static bool Replay(string directory, string index, string output)
    {
        var games = LoadForEvidence(directory).Run.Games;
        if (!int.TryParse(index, NumberStyles.None, CultureInfo.InvariantCulture, out int i) ||
            i >= games.Length || !output.EndsWith(".flrp", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException(Usage);
        var factory = MatchFactory.LoadDirectory(LabRunner.DirectoryName);
        var game = games[i];
        var bytes = game.Start(factory).Record();
        var engine = MatchEngine.Replay(factory, bytes);
        var result = engine.Run();
        game.CheckEnd(engine);
        if (result.TraceHash != game.TraceHash || result.TraceHash != game.FastTraceHash ||
            result.Home.Goals != game.Home.Goals || result.Away.Goals != game.Away.Goals ||
            result.Home.Goals != game.FastHome || result.Away.Goals != game.FastAway)
            throw new InvalidDataException("Abweichung bei der Wiederholung der Ligapartie.");
        using (var file = new FileStream(output, FileMode.CreateNew, FileAccess.Write))
            file.Write(bytes);
        Console.WriteLine($"Index {i} · Startwert {game.Input.Seed} · {result.Home.Goals}:{result.Away.Goals} · {result.TraceHash} · {output}");
        return true;
    }

    private static Evaluation LoadForEvidence(string directory)
    {
        var current = RunFiles.Load(directory);
        if (current.Run.BuildSha256 != LabRunner.BuildDigest() || current.Run.DataSha256 != LabRunner.DataDigest())
            throw new InvalidDataException("Zusatznachweise erfordern denselben Build und dieselben Daten wie der Messlauf.");
        return current;
    }

    private static bool PressingOnly(string directory, string[] args)
    {
        int trials = ExperimentTrials(args, 2);
        int threads = Positive(args, 3, Environment.ProcessorCount);
        var current = LoadForEvidence(directory);
        var factory = MatchFactory.LoadDirectory(LabRunner.DirectoryName);
        var previous = current.Evidence ?? new Evidence(current.Report.RunSha256);
        var combined = previous with { Pressing = PressingProbe.Measure(factory, current.Run.Seed, trials, threads) };
        return Reports.Write(directory, RunFiles.Update(directory, current, combined));
    }

    private static bool Additional(string directory, string[] args, bool effectsOnly)
    {
        int trials = ExperimentTrials(args, 2);
        int threads = Positive(args, 3, Environment.ProcessorCount);
        var current = LoadForEvidence(directory);
        var factory = MatchFactory.LoadDirectory(LabRunner.DirectoryName);
        var previous = current.Evidence ?? new Evidence(current.Report.RunSha256);
        var combined = effectsOnly
            ? previous.WithEffects(Experiments.Effects(factory, trials))
            : Experiments.Measure(factory, current.Run.Seed, trials, threads, current.Report.RunSha256)
                with { Observations = previous.Observations };
        return Reports.Write(directory, RunFiles.Update(directory, current, combined));
    }
}
