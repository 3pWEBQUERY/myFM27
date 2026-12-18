using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void KeeperHoldsHisStartingDepthForAnOutswingingDelivery(int direction, int wing)
        {
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = direction == 1 ? 2200 : 102800;
            var b = new MatchBall
            {
                X = direction == 1 ? 0 : 105000, Y = 34000 - 34000 * wing,
                VX = direction * 139, VY = wing * 965, VZ = 683, Action = MatchAction.Cross
            };
            Keeping.Position(k, b);
            Assert.That(k.TargetX, Is.EqualTo(k.X));
            Assert.That(k.TargetY, Is.EqualTo(k.Y));
            Run(k, 9);
            Assert.That(k.VX, Is.Zero);
            Assert.That(k.Distance, Is.Zero);
        }

        [TestCase(0, 965, 683)]
        [TestCase(139, -965, 683)]
        [TestCase(139, 965, 0)]
        public void KeeperDoesNotWaitForABallWithoutAnIncomingArc(int vx, int vy, int vz)
        {
            var k = Keeper();
            k.X = 2200;
            var b = new MatchBall { X = 0, Y = 0, VX = vx, VY = vy, VZ = vz, Action = MatchAction.Cross };
            Keeping.Position(k, b);
            Assert.That(k.TargetX, Is.LessThan(k.X));
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void KeeperWatchesTheHighDeliveryWhileRunningAcrossItsPath(int direction, int side)
        {
            var k = TrackingKeeper(direction, side, false, 11);
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(12));
            Assert.That(k.Vision.Height, Is.EqualTo(7672));
            Assert.That(k.FacingY, Is.EqualTo(side * 1000));
        }

        [TestCase(1, 1)]
        [TestCase(-1, -1)]
        public void KeeperCannotKnowAHiddenChangeOfDirection(int direction, int side)
        {
            var k = TrackingKeeper(direction, side, true, 11);
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(k.Vision.Height, Is.EqualTo(5659));
            Assert.That(k.Vision.Ball.VY, Is.EqualTo(827 * side));
        }

        [Test]
        public void KeeperDoesNotTrackAForgottenDelivery()
        {
            var k = TrackingKeeper(1, 1, false, 100);
            Assert.That(k.Vision.Ball.Known, Is.False);
        }

        private MatchPlayer TrackingKeeper(int direction, int side, bool deflected, int elapsed)
        {
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = direction == 1 ? 1342 : 103658;
            k.Boost(PlayerAttribute.Anticipation, 20);
            k.FacingX = 0;
            k.FacingY = -side * 1000;
            var b = LongCorner(direction, side);
            var players = new MatchPlayer[22];
            players[k.Index] = k;
            k.Vision.Observe(k, players, b, -1, 1 - k.Side, 1);
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(1));
            k.Vision.NextScan = 130;
            k.FacingY = side * 1000;
            k.VY = side * 125;
            for (int i = 0; i < 11; i++) { b.Age++; BallPhysics.Step(b, PitchSurface.Dry); }
            if (deflected)
            {
                b.Y = 34000 + side * 7000;
                b.VY = -side * 95;
            }
            k.Vision.Observe(k, players, b, -1, 1 - k.Side, 1 + elapsed);
            return k;
        }
    }
}
