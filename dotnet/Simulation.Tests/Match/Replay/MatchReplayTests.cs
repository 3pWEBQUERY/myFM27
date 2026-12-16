using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void CommandCopiesProtectTheOriginalPlanFromLaterChanges()
        {
            var plan = new TeamPlan { Formation = 2, Press = 71 };
            var command = new MatchCommand(0, 1, plan);
            var copy = command.Copy();
            plan.Press = 1;
            command.Plan.Press = 13;
            Assert.That(copy.Plan.Press, Is.EqualTo(71));
            Assert.That((copy.Tick, copy.Side, copy.Slot, copy.Substitute), Is.EqualTo((0, 1, -1, -1)));
            var swap = new MatchCommand(123, 0, 10, 24).Copy();
            Assert.That(swap.Plan, Is.Null);
            Assert.That((swap.Tick, swap.Side, swap.Slot, swap.Substitute), Is.EqualTo((123, 0, 10, 24)));
        }

        [Test]
        public void InvalidCommandsCannotReachTheReplay()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(-1, 1, 0, 11));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, -1, new TeamPlan()));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 2, 1, 11));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 0, -1, 11));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 0, 11, 11));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 0, 0, 10));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 0, 0, 25));
            Assert.Throws<ArgumentNullException>(() => new MatchCommand(0, 1, null!));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchCommand(0, 1, new TeamPlan { Width = 101 }));
        }

        [Test]
        public void ReplayPreservesSetupAndAllCommandsWithoutSerialisingFrames()
        {
            var setup = new MatchSetup(ulong.MaxValue, 3, 1)
            {
                Knockout = true,
                Neutral = true,
                Rain = true,
                Surface = PitchSurface.Wet,
                HomeCoach = false,
                Home = new TeamPlan { Formation = 2, Tempo = 67 },
                Away = new TeamPlan { Mentality = 91 }
            };
            var game = Data.Value.Create(setup);
            var command = new MatchCommand(600, 0, new TeamPlan
            {
                Formation = 1,
                Mentality = 10,
                Tempo = 20,
                Width = 30,
                Passing = 40,
                Risk = 50,
                Press = 60,
                Line = 70,
                Tackling = 80,
                TimeWasting = 90
            });
            game.Queue(command);
            game.Queue(new MatchCommand(600, 1, 3, 15));
            game.Queue(new MatchCommand(54000, 0, 9, 24));
            var record = game.Record();
            command.Plan.Tempo = 0;
            setup.Home.Mentality = 100;
            Assert.That(record.Length, Is.LessThan(256));
            Assert.That(game.Record(), Is.EqualTo(record));
            var replay = MatchEngine.Replay(Data.Value, record);
            Assert.That(replay.Tick, Is.Zero);
            Assert.That(replay.Record(), Is.EqualTo(record));
            Assert.That(Game().Record(), Is.Not.EqualTo(record));
            TestContext.Progress.WriteLine($"ME-04 · Taktikwechsel und zwei Wechsel · {record.Length} Bytes");
        }

        [Test]
        public void AReplayRequiresTheSameStartingWorldAndRules()
        {
            var original = Data.Value;
            var record = original.Create(22).Record();
            var world = original.World;
            var otherStart = new World(world.Tables, WorldStart.New(world.Seed), world.Size,
                world.Season, world.Random.State, CareerRecords.Empty);
            string directory = Path.Combine(AppContext.BaseDirectory, "Data");
            var sameSeed = MatchFactory.FromWorld(otherStart, directory);
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(sameSeed, record));

            var rows = File.ReadAllLines(Path.Combine(directory, "MatchRules.txt"));
            int ruleIndex = Array.FindIndex(rows, r => r.StartsWith("rules|", StringComparison.Ordinal));
            var values = rows[ruleIndex].Split('|');
            values[1] = values[1] == "45" ? "40" : "45";
            rows[ruleIndex] = string.Join("|", values);
            var shorterMatch = new MatchFactory(world, rows, original.RoleText);
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(shorterMatch, record));
        }

        [Test]
        public void ReplayRejectsCorruptionAndUnknownLayoutsEvenWithAnUpdatedChecksum()
        {
            var game = Game();
            game.Queue(new MatchCommand(35, 0, 2, 16));
            var record = game.Record();
            var bytes = SaveContainer.Decode(record, out int version);
            Assert.That(version, Is.EqualTo(1));
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(Data.Value,
                SaveContainer.Encode(bytes, version + 1)));
            record[^1] ^= 1;
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(Data.Value, record));
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(Data.Value,
                SaveContainer.Encode(bytes[..^1], version)));
            foreach (int i in new[] { 0, 4, 12, 13, 14, bytes.Length - 3, bytes.Length - 2, bytes.Length - 1 })
            {
                bytes[i] ^= 0x80;
                Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(Data.Value,
                    SaveContainer.Encode(bytes, version)), $"Byte {i}");
                bytes[i] ^= 0x80;
            }
            Array.Resize(ref bytes, bytes.Length + 1);
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(Data.Value, SaveContainer.Encode(bytes, version)));
        }
    }
}
