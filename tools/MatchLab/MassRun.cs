using System.Diagnostics;
using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Massensimulation ohne Darstellung (ME-80): Laborsaisons einer Liga nach V15, auf allen Kernen gerechnet.
internal static class MassRun
{
    // Spielt die genannten Laborsaisons. Die Reihenfolge der Messwerte hängt nicht von der Zahl der Kerne ab.
    internal static MatchSample[] Play(Lab lab, LabLeague league, ulong baseSeed, int firstSeason, int seasons,
        Action<int, int>? progress = null, int limit = int.MaxValue)
    {
        int perSeason = league.Fixtures.Length, total = (int)Math.Min((long)perSeason * seasons, limit), done = 0;
        var samples = new MatchSample[total];
        Parallel.For(0, total, lab.Parallel, index =>
        {
            int season = firstSeason + index / perSeason;
            var fixture = league.Fixtures[index % perSeason];
            samples[index] = MatchSample.Of(lab.Play(lab.Input(league, fixture, baseSeed, season)), season, fixture.Round);
            int now = Interlocked.Increment(ref done);
            progress?.Invoke(now, total);
        });
        return samples;
    }

    // Dieselben Paarungen in der Schnellsimulation, je Paarung mehrfach mit eigenen Startwerten (V23).
    internal static MatchResult[][] PlayQuick(Lab lab, LabLeague league, ulong baseSeed, int firstSeason, int seasons, int repeats)
    {
        int perSeason = league.Fixtures.Length, total = perSeason * seasons;
        var results = new MatchResult[total][];
        Parallel.For(0, total, lab.Parallel, index =>
        {
            int season = firstSeason + index / perSeason;
            var fixture = league.Fixtures[index % perSeason];
            var row = results[index] = new MatchResult[repeats];
            for (int repeat = 0; repeat < repeats; repeat++)
            {
                // Jede Wiederholung zählt als eigene Laborsaison der Schnellsimulation.
                ulong seed = Lab.Seed(baseSeed ^ 0x5343484E454C4CUL, season * 1000 + repeat, fixture.Round,
                    league.TeamIds[fixture.Home], league.TeamIds[fixture.Away]);
                row[repeat] = QuickMatch.Play(lab.Rules, lab.Input(seed, league.Sides[fixture.Home], league.Sides[fixture.Away]));
            }
        });
        return results;
    }

    // Tabelle je Mannschaft: Stärke, Formation, Anweisungen und Bilanz. Sie zeigt, ob einzelne Einstellungen
    // die Liga verzerren.
    internal static string Teams(LabLeague league, IReadOnlyList<MatchSample> samples)
    {
        var index = new Dictionary<int, int>();
        for (int i = 0; i < league.TeamIds.Length; i++) index[league.TeamIds[i]] = i;
        var sums = new double[league.TeamIds.Length, 7];
        foreach (var sample in samples)
            for (int side = 0; side < 2; side++)
            {
                int team = index[side == 0 ? sample.HomeTeam : sample.AwayTeam];
                int own = sample[side, TeamStat.RegularGoals], other = sample[1 - side, TeamStat.RegularGoals];
                sums[team, 0]++;
                sums[team, 1] += own > other ? 3 : own == other ? 1 : 0;
                sums[team, 2] += own;
                sums[team, 3] += other;
                sums[team, 4] += sample[side, TeamStat.Shots];
                sums[team, 5] += sample[1 - side, TeamStat.Shots];
                sums[team, 6] += sample[side, TeamStat.PossessionTicks] * 100.0
                    / Math.Max(1, sample[0, TeamStat.PossessionTicks] + sample[1, TeamStat.PossessionTicks]);
            }
        var table = new TextTable("Nr.", "Stärke", "Formation", "Anweisungen", "Spiele", "Punkte je Spiel", "Tore", "Gegentore", "Schüsse", "Gegner", "Ballbesitz %");
        var order = new int[league.TeamIds.Length];
        for (int i = 0; i < order.Length; i++) order[i] = i;
        Array.Sort(order, (a, b) => (sums[b, 1] / Math.Max(1, sums[b, 0])).CompareTo(sums[a, 1] / Math.Max(1, sums[a, 0])));
        foreach (int team in order)
        {
            var side = league.Sides[team];
            double games = Math.Max(1, sums[team, 0]);
            string orders = "";
            for (int k = 0; k < TeamInstructions.Count; k++) orders += side.Instructions[(Instruction)k];
            string F(double value, string format = "0.00") => value.ToString(format, CultureInfo.InvariantCulture);
            table.Add(league.TeamIds[team].ToString(CultureInfo.InvariantCulture), F(side.StartingStrengthTenths / 10.0, "0.0"),
                side.Formation.Name, orders, F(sums[team, 0], "0"), F(sums[team, 1] / games), F(sums[team, 2] / games),
                F(sums[team, 3] / games), F(sums[team, 4] / games, "0.0"), F(sums[team, 5] / games, "0.0"), F(sums[team, 6] / games, "0.0"));
        }
        return table.ToString();
    }

