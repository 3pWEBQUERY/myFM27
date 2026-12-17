using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (int speed, int lift, int wall, int goal) WallFlight(
            int side, int distance, int offset, int gap, int lateral, ulong seed = 660802)
        {
            var game = Game(271);
            var taker = game.Players[11 * side + 7];
            int dir = taker.Direction;
            taker.X = side == 0 ? 105000 - distance : distance;
            taker.Y = 34000;
            taker.FacingX = dir * 1000;
            taker.FacingY = 0;
            taker.VX = taker.VY = 0;
            taker.Boost(PlayerAttribute.FreeKicks, 20);
            taker.Boost(PlayerAttribute.Technique, 20);
            var ball = game.Ball;
            ball.X = taker.X; ball.Y = taker.Y; ball.Z = 110;
            var defender = game.Players[11 * (1 - side) + 4];
            foreach (var p in game.Players) p.Active = p == taker || p == defender;
            defender.X = ball.X + dir * gap;
            defender.Y = 34000 + lateral;
            taker.Vision.Observe(taker, game.Players, ball, taker.Index, side, 5);
            var rng = new SimulationRandom(seed);
            var control = new SimulationRandom(seed);
            for (int i = 0; i < 3; i++) control.NextInt(-1000, 1001);
            Kicking.Kick(ball, taker, MatchAction.Shoot, ball.X + dir * distance, 34000 + offset,
                0, PitchSurface.Dry, false, Restart.DirectFreeKick, rng);
            Assert.That(rng.State, Is.EqualTo(control.State));
            int Height(int dx) => 110 + BallPhysics.FreeFlight(new MatchBall(), ball.VX, ball.VY, ball.VZ,
                ball.Spin, dir * dx, 0).Height;
            return (dir * ball.VX, ball.VZ, Height(9250), Height(distance));
        }

        [TestCase(0, 16500, 0)]
        [TestCase(1, 16500, 0)]
        [TestCase(0, 18000, 1600)]
        [TestCase(1, 18000, -1600)]
        [TestCase(0, 19000, -2700)]
        [TestCase(1, 19000, 2700)]
        public void VisibleWallAllowsAShortFreeKickToRiseAndDip(int side, int distance, int offset)
        {
            var kick = WallFlight(side, distance, offset, 9250, 360);
            TestContext.Progress.WriteLine($"Freistoss {side}/{distance}/{offset} · Mauer {kick.wall} mm · Torhöhe {kick.goal} mm");
            Assert.That(kick.wall, Is.AtLeast(2220));
            Assert.That(kick.goal, Is.InRange(300, 2250));
        }

        [TestCase(0, 16500)]
        [TestCase(1, 16500)]
        [TestCase(0, 18000)]
        [TestCase(1, 18000)]
        public void TheWallChangesTheIntendedArcBeforeExecutionNoise(int side, int distance)
        {
            var clear = WallFlight(side, distance, 0, -9250, 0);
            var adjusted = WallFlight(side, distance, 0, 9250, -360);
            Assert.That(adjusted.wall, Is.GreaterThan(clear.wall));
            Assert.That(adjusted.speed, Is.AtMost(clear.speed));
            Assert.That(WallFlight(side, distance, 0, 7600, 0), Is.EqualTo(clear));
            Assert.That(WallFlight(side, distance, 0, 9250, 3400), Is.EqualTo(clear));
            Assert.That(WallFlight(side, distance, 0, 9250, -360, 123), Is.Not.EqualTo(adjusted));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AFreeKickAlreadyClearingTheWallKeepsItsImpulse(int side)
        {
            var clear = WallFlight(side, 24000, 0, -9250, 0);
            Assert.That(clear.wall, Is.GreaterThan(2300));
            Assert.That(WallFlight(side, 24000, 0, 9250, 360), Is.EqualTo(clear));
        }
    }
}
