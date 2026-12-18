using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        private MatchPlayer DiagonalKeeper(int direction)
        {
            var k = Player(direction == 1 ? 0 : 11, Position.Goalkeeper);
            k.X = direction == 1 ? 1500 : 103500;
            k.Boost(PlayerAttribute.Handling, 20);
            return k;
        }

        private static MatchBall Incoming(MatchPlayer k, int width, int height, int depth = 0) =>
            new MatchBall
            {
                X = k.X + k.Direction * depth, Y = k.Y + width, Z = height,
                VX = -600 * k.Direction, Age = 24, Action = MatchAction.Shoot
            };

        private static int WidthAtShoulder(MatchPlayer k, int side)
        {
            // Reichweite in Zentimeterschritten messen, ohne die interne
            // Reaktions- oder Sprungformel in den Test zu übernehmen.
            for (int offset = 10; offset <= 4000; offset += 10)
            {
                var b = Incoming(k, side * offset, k.Profile.HeightCm * 8);
                if (Keeping.TrySave(k, b, false, new SimulationRandom(20)) == SaveResult.Miss)
                    return offset - 10;
            }
            throw new AssertionException("Seitliche Reichweite überschreitet die Messstrecke.");
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void FullLateralDiveCannotAlsoReachAnUpperCorner(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int edge = WidthAtShoulder(k, side);
            Assert.That(edge, Is.InRange(2500, 3550));
            var b = Incoming(k, side * edge, 2250);
            var rng = new SimulationRandom(20);
            var result = Keeping.TrySave(k, b, false, rng);
            TestContext.WriteLine($"Seitlich {edge} mm, Höhe 2250 mm, Ergebnis {result}");
            Assert.That(result, Is.EqualTo(SaveResult.Miss));
            Assert.That((b.X, b.Y, b.Z, b.VX, b.Age), Is.EqualTo((k.X, k.Y + side * edge, 2250, -600 * direction, 24)));
            Assert.That(rng.State, Is.EqualTo(20UL));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void FullyOutstretchedForwardSaveCannotSimultaneouslyReachAnUpperCorner(int direction)
        {
            var k = DiagonalKeeper(direction);
            var shoulder = Incoming(k, 0, k.Profile.HeightCm * 8, 540);
            var high = Incoming(k, 0, 2250, 540);
            Assert.That(Keeping.TrySave(k, shoulder, false, new SimulationRandom(20)), Is.Not.EqualTo(SaveResult.Miss));
            Assert.That(Keeping.TrySave(k, high, false, new SimulationRandom(20)), Is.EqualTo(SaveResult.Miss));
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void PartialDiagonalDivesAndCentralHighSavesRemainPossible(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int edge = WidthAtShoulder(k, side);
            int shoulder = k.Profile.HeightCm * 8;
            int top = k.Profile.JumpReachCm * 10 + 365;
            SaveResult Save(int lateral, int height) =>
                Keeping.TrySave(k, Incoming(k, side * lateral, height), false, new SimulationRandom(20));
            Assert.That(Save(edge, 930), Is.Not.EqualTo(SaveResult.Miss));
            Assert.That(Save(edge + 10, shoulder), Is.EqualTo(SaveResult.Miss));
            Assert.That(Save(0, top), Is.Not.EqualTo(SaveResult.Miss));
            Assert.That(Save(0, top + 1), Is.EqualTo(SaveResult.Miss));
            Assert.That(Save(edge / 2, (shoulder + top) / 2), Is.Not.EqualTo(SaveResult.Miss));
        }
    }
}