    // Weitere Messwerte ohne Zielkorridor, zur Einordnung.
    internal static string Extras(IReadOnlyList<MatchSample> samples)
    {
        double n = Math.Max(1, samples.Count);
        double Sum(Func<MatchSample, double> value) { double sum = 0; foreach (var s in samples) sum += value(s); return sum; }
        double Mean(TeamStat stat) => Sum(s => s.Both(stat)) / n;
        string F(double value, string format = "0.00") => value.ToString(format, CultureInfo.InvariantCulture);
        double passes = Sum(s => s.Both(TeamStat.Passes));
        double wins = Sum(s => s.Both(TeamStat.BallWins));
        return string.Join('\n', new[]
        {
            $"Tore Heim {F(Sum(s => s[0, TeamStat.RegularGoals]) / n)} · Gäste {F(Sum(s => s[1, TeamStat.RegularGoals]) / n)} · "
                + $"Schüsse Heim {F(Sum(s => s[0, TeamStat.Shots]) / n, "0.0")} · Gäste {F(Sum(s => s[1, TeamStat.Shots]) / n, "0.0")} · "
                + $"erwartete Tore je Spiel {F(Mean(TeamStat.ExpectedGoalsMillis) / 1000)}",
            $"Pässe je Spiel {F(passes / n, "0")} · kurz {F(Sum(s => s.Both(TeamStat.ShortPasses)) * 100 / Math.Max(1, passes), "0.0")} % · "
                + $"mittel {F(Sum(s => s.Both(TeamStat.MediumPasses)) * 100 / Math.Max(1, passes), "0.0")} % · "
                + $"lang {F(Sum(s => s.Both(TeamStat.LongPasses)) * 100 / Math.Max(1, passes), "0.0")} % · Flanken {F(Mean(TeamStat.Crosses), "0.0")} · "
                + $"Einwürfe {F(Mean(TeamStat.ThrowIns), "0.0")} · Freistösse {F(Mean(TeamStat.FreeKicks), "0.0")}",
            $"Tacklings {F(Mean(TeamStat.Tackles), "0.0")} · abgefangen {F(Mean(TeamStat.Interceptions), "0.0")} · Klärungen {F(Mean(TeamStat.Clearances), "0.0")} · "
                + $"Blocks {F(Mean(TeamStat.Blocks), "0.0")} · Paraden {F(Mean(TeamStat.Saves), "0.0")} · gewonnene Luftduelle {F(Mean(TeamStat.AerialsWon), "0.0")}",
            $"Ballgewinne {F(wins / n, "0.0")} · eigenes Drittel {F(Sum(s => s.Both(TeamStat.BallWinsOwnThird)) * 100 / Math.Max(1, wins), "0.0")} % · "
                + $"Mitte {F(Sum(s => s.Both(TeamStat.BallWinsMiddleThird)) * 100 / Math.Max(1, wins), "0.0")} % · "
                + $"Angriffsdrittel {F(Sum(s => s.Both(TeamStat.BallWinsFinalThird)) * 100 / Math.Max(1, wins), "0.0")} % · "
                + $"Ballbesitz Heim {F(Sum(s => s[0, TeamStat.PossessionTicks]) * 100 / Math.Max(1, Sum(s => s.Both(TeamStat.PossessionTicks))), "0.0")} % · "
                + $"Spieldauer {F(Sum(s => s.Ticks) / n / Pitch.TicksOfMinutes(1), "0.0")} min"
        });
    }
}

