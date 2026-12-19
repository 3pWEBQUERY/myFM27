using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine ShortPassInStride(int side, MatchAction action = MatchAction.Foot,
            Restart restart = Restart.None)
        {
            var game = Game();
            var passer = game.Players[side * 11 + 7];
            var receiver = game.Players[side * 11 + 8];
            game.SetScene(passer.Index, restart);
            foreach (var p in game.Players)
            {
                p.Active = p == passer || p == receiver || p.Index == 11 * (1 - side);
                p.NextThink = 50;
            }
            int sign = passer.Direction;
            var ball = game.Ball;
            ball.X = passer.X = passer.TargetX = receiver.X = receiver.TargetX = restart == Restart.KickOff ? 52500 : side == 0 ? 85000 : 20000;
            ball.Y = passer.Y = restart == Restart.KickOff ? 34000 : side == 0 ? 8000 : 60000;
            passer.TargetY = receiver.Y = receiver.TargetY = ball.Y + 4000 * sign;
            passer.Speed = action == MatchAction.Foot ? 110 : 160;
            passer.VY = sign * passer.Speed;
            passer.LookX = passer.FacingX = 0;
            passer.LookY = passer.FacingY = sign * 1000;
            passer.AimX = receiver.X; passer.AimY = receiver.Y;
            passer.Receiver = receiver.Index; passer.Action = action;
            passer.Vision.Ball.See(ball.X, ball.Y, 0, 0, 0);
            for (int step = 0; step < 4 && game.Events.Count == 0; step++) game.Step();
            var pass = game.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That((pass.PlayerId, pass.TargetId, pass.Restart),
                Is.EqualTo((passer.PersonId, receiver.PersonId, restart)));
            passer.NextThink = receiver.NextThink = 50;
            return game;
        }

        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        public void PasserCannotReachOutAndCollectAStillDepartingPass(int side, MatchAction action)
        {
            var game = ShortPassInStride(side, action);
            var passer = game.Players[side * 11 + 7];
            var receiver = game.Players[side * 11 + 8];
            var ball = game.Ball;
            for (int i = 0; i < 4; i++) game.Step();
            int gap = MatchMath.Distance(ball.X, ball.Y, passer);
            TestContext.Progress.WriteLine($"{side} {action} · Abstand {gap} mm · Spieler {passer.VY} · Ball {ball.VY} · Besitzer {game.Query().Owner}");
            Assert.That(gap, Is.InRange(550, 1350));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That((ball.VY - passer.VY) * passer.Direction, Is.Positive);
            for (int i = 0; i < 12 && game.Query().Owner < 0; i++) game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(receiver.Index));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).Success, Is.True);
        }

        [TestCase(170, 150, 0)]    // Kontakt bei 320 mm
        [TestCase(850, 90, 160)]   // Der Abspieler holt den langsameren Ball ein.
        [TestCase(710, 0, 0)]      // Der Ball liegt still.
        public void PasserCanRecoverWithinReach(int gap, int ballPace, int pace)
        {
            var game = ShortPassInStride(0);
            var p = game.Players[7];
            p.VY = p.Speed = pace;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y + gap; b.Age = 4;
            b.VX = b.Spin = 0; b.VY = ballPace;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
        }

        [Test]
        public void ReturnFromThePostIsAvailableToThePasser()
        {
            var game = ShortPassInStride(0);
            var p = game.Players[7];
            p.X = p.TargetX = 104000; p.Y = p.TargetY = 30280;
            p.Speed = p.VY = 0;
            var b = game.Ball;
            b.X = 104760; b.Y = p.Y; b.Age = 4;
            b.VY = b.Spin = 0; b.VX = 250;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
        }

        [TestCase(MatchAction.Dribble, 7)]
        [TestCase(MatchAction.Foot, 7)]
        [TestCase(MatchAction.Clear, 13)]
        public void LooseBallWithoutAnOpenPassCanStillBeCollected(MatchAction action, int contact)
        {
            var game = Game();
            game.SetSceneFlight(contact);
            var p = game.Players[7];
            foreach (var q in game.Players) q.Active = q == p;
            p.NextThink = 20;
            p.X = p.TargetX = 47000; p.Y = p.TargetY = 34000;
            var b = game.Ball;
            b.X = p.X + 600; b.Y = p.Y; b.VX = 180; b.Age = 4;
            b.Action = action;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
        }

        [Test]
        public void ActualSecondTouchAfterKickOffRemainsAnIndirectFreeKick()
        {
            var game = ShortPassInStride(0, restart: Restart.KickOff);
            var p = game.Players[7];
            p.Speed = p.VY = 0;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y + 170; b.Age = 4;
            b.VX = b.Spin = 0; b.VY = 150;
            game.Step();
            var restart = game.Events.Last();
            Assert.That((restart.Restart, restart.Side), Is.EqualTo((Restart.IndirectFreeKick, 1)));
        }
    }
}
