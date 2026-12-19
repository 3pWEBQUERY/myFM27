using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        private static int SupportedCatches(MatchPlayer k, int side, int width, int height, int depth, int speed)
        {
            var rng = new SimulationRandom(298);
            int count = 0;
            for (int i = 0; i < 160; i++)
            {
                var b = Incoming(k, side * width, height, depth);
                b.VX = -k.Direction * speed;
                var result = Keeping.TrySave(k, b, false, rng);
                Assert.That(result, Is.Not.EqualTo(SaveResult.Miss));
                if (result == SaveResult.Caught) count++;
            }
            return count;
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void SaveSupportUsesDepthAtTheContactPoint(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int width = DiveWidth(k, 24, 850) * 55 / 100;
            int plane = SupportedCatches(k, side, width, 850, 0, 900);
            int front = SupportedCatches(k, side, width, 850, 450, 900);
            int soft = SupportedCatches(k, side, width, 850, 450, 400);
            TestContext.Progress.WriteLine($"Breite {width} mm · Fänge von 160 · Ebene {plane} · vorne {front} · langsam {soft}");
            Assert.That(plane, Is.Positive);
            Assert.That(soft, Is.Positive);
            Assert.That(front, Is.Zero);
            var beyond = Incoming(k, side * width, 850, 460);
            beyond.VX = -direction * 900;
            Assert.That(Keeping.TrySave(k, beyond, false, new SimulationRandom(298)), Is.EqualTo(SaveResult.Miss));
            var b = Incoming(k, side * width, 850, 450);
            b.VX = -direction * 900;
            Assert.That(Keeping.TrySave(k, b, false, new SimulationRandom(298)), Is.EqualTo(SaveResult.Parried));
            var exit = BallExit.None;
            for (int t = 0; t < 12 && exit == BallExit.None; t++) exit = BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(exit, Is.EqualTo(direction > 0 ? BallExit.LeftEnd : BallExit.RightEnd));
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void SaveSupportAlsoUsesTheHeightAboveShoulder(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int shoulder = k.Profile.HeightCm * 8;
            int ceiling = k.Profile.JumpReachCm * 10 + 365;
            int height = shoulder + (ceiling - shoulder) / 4;
            int width = DiveWidth(k, 24, shoulder) * 54 / 100;
            int level = SupportedCatches(k, side, width, shoulder, 432, 900);
            int high = SupportedCatches(k, side, width, height, 432, 900);
            TestContext.Progress.WriteLine($"Höhe {height} mm · Fänge von 160 · Schulter {level} · hoch {high}");
            Assert.That(level, Is.Positive);
            Assert.That(high, Is.Zero);
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void SaveSupportEndsAtLastReachableMillimetre(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int shoulder = k.Profile.HeightCm * 8;
            foreach (int depth in new[] { 0, 90, 330, 432, 450, 539 })
            foreach (int height in new[] { 850, shoulder, shoulder + 71, shoulder + 297 })
            {
                if (!Keeping.CanReach(k, Incoming(k, 0, height, depth), false, BallPhysics.Tick, 0, out var c))
                    continue;
                bool Reachable(int width) => Keeping.CanReach(k, Incoming(k, width * side, height, depth),
                    false, BallPhysics.Tick, 0, out _);
                Assert.That(Reachable(c.SupportWidth), Is.True);
                Assert.That(Reachable(c.SupportWidth + 1), Is.False);
            }
        }
    }
}
