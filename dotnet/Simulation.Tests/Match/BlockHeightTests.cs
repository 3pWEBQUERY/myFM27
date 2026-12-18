using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine BlockHeightScene(int x, int y)
        {
            var game = Game();
            game.SetSceneFlight(9);
            var defender = game.Players[13];
            foreach (var p in game.Players) p.Active = p == defender;
            defender.X = defender.TargetX = x;
            defender.Y = defender.TargetY = y;
            defender.NextThink = 100;
            game.MissedControl(defender);
            return game;
        }

        // Schnelle Schüsse und freie Bälle benutzen verschiedene Wegskalen.
        // Auf der Mittelachse ist der erste Kontakt genau einen Radius entfernt.
        [TestCase(1000, 390, 200, 270)]
        [TestCase(1000, 590, -200, 390)]
        [TestCase(1000, 1350, 200, 390)]
        [TestCase(1000, 1550, -200, 250)]
        [TestCase(800, 390, 200, 270)]
        [TestCase(800, 590, -200, 390)]
        [TestCase(800, 1350, 200, 390)]
        [TestCase(800, 1550, -200, 250)]
        [TestCase(1000, 289, 200, 270)]
        [TestCase(1000, 490, 0, 390)]
        [TestCase(1000, 1450, 0, 250)]
        public void BlockHeightUsesTheFirstSurface(int speed, int height, int rise, int radius)
        {
            int axis = 50000 + speed * 7 / 10;
            var game = BlockHeightScene(axis, 34000);
            var b = game.Ball;
            b.Action = speed > 930 ? MatchAction.Shoot : MatchAction.Clear;
            b.X = 50000; b.Y = 34000; b.Z = height;
            b.VX = speed; b.VZ = rise + 12;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(13));
            Assert.That(b.X, Is.EqualTo(axis - radius));
            Assert.That(b.Z, Is.EqualTo(height + rise * (b.X - 50000) / speed));
        }

        [TestCase(390, 200, 490)]
        [TestCase(1550, -200, 1449)]
        public void BlockHeightWaitsForTheWiderSurface(int height, int rise, int expected)
        {
            var game = BlockHeightScene(50700, 34320);
            var b = game.Ball;
            b.Action = MatchAction.Shoot;
            b.X = 50000; b.Y = 34000; b.Z = height;
            b.VX = 1000; b.VZ = rise + 12;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(13));
            Assert.That(b.Z, Is.EqualTo(expected));
        }

        [Test]
        public void BlockHeightAtRisingReboundCannotUseFutureWidth()
        {
            var game = BlockHeightScene(3248, 32551);
            var b = game.Ball;
            b.Action = MatchAction.Clear;
            b.X = 2922; b.Y = 32786; b.Z = 441;
            b.VX = 38; b.VY = -612; b.VZ = 237;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(13));
            Assert.That(b.Z, Is.EqualTo(490));
        }
    }
}
