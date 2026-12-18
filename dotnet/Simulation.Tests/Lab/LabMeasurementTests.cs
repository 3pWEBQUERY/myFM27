using System;
using System.Linq;
using FootballLegacy.MatchLab;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Lab;

public sealed class LabMeasurementTests
{
    [Test]
    public void SwissLabSeriesHasTwoOppositeLegsPerPairAndTwelveTeamsPerRound()
    {
        var games = Enumerable.Range(0, 132).Select(i => Fixture.At(8, i)).ToArray();
        Assert.That(games.Select(g => g.Seed).Distinct().Count(), Is.EqualTo(132));
        Assert.That(games.Select(g => (g.Home, g.Away)).Distinct().Count(), Is.EqualTo(132));
        foreach (var round in games.Chunk(6))
            Assert.That(round.SelectMany(g => new[] { g.Home, g.Away }), Is.EquivalentTo(Enumerable.Range(1, 12)));
        for (int i = 0; i < 66; i++)
        {
            Assert.That(games[i].Home, Is.EqualTo(games[i + 66].Away));
            Assert.That(games[i].Away, Is.EqualTo(games[i + 66].Home));
        }
        Assert.That(Fixture.At(8, 132), Is.EqualTo(games[0] with { Seed = 140 }));
    }

    [Test]
    public void TargetBoundsAreInclusiveAndDeviationsUseUnroundedValues()
    {
        var target = new Criterion("27", "Test", "%", 10, 15, null);
        Assert.That(target.Status, Is.EqualTo("offen"));
        Assert.That(target.Deviation, Is.Null);
        foreach (decimal actual in new[] { 10m, 12m, 15m })
        {
            var result = target with { Actual = actual };
            Assert.That(result.Passed, Is.True);
            Assert.That(result.Deviation, Is.Zero);
        }
        Assert.That((target with { Actual = 9.999999m }).Deviation, Is.EqualTo(-0.000001m));
        Assert.That((target with { Actual = 15.000001m }).Deviation, Is.EqualTo(0.000001m));
        Assert.That((target with { Actual = 10, Complete = false }).Passed, Is.False);
    }

    [Test]
    public void UnknownDenominatorsStayOpen()
    {
        var rows = Evaluate(new[] { Result(0, 0) });
        foreach (var key in new[] { "passes", "onTarget", "secondHalf", "box", "xg", "headers", "converted", "setPieces", "patterns" })
            Assert.That(rows.Single(m => m.Key == key).Status, Is.EqualTo("offen"), key);
        Assert.That(rows.Single(m => m.Key == "scoreless").Actual, Is.EqualTo(100));
        Assert.That(rows.Single(m => m.Key == "games").Passed, Is.False);
    }

    [Test]
    public void TeamAndMatchRatesHaveDifferentDivisorsAndChanceMetricsUsePooledCounts()
    {
        var one = Result(2, 1);
        var two = Result(1, 0);
        one = one with { Home = one.Home with
        {
            Shots = 12, OnTarget = 8, Completed = 9, Passes = 10, BoxShots = 10, XgMilli = 1500,
            Penalties = 2, PenaltyGoals = 1, SetPieceGoals = 1, SecondHalfGoals = 2, HeaderGoals = 1,
            Fouls = 8, Yellow = 4, Red = 1, Corners = 4, Offsides = 2, Distance = 110_000_000
        }};
        two = two with { Away = two.Away with { Shots = 6, Completed = 1, Passes = 10, XgMilli = 500 } };
        var rows = Evaluate(new[] { one, two });
        decimal? Value(string key) => rows.Single(m => m.Key == key).Actual;
        Assert.Multiple(() =>
        {
            Assert.That(Value("goals"), Is.EqualTo(2));
            Assert.That(Value("shots"), Is.EqualTo(5));
            Assert.That(Value("onTarget"), Is.EqualTo(50));
            Assert.That(Value("passes"), Is.EqualTo(50));
            Assert.That(Value("fouls"), Is.EqualTo(2));
            Assert.That(Value("yellow"), Is.EqualTo(2));
            Assert.That(Value("red"), Is.EqualTo(0.5m));
            Assert.That(Value("corners"), Is.EqualTo(1));
            Assert.That(Value("offsides"), Is.EqualTo(0.5m));
            Assert.That(Value("penalties"), Is.EqualTo(1));
            Assert.That(Value("converted"), Is.EqualTo(50));
            Assert.That(Value("headers"), Is.EqualTo(25));
            Assert.That(Value("setPieces"), Is.EqualTo(25));
            Assert.That(Value("secondHalf"), Is.EqualTo(50));
            Assert.That(Value("box"), Is.EqualTo(50));
            Assert.That(Value("xg"), Is.EqualTo(0.1m));
            Assert.That(Value("distance"), Is.EqualTo(27.5m));
        });
    }

    [Test]
    public void FastComparisonChecksAllThreeOutcomesEvenWhenGoalTotalsMatch()
    {
        var line = Result(2, 0) with { FastHome = 1, FastAway = 1 };
        var rows = Evaluate(new[] { line });
        Assert.That(rows.Single(x => x.Key == "deltaGoals").Actual, Is.Zero);
        Assert.That(rows.Single(x => x.Key == "deltaHome").Actual, Is.EqualTo(100));
        Assert.That(rows.Single(x => x.Key == "deltaDraw").Actual, Is.EqualTo(100));
        Assert.That(rows.Single(x => x.Key == "deltaAway").Actual, Is.Zero);
    }

    [Test]
    public void PairedResultsMustMatchEvenWhenAggregateResultsAndReportedHashesMatch()
    {
        var first = Result(2, 1) with { FastHome = 1, FastAway = 2 };
        var second = Result(1, 2, 1) with { FastHome = 2, FastAway = 1 };
        var rows = Evaluate(new[] { first, second });
        Assert.That(rows.Where(row => row.Key.StartsWith("delta", StringComparison.Ordinal)).All(row => row.Passed), Is.True);
        Assert.That(rows.Single(row => row.Key == "trace").Actual, Is.EqualTo(2));
    }

    private static Criterion[] Evaluate(Game[] games) => Criteria.MatchStatistics(games).ToArray();

    internal static Game Result(int home, int away, int number = 0)
    {
        Side Team(int goals) => new(goals, goals, goals, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 100,
            Enumerable.Range(0, goals).Select(i => $"{number}-{i}").ToArray());
        return new Game(Fixture.At(8, number), Team(home), Team(away), home, away,
            new string('A', 64), new string('A', 64));
    }
}
