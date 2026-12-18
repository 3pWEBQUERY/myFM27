using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        private static int DiveWidth(MatchPlayer k, int age, int height, bool penalty = false)
        {
            var b = Incoming(k, 0, height);
            b.Age = age;
            Assert.That(Keeping.CanReach(k, b, penalty, BallPhysics.Tick, 0, out var contact), Is.True);
            return contact.Reach;
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void AShortDiveCannotCoverBothTheWaistAndTheGrassAtFullWidth(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int knee = 3 * k.Profile.HeightCm;
            int width = DiveWidth(k, 8, knee);
            int low = DiveWidth(k, 8, 110);
            TestContext.Progress.WriteLine($"Flug 400 ms · Knie {width} mm · Boden {low} mm");
            var b = Incoming(k, side * (width - 10), 110);
            b.Age = 8;
            var rng = new SimulationRandom(793);
            Assert.That(Keeping.TrySave(k, b, false, rng), Is.EqualTo(SaveResult.Miss));
            Assert.That(rng.State, Is.EqualTo(793UL));
            Assert.That((b.Y, b.Age, b.VX), Is.EqualTo((k.Y + side * (width - 10), 8, -600 * direction)));
            b.Y = k.Y + side * low;
            Assert.That(Keeping.TrySave(k, b, false, rng), Is.Not.EqualTo(SaveResult.Miss));
        }

        [TestCase(1, false)]
        [TestCase(1, true)]
        [TestCase(-1, false)]
        [TestCase(-1, true)]
        public void LowerHandsNeedMoreTimeButALongFlightAllowsFullExtension(int direction, bool penalty)
        {
            var k = DiagonalKeeper(direction);
            int knee = 3 * k.Profile.HeightCm;
            // Nach 450 ms erreicht dieser Keeper aus dem freien Spiel
            // bereits die volle Streckung bei halber Kniehöhe. Eine
            // Stufe früher sind alle drei Reichweiten unterscheidbar.
            int age = penalty ? 9 : 8;
            int low = DiveWidth(k, age, 110, penalty);
            int middle = DiveWidth(k, age, (knee + 110) / 2, penalty);
            int upright = DiveWidth(k, age, knee, penalty);
            TestContext.Progress.WriteLine($"Schritte {age} · Strafstoss {penalty} · Boden {low} mm · Mitte {middle} mm · Knie {upright} mm");
            Assert.That(low, Is.LessThan(middle));
            Assert.That(middle, Is.LessThan(upright));
            Assert.That(DiveWidth(k, age, knee + 1, penalty), Is.EqualTo(upright));
            Assert.That(DiveWidth(k, 30, 110, penalty), Is.EqualTo(DiveWidth(k, 30, knee, penalty)));
            Assert.That(DiveWidth(k, 30, 110, penalty), Is.GreaterThan(low));
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void AHardShotAtTheFingertipsCannotBeCaughtWithBothHands(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int edge = DiveWidth(k, 16, 850);
            int caught = 0, central = 0;
            var rng = new SimulationRandom(298);
            for (int i = 0; i < 160; i++)
            {
                var b = Incoming(k, side * (edge - 5), 850);
                b.Age = 16;
                b.VX = -direction * 1150;
                var result = Keeping.TrySave(k, b, false, rng);
                Assert.That(result, Is.Not.EqualTo(SaveResult.Miss));
                if (result == SaveResult.Caught) caught++;
                else Assert.That(b.VY * side, Is.Positive);
                b = Incoming(k, 0, 850);
                b.Age = 16;
                b.VX = -direction * 1150;
                if (Keeping.TrySave(k, b, false, rng) == SaveResult.Caught) central++;
            }
            TestContext.Progress.WriteLine($"Fänge von 160 · mittig {central} · Fingerspitzen {caught}");
            Assert.That(central, Is.Positive);
            Assert.That(caught, Is.Zero);
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void HoldingTheBallDependsOnItsSpeedAndRoomForTheSecondHand(int direction, int side)
        {
            var k = DiagonalKeeper(direction);
            int width = DiveWidth(k, 16, 850);
            int Caught(int speed, int reserve)
            {
                int count = 0;
                var rng = new SimulationRandom(120);
                for (int i = 0; i < 320; i++)
                {
                    var b = Incoming(k, side * (width - reserve), 850);
                    b.Age = 16;
                    b.VX = -speed * direction;
                    if (Keeping.TrySave(k, b, false, rng) == SaveResult.Caught) count++;
                }
                return count;
            }

            int slow = Caught(400, 50), medium = Caught(650, 50), hard = Caught(900, 50);
            int partial = Caught(900, BallPhysics.Radius + k.Profile.HeightCm);
            int supported = Caught(900, BallPhysics.Radius + 2 * k.Profile.HeightCm);
            Assert.That(slow, Is.GreaterThan(medium));
            Assert.That(medium, Is.Positive);
            Assert.That(hard, Is.Zero);
            Assert.That(partial, Is.GreaterThan(hard).And.LessThan(supported));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void FootOfTheKeeperAndInterceptionOfAPassRemainAvailable(int direction)
        {
            var k = DiagonalKeeper(direction);
            var b = Incoming(k, 0, 110);
            b.Age = 1;
            Assert.That(Keeping.CanReach(k, b, false, BallPhysics.Tick, 0, out var early), Is.True);
            Assert.That(early.Reach, Is.EqualTo(DiveWidth(k, 1, 850)));
            foreach (var action in new[] { MatchAction.Foot, MatchAction.Cross, MatchAction.Dribble })
            {
                b.Action = action;
                b.Age = 10;
                b.Z = 110;
                Assert.That(Keeping.CanReach(k, b, false, BallPhysics.Tick, 0, out var low), Is.True);
                b.Z = 850;
                Assert.That(Keeping.CanReach(k, b, false, BallPhysics.Tick, 0, out var high), Is.True);
                Assert.That(low.Reach, Is.EqualTo(high.Reach));
            }
        }
    }
}
