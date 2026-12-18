using System;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Nur der erste Blick sieht den Start des Laufs. Beim zweiten
        // entscheidet die Erinnerung, welche Schulter der Verteidiger wählt.
        private (MatchPlayer marker, MatchPlayer runner, MatchPlayer behind) ObserveBreak(
            int side, int wing, bool scan = true, int age = 8, int speed = 200, int depth = 21000,
            int width = 1800, int lead = 9000, bool occupied = false, bool keeper = false,
            bool turns = false, MatchAction action = MatchAction.Dribble, int anticipation = 12, bool won = false)
        {
            var game = Game();
            var marker = game.Players[side * 11 + (keeper ? 0 : 3)];
            var runner = game.Players[(1 - side) * 11 + 9];
            var other = game.Players[(1 - side) * 11 + 10];
            foreach (var p in game.Players) p.Active = p == marker || p == runner || p == other;
            int d = marker.Direction;
            marker.X = d > 0 ? depth - lead : 105000 - (depth - lead);
            marker.Y = 34000 + wing * width;
            marker.FacingX = 1000 * d; marker.FacingY = 0;
            marker.Boost(Anticipation, anticipation - marker.Skill(Anticipation));
            runner.X = marker.X + lead * d;
            runner.Y = 34000 + wing * width - 1600 * wing;
            runner.VX = -d * speed;
            other.X = marker.X - d * 4200; other.Y = marker.Y;
            var ball = game.Ball;
            ball.Action = action;
            ball.X = runner.X - d * 400; ball.Y = runner.Y;
            var view = marker.Vision;
            view.Observe(marker, game.Players, ball, runner.Index, runner.Side, 0);
            Assert.That(view.Owner, Is.EqualTo(runner.Index));
            Assert.That(view.Contacts[other.Index].Known, Is.False);
            view.NextScan = scan ? age : age + 30;
            marker.Mark = occupied ? other.Index : -1;
            if (!scan) marker.FacingX *= -1;
            runner.X += runner.VX * age;
            if (turns) runner.Y = marker.Y + wing * 10500;
            ball.X = runner.X - d * 400; ball.Y = runner.Y;
            if (won)
            {
                ball.Action = MatchAction.Hold;
                ball.X = marker.X; ball.Y = marker.Y;
            }
            var owner = won ? marker : runner;
            view.Observe(marker, game.Players, ball, owner.Index, owner.Side, age);
            return (marker, runner, other);
        }

        [TestCase(0, 1, true)]
        [TestCase(0, -1, false)]
        [TestCase(1, 1, false)]
        [TestCase(1, -1, true)]
        public void BreakVisionEndsWhenTheDefenderHasWonTheBall(int side, int wing, bool scan)
        {
            var (p, r, _) = ObserveBreak(side, wing, scan, won: true);
            Assert.That(p.Vision.Owner, Is.EqualTo(p.Index));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(8));
            Assert.That((p.LookX, p.LookY), Is.EqualTo((-1000 * p.Direction, 0)));
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.Zero);
        }

        [TestCase(0, 1, true)]
        [TestCase(0, -1, true)]
        [TestCase(1, 1, true)]
        [TestCase(1, -1, true)]
        [TestCase(0, 1, false)]
        [TestCase(1, -1, false)]
        public void BreakVisionRetainsTheApproachAndTheSpaceBehind(int side, int wing, bool scan)
        {
            var (p, r, second) = ObserveBreak(side, wing, scan);
            TestContext.Progress.WriteLine($"Durchbruch {side}/{wing} · Blick {p.LookX}/{p.LookY}, Ball bei {p.Vision.Ball.SeenAt}");
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(8));
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(8));
            Assert.That(p.Vision.Contacts[second.Index].Known, Is.True);
            Assert.That(p.LookY * wing, Is.LessThan(0));
            Assert.That(p.FacingX, Is.EqualTo((scan ? 1 : -1) * p.Direction * 1000));
            Assert.That(p.NextThink, Is.EqualTo(8 + p.Reaction));
            Assert.That(p.Vision.NextScan, Is.EqualTo(scan ? 8 + 70 - 2 * p.Skill(Vision) - 12 : 38));
        }

        [TestCase(0, 1)]
        [TestCase(1, -1)]
        public void BreakVisionCannotFollowAnUnseenChangeOfDirection(int side, int wing)
        {
            var (p, _, _) = ObserveBreak(side, wing);
            var (q, r, _) = ObserveBreak(side, wing, turns: true);
            Assert.That((q.LookX, q.LookY), Is.EqualTo((p.LookX, p.LookY)));
            Assert.That(q.Vision.Ball.SeenAt, Is.Zero);
            Assert.That(q.Vision.Contacts[r.Index].SeenAt, Is.Zero);
            Assert.That(q.Vision.Contacts[r.Index].Y, Is.Not.EqualTo(r.Y));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void BreakVisionOnlyUsesARecentForwardRunInTheDangerArea(int side)
        {
            foreach (var (p, _, _) in new[] {
                ObserveBreak(side, 1, speed: 109),
                ObserveBreak(side, 1, speed: -180),
                ObserveBreak(side, 1, width: 18000),
                ObserveBreak(side, 1, depth: 38000),
                ObserveBreak(side, 1, lead: 17000),
                ObserveBreak(side, 1, occupied: true),
                ObserveBreak(side, 1, keeper: true),
                ObserveBreak(side, 1, action: MatchAction.Hold),
                ObserveBreak(side, 1, age: 16),
                ObserveBreak(side, 1, age: 10, anticipation: 6)
            })
            {
                Assert.That(p.LookX, Is.EqualTo(-p.Direction * 1000));
                Assert.That(p.LookY, Is.Zero);
                Assert.That(p.Vision.Ball.SeenAt, Is.Zero);
            }
            var tracked = ObserveBreak(side, 1, age: 10, anticipation: 7).marker;
            Assert.That(tracked.Vision.Ball.SeenAt, Is.EqualTo(10));
        }
    }
}
