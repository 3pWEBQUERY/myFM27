using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Prüfsummen für den Wiederholungs- und Gerätevergleich (QS-02, V33), Build-Vergleich (ME-83) und Stärkekurve (V19).
internal static partial class Commands
{
    internal static string ReferencePath => Path.Combine(AppContext.BaseDirectory, "Lab", "Pruefsummen.txt");

    // Zeilen einer Prüfsummenliste: Kopf mit dem Stand der Daten, danach je Partie Eingaben, Dauer, Ergebnis und SHA-256.
    internal static List<string> ChecksumLines(Lab lab, string league, ulong seed, IReadOnlyList<MatchSample> samples)
    {
        var lines = new List<string>
        {
            "# Football Legacy · Prüfsummen der Vollsimulation für den Wiederholungs- und Gerätevergleich (QS-02, V33).",
            "# Gleiche Regeldaten, gleiche Welt und gleiche Startwerte müssen auf jedem Gerät dieselben Zeilen ergeben.",
            "# Saison|Runde|Heim|Gast|Startwert|Rechenschritte|Tore Heim|Tore Gast|SHA-256 der Partie",
            "Regeldaten=" + lab.Rules.Fingerprint,
            "Welt=" + lab.World.Fingerprint(),
            "Liga=" + league,
            "Basisstartwert=" + seed.ToString(CultureInfo.InvariantCulture),
            "Eingaben=" + string.Create(CultureInfo.InvariantCulture, $"Auslastung {lab.CrowdPermille} Anreise {lab.TravelKm} Platz {lab.Pitch}")
        };
        foreach (var s in samples)
            lines.Add(string.Create(CultureInfo.InvariantCulture,
                $"{s.Season}|{s.Round}|{s.HomeTeam}|{s.AwayTeam}|{s.Seed}|{s.Ticks}|{s[0, TeamStat.Goals]}|{s[1, TeamStat.Goals]}|{s.Checksum}"));
        return lines;
    }

    // Vergleicht zwei Prüfsummenlisten. Liefert die Zahl gleicher Partien und beschreibt die Abweichungen.
    internal static int CompareChecksums(IReadOnlyList<string> expected, IReadOnlyList<string> actual, List<string> differences)
    {
        static bool Data(string line) => line.Length > 0 && line[0] != '#';
        var want = new List<string>();
        var have = new List<string>();
        foreach (string line in expected) if (Data(line.Trim())) want.Add(line.Trim());
        foreach (string line in actual) if (Data(line.Trim())) have.Add(line.Trim());
        int same = 0;
        for (int i = 0; i < Math.Max(want.Count, have.Count); i++)
        {
            string a = i < want.Count ? want[i] : "(fehlt)", b = i < have.Count ? have[i] : "(fehlt)";
            bool header = a.Contains('=') || b.Contains('=');
            if (a == b) { if (!header) same++; }
            else differences.Add(header ? $"Kopf: erwartet «{a}», gerechnet «{b}»" : $"Partie {i + 1 - HeaderLines(want)}: erwartet {a}, gerechnet {b}");
        }
        return same;
    }

    private static int HeaderLines(List<string> lines) => lines.FindAll(line => line.Contains('=')).Count;

    private static int Checksums(Options options, Output output)
    {
        var lab = Open(options);
        string code = options.Text("liga") ?? Lab.AcceptanceLeague;
        int limit = options.Int("partien", 200, 1, 100_000);
        ulong seed = options.Seed("startwert", 1);
        string? write = options.Text("schreibe"), compare = options.Text("vergleiche");
        if (write == null && compare == null) compare = ReferencePath;
        var league = lab.League(code);
        var clock = new Clock();
        var samples = MassRun.Play(lab, league, seed, 1, (limit + league.Fixtures.Length - 1) / league.Fixtures.Length, Progress("Prüfsummen"), limit);
        var lines = ChecksumLines(lab, code, seed, samples);
        Head(lab, output, "Prüfsummen der Vollsimulation (QS-02, V33)");
        output.Line($"{samples.Length} Partien der Liga {code} ab Laborsaison 1 · Basisstartwert {seed} · {F(clock.Seconds, "0.0")} s");
        if (write != null)
        {
            string full = Path.GetFullPath(write);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllLines(full + ".tmp", lines);
            File.Move(full + ".tmp", full, true);
            output.Line("Geschrieben: " + full);
        }
        if (compare == null) return 0;
        if (!File.Exists(compare)) throw new ArgumentException($"Die Prüfsummenliste «{compare}» gibt es nicht.");
        var differences = new List<string>();
        int same = CompareChecksums(File.ReadAllLines(compare), lines, differences);
        output.Line($"Vergleich mit {Path.GetFullPath(compare)}: {same} von {samples.Length} Partien stimmen überein.");
        foreach (string difference in differences.GetRange(0, Math.Min(10, differences.Count))) output.Line("  " + difference);
        if (differences.Count > 10) output.Line($"  … und {differences.Count - 10} weitere Abweichungen.");
        output.Line(differences.Count == 0 ? "Ergebnis: gleich. Jede Partie hat dieselbe Prüfsumme." : "Ergebnis: ABWEICHUNG.");
        return differences.Count == 0 ? 0 : 1;
    }

