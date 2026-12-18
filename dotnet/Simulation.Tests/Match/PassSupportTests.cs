using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class PassSupportTests
    {
        private static readonly Lazy<MatchFactory> Factory = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        [Test]
        public void ReceiverWatchesAnApproachingPassInsteadOfGlancingAway()
        {
            var match = Factory.Value.Create(42);
            var p = match.Players[6];
            var ball = match.Ball;
            p.X = 47000; p.Y = 34000; p.FacingX = 1000; p.FacingY = 0;
            ball.X = 55000; ball.Y = p.Y; ball.VX = -620;
            p.Vision.Observe(p, match.Players, ball, -1, p.Side, 0);
            p.Vision.NextScan = 10;
            ball.X = 49300; ball.VX = -520;
            p.Vision.Observe(p, match.Players, ball, -1, p.Side, 10);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(10));
            Assert.That(p.Vision.Ball.X, Is.EqualTo(ball.X));
        }

        [Test]
        public void FirstTouchAccountsForAnOpponentClosingWhileThePassArrives()
        {
            int ForwardTouch(int pace)
            {
                var match = Factory.Value.Create(42);
                match.SetScene(-1);
                var p = match.Players[3]; var q = match.Players[18];
                p.X = 17000; p.Y = 34000;
                p.Vision.Contacts[q.Index].See(19300, p.Y, pace, 0, 0);
                var ball = match.Ball;
                ball.X = p.X; ball.Y = p.Y; ball.VX = 610;
                match.Take(p);
                return ball.VX;
            }
            Assert.That(ForwardTouch(-250), Is.LessThan(ForwardTouch(250)));
        }

        [TestCase(7, 3)]
        [TestCase(13, 3)]
        public void UnseenRollingPassCannotBeCollectedByStretchingBackwards(int receiver, int sender)
        {
            var match = Factory.Value.Create(42);
            match.SetScene(-1);
            var p = match.Players[receiver];
            foreach (var player in match.Players) player.Active = p == player;
            p.X = p.TargetX = 47000; p.Y = p.TargetY = 34000;
            p.FacingX = 1000; p.FacingY = 0; p.NextThink = 4;
            var ball = match.Ball;
            ball.X = p.X - 870; ball.Y = p.Y - 400; ball.VY = 400;
            ball.LastTouch = sender; ball.Action = MatchAction.Foot; ball.Age = 12;
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(-1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void DeepBallCarrierHasDiagonalOptionsAheadOfHim(int side)
        {
            var match = Factory.Value.Create(42);
            var passer = match.Players[11 * side + 2];
            var holding = match.Players[11 * side + 6];
            var creator = match.Players[11 * side + 7];
            foreach (var q in match.Players) q.Active = q == passer || q == holding || q == creator;
            int FieldX(int depth) => side == 0 ? depth : 105000 - depth;
            passer.X = FieldX(16000); passer.Y = 34000;
            match.SetScene(passer.Index);
            var brain = new DecisionEngine(Factory.Value.RoleText);
            foreach (var p in new[] { holding, creator })
            {
                p.X = FieldX(25000); p.Y = p.BaseY;
                p.FacingX = -p.Direction * 1000; p.FacingY = 0;
                brain.Think(p, match.Players, match.Ball, passer.Index, side, new TeamPlan(), 0, 0, new SimulationRandom(3));
                Assert.That(FieldX(p.TargetX), Is.InRange(22000, 28500));
                Assert.That(Math.Abs(p.TargetY - passer.Y), Is.InRange(4500, 12000));
            }
            Assert.That((holding.TargetY - passer.Y) * (creator.TargetY - passer.Y), Is.Negative);
        }

        [TestCase(300, false)]
        [TestCase(-300, true)]
        [TestCase(0, true)]
        public void DefenderRunningAwayBeyondTheRecipientCannotIntercept(int velocity, bool blocked)
        {
            var match = Factory.Value.Create(42);
            var passer = match.Players[7];
            var opponent = match.Players[16];
            foreach (var p in match.Players) p.Active = p == passer || p == opponent;
            passer.X = 50000; passer.Y = 34000; passer.LookX = 1000; passer.LookY = 0;
            match.SetScene(passer.Index);
            passer.AimX = match.Ball.X + 10000; passer.AimY = match.Ball.Y;
            opponent.X = passer.AimX + 1000; opponent.Y = passer.AimY;
            opponent.VX = velocity;
            Assert.That(match.BlockedPass(passer), Is.EqualTo(blocked));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PasserCanAbortAStalePassOnlyIfTheClosingDefenderIsVisible(bool visible)
        {
            var match = Factory.Value.Create(42);
            var p = match.Players[7]; var runner = match.Players[9]; var q = match.Players[16];
            foreach (var player in match.Players)
            {
                player.Active = player == p || player == runner || player == q;
            }
            p.X = 75500; p.Y = 34000;
            p.FacingX = 1000; p.LookX = visible ? 1000 : -1000;
            p.ViewCos = -350;
            runner.X = 86000; runner.Y = 34000;
            q.X = 80900; q.Y = 34100;
            match.SetScene(p.Index);
            foreach (var player in match.Players)
            {
                player.NextThink = 12;
                player.TargetX = player.X; player.TargetY = player.Y;
            }
            p.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 0, 0, 0);
            p.Receiver = runner.Index;
            p.AimX = runner.X; p.AimY = runner.Y; p.Action = MatchAction.Foot;
            for (int t = 0; t < 4; t++) match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.EqualTo(!visible));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PredictingAnUnseenPassDoesNotCountTheFlightTimeTwice(int side)
        {
            int Delay(bool missedLook, int initialDistance)
            {
                var match = Factory.Value.Create(42);
                var p = match.Players[side * 11 + 6];
                p.X = 47000; p.Y = 34000; p.FacingX = p.Direction * 1000; p.FacingY = 0;
                var ball = match.Ball;
                ball.X = p.X + initialDistance * p.Direction; ball.Y = p.Y;
                ball.VX = -300 * p.Direction;
                p.Vision.Observe(p, match.Players, ball, -1, p.Side, 0);
                if (missedLook)
                {
                    p.FacingX *= -1;
                    ball.X += 6 * ball.VX;
                    p.Vision.Observe(p, match.Players, ball, -1, p.Side, 6);
                    Assert.That(p.Vision.Ball.SeenAt, Is.Zero);
                }
                ball.X = p.X; ball.VX = 0;
                p.Vision.Observe(p, match.Players, ball, p.Index, p.Side, 12);
                return p.Reaction;
            }
            Assert.That(Delay(true, 3600), Is.EqualTo(Delay(false, 3600)));
            Assert.That(Delay(true, 5400), Is.GreaterThan(Delay(true, 3600)));
        }

        [Test]
        public void AControlledFirstTouchIsLessSurprisingWhenThePassWasRead()
        {
            int Reaction(bool towards)
            {
                var match = Factory.Value.Create(42);
                var p = match.Players[6];
                p.X = 47000; p.Y = 34000; p.FacingX = 1000; p.FacingY = 0;
                var ball = match.Ball;
                ball.X = p.X + 5100; ball.Y = p.Y;
                ball.VX = towards ? -550 : 550;
                p.Vision.Observe(p, match.Players, ball, -1, p.Side, 0);
                ball.X = p.X; ball.VX = 0;
                p.Vision.Observe(p, match.Players, ball, p.Index, p.Side, 10);
                return p.Reaction;
            }
            Assert.That(Reaction(true), Is.LessThan(Reaction(false)));
        }

        [Test]
        public void HoldingMidfielderProtectsTheMiddleOfAThreeManBuildUp()
        {
            var match = Factory.Value.Create(new MatchSetup(42) { Home = new TeamPlan { Formation = 1 } });
            var passer = match.Players[2];
            var left = match.Players[5]; var pivot = match.Players[6]; var right = match.Players[7];
            foreach (var q in match.Players) q.Active = q == passer || q == left || q == pivot || q == right;
            passer.X = 14000; passer.Y = 34000;
            match.SetScene(passer.Index);
            var brain = new DecisionEngine(Factory.Value.RoleText);
            foreach (var p in new[] { left, pivot, right })
            {
                p.X = 24500; p.Y = p.BaseY;
                p.FacingX = -1000; p.FacingY = 0;
                brain.Think(p, match.Players, match.Ball, passer.Index, 0, new TeamPlan(), 0, 0, new SimulationRandom(3));
            }
            Assert.That(pivot.TargetY, Is.InRange(left.TargetY + 4000, right.TargetY - 4000));
            Assert.That(pivot.TargetX, Is.LessThan(Math.Min(left.TargetX, right.TargetX)));
        }

        [TestCase(true, true, 0)]
        [TestCase(false, false, 0)]
        [TestCase(true, true, 8)]
        [TestCase(false, false, 8)]
        [TestCase(true, false, 16)]
        public void ARecognisedPressingRunEndsThePreparationOfAnOpenDefensivePass(bool pressing, bool played, int age)
        {
            var match = Factory.Value.Create(42);
            var p = match.Players[3]; var runner = match.Players[7]; var q = match.Players[16];
            foreach (var player in match.Players) player.Active = player == p || player == runner || player == q;
            p.X = 21000; p.Y = 34000; p.FacingX = p.LookX = 1000; p.ViewCos = -350;
            runner.X = 31000; runner.Y = 34000;
            q.X = p.X; q.Y = p.Y - 6100;
            q.VY = pressing ? 240 : -240;
            match.SetScene(p.Index);
            foreach (var player in match.Players)
            {
                player.NextThink = 12;
                player.TargetX = player.X; player.TargetY = player.Y;
            }
            p.Vision.Contacts[q.Index].See(q.X, q.Y - age * q.VY, q.VX, q.VY, -age);
            p.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 0, 0, 0);
            p.Receiver = runner.Index;
            p.AimX = runner.X; p.AimY = runner.Y; p.Action = MatchAction.Foot;
            for (int t = 0; t < 4; t++) match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.EqualTo(played));
        }
    }
}
