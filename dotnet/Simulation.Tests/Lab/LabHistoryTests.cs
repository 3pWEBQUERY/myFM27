using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using FootballLegacy.MatchLab;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Lab;

[NonParallelizable]
public sealed class LabHistoryTests
{
    private readonly string previous = Directory.GetCurrentDirectory();
    private readonly string directory = Path.Combine(AppContext.BaseDirectory, "LabHistory-" + Guid.NewGuid().ToString("N"));
    private Run series = null!;

    [OneTimeSetUp]
    public void MeasureStartOfSecondRound()
    {
        Directory.CreateDirectory(directory);
        Directory.SetCurrentDirectory(directory);
        Directory.CreateDirectory(LabRunner.DirectoryName);
        foreach (var path in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Data"), "*.txt"))
            File.Copy(path, Path.Combine(LabRunner.DirectoryName, Path.GetFileName(path)));
        series = LabRunner.Measure(42, 7, 1, 2, false);
    }

    [OneTimeTearDown]
    public void CleanUp()
    {
        Directory.SetCurrentDirectory(previous);
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }

    private Dictionary<int, string> FirstRound()
    {
        var after = new Dictionary<int, string>();
        foreach (var game in series.Games.Take(6))
        {
            var memory = game.History!;
            Assert.That(memory.HomeBefore, Is.Empty);
            Assert.That(memory.AwayBefore, Is.Empty);
            after.Add(game.Input.Home, memory.HomeAfter);
            after.Add(game.Input.Away, memory.AwayAfter);
        }
        return after;
    }

    [Test]
    public void SecondRoundFollowsClubsAcrossHomeAndAwayAndCanReplayBothModes()
    {
        Assert.That(series.TacticalMemory, Is.True);
        var after = FirstRound();
        Assert.That(after.Values.All(value => value.Length > 0), Is.True);
        RunFiles.Prepare("series");
        RunFiles.Create("series", series);
        var game = RunFiles.Load("series").Run.Games[6];
        Assert.That(game.History!.HomeBefore, Is.EqualTo(after[game.Input.Home]));
        Assert.That(game.History.AwayBefore, Is.EqualTo(after[game.Input.Away]));
        var factory = MatchFactory.LoadDirectory(LabRunner.DirectoryName);
        foreach (bool fast in new[] { false, true })
        {
            var engine = game.Start(factory);
            var result = engine.Run(fast);
            Assert.That(result.TraceHash, Is.EqualTo(fast ? game.FastTraceHash : game.TraceHash));
            game.CheckEnd(engine);
            Assert.Throws<InvalidDataException>(() => series.Games[0].CheckEnd(engine));
        }
    }

    [Test]
    public void SchedulingDoesNotChangeMemoryOrMatchTraces()
    {
        var sequential = LabRunner.Measure(series.Seed, series.Games.Length, 1, 1, false);
        Assert.That(JsonSerializer.Serialize(sequential.Games), Is.EqualTo(JsonSerializer.Serialize(series.Games)));
        Evaluation Evaluate(Run run) => new(run, Criteria.Evaluate(run, run.BuildSha256), null);
        var same = Comparison.Between(Evaluate(series), Evaluate(sequential));
        Assert.That(same.IdenticalTraces, Is.True);
        Assert.That(same.ChangedStarts, Is.Zero);
        Assert.That(same.ChangedEnds, Is.Zero);
    }

    [Test]
    public void MissingStartIsNeverAnEmptyStart()
    {
        RunFiles.Prepare("partial");
        RunFiles.Create("partial", series);
        const string file = "partial/run.json";
        var json = JsonNode.Parse(File.ReadAllText(file))!;
        json["games"]![0]!["history"]!.AsObject().Remove("homeBefore");
        File.WriteAllText(file, json.ToJsonString());
        Assert.Throws<JsonException>(() => RunFiles.Load("partial"));
    }

    [Test]
    public void ProtocolAndChecksumsProtectEvenTheFinalMatch()
    {
        void Reject(Game[] games) => Assert.Throws<InvalidDataException>(() => RunFiles.Validate(series with { Games = games }));
        Reject(series.Games.Select(g => g with { History = null }).ToArray());
        var last = series.Games[^1];
        var history = last.History!;
        void RejectLast(Game game) => Reject(series.Games[..^1].Append(game).ToArray());
        RejectLast(last with { History = null });
        RejectLast(last with { History = history with { HomeAfter = history.HomeBefore } });
        RejectLast(last with { TraceHash = new string('C', 64) });
        RejectLast(last with { History = GameHistory.Create(last, "", history.AwayBefore, history.HomeAfter, history.AwayAfter) });
        RejectLast(last with { History = GameHistory.Create(last, history.HomeBefore, history.AwayBefore,
            history.AwayAfter, history.HomeAfter) });
        RejectLast(last with { History = GameHistory.Create(last, history.HomeBefore, history.AwayBefore, "", history.AwayAfter) });
        RejectLast(last with { History = GameHistory.Create(last, history.HomeBefore, history.AwayBefore, "!", history.AwayAfter) });
    }

    [Test]
    public void ValidationRequiresAnEmptyStartAtEachSeasonBoundary()
    {
        var after = FirstRound();
        Game FixtureRecord(int i, bool restart)
        {
            var game = series.Games[0] with { Input = Fixture.At(series.Seed, i) };
            string home = after[game.Input.Home], away = after[game.Input.Away];
            return game with { History = GameHistory.Create(game, restart ? "" : home, restart ? "" : away, home, away) };
        }
        var games = Enumerable.Range(0, Fixture.PerSeason + 1)
            .Select(i => FixtureRecord(i, i < 6 || i == Fixture.PerSeason)).ToArray();
        RunFiles.Validate(series with { Games = games });
        games[^1] = FixtureRecord(Fixture.PerSeason, false);
        Assert.Throws<InvalidDataException>(() => RunFiles.Validate(series with { Games = games }));
    }

    [Test]
    public void OldProtocolStaysReadableAndCrossProtocolComparisonIsDiagnosticOnly()
    {
        var independent = LabRunner.Measure(series.Seed, 1, 1, 1, false, tacticalMemory: false);
        RunFiles.Prepare("legacy");
        RunFiles.Create("legacy", independent);
        string text = File.ReadAllText("legacy/run.json");
        Assert.That(text, Does.Not.Contain("\"history\"").And.Not.Contain("\"tacticalMemory\""));
        var legacy = RunFiles.Load("legacy");
        Assert.That(legacy.Run.TacticalMemory, Is.False);
        Assert.That(legacy.Run.Games[0].TraceHash, Is.EqualTo(series.Games[0].TraceHash));
        var candidate = series with { BuildSha256 = new string('D', 64), Games = series.Games[..1] };
        var report = new Report("Test", new[] { new Criterion("goals", "Tore", "", 0, 1, 1) });
        var basis = legacy with { Report = report };
        var current = new Evaluation(candidate, report, null);
        var comparison = Comparison.Between(basis, current);
        Assert.That(comparison.SameProtocol, Is.False);
        Assert.That(comparison.Passed, Is.False);
        Assert.That(comparison.Differences.Single().Change, Is.Zero);
        Assert.That(Reports.Compare("compare", basis, current), Is.False);
        Assert.That(File.ReadAllText("compare/comparison.md"), Does.Contain("Diagnose").And.Not.Contain("Gleiche Eingaben"));
    }
}
