using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        // 4CF, Flanke im Spiel 175 unmittelbar vor Schritt 10333.
        // Noch gut sechs Schritte bis zum Keeper, knapp 15 bis zur Linie.
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void LowCrossPlaneIsProtectedBeforeTheGoalLineComesInRange(int direction, int wing)
        {
            int X(int distance) => direction == 1 ? distance : 105000 - distance;
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = X(2959); k.Y = 34000 + wing * 1681;
            k.VX = direction * 55; k.VY = -wing * 20;
            k.FacingX = direction * 984; k.FacingY = wing * 179;
            var b = new MatchBall
            {
                X = X(5013), Y = 34000 + wing * 5596, Z = 345,
                VX = -direction * 337, VY = -wing * 272, VZ = 22, Age = 50, Action = MatchAction.Cross
            };
            Keeping.Position(k, b);
            Assert.That(k.TargetX, Is.EqualTo(k.X));
            Assert.That(wing * (k.TargetY - 34000), Is.EqualTo(5596 - 272 * 2054 / 337));
            Assert.That((b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Age),
                Is.EqualTo((X(5013), 34000 + wing * 5596, 345, -direction * 337, -wing * 272, 22, 50)));
        }

        [TestCase(1, 0, true)]
        [TestCase(-1, 0, true)]
        [TestCase(1, 1, false)]
        [TestCase(-1, 1, false)]
        public void LowCrossPlaneHorizonEndsAtTheKeeper(int direction, int extra, bool cover)
        {
            int X(int distance) => direction == 1 ? distance : 105000 - distance;
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = X(2400); k.Y = 35000;
            var b = new MatchBall
            {
                X = X(2400 + 14 * 400 + extra), Y = 37300, Z = 110,
                VX = -direction * 400, VY = -100, Age = 34, Action = MatchAction.Cross
            };
            Keeping.Position(k, b);
            Assert.That(k.TargetX == k.X && k.TargetY == 35900, Is.EqualTo(cover));
        }
    }

    public sealed partial class FullMatchTests
    {
        // 4CF, Spiel 287. Um 64599 sah der Keeper die Flanke zum letzten Mal.
        // Beim nächsten Entscheid läuft sie ungesehen weiter oder wurde abgelenkt.
        [TestCase(0, false)]
        [TestCase(0, true)]
        [TestCase(1, false)]
        [TestCase(1, true)]
        public void LowCrossPlaneUsesOnlyTheLastSighting(int side, bool deflected)
        {
            var g = Game();
            g.SetSceneFlight((1 - side) * 11 + 7);
            var k = g.Players[side * 11];
            foreach (var p in g.Players) p.Active = p == k;
            int d = k.Direction;
            int X(int distance) => d == 1 ? distance : 105000 - distance;
            k.X = k.TargetX = X(2556); k.Y = k.TargetY = 35613;
            k.Boost(PlayerAttribute.Anticipation, 9 - k.Skill(PlayerAttribute.Anticipation));
            k.FacingX = 1000 * d; k.FacingY = 0;
            var b = g.Ball;
            b.X = X(13146); b.Y = 42875; b.Z = 479;
            b.VX = -d * 533; b.VY = -255; b.VZ = -388;
            b.Age = 33; b.Action = MatchAction.Cross;
            k.Vision.Observe(k, g.Players, b, -1, 1 - side, 0);
            k.NextThink = 10;
            k.FacingX = -1000 * d;
            if (deflected) { b.Action = MatchAction.Clear; b.VY = 200; }
            for (int i = 0; i < 10; i++) g.Step();
            Assert.That(k.Vision.Ball.SeenAt, Is.Zero);
            Assert.That(k.Vision.Ball.Known, Is.True);
            Assert.That(k.TargetX, Is.EqualTo(X(2556)));
            Assert.That(k.TargetY, Is.EqualTo(42875 - 255 * 10 - 255 * (13146 - 533 * 10 - 2556) / 533));
        }
    }
}
