using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void OpponentCannotReachThroughThePasserOnRelease()
        {
            var match = Game();
            match.SetScene(-1);
            var p = match.Players[7];
            var q = match.Players[13];
            p.X = 47000; p.Y = 34000;
            q.X = 46350; q.Y = p.Y;
            foreach (var player in match.Players)
            {
                player.NextThink = 10;
                player.TargetX = player.X; player.TargetY = player.Y;
            }
            q.FacingX = 1000;
            var ball = match.Ball;
            ball.LastTouch = p.Index; ball.Action = MatchAction.Foot;
            ball.X = p.X; ball.Y = p.Y; ball.VX = 230;
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(-1));
            Assert.That(ball.VX, Is.GreaterThan(200));
        }

        [Test]
        public void PreparedReceiverLetsAStraightPassEnterComfortableReach()
        {
            var match = Game();
            match.SetScene(-1);
            var p = match.Players[7];
            p.X = 47000; p.Y = 34000;
            p.TargetX = p.X; p.TargetY = p.Y;
            p.NextThink = 6; p.FacingX = -1000;
            var ball = match.Ball;
            ball.LastTouch = 3; ball.Action = MatchAction.Foot;
            ball.X = p.X - 1600; ball.Y = p.Y; ball.VX = 600; ball.Age = 12;
            p.Vision.Ball.See(ball.X, ball.Y, ball.VX, 0, 0);
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(-1));
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(p.Index));
        }

        [Test]
        public void BackTurnedDefenderCannotInterceptANewPassBehindHimAtFullStretch()
        {
            var match = Game();
            match.SetScene(-1);
            var q = match.Players[13];
            q.X = q.TargetX = 45800; q.Y = q.TargetY = 34000;
            q.NextThink = 7; q.FacingX = -1000;
            var b = match.Ball;
            b.LastTouch = 7; b.Action = MatchAction.Foot;
            b.X = 46650; b.Y = 33500; b.VY = 500;
            b.Age = 1;
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(-1));
            Assert.That(b.VY, Is.GreaterThan(450));
        }

        [Test]
        public void DefenderFacingAnIncomingPassCanInterceptIt()
        {
            var match = Game();
            match.SetScene(-1);
            var q = match.Players[13];
            q.X = q.TargetX = 45800; q.Y = q.TargetY = 34000;
            q.NextThink = 7; q.FacingX = 1000;
            var b = match.Ball;
            b.LastTouch = 7; b.Action = MatchAction.Foot;
            b.X = 46400; b.Y = 33600; b.VY = 400;
            b.Age = 9;
            q.Vision.Ball.See(b.X, b.Y, 0, 400, 0);
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(q.Index));
        }

        [Test]
        public void ALongPassToFeetAllowsTheRunnerToBrakeAfterHisReaction()
        {
            var game = Game();
            var p = game.Players[7];
            var runner = game.Players[9];
            foreach (var q in game.Players) q.Active = q == p || q == runner;
            p.X = p.TargetX = 75500; p.Y = p.TargetY = 34000;
            p.LookX = p.FacingX = 1000; p.LookY = p.FacingY = 0;
            runner.X = runner.TargetX = 95500; runner.Y = 34000;
            runner.TargetY = 44000; runner.Speed = runner.VY = 200;
            runner.FacingX = 0; runner.FacingY = 1000;
            game.SetScene(p.Index);
            p.NextThink = runner.NextThink = 10;
            p.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 0, 200, 0);
            p.Receiver = runner.Index;
            p.AimX = runner.X; p.AimY = 36800; p.Action = MatchAction.Foot;
            for (int i = 0; i < 4; i++) game.Step();
            var pass = game.Events.Single(e => e.Kind == EventKind.Pass);
            // Neun Schritte Reaktion und ein zusätzlicher Bremsweg.
            Assert.That(pass.EndY - runner.Y, Is.InRange(2000, 3800));
        }

        [Test]
        public void AfterTakingControlThePlayerChecksForSupportBehindHim()
        {
            var match = Game();
            var p = match.Players[7];
            var outlet = match.Players[4];
            p.X = 51000; p.Y = 23000; p.FacingX = 1000; p.FacingY = 0;
            outlet.X = 44000; outlet.Y = 23000;
            match.SetScene(p.Index);
            p.Vision.Observe(p, match.Players, match.Ball, p.Index, p.Side, 0);
            Assert.That(p.Vision.Contacts[outlet.Index].Known, Is.False);
            p.Vision.Observe(p, match.Players, match.Ball, p.Index, p.Side, 12);
            p.Vision.Observe(p, match.Players, match.Ball, p.Index, p.Side, 24);
            Assert.That(p.Vision.Contacts[outlet.Index].Known, Is.True);
            Assert.That(p.Vision.Owner, Is.EqualTo(p.Index));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void FinalPlantTracksOnlyAVisibleMovingReceiver(bool visible)
        {
            var game = Game();
            var p = game.Players[7];
            var runner = game.Players[9];
            foreach (var other in game.Players)
            {
                other.Active = other == p || other == runner;
            }
            p.TargetX = p.X = 75500; p.TargetY = p.Y = 34000;
            p.FacingX = 1000; p.LookX = visible ? 1000 : -1000;
            p.ViewCos = -350;
            runner.X = 86000; runner.Y = 34800; runner.VY = 160;
            runner.TargetX = runner.X; runner.TargetY = 44000; runner.Speed = 160;
            game.SetScene(p.Index);
            p.NextThink = runner.NextThink = 10;
            p.Vision.Contacts[runner.Index].See(86000, 34000, 0, 0, 0);
            p.Receiver = runner.Index;
            p.AimX = runner.X; p.AimY = 34000; p.Action = MatchAction.Foot;
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).TargetId, Is.EqualTo(runner.PersonId));
            if (visible) Assert.That(p.AimY, Is.GreaterThan(35000));
            else Assert.That(p.AimY, Is.EqualTo(34000));
        }
    }
}
