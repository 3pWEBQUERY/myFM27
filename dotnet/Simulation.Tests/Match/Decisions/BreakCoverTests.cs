using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (MatchPlayer cover, MatchPlayer runner) FastBreak(int side, int wing,
            int mateDepth = 26000, int mateWidth = 0, int speed = 195, int lane = 0, bool blind = false,
            int ballDepth = 20000, bool keeper = false, int marker = -1,
            int coverLead = 8500, int coverWidth = 5800, int lateral = 0, int mateSpeed = 220)
        {
            var game = Game();
            foreach (var player in game.Players) player.Active = false;
            int dir = side == 0 ? 1 : -1;
            MatchPlayer Place(int index, int d, int y)
            {
                var p = game.Players[index];
                p.Active = true;
                p.X = p.BaseX = dir > 0 ? d : 105000 - d;
                p.Y = p.BaseY = 34000 + wing * (y + lane);
                p.VX = p.VY = 0;
                p.FacingX = dir * 1000;
                p.FacingY = 0;
                return p;
            }
            var cover = Place(side * 11 + 3, ballDepth - coverLead, coverWidth);
            cover.VY = wing * lateral;
            cover.DefRole = 11;
            if (blind) cover.FacingX *= -1;
            var runner = Place((1 - side) * 11 + 9, ballDepth, 0);
            runner.VX = -dir * speed;
            var mate = Place(side * 11 + (keeper ? 0 : 4), mateDepth, mateWidth);
            mate.VX = -dir * mateSpeed;
            if (marker >= 0)
            {
                var second = Place((1 - side) * 11 + 8, ballDepth - marker, 4300);
                cover.Mark = second.Index;
            }
            var ball = game.Ball;
            ball.X = runner.X - dir * 320;
            ball.Y = runner.Y;
            ball.VX = runner.VX;
            ball.Action = MatchAction.Dribble;
            var engine = new DecisionEngine(Data.Value.RoleText);
            engine.Think(cover, game.Players, ball, runner.Index, runner.Side, new TeamPlan(),
                1, 0, new SimulationRandom(104));
            return (cover, runner);
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void ADefenderCannotCloseAnUnreachableShootingLaneBeforeTheRunner(int side, int wing)
        {
            // Zehn Schritte bis zur Schussbahn. Selbst mit Höchsttempo
            // bleiben aus 9 m mehr als 1,75 m Abstand.
            var (p, r) = FastBreak(side, wing, speed: 200, coverLead: 2000, coverWidth: 9000);
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(1));
            Assert.That(10 * Motion.SpeedLimit(p) + 1750, Is.LessThan(9000));
            Assert.That(p.Mark, Is.Not.EqualTo(r.Index));
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void ADefenderAlreadyRunningToTheLaneCanReachItBeforeOneWhoMustTurn(int side, int wing)
        {
            (MatchPlayer cover, MatchPlayer runner) Check(int speed) =>
                FastBreak(side, wing, mateDepth: 22100, speed: 200, coverLead: 2000, coverWidth: 4000, lateral: speed);
            var (towards, runner) = Check(-260);
            var (away, _) = Check(260);
            TestContext.Progress.WriteLine($"Schussweg {side}/{wing} · Antritt {towards.Mark}, Umkehr {away.Mark}, Läufer {runner.Index}");
            Assert.That(towards.TargetX, Is.EqualTo(runner.X - 2000 * towards.Direction));
            Assert.That(towards.Mark, Is.EqualTo(runner.Index));
            Assert.That(away.Mark, Is.Not.EqualTo(runner.Index));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void DoNotDoubleUpIfTheFirstDefenderCanChallengeByTheNextTouch(int side)
        {
            // Der erste Verteidiger ist noch 2,4 m entfernt. Bei gleichem
            // Abstand zum Ball entscheidet die beobachtete Laufrichtung.
            var (inward, r) = FastBreak(side, 1, mateDepth: 22400, speed: 120, mateSpeed: 290);
            var (outward, _) = FastBreak(side, 1, mateDepth: 22400, speed: 120, mateSpeed: 40);
            Assert.That(inward.Mark, Is.Not.EqualTo(r.Index));
            Assert.That(outward.Mark, Is.EqualTo(r.Index));
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void GoalSideCoverClosesTheRunWhenTheClosestChaserIsBeaten(int side, int wing)
        {
            var (p, runner) = FastBreak(side, wing);
            Assert.That(p.Vision.Owner, Is.EqualTo(runner.Index));
            int lead = (runner.X - p.TargetX) * p.Direction;
            TestContext.Progress.WriteLine($"Konter {side}/{wing} · Vorsprung {lead} mm, seitlich {Math.Abs(p.TargetY - runner.Y)} mm, Tempo {p.Speed}");
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            Assert.That(lead, Is.InRange(2000, 6500));
            Assert.That(Math.Abs(p.TargetY - runner.Y), Is.LessThan(1000));
            Assert.That(p.Speed, Is.GreaterThan(200));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void BreakCoverRequiresASightedCentralRunAndANeedForHelp(int side)
        {
            foreach (var (p, runner) in new[] {
                FastBreak(side, 1, mateDepth: 17000),
                FastBreak(side, 1, mateDepth: 21000),
                FastBreak(side, 1, speed: 0),
                FastBreak(side, -1, speed: -195),
                FastBreak(side, -1, lane: 17500),
                FastBreak(side, -1, blind: true),
                FastBreak(side, 1, ballDepth: 43000, mateDepth: 49000),
                FastBreak(side, 1, marker: 7900)
            })
                Assert.That(p.Mark, Is.Not.EqualTo(runner.Index));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AGoalkeeperDoesNotReplaceTheCoveringOutfielderOnTheBreak(int side)
        {
            var (p, runner) = FastBreak(side, 1, mateDepth: 15500, keeper: true);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReturningToTheLineWithoutAForwardRunDoesNotTriggerAChase(int side)
        {
            var game = Game();
            foreach (var player in game.Players) player.Active = false;
            int dir = side == 0 ? 1 : -1;
            MatchPlayer Place(int index, int depth)
            {
                var p = game.Players[index];
                p.Active = true;
                p.X = dir > 0 ? depth : 105000 - depth;
                p.Y = p.BaseY = 34000;
                p.VX = p.VY = 0;
                p.FacingX = dir * 1000; p.FacingY = 0;
                return p;
            }
            var marker = Place(side * 11 + 3, 23200);
            marker.BaseX = dir > 0 ? 27000 : 78000;
            marker.DefRole = 11;
            var runner = Place((1 - side) * 11 + 9, 25100);
            var owner = Place((1 - side) * 11 + 8, 30000);
            Place(side * 11 + 5, 29000);
            var b = game.Ball;
            b.X = owner.X; b.Y = owner.Y; b.Action = MatchAction.Hold;
            var engine = new DecisionEngine(Data.Value.RoleText);
            engine.Think(marker, game.Players, b, owner.Index, owner.Side, new TeamPlan(),
                1, 0, new SimulationRandom(104));
            Assert.That(marker.Mark, Is.EqualTo(runner.Index));
            Assert.That((marker.X - marker.TargetX) * dir, Is.GreaterThan(2500));
            TestContext.Progress.WriteLine($"Linie {side} · stehender Gegenspieler, Tempo {marker.Speed}");
            Assert.That(marker.Speed, Is.EqualTo(145));
        }
    }
}
