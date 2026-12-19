using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        // 4CF, Szene 287. Beim Rückwärtslaufen weist die Körperachse
        // zum eigenen Tor. Nur der zuletzt gesehene Flug ist bekannt.
        private MatchPlayer WatchLowDelivery(int direction, int wing, int elapsed = 10,
            bool deflected = false, bool outgoing = false, bool wide = false)
        {
            int X(int distance) => direction == 1 ? distance : 105000 - distance;
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.Boost(PlayerAttribute.Anticipation, 9 - k.Skill(PlayerAttribute.Anticipation));
            k.X = X(3243); k.Y = 34000 + wing * 1869;
            k.FacingX = 907 * direction; k.FacingY = 419 * wing;
            var b = new MatchBall
            {
                X = X(13146), Y = 34000 + wing * 8875, Z = 479, VZ = -388,
                VX = (outgoing ? 533 : -533) * direction, VY = (wide ? -50 : -255) * wing,
                Action = MatchAction.Cross, Age = 33
            };
            var players = new MatchPlayer[22];
            players[k.Index] = k;
            k.Vision.Observe(k, players, b, -1, 1 - k.Side, 1);
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(1));
            k.Vision.NextScan = 130;
            k.X = X(2556); k.Y = 34000 + wing * 3613;
            k.VX = -22 * direction; k.VY = -29 * wing;
            k.FacingX = -1000 * direction; k.FacingY = -37 * wing;
            b.X = X(deflected ? 1800 : 8670);
            b.Y = 34000 + (deflected ? -2400 : 6763) * wing;
            b.Z = 1001;
            k.Vision.Observe(k, players, b, -1, 1 - k.Side, 1 + elapsed);
            return k;
        }

        [TestCase(1, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, -1)]
        public void LowCrossVisionFollowsApproachingGoalBoundBall(int direction, int wing)
        {
            var k = WatchLowDelivery(direction, wing);
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(11));
            Assert.That(k.Vision.Height, Is.EqualTo(1001));
            Assert.That(k.FacingX, Is.EqualTo(-1000 * direction));
        }

        [TestCase(1, 1)]
        [TestCase(-1, -1)]
        public void LowCrossVisionUsesOnlyRecentSightOfAThreat(int direction, int wing)
        {
            var k = WatchLowDelivery(direction, wing, deflected: true);
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(k.Vision.Height, Is.EqualTo(479));
            Assert.That(WatchLowDelivery(direction, wing, 13).Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(WatchLowDelivery(direction, wing, outgoing: true).Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(WatchLowDelivery(direction, wing, wide: true).Vision.Ball.SeenAt, Is.EqualTo(1));
        }
    }
}
