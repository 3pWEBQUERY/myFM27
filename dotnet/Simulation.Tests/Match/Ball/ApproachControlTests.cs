using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ApproachControlTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        // Die Schärfe hängt bereits vom Anlauf ab. Darum den Querfehler
        // pro zehn Meter und nicht die seitliche Geschwindigkeit messen.
        private long CrossTrackError(int direction, int dx, int dy, int approach, int sideways, int pressure)
        {
            var p = new MatchPlayer(direction > 0 ? 9 : 20,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
            {
                X = 52500, Y = 34000, FacingX = 1000 * direction, FacingY = 0,
                VX = direction * approach, VY = sideways, Fatigue = 0
            };
            p.Boost(Technique, 20 - p.Skill(Technique));
            p.Boost(LongShots, 20 - p.Skill(LongShots));
            var aim = new MatchBall { X = p.X, Y = p.Y, Z = 110 };
            Kicking.Kick(aim, p, MatchAction.Shoot, p.X + dx * direction,
                p.Y + dy, 0, PitchSurface.Dry, false, Restart.None, new SimulationRandom(660802));
            p.Boost(LongShots, -7);
            var rng = new SimulationRandom(8238);
            long total = 0;
            for (int i = 0; i < 256; i++)
            {
                var b = new MatchBall { X = p.X, Y = p.Y, Z = 110 };
                var kind = Kicking.Kick(b, p, MatchAction.Shoot, b.X + dx * direction,
                    b.Y + dy, pressure, PitchSurface.Dry, false, Restart.None, rng);
                Assert.That(kind, Is.EqualTo(dy == 0 ? ShotKind.Power : ShotKind.Curled));
                // Beim Schlenzer die Richtung gegen den ungestreuten
                // Kontakt messen. Dessen Vorhalt gleicht die Drehung aus.
                long along = (long)aim.VX * b.VX + (long)aim.VY * b.VY;
                long across = (long)aim.VX * b.VY - (long)aim.VY * b.VX;
                Assert.That(along, Is.Positive);
                total += Math.Abs(across * 10000 / along);
            }
            return total;
        }

        [TestCase(1, 0)]
        [TestCase(-1, 0)]
        [TestCase(1, 3000)]
        [TestCase(-1, -3000)]
        public void BalancedApproachIsMoreAccurateThanRetreatAtTheSamePace(int direction, int side)
        {
            long forward = CrossTrackError(direction, 21000, side, 180, 0, 0);
            long retreat = CrossTrackError(direction, 21000, side, -180, 0, 0);
            long pressure = CrossTrackError(direction, 21000, side, 180, 0, 85);
            long sideways = CrossTrackError(direction, 21000, side, 0, 180, 0);
            TestContext.Progress.WriteLine($"Anlauf {direction}/{side} · vorwärts {forward}, rückwärts {retreat}, Druck {pressure}, quer {sideways}");
            Assert.That(forward, Is.LessThan(retreat - retreat / 100));
            Assert.That(forward, Is.LessThan(pressure));
            Assert.That(forward, Is.LessThan(sideways));
        }
    }
}
