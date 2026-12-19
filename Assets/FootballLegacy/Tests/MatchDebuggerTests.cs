using System.IO;
using System.Threading.Tasks;
using FootballLegacy.Editor.MatchLab;
using FootballLegacy.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace FootballLegacy.Tests
{
    public sealed class MatchDebuggerTests
    {
        private static string DirectoryPath =>
            Path.Combine(Application.streamingAssetsPath, "FootballLegacy");

        [Test]
        public async Task CompleteMatchMatchesTheIndependentTrace()
        {
            var path = DirectoryPath;
            string expected = File.ReadAllText(Path.Combine(path, "MatchReference.txt")).Trim();
            var factory = MatchFactory.LoadDirectory(path);
            var watch = Stopwatch.StartNew();
            var result = await Task.Run(() => factory.Create(42).Run());
            watch.Stop();
            Assert.That(result.TraceHash, Is.Not.Empty);
            Assert.That(result.TraceHash, Is.EqualTo(expected));
            Debug.Log($"Match Unity · Startwert 42 · {result.Home.Goals}:{result.Away.Goals} · " +
                $"{watch.ElapsedMilliseconds} ms · Verlauf {result.TraceHash}");
        }

        [Test]
        public void SingleStepsAndPlaybackAdvanceTheSameSimulation()
        {
            var replay = new MatchPlayback(DirectoryPath);
            var initial = replay.Frame;
            replay.Advance(200, 4);
            Assert.That(replay.Frame.Tick, Is.EqualTo(initial.Tick));
            replay.TogglePlay();
            replay.Advance(25, 4);
            Assert.That(replay.Frame.Tick, Is.EqualTo(initial.Tick + 2));
            replay.Step();
            Assert.That(replay.Playing, Is.False);
            var advanced = replay.Frame;
            Assert.That(advanced.Tick, Is.EqualTo(initial.Tick + 3));
            replay.Restart(42, 0);
            for (int i = 0; i < 3; i++) replay.Step();
            Assert.That(replay.Frame.BallX, Is.EqualTo(advanced.BallX));
            Assert.That(replay.Frame.BallY, Is.EqualTo(advanced.BallY));
            for (int i = 0; i < 22; i++)
            {
                Assert.That(replay.Frame.Players[i].X, Is.EqualTo(advanced.Players[i].X));
                Assert.That(replay.Frame.Players[i].Y, Is.EqualTo(advanced.Players[i].Y));
            }
            replay.Restart(42, 1);
            int endTick = replay.Frame.Tick + replay.Scenes.Ticks(0);
            replay.TogglePlay();
            for (int i = 0; i < replay.Scenes.Ticks(0); i++) replay.Advance(50, 16);
            Assert.That(replay.Frame.Tick, Is.EqualTo(endTick));
            Assert.That(replay.Ended, Is.True);
            Assert.That(replay.Playing, Is.False);
            replay.Step();
            Assert.That(replay.Frame.Tick, Is.EqualTo(endTick));
            replay.Restart(42, 0, 2, 1, 1501);
            Assert.That(replay.Seeking, Is.True);
            for (int i = 0; i < 10 && replay.Seeking; i++) replay.Advance(20, 1);
            Assert.That(replay.Seeking || replay.Playing || replay.Ended, Is.False);
            Assert.That(replay.Frame.Tick, Is.EqualTo(1501));
            int firstPlayer = replay.Frame.Players[0].PersonId;
            replay.Restart(42, 0);
            Assert.That(firstPlayer, Is.EqualTo(replay.Frame.Players[11].PersonId));
            Assert.That(replay.Frame.Tick, Is.Zero);
        }

        [Test]
        public void DebuggerExposesAllLayersPlayersAndActionScores()
        {
            var panel = new MatchDebuggerPanel(DirectoryPath);
            Assert.That(panel.Q<DropdownField>("scenario").choices.Count, Is.EqualTo(31));
            foreach (var key in new[] { "vision", "targets", "marking", "offside", "aim" })
                Assert.That(panel.Q<Toggle>(key).text, Is.Not.Empty, key);
            for (int i = 0; i < 22; i++)
                Assert.That(panel.Q<Button>($"player-{i}").text, Is.Not.Empty);
            panel.SelectPlayer(14);
            Assert.That(panel.Q<Button>("player-14").ClassListContains("selected"), Is.True);
            Assert.That(panel.Q<Button>("player-0").ClassListContains("selected"), Is.False);
            Assert.That(panel.Q<DropdownField>("player").index, Is.EqualTo(14));
            Assert.That(panel.Q<DropdownField>("speed").choices.Count, Is.GreaterThan(1));
            foreach (var key in new[] { "play", "step", "restart", "owner" })
                Assert.That(panel.Q<Button>(key).text, Is.Not.Empty, key);
            panel.Step();
            Assert.That(panel.Q<Label>("tick").text, Does.Contain("1"));
            for (int i = 0; i < 9; i++)
                Assert.That(panel.Q<Label>($"score-{i}").text, Is.Not.Empty);

            // Im Konter der Szene 1 bewertet der Ballführer auch den Abschluss.
            panel.Q<DropdownField>("scenario").index = 1;
            Assert.That(panel.Restart(), Is.True);
            panel.SelectPlayer(9);
            panel.Step();
            string shot = panel.Q<Label>($"score-{(int)MatchAction.Shoot}").text;
            Assert.That(int.TryParse(shot, out int value), Is.True, shot);
            Assert.That(value, Is.GreaterThan(-1000));

            // Wechsel des KI-Trainers ändern die Nummer am selben Platz.
            panel.Q<DropdownField>("scenario").index = 0;
            panel.Q<TextField>("startTick").value = "180000";
            Assert.That(panel.Restart(), Is.True);
            for (int i = 0; i < 150; i++) panel.Advance(20);
            var menu = panel.Q<DropdownField>("player");
            int changes = 0;
            for (int i = 0; i < 22; i++)
            {
                string number = panel.Q<Button>($"player-{i}").text;
                if (int.Parse(number) > 11) changes++;
                Assert.That(menu.choices[i], Does.EndWith(" " + number));
            }
            Assert.That(changes, Is.Positive);
        }

        [Test]
        public void RecordingCanBeReplacedRestartedAndClosedWithoutLosingTheCurrentScene()
        {
            var panel = new MatchDebuggerPanel(DirectoryPath);
            var scenario = panel.Q<DropdownField>("scenario");
            var target = panel.Q<TextField>("startTick");
            var tick = panel.Q<Label>("tick");
            var error = panel.Q<Label>("error");
            var recording = panel.Q<Label>("recordingName");
            foreach (var key in new[] { "openRecording", "closeRecording" })
                Assert.That(panel.Q<Button>(key).text, Is.Not.Empty);
            scenario.index = 2;
            Assert.That(panel.Restart(), Is.True);
            panel.Step();
            var previous = tick.text;
            var file = Path.Combine(Application.dataPath, "..", "Temp", System.Guid.NewGuid() + ".flrp");
            try
            {
                var source = MatchFactory.LoadDirectory(DirectoryPath).Create(85, 3, 2);
                File.WriteAllBytes(file, source.Record());
                Assert.That(panel.OpenRecording(""), Is.False);
                Assert.That(error.text, Is.Empty);
                target.value = "-1";
                Assert.That(panel.OpenRecording(file), Is.False);
                Assert.That(tick.text, Is.EqualTo(previous));
                target.value = "73";
                Assert.That(panel.OpenRecording(file), Is.True);
                Assert.That(recording.text, Is.EqualTo(Path.GetFileName(file)));
                Assert.That(scenario.enabledSelf, Is.False);
                Assert.That(target.enabledSelf, Is.True);
                panel.Advance(20);
                Assert.That(tick.text, Does.EndWith("73"));

                File.WriteAllBytes(file, new byte[] { 0 });
                Assert.That(panel.OpenRecording(file), Is.False);
                Assert.That(error.text, Is.Not.Empty);
                Assert.That(tick.text, Does.EndWith("73"));
                target.value = "6";
                Assert.That(panel.Restart(), Is.True);
                panel.Advance(20);
                Assert.That(error.text, Is.Empty);
                Assert.That(tick.text, Does.EndWith("6"));
                panel.TogglePlay();
                panel.Advance(100);
                Assert.That(tick.text, Does.EndWith("8"));
                panel.CloseRecording();
                panel.Advance(100);
                Assert.That(recording.text, Is.Empty);
                Assert.That(tick.text, Is.EqualTo(previous));
                Assert.That(scenario.enabledSelf, Is.True);
                Assert.That(scenario.index, Is.EqualTo(2));
                Assert.That(panel.Q<TextField>("homeId").enabledSelf, Is.False);
                Assert.That(target.value, Is.EqualTo("73"));
            }
            finally { File.Delete(file); }
        }

        [Test]
        public void InvalidSeedPreservesCurrentSceneAndAllLaboratoryScenesCanStart()
        {
            var panel = new MatchDebuggerPanel(DirectoryPath);
            panel.Step();
            var tick = panel.Q<Label>("tick");
            var seed = panel.Q<TextField>("seed");
            string previous = tick.text;
            seed.value = "-1";
            Assert.That(panel.Restart(), Is.False);
            Assert.That(tick.text, Is.EqualTo(previous));
            Assert.That(panel.Q<Label>("error").text, Is.Not.Empty);
            seed.value = "18446744073709551615";
            var home = panel.Q<TextField>("homeId");
            home.value = panel.Q<TextField>("awayId").value;
            Assert.That(panel.Restart(), Is.False);
            home.value = "1";
            var jump = panel.Q<TextField>("startTick");
            jump.value = "-1";
            Assert.That(panel.Restart(), Is.False);
            jump.value = "0";
            var scenario = panel.Q<DropdownField>("scenario");
            for (int i = 1; i < scenario.choices.Count; i++)
            {
                scenario.index = i;
                Assert.That(panel.Restart(), Is.True, scenario.value);
                Assert.That(panel.Q<Label>("error").text, Is.Empty);
            }
        }
    }
}
