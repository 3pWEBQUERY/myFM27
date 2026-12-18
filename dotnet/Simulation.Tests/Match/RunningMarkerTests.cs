using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Wie bei der Ecke in Partie 249 von 4Y laufen beide Spieler
        // zur Mitte. Der Verteidiger ist auf Höhe der ballseitigen Schulter.
        private (MatchEngine Game, MatchPlayer Marker, MatchPlayer Runner)
            ParallelRun(int side, int edge, int speed, int anticipation = 12)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge, wideCover: false);
            int sign = edge == 0 ? 1 : -1;
            p.Y = 34000 - sign * 8000;
            runner.X = p.X + p.Direction * 700;
            runner.Y = p.Y + sign * 400;
            p.VX = runner.VX = 0;
            p.VY = runner.VY = sign * speed;
            p.FacingX = 1000 * p.Direction;
            p.FacingY = 0;
            p.Fatigue = 0;
            p.Boost(PlayerAttribute.Anticipation, anticipation - p.Skill(PlayerAttribute.Anticipation));
            p.Boost(PlayerAttribute.Concentration, 8 - p.Skill(PlayerAttribute.Concentration));
            p.Boost(PlayerAttribute.Vision, 16 - p.Skill(PlayerAttribute.Vision));
            return (game, p, runner);
        }

        [TestCase(0, 0, 180)]
        [TestCase(0, 68000, 180)]
        [TestCase(1, 0, 180)]
        [TestCase(1, 68000, 180)]
        [TestCase(0, 0, 240)]
        [TestCase(0, 68000, 240)]
        [TestCase(1, 0, 240)]
        [TestCase(1, 68000, 240)]
        public void CornerEscortKeepsUpWithAVisibleRunnerUntilTheNextLook(int side, int edge, int speed)
        {
            var (game, p, runner) = ParallelRun(side, edge, speed);
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            Assert.That(p.Vision.Contacts[runner.Index].SeenAt, Is.EqualTo(1));
            Assert.That(p.NextThink, Is.EqualTo(10));
            int target = p.TargetY, pace = p.Speed;
            int worst = 0;
            for (int tick = 1; tick < p.NextThink; tick++)
            {
                int vx = p.VX, vy = p.VY;
                Motion.Step(p);
                int limit = (p.VX - vx) * vx + (p.VY - vy) * vy < 0
                    ? 14 + p.Skill(PlayerAttribute.Agility) / 2 : Motion.AccelerationLimit(p);
                Assert.That(MatchMath.Length(p.VX - vx, p.VY - vy), Is.LessThanOrEqualTo(limit));
                runner.Y += runner.VY;
                worst = Math.Max(worst, MatchMath.Distance(runner.X, runner.Y, p));
                Assert.That((runner.X - p.X) * p.Direction, Is.Positive);
            }
            TestContext.Progress.WriteLine($"Deckung {side}/{edge}/{speed} · Ziel Y {target}, Tempo {pace}, grösster Abstand {worst} mm");
            Assert.That(worst, Is.LessThanOrEqualTo(Duels.FirstHeaderRange));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerEscortDoesNotExtrapolatePastItsAnticipation(int side, int edge)
        {
            var (game, p, runner) = ParallelRun(side, edge, 180, anticipation: 3);
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            int offset = 510 - 10 * p.Skill(PlayerAttribute.Positioning);
            int projected = p.TargetY + Math.Sign(runner.VY) * offset;
            Assert.That(projected, Is.EqualTo(runner.Y + 6 * runner.VY));
        }

        [TestCase(0, 0, false)]
        [TestCase(1, 68000, false)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 0, true)]
        public void CornerEscortKeepsTheShortLeadForOppositeRunsOrDistantOpponents(int side, int edge, bool distant)
        {
            var (game, p, runner) = ParallelRun(side, edge, 180);
            if (distant) runner.X += 1800 * p.Direction;
            else p.VY = -runner.VY;
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            int offset = 510 - 10 * p.Skill(PlayerAttribute.Positioning);
            Assert.That(p.TargetY, Is.EqualTo(runner.Y + 4 * runner.VY - Math.Sign(runner.VY) * offset));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void CornerEscortCannotUseAnUnseenChangeOfPace(int side, int edge)
        {
            (int X, int Y, int Speed) Target(int unseen)
            {
                var (game, p, runner) = ParallelRun(side, edge, 180);
                int sign = Math.Sign(runner.VY);
                p.Vision.Contacts[runner.Index].See(runner.X, runner.Y - runner.VY, 0, runner.VY, 0);
                runner.X = p.X - p.Direction * 4000;
                runner.VY = unseen;
                AssessCross(game, p);
                Assert.That(p.Mark, Is.EqualTo(runner.Index));
                Assert.That(p.Vision.Contacts[p.Mark].SeenAt, Is.EqualTo(0));
                int offset = 510 - 10 * p.Skill(PlayerAttribute.Positioning);
                Assert.That(p.TargetY, Is.EqualTo(runner.Y + sign * (4 * 180 - offset)));
                return (p.TargetX, p.TargetY, p.Speed);
            }
            Assert.That(Target(-290), Is.EqualTo(Target(290)));
        }
    }
}
