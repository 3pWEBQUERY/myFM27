using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void ShortPassTowardsOwnGoalIsNotIgnoredByGoalkeeper()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[0]; p.X = 900; p.Y = 34500;
            var b = game.Ball;
            b.X = 6300; b.Y = 36200; b.VX = -410; b.Action = MatchAction.Foot; b.Age = 4;
            game.Step();
            Assert.That(p.TargetY, Is.EqualTo(b.Y).Within(450));
        }

        [Test]
        public void KeeperMovesTowardsALooseThroughBallInsideTheArea()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[11]; p.X = 104000; p.Y = 34000;
            var b = game.Ball;
            b.X = 92500; b.Y = 36400; b.VX = 315; b.VY = -15; b.Action = MatchAction.Through; b.Age = 35;
            game.Step();
            Assert.That(p.TargetX, Is.LessThan(99000));
        }

        [Test]
        public void AFreeKickSpecialistCanClearTheWallAndKeepTheBallDown()
        {
            var game = Game();
            var p = game.Players[6]; p.X = 81300; p.Y = 34000; p.FacingX = 1000;
            p.Boost(PlayerAttribute.FreeKicks, 20);
            int over = 0;
            for (ulong i = 1; i <= 100; i++)
            {
                var b = new MatchBall { X = p.X, Y = p.Y };
                Kicking.Kick(b, p, MatchAction.Shoot, 105000, 35750, 0, PitchSurface.Dry, false,
                    Restart.DirectFreeKick, new SimulationRandom(i));
                while (b.X < 90450) BallPhysics.Step(b, PitchSurface.Dry);
                if (b.Z < 2020) continue;
                for (int t = 0; t < 60; t++)
                {
                    var exit = BallPhysics.Step(b, PitchSurface.Dry);
                    if (exit == BallExit.RightGoal) over++;
                    if (exit != BallExit.None) break;
                }
            }
            Assert.That(over, Is.GreaterThan(5));
        }
    }
}
