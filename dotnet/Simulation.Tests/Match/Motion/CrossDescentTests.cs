using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void KeeperDoesNotChargeAnOverheadPointBeforeTheCrossDescends(int direction, int side)
        {
            // Ecke bei Startwert 49 unmittelbar vor Entscheidung 58173.
            int X(int depth) => direction == 1 ? depth : 105000 - depth;
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = X(570); k.Y = 34000 - side * 806;
            k.VX = -direction * 43; k.VY = -side * 130;
            k.Boost(PlayerAttribute.CommandOfArea, 20);
            var b = new MatchBall
            {
                X = X(3399), Y = 34000 - side * 16712, Z = 7763,
                VX = direction * 145, VY = side * 760, VZ = 98,
                Age = 20, Action = MatchAction.Cross
            };
            Keeping.Position(k, b);
            Assert.That((b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Age),
                Is.EqualTo((X(3399), 34000 - side * 16712, 7763, direction * 145, side * 760, 98, 20)));
            for (int i = 0; i < 14; i++) BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(b.Z, Is.GreaterThan(6000));
            while (b.Z > 2050) BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(side * (b.Y - 34000), Is.Positive);
            // Die Flanke sinkt erst jenseits der Mitte auf Fanghöhe.
            // Auf der Torseite des späteren Kontakts den Winkel abdecken.
            Assert.That(side * (k.TargetY - 34000), Is.Positive);
            Assert.That(direction * (k.TargetX - X(0)), Is.InRange(950, 3000));
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void KeeperCannotRunAtTopSpeedFromTheFirstStepToClaimTheCross(int direction, int side)
        {
            int X(int depth) => direction == 1 ? depth : 105000 - depth;
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = X(2000); k.Y = 34000;
            k.VX = 0; k.VY = -side * 160;
            k.Boost(PlayerAttribute.CommandOfArea, 20);
            // Nach acht Schritten liegt der Ball auf der gegenüberliegenden Seite.
            var b = new MatchBall
            {
                X = X(5050), Y = 34000 - side * 1000, Z = 4300,
                VX = 0, VY = side * 360, VZ = -200, Age = 24, Action = MatchAction.Cross
            };
            Keeping.Position(k, b);
            Assert.That(direction * (k.TargetX - X(0)), Is.InRange(950, 3000));
            Assert.That(side * (k.TargetY - 34000), Is.Positive);
        }
    }
}
