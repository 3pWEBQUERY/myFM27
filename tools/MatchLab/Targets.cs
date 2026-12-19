using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Ein Zielkorridor aus den Labordaten.
internal sealed record Target(string Key, string Label, string Unit, double Low, double High, int Digits, string Source)
{
    internal string Format(double value) => double.IsNaN(value) ? "–" : value.ToString("F" + Digits, CultureInfo.InvariantCulture);
    internal string Range => $"{Format(Low)}–{Format(High)}{(Unit.Length > 0 ? " " + Unit : "")}";
    // Abstand zum Korridor: null innerhalb, sonst der vorzeichenbehaftete Abstand zur nächsten Grenze.
    internal double Deviation(double value) => value < Low ? value - Low : value > High ? value - High : 0;
}

internal static class Targets
{
    internal static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "Lab", "Targets.txt");

    internal static IReadOnlyList<Target> Load(string? path = null) => Parse(File.ReadAllText(path ?? DefaultPath));

    internal static IReadOnlyList<Target> Parse(string text)
    {
        var list = new List<Target>();
        var seen = new HashSet<string>();
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            var parts = line.Split('|');
            if (parts.Length != 7) throw new FormatException($"Zielwert «{line}» braucht sieben Felder.");
            if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double low)
                || !double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double high)
                || !int.TryParse(parts[5], NumberStyles.None, CultureInfo.InvariantCulture, out int digits) || digits > 4)
                throw new FormatException($"Zielwert «{parts[0]}» hat ungültige Zahlen.");
            if (!(low < high)) throw new FormatException($"Zielwert «{parts[0]}»: Die Untergrenze muss unter der Obergrenze liegen.");
            if (!seen.Add(parts[0])) throw new FormatException($"Zielwert «{parts[0]}» steht doppelt in den Daten.");
            list.Add(new Target(parts[0], parts[1], parts[2], low, high, digits, parts[6]));
        }
        return list;
    }
}

// Messregel einer Kennzahl: Summe des Zählers durch Summe des Nenners über alle Partien, mal Massstab.
internal sealed record Metric(string Key, Func<MatchSample, double> Numerator, Func<MatchSample, double>? Denominator = null, double Scale = 1)
{
    internal Estimate Measure(IReadOnlyList<MatchSample> samples)
    {
        var top = new double[samples.Count];
        var bottom = new double[samples.Count];
        for (int i = 0; i < samples.Count; i++)
            (top[i], bottom[i]) = (Numerator(samples[i]), Denominator?.Invoke(samples[i]) ?? 1);
        return Estimate.Ratio(top, bottom, Scale);
    }

    private static Metric Per(string key, TeamStat stat, double scale = 1) => new(key, s => s.Both(stat), null, scale);
    private static Metric Share(string key, TeamStat part, TeamStat whole) => new(key, s => s.Both(part), s => s.Both(whole), 100);
    private static double Goals(MatchSample s, int side) => s[side, TeamStat.RegularGoals];

    // Die Zählwerte folgen V17. Werte «je Team» sind die Hälfte der Summe beider Mannschaften.
    internal static readonly IReadOnlyList<Metric> All = new[]
    {
        Per("Tore", TeamStat.RegularGoals),
        new Metric("Heimsieg", s => Goals(s, 0) > Goals(s, 1) ? 1 : 0, null, 100),
        new Metric("Unentschieden", s => Goals(s, 0) == Goals(s, 1) ? 1 : 0, null, 100),
        new Metric("Auswaertssieg", s => Goals(s, 0) < Goals(s, 1) ? 1 : 0, null, 100),
        Per("Schuesse", TeamStat.Shots, 0.5),
        Share("AufsTor", TeamStat.ShotsOnTarget, TeamStat.Shots),
        Share("Passquote", TeamStat.PassesCompleted, TeamStat.Passes),
        Per("Fouls", TeamStat.Fouls, 0.5),
        Per("Gelb", TeamStat.YellowCards),
        Per("Rot", TeamStat.RedCards),
        Per("Ecken", TeamStat.Corners, 0.5),
        Per("Strafstoesse", TeamStat.Penalties),
        Per("Abseits", TeamStat.Offsides, 0.5),
        new Metric("Torlos", s => Goals(s, 0) + Goals(s, 1) == 0 ? 1 : 0, null, 100),
        Share("ZweiteHalbzeit", TeamStat.SecondHalfGoals, TeamStat.RegularGoals),
        Share("Strafraum", TeamStat.ShotsInBox, TeamStat.Shots),
        new Metric("XgJeSchuss", s => s.Both(TeamStat.ExpectedGoalsMillis), s => s.Both(TeamStat.Shots), 0.001),
        Share("Standardtore", TeamStat.SetPieceGoals, TeamStat.Goals),
        Share("Verwandelt", TeamStat.PenaltyGoals, TeamStat.Penalties),
        Share("Kopfballtore", TeamStat.HeadedGoals, TeamStat.Goals),
        Per("Laufleistung", TeamStat.DistanceMetres, 0.0005)
    };
}

