using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class BallPhysicsTests
    {
        private static MatchBall Ball(int x = 52500, int y = 34000, int z = 110,
            int vx = 0, int vy = 0, int vz = 0, int spin = 0)
            => new MatchBall { X = x, Y = y, Z = z, VX = vx, VY = vy, VZ = vz, Spin = spin };

        [TestCase(-1)]
        [TestCase(1)]
        public void GoalRequiresEveryMillimetreOfTheBallToCrossTheLine(int direction)
        {
            int end = direction > 0 ? 105000 : 0;
            var ball = Ball(x: end - direction * 500, vx: direction * 610);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(BallExit.None));
            Assert.That(ball.X, Is.EqualTo(end + direction * 110));
            var goal = direction > 0 ? BallExit.RightGoal : BallExit.LeftGoal;
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(goal));
            Assert.That(direction * (ball.X - end), Is.GreaterThan(110));
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.Not.EqualTo(goal));
        }

        [TestCase(-1, 1000, 34000, "LeftGoal")]
        [TestCase(1, 1000, 34000, "RightGoal")]
        [TestCase(-1, 500, 34000, "LeftGoal")]
        [TestCase(1, 500, 34000, "RightGoal")]
        [TestCase(-1, 1000, 40000, "LeftEnd")]
        [TestCase(1, 1000, 28000, "RightEnd")]
        public void GroundContactAtFullCrossingPreservesFirstExit(int dir, int distance, int y, string expected)
        {
            int end = dir > 0 ? 105000 : 0;
            var ball = Ball(end + dir * (111 - distance), y, 110 + distance / 5, dir * 1000, vz: -188);
            Span<BallPhysics.Segment> path = stackalloc BallPhysics.Segment[BallPhysics.MaxSegments];
            var exit = BallPhysics.Step(ball, PitchSurface.Dry, path, out int count);
            Assert.That(exit.ToString(), Is.EqualTo(expected));
            Assert.That(count, Is.EqualTo(1));
            Assert.That(path[0].Duration, Is.EqualTo(BallPhysics.Tick * distance / 1000));
            Assert.That((ball.X, ball.Z), Is.EqualTo((end + dir * 111, 110)));
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void LandingAtTheTouchlineReportsTheExitInTheSameStep(int dir)
        {
            int edge = dir > 0 ? 68000 : 0;
            var ball = Ball(y: edge - dir * 889, z: 310, vy: dir * 1000, vz: -188);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Wet), Is.EqualTo(BallExit.Touchline));
            Assert.That(ball.Y, Is.EqualTo(edge + dir * 111));
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void GroundContactOneMillimetreBeforeFullCrossingStillBounces(int dir)
        {
            int end = dir > 0 ? 105000 : 0;
            var ball = Ball(x: end - dir * 889, z: 310, vx: dir * 999, vz: -188);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Poor), Is.EqualTo(BallExit.None));
            Assert.That(ball.X, Is.EqualTo(end + dir * 110));
            Assert.That(ball.VZ, Is.Positive);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Poor),
                Is.EqualTo(dir > 0 ? BallExit.RightGoal : BallExit.LeftGoal));
        }

        [TestCase(85000, 34000, 110, 22000, 0, 0, "RightGoal")]
        [TestCase(6000, 34000, 110, -12000, 0, 0, "LeftGoal")]
        [TestCase(104000, 34000, 2850, 2400, 0, 0, "RightEnd")]
        [TestCase(104000, 29000, 110, 2400, 0, 0, "RightEnd")]
        [TestCase(1000, 39000, 110, -2400, 0, 0, "LeftEnd")]
        [TestCase(50000, 68000, 110, 0, 300, 0, "Touchline")]
        [TestCase(50000, 15, 110, 0, -300, 0, "Touchline")]
        [TestCase(50, 180, 110, -1500, -1200, 0, "LeftEnd")]
        [TestCase(50, 180, 110, -400, -1200, 0, "Touchline")]
        public void FirstBoundaryWinsEvenAtHighSpeed(int x, int y, int z, int vx, int vy, int vz, string exit)
        {
            var ball = Ball(x, y, z, vx, vy, vz);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry).ToString(), Is.EqualTo(exit));
        }

        [Test]
        public void UsesHeightAtCrossingEvenWhenTheFinalPointWouldBeAboveTheBar()
        {
            var ball = Ball(x: 104900, z: 1850, vx: 1900, vz: 1100);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(BallExit.RightGoal));
            Assert.That(ball.Z, Is.LessThan(2440));
        }

        [TestCase(0, 30280, 300, -2500)]
        [TestCase(0, 37720, 300, -2500)]
        [TestCase(105000, 30280, 300, 2500)]
        [TestCase(105000, 37720, 300, 2500)]
        [TestCase(0, 34000, 2500, -2500)]
        [TestCase(105000, 34000, 2500, 2500)]
        [TestCase(105000, 30280, 2500, 2500)]
        public void SweptContactReflectsFromPostsAndBarBeforeTheEndLine(int end, int y, int z, int vx)
        {
            var ball = Ball(x: end - Math.Sign(vx) * 850, y: y, z: z, vx: vx);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(BallExit.None));
            Assert.That(Math.Sign(ball.VX), Is.EqualTo(-Math.Sign(vx)));
            Assert.That(Math.Abs(ball.VX), Is.LessThan(Math.Abs(vx)));
            Assert.That(ball.X, Is.InRange(1, 104999));
        }

        [Test]
        public void GlancingCollisionDeflectsSidewaysAndCanStillGoIn()
        {
            var ball = Ball(x: 104000, y: 30438, vx: 1800);
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(BallExit.RightGoal));
            Assert.That(ball.VY, Is.GreaterThan(0));
        }

        [Test]
        public void FrameIsFiniteAndDoesNotExtendAboveOrBeyondTheGoal()
        {
            var abovePost = Ball(x: 104000, y: 30280, z: 3100, vx: 1800);
            var besideBar = Ball(x: 104000, y: 29000, z: 2500, vx: 1800);
            Assert.That(BallPhysics.Step(abovePost, PitchSurface.Dry), Is.EqualTo(BallExit.RightEnd));
            Assert.That(BallPhysics.Step(besideBar, PitchSurface.Dry), Is.EqualTo(BallExit.RightEnd));
        }

        [Test]
        public void BodyDeflectionChangesOnlyTheIncomingNormalComponent()
        {
            var ball = Ball(vx: 1000, vy: 100, vz: 50);
            BallPhysics.Deflect(ball, -150, 0, 55);
            Assert.That((ball.VX, ball.VY, ball.VZ), Is.EqualTo((-550, 100, 50)));
            BallPhysics.Deflect(ball, -150, 0, 55);
            Assert.That((ball.VX, ball.VY, ball.VZ), Is.EqualTo((-550, 100, 50)));
        }

        [Test]
        public void OnlyTrajectoryDeterminesAGoalAfterDefensiveContact()
        {
            var ball = Ball(x: 470, vx: 850);
            BallPhysics.Deflect(ball, -1000, 0, 80);
            Assert.That(ball.X, Is.EqualTo(470));
            Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(BallExit.LeftGoal));
        }

        [Test]
        public void GroundIsStableAndSlowRollsStopWithoutReversing()
        {
            var ball = Ball(vx: 2, vy: -3, spin: 12);
            for (int i = 0; i < 100; i++)
                Assert.That(BallPhysics.Step(ball, PitchSurface.Poor), Is.EqualTo(BallExit.None));
            Assert.That((ball.Z, ball.VX, ball.VY, ball.VZ), Is.EqualTo((110, 0, 0, 0)));
            Assert.That(ball.X, Is.InRange(52500, 52502));
            Assert.That(ball.Y, Is.InRange(33997, 34000));
        }

        [Test]
        public void GravityAndAirResistanceTurnALoftedBallIntoADampedBounce()
        {
            var ball = Ball(vx: 700, vz: 305);
            int apex = 110;
            int bounces = 0;
            for (int i = 0; i < 150; i++)
            {
                int previous = ball.VZ;
                BallPhysics.Step(ball, PitchSurface.Dry);
                if (previous < 0 && ball.VZ > 0) bounces++;
                apex = Math.Max(apex, ball.Z);
                Assert.That(ball.Z, Is.GreaterThanOrEqualTo(110));
                if (i == 0)
                {
                    Assert.That(ball.VZ, Is.InRange(270, 284));
                    Assert.That(ball.VX, Is.InRange(670, 699));
                }
            }
            Assert.That(apex, Is.InRange(1650, 2150));
            Assert.That(bounces, Is.InRange(1, 7));
            Assert.That((ball.Z, ball.VZ), Is.EqualTo((110, 0)));
        }

        [Test]
        public void SpinBendsTheBallSymmetricallyAndDecays()
        {
            var left = Ball(vx: 950, vz: 320, spin: -14);
            var right = Ball(vx: 950, vz: 320, spin: 14);
            var straight = Ball(vx: 950, vz: 320);
            for (int i = 0; i < 15; i++)
            {
                BallPhysics.Step(left, PitchSurface.Dry);
                BallPhysics.Step(right, PitchSurface.Dry);
                BallPhysics.Step(straight, PitchSurface.Dry);
            }
            Assert.That(straight.Y, Is.EqualTo(34000));
            Assert.That(left.Y, Is.LessThan(33600));
            Assert.That(left.Y + right.Y, Is.EqualTo(68000));
            Assert.That(left.X, Is.EqualTo(right.X));
            Assert.That(right.Spin, Is.InRange(0, 13));
        }

        [Test]
        public void SurfaceChangesBothRollingDistanceAndBounce()
        {
            static (int roll, int rebound) Speeds(PitchSurface surface)
            {
                var roll = Ball(vx: 450);
                var fall = Ball(z: 180, vz: -350);
                for (int i = 0; i < 200; i++)
                    BallPhysics.Step(roll, surface);
                BallPhysics.Step(fall, surface);
                Assert.That(roll.VX, Is.Zero);
                Assert.That(fall.VZ, Is.GreaterThan(0));
                return (roll.X, fall.VZ);
            }

            var dry = Speeds(PitchSurface.Dry);
            var wet = Speeds(PitchSurface.Wet);
            var poor = Speeds(PitchSurface.Poor);
            Assert.That(wet.roll, Is.GreaterThan(dry.roll));
            Assert.That(dry.roll, Is.GreaterThan(poor.roll));
            Assert.That(dry.rebound, Is.GreaterThan(wet.rebound));
            Assert.That(wet.rebound, Is.GreaterThan(poor.rebound));
        }
    }
}
