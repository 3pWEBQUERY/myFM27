using System;
using System.IO;
using System.Linq;
using FootballLegacy.MatchLab;
using NUnit.Framework;
using static FootballLegacy.Simulation.Tests.Lab.LabMeasurementTests;

namespace FootballLegacy.Simulation.Tests.Lab;

public sealed class PressingTests
{
    private static readonly string Hash = new('A', 64);
    private static Run Sample => new(Hash, Hash, "Test", 8, 1, 0, 0, 0,
        new[] { Result(0, 0) }, Array.Empty<Scenario>(), Array.Empty<StrengthProbe>());

    [Test]
    public void PressingNeedsObservedRegainsOffsidesAndSpaceInAdditionToRunningSpeed()
    {
        var evidence = new Evidence(Hash, Instructions: new[] { new Effect("Press", 100, 1, 0) });
        var rows = Criteria.AdditionalChecks(Sample, evidence).Where(c => c.Key.StartsWith("press", StringComparison.Ordinal)).ToArray();
        Assert.That(rows.Length, Is.EqualTo(3));
        Assert.That(rows.All(c => c.Status == "offen"), Is.True);
    }

    [Test]
    public void PressingOnlyPassesForStrictIncreasesInAllThreePairedRates()
    {
        var low = new PressSample(100, 50, 2100000, 73, 40, 1300000);
        var high = new PressSample(100, 100, 4300000, 74, 80, 2600001);
        Assert.That(PressingProbe.Checks(new Pressing(low, high)).All(c => c.Passed), Is.True);
        Assert.That(PressingProbe.Checks(new Pressing(low, low)).All(c => c.Status == "verfehlt"), Is.True);
        Assert.That(PressingProbe.Checks(new Pressing(high, low)).All(c => c.Status == "verfehlt"), Is.True);
        var shortRun = new Pressing(low with { Games = 99 }, high with { Games = 99 });
        Assert.That(PressingProbe.Checks(shortRun).All(c => c.Status == "offen"), Is.True);
        var missing = new Pressing(low with { OpponentPasses = 0, SpaceMm = 0 }, high);
        Assert.That(PressingProbe.Checks(missing).Single(c => c.Key == "pressSpace").Status, Is.EqualTo("offen"));
        Assert.Throws<InvalidDataException>(() => PressingProbe.Checks(new Pressing(low, high with { Games = 101 })).ToArray());
        Assert.Throws<InvalidDataException>(() => PressingProbe.Checks(new Pressing(low, high with { Recoveries = 0 })).ToArray());
    }

    [Test]
    public void DoNotCompareDifferentPressingPairCounts()
    {
        Evaluation Evaluate(int games)
        {
            var sample = new PressSample(games, 100, 2000000, 150, 120, 2800000);
            var evidence = new Evidence(Hash, Pressing: new Pressing(sample, sample));
            return new Evaluation(Sample, Criteria.Evaluate(Sample, Hash, evidence), evidence);
        }
        Assert.Throws<InvalidDataException>(() => Comparison.Between(Evaluate(100), Evaluate(101)));
    }

    [Test]
    public void ObserverTracksBothHalvesWithoutChangingTheGameOrUsingTheOffsideClamp()
    {
        var factory = MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
        var game = factory.Create(42);
        foreach (var p in game.Players)
        {
            p.X = p.Side == 0 ? 60000 : 45000;
            if (p.Keeper) p.X = p.Side == 0 ? 5000 : 100000;
        }
        game.Players[2].X = 49000;
        game.Players[2].Active = false;
        Assert.That(PressingProbe.Space(game, 0), Is.EqualTo(60000));
        Assert.That(PressingProbe.Space(game, 1), Is.EqualTo(60000));
        var normal = factory.Create(42).Run();
        var observed = factory.Create(42);
        var data = PressingProbe.Observe(observed, 1);
        Assert.That(observed.Run().TraceHash, Is.EqualTo(normal.TraceHash));
        int change = normal.Events.Last(e => e.Kind == EventKind.Period).Tick;
        var recoveries = normal.Events.Where(e => e.Side == 1 && e.Kind == EventKind.Recovery).ToArray();
        Assert.That(data.Recoveries, Is.EqualTo(recoveries.Length));
        Assert.That(data.RecoveryMm, Is.EqualTo(recoveries.Sum(e => e.Tick <= change ? 105000L - e.X : e.X)));
        Assert.That(data.OpponentOffsides, Is.EqualTo(normal.Home.Offsides));
        Assert.That(data.OpponentPasses, Is.EqualTo(normal.Events.Count(e => e.Side == 0 &&
            e.Kind == EventKind.Pass && e.Action != MatchAction.Clear && e.Restart == Restart.None)));
        Assert.That(data.SpaceMm, Is.Positive);
        Assert.Throws<ArgumentException>(() => PressingProbe.Observe(observed, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PressingProbe.Measure(factory, 42, 99, 1));
    }

    [Test]
    public void PressingChangesTheSpaceCoveredByTheWholeBlock()
    {
        var factory = MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
        int CoverLine(int press)
        {
            var game = factory.Create(42);
            foreach (var q in game.Players) q.Active = false;
            var p = game.Players[3];
            var mate = game.Players[6];
            p.Active = mate.Active = true;
            p.X = 23000; p.Y = 43000;
            mate.X = 50300; mate.Y = 34000;
            game.Ball.X = 52500; game.Ball.Y = 34000;
            new DecisionEngine(factory.RoleText).Think(p, game.Players, game.Ball, 17, 1,
                new TeamPlan { Press = press }, 100, 0, new SimulationRandom(314));
            return p.TargetX;
        }
        Assert.That(CoverLine(75), Is.GreaterThan(CoverLine(25)));
    }
}