    // ME-83: zwei gespeicherte Läufe mit denselben Startwerten nebeneinander.
    private static int Build(Options options, Output output)
    {
        if (options.Free.Count != 2) throw new ArgumentException("Der Build-Vergleich braucht zwei Läufe: lab build LaufA LaufB.");
        var a = LabRun.Load(options.Free[0]);
        var b = LabRun.Load(options.Free[1]);
        var comparison = new BuildComparison(a, b, Targets.Load(), SceneSet.Load());
        output.Block(comparison.Render());
        return comparison.Accepted ? 0 : 1;
    }

    // V19: Siegquote der stärkeren Mannschaft über die Stärkeabstände.
    private static int Curve(Options options, Output output)
    {
        var lab = Open(options);
        int games = options.Int("partien", 2000, 2, 1_000_000);
        ulong seed = options.Seed("startwert", 1);
        Head(lab, output, "Stärkekurve (V19): Kader aus dem Profilgenerator, 4-4-2, ausgewogen, Stärken symmetrisch um 110");
        output.Line($"{games} Partien je Stufe, je zur Hälfte mit getauschtem Heimrecht · Basisstartwert {seed}");
        var clock = new Clock();
        var curve = StrengthCurve.Play(lab, games, seed, Progress("Stärkekurve"));
        output.Line();
        output.Block(curve.Render());
        output.Line($"Rechenzeit: {F(clock.Seconds, "0.0")} s.");
        return curve.Passed ? 0 : 1;
    }
}

// Eine Stufe der Stärkekurve: Ergebnisse aus Sicht des stärkeren Kaders.
internal sealed record CurveStep(int Gap, int Games, int Wins, int Draws, int Losses, long GoalsFor, long GoalsAgainst)
{
    internal Estimate WinShare => Estimate.Share(Wins, Games);
    internal Estimate LossShare => Estimate.Share(Losses, Games);
}

internal sealed class StrengthCurve
{
    internal static readonly int[] Gaps = { 0, 10, 20, 30, 40, 60, 80, 100, 120 };
    internal const int Centre = 110;
    internal readonly List<CurveStep> Steps = new();

    internal static StrengthCurve Play(Lab lab, int games, ulong baseSeed, Action<int, int>? progress = null)
    {
        var curve = new StrengthCurve();
        int done = 0, total = Gaps.Length * games;
        foreach (int gap in Gaps)
        {
            int wins = 0, draws = 0, losses = 0;
            long goalsFor = 0, goalsAgainst = 0;
            var gate = new object();
            Parallel.For(0, games, lab.Parallel, i =>
            {
                // Jede Partie erhält eigene Kader, damit kein einzelner Kader die Stufe prägt.
                var strong = lab.Generated(1, Centre + gap / 2, Lab.Seed(baseSeed, gap, i, 1, 0));
                var weak = lab.Generated(2, Centre - gap / 2, Lab.Seed(baseSeed, gap, i, 2, 0));
                bool swapped = (i & 1) == 1;
                var engine = lab.Play(lab.Input(Lab.Seed(baseSeed, gap, i, 0, 0), swapped ? weak : strong, swapped ? strong : weak));
                int mine = swapped ? engine.AwayGoals : engine.HomeGoals, theirs = swapped ? engine.HomeGoals : engine.AwayGoals;
                lock (gate)
                {
                    if (mine > theirs) wins++; else if (mine == theirs) draws++; else losses++;
                    goalsFor += mine;
                    goalsAgainst += theirs;
                    progress?.Invoke(++done, total);
                }
            });
            curve.Steps.Add(new CurveStep(gap, games, wins, draws, losses, goalsFor, goalsAgainst));
        }
        return curve;
    }

