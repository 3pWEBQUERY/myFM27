using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Vollsimulation gegen Schnellsimulation auf denselben Paarungen (V23, ME-02).
internal sealed class QuickComparison
{
    internal sealed record Row(string Label, Estimate Full, Estimate Quick, double Limit, string Format)
    {
        internal double Difference => Quick.Value - Full.Value;
        // Zufallsbereich des Unterschieds zweier unabhängiger Stichproben.
        internal double Noise => Math.Sqrt(Full.HalfWidth * Full.HalfWidth + Quick.HalfWidth * Quick.HalfWidth);
        internal bool Binding => Limit > 0;
        internal bool Passed => Math.Abs(Difference) <= Limit;
    }

    internal List<Row> Rows { get; } = new();
    internal int FullGames { get; private set; }
    internal int QuickGames { get; private set; }
    internal double Spread { get; private set; }
    internal double QuickSpread { get; private set; }
    internal double Correlation { get; private set; }

    private sealed record Line(double Goals, double HomeWin, double AwayWin, double Draw, double Shots, double OnTarget, double Xg,
        double Fouls, double Yellows, double Reds, double Corners, double Offsides, double HomeGoals);

    private static Line Of(MatchSample s)
    {
        int home = s[0, TeamStat.RegularGoals], away = s[1, TeamStat.RegularGoals];
        return new Line(home + away, home > away ? 100 : 0, home < away ? 100 : 0, home == away ? 100 : 0, s.Both(TeamStat.Shots),
            s.Both(TeamStat.ShotsOnTarget), s.Both(TeamStat.ExpectedGoalsMillis) / 1000.0, s.Both(TeamStat.Fouls), s.Both(TeamStat.YellowCards),
            s.Both(TeamStat.RedCards), s.Both(TeamStat.Corners), s.Both(TeamStat.Offsides), home);
    }

    private static Line Of(MatchResult r)
    {
        int home = r.RegularHomeGoals, away = r.RegularAwayGoals, yellows = 0, reds = 0;
        for (int side = 0; side < 2; side++)
            foreach (var player in r[side].Players)
            {
                yellows += player.YellowCards;
                if (player.SentOff) reds++;
            }
        return new Line(home + away, home > away ? 100 : 0, home < away ? 100 : 0, home == away ? 100 : 0, r.Home.Shots + r.Away.Shots,
            r.Home.ShotsOnTarget + r.Away.ShotsOnTarget, (r.Home.ExpectedGoalsMillis + r.Away.ExpectedGoalsMillis) / 1000.0,
            r.Home.Fouls + r.Away.Fouls, yellows, reds, r.Home.Corners + r.Away.Corners, r.Home.Offsides + r.Away.Offsides, home);
    }

    private static Estimate Mean(List<Line> lines, Func<Line, double> value)
    {
        var top = new double[lines.Count];
        var bottom = new double[lines.Count];
        for (int i = 0; i < top.Length; i++) (top[i], bottom[i]) = (value(lines[i]), 1);
        return Estimate.Ratio(top, bottom);
    }

    internal static QuickComparison Of(LabLeague league, IReadOnlyList<MatchSample> full, MatchResult[][] quick)
    {
        var comparison = new QuickComparison();
        var fullLines = new List<Line>();
        var quickLines = new List<Line>();
        foreach (var sample in full) fullLines.Add(Of(sample));
        foreach (var row in quick)
            foreach (var result in row) quickLines.Add(Of(result));
        (comparison.FullGames, comparison.QuickGames) = (fullLines.Count, quickLines.Count);
        void Add(string label, Func<Line, double> value, double limit, string format) =>
            comparison.Rows.Add(new Row(label, Mean(fullLines, value), Mean(quickLines, value), limit, format));
        // Die drei verbindlichen Grenzen nach V23.
        Add("Tore je Spiel", l => l.Goals, 0.05, "0.000");
        Add("Heimsiegquote in %", l => l.HomeWin, 1, "0.00");
        Add("Auswärtssiegquote in %", l => l.AwayWin, 1, "0.00");
        // Weitere Daten schneller Partien nach V14, zur Einordnung.
        Add("Unentschieden in %", l => l.Draw, 0, "0.00");
        Add("Tore der Heimelf", l => l.HomeGoals, 0, "0.000");
        Add("Schüsse je Spiel", l => l.Shots, 0, "0.00");
        Add("Schüsse aufs Tor je Spiel", l => l.OnTarget, 0, "0.00");
        Add("Erwartete Tore je Spiel", l => l.Xg, 0, "0.000");
        Add("Fouls je Spiel", l => l.Fouls, 0, "0.00");
        Add("Gelbe Karten je Spiel", l => l.Yellows, 0, "0.00");
        Add("Rote Karten je Spiel", l => l.Reds, 0, "0.000");
        Add("Ecken je Spiel", l => l.Corners, 0, "0.00");
        Add("Abseits je Spiel", l => l.Offsides, 0, "0.00");

        // Tordifferenz je Mannschaft und Partie in beiden Verfahren: Folgt die Schnellsimulation der Rangfolge?
        int teams = league.TeamIds.Length, perSeason = league.Fixtures.Length;
        var differenceFull = new double[teams];
        var differenceQuick = new double[teams];
        var games = new double[teams];
        for (int i = 0; i < full.Count; i++)
        {
            var fixture = league.Fixtures[i % perSeason];
            double own = full[i][0, TeamStat.RegularGoals] - full[i][1, TeamStat.RegularGoals], fast = 0;
            foreach (var result in quick[i]) fast += result.RegularHomeGoals - result.RegularAwayGoals;
            fast /= Math.Max(1, quick[i].Length);
            differenceFull[fixture.Home] += own; differenceFull[fixture.Away] -= own;
            differenceQuick[fixture.Home] += fast; differenceQuick[fixture.Away] -= fast;
            games[fixture.Home]++; games[fixture.Away]++;
        }
        double covariance = 0, varianceFull = 0, varianceQuick = 0;
        for (int t = 0; t < teams; t++)
        {
            double a = differenceFull[t] / Math.Max(1, games[t]), b = differenceQuick[t] / Math.Max(1, games[t]);
            covariance += a * b; varianceFull += a * a; varianceQuick += b * b;
        }
        comparison.Spread = Math.Sqrt(varianceFull / teams);
        comparison.QuickSpread = Math.Sqrt(varianceQuick / teams);
        comparison.Correlation = varianceFull > 0 && varianceQuick > 0 ? covariance / Math.Sqrt(varianceFull * varianceQuick) : double.NaN;
        return comparison;
    }

