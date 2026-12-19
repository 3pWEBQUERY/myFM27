using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der einzige Abnehmer hat die Hereingabe schon bei der Ausführung
        // gesehen. Der nächste erreichbare Punkt liegt vor dem Tor.
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void LongCrossRunTargetsTheReachableFlightInsteadOfTheCornerFlag(int side, int edge)
        {
            var (game, _, runner, _) = IncomingCorner(side, edge, wideCover: false);
            runner.Y = 34000;
            var b = game.Ball;
            b.VX = -runner.Direction * 235;
            for (int i = 0; i < 16; i++) Motion.Face(runner, b.X, b.Y);
            var engine = new DecisionEngine(Data.Value.RoleText);
            engine.Think(runner, game.Players, b, -1, runner.Side, new TeamPlan(), 1, 0,
                new SimulationRandom(104));
            Assert.That(runner.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(engine.FindCross(runner, 1, out int x, out int y, out _), Is.True);
            TestContext.Progress.WriteLine($"Flanke {side}/{edge} · Laufziel {runner.TargetX}/{runner.TargetY}, " +
                $"Kontakt {x}/{y}, Abstand {MatchMath.Length(x - runner.TargetX, y - runner.TargetY)} mm");
            // Bei flachem Abflug höchstens die bestehende Schätzunsicherheit je Achse.
            Assert.That(Math.Abs(runner.TargetX - x), Is.LessThanOrEqualTo(2200));
            Assert.That(Math.Abs(runner.TargetY - y), Is.LessThanOrEqualTo(2200));
        }

        // Die letzte Sichtung gilt weiter, auch wenn der Ball ausserhalb
        // des Blickfelds inzwischen abgefälscht wurde.
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void LongCrossRunIgnoresAnUnseenDeflection(int side, int edge)
        {
            var (game, _, runner, _) = IncomingCorner(side, edge, wideCover: false);
            runner.Y = 34000;
            var b = game.Ball;
            b.VX = -runner.Direction * 235;
            runner.FacingX = 0;
            runner.FacingY = edge == 0 ? -1000 : 1000;
            runner.Vision.Observe(runner, game.Players, b, -1, runner.Side, 1);
            runner.FacingY *= -1;
            b.Action = MatchAction.Clear;
            b.VX *= -1;
            b.VY = 0;
            var engine = new DecisionEngine(Data.Value.RoleText);
            engine.Think(runner, game.Players, b, -1, side, new TeamPlan(), 3, 0,
                new SimulationRandom(104));
            Assert.That(runner.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(runner.Vision.BallAction, Is.EqualTo(MatchAction.Cross));
            Assert.That(engine.FindCross(runner, 3, out int x, out int y, out _), Is.True);
            // Bei flachem Abflug höchstens die bestehende Schätzunsicherheit je Achse.
            Assert.That(Math.Abs(runner.TargetX - x), Is.LessThanOrEqualTo(2200));
            Assert.That(Math.Abs(runner.TargetY - y), Is.LessThanOrEqualTo(2200));
        }
    }
}
