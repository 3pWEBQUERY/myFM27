using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using FootballLegacy.MatchLab;
using NUnit.Framework;
using static FootballLegacy.Simulation.Tests.Lab.LabMeasurementTests;

namespace FootballLegacy.Simulation.Tests.Lab;

public sealed class LabEvidenceTests
{
    private static readonly string Hash = new('A', 64);

    private static Run Sample(params Game[] games) =>
        new(Hash, Hash, "Test", 8, 1, 2, 3, 4, games, Array.Empty<Scenario>(), Array.Empty<StrengthProbe>());

    [Test]
    public void IncompleteSeasonAndGoallessTeamRemainOpenAndSixUniqueGoalsFail()
    {
        Criterion Patterns(Game[] rows) => Criteria.MatchStatistics(rows).Single(c => c.Key == "patterns");
        var season = Enumerable.Range(0, Fixture.PerSeason).Select(i => Result(1, 1, i)).ToArray();
        Assert.That(Patterns(season[..^1]).Status, Is.EqualTo("offen"));
        Assert.That(Patterns(season).Passed, Is.True);
        int team = season[0].Input.Home;
        int appearances = 0;
        for (int i = 0; i < season.Length; i++)
        {
            if (season[i].Input.Home == team) season[i] = Result(++appearances <= 6 ? 1 : 0, 1, i);
            if (season[i].Input.Away == team) season[i] = Result(1, ++appearances <= 6 ? 1 : 0, i);
        }
        var six = Patterns(season);
        Assert.That(six.Status, Is.EqualTo("verfehlt"));
        Assert.That(six.Actual, Is.EqualTo(100m / 6));
        for (int i = 0; i < season.Length; i++)
        {
            if (season[i].Input.Home == team) season[i] = Result(0, 1, i);
            if (season[i].Input.Away == team) season[i] = Result(1, 0, i);
        }
        Assert.That(Patterns(season).Status, Is.EqualTo("offen"));
    }

    [Test]
    public void WorstTeamSeasonCannotBeAveragedOutOrHiddenByAnotherSeason()
    {
        var games = Enumerable.Range(0, Fixture.PerSeason * 2).Select(i => Result(1, 1, i)).ToArray();
        for (int i = Fixture.PerSeason; i < games.Length; i++)
            if (games[i].Input.Away == 1)
                games[i] = games[i] with { Away = games[i].Away with { Patterns = new[] { "A" } } };
        var row = Criteria.MatchStatistics(games).Single(c => c.Key == "patterns");
        Assert.That(row.Actual, Is.EqualTo(50));
        Assert.That(row.Status, Is.EqualTo("verfehlt"));
        Assert.That(row.Detail, Does.Contain("Saison 2"));
    }

    [Test]
    public void AllThirtyDistributionsNeedTheirOwnTrialsAndActualFrequencies()
    {
        var samples = Enumerable.Range(1, 30).Select(id =>
            new Scenario(id, $"Szene {id}", "Home.Shot", 8, 100, 25, 0.25m, 0.45m, true, 8, 9)).ToArray();
        Assert.That(Criteria.Distributions(samples).All(c => c.Passed), Is.True);
        Assert.That(Criteria.Distributions(samples[..^1]).First().Status, Is.EqualTo("offen"));
        samples[0] = samples[0] with { Trials = 99 };
        Assert.That(Criteria.Distributions(samples).First().Status, Is.EqualTo("offen"));
        samples[0] = samples[0] with { Trials = 100, Successes = 46 };
        Assert.That(Criteria.Distributions(samples).Single(c => c.Key == "scene01").Status, Is.EqualTo("verfehlt"));
        samples[0] = samples[1];
        Assert.That(Criteria.Distributions(samples).First().Passed, Is.False);
        Assert.Throws<InvalidDataException>(() => RunFiles.Validate(Sample(Result(0, 0)) with { Scenes = samples }));
    }

