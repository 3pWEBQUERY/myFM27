using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        [Test]
        public void ShotsAcrossARunOrAtFullStretchAreLessPreciseThanAControlledFinish()
        {
            var striker = Player(9, Position.Striker);
            striker.X = 95000;
            striker.Y = 34000;
            long Error(int vx, int vy, int gap = 0)
            {
                striker.VX = vx;
                striker.VY = vy;
                var rng = new SimulationRandom(642);
                long error = 0;
                for (int i = 0; i < 200; i++)
                {
                    var ball = new MatchBall { X = striker.X + gap, Y = striker.Y };
                    Kicking.Kick(ball, striker, MatchAction.Shoot, 105000, 34000, 0, PitchSurface.Dry,
                        false, Restart.None, rng);
                    error += Math.Abs(10000 * ball.VY / ball.VX);
                }
                return error;
            }
            long straight = Error(260, 0);
            long across = Error(0, 260);
            Assert.That(Error(260, 0, 1100), Is.GreaterThan(straight));
            Assert.That(across, Is.GreaterThan(straight));
            Assert.That(Error(0, -260), Is.EqualTo(across));
        }

        [Test]
        public void UnreachablePassAcrossTheBoxDoesNotDrawKeeperBeyondThePost()
        {
            var keeper = Keeper();
            var ball = new MatchBall { X = 8300, Y = 37800, VX = -200, VY = 780, Action = MatchAction.Through };
            Keeping.Position(keeper, ball);
            Assert.That(keeper.TargetY, Is.InRange(34001, 37660));
            Assert.That(keeper.TargetX, Is.LessThan(4000));
            ball.Y = 34000;
            ball.VX = -700;
            ball.VY = 0;
            Keeping.Position(keeper, ball);
            Assert.That(keeper.TargetX, Is.GreaterThan(2000));
            Assert.That(keeper.TargetY, Is.EqualTo(34000));
        }

        [Test]
        public void SharpAngleDribbleKeepsTheKeeperGoalSideOfTheNearPost()
        {
            var keeper = Keeper();
            var ball = new MatchBall { X = 800, Y = 27500, Action = MatchAction.Dribble };
            Keeping.Position(keeper, ball);
            Assert.That(keeper.TargetX, Is.InRange(0, ball.X));
            Assert.That(keeper.TargetY, Is.InRange(30340, 33999));
        }

        [Test]
        public void RetreatingAtSpeedCostsLateralReachDuringTheDive()
        {
            var keeper = Keeper();
            var rng = new SimulationRandom(894);
            int Width(int vx)
            {
                keeper.VX = vx;
                for (int y = 34000; y < 38000; y += 50)
                    if (Keeping.TrySave(keeper, Shot(y, age: 9), false, rng) == SaveResult.Miss)
                        return y - 34000;
                return 4000;
            }
            int set = Width(0);
            int retreat = Width(-180);
            Assert.That(retreat, Is.Positive);
            Assert.That(retreat, Is.LessThan(set));
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void ParryDirectlyOnTheLinePushesAStraightShotOutOfTheGoal(int side)
        {
            var keeper = Keeper();
            keeper.X = 0;
            var rng = new SimulationRandom(894);
            for (int i = 0; i < 32; i++)
            {
                var ball = Shot(34000 + side * 1100, age: 11, speed: 1250);
                ball.X = 0;
                if (Keeping.TrySave(keeper, ball, true, rng) != SaveResult.Parried) continue;
                Assert.That(ball.VX, Is.Positive);
                Assert.That(ball.VY * side, Is.Positive);
                return;
            }
            Assert.Fail("Keine Abwehr auf der Linie in 32 Versuchen.");
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void FingertipDeflectionCanRunPastThePostForACorner(int side)
        {
            var keeper = Keeper();
            var rng = new SimulationRandom(894);
            for (int i = 0; i < 32; i++)
            {
                var ball = Shot(34000 + side * 2300, age: 22, speed: 1250);
                if (Keeping.TrySave(keeper, ball, false, rng) != SaveResult.Parried) continue;
                Assert.That(ball.VY * side, Is.Positive);
                Assert.That(ball.VX * ball.VX + ball.VY * ball.VY + ball.VZ * ball.VZ,
                    Is.LessThanOrEqualTo(1250 * 1250));
                BallExit exit = BallExit.None;
                for (int tick = 0; tick < 20 && exit == BallExit.None; tick++)
                    exit = BallPhysics.Step(ball, PitchSurface.Dry);
                Assert.That(exit, Is.EqualTo(BallExit.LeftEnd));
                return;
            }
            Assert.Fail("Keine seitliche Abwehr in 32 Versuchen.");
        }
    }
}
