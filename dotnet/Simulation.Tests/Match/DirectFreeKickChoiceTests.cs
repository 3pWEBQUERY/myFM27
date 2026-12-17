using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der Pass führt schräg an der Mauer vorbei. Nur die Position des
        // fünften Verteidigers, des Empfängers oder die Schussstärke variiert.
        private MatchEvent DirectChoice(int side, int wing, int forward = 7000, int across = 5000,
            bool blocked = false, bool active = true, bool specialist = false,
            bool wall = true, bool movingIntoLane = false, int distance = 22000)
        {
            var game = Game(271);
            var taker = game.Players[side * 11 + 7];
            var mate = game.Players[side * 11 + 9];
            int dir = taker.Direction;
            int origin = side == 0 ? 105000 - distance : distance;
            void At(MatchPlayer p, int dx, int dy)
            {
                p.Active = true;
                p.X = p.TargetX = origin + dir * dx;
                p.Y = p.TargetY = 34000 + wing * dy;
                p.VX = p.VY = p.Speed = 0;
            }
            foreach (var p in game.Players) p.Active = false;
            At(taker, 0, 0);
            taker.Boost(PlayerAttribute.FreeKicks, (specialist ? 20 : 6) - taker.Skill(PlayerAttribute.FreeKicks));
            taker.Boost(PlayerAttribute.Decisions, 20);
            At(mate, forward, across);
            mate.Active = active;
            int start = (1 - side) * 11;
            At(game.Players[start], distance - 1800, 0);
            if (wall)
                for (int i = 1; i <= 4; i++) At(game.Players[start + i], 9250, (2 * i - 5) * 360);
            var marker = game.Players[start + 5];
            At(marker, blocked ? 3500 : 9250, blocked ? 2500 : -9800);
            if (movingIntoLane)
            {
                At(marker, 6100, 8500);
                marker.VY = -wing * 300;
            }
            game.SetScene(taker.Index, Restart.DirectFreeKick);
            game.Step();
            var kick = game.Events.Single(e => e.Kind is EventKind.Shot or EventKind.Pass);
            Assert.That(kick.Restart, Is.EqualTo(Restart.DirectFreeKick));
            Assert.That(kick.PlayerId, Is.EqualTo(taker.PersonId));
            if (kick.Kind == EventKind.Pass)
            {
                Assert.That(kick.TargetId, Is.EqualTo(mate.PersonId));
                Assert.That((kick.EndX, kick.EndY), Is.EqualTo((mate.X, mate.Y)));
            }
            return kick;
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(0, -1)]
        [TestCase(1, -1)]
        public void FreeKickUsesTheUnmarkedRunnerAroundTheWall(int side, int wing)
        {
            Assert.That(DirectChoice(side, wing).Action, Is.EqualTo(MatchAction.Foot));
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(0, -1)]
        [TestCase(1, -1)]
        public void FreeKickRejectsBlockedClosingAndOffsideOptions(int side, int wing)
        {
            Assert.That(DirectChoice(side, wing, blocked: true).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, movingIntoLane: true).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, forward: 9251).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, forward: 9250).Action, Is.EqualTo(MatchAction.Foot));
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(0, -1)]
        [TestCase(1, -1)]
        public void FreeKickRequiresAVisibleActiveReceiverAndABetterAngleOrRange(int side, int wing)
        {
            var shot = DirectChoice(side, wing, forward: -7000);
            Assert.That(shot.Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, active: false).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, across: 18000).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, forward: -13000).EndY, Is.EqualTo(shot.EndY));
        }

        [TestCase(0, 1)]
        [TestCase(1, -1)]
        public void FreeKickSpecialistCanPreferTheShotToAMarginalGain(int side, int wing)
        {
            Assert.That(DirectChoice(side, wing, specialist: true).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, specialist: false).Action, Is.EqualTo(MatchAction.Foot));
        }

        [TestCase(0, -1)]
        [TestCase(1, 1)]
        public void ShortFreeKickValuesAnOpenPassMoreWhenTheWallIsInTheWay(int side, int wing)
        {
            Assert.That(DirectChoice(side, wing, forward: 4700, distance: 18000, wall: false,
                specialist: true).Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(DirectChoice(side, wing, forward: 4700, distance: 18000,
                specialist: true).Action, Is.EqualTo(MatchAction.Foot));
        }
    }
}