    [Test]
    public void StrengthCurveRequiresAllGroupsIncreasingSharesBoundedJumpsAndNinetyPercent()
    {
        Criterion[] Check(int[] wins, int count)
        {
            var gaps = new[] { 5, 10, 20, 35, 36 };
            var probes = Enumerable.Range(0, count).Select(i =>
            {
                int group = i / 100;
                return new StrengthProbe(new Fixture(1, 2, (ulong)i + 9), 100, 100 + gaps[group],
                    0, i % 100 < wins[group] ? 1 : 0);
            }).ToArray();
            return Criteria.StrengthCurve(Sample(Result(2, 1)) with { StrengthProbes = probes }).ToArray();
        }
        int[] valid = { 30, 55, 65, 78, 90 };
        Assert.That(Check(valid, 500).All(c => c.Passed), Is.True);
        Assert.That(Check(valid, 499).Single(c => c.Key == "strength4").Status, Is.EqualTo("offen"));
        Assert.That(Check(new[] { 30, 56, 65, 78, 90 }, 500).Single(c => c.Key == "strengthJump").Passed, Is.False);
        Assert.That(Check(new[] { 30, 55, 55, 78, 90 }, 500).Single(c => c.Key == "strengthFlat").Passed, Is.False);
        Assert.That(Check(new[] { 30, 55, 65, 78, 89 }, 500).Single(c => c.Key == "strength4").Passed, Is.False);
    }