// Ein gespeicherter Lauf des Labors: Kennung des Stands, Eingaben, Messwerte je Partie und Szenenzählungen.
// Zwei Läufe mit denselben Startwerten bilden den Build-Vergleich nach ME-83.
internal sealed class LabRun
{
    internal const string Magic = "Football Legacy Labor · Lauf 1";
    internal readonly Dictionary<string, string> Header = new();
    internal readonly List<MatchSample> Samples = new();
    internal readonly List<SceneCount> Scenes = new();

    internal string this[string key] => Header.TryGetValue(key, out string? value) ? value : "";

    internal static LabRun Start(Lab lab, string name)
    {
        var run = new LabRun();
        run.Header["Name"] = name;
        run.Header["Programm"] = lab.ProgramId;
        run.Header["Regeldaten"] = lab.RulesId;
        run.Header["Welt"] = lab.World.Fingerprint()[..12];
        run.Header["Auslastung"] = lab.CrowdPermille.ToString(CultureInfo.InvariantCulture);
        run.Header["Anreise"] = lab.TravelKm.ToString(CultureInfo.InvariantCulture);
        run.Header["Platz"] = lab.Pitch.ToString();
        return run;
    }

    internal void Save(string path)
    {
        var lines = new List<string> { Magic };
        foreach (var pair in Header) lines.Add(pair.Key + "=" + pair.Value);
        lines.Add("[Partien]");
        foreach (var sample in Samples) lines.Add(sample.ToLine());
        lines.Add("[Szenen]");
        foreach (var scene in Scenes) lines.Add(scene.ToLine());
        string full = Path.GetFullPath(path), temporary = full + ".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllLines(temporary, lines);
        File.Move(temporary, full, true);
    }

    internal static LabRun Load(string path)
    {
        var lines = File.ReadAllLines(path);
        if (lines.Length == 0 || lines[0] != Magic) throw new FormatException($"«{path}» ist kein Lauf des Labors.");
        var run = new LabRun();
        int part = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Length == 0) continue;
            if (line == "[Partien]") { part = 1; continue; }
            if (line == "[Szenen]") { part = 2; continue; }
            if (part == 0)
            {
                int at = line.IndexOf('=');
                if (at <= 0) throw new FormatException($"Kopfzeile «{line}» ist ungültig.");
                run.Header[line[..at]] = line[(at + 1)..];
            }
            else if (part == 1) run.Samples.Add(MatchSample.FromLine(line));
            else run.Scenes.Add(SceneCount.FromLine(line));
        }
        return run;
    }
}

// Zählung eines Szenenausgangs: Treffer und Versuche.
internal readonly record struct SceneCount(int Scene, string Outcome, long Hits, long Trials)
{
    internal string ToLine() => string.Create(CultureInfo.InvariantCulture, $"{Scene}|{Outcome}|{Hits}|{Trials}");

    internal static SceneCount FromLine(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 4) throw new FormatException("Eine Szenenzeile des Laufs ist ungültig.");
        return new SceneCount(int.Parse(parts[0], CultureInfo.InvariantCulture), parts[1],
            long.Parse(parts[2], CultureInfo.InvariantCulture), long.Parse(parts[3], CultureInfo.InvariantCulture));
    }
}

internal sealed class Clock
{
    private readonly Stopwatch watch = Stopwatch.StartNew();
    internal double Seconds => watch.Elapsed.TotalSeconds;
}
