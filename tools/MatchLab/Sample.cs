using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Messwerte einer Laborpartie: alle Zählwerte beider Mannschaften nach V8 und V17, dazu Startwert, Länge
// und Prüfsumme des Verlaufs. Eine Zeile je Partie ist auch das Austauschformat für den Build-Vergleich.
internal sealed class MatchSample
{
    internal const int Stats = TeamStatistics.Count;

    internal int Season, Round, HomeTeam, AwayTeam, Ticks;
    internal ulong Seed;
    internal string Checksum = "";
    internal readonly int[] Home = new int[Stats], Away = new int[Stats];

    internal int this[int side, TeamStat stat] => (side == 0 ? Home : Away)[(int)stat];
    internal int Both(TeamStat stat) => Home[(int)stat] + Away[(int)stat];

    internal static MatchSample Of(MatchEngine engine, int season = 0, int round = 0)
    {
        var statistics = MatchStatistics.Of(engine);
        var sample = new MatchSample
        {
            Season = season, Round = round, HomeTeam = engine.Input.Home.TeamId, AwayTeam = engine.Input.Away.TeamId,
            Seed = engine.Input.Seed, Ticks = engine.Tick, Checksum = MatchRecord.ChecksumOf(engine)
        };
        for (int stat = 0; stat < Stats; stat++)
            (sample.Home[stat], sample.Away[stat]) = (statistics.Home[(TeamStat)stat], statistics.Away[(TeamStat)stat]);
        return sample;
    }

    internal string ToLine()
    {
        var parts = new List<string>(8 + 2 * Stats)
        {
            Season.ToString(CultureInfo.InvariantCulture), Round.ToString(CultureInfo.InvariantCulture),
            HomeTeam.ToString(CultureInfo.InvariantCulture), AwayTeam.ToString(CultureInfo.InvariantCulture),
            Seed.ToString(CultureInfo.InvariantCulture), Ticks.ToString(CultureInfo.InvariantCulture), Checksum
        };
        foreach (int value in Home) parts.Add(value.ToString(CultureInfo.InvariantCulture));
        foreach (int value in Away) parts.Add(value.ToString(CultureInfo.InvariantCulture));
        return string.Join(',', parts);
    }

    internal static MatchSample FromLine(string line)
    {
        var parts = line.Split(',');
        if (parts.Length != 7 + 2 * Stats) throw new FormatException("Eine Partie des Laufs hat nicht die erwartete Zahl von Werten.");
        var sample = new MatchSample
        {
            Season = int.Parse(parts[0], CultureInfo.InvariantCulture), Round = int.Parse(parts[1], CultureInfo.InvariantCulture),
            HomeTeam = int.Parse(parts[2], CultureInfo.InvariantCulture), AwayTeam = int.Parse(parts[3], CultureInfo.InvariantCulture),
            Seed = ulong.Parse(parts[4], CultureInfo.InvariantCulture), Ticks = int.Parse(parts[5], CultureInfo.InvariantCulture),
            Checksum = parts[6]
        };
        for (int stat = 0; stat < Stats; stat++)
        {
            sample.Home[stat] = int.Parse(parts[7 + stat], CultureInfo.InvariantCulture);
            sample.Away[stat] = int.Parse(parts[7 + Stats + stat], CultureInfo.InvariantCulture);
        }
        return sample;
    }
}

// Schätzwert mit halber Breite des 95-%-Vertrauensbereichs.
internal readonly record struct Estimate(double Value, double HalfWidth, int Count)
{
    internal double Low => Value - HalfWidth;
    internal double High => Value + HalfWidth;

    // Verhältnis zweier Summen über unabhängige Partien. Für einen Nenner von eins ist es der Mittelwert.
    // Die Streuung folgt aus den Abweichungen Zähler minus Verhältnis mal Nenner je Partie.
    internal static Estimate Ratio(IReadOnlyList<double> numerator, IReadOnlyList<double> denominator, double scale = 1, double z = 1.96)
    {
        int n = numerator.Count;
        double top = 0, bottom = 0;
        for (int i = 0; i < n; i++) { top += numerator[i]; bottom += denominator[i]; }
        if (n == 0 || bottom == 0) return new Estimate(double.NaN, double.NaN, n);
        double ratio = top / bottom, squares = 0;
        for (int i = 0; i < n; i++)
        {
            double rest = numerator[i] - ratio * denominator[i];
            squares += rest * rest;
        }
        double error = n > 1 ? Math.Sqrt(squares / (n - 1) * n) / bottom : double.NaN;
        return new Estimate(ratio * scale, z * error * scale, n);
    }

    // Anteil aus Treffern und Versuchen mit dem Vertrauensbereich nach Wilson, in Prozent.
    internal static Estimate Share(long hits, long trials, double z = 1.96)
    {
        if (trials == 0) return new Estimate(double.NaN, double.NaN, 0);
        double p = (double)hits / trials, z2 = z * z;
        double centre = (p + z2 / (2 * trials)) / (1 + z2 / trials);
        double half = z * Math.Sqrt(p * (1 - p) / trials + z2 / (4.0 * trials * trials)) / (1 + z2 / trials);
        // Der Bereich wird um den gemessenen Anteil ausgewiesen, damit Ist und Bereich zusammenpassen.
        double low = Math.Max(0, centre - half), high = Math.Min(1, centre + half);
        return new Estimate(p * 100, Math.Max(p - low, high - p) * 100, (int)Math.Min(trials, int.MaxValue));
    }
}
