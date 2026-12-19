using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        // Partie 44, Ecke in Schritt 109982. Gespiegelt aus Sicht des Torhüters.
        private static MatchBall LongCorner(int direction, int side) => new MatchBall
        {
            X = direction == 1 ? 1400 : 103600, Y = 34000 - side * 24128, Z = 5659,
            VX = direction * 115, VY = side * 827, VZ = 331, Age = 11, Action = MatchAction.Cross
        };

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void KeeperStartsForReachableCornerBeforeTheBallEntersTheBox(int direction, int side)
        {
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = direction == 1 ? 1342 : 103658;
            k.VX = -143 * direction;
            k.FacingX = direction * 1000;
            var b = LongCorner(direction, side);
            var pose = (k.X, k.Y, k.VX, k.VY, k.FacingX, k.Sprint, k.Exertion, k.Fatigue, k.Distance);
            var flight = (b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Age, b.Spin);
            Keeping.Position(k, b);
            Assert.That((k.X, k.Y, k.VX, k.VY, k.FacingX, k.Sprint, k.Exertion, k.Fatigue, k.Distance), Is.EqualTo(pose));
            Assert.That((b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Age, b.Spin), Is.EqualTo(flight));
            Assert.That(direction * (k.TargetX - k.X), Is.GreaterThan(2900));
            var random = new SimulationRandom(47);
            for (int step = 1; step <= 34; step++)
            {
                Motion.Step(k);
                b.Age++;
                Assert.That(BallPhysics.Step(b, PitchSurface.Dry), Is.EqualTo(BallExit.None));
                if (Keeping.TrySave(k, b, false, random) == SaveResult.Miss) continue;
                Assert.That(step, Is.InRange(33, 34));
                Assert.That(b.Z, Is.GreaterThan(2050));
                return;
            }
            Assert.Fail("Der Ball erreicht den Kopfballpunkt vor den Händen.");
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void LateKeeperWithMomentumTowardsThePostStaysGoalSide(int direction, int side)
        {
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = direction == 1 ? 429 : 104571;
            k.Y = 34000 - side * 926;
            k.VX = -36 * direction;
            k.VY = -134 * side;
            k.FacingX = direction * 1000;
            var b = LongCorner(direction, side);
            for (int i = 0; i < 11; i++) { b.Age++; BallPhysics.Step(b, PitchSurface.Dry); }
            Keeping.Position(k, b);
            Assert.That(Math.Min(k.TargetX, 105000 - k.TargetX), Is.InRange(950, 3000));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void KeeperLeavesAFarCrossOutsideTheGoalAreaToTheDefence(int direction)
        {
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = direction == 1 ? 2200 : 102800;
            var b = LongCorner(direction, 1);
            b.VX = direction * 310;
            Keeping.Position(k, b);
            Assert.That(Math.Min(k.TargetX, 105000 - k.TargetX), Is.LessThanOrEqualTo(3000));
        }
    }
}
