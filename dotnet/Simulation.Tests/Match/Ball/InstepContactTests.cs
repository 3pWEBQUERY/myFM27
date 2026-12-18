using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class InstepContactTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private (ShotKind Kind, int Speed) Strike(int direction, int along, int across,
            int height = 110, int run = 74, Restart restart = Restart.None, bool keeper = false,
            bool bend = false)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18),
                keeper ? Position.Goalkeeper : Position.Striker, 110, 26, rules);
            var p = new MatchPlayer((direction > 0 ? 0 : 11) + (keeper ? 0 : 9), profile)
            {
                X = 52500, Y = 34000, FacingX = direction * 1000, FacingY = 0,
                VX = direction * run, VY = 0, Fatigue = 0
            };
            if (!keeper) p.Boost(Technique, (bend ? 15 : 7) - p.Skill(Technique));
            var b = new MatchBall { X = p.X + direction * along, Y = p.Y + direction * across, Z = height };
            var rng = new SimulationRandom(660802);
            var expected = new SimulationRandom(660802);
            for (int i = 0; i < 3; i++) expected.NextInt(-1000, 1001);
            var kind = Kicking.Kick(b, p, MatchAction.Shoot, b.X + direction * 19000,
                b.Y + (bend ? direction * 3200 : 0), 80, PitchSurface.Dry, false, restart, rng);
            Assert.That(rng.State, Is.EqualTo(expected.State));
            return (kind, MatchMath.Length(b.VX, b.VY));
        }

        [TestCase(1, -1)]
        [TestCase(1, 1)]
        [TestCase(-1, -1)]
        [TestCase(-1, 1)]
        public void ARearContactBesideTheStandingLegNeedsTheInsideOfTheFoot(int direction, int side)
        {
            Assert.That(Strike(direction, -202, side * 521).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(direction, -111, side * 270, 489).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(direction, -110, side * 270).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(direction, -111, side * 269).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(direction, 202, side * 521).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void StretchReducesTheDriveButKeepsTheRunUp(int direction)
        {
            // Der kleine Streufehler bei Startwert 660802 erlaubt eine
            // Toleranz von 5 mm je Schritt, einschliesslich Rundung.
            foreach (int run in new[] { 0, 74 })
            {
                foreach (var (reach, speed) in new[] { (0, 1390), (450, 1390), (850, 1260), (1250, 1130), (1350, 1130) })
                {
                    var shot = Strike(direction, reach, 0, run: run);
                    Assert.That(shot.Kind, Is.EqualTo(ShotKind.Power));
                    Assert.That(shot.Speed, Is.EqualTo(speed + run).Within(5), $"Abstand {reach} mm");
                }
                Assert.That(Strike(direction, 0, 850, run: run).Speed, Is.EqualTo(1260 + run).Within(5));
            }
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheStandingLegRuleOnlyAppliesToLowOpenPlayOutfieldDrives(int direction)
        {
            var volley = Strike(direction, -202, 521, 490);
            Assert.That(volley.Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(volley.Speed, Is.EqualTo(1464).Within(5));
            Assert.That(Strike(direction, -202, 521, 1100).Kind, Is.EqualTo(ShotKind.Header));
            Assert.That(Strike(direction, -202, 521, bend: true).Kind, Is.EqualTo(ShotKind.Curled));
            Assert.That(Strike(direction, -202, 521, restart: Restart.DirectFreeKick).Kind, Is.EqualTo(ShotKind.Power));
            var keeper = Strike(direction, -202, 521, keeper: true);
            Assert.That(keeper.Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(keeper.Speed, Is.EqualTo(1464).Within(5));
        }
    }
}
