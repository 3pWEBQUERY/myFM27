using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void KeeperDoesNotLeaveThePathOfARollingCrossBoundForTheGoal(int direction, int side)
        {
            var keeper = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            int goal = direction == 1 ? 0 : MatchMath.LengthMm;
            keeper.X = goal + direction * 1200;
            keeper.Y = 34000 + side * 3000;
            var ball = new MatchBall
            {
                X = goal + direction * 4800, Y = keeper.Y, Z = 110,
                VX = -direction * 400, Age = 40, Action = MatchAction.Cross
            };
            Keeping.Position(keeper, ball);
            Assert.That(keeper.TargetY, Is.EqualTo(keeper.Y));
            Assert.That(keeper.TargetX, Is.EqualTo(keeper.X));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void KeeperCoversTheIntersectionWithTheIncomingLowCross(int side)
        {
            var keeper = Keeper();
            var ball = new MatchBall
            {
                X = 4800, Y = 34000 + side * 3900, Z = 720,
                VX = -400, VY = -side * 100, VZ = -20, Age = 35, Action = MatchAction.Cross
            };
            // Die Flanke erreicht die Ebene des Keepers nach neun Schritten.
            // Seitlich liegt der Schnittpunkt bei 3900 − 9 × 100 mm.
            Keeping.Position(keeper, ball);
            Assert.That(keeper.TargetY, Is.EqualTo(34000 + side * 3000));
        }

        [Test]
        public void LowCrossMovingAwayFromGoalDoesNotPinTheKeeperToThePost()
        {
            var keeper = Keeper();
            keeper.Y = 37000;
            var ball = new MatchBall
            {
                X = 4800, Y = keeper.Y, Z = 110, VX = 400, Age = 40, Action = MatchAction.Cross
            };
            Keeping.Position(keeper, ball);
            Assert.That(keeper.TargetY, Is.LessThan(keeper.Y));
        }
    }
}