    [Test]
    public void OnlyCompletePreselectedReviewCanPassWithAtMostFourFailures()
    {
        var run = Sample(Result(0, 0), Result(0, 0, 1));
        Criterion Review(Observation[] observations) => Criteria.AdditionalChecks(run,
            new Evidence(Hash, Observations: observations)).Single(c => c.Key == "review");
        var rows = Criteria.ReviewSample(run.Seed, run.Games.Length)
            .Select((p, i) => new Observation(p.Match, p.Tick, i >= 4)).ToArray();
        Assert.That(rows.Length, Is.EqualTo(200));
        Assert.That(Review(rows).Passed, Is.True);
        Assert.That(Review(rows[..^1]).Status, Is.EqualTo("offen"));
        rows[4] = rows[4] with { Plausible = false };
        Assert.That(Review(rows).Status, Is.EqualTo("verfehlt"));
        rows[4] = rows[5];
        Assert.That(Review(rows).Status, Is.EqualTo("offen"));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Observation>("{}"));
    }

    [Test]
    public void AllAttributesAndInstructionsRequireIndividualEffectsAndCorrectCoverage()
    {
        var attributes = Enum.GetNames<PlayerAttribute>().Select(n => new Effect(n, 100, 1, 0)).ToArray();
        var instructions = "Mentality Tempo Width Passing Risk Press Line Tackling TimeWasting".Split(' ')
            .Select(n => new Effect(n, 100, 1, 0)).ToArray();
        Criterion Check(string key) => Criteria.AdditionalChecks(Sample(Result(0, 0)),
            new Evidence(Hash, attributes, instructions)).Single(c => c.Key == key);
        Assert.That(Check("attributes").Passed, Is.True);
        Assert.That(Check("instructions").Passed, Is.True);
        attributes[5] = attributes[5] with { UnrelatedChange = 0.0001m };
        instructions[0] = instructions[0] with { Change = 0 };
        Assert.That(Check("attributes").Status, Is.EqualTo("verfehlt"));
        Assert.That(Check("instructions").Status, Is.EqualTo("verfehlt"));
        attributes[5] = attributes[4];
        instructions[0] = instructions[0] with { Change = 1, Trials = 99 };
        Assert.That(Check("attributes").Status, Is.EqualTo("offen"));
        Assert.That(Check("instructions").Status, Is.EqualTo("offen"));
    }

    [Test]
    public void EffectsOnlyReplaceAttributeAndInstructionMeasurements()
    {
        var initial = new Evidence(Hash,
            Tactics: new[] { new Strategy("0/25/25", 100, 57) },
            Observations: new[] { new Observation(0, 23, true) });
        var attributes = new[] { new Effect("Composure", 100, 1, 0) };
        var instructions = new[] { new Effect("Press", 100, 1, 0) };
        var combined = initial.WithEffects((attributes, instructions));
        Assert.That(combined.Attributes, Is.EqualTo(attributes));
        Assert.That(combined.Instructions, Is.EqualTo(instructions));
        Assert.That(combined.Tactics, Is.EqualTo(initial.Tactics));
        Assert.That(combined.Observations, Is.EqualTo(initial.Observations));
        Assert.That(combined.RunSha256, Is.EqualTo(Hash));
        Assert.That(new Evidence(Hash).WithEffects((attributes, instructions)).Tactics, Is.Null);
    }

    [Test]
    public void EachStrategyNeedsOneHundredGamesAndNoSingleStrategyMayExceedSixtyPercent()
    {
        int[] levels = { 25, 50, 75 };
        var data = (from f in Enumerable.Range(0, 3) from m in levels from p in levels
                    select new Strategy($"{f}/{m}/{p}", 100, 60)).ToArray();
        Criterion Evaluate() => Criteria.AdditionalChecks(Sample(Result(0, 0)),
            new Evidence(Hash, Tactics: data)).Single(c => c.Key == "tactics");
        Assert.That(Evaluate().Passed, Is.True);
        data[0] = data[0] with { Wins = 61 };
        Assert.That(Evaluate().Status, Is.EqualTo("verfehlt"));
        data[0] = data[0] with { Trials = 99, Wins = 50 };
        Assert.That(Evaluate().Status, Is.EqualTo("offen"));
    }

    [Test]
    public void MissingEvidenceBlocksTheReportAndMismatchedEvidenceIsRejected()
    {
        var run = Sample(Result(0, 0));
        var report = Criteria.Evaluate(run, Hash);
        Assert.That(report.Passed, Is.False);
        foreach (var key in new[] { "review", "attributes", "instructions", "tactics", "scenes", "strengthJump" })
            Assert.That(report.Criteria.Single(x => x.Key == key).Status, Is.EqualTo("offen"));
        Assert.Throws<InvalidDataException>(() => Criteria.Evaluate(run, Hash, new Evidence(new string('B', 64))));
        var text = Reports.Format(new Evaluation(run, report, null));
        Assert.That(text, Does.Contain("gesperrt").And.Contain("Soll | Ist | Abweichung"));
    }

    [Test]
    public void MeasurementValidationRejectsWrongScheduleLostPatternsAndMissingHashes()
    {
        var game = Result(1, 0);
        RunFiles.Validate(Sample(game));
        Assert.Throws<InvalidDataException>(() => RunFiles.Validate(Sample(game, game)));
        Assert.Throws<InvalidDataException>(() => RunFiles.Validate(Sample(game with { TraceHash = "" })));
        Assert.Throws<InvalidDataException>(() => RunFiles.Validate(Sample(game with
            { Home = game.Home with { Patterns = Array.Empty<string>() } })));
    }

    [Test]
    public void ComparisonRequiresIdenticalInputsAndReportsChangedTracesWithoutAveraging()
    {
        Evaluation Evaluate(Run run) => new(run, Criteria.Evaluate(run, Hash), null);
        var origin = Sample(Result(0, 0), Result(0, 0, 1));
        var baseline = Evaluate(origin);
        string b = new('B', 64);
        var candidate = Evaluate(Sample(Result(0, 0), Result(2, 0, 1) with { TraceHash = b }) with { BuildSha256 = b });
        var report = Comparison.Between(baseline, candidate);
        Assert.That(report.Passed, Is.False);
        Assert.That(report.ChangedTraces, Is.EqualTo(1));
        Assert.That(report.FirstChangedSeed, Is.EqualTo(9));
        Assert.That(report.Differences.Single(c => c.Key == "goals").Change, Is.EqualTo(1));
        var repeat = Comparison.Between(baseline, baseline);
        Assert.That(repeat.IdenticalTraces, Is.True);
        Assert.That(repeat.SameBuild, Is.True);
        Assert.That(repeat.Passed, Is.False);
        Assert.Throws<InvalidDataException>(() => Comparison.Between(baseline, Evaluate(origin with { Seed = 9 })));
        Assert.Throws<InvalidDataException>(() => Comparison.Between(baseline, Evaluate(origin with { DataSha256 = b })));
        Assert.Throws<InvalidDataException>(() => Comparison.Between(baseline, Evaluate(Sample(Result(0, 0)))));
    }
}
