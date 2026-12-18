using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, false)]
        [TestCase(1, 0, false)]
        [TestCase(0, 68000, false)]
        [TestCase(1, 68000, false)]
        [TestCase(0, 0, true)]
        [TestCase(1, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 68000, true)]
        public void FreeDefenderReadsTheReachableCrossFromItsLastObservation(int side, int edge, bool deflected)
        {
            var (game, defender, runner, _) = IncomingCorner(side, edge, wideCover: false);
            runner.Active = false;
            defender.Y = 34000;
            var ball = game.Ball;
            ball.VX = defender.Direction * 235;
            defender.FacingX = 0;
            defender.FacingY = edge == 0 ? -1000 : 1000;
            defender.Vision.Observe(defender, game.Players, ball, -1, 1 - side, 1);
            int tick = 1;
            if (deflected)
            {
                defender.FacingY *= -1;
                ball.Action = MatchAction.Clear;
                ball.VX *= -1;
                ball.VY = 0;
                tick = 3;
            }
            AssessCross(game, defender, tick);
            Assert.That(defender.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(defender.Vision.BallAction, Is.EqualTo(MatchAction.Cross));
            Assert.That(defender.Mark, Is.EqualTo(-1));
            var engine = new DecisionEngine(Data.Value.RoleText);
            Assert.That(engine.FindCross(defender, tick, out int x, out int y, out _), Is.True);
            TestContext.Progress.WriteLine($"Flanke {side}/{edge} · Ziel {defender.TargetX}/{defender.TargetY} · Kontakt {x}/{y} · Tempo {defender.Speed}");
            Assert.That(Math.Abs(defender.TargetX - x), Is.LessThanOrEqualTo(2200));
            Assert.That(Math.Abs(defender.TargetY - y), Is.LessThanOrEqualTo(2200));
            Assert.That(defender.Speed, Is.GreaterThanOrEqualTo(355));
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 68000)]
        public void FreeDefenderKeepsHisZoneWhenTheDistantCrossIsMovingAway(int side, int edge)
        {
            var (game, defender, runner, _) = IncomingCorner(side, edge, wideCover: false);
            runner.Active = false;
            game.Ball.VY *= -1;
            AssessCross(game, defender);
            Assert.That(defender.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That((defender.TargetX, defender.TargetY), Is.EqualTo((defender.X, defender.Y)));
            Assert.That(defender.Speed, Is.LessThan(355));
        }
    }
}
