using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0)]
        [TestCase(1)]
        public void PartnershipRecognisesOnlyAPartnerSlotOnTheSameSide(int side)
        {
            var p = Game().Players[11 * side + 3];
            Assert.That(p.CoordinationWith(11 * side + 4), Is.Zero);
            p.Partnership[4] = 12;
            p.Partnership[3] = 19;
            Assert.That(p.CoordinationWith(11 * side + 4), Is.EqualTo(12));
            Assert.That(p.CoordinationWith(11 * (1 - side) + 4), Is.Zero);
            Assert.That(p.CoordinationWith(-1), Is.Zero);
            Assert.That(p.CoordinationWith(p.Index), Is.Zero);
            Assert.That(p.CoordinationWith(22), Is.Zero);
        }

        [Test]
        public void PartnershipAppearsOnlyAfterPlayingTogether()
        {
            var first = Game();
            first.Run();
            var record = first.NextHistory(0);
            Assert.That(Convert.FromBase64String(record.ToString())[0], Is.EqualTo(3));
            var second = Data.Value.Create(new MatchSetup(45, 2, 1) {
                AwayHistory = TacticalHistory.Parse(record.ToString())
            });
            Assert.That(second.Players[14].CoordinationWith(15), Is.Positive);
            Assert.That(second.Players[3].CoordinationWith(4), Is.Zero);
        }

        private static string PairRecord(int first, int second, int common, int inFormation,
            int other = 0, int club = 1)
        {
            using var bytes = new System.IO.MemoryStream();
            using var w = new System.IO.BinaryWriter(bytes);
            w.Write((byte)3);
            w.Write(club);
            w.Write((byte)0);
            w.Write((byte)2);
            foreach (int id in new[] { first, second })
            {
                w.Write(id);
                w.Write((ushort)inFormation);
                w.Write((ushort)other);
                w.Write((ushort)0);
            }
            w.Write((ushort)common);
            return Convert.ToBase64String(bytes.ToArray());
        }

        [TestCase(1, 2, 0, 90)]
        [TestCase(1, 2, 90, 90)]
        [TestCase(1, 2, 540, 540)]
        public void PartnershipKeepsCanonicalMinutes(int x, int y, int together, int own)
        {
            string text = PairRecord(x, y, together, own);
            Assert.That(TacticalHistory.Parse(text).ToString(), Is.EqualTo(text));
            byte[] truncated = Convert.FromBase64String(text);
            Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(Convert.ToBase64String(truncated[..^1])));
        }

        [TestCase(1, 1, 3, 3)]
        [TestCase(2, 1, 3, 3)]
        [TestCase(0, 1, 3, 3)]
        [TestCase(1, 2, 0, 0)]
        [TestCase(1, 2, 100, 99)]
        [TestCase(1, 2, 0, 541)]
        [TestCase(1, 2, 541, 540)]
        public void PartnershipRejectsImpossibleMinutesAndDuplicateOrUnsortedIds(int x, int y, int together, int own)
        {
            Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(PairRecord(x, y, together, own)));
        }

        private MatchEngine ExperiencedPair(int shared, int trained, int other = 0)
        {
            var team = Data.Value.Lineup(1, 0);
            int a = team[3], b = team[4];
            var text = PairRecord(Math.Min(a,b), Math.Max(a,b), shared, trained, other);
            return Data.Value.Create(new MatchSetup(57) { HomeHistory = TacticalHistory.Parse(text) });
        }

        [Test]
        public void PartnershipRequiresExperienceTogetherAndFamiliarFormation()
        {
            int Value(int minutes, int formation) =>
                ExperiencedPair(minutes, formation, 540).Players[3].CoordinationWith(4);
            Assert.That(Value(0, 540), Is.Zero);
            Assert.That(Value(540, 0), Is.Zero);
            Assert.That(Value(540, 90), Is.LessThan(Value(540, 270)));
            Assert.That(Value(90, 270), Is.LessThan(Value(540, 270)));
            var g = ExperiencedPair(540, 540);
            int score = g.Players[3].CoordinationWith(4);
            Assert.That(score, Is.InRange(1, 20));
            Assert.That(g.Players[4].CoordinationWith(3), Is.EqualTo(score));
            Assert.That(g.Players[5].CoordinationWith(3), Is.Zero);
        }

        [Test]
        public void PartnershipDependsOnBothTeamworkSkillsAndUpdatesWithFormation()
        {
            var g = ExperiencedPair(540, 540);
            var p = g.Players[3]; var q = g.Players[4];
            int before = p.CoordinationWith(4);
            p.Boost(PlayerAttribute.Teamwork, -20);
            q.Boost(PlayerAttribute.Teamwork, -20);
            g.Queue(new MatchCommand(0, 0, new TeamPlan { Width = 62 }));
            g.Step();
            Assert.That(p.CoordinationWith(4), Is.InRange(1, before-1));
            g.Queue(new MatchCommand(1, 0, new TeamPlan { Formation = 2 }));
            g.Step();
            Assert.That(p.CoordinationWith(4), Is.Zero);
            g.Queue(new MatchCommand(2, 0, new TeamPlan()));
            g.Step();
            Assert.That(p.CoordinationWith(4), Is.Positive);
        }

        [Test]
        public void PartnershipCannotTransferToSubstituteOrDismissedPlayer()
        {
            var g = ExperiencedPair(540, 540);
            var team = Data.Value.Lineup(1, 0);
            int sub = Array.FindIndex(team, 11, id => Data.Value.World.Person(id).Profile.PrimaryPosition != Position.Goalkeeper);
            var before = g.Players[3];
            g.Queue(new MatchCommand(0, 0, 3, sub));
            g.Step();
            Assert.That(g.Players[3].PersonId, Is.Not.EqualTo(before.PersonId));
            Assert.That(g.Players[3].CoordinationWith(4), Is.Zero);
            Assert.That(g.Players[4].CoordinationWith(3), Is.Zero);
            g = ExperiencedPair(540, 540);
            g.Card(g.Players[3], true);
            Assert.That(g.Players[4].CoordinationWith(3), Is.Zero);
            Assert.That(g.Players[3].CoordinationWith(4), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PartnershipStopwatchCountsOnlyOverlappingMinutesAndPreservesTheBench(int side)
        {
            var g = Game(105);
            var roster = Data.Value.Lineup(side + 1, 0);
            var clock = new PracticeClock(roster, TeamPractice.Empty);
            int slot = 11 * side + 4, first = g.Players[slot].PersonId, partner = g.Players[slot+1].PersonId;
            int replacement = roster[13];
            const int minute = 60 * MatchMath.Hertz;
            clock.Add(g.Players, side, 0, 12 * minute);
            clock.Add(g.Players, side, 0, 12 * minute);
            g.Players[slot] = new MatchPlayer(slot, Data.Value.World.Person(replacement).Profile, replacement);
            clock.Add(g.Players, side, 1, 25 * minute + 2);
            g.Players[slot+1].Active = false;
            clock.Add(g.Players, side, 1, 31 * minute - 1);
            var record = clock.Complete();
            Assert.That(record.WithFormation(first, 0), Is.EqualTo(12));
            Assert.That(record.WithFormation(replacement, 0), Is.Zero);
            Assert.That(record.WithFormation(replacement, 1), Is.EqualTo(18));
            Assert.That(record.WithFormation(partner, 1), Is.EqualTo(13));
            Assert.That(record.Shared(partner, first), Is.EqualTo(12));
            Assert.That(record.Shared(replacement, partner), Is.EqualTo(13));
            Assert.That(record.Shared(replacement, first), Is.Zero);
            var later = new PracticeClock(roster, record);
            later.Add(g.Players, side, 2, 600 * minute);
            var final = later.Complete();
            Assert.That(final.Shared(first, partner), Is.EqualTo(12));
            Assert.That(final.WithFormation(replacement, 2), Is.EqualTo(540));
            Assert.That(final.Shared(g.Players[slot-1].PersonId, replacement), Is.EqualTo(540));
            Assert.That(record.WithFormation(replacement, 2), Is.Zero);
            var changed = new PracticeClock(roster.Where(id => id != partner).ToArray(), final).Complete();
            Assert.That(changed.Shared(first, partner), Is.Zero);
        }

        [Test]
        public void PartnershipStopsAtDismissalAndSplitsFormationChanges()
        {
            var setup = new MatchSetup(11) { HomeCoach = false, AwayCoach = false };
            var g = Data.Value.Create(setup);
            const int minute = 60 * MatchMath.Hertz;
            int id = g.Players[3].PersonId, other = g.Players[4].PersonId;
            g.Queue(new MatchCommand(minute * 3, 0, new TeamPlan { Formation = 2 }));
            while (g.Tick < 7 * minute) g.Step();
            g.Card(g.Players[3], true);
            g.Run();
            var h = TacticalHistory.Parse(g.NextHistory(0).ToString()).Practice;
            Assert.That(h.WithFormation(id, 0), Is.EqualTo(3));
            Assert.That(h.WithFormation(id, 2), Is.EqualTo(4));
            Assert.That(h.Shared(id, other), Is.EqualTo(7));
        }

        [Test]
        public void PartnershipMinuteLimitAndReplayAllowTheWholeProfessionalRoster()
        {
            using var buffer = new System.IO.MemoryStream();
            using var writer = new System.IO.BinaryWriter(buffer);
            writer.Write((byte)3); writer.Write(1); writer.Write((byte)0); writer.Write((byte)25);
            for (int id = 1; id <= 25; id++)
            {
                writer.Write(id);
                for (int i = 0; i < 3; i++) writer.Write((ushort)540);
            }
            for (int i = 0; i < 300; i++) writer.Write((ushort)540);
            var text = Convert.ToBase64String(buffer.ToArray());
            Assert.That(text.Length, Is.GreaterThan(1024));
            var first = TacticalHistory.Parse(text);
            var g = Data.Value.Create(new MatchSetup(80) { HomeHistory = first });
            var replay = MatchEngine.Replay(Data.Value, g.Record());
            Assert.That(replay.Record(), Is.EqualTo(g.Record()));
            Assert.That(first.Practice.Shared(1, 25), Is.EqualTo(540));
            Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(text + "AAAA"));
        }
    }
}
