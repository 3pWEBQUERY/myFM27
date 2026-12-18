using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class MotionProbeTests
    {
        private readonly WorldRules rules = WorldRules.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));

        [Test]
        public void PairedTrialsShowAnEffectAndKeepTheirControlStable()
        {
            int count = 0;
            foreach (PlayerAttribute attribute in Enum.GetValues(typeof(PlayerAttribute)))
            {
                if (!MotionProbes.Supports(attribute)) continue;
                var (change, unrelated) = MotionProbes.Measure(rules, attribute.ToString(), 100);
                TestContext.Progress.WriteLine(FormattableString.Invariant(
                    $"ME-05 {attribute} +5 Δ={change} Kontrolle={unrelated}"));
                Assert.That(change, Is.GreaterThan(0), attribute.ToString());
                Assert.That(unrelated, Is.Zero, attribute.ToString());
                count++;
            }
            Assert.That(count, Is.EqualTo(26));
        }

        [Test]
        public void LabProbesAreDeterministicAndRejectUnknownAttributes()
        {
            var first = MotionProbes.Measure(rules, "Anticipation", 128);
            Assert.That(MotionProbes.Measure(rules, "Anticipation", 128), Is.EqualTo(first));
            Assert.Throws<ArgumentException>(() => MotionProbes.Measure(rules, "Passing", 100));
            Assert.Throws<ArgumentException>(() => MotionProbes.Measure(rules, "1", 100));
            Assert.Throws<ArgumentOutOfRangeException>(() => MotionProbes.Measure(rules, "Pace", 0));
        }
    }
}
