using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void KeeperCanCoverDribbleOnGoalLine()
        {
            var p = Game().Players[11];
            var ball = new MatchBall { X = 105000, Y = 42300, Action = MatchAction.Dribble };
            Keeping.Position(p, ball);
            Assert.That(p.TargetY, Is.InRange(34000, 37700));
        }

        [Test]
        public void AShortLayoffIsWeightedForTheReceiver()
        {
            var p = Game().Players[8]; p.X = 48000; p.Y = 34800;
            var b = new MatchBall { X = p.X, Y = p.Y };
            Kicking.Kick(b, p, MatchAction.Foot, p.X + 2500, p.Y, 0, PitchSurface.Dry, false,
                Restart.None, new SimulationRandom(23));
            for (int i = 0; i < 100; i++) BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(b.X - p.X, Is.InRange(2500, 10500));
        }

        [Test]
        public void AnExpectingPlayerCanStretchToReachASlowBall()
        {
            var game = Game(); game.SetScene(-1);
            var p = game.Players[7]; p.X = 60000; p.Y = 35500; p.TargetX = p.X; p.TargetY = p.Y;
            var b = game.Ball; b.X = p.X + 1180; b.Y = p.Y; b.VX = -90; b.Age = 12; b.Action = MatchAction.Foot;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
        }

        [Test]
        public void KeeperCanSecureALooseBallWithHisHandsWithoutAnImmediateChallenge()
        {
            var game = Game(); game.SetScene(-1);
            var p = game.Players[11]; p.X = 103000; p.Y = 33500; p.TargetX = p.X; p.TargetY = p.Y;
            var ball = game.Ball; ball.X = p.X - 700; ball.Y = p.Y; ball.VX = 120; ball.Age = 8; ball.Action = MatchAction.Dribble;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            game.Step();
            Assert.That(game.Ball.Z, Is.GreaterThan(1000));
        }

        [Test]
        public void AHighSwitchAllowsAnUnmarkedReceiverToCushionTheBall()
        {
            var game = Game(); game.SetScene(-1);
            var p = game.Players[7]; p.X = 52000; p.Y = 6000; p.TargetX = p.X; p.TargetY = p.Y;
            var ball = game.Ball; ball.X = 51700; ball.Y = p.Y; ball.Z = 1600;
            ball.VX = 240; ball.VZ = -180; ball.Age = 29; ball.Action = MatchAction.Switch;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(game.Events.Any(e => e.Action == MatchAction.Clear), Is.False);
        }

        [Test]
        public void TurningIntoAContestedSidePassNeedsTimeToPlantTheStandingFoot()
        {
            var game = Game();
            game.SetScene(7);
            var p = game.Players[7];
            p.X = game.Ball.X = 48000; p.Y = game.Ball.Y = 37500;
            p.TargetX = p.X; p.TargetY = p.Y;
            p.AimX = p.X - 6000; p.AimY = p.Y + 9000; p.NextThink = 15;
            p.Action = MatchAction.Foot; p.FacingX = 1000;
            var q = game.Players[17];
            q.X = p.X + 1750; q.Y = p.Y;
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Pass), Is.False);
        }

        [Test]
        public void LongShotAllowsKeeperToAdjustBeforeTheBallArrives()
        {
            var game = Game();
            var p = game.Players[11]; p.X = 102000; p.Y = 34000;
            var b = game.Ball;
            b.X = 84000; b.Y = 34000; b.VX = 1120; b.VY = 140; b.Action = MatchAction.Shoot; b.Age = 10;
            Keeping.Position(p, b);
            Assert.That(p.TargetY, Is.GreaterThan(35500));
        }

        [Test]
        public void MovingTowardsAnEasyPassDoesNotLeaveItRollingBehindTheReceiver()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[7]; p.X = 61000; p.Y = 32000; p.VX = 150; p.VY = 0;
            p.TargetX = 69000; p.TargetY = 32000; p.Speed = 150;
            var b = game.Ball; b.X = 60300; b.Y = 32000; b.VX = 220;
            game.Take(p);
            for (int i = 0; i < 9; i++) { Motion.Step(p); BallPhysics.Step(b, PitchSurface.Dry); }
            Assert.That(MatchMath.Distance(b.X, b.Y, p), Is.LessThan(1200));
        }

        [Test]
        public void AStationaryRunnerDoesNotControlEveryFirmUnseenPassAtFullStretch()
        {
            int controlled = 0;
            for (ulong seed = 1; seed <= 100; seed++)
            {
                var game = Game(seed);
                game.SetScene(-1);
                var p = game.Players[7]; p.X = 61000; p.Y = 32000; p.NextThink = 8;
                p.TargetX = p.X; p.TargetY = p.Y; p.FacingX = 1000;
                var b = game.Ball; b.X = p.X - 850; b.Y = p.Y + 770; b.VX = 850; b.Age = 8;
                game.Step();
                if (game.Query().Owner == p.Index) controlled++;
            }
            Assert.That(controlled, Is.LessThan(95));
            Assert.That(controlled, Is.Positive);
        }
    }
}
