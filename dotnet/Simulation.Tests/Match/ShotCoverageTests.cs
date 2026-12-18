using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, true)]
        [TestCase(1, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 68000, true)]
        [TestCase(0, 0, false)]
        [TestCase(1, 68000, false)]
        public void ShotCoverageTracksAnAssignedRunnerWhileATeammateIntercepts(int side, int edge, bool assigned)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge);
            p.Mark = assigned ? runner.Index : -1;
            var ball = game.Ball;
            ball.Action = MatchAction.Shoot;
            ball.X = p.X + p.Direction * 1500;
            ball.Y = edge == 0 ? 25000 : 43000;
            ball.Z = 1920; ball.VZ = -180;
            ball.VX = -p.Direction * 330;
            ball.VY = edge == 0 ? 230 : -230;
            var mate = game.Players[side * 11 + 1];
            mate.X = p.X - p.Direction * 2700;
            mate.Y = edge == 0 ? 28000 : 40000;
            for (int i = 0; i < 16; i++) Motion.Face(p, ball.X, ball.Y);

            AssessCross(game, p);

            Assert.That(p.Vision.BallAction, Is.EqualTo(MatchAction.Shoot));
            Assert.That(p.Vision.Contacts[runner.Index].Known, Is.True);
            Assert.That(p.Vision.Contacts[mate.Index].Known, Is.True);
            Assert.That(p.Mark == runner.Index, Is.EqualTo(assigned));
            if (!assigned) return;
            Assert.That((runner.X - p.TargetX) * p.Direction, Is.Positive);
            Assert.That(Math.Abs(p.TargetY - runner.Y), Is.LessThan(2000));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ShotCoverageDoesNotPreventInterceptingAnImmediateShot(int side)
        {
            var (game, p, runner, _) = IncomingCorner(side, 0, wideCover: false);
            p.Mark = runner.Index;
            var ball = game.Ball;
            ball.Action = MatchAction.Shoot;
            ball.X = p.X + p.Direction * 900; ball.Y = p.Y;
            ball.VX = -p.Direction * 640; ball.VY = 0; ball.VZ = 0;
            for (int i = 0; i < 16; i++) Motion.Face(p, ball.X, ball.Y);

            AssessCross(game, p);

            Assert.That(p.Mark, Is.EqualTo(-1));
            Assert.That(p.Speed, Is.Positive);
            Assert.That(p.TargetY, Is.EqualTo(ball.Y));
            Assert.That(Math.Abs(p.TargetX - p.X), Is.LessThan(900));
        }
    }
}
