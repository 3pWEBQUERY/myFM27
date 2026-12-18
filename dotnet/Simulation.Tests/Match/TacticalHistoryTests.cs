using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static void ReleaseForHistory(MatchPlayer player, bool shot = false, int duration = 20,
            int target = 24000, Restart restart = Restart.None, ShotKind kind = ShotKind.Placed)
        {
            player.X = player.Direction == 1 ? 78000 : 27000;
            player.Y = player.Direction == 1 ? 30000 : 38000;
            player.Action = shot ? MatchAction.Shoot : MatchAction.Lead;
            player.AimX = player.Direction == 1 ? 90000 : 15000;
            player.AimY = player.Direction == 1 ? target : 68000 - target;
            player.Attack.Record(player, 60, 60 - duration, restart, shot ? kind : ShotKind.None);
        }

        private TacticalHistory FirstPass(int side = 0)
        {
            var p = Game().Players[side * 11 + 9];
            ReleaseForHistory(p);
            ReleaseForHistory(p, true, target: 31000);
            return TacticalHistory.Capture(side + 1, new[] { p });
        }

        [TestCase(0, 0)]
        [TestCase(0, 1)]
        [TestCase(1, 0)]
        [TestCase(1, 1)]
        public void HistoryFollowsThePersonThroughChangesOfEnds(int before, int after)
        {
            var history = TacticalHistory.Parse(FirstPass(before).ToString());
            var setup = before == after ? new MatchSetup(8) : new MatchSetup(8, 2, 1);
            if (after == 0) setup.HomeHistory = history;
            else setup.AwayHistory = history;
            var g = Data.Value.Create(setup);
            var p = g.Players[after * 11 + 9];
            int d = p.Direction;
            p.X = 52500 + d * 25500;
            p.Y = 34000 - d * 4000;
            Assert.That(p.Attack.PreparedPass(p, 1), Is.True);
            Assert.That(p.Attack.NewLane(p, 1, p.X + 2000 * d, 34000 - 3500 * d), Is.True);
            Assert.That(p.Attack.NewLane(p, 1, p.X + 2000 * d, 34000 - 3501 * d), Is.False);
            Assert.That(p.Attack.NewLane(p, 1, p.X - 2000 * d, 34000), Is.False);
            Assert.That(p.Attack.SameCorner(p, 1, 34000 - 3000 * d), Is.True);
            Assert.That(p.Attack.SameCorner(p, 1, 34000 + 3000 * d), Is.False);
            var other = g.Players[after * 11 + 8];
            other.X = p.X;
            other.Y = p.Y;
            Assert.That(other.Attack.PreparedPass(other, 1), Is.False);
            p.Direction = -d;
            p.X = 105000 - p.X;
            p.Y = 68000 - p.Y;
            Assert.That(p.Attack.PreparedPass(p, 100000), Is.True);
            p.X += d * 12000;
            Assert.That(p.Attack.PreparedPass(p, 100000), Is.True);
            p.X += d;
            Assert.That(p.Attack.PreparedPass(p, 100000), Is.False);
        }

        [Test]
        public void HistoryExpiresAfterOneFixtureAndCurrentComparableReleaseWins()
        {
            var p = Data.Value.Create(new MatchSetup(8) { HomeHistory = FirstPass() }).Players[9];
            var expired = TacticalHistory.Capture(1, new[] { p });
            Assert.That(expired.ClubId, Is.EqualTo(1));
            Assert.That(expired.ToString(), Is.EqualTo(TacticalHistory.Capture(1, Array.Empty<MatchPlayer>()).ToString()));
            ReleaseForHistory(p, duration: 19, target: 34000);
            Assert.That(p.Attack.PreparedPass(p, 61), Is.False);
            Assert.That(p.Attack.NewLane(p, 61, 92000, 24000), Is.True);
            Assert.That(p.Attack.NewLane(p, 61, 92000, 34000), Is.False);
            Assert.That(p.Attack.PreparedPass(p, 6061), Is.True);
            ReleaseForHistory(p, true, target: 37000);
            Assert.That(p.Attack.SameCorner(p, 61, 37000), Is.True);
            Assert.That(p.Attack.SameCorner(p, 61, 31000), Is.False);
        }

        [Test]
        public void HistoryIgnoresKeepersRestartsHeadersAndResult()
        {
            var g = Game();
            ReleaseForHistory(g.Players[0]);
            ReleaseForHistory(g.Players[1], restart: Restart.Corner);
            ReleaseForHistory(g.Players[2], true, kind: ShotKind.Header);
            ReleaseForHistory(g.Players[3], true, restart: Restart.Penalty);
            Assert.That(TacticalHistory.Capture(1, g.Players.Take(11)).ToString(),
                Is.EqualTo(TacticalHistory.Capture(1, Array.Empty<MatchPlayer>()).ToString()));
            ReleaseForHistory(g.Players[8]);
            ReleaseForHistory(g.Players[9]);
            var snapshot = TacticalHistory.Capture(1, g.Players.Take(11));
            string text = snapshot.ToString();
            Assert.That(TacticalHistory.Capture(1, g.Players.Take(11).Reverse()).ToString(), Is.EqualTo(text));
            ReleaseForHistory(g.Players[8], true);
            Assert.That(snapshot.ToString(), Is.EqualTo(text));
            Assert.That(TacticalHistory.Capture(1, g.Players.Take(11)).ToString(), Is.Not.EqualTo(text));
        }

        [Test]
        public void HistoryRejectsIncorrectClubAndNonCanonicalEncoding()
        {
            var history = FirstPass();
            Assert.That(TacticalHistory.Parse(""), Is.SameAs(TacticalHistory.Empty));
            Assert.Throws<ArgumentException>(() => Data.Value.Create(new MatchSetup(0) { AwayHistory = history }));
            Assert.Throws<ArgumentException>(() => Data.Value.Create(new MatchSetup(0) { HomeHistory = null }));
            string text = history.ToString();
            foreach (string broken in new[] { text + " ", text[..^4], text + "AAAA", "AA==", "--", new string('B', 5000) })
                Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(broken));
            var bytes = Convert.FromBase64String(text);
            bytes[0]++;
            Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(Convert.ToBase64String(bytes)));
        }

        [Test]
        public void HistoryTracksStarterAndSubstituteSeparately()
        {
            var factory = Data.Value;
            int[] roster = factory.Lineup(1, 0);
            int sub = Array.FindIndex(roster, 11, id => factory.World.Person(id).Profile.PrimaryPosition != Position.Goalkeeper);
            var reserve = new MatchPlayer(3, factory.World.Person(roster[sub]).Profile, roster[sub]) { Direction = 1 };
            ReleaseForHistory(reserve);
            var setup = new MatchSetup(42) { HomeHistory = TacticalHistory.Capture(1, new[] { reserve }) };
            var g = factory.Create(setup);
            var starter = g.Players[3];
            starter.X = 78000;
            starter.Y = 30000;
            Assert.That(starter.Attack.PreparedPass(starter, 1), Is.False);
            ReleaseForHistory(starter, true);
            g.Queue(new MatchCommand(0, 0, 3, sub));
            g.Step();
            var replacement = g.Players[3];
            Assert.That(replacement.PersonId, Is.EqualTo(reserve.PersonId));
            replacement.X = 78000;
            replacement.Y = 30000;
            Assert.That(replacement.Attack.PreparedPass(replacement, 1), Is.True);
            Assert.That(replacement.Attack.SameCorner(replacement, 1, 31000), Is.False);
            ReleaseForHistory(replacement);
            // Die KI kann später weitere Auswechslungen vornehmen.
            var players = g.Players.Take(11).Append(starter).ToHashSet();
            while (!g.Finished)
            {
                g.Step();
                for (int i = 0; i < 11; i++) players.Add(g.Players[i]);
            }
            var next = g.NextHistory(0);
            Assert.That(next.ToString(), Is.EqualTo(TacticalHistory.Capture(1, players).ToString()));
        }

        [Test]
        public void HistoryTravelsWithTheRecordingAndFastMode()
        {
            var first = Game();
            Assert.Throws<InvalidOperationException>(() => first.NextHistory(0));
            SaveContainer.Decode(first.Record(), out int original);
            Assert.That(original, Is.EqualTo(1));
            first.Run();
            Assert.Throws<ArgumentOutOfRangeException>(() => first.NextHistory(2));
            var setup = new MatchSetup(43, 2, 1) { AwayHistory = first.NextHistory(0), HomeHistory = first.NextHistory(1) };
            var game = Data.Value.Create(setup);
            setup.HomeHistory = TacticalHistory.Empty;
            byte[] record = game.Record();
            var raw = SaveContainer.Decode(record, out int version);
            Assert.That(version, Is.EqualTo(2));
            var replay = MatchEngine.Replay(Data.Value, record);
            Assert.That(replay.Record(), Is.EqualTo(record));
            var full = game.Run();
            Assert.That(replay.Run(true).TraceHash, Is.EqualTo(full.TraceHash));
            for (int side = 0; side < 2; side++)
                Assert.That(replay.NextHistory(side).ToString(), Is.EqualTo(game.NextHistory(side).ToString()));
            raw[^5] ^= 1;
            Assert.Throws<InvalidDataException>(() => MatchEngine.Replay(Data.Value, SaveContainer.Encode(raw, version)));
        }
    }
}
