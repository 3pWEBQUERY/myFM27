using FootballLegacy.Simulation;
using System.Text.Json.Serialization;

namespace FootballLegacy.MatchLab;

public sealed record PressSample(
    [property: JsonRequired] int Games,
    [property: JsonRequired] int Recoveries,
    [property: JsonRequired] long RecoveryMm,
    [property: JsonRequired] int OpponentOffsides,
    [property: JsonRequired] int OpponentPasses,
    [property: JsonRequired] long SpaceMm);

public sealed record Pressing(
    [property: JsonRequired] PressSample Low,
    [property: JsonRequired] PressSample High);

public static class PressingProbe
{
    // Zweitletzter Verteidiger ohne Korrektur durch Ball und Mittellinie.
    public static int Space(MatchEngine engine, int side)
    {
        int first = 0, second = 0;
        for (int i = side * 11; i < (side + 1) * 11; i++)
        {
            var p = engine.Players[i];
            if (!p.Active) continue;
            int x = p.Direction > 0 ? p.X : 105000 - p.X;
            int depth = 105000 - x;
            if (depth > first) { second = first; first = depth; }
            else if (depth > second) second = depth;
        }
        return 105000 - second;
    }

    public static PressSample Observe(MatchEngine engine, int side)
    {
        if (engine.Tick != 0 || side is < 0 or > 1) throw new ArgumentException("Vollständige Partie und gültige Seite erforderlich.");
        int read = 0, wins = 0, passes = 0, offsides = 0, direction = side == 0 ? 1 : -1;
        long space = 0, regains = 0;
        while (!engine.Finished)
        {
            engine.Step();
            var events = engine.Events;
            while (read < events.Count)
            {
                var e = events[read++];
                if (e.Kind == EventKind.Period)
                    direction = e.Side == side ? 1 : -1;
                if (e.Kind == EventKind.Recovery && e.Side == side)
                {
                    wins++;
                    regains += direction > 0 ? e.X : 105000 - e.X;
                }
                if (e.Side == side) continue;
                if (e.Kind == EventKind.Offside) offsides++;
                if (e.Kind == EventKind.Pass && e.Restart == Restart.None && e.Action != MatchAction.Clear)
                {
                    passes++;
                    space += Space(engine, side);
                }
            }
        }
        return new PressSample(1, wins, regains, offsides, passes, space);
    }

    public static Pressing Measure(MatchFactory factory, ulong seed, int trials, int threads)
    {
        if (trials < Criteria.MinimumTrials) throw new ArgumentOutOfRangeException(nameof(trials));
        var low = new PressSample[trials];
        var high = new PressSample[trials];
        Parallel.For(0, trials, new ParallelOptions { MaxDegreeOfParallelism = threads }, i =>
        {
            var f = Fixture.At(seed, i);
            int side = i % 2;
            PressSample Play(int press)
            {
                var setup = new MatchSetup(f.Seed, f.Home, f.Away)
                    { Neutral = true, HomeCoach = false, AwayCoach = false };
                (side == 0 ? setup.Home : setup.Away).Press = press;
                return Observe(factory.Create(setup), side);
            }
            low[i] = Play(25);
            high[i] = Play(75);
        });
        static PressSample Sum(PressSample[] games) => new(games.Length,
            games.Sum(g => g.Recoveries), games.Sum(g => g.RecoveryMm), games.Sum(g => g.OpponentOffsides),
            games.Sum(g => g.OpponentPasses), games.Sum(g => g.SpaceMm));
        return new Pressing(Sum(low), Sum(high));
    }

    public static IEnumerable<Criterion> Checks(Pressing? sample)
    {
        bool Valid(PressSample p) => p != null && p.Games > 0 && p.OpponentOffsides >= 0 &&
            p.Recoveries >= 0 && p.RecoveryMm >= 0 && p.RecoveryMm <= 105000L * p.Recoveries &&
            p.OpponentPasses >= 0 && p.SpaceMm >= 0 && p.SpaceMm <= 105000L * p.OpponentPasses;
        if (sample != null && (!Valid(sample.Low) || !Valid(sample.High) || sample.Low.Games != sample.High.Games))
            throw new InvalidDataException("Ungültige oder ungepaarte Pressingmessung.");
        Criterion Check(string key, string name, string unit, Func<PressSample, decimal?> value)
        {
            decimal? low = sample == null ? null : value(sample.Low);
            decimal? high = sample == null ? null : value(sample.High);
            int pairs = sample?.Low.Games ?? 0;
            bool available = low.HasValue && high.HasValue;
            string detail = available ? FormattableString.Invariant($"{pairs} Paare · 25 → 75 · {low:F6} → {high:F6} {unit}") :
                "Mindestens 100 vollständige Messpaare erforderlich.";
            return new Criterion(key, name + " · Anstieg", "ja = 1", 1, 1, !available ? null : high > low ? 1 : 0,
                detail, available && pairs >= Criteria.MinimumTrials);
        }
        yield return Check("pressRecovery", "Pressing · Ballgewinnhöhe", "m",
            p => p.Recoveries == 0 ? null : p.RecoveryMm / (1000m * p.Recoveries));
        yield return Check("pressOffside", "Pressing · Gegner im Abseits", "je Partie",
            p => (decimal)p.OpponentOffsides / p.Games);
        yield return Check("pressSpace", "Pressing · Raum hinter der Abwehr", "m",
            p => p.OpponentPasses == 0 ? null : p.SpaceMm / (1000m * p.OpponentPasses));
    }
}