    // Die vier Messregeln nach V19 mit Urteil.
    internal List<(string Rule, string Measured, bool Passed)> Rules()
    {
        double drop = 0, rise = 0;
        for (int i = 1; i < Steps.Count; i++)
        {
            double change = Steps[i].WinShare.Value - Steps[i - 1].WinShare.Value;
            drop = Math.Max(drop, -change);
            rise = Math.Max(rise, change);
        }
        var last = Steps[^1];
        var even = Steps[0];
        double fair = Math.Abs(even.WinShare.Value - even.LossShare.Value);
        static string N(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
        return new List<(string, string, bool)>
        {
            ("Stetig steigend: Die Siegquote sinkt von Stufe zu Stufe nie um mehr als 2 Prozentpunkte", $"grösster Rückgang {N(drop)}", drop <= 2),
            ("Ohne Sprünge: Sie steigt zwischen zwei Stufen nie um mehr als 15 Prozentpunkte", $"grösster Anstieg {N(rise)}", rise <= 15),
            ($"Keine Obergrenze unter 90 %: Bei {last.Gap} Punkten gewinnt die stärkere Mannschaft mindestens 90 %", $"{N(last.WinShare.Value)} %", last.WinShare.Value >= 90),
            ("Fairness bei Gleichstand: Bei 0 Punkten unterscheiden sich die Siegquoten um höchstens 3 Prozentpunkte", $"Unterschied {N(fair)}", fair <= 3)
        };
    }

    internal bool Passed => Rules().TrueForAll(rule => rule.Passed);

    internal string Render()
    {
        static string N(double value, string format = "0.0") => value.ToString(format, CultureInfo.InvariantCulture);
        var table = new TextTable("Abstand", "Stärken", "Partien", "Sieg %", "±95 %", "Remis %", "Niederlage %", "Tore", "Gegentore");
        foreach (var step in Steps)
            table.Add(step.Gap.ToString(CultureInfo.InvariantCulture), $"{Centre + step.Gap / 2} / {Centre - step.Gap / 2}", step.Games.ToString(CultureInfo.InvariantCulture),
                N(step.WinShare.Value), N(step.WinShare.HalfWidth), N(100.0 * step.Draws / step.Games), N(step.LossShare.Value),
                N((double)step.GoalsFor / step.Games, "0.00"), N((double)step.GoalsAgainst / step.Games, "0.00"));
        var rules = new TextTable("Messregel nach V19", "Ist", "Urteil");
        foreach (var rule in Rules()) rules.Add(rule.Rule, rule.Measured, rule.Passed ? "bestanden" : "verfehlt");
        return table + "\n" + rules;
    }
}

// Build-Vergleich nach ME-83: gleiche Eingaben, Prüfsummen, Zielwerte und Szenen zweier Läufe.
internal sealed class BuildComparison
{
    private readonly LabRun a, b;
    private readonly List<string> lines = new();
    internal bool SameInputs { get; }
    internal int SameChecksums { get; }
    internal int Compared { get; }
    internal int Regressions { get; private set; }
    internal int Improvements { get; private set; }
    internal int FailedInCandidate { get; private set; }
    // ME-83: Übernommen wird nur, was mit denselben Eingaben alle verglichenen Zielwerte und Szenen besteht.
    internal bool Accepted => SameInputs && FailedInCandidate == 0;

    internal BuildComparison(LabRun a, LabRun b, IReadOnlyList<Target> targets, IReadOnlyList<SceneSpec> scenes)
    {
        (this.a, this.b) = (a, b);
        string[] inputs = { "Liga", "Basisstartwert", "Erste", "Auslastung", "Anreise", "Platz", "Szenenstartwert", "Szenenlaeufe" };
        var unequal = new List<string>();
        foreach (string key in inputs) if (a[key] != b[key]) unequal.Add($"{key}: «{a[key]}» gegen «{b[key]}»");
        var seeds = new Dictionary<(int, int, int, int), MatchSample>();
        foreach (var sample in a.Samples) seeds[(sample.Season, sample.Round, sample.HomeTeam, sample.AwayTeam)] = sample;
        int same = 0, compared = 0;
        foreach (var sample in b.Samples)
        {
            if (!seeds.TryGetValue((sample.Season, sample.Round, sample.HomeTeam, sample.AwayTeam), out var other) || other.Seed != sample.Seed) continue;
            compared++;
            if (other.Checksum == sample.Checksum) same++;
        }
        if (compared != a.Samples.Count || compared != b.Samples.Count) unequal.Add($"Partien: {a.Samples.Count} gegen {b.Samples.Count}, davon {compared} mit denselben Startwerten");
        (SameInputs, SameChecksums, Compared) = (unequal.Count == 0, same, compared);

        lines.Add("Build-Vergleich mit denselben Startwerten (ME-83)");
        lines.Add($"A «{a["Name"]}»: Programm {a["Programm"]} · Regeldaten {a["Regeldaten"]} · Welt {a["Welt"]}");
        lines.Add($"B «{b["Name"]}»: Programm {b["Programm"]} · Regeldaten {b["Regeldaten"]} · Welt {b["Welt"]}");
        lines.Add(SameInputs ? "Eingaben: gleich." : "Eingaben: UNGLEICH · " + string.Join(" · ", unequal));
        lines.Add($"Partien mit gleicher Prüfsumme: {same} von {compared}.");
        if (a.Samples.Count > 0 && b.Samples.Count > 0) CompareTargets(targets);
        if (a.Scenes.Count > 0 && b.Scenes.Count > 0) CompareScenes(scenes);
        lines.Add("");
        lines.Add($"Verschlechtert (in A bestanden, in B verfehlt): {Regressions} · verbessert: {Improvements} · in B verfehlt: {FailedInCandidate}");
        lines.Add(!SameInputs ? "Urteil: nicht vergleichbar, die Eingaben sind ungleich."
            : Accepted ? "Urteil: B besteht alle verglichenen Zielwerte und Szenen und darf nach ME-83 übernommen werden."
            : "Urteil: B besteht nicht alle Zielwerte und Szenen. Nach ME-83 wird die Änderung so nicht übernommen."
              + (Regressions == 0 ? " Gegenüber A verschlechtert sich nichts." : ""));
    }

