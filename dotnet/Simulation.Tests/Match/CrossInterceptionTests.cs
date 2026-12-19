using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Die Flanke passiert den Verteidiger unerreichbar hoch. Sein
        // Gegenspieler bleibt gefährlich, auch direkt unter dem Ball.
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void UnreachableOverheadCrossDoesNotPullTheMarkerAway(int side, int edge)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge, wideCover: false);
            var b = game.Ball;
            b.X = p.X;
            b.Y = p.Y + Math.Sign(edge - p.Y) * 900;
            b.Z = 5100; b.VZ = 40; b.VX = 0;
            b.VY = -Math.Sign(edge - p.Y) * 970;
            b.Age = 20;
            AssessCross(game, p);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            Assert.That(MatchMath.Distance(p.TargetX, p.TargetY, runner), Is.LessThan(1800));
        }

        // Bei Startwert 42, 34 Schritte nach der Ecke, lag der letzte
        // betrachtete Flugpunkt mehr als 23 m neben dem Kontakt. Der Ball
        // kreuzt die Laufbahn, bevor der Spieler dorthin laufen könnte.
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CrossThatHasGonePastDoesNotSendTheDefenderToTheHorizon(int side, int edge)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge, wideCover: false);
            int dir = p.Direction;
            int wing = edge == 0 ? -1 : 1;
            p.X = side == 0 ? 8157 : 105000 - 8157;
            p.Y = 34000 + wing * 2533;
            p.VX = -dir; p.VY = wing;
            p.Boost(PlayerAttribute.Pace, -6);
            runner.X = p.X + dir * 1200;
            runner.Y = p.Y;
            var b = game.Ball;
            b.X = p.X - 3501 * dir; b.Y = p.Y + 3201 * wing;
            b.Z = 1513; b.VZ = -358; b.VX = 106 * dir; b.VY = -705 * wing; b.Age = 33;
            for (int i = 0; i < 16; i++) Motion.Face(p, b.X, b.Y);
            AssessCross(game, p);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(MatchMath.Distance(p.TargetX, p.TargetY, p), Is.LessThan(6000));
        }

        // Die Flugkurve einer sinkenden Hereingabe darf bei der
        // Wahl des Abfangpunktes nicht verändert werden.
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void MarkerAttacksAnArrivingCrossWithoutChangingItsFlight(int side, int edge)
        {
            var (game, p, _, _) = IncomingCorner(side, edge, wideCover: false);
            var b = game.Ball;
            int wing = edge == 0 ? -1 : 1;
            b.X = p.X; b.Y = p.Y + 4900 * wing;
            b.Z = 3000; b.VZ = -270; b.VX = 0; b.VY = -570 * wing; b.Age = 26;
            var state = (b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Age, b.Action);
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(-1));
            Assert.That(Math.Abs(p.TargetX - b.X), Is.LessThan(1000));
            Assert.That(MatchMath.Distance(p.TargetX, p.TargetY, p), Is.LessThan(2000));
            Assert.That((b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Age, b.Action), Is.EqualTo(state));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void HiddenChangesToACrossCannotRevealTheNewPath(int side, int edge)
        {
            (int x, int y, int mark, int speed) Decision(bool deflection)
            {
                var (game, p, _, _) = IncomingCorner(side, edge);
                var b = game.Ball;
                int wing = edge == 0 ? -1 : 1;
                b.X = p.X; b.Y = p.Y + wing * 16500;
                b.Z = 4020; b.VZ = -70; b.VX = 0; b.VY = -810 * wing; b.Age = 20;
                AssessCross(game, p);
                int next = p.NextThink;
                for (int i = 1; i < next; i++) BallPhysics.Step(b, PitchSurface.Dry);
                p.FacingX = 0; p.FacingY = -1000 * wing;
                if (deflection)
                {
                    b.Z = 110; b.VZ = 0; b.VX = 550; b.VY = 0;
                    b.Action = MatchAction.Clear;
                }
                AssessCross(game, p, next);
                Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
                return (p.TargetX, p.TargetY, p.Mark, p.Speed);
            }
            Assert.That(Decision(true), Is.EqualTo(Decision(false)));
        }

        // Ein sichtbarer Mitspieler kommt nur in Frage, wenn er die
        // Flanke bei seiner beobachteten Laufrichtung noch erreichen kann.
        [TestCase(0, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 0, true)]
        [TestCase(1, 68000, true)]
        [TestCase(0, 0, false)]
        [TestCase(0, 68000, false)]
        [TestCase(1, 0, false)]
        [TestCase(1, 68000, false)]
        public void CrossCoverChecksTheTeammatesRunBeforeLeavingAnInterception(int side, int edge, bool passing)
        {
            var (game, p, _, _) = IncomingCorner(side, edge);
            int wing = edge == 0 ? -1 : 1;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y + 5800 * wing;
            b.Z = 1080; b.VZ = -230; b.VX = 0; b.VY = -600 * wing; b.Age = 34;
            p.VY = 140 * wing;
            var mate = game.Players[side * 11 + 1];
            mate.X = p.X + 400 * p.Direction;
            mate.Y = p.Y + 2300 * wing;
            mate.VY = passing ? 390 * wing : 0;
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[mate.Index].SeenAt, Is.EqualTo(1));
            Assert.That(Math.Sign(p.TargetY - p.Y), Is.EqualTo(wing));
            Assert.That(p.Mark == -1, Is.EqualTo(passing));
        }

        [TestCase(0, PitchSurface.Dry)]
        [TestCase(1, PitchSurface.Dry)]
        [TestCase(0, PitchSurface.Wet)]
        [TestCase(1, PitchSurface.Wet)]
        [TestCase(0, PitchSurface.Poor)]
        [TestCase(1, PitchSurface.Poor)]
        public void CrossForecastReplaysTheBounceFromTheLastObservation(int side, PitchSurface surface)
        {
            var (game, p, _, _) = IncomingCorner(side, 68000);
            var engine = new DecisionEngine(Data.Value.RoleText, surface);
            var ball = game.Ball;
            ball.X = p.X; ball.Y = p.Y + 9200;
            ball.Z = 960; ball.VX = 0; ball.VY = -600; ball.VZ = -320; ball.Age = 30;
            p.Vision.Observe(p, game.Players, ball, -1, 1 - side, 100);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(100));
            const int unseen = 3;
            for (int t = 0; t < unseen; t++) BallPhysics.Step(ball, surface);
            Assert.That(ball.VZ, Is.Positive);
            p.FacingX = 0; p.FacingY = -1000;
            p.Vision.Observe(p, game.Players, ball, -1, 1 - side, 100 + unseen);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(100));

            bool possible = engine.FindCross(p, 100 + unseen, out int x, out int y, out int steps);
            Assert.That(possible, Is.True);
            Assert.That(steps, Is.Positive);
            for (int t = 0; t < steps; t++) BallPhysics.Step(ball, surface);
            Assert.That((x, y), Is.EqualTo((ball.X, ball.Y)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossForecastStopsWhenTheLastObservationIsTooOld(int side)
        {
            var (game, p, _, _) = IncomingCorner(side, 68000);
            var engine = new DecisionEngine(Data.Value.RoleText);
            var ball = game.Ball;
            ball.X = p.X; ball.Y = p.Y + 500;
            ball.Z = 110; ball.VZ = ball.VX = ball.VY = 0;
            p.Vision.Observe(p, game.Players, ball, -1, 1 - side, 100);
            int end = 100 + 3 + p.Skill(PlayerAttribute.Anticipation);
            Assert.That(engine.FindCross(p, end, out _, out _, out _), Is.True);
            Assert.That(engine.FindCross(p, end + 1, out _, out _, out int steps), Is.False);
            Assert.That(steps, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossForecastRejectsAnExitAheadOfTheFirstPossibleContact(int side)
        {
            var (game, p, _, _) = IncomingCorner(side, 68000);
            var engine = new DecisionEngine(Data.Value.RoleText);
            var b = game.Ball;
            b.X = side == 0 ? 150 : 104850; b.Y = p.Y;
            b.VX = -p.Direction * 610; b.VY = 0; b.VZ = -60; b.Z = 1620;
            p.FacingX = -p.Direction * 1000; p.FacingY = 0;
            p.Vision.Observe(p, game.Players, b, -1, 1 - side, 5);
            Assert.That(p.Vision.Ball.Known, Is.True);
            Assert.That(engine.FindCross(p, 5, out _, out _, out int steps), Is.False);
            Assert.That(steps, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossForecastRequiresTimeToBrakeAndReverseDirection(int side)
        {
            var (game, p, _, _) = IncomingCorner(side, 68000);
            var engine = new DecisionEngine(Data.Value.RoleText);
            var ball = game.Ball;
            ball.X = p.X; ball.Y = p.Y + 3300;
            ball.Z = 110; ball.VZ = ball.VX = ball.VY = 0;
            p.Vision.Observe(p, game.Players, ball, -1, 1 - side, 100);
            p.VY = 230;
            Assert.That(engine.FindCross(p, 100, out _, out _, out int towards), Is.True);
            p.VY = -230;
            Assert.That(engine.FindCross(p, 100, out _, out _, out int away), Is.True);
            Assert.That(away, Is.GreaterThan(towards));
        }
    }
}
