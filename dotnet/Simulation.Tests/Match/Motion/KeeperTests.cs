using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        private static MatchBall Shot(int y = 34000, int age = 12, int speed = 1050) =>
            new MatchBall { X = 1200, Y = y, Z = 800, VX = -speed, Age = age, Action = MatchAction.Shoot };

        [Test]
        public void APreparationStepHelpsOnlyWhenThereIsTimeBeforeTheShotArrives()
        {
            int Reach(int fatigue, int age, bool penalty)
            {
                var k = Keeper();
                k.Fatigue = fatigue;
                k.Reaction = 15;
                var rng = new SimulationRandom(18);
                int saved = 0;
                for (int offset = 0; offset < 4000; offset += 10)
                {
                    var ball = Shot(34000 + offset, age);
                    if (Keeping.TrySave(k, ball, penalty, rng) != SaveResult.Miss) saved++;
                }
                return saved;
            }
            Assert.That(Reach(16, 5, false), Is.GreaterThan(Reach(24, 5, false)));
            Assert.That(Reach(16, 1, false), Is.EqualTo(Reach(24, 1, false)));
            Assert.That(Reach(16, 5, true), Is.EqualTo(Reach(24, 5, true)));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ATiredKeeperNeedsLongerToReverseHisWeightBeforeDiving(int side)
        {
            int Saves(int fatigue, int velocity)
            {
                var k = Keeper();
                k.Fatigue = fatigue;
                k.VY = side * velocity;
                var random = new SimulationRandom(372);
                int touches = 0;
                for (int age = 3; age < 15; age++)
                for (int gap = 0; gap <= 3600; gap += 50)
                {
                    var b = Shot(34000 + side * gap, age);
                    if (Keeping.TrySave(k, b, false, random) != SaveResult.Miss) touches++;
                }
                return touches;
            }
            int fresh = Saves(10, 0) - Saves(10, -75);
            int tired = Saves(45, 0) - Saves(45, -75);
            Assert.That(fresh, Is.Positive);
            Assert.That(tired, Is.GreaterThan(fresh));
            Assert.That(Saves(45, 75), Is.EqualTo(Saves(45, 0)));
        }

        [Test]
        public void KeeperCoversTheNearPostAndBothGoalsBehaveSymmetrically()
        {
            var left = Keeper();
            var right = Player(11, Position.Goalkeeper);
            right.X = 105000 - left.X;
            var ball = new MatchBall { X = 18000, Y = 12000, Z = 110 };
            Keeping.Position(left, ball);
            ball.X = 105000 - ball.X;
            Keeping.Position(right, ball);
            Assert.That(left.TargetY, Is.LessThan(34000));
            Assert.That(left.TargetY, Is.EqualTo(right.TargetY));
            Assert.That(left.TargetX, Is.EqualTo(105000 - right.TargetX));
            int depth = left.TargetX;
            ball.X = 75000;
            ball.Y = 34000;
            Keeping.Position(left, ball);
            Assert.That(left.TargetX, Is.GreaterThan(depth));
            Assert.That(left.TargetY, Is.EqualTo(34000));
        }

        [Test]
        public void KeeperMovesToInterceptACrossAndClosesDownAFreeRunner()
        {
            var k = Keeper();
            var ball = new MatchBall { X = 6500, Y = 27000, Z = 2600, VY = 450, VZ = -60, Action = MatchAction.Cross };
            Keeping.Position(k, ball);
            Assert.That(k.TargetX, Is.GreaterThan(k.X));
            Assert.That(k.TargetY, Is.InRange(27001, 33999));
            Assert.That(k.Speed, Is.GreaterThan(180));
            ball.X = 8500;
            ball.Y = 34000;
            ball.Z = 110;
            ball.Action = MatchAction.Dribble;
            Keeping.Position(k, ball);
            Assert.That(k.TargetX, Is.InRange(3000, 8499));
        }

        [Test]
        public void AShotMustReachTheKeeperAndGiveHimTimeToDive()
        {
            var k = Keeper();
            var rng = new SimulationRandom(52);
            var far = Shot(39000);
            Assert.That(Keeping.TrySave(k, far, false, rng), Is.EqualTo(SaveResult.Miss));
            Assert.That((far.VX, far.VY, far.VZ, far.Age), Is.EqualTo((-1050, 0, 0, 12)));
            var high = Shot();
            high.Z = 3700;
            Assert.That(Keeping.TrySave(k, high, false, rng), Is.EqualTo(SaveResult.Miss));
            Assert.That(Keeping.TrySave(k, Shot(35300, 1), false, rng), Is.EqualTo(SaveResult.Miss));
            Assert.That(Keeping.TrySave(k, Shot(35300, 18), false, rng), Is.Not.EqualTo(SaveResult.Miss));
        }

        [Test]
        public void FastShotCrossingTheKeeperBetweenTicksIsNotSkipped()
        {
            var k = Keeper();
            var ball = Shot(speed: 1650);
            ball.X -= 790;
            var result = Keeping.TrySave(k, ball, false, new SimulationRandom(49));
            Assert.That(result, Is.Not.EqualTo(SaveResult.Miss));
            Assert.That(ball.X, Is.GreaterThanOrEqualTo(k.X));
        }

        [Test]
        public void CatchStopsTheBallWhereasPunchAndParryLeaveItInPlay()
        {
            var k = Keeper();
            var rng = new SimulationRandom(872);
            bool caught = false, punched = false, parried = false;
            for (int i = 0; i < 100; i++)
            {
                var ball = Shot(i % 3 == 1 ? 35500 : 34000, 20, i % 3 == 0 ? 220 : 1300);
                if (i % 3 == 2)
                {
                    ball.Z = 2100;
                    ball.Action = MatchAction.Cross;
                }
                var result = Keeping.TrySave(k, ball, false, rng);
                if (result == SaveResult.Miss) continue;
                Assert.That(ball.Age, Is.Zero);
                if (result == SaveResult.Caught)
                {
                    caught = true;
                    Assert.That((ball.VX, ball.VY, ball.VZ), Is.EqualTo((0, 0, 0)));
                }
                if (result == SaveResult.Punched)
                {
                    punched = true;
                    Assert.That(ball.VX, Is.GreaterThan(0));
                    Assert.That(ball.VZ, Is.GreaterThan(0));
                }
                if (result == SaveResult.Parried)
                {
                    parried = true;
                    Assert.That(ball.VY, Is.GreaterThan(0));
                }
            }
            Assert.That(caught && punched && parried, Is.True);
        }
    }
}
