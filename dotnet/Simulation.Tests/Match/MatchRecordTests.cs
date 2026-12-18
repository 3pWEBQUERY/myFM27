using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Matchaufzeichnung nach ME-04 und gleiche Partie bei gleichem Startwert und gleichen Eingaben nach QS-02.
    public sealed class MatchRecordTests
    {
        private static readonly int Minute = Pitch.TicksOfMinutes(1);
        private static string Read(string file) => File.ReadAllText(Path.Combine(MatchKit.DirectoryPath, file));

        private static MatchRules RulesFrom(string match, string tactics) =>
            new MatchRules(match, new TacticRules(tactics), new PlayerRules(Read("Positions.txt")));

        private static void AssertSameEvents(MatchEngine expected, MatchEngine actual)
        {
            Assert.That(actual.Events.Count, Is.EqualTo(expected.Events.Count));
            for (int i = 0; i < expected.Events.Count; i++)
            {
                MatchEvent a = expected.Events[i], b = actual.Events[i];
                if ((a.Tick, a.Type, a.Outcome, a.Side, a.Player, a.Other, a.Detail, a.X, a.Y, a.EndX, a.EndY, a.Value)
                    != (b.Tick, b.Type, b.Outcome, b.Side, b.Player, b.Other, b.Detail, b.X, b.Y, b.EndX, b.EndY, b.Value))
                    Assert.Fail($"Ereignis {i} weicht ab: {a.Type} in Schritt {a.Tick} gegen {b.Type} in Schritt {b.Tick}.");
            }
        }

        [Test]
        public void AReplayFromSeedAndInputsGivesExactlyTheSameMatch()
        {
            var sample = MatchKit.Sample;
            var replays = new MatchEngine[sample.Length];
            var records = sample.Select(engine => MatchRecord.Of(engine, MatchKit.Rules)).ToArray();
            Parallel.For(0, sample.Length, g => replays[g] = records[g].Replay(MatchKit.Rules));
            for (int g = 0; g < sample.Length; g++)
            {
                Assert.That(replays[g].Finished, Is.True);
                Assert.That((replays[g].HomeGoals, replays[g].AwayGoals, replays[g].Tick), Is.EqualTo((sample[g].HomeGoals, sample[g].AwayGoals, sample[g].Tick)));
                Assert.That((records[g].HomeGoals, records[g].AwayGoals, records[g].Ticks), Is.EqualTo((sample[g].HomeGoals, sample[g].AwayGoals, sample[g].Tick)));
                AssertSameEvents(sample[g], replays[g]);
                Assert.That(MatchRecord.ChecksumOf(replays[g]), Is.EqualTo(records[g].Checksum));
                Assert.That(records[g].Checksum, Has.Length.EqualTo(64));
            }
            Assert.That(records.Select(r => r.Checksum).Distinct().Count(), Is.EqualTo(sample.Length), "Jede Partie hat ihre eigene Prüfsumme.");
            Assert.That(records[0].Verify(MatchKit.Rules), Is.True);
            TestContext.Progress.WriteLine($"Prüfsumme der ersten von acht Partien: {records[0].Checksum}");
        }

        [Test]
        public void ARecordIsAFewKilobytesAndSurvivesTheRoundTrip()
        {
            var sizes = new List<int>();
            foreach (var engine in MatchKit.Sample)
            {
                var record = MatchRecord.Of(engine, MatchKit.Rules);
                byte[] bytes = record.ToBytes();
                sizes.Add(bytes.Length);
                var read = MatchRecord.FromBytes(bytes, MatchKit.Rules);
                Assert.That(read.ToBytes(), Is.EqualTo(bytes), "Lesen und erneutes Schreiben ergibt dieselben Bytes.");
                Assert.That((read.Ticks, read.HomeGoals, read.AwayGoals, read.ShootoutHome, read.ShootoutAway, read.Checksum, read.RulesFingerprint),
                    Is.EqualTo((record.Ticks, record.HomeGoals, record.AwayGoals, record.ShootoutHome, record.ShootoutAway, record.Checksum, record.RulesFingerprint)));
                MatchInput a = record.Input, b = read.Input;
                Assert.That((b.Seed, b.Pitch, b.NeedsWinner, b.CrowdPermille, b.TravelKm), Is.EqualTo((a.Seed, a.Pitch, a.NeedsWinner, a.CrowdPermille, a.TravelKm)));
                foreach (var (x, y) in new[] { (a.Home, b.Home), (a.Away, b.Away) })
                {
                    Assert.That((y.TeamId, y.Formation.Id, y.Instructions.Packed, y.AiCoach), Is.EqualTo((x.TeamId, x.Formation.Id, x.Instructions.Packed, x.AiCoach)));
                    Assert.That(y.Roles.Select(r => r.Id), Is.EqualTo(x.Roles.Select(r => r.Id)));
                    Assert.That(y.Squad.Select(p => p.PersonId), Is.EqualTo(x.Squad.Select(p => p.PersonId)));
                }
            }
            var loaded = MatchRecord.FromBytes(MatchRecord.Of(MatchKit.Sample[0], MatchKit.Rules).ToBytes(), MatchKit.Rules);
            Assert.That(loaded.Verify(MatchKit.Rules), Is.True, "Die gelesene Aufzeichnung spielt dieselbe Partie.");
            TestContext.Progress.WriteLine($"Grösse der Matchaufzeichnung in acht Partien: {sizes.Min()} bis {sizes.Max()} Bytes");
            Assert.That(sizes.Max(), Is.LessThan(8 * 1024), "Zielgrösse nach ME-04: wenige Kilobyte je Partie.");
        }

        // Eingriffe der Heimelf und der Gäste während der Partie, darunter ein Pausenwechsel und ein ungültiger Wechsel.
        private static MatchEngine WithInterventions(ulong seed, out int issued)
        {
            var tactics = MatchKit.Rules.Tactics;
            var engine = MatchKit.Engine(seed, crowd: 600, travel: 80);
            // Platz 6 ist im 4-4-2 ein zentraler Mittelfeldspieler mit zwei möglichen Rollen.
            var midfield = engine.Input.Home.Formation.Positions[6];
            int role = tactics.BallRoles.First(r => r.Allows(midfield) && r.Id != engine.Input.Home.Roles[6].Id).Id;
            do
            {
                if (engine.Period == 1 && engine.Tick == 10 * Minute) engine.Issue(MatchCommandType.SetInstruction, 0, (int)Instruction.PressIntensity, 2);
                if (engine.Period == 1 && engine.Tick == 20 * Minute) engine.Issue(MatchCommandType.SetFormation, 1, tactics.Formation("4-3-3").Id);
                if (engine.Period == 1 && engine.Tick == 30 * Minute) engine.Issue(MatchCommandType.SetRole, 0, 6, role);
                if (engine.Period == 1 && engine.Tick == 35 * Minute) engine.Issue(MatchCommandType.Substitute, 0, 15, 16);
                if (engine.Period == 2 && engine.Tick == engine.PeriodStart + 1) engine.Issue(MatchCommandType.Substitute, 0, 9, 17);
                if (engine.Period == 2 && engine.Tick == engine.PeriodStart + 20 * Minute) engine.Issue(MatchCommandType.Substitute, 1, 5, 14);
            }
            while (engine.Step());
            issued = 6;
            return engine;
        }

        [Test]
        public void InterventionsFromTheSidelineArePartOfTheRecord()
        {
            var engine = WithInterventions(31, out int issued);
            Assert.That(engine.Count(MatchEventType.Substitution), Is.EqualTo(2), "Pausenwechsel und Wechsel in der zweiten Halbzeit");
            Assert.That(engine.Count(MatchEventType.Tactic), Is.GreaterThanOrEqualTo(3));
            var record = MatchRecord.Of(engine, MatchKit.Rules);
            Assert.That(record.Input.Commands.Count, Is.EqualTo(issued), "Auch der wirkungslose Wechsel gehört zur Aufzeichnung.");
            Assert.That(record.Input.Commands.Select(c => c.Type), Is.EqualTo(new[]
            {
                MatchCommandType.SetInstruction, MatchCommandType.SetFormation, MatchCommandType.SetRole, MatchCommandType.Substitute,
                MatchCommandType.Substitute, MatchCommandType.Substitute
            }));
            var read = MatchRecord.FromBytes(record.ToBytes(), MatchKit.Rules);
            Assert.That(read.Input.Commands.Select(c => (c.Tick, c.Side, c.Type, c.A, c.B)),
                Is.EqualTo(record.Input.Commands.Select(c => (c.Tick, c.Side, c.Type, c.A, c.B))));
            var replay = read.Replay(MatchKit.Rules);
            AssertSameEvents(engine, replay);
            Assert.That(read.Verify(MatchKit.Rules), Is.True);

            // Dieselbe Partie ohne die Eingriffe verläuft anders: Sie sind eine Eingabe wie der Startwert.
            var plain = MatchKit.Engine(31, crowd: 600, travel: 80);
            plain.Run();
            Assert.That(MatchRecord.ChecksumOf(plain), Is.Not.EqualTo(record.Checksum));

            // Eingriffe, die schon mit den Eingaben feststehen, führen zur selben Partie wie die von Hand erteilten.
            var planned = MatchKit.Engine(31, crowd: 600, travel: 80, commands: record.Input.Commands);
            planned.Run();
            Assert.That(MatchRecord.ChecksumOf(planned), Is.EqualTo(record.Checksum));
            Assert.That(MatchRecord.Of(planned, MatchKit.Rules).ToBytes(), Is.EqualTo(record.ToBytes()));
        }

        [Test]
        public void AnySceneCanBeReplayedUpToItsStep()
        {
            // Die Prüfsumme des Originals an mehreren Stellen: Anpfiff, erster Schritt, mitten im Spiel, Pause, Schlussphase.
            var engine = MatchKit.Engine(32, crowd: 500, travel: 40);
            var marks = new Dictionary<int, string>();
            int halfTime = -1;
            do
            {
                if (engine.Period == 2 && halfTime < 0) halfTime = engine.Tick;
                if (engine.Tick <= 1 || engine.Tick == 7 * Minute + 13 || engine.Tick == 31 * Minute || engine.Tick == halfTime
                    || halfTime >= 0 && engine.Tick == halfTime + 40 * Minute)
                    marks[engine.Tick] = MatchRecord.ChecksumOf(engine);
            }
            while (engine.Step());
            Assert.That(marks.Count, Is.EqualTo(6));
            var record = MatchRecord.Of(engine, MatchKit.Rules);
            var ticks = marks.Keys.ToArray();
            var found = new string[ticks.Length];
            Parallel.For(0, ticks.Length, n =>
            {
                var scene = record.Replay(MatchKit.Rules, ticks[n]);
                found[n] = scene.Tick == ticks[n] ? MatchRecord.ChecksumOf(scene) : "falscher Schritt " + scene.Tick;
            });
            for (int n = 0; n < ticks.Length; n++) Assert.That(found[n], Is.EqualTo(marks[ticks[n]]), $"Schritt {ticks[n]}");
            Assert.That(record.Replay(MatchKit.Rules, int.MaxValue).Tick, Is.EqualTo(record.Ticks));
            Assert.Throws<ArgumentOutOfRangeException>(() => record.Replay(MatchKit.Rules, -1));
        }

        [Test]
        public void ARecordTakenInTheMiddleOfAMatchVerifies()
        {
            // Mitten im Spiel, unmittelbar nach einem Eingriff im selben Rechenschritt.
            var engine = MatchKit.Engine(33);
            while (engine.Tick < 12 * Minute) engine.Step();
            engine.Issue(MatchCommandType.SetInstruction, 1, (int)Instruction.Tempo, 2);
            var early = MatchRecord.Of(engine, MatchKit.Rules);
            Assert.That((early.Ticks, early.Input.Commands.Count), Is.EqualTo((12 * Minute, 1)));
            Assert.That(early.Verify(MatchKit.Rules), Is.True, "Der Eingriff im aufgezeichneten Schritt gehört zum Stand der Aufzeichnung.");

            // In der Pause, unmittelbar nach einem Pausenwechsel, der sofort ausgeführt wird.
            while (engine.Period < 2) engine.Step();
            engine.Step();
            engine.Issue(MatchCommandType.Substitute, 0, 9, 17);
            Assert.That(engine.Count(MatchEventType.Substitution), Is.EqualTo(1));
            var atBreak = MatchRecord.Of(engine, MatchKit.Rules);
            Assert.That(atBreak.Verify(MatchKit.Rules), Is.True, "Der sofort ausgeführte Pausenwechsel gehört zum Stand der Aufzeichnung.");
            var scene = atBreak.Replay(MatchKit.Rules);
            Assert.That((scene.Tick, scene.Count(MatchEventType.Substitution)), Is.EqualTo((engine.Tick, 1)));

            // Die Aufzeichnung lässt sich von dort zu Ende spielen und stimmt mit dem Original überein.
            engine.Run();
            scene.Run();
            Assert.That(MatchRecord.ChecksumOf(scene), Is.EqualTo(MatchRecord.ChecksumOf(engine)));
        }

        [Test]
        public void APlannedInterventionInTheRecordedStepIsKept()
        {
            // Eingriffe aus den Eingaben: einer genau im aufgezeichneten Schritt, einer danach.
            var commands = new[]
            {
                new MatchCommand(9 * Minute, 0, MatchCommandType.SetInstruction, (int)Instruction.Tempo, 2),
                new MatchCommand(25 * Minute, 1, MatchCommandType.SetInstruction, (int)Instruction.PressIntensity, 2)
            };
            var engine = MatchKit.Engine(34, commands: commands);
            while (engine.Tick < 9 * Minute) engine.Step();
            var record = MatchRecord.Of(engine, MatchKit.Rules);
            Assert.That(record.Input.Commands.Select(c => c.Tick), Is.EqualTo(new[] { 9 * Minute, 25 * Minute }),
                "Kein Eingriff geht verloren, auch nicht der im aufgezeichneten Schritt.");
            Assert.That(engine.Count(MatchEventType.Tactic), Is.EqualTo(1), "Im Schritt des Eingriffs ist er ausgeführt.");
            Assert.That(record.Verify(MatchKit.Rules), Is.True);
            var scene = record.Replay(MatchKit.Rules);
            engine.Run();
            scene.Run();
            Assert.That(MatchRecord.ChecksumOf(scene), Is.EqualTo(MatchRecord.ChecksumOf(engine)));
            Assert.That(engine.Count(MatchEventType.Tactic), Is.EqualTo(2));

            // Ein Eingriff vor dem Anpfiff gilt bereits im Schritt null.
            var first = MatchKit.Engine(34, commands: new[] { new MatchCommand(0, 0, MatchCommandType.SetInstruction, (int)Instruction.Tempo, 0) });
            var live = MatchKit.Engine(34);
            live.Issue(MatchCommandType.SetInstruction, 0, (int)Instruction.Tempo, 0);
            Assert.That(MatchRecord.ChecksumOf(first), Is.EqualTo(MatchRecord.ChecksumOf(live)));
            Assert.That(MatchRecord.Of(live, MatchKit.Rules).Verify(MatchKit.Rules), Is.True);
        }

        [Test]
        public void EveryInputChangesTheMatch()
        {
            var checksums = new string[5];
            Parallel.For(0, checksums.Length, n =>
            {
                var engine = new MatchEngine(MatchKit.Rules, new MatchInput(n == 1 ? 41UL : 40UL, MatchKit.Reference(1), MatchKit.Reference(2),
                    n == 2 ? PitchState.Wet : PitchState.Dry, false, n == 3 ? 900 : 0, n == 4 ? 600 : 0));
                engine.Run();
                checksums[n] = MatchRecord.ChecksumOf(engine);
            });
            Assert.That(checksums.Distinct().Count(), Is.EqualTo(5), "Startwert, Platz, Zuschauer und Anreise sind Eingaben der Partie.");
            var again = MatchKit.Engine(40);
            again.Run();
            Assert.That(MatchRecord.ChecksumOf(again), Is.EqualTo(checksums[0]), "Gleicher Startwert und gleiche Eingaben: gleiche Partie.");
        }

        [Test]
        public void ARecordIsBoundToTheRuleDataItWasPlayedWith()
        {
            string match = Read("Match.txt"), tactics = Read("Tactics.txt");
            Assert.That(MatchKit.Rules.Fingerprint, Has.Length.EqualTo(64));
            Assert.That(RulesFrom(match, tactics).Fingerprint, Is.EqualTo(MatchKit.Rules.Fingerprint));
            Assert.That(RulesFrom(match.Replace("\r", "").Replace("\n", "\r\n"), tactics.Replace("\r", "").Replace("\n", "\r\n")).Fingerprint,
                Is.EqualTo(MatchKit.Rules.Fingerprint), "Zeilenenden ändern den Fingerabdruck nicht.");
            Assert.That(match, Does.Contain("Gravity|490"));
            var heavier = RulesFrom(match.Replace("Gravity|490", "Gravity|491"), tactics);
            var renamed = RulesFrom(match, tactics + "\n# Anmerkung\n");
            Assert.That(heavier.Fingerprint, Is.Not.EqualTo(MatchKit.Rules.Fingerprint));
            Assert.That(renamed.Fingerprint, Is.Not.EqualTo(MatchKit.Rules.Fingerprint));

            var engine = MatchKit.Engine(42);
            while (engine.Tick < 3 * Minute) engine.Step();
            var record = MatchRecord.Of(engine, MatchKit.Rules);
            Assert.That(record.RulesFingerprint, Is.EqualTo(MatchKit.Rules.Fingerprint));
            var error = Assert.Throws<InvalidOperationException>(() => record.Replay(heavier));
            Assert.That(error!.Message, Does.Contain("anderen Regeldaten"));
            Assert.Throws<InvalidOperationException>(() => record.Verify(heavier));
            // Lesen lässt sich die Aufzeichnung auch mit anderen Regeldaten, abspielen nicht.
            var read = MatchRecord.FromBytes(record.ToBytes(), heavier);
            Assert.That(read.RulesFingerprint, Is.EqualTo(MatchKit.Rules.Fingerprint));
            Assert.Throws<InvalidOperationException>(() => read.Replay(heavier));
            Assert.That(read.Verify(MatchKit.Rules), Is.True);
        }

        [Test]
        public void DamagedRecordsAreRejected()
        {
            var engine = WithInterventions(35, out _);
            byte[] bytes = MatchRecord.Of(engine, MatchKit.Rules).ToBytes();
            Assert.DoesNotThrow(() => MatchRecord.FromBytes(bytes, MatchKit.Rules));

            byte[] With(int index, byte value)
            {
                var copy = (byte[])bytes.Clone();
                copy[index] = value;
                return copy;
            }
            void Rejected(byte[] data, string part)
            {
                var error = Assert.Throws<InvalidDataException>(() => MatchRecord.FromBytes(data, MatchKit.Rules), part);
                Assert.That(error!.Message, Is.Not.Empty);
            }
            Rejected(With(0, (byte)'X'), "falsche Kennung");
            Rejected(With(4, (byte)(MatchRecord.Version + 1)), "unbekannte Version");
            Rejected(With(13, 3), "Platzzustand");
            Rejected(With(14, 2), "Wahrheitswert");
            var crowded = With(15, 0xFF);
            crowded[16] = 0xFF;
            Rejected(crowded, "Auslastung über 1000 Promille");
            Rejected(With(23, 200), "unbekannte Formation");
            Rejected(With(29, 200), "unbekannte Rolle");
            Rejected(bytes.Concat(new byte[] { 0 }).ToArray(), "angehängte Daten");
            Rejected(Array.Empty<byte>(), "leer");
            for (int length = 1; length < bytes.Length; length += length < 64 ? 1 : 37)
                Rejected(bytes.Take(length).ToArray(), $"abgeschnitten nach {length} Bytes");
            Assert.Throws<ArgumentNullException>(() => MatchRecord.FromBytes(null!, MatchKit.Rules));
            Assert.Throws<ArgumentNullException>(() => MatchRecord.FromBytes(bytes, null!));

            // Jedes einzelne verfälschte Byte führt entweder zu einem Datenfehler oder zu einer lesbaren Aufzeichnung,
            // nie zu einem anderen Fehler.
            int refused = 0, readable = 0;
            for (int index = 0; index < bytes.Length; index++)
            {
                try
                {
                    MatchRecord.FromBytes(With(index, (byte)(bytes[index] ^ 0xA5)), MatchKit.Rules);
                    readable++;
                }
                catch (InvalidDataException)
                {
                    refused++;
                }
            }
            TestContext.Progress.WriteLine($"Matchaufzeichnung mit Eingriffen: {bytes.Length} Bytes; je ein verfälschtes Byte: {refused} abgelehnt, {readable} lesbar");
            Assert.That(refused + readable, Is.EqualTo(bytes.Length));
            Assert.That(refused, Is.GreaterThan(bytes.Length / 4));
        }

        [Test]
        public void ADuplicatePersonInBothSquadsIsADataError()
        {
            byte[] bytes = MatchRecord.Of(MatchKit.Engine(36), MatchKit.Rules).ToBytes();
            // Kennnummer des ersten Heimspielers auf die des ersten Gästespielers setzen.
            int profile;
            using (var stream = new MemoryStream())
            {
                using var writer = new BinaryWriter(stream);
                MatchKit.Profile(Position.Striker).Write(writer);
                writer.Flush();
                profile = (int)stream.Length;
            }
            int home = 4 + 1 + 8 + 1 + 1 + 2 + 2, squad = home + 4 + 1 + 4 + 1 + FormationShape.Slots + 1;
            int count = bytes[squad - 1], away = squad + count * (4 + profile), awaySquad = away + 4 + 1 + 4 + 1 + FormationShape.Slots + 1;
            Assert.That(BitConverter.ToInt32(bytes, squad), Is.EqualTo(100), "Erster Heimspieler der Referenzelf");
            Assert.That(BitConverter.ToInt32(bytes, awaySquad), Is.EqualTo(200), "Erster Gästespieler der Referenzelf");
            Array.Copy(bytes, awaySquad, bytes, squad, 4);
            Assert.Throws<InvalidDataException>(() => MatchRecord.FromBytes(bytes, MatchKit.Rules));
        }
    }
}