// Eine Zeile des Berichts: Soll, Ist, Abweichung und Urteil nach V16.
internal sealed record ReportRow(Target Target, Estimate Measured)
{
    internal bool Passed => !double.IsNaN(Measured.Value) && Target.Deviation(Measured.Value) == 0;
    // Liegt eine Korridorgrenze im Vertrauensbereich, entscheidet nach V16 ein zweiter Lauf.
    internal bool Borderline => !double.IsNaN(Measured.Value)
        && (Measured.Low <= Target.Low && Target.Low <= Measured.High || Measured.Low <= Target.High && Target.High <= Measured.High);
    internal string Verdict => double.IsNaN(Measured.Value) ? "nicht messbar" : (Passed ? "bestanden" : "verfehlt") + (Borderline ? ", Grenze im Vertrauensbereich" : "");
}

internal static class MassReport
{
    internal static List<ReportRow> Rows(IReadOnlyList<MatchSample> samples, IReadOnlyList<Target> targets)
    {
        var rows = new List<ReportRow>();
        foreach (var target in targets)
        {
            Metric? metric = null;
            foreach (var candidate in Metric.All)
                if (candidate.Key == target.Key) metric = candidate;
            if (metric == null) throw new FormatException($"Für den Zielwert «{target.Key}» gibt es keine Messregel.");
            rows.Add(new ReportRow(target, metric.Measure(samples)));
        }
        return rows;
    }

    internal static string Render(IReadOnlyList<ReportRow> rows)
    {
        var table = new TextTable("Kennzahl", "Soll", "Ist", "±95 %", "Abweichung", "Urteil", "Quelle");
        foreach (var row in rows)
        {
            var t = row.Target;
            double deviation = t.Deviation(row.Measured.Value);
            table.Add(t.Label, t.Range, t.Format(row.Measured.Value), t.Format(row.Measured.HalfWidth),
                double.IsNaN(deviation) ? "–" : deviation == 0 ? "0" : (deviation > 0 ? "+" : "−") + t.Format(Math.Abs(deviation)),
                row.Verdict, t.Source);
        }
        return table.ToString();
    }

    internal static int Passed(IReadOnlyList<ReportRow> rows)
    {
        int passed = 0;
        foreach (var row in rows) if (row.Passed) passed++;
        return passed;
    }
}

// Einfache Texttabelle für Konsole und Markdown.
internal sealed class TextTable
{
    private readonly List<string[]> rows = new();
    private readonly string[] header;

    internal TextTable(params string[] header) => this.header = header;
    internal void Add(params string[] cells) => rows.Add(cells);
    internal int Count => rows.Count;

    public override string ToString()
    {
        var width = new int[header.Length];
        for (int c = 0; c < header.Length; c++)
        {
            width[c] = header[c].Length;
            foreach (var row in rows) width[c] = Math.Max(width[c], row[c].Length);
        }
        var text = new System.Text.StringBuilder();
        void Line(string[] cells)
        {
            text.Append('|');
            for (int c = 0; c < cells.Length; c++) text.Append(' ').Append(cells[c].PadRight(width[c])).Append(" |");
            text.Append('\n');
        }
        Line(header);
        text.Append('|');
        for (int c = 0; c < header.Length; c++) text.Append(' ').Append(new string('-', width[c])).Append(" |");
        text.Append('\n');
        foreach (var row in rows) Line(row);
        return text.ToString();
    }
}
