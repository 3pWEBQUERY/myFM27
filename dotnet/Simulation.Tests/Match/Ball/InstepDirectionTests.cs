using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class InstepDirectionTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private MatchPlayer Striker(int direction)
        {
            var p = new MatchPlayer(direction == 1 ? 9 : 20,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 140, 26, rules))
            {
                X = 52500, Y = 34000, FacingX = direction * 1000, FacingY = 0,
                VX = direction * 210, VY = 0, Fatigue = 0
            };
            foreach (var attribute in new[] { Technique, Strength, LongShots, Finishing, FreeKicks })
                p.Boost(attribute, (attribute == Strength ? 15 : 11) - p.Skill(attribute));
            return p;
        }

        private static ulong SeedFor(int draw)
        {
            for (ulong seed = 1; seed <= 50000; seed++)
                if (new SimulationRandom(seed).NextInt(-1000, 1001) == draw) return seed;
            throw new InvalidOperationException("Keine passende Ziehung im Testbereich.");
        }

        // Querfehler in Millimetern pro Meter entlang der Zielachse.
        private static double Slope(MatchPlayer p, int range, int draw, Restart restart, int pressure)
        {
            var b = new MatchBall { X = p.X, Y = p.Y, Z = 110 };
            ulong seed = SeedFor(draw);
            var rng = new SimulationRandom(seed);
            var control = new SimulationRandom(seed);
            for (int i = 0; i < 3; i++) control.NextInt(-1000, 1001);
            var kind = Kicking.Kick(b, p, MatchAction.Shoot, p.X + range * p.Direction, p.Y,
                pressure, PitchSurface.Dry, false, restart, rng);
            Assert.That(kind, Is.EqualTo(ShotKind.Power));
            Assert.That(rng.State, Is.EqualTo(control.State));
            Assert.That(b.VX * p.Direction, Is.Positive);
            return 1000.0 * b.VY / b.VX;
        }

        [TestCase(1, 13500, 0.75)]
        [TestCase(-1, 13500, 0.75)]
        [TestCase(1, 15750, 0.625)]
        [TestCase(-1, 15750, 0.625)]
        [TestCase(1, 18000, 0.50)]
        [TestCase(-1, 18000, 0.50)]
        [TestCase(1, 24000, 0.50)]
        [TestCase(-1, 24000, 0.50)]
        public void DistanceGraduallyConcentratesTheDirectionAroundTheAim(int direction, int range, double fraction)
        {
            var p = Striker(direction);
            double At(int u) => Slope(p, range, u, Restart.None, 30);
            double extreme = At(1000);
            Assert.That(extreme, Is.GreaterThan(200));
            Assert.That(At(-1000), Is.EqualTo(-extreme).Within(2));
            Assert.That(At(0), Is.Zero);
            TestContext.Progress.WriteLine($"Vollspann {direction} · {range} mm · Anteil bei Ziehung 750 {At(750)/extreme:F4}");
            Assert.That(At(750)/extreme, Is.EqualTo(fraction).Within(0.015));
            Assert.That(At(-750)/extreme, Is.EqualTo(-fraction).Within(0.015));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void PressureWidensTheErrorWithoutFlatteningTheDistribution(int direction)
        {
            var p = Striker(direction);
            double At(int u, int pressure) => Slope(p, 23000, u, Restart.None, pressure);
            foreach (int pressure in new[] { 0, 50, 100 })
            {
                double edge = At(1000, pressure);
                Assert.That(At(360, pressure) / edge, Is.EqualTo(0.2).Within(0.015));
                Assert.That(At(960, pressure) / edge, Is.EqualTo(0.8).Within(0.015));
            }
            Assert.That(At(750, 0), Is.LessThan(At(750, 50)));
            Assert.That(At(750, 50), Is.LessThan(At(750, 100)));
        }

        [TestCase(1, Restart.DirectFreeKick, 22500)]
        [TestCase(-1, Restart.DirectFreeKick, 22500)]
        [TestCase(1, Restart.Penalty, 11000)]
        [TestCase(-1, Restart.Penalty, 11000)]
        public void DeadBallKicksKeepTheirOriginalErrorProfile(int direction, Restart restart, int range)
        {
            var p = Striker(direction);
            double At(int u) => Slope(p, range, u, restart, 0);
            Assert.That(At(750) / At(1000), Is.EqualTo(0.75).Within(0.015));
        }
    }
}
