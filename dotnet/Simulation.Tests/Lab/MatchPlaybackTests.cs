using System;
using System.IO;
using System.Linq;
using FootballLegacy.Editor.MatchLab;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests.Lab;

public sealed class MatchPlaybackTests
{
    private static readonly string Data = Path.Combine(AppContext.BaseDirectory, "Data");
    private readonly string path = Path.Combine(AppContext.BaseDirectory, Guid.NewGuid() + ".flrp");

    [TearDown]
    public void DeleteRecording() => File.Delete(path);

    [Test]
    public void RestartReplaysStoredCommandsFromKickOffEvenAfterTheFileHasChanged()
    {
        var live = new MatchPlayback(Data);
        live.Restart(8, 2);
        live.Step();
        var scene = live.Frame;
        var source = MatchFactory.LoadDirectory(Data).Create(481, 3, 1);
        source.Queue(new MatchCommand(0, 0, 3, 15));
        source.Queue(new MatchCommand(700, 1, new TeamPlan { Formation = 2, Tempo = 87 }));
        File.WriteAllBytes(path, source.Record());

        var imported = live.OpenRecording(path, 1501);
        Assert.That(imported.Seeking, Is.True);
        imported.Advance(20, 64);
        Assert.That(imported.Frame.Tick, Is.EqualTo(1200));
        imported.Advance(20, 64);
        Assert.That(imported.Seeking || imported.Playing, Is.False);
        for (int i = 0; i < 1501; i++) source.Step();
        var expected = source.Query();
        Assert.That(expected.Players[3].Number, Is.EqualTo(16));
        VerifyFrame(imported.Frame, expected);

        File.WriteAllBytes(path, new byte[] { 0 });
        imported.Step();
        imported.RestartRecording(0);
        Assert.That(imported.Frame.Tick, Is.Zero);
        for (int i = 0; i < 1501; i++) imported.Step();
        VerifyFrame(imported.Frame, expected);
        Assert.That(live.Frame, Is.SameAs(scene));
        live.Step();
        Assert.That(live.Frame.Tick, Is.EqualTo(scene.Tick + 1));
    }

    [Test]
    public void BrokenMissingOrExcessiveRecordingsLeavePlaybackUntouched()
    {
        var live = new MatchPlayback(Data);
        live.TogglePlay();
        var original = live.Frame;
        Assert.Throws<FileNotFoundException>(() => live.OpenRecording(path, 0));
        File.WriteAllBytes(path, new byte[] { 1, 2, 3 });
        Assert.Throws<InvalidDataException>(() => live.OpenRecording(path, 0));
        using (var file = File.OpenWrite(path)) file.SetLength(16 * 1024 * 1024);
        Assert.Throws<InvalidDataException>(() => live.OpenRecording(path, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => live.OpenRecording(path, -1));
        Assert.Throws<InvalidOperationException>(() => live.RestartRecording(0));
        Assert.That(live.Frame, Is.SameAs(original));
        Assert.That(live.Playing, Is.True);
    }

    private static void VerifyFrame(MatchFrame actual, MatchFrame expected)
    {
        Assert.That(actual.Tick, Is.EqualTo(expected.Tick));
        Assert.That((actual.BallX, actual.BallY, actual.BallZ), Is.EqualTo((expected.BallX, expected.BallY, expected.BallZ)));
        Assert.That(actual.Players.Select(p => (p.PersonId, p.X, p.Y, p.TargetX, p.TargetY)),
            Is.EqualTo(expected.Players.Select(p => (p.PersonId, p.X, p.Y, p.TargetX, p.TargetY))));
    }
}
