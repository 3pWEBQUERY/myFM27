using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        [Test]
        public void ALongDiveNeedsReservesEvenWhenThereIsTimeToReact()
        {
            int Saved(int fatigue)
            {
                var k = Keeper();
                k.Fatigue = fatigue;
                var rng = new SimulationRandom(16);
                int saved = 0;
                for (int offset = 0; offset < 4000; offset += 10)
                {
                    var ball = Shot(34000 + offset, age: 25);
                    if (Keeping.TrySave(k, ball, false, rng) != SaveResult.Miss) saved++;
                }
                return saved;
            }
            Assert.That(Saved(60), Is.LessThan(Saved(0)));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ParryOfAnAlreadyRisingShotAppliesAnImpulse(int direction)
        {
            var keeper = Keeper();
            keeper.X = direction == 1 ? 2000 : 103000;
            keeper.Direction = direction;
            var ball = Shot(age: 16);
            ball.X = keeper.X;
            ball.Z = 1980;
            ball.VX = -direction * 450;
            ball.VY = 1250;
            ball.VZ = 355;
            keeper.Boost(PlayerAttribute.Handling, 1 - keeper.Skill(PlayerAttribute.Handling));
            var result = Keeping.TrySave(keeper, ball, false, new SimulationRandom(263));
            Assert.That(result, Is.EqualTo(SaveResult.Parried));
            Assert.That(ball.VX * direction, Is.GreaterThan(-450));
            Assert.That(ball.VX * ball.VX + ball.VY * ball.VY + ball.VZ * ball.VZ,
                Is.LessThanOrEqualTo(450 * 450 + 1250 * 1250 + 355 * 355));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void StrongHighShotCanBeTippedOverTheBarAtEitherEnd(int direction)
        {
            var keeper = Keeper();
            keeper.X = direction == 1 ? 2600 : 102400;
            keeper.Direction = direction;
            var rng = new SimulationRandom(263);
            for (int i = 0; i < 40; i++)
            {
                var ball = Shot(age: 13);
                ball.X = keeper.X;
                ball.Z = 2060;
                ball.VX = -direction * 1200;
                ball.VZ = -70;
                if (Keeping.TrySave(keeper, ball, false, rng) != SaveResult.Parried) continue;
                Assert.That(ball.VZ, Is.Positive);
                Assert.That(ball.VY, Is.Zero);
                Assert.That(ball.VX * ball.VX + ball.VZ * ball.VZ, Is.LessThanOrEqualTo(1200 * 1200 + 70 * 70));
                BallExit exit = BallExit.None;
                for (int tick = 0; tick < 30 && exit == BallExit.None; tick++)
                    exit = BallPhysics.Step(ball, PitchSurface.Dry);
                Assert.That(exit, Is.EqualTo(direction == 1 ? BallExit.LeftEnd : BallExit.RightEnd));
                Assert.That(ball.Z, Is.GreaterThan(2440));
                return;
            }
            Assert.Fail("Kein abgewehrter hoher Schuss in 40 Versuchen.");
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void OneHandedParryCanSteerAHardShotAwayFromTheCentre(int side)
        {
            var keeper = Keeper();
            keeper.X = 2700;
            var rng = new SimulationRandom(263);
            for (int i = 0; i < 40; i++)
            {
                var ball = Shot(34000 + side * 1080, age: 16, speed: 1100);
                ball.X = keeper.X;
                ball.Z = 740;
                if (Keeping.TrySave(keeper, ball, false, rng) != SaveResult.Parried) continue;
                Assert.That(side * ball.VY, Is.Positive);
                BallExit exit = BallExit.None;
                for (int tick = 0; tick < 60 && exit == BallExit.None; tick++)
                    exit = BallPhysics.Step(ball, PitchSurface.Dry);
                Assert.That(exit, Is.EqualTo(BallExit.LeftEnd));
                Assert.That(side * (ball.Y - 34000), Is.GreaterThan(3660));
                return;
            }
            Assert.Fail("Keine einhändige Parade in 40 Versuchen.");
        }

        [Test]
        public void KeeperHasLessSupportForLowDivingSavesThanForAnUprightCatch()
        {
            int standing = Catches(950, 1100, 900);
            Assert.That(standing, Is.Positive);
            Assert.That(Catches(110, 1100, 900), Is.LessThan(standing));
            Assert.That(Catches(110, 0, 900), Is.EqualTo(Catches(950, 0, 900)));
        }

        [Test]
        public void HighHardShotsAreHarderToHoldThanShotsAtWaistHeight()
        {
            int waist = Catches(920, 0, 1150);
            Assert.That(waist, Is.Positive);
            Assert.That(Catches(2060, 0, 1150), Is.LessThan(waist));
        }

        private int Catches(int height, int offset, int speed)
        {
            var keeper = Keeper();
            int caught = 0;
            var rng = new SimulationRandom(1377);
            for (int i = 0; i < 200; i++)
            {
                var ball = Shot(34000 + offset, age: 10, speed: speed);
                ball.Z = height;
                if (Keeping.TrySave(keeper, ball, false, rng) == SaveResult.Caught) caught++;
            }
            return caught;
        }
    }
}