    private void Verdict(bool passedA, bool passedB)
    {
        if (passedA && !passedB) Regressions++;
        if (!passedA && passedB) Improvements++;
        if (!passedB) FailedInCandidate++;
    }

    private void CompareTargets(IReadOnlyList<Target> targets)
    {
        var rowsA = MassReport.Rows(a.Samples, targets);
        var rowsB = MassReport.Rows(b.Samples, targets);
        var table = new TextTable("Kennzahl", "Soll", "A", "B", "B − A", "Rauschen ±", "A", "B", "Änderung");
        for (int i = 0; i < rowsA.Count; i++)
        {
            var t = rowsA[i].Target;
            double va = rowsA[i].Measured.Value, vb = rowsB[i].Measured.Value, noise = Math.Sqrt(Math.Pow(rowsA[i].Measured.HalfWidth, 2) + Math.Pow(rowsB[i].Measured.HalfWidth, 2));
            Verdict(rowsA[i].Passed, rowsB[i].Passed);
            table.Add(t.Label, t.Range, t.Format(va), t.Format(vb), (vb >= va ? "+" : "−") + t.Format(Math.Abs(vb - va)), t.Format(noise),
                rowsA[i].Passed ? "bestanden" : "verfehlt", rowsB[i].Passed ? "bestanden" : "verfehlt",
                va == vb ? "gleich" : Math.Abs(vb - va) > noise ? "deutlich" : "im Rauschen");
        }
        lines.Add("");
        lines.Add($"Zielwerte über {a.Samples.Count} und {b.Samples.Count} Partien:");
        lines.Add(table.ToString().TrimEnd('\n'));
    }

    private void CompareScenes(IReadOnlyList<SceneSpec> scenes)
    {
        var rowsA = SceneSet.Rows(scenes, a.Scenes);
        var rowsB = SceneSet.Rows(scenes, b.Scenes);
        var table = new TextTable("Nr", "Szene", "Ausgang", "Soll %", "A %", "B %", "B − A", "A", "B", "Änderung");
        int changed = 0, passedA = 0, passedB = 0;
        foreach (var rowB in rowsB)
        {
            var rowA = rowsA.Find(row => row.Scene.Number == rowB.Scene.Number && row.Outcome.Key == rowB.Outcome.Key);
            if (rowA == null) continue;
            Verdict(rowA.Passed, rowB.Passed);
            double va = rowA.Share.Value, vb = rowB.Share.Value, noise = Math.Sqrt(Math.Pow(rowA.Share.HalfWidth, 2) + Math.Pow(rowB.Share.HalfWidth, 2));
            if (rowA.Count == rowB.Count) continue;
            changed++;
            static string N(double value) => double.IsNaN(value) ? "–" : value.ToString("0.0", CultureInfo.InvariantCulture);
            table.Add(rowB.Scene.Number.ToString(CultureInfo.InvariantCulture), rowB.Scene.Title, rowB.Outcome.Label, rowB.Outcome.Range, N(va), N(vb),
                (vb >= va ? "+" : "−") + N(Math.Abs(vb - va)), rowA.Passed ? "bestanden" : "verfehlt", rowB.Passed ? "bestanden" : "verfehlt",
                Math.Abs(vb - va) > noise ? "deutlich" : "im Rauschen");
        }
        foreach (int number in SceneSet.Numbers(rowsA)) if (SceneSet.Passed(rowsA, number)) passedA++;
        foreach (int number in SceneSet.Numbers(rowsB)) if (SceneSet.Passed(rowsB, number)) passedB++;
        lines.Add("");
        lines.Add($"Szenen: A besteht {passedA} von {SceneSet.Numbers(rowsA).Count}, B besteht {passedB} von {SceneSet.Numbers(rowsB).Count}. "
            + (changed == 0 ? "Alle Szenenzählungen sind gleich." : $"{changed} Ausgänge mit anderer Zählung:"));
        if (changed > 0) lines.Add(table.ToString().TrimEnd('\n'));
    }

    internal string Render() => string.Join('\n', lines);
}
