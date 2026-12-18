using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class WorldTests
    {
        [Test]
        public void MediumSaveContinuesFromTheExactGeneratorState()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "world-" + Guid.NewGuid().ToString("N") + ".fls");
            try
            {
                var time = Stopwatch.StartNew();
                WorldSave.Save(path, world);
                long saved = time.ElapsedMilliseconds;
                long length = new FileInfo(path).Length;
                time.Restart();
                var loaded = WorldSave.Load(path, rules);
                long elapsed = time.ElapsedMilliseconds;
                var raw = WorldSave.Payload(world);
                Assert.That(length, Is.LessThan(raw.Length));
                Assert.That(length, Is.LessThanOrEqualTo(60000000));
                Assert.That(loaded.Fingerprint(), Is.EqualTo(world.Fingerprint()));
                Assert.That(loaded.Start.IsStandard, Is.True);
                Assert.That(loaded.RandomState, Is.Not.EqualTo(world.Seed));
                var original = new SimulationRandom(world.RandomState);
                var resumed = loaded.Random;
                for (int i = 0; i < 1000; i++)
                    Assert.That(rules.Names.Person("de", resumed), Is.EqualTo(rules.Names.Person("de", original)));
                TestContext.Progress.WriteLine($"Standardwelt inkl. Regeln und Prüfung {generationMs} ms, speichern {saved} ms, " +
                    $"laden inkl. Prüfung {elapsed} ms, roh {raw.Length} Bytes, komprimiert {length} Bytes.");
            }
            finally { File.Delete(path); }
        }

        [Test]
        public void SavingAgainAfterFurtherDrawsDoesNotRewindTheSimulation()
        {
            var sample = new WorldGenerator(rules).Generate(WorldStart.New(99), size: DatabaseSize.Small);
            var random = sample.Random;
            var expected = new SimulationRandom(random.State);
            for (int i = 0; i < 111; i++)
            {
                random.NextUInt64();
                expected.NextUInt64();
            }
            var loaded = WorldSave.Decode(WorldSave.Encode(sample), rules);
            Assert.That(loaded.Random.NextUInt64(), Is.EqualTo(expected.NextUInt64()));
            Assert.That(loaded.Random.NextUInt64(), Is.EqualTo(expected.NextUInt64()));
        }

        [Test]
        public void HistoryAndSeedSurviveRotatingAutosaves()
        {
            var sample = new WorldGenerator(rules).Generate(WorldStart.New(73), size: DatabaseSize.Small);
            var coach = sample.Persons.First(p => p.Job == Occupation.Coach);
            sample.Records.SetCoach(coach.Id, coach.ClubId, 1, 0);
            sample.Records.AddMatch(0, 1, 1, 2, 1, 0, 8437);
            sample.Records.AddMessage(0, 1, 3, coach.Id);
            string folder = Path.Combine(AppContext.BaseDirectory, "rotation-" + Guid.NewGuid().ToString("N"));
            try
            {
                var autosaves = new AutosaveRotation(folder, 3);
                Assert.That(WorldSave.TryAutosave(sample, autosaves, AutosaveInterval.Monthly, sample.Season.Day.AddDays(-1)), Is.True);
                var loaded = WorldSave.Load(Directory.GetFiles(folder).Single(), rules);
                Assert.That(loaded.Start.IsStandard, Is.False);
                Assert.That(loaded.Fingerprint(), Is.EqualTo(sample.Fingerprint()));
                Assert.That(loaded.Records.CoachId, Is.EqualTo(coach.Id));
                Assert.That(loaded.Records.HistoryFor(1).Matches.Single().Seed, Is.EqualTo(8437));
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }

        [Test]
        public void VersionOneWithoutHistoryMigratesAndUnknownVersionsAreRejected()
        {
            var payload = WorldSave.Payload(world);
            using var history = new MemoryStream();
            using (var writer = new BinaryWriter(history, System.Text.Encoding.UTF8, true)) CareerRecords.Empty.Write(writer);
            var old = payload[..^(int)history.Length];
            var loaded = WorldSave.Decode(SaveContainer.Encode(old, 1), rules);
            Assert.That(loaded.Fingerprint(), Is.EqualTo(world.Fingerprint()));
            SaveContainer.Decode(WorldSave.Encode(loaded), out int version);
            Assert.That(version, Is.EqualTo(2));
            Assert.Throws<InvalidDataException>(() => WorldSave.Decode(SaveContainer.Encode(Array.Empty<byte>(), 3), rules));
        }

        [Test]
        public void TruncatedPayloadBadReferencesAndTrailingDataFailEvenWithValidChecksum()
        {
            var sample = new WorldGenerator(rules).Generate(WorldStart.New(9), size: DatabaseSize.Small);
            byte[] data = WorldSave.Payload(sample);
            void Reject(byte[] model) => Assert.Throws<InvalidDataException>(() =>
                WorldSave.Decode(SaveContainer.Encode(model, 2), rules));
            Reject(data[..^1]);
            Reject(data.Append((byte)99).ToArray());
            sample.Records.SetCoach(1, 1, 1, 0);
            Reject(WorldSave.Payload(sample));
            var damaged = WorldSave.Encode(world);
            damaged[damaged.Length / 2] ^= 1;
            Assert.Throws<InvalidDataException>(() => WorldSave.Decode(damaged, rules));
        }

        [Test]
        public void RandomlyDamagedContentIsEitherRejectedOrAValidWorldThatSavesUnchanged()
        {
            var sample = new WorldGenerator(rules).Generate(WorldStart.New(9), size: DatabaseSize.Small);
            int coach = sample.Persons.First(p => p.Job == Occupation.Coach).Id, player = sample.Teams[0].PlayerIds[3];
            sample.Records.SetCoach(coach, 1, 3, 100);
            int match = sample.Records.AddMatch(3, 1, 1, 2, 2, 1, 99);
            sample.Records.AddEvent(match, 10, 1, player, RecordedAction.Pass, 100, 100, RecordedResult.Success);
            sample.Records.AddTransfer(2, player, 2, 1, 1000);
            sample.Records.AddMessage(1, 1, 5, coach);
            byte[] payload = WorldSave.Payload(sample);
            Assert.That(WorldSave.Decode(payload, 2, rules).Fingerprint(), Is.EqualTo(sample.Fingerprint()));

            // Kopf, Tabellenanfang und Karriereverlauf werden häufiger getroffen als die Personenmasse.
            int[] edges = { -1, int.MaxValue, int.MinValue, 0, 1, 255, 256, 65535, 65536, 0x7fffff00 };
            var random = new SimulationRandom(1);
            int accepted = 0, rejected = 0;
            for (int run = 0; run < 200; run++)
            {
                var copy = (byte[])payload.Clone();
                for (int changes = random.NextInt(1, 4); changes > 0; changes--)
                {
                    int region = random.NextInt(0, 4);
                    int at = region == 0 ? random.NextInt(0, 64) : region == 1 ? random.NextInt(0, 40000)
                        : region == 2 ? random.NextInt(copy.Length - 200, copy.Length) : random.NextInt(0, copy.Length - 4);
                    if (random.NextInt(0, 4) == 0 && at <= copy.Length - 4)
                        BinaryPrimitives.WriteInt32LittleEndian(copy.AsSpan(at), edges[random.NextInt(0, edges.Length)]);
                    else copy[at] = (byte)random.NextInt(0, 256);
                }
                if (random.NextInt(0, 10) == 0) Array.Resize(ref copy, random.NextInt(0, copy.Length));
                World loaded;
                try
                {
                    loaded = WorldSave.Decode(copy, 2, rules);
                }
                catch (InvalidDataException)
                {
                    rejected++;
                    continue;
                }
                accepted++;
                Assert.That(WorldSave.Payload(loaded).AsSpan().SequenceEqual(copy), Is.True, $"Lauf {run}");
            }
            TestContext.Out.WriteLine($"Beschädigte Spielstände: {rejected} abgelehnt, {accepted} als gültige Welt geladen und bytegleich gespeichert.");
            Assert.That(rejected, Is.GreaterThan(100));
            Assert.That(accepted, Is.GreaterThan(0));
        }
    }
}
