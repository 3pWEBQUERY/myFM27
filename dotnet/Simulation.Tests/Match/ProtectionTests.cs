using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void SprintingPlayerBrakesTheBallBeforeAStop()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[3];
            p.X = p.TargetX = 15000; p.Y = p.TargetY = 35000;
            p.VX = -370; p.Speed = 0;
            var b = game.Ball;
            b.X = p.X - 900; b.Y = p.Y; b.VX = -560;
            game.Take(p);
            for (int i = 0; i < 11; i++)
            {
                Motion.Step(p);
                BallPhysics.Step(b, PitchSurface.Dry);
                Assert.That(MatchMath.Distance(b.X, b.Y, p), Is.LessThan(1250));
            }
        }

        [Test]
        public void FirstTouchMovesAwayFromVisiblePressure()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[3]; var opponent = game.Players[18];
            p.X = 16000; p.Y = 34000;
            opponent.X = p.X; opponent.Y = p.Y + 1200;
            p.Vision.Contacts[opponent.Index].See(opponent.X, opponent.Y, 0, 0, 0);
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y; b.VX = -350;
            game.Take(p);
            Assert.That(b.VY, Is.Negative);
            Assert.That(b.VX, Is.Negative);
        }

        [Test]
        public void CentreBackRejectsADangerousBlindSquarePassInHisOwnBox()
        {
            int Rating(int depth)
            {
                var game = Game();
                var p = game.Players[3]; var receiver = game.Players[2];
                foreach (var q in game.Players) q.Active = q == p || q == receiver;
                p.X = receiver.X = depth;
                p.Y = 45000; receiver.Y = 34000;
                p.FacingX = 0; p.FacingY = -1000;
                game.SetScene(p.Index);
                new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball, p.Index,
                    0, new TeamPlan(), 10, 0, new SimulationRandom(56));
                return p.Options[(int)MatchAction.Foot];
            }
            Assert.That(Rating(13000), Is.LessThan(Rating(45000) - 25));
        }
    }
}
