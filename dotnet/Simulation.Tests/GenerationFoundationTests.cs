using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class GenerationFoundationTests
    {
        [Test]
        public void SplitMix64MatchesReferenceSequenceIncludingWrapAround()
        {
            var random = new SimulationRandom(0);
            Assert.That(Enumerable.Range(0, 5).Select(_ => random.NextUInt64()), Is.EqualTo(new ulong[]
            {
                0xe220a8397b1dcdaf, 0x6e789e6aa1b965f4, 0x06c45d188009454f,
                0xf88bb8a8724c81ec, 0x1b39896a51a8749b
            }));
        }

        [Test]
        public void RestoredStateContinuesExactly()
        {
            var first = new SimulationRandom(ulong.MaxValue);
            first.NextInt(-4, 17);
            var second = new SimulationRandom(first.State);
            for (int i = 0; i < 100; i++)
                Assert.That(first.NextUInt64(), Is.EqualTo(second.NextUInt64()));
        }

        [Test]
        public void IntervalIsHalfOpenAndWorksAcrossTheSignBoundary()
        {
            var random = new SimulationRandom(12);
            Assert.That(random.NextInt(-3, -2), Is.EqualTo(-3));
            Assert.That(Enumerable.Range(0, 100).Select(_ => random.NextInt(-2, 3)).Distinct(),
                Is.EquivalentTo(new[] { -2, -1, 0, 1, 2 }));
            Assert.That(random.NextInt(int.MinValue, int.MaxValue), Is.LessThan(int.MaxValue));
            Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt(4, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt(5, 4));
        }

        [Test]
        public void BlocklistRecognizesAccentCasePunctuationAndWhitespaceVariants()
        {
            const string forbidden = "Éxempla-Azul";
            var blocklist = new NameBlocklist(NameBlocklist.Fingerprint(forbidden) + "\r\n");
            Assert.That(blocklist.Contains("  example  "), Is.False);
            Assert.That(blocklist.Contains("EXEMPLA   azul"), Is.True);
            Assert.That(blocklist.Contains("E\u0301xempla'Azul"), Is.True);
        }

        [TestCase("")]
        [TestCase("not-a-digest")]
        [TestCase("zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz")]
        public void InvalidBlocklistsCannotSilentlyDisableChecks(string data)
        {
            Assert.Throws<FormatException>(() => new NameBlocklist(data));
        }
    }
}
