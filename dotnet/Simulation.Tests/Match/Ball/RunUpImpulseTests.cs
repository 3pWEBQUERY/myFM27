using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class RunUpImpulseTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        // Gegensätzliche Laufrichtungen mit gleichem Tempo, unveränderter
        // Blickrichtung und denselben Schärfe- und Richtungsfehlern.
        private double MeanSpeed(int direction, int vx, int vy, Restart restart)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules);
            var actor = new MatchPlayer(direction > 0 ? 9 : 20, profile)
            {
                X = 52500, Y = 34000, FacingX = direction * 1000, FacingY = 0,
                VX = direction * vx, VY = vy, Fatigue = 0
            };
            var rng = new SimulationRandom(8413);
            double speed = 0;
            for (int i = 0; i < 256; i++)
            {
                var ball = new MatchBall { X = actor.X, Y = actor.Y, Z = 110 };
                var kind = Kicking.Kick(ball, actor, MatchAction.Shoot, actor.X + direction * 21000,
                    actor.Y, 0, PitchSurface.Dry, false, restart, rng);
                Assert.That(kind, Is.EqualTo(ShotKind.Power));
                speed += Math.Sqrt((long)ball.VX * ball.VX + (long)ball.VY * ball.VY);
            }
            return speed / 256;
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void InstepDriveUsesTheForwardComponentOfTheRunUp(int direction)
        {
            double with = MeanSpeed(direction, 180, 0, Restart.None);
            double against = MeanSpeed(direction, -180, 0, Restart.None);
            double diagonal = MeanSpeed(direction, 108, 144, Restart.None);
            TestContext.Progress.WriteLine($"Vollspann {direction} · vorwärts {with:F2}, schräg {diagonal:F2}, rückwärts {against:F2} mm/Schritt");
            Assert.That(with, Is.GreaterThan(diagonal));
            Assert.That(diagonal, Is.GreaterThan(against));
            Assert.That(MeanSpeed(direction, 108, -144, Restart.None), Is.EqualTo(diagonal));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void StationaryFreeKickDoesNotUseThePreviousRunUp(int direction)
        {
            double forward = MeanSpeed(direction, 180, 0, Restart.DirectFreeKick);
            double backward = MeanSpeed(direction, -180, 0, Restart.DirectFreeKick);
            Assert.That(forward, Is.EqualTo(backward));
        }
    }
}
