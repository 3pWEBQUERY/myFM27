using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        public void ShortFlightLineProjectionStaysInsideTheLastSegment(int side, bool post)
        {
            int X(int x) => side == 0 ? x : 105000 - x;
            var keeper = Game().Players[(1 - side) * 11];
            keeper.X = X(104950);
            keeper.Y = 34000;
            var ball = new MatchBall
            {
                X = X(post ? 104584 : 105110), Y = post ? 30884 : 34000,
                Z = 800, VX = -keeper.Direction * (post ? 540 : 1024), VY = post ? -487 : 1, VZ = 12
            };
            var path = new BallPhysics.Segment[BallPhysics.MaxSegments];
            var exit = BallPhysics.Step(ball, PitchSurface.Dry, path, out int count);
            Assert.That(exit, Is.EqualTo(side == 0 ? BallExit.RightGoal : BallExit.LeftGoal));
            Assert.That(count, Is.EqualTo(post ? 2 : 1));
            if (post)
            {
                path[0].Apply(ball);
                Assert.That(X(ball.X), Is.EqualTo(105110));
            }
            var last = path[count - 1];
            last.Apply(ball);
            Assert.That(X(ball.X), Is.EqualTo(105111));
            var point = BallPhysics.ClosestPoint(ball, keeper, last.Duration);
            long limit = (long)point.Divisor * last.Duration / BallPhysics.Tick;
            TestContext.Progress.WriteLine($"Seite {side} · Pfosten {post} · Dauer {last.Duration} · Rückprojektion {point.Projection} · Maximum {limit}");
            Assert.That(point.Projection, Is.InRange(0L, limit));
            Assert.That(X(keeper.X + point.DX), Is.EqualTo(105110));
            Assert.That(keeper.Y + point.DY, Is.EqualTo(post ? 30410 : 34000));
        }
    }
}
