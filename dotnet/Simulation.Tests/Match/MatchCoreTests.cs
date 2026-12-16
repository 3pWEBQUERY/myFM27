using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class MatchCoreTests
    {
        [TestCase(0, 0, 0)]
        [TestCase(-3000, 4000, 5000)]
        [TestCase(105000, 68000, 125095)]
        [TestCase(1, 1, 1)]
        public void DistanceIsAnIntegerInMillimetres(int x, int y, int distance)
            => Assert.That(MatchMath.Length(x, y), Is.EqualTo(distance));

        [Test]
        public void AttributeExperimentIsLimitedAndDoesNotChangeTheCareer()
        {
            var rules = WorldRules.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
            var profile = PlayerProfile.Generate(new SimulationRandom(31), Position.Striker, 180, 27, rules.Players);
            var p = new MatchPlayer(10, profile);
            var before = profile.Attribute(PlayerAttribute.Finishing);
            p.Boost(PlayerAttribute.Finishing, 5);
            Assert.That(p.Skill(PlayerAttribute.Finishing), Is.EqualTo(Math.Min(before + 5, 20)));
            Assert.That(profile.Attribute(PlayerAttribute.Finishing), Is.EqualTo(before));
            Assert.That(p.Skill(PlayerAttribute.Stamina), Is.EqualTo(profile.Attribute(PlayerAttribute.Stamina)));
            Assert.That(p.Keeper, Is.False);
            Assert.That(p.Side, Is.Zero);
        }
    }
}