    internal string Render()
    {
        var table = new TextTable("Kennzahl", "Vollsimulation", "Schnellsimulation", "Unterschied", "Zufallsbereich", "Grenze", "Urteil");
        foreach (var row in Rows)
        {
            string F(double value) => value.ToString(row.Format, CultureInfo.InvariantCulture);
            table.Add(row.Label, F(row.Full.Value), F(row.Quick.Value), (row.Difference >= 0 ? "+" : "−") + F(Math.Abs(row.Difference)),
                "±" + F(row.Noise), row.Binding ? F(row.Limit) : "–", row.Binding ? row.Passed ? "bestanden" : "verfehlt" : "ohne Grenze");
        }
        return table.ToString();
    }

    internal int Failed
    {
        get
        {
            int failed = 0;
            foreach (var row in Rows) if (row.Binding && !row.Passed) failed++;
            return failed;
        }
    }
}

internal static partial class Commands
{
    private static int Compare(Options options, Output output)
    {
        var lab = Open(options);
        string code = options.Text("liga") ?? Lab.AcceptanceLeague;
        int seasons = options.Int("saisons", 1, 1, 5000), first = options.Int("erste", 1, 1, 1_000_000);
        int repeats = options.Int("schnell", 10, 1, 1000);
        ulong seed = options.Seed("startwert", 1);
        string? runPath = options.Text("lauf");
        var league = lab.League(code);
        Head(lab, output, "Vollsimulation gegen Schnellsimulation auf denselben Paarungen (V23, ME-02)");
        var clock = new Clock();
        var full = MassRun.Play(lab, league, seed, first, seasons, Progress("Vollsimulation"));
        double fullSeconds = clock.Seconds;
        clock = new Clock();
        var quick = MassRun.PlayQuick(lab, league, seed, first, seasons, repeats);
        double quickSeconds = clock.Seconds;
        var comparison = QuickComparison.Of(league, full, quick);
        output.Line();
        output.Line($"Liga {code} «{league.Name}» · {comparison.FullGames} Partien der Vollsimulation · {comparison.QuickGames} Partien der Schnellsimulation · Basisstartwert {seed}");
        output.Block(comparison.Render());
        output.Line($"Verbindlich sind die ersten drei Zeilen. Bestanden: {3 - comparison.Failed} von 3.");
        output.Line($"Tordifferenz je Mannschaft und Partie: Streuung voll {F(comparison.Spread, "0.000")}, schnell {F(comparison.QuickSpread, "0.000")}, "
            + $"Zusammenhang {F(comparison.Correlation)}.");
        int cores = Math.Min(lab.Threads, Environment.ProcessorCount);
        output.Line($"Rechenzeit: Vollsimulation {F(fullSeconds * cores / comparison.FullGames)} Kernsekunden je Partie, "
            + $"Schnellsimulation {F(quickSeconds * cores * 1_000_000 / comparison.QuickGames, "0")} Kernmikrosekunden je Partie.");
        if (runPath != null)
        {
            var run = LabRun.Start(lab, options.Text("name") ?? "Lauf");
            run.Header["Liga"] = code;
            run.Header["Basisstartwert"] = seed.ToString(CultureInfo.InvariantCulture);
            run.Header["Erste"] = first.ToString(CultureInfo.InvariantCulture);
            run.Samples.AddRange(full);
            run.Save(runPath);
        }
        return comparison.Failed == 0 ? 0 : 1;
    }
}
