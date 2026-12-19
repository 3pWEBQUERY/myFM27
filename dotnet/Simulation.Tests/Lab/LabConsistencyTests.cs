using System;
using System.IO;
using System.Linq;
using FootballLegacy.MatchLab;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Lab;

public sealed class LabConsistencyTests
{
    private static readonly string Hash = new('A', 64);

    private static Run Sample(string build, string data) =>
        new(build, data, "Test", 8, 1, 0, 0, 0, new[] { LabMeasurementTests.Result(0, 0) },
            Array.Empty<Scenario>(), Array.Empty<StrengthProbe>());

    private static Evaluation Evaluate(string build, Evidence? evidence)
    {
        var run = Sample(build, Hash);
        return new Evaluation(run, Criteria.Evaluate(run, Hash, evidence), evidence);
    }

    private static Evidence Series(int attributes = 100, int instructions = 100, int tactics = 100) =>
        new(Hash, new[] { new Effect("Vision", attributes, 1, 0) },
            new[] { new Effect("Press", instructions, 1, 0) },
            new[] { new Strategy("0/25/25", tactics, 40), new Strategy("1/50/75", 100, 48) });

    [TestCase(200, 100, 100)]
    [TestCase(100, 200, 100)]
    [TestCase(100, 100, 200)]
    public void ComparisonRejectsDifferentTrialCountsForTheSameSeries(int attributes, int instructions, int tactics)
    {
        var earlier = Evaluate(Hash, Series());
        var later = Evaluate(new string('B', 64), Series(attributes, instructions, tactics));
        Assert.Throws<InvalidDataException>(() => Comparison.Between(earlier, later));
    }

    [Test]
    public void IncompleteEvidenceAllowsDiagnosisWithoutClearingTheGate()
    {
        var earlier = Evaluate(Hash, Series(tactics: 200));
        var other = new string('B', 64);
        var partial = new Evidence(Hash, Tactics: new[] { new Strategy("1/50/75", 100, 49) });
        Assert.That(Comparison.Between(earlier, Evaluate(other, null)).Passed, Is.False);
        Assert.That(Comparison.Between(earlier, Evaluate(other, partial)).Passed, Is.False);
        var reversed = partial with { Tactics = new[] { new Strategy("1/50/75", 100, 49), new Strategy("0/25/25", 200, 60) } };
        Assert.That(Comparison.Between(earlier, Evaluate(other, reversed)).Passed, Is.False);
    }

    [NonParallelizable]
    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(false, false)]
    public void ReviewImportRequiresTheRecordedBuildAndData(bool otherBuild, bool otherData)
    {
        var previous = Directory.GetCurrentDirectory();
        var path = Path.Combine(AppContext.BaseDirectory, "LabReview-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        try
        {
            Directory.SetCurrentDirectory(path);
            Directory.CreateDirectory(LabRunner.DirectoryName);
            var input = Path.Combine(LabRunner.DirectoryName, "MatchRules.txt");
            File.WriteAllText(input, "A");
            var run = Sample(otherBuild ? Hash : LabRunner.BuildDigest(), LabRunner.DataDigest());
            RunFiles.Prepare("Test");
            var original = RunFiles.Create("Test", run);
            var sample = Criteria.ReviewSample(run.Seed, run.Games.Length)
                .Select(point => new Observation(point.Match, point.Tick, false)).ToArray();
            RunFiles.Write("Test", "review.json", new Evidence(original.Report.RunSha256, Observations: sample));
            if (otherData) File.WriteAllText(input, "B");

            bool mismatch = otherBuild || otherData;
            int exit = FootballLegacy.MatchLab.Program.Main(new[] { "review", "Test" });
            Assert.That(exit, Is.EqualTo(mismatch ? 1 : 2));
            Assert.That(RunFiles.Load("Test").Evidence?.Observations?.Length, Is.EqualTo(mismatch ? null : (int?)200));
        }
        finally
        {
            Directory.SetCurrentDirectory(previous);
            Directory.Delete(path, true);
        }
    }
}
