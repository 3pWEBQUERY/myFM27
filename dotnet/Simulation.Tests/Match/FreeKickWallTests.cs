using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 34000)]
        [TestCase(1, 34000)]
        [TestCase(0, 18500)]
        [TestCase(0, 47200)]
        [TestCase(1, 18500)]
        [TestCase(1, 47200)]
        public void FreeKickWallFacesTheBallAcrossTheLineToGoal(int side, int y)
        {
            var game = Game();
            int sign = side == 0 ? 1 : -1;
            int x = side == 0 ? 86500 : 18500;
            game.Stop(side, Restart.DirectFreeKick, x, y);
            int dx = sign * 18500, dy = 34000 - y;
            int length = MatchMath.Length(dx, dy);
            var wall = game.Players.Skip(11 * (1 - side) + 1).Take(4).ToArray();
            for (int i = 0; i < wall.Length; i++)
            {
                int rx = wall[i].TargetX - x, ry = wall[i].TargetY - y;
                Assert.That(MatchMath.Length(rx, ry), Is.AtLeast(9150));
                Assert.That((dx * rx + dy * ry) / length, Is.EqualTo(9250).Within(3));
                Assert.That(sign * (dx * ry - dy * rx) / length, Is.EqualTo(720 * i - 1080).Within(3));
            }
        }

        private MatchEngine WallShot(int side)
        {
            var game = Game(271);
            var taker = game.Players[11 * side + 7];
            int sign = taker.Direction;
            taker.X = side == 0 ? 81300 : 23700;
            taker.Y = 34000;
            foreach (var p in game.Players)
            {
                p.Active = p == taker || p.Side != side && p.Index % 11 is >= 1 and <= 4;
                if (!p.Active || p == taker) continue;
                p.X = p.TargetX = taker.X + sign * 9250;
                p.Y = p.TargetY = 34000 + (2 * (p.Index % 11) - 5) * 360;
                p.FacingX = -1000 * sign; p.FacingY = 0;
                p.VX = p.VY = 0;
            }
            game.SetScene(taker.Index, Restart.DirectFreeKick);
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Restart, Is.EqualTo(Restart.DirectFreeKick));
            return game;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FreeKickWallStaysTogetherWhileTheShotIsApproaching(int side)
        {
            var game = WallShot(side);
            var wall = game.Players.Where(p => p.Active && p.Side != side).ToArray();
            var start = wall.Select(p => (p.X,p.Y)).ToArray();
            for (int i = 0; i < 6; i++) game.Step();
            Assert.That((wall[0].X - game.Ball.X) * wall[0].Direction, Is.Negative);
            Assert.That(wall.Select(p => (p.X,p.Y)), Is.EqualTo(start));
            Assert.That(wall.All(p => p.Vision.Ball.Known && p.NextThink > game.Tick), Is.True);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FreeKickWallBreaksWhenTheShotHasPassed(int side)
        {
            var game = WallShot(side);
            var wall = game.Players.Where(p => p.Active && p.Side != side).ToArray();
            foreach (var player in wall) player.NextThink = game.Tick + 1;
            game.Ball.X = wall[0].X - 1800 * wall[0].Direction;
            game.Ball.Y = 34000;
            game.Ball.VX = -1000 * wall[0].Direction;
            game.Ball.VY = 0;
            game.Ball.Z = 1600;
            foreach (var player in wall) Motion.Face(player, game.Ball.X, game.Ball.Y);
            game.Step();
            Assert.That(wall.Any(p => p.Speed > 0), Is.True);
        }
    }
}
