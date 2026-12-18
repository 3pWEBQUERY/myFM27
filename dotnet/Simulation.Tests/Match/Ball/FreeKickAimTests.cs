using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (int Error, int Height, int Spin, BallExit Exit) FreeKickAtPost(
            int side, int width, int range, int offset, int technique, ulong seed = 660802)
        {
            var match = Game(271);
            var taker = match.Players[11 * side + 7];
            int dir = taker.Direction, goal = side == 0 ? 105000 : 0;
            int aim = 34000 + dir * offset;
            var ball = match.Ball;
            ball.X = taker.X = goal - dir * range;
            ball.Y = taker.Y = 34000 + dir * width;
            ball.Z = 110;
            taker.FacingX = 1000 * dir;
            taker.FacingY = taker.VX = taker.VY = taker.Fatigue = 0;
            taker.Boost(PlayerAttribute.FreeKicks, 20 - taker.Skill(PlayerAttribute.FreeKicks));
            taker.Boost(PlayerAttribute.Technique, technique - taker.Skill(PlayerAttribute.Technique));
            var rng = new SimulationRandom(seed);
            var control = new SimulationRandom(seed);
            for (int i = 0; i < 3; i++) control.NextInt(-1000, 1001);
            var shot = Kicking.Kick(ball, taker, MatchAction.Shoot, goal, aim, 0,
                PitchSurface.Dry, false, Restart.DirectFreeKick, rng);
            Assert.That(shot, Is.EqualTo(ShotKind.Curled));
            Assert.That(rng.State, Is.EqualTo(control.State));
            int spin = ball.Spin;
            BallExit exit = BallExit.None;
            for (int tick = 0; tick < 70 && exit == BallExit.None; tick++)
                exit = BallPhysics.Step(ball, PitchSurface.Dry);
            return ((ball.Y - aim) * dir, ball.Z, spin, exit);
        }

        // Derselbe saubere Kontakt wie beim Strafstosstest. Die Bahn wird
        // hier bis über die reale Torlinie inklusive Rahmenkontakt verfolgt.
        [TestCase(0, 18000, 2600, 20)]
        [TestCase(0, 22000, -2700, 13)]
        [TestCase(0, 27000, 2950, 20)]
        [TestCase(0, 27000, -2950, 13)]
        [TestCase(5200, 24000, 2400, 16)]
        [TestCase(-5200, 24000, -2400, 20)]
        [TestCase(10500, 22400, -2000, 20)]
        [TestCase(-10500, 22400, 2000, 13)]
        [TestCase(15500, 20000, -2600, 15)]
        [TestCase(-15500, 20000, 2600, 19)]
        public void CurvedFreeKickAccountsForSpinUpToTheGoalLine(int width, int range,
            int target, int technique)
        {
            foreach (int side in new[] { 0, 1 })
            {
                var kick = FreeKickAtPost(side, width, range, target, technique);
                TestContext.Progress.WriteLine($"Freistoss {side}/{width}/{range}/{target} · Drall {kick.Spin}, Zielabweichung {kick.Error} mm, Höhe {kick.Height} mm");
                Assert.That(kick.Spin, Is.EqualTo(Math.Sign(target - width) * (10 + technique / 2)));
                Assert.That(kick.Exit, Is.EqualTo(side == 0 ? BallExit.RightGoal : BallExit.LeftGoal));
                Assert.That(Math.Abs(kick.Error), Is.AtMost(BallPhysics.Radius));
            }
        }

        [TestCase(0, 2500)]
        [TestCase(0, -2500)]
        [TestCase(1, 2500)]
        [TestCase(1, -2500)]
        public void FreeKickCurveDoesNotCancelExecutionNoise(int side, int offset)
        {
            var a = FreeKickAtPost(side, 0, 22500, offset, 13, 11);
            var b = FreeKickAtPost(side, 0, 22500, offset, 13, 12);
            Assert.That(a.Spin, Is.EqualTo(b.Spin));
            Assert.That(a.Error, Is.Not.EqualTo(b.Error));
            Assert.That(a, Is.EqualTo(FreeKickAtPost(side, 0, 22500, offset, 13, 11)));
        }
    }
}
