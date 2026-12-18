using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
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

        [Test]
        public void FingerprintFollowsTheDocumentedRuleOnEveryThread()
        {
            // Unabhängig mit sha256sum berechnet: SHA-256 von «ABC».
            Assert.That(NameBlocklist.Fingerprint(" a-b c! "),
                Is.EqualTo("B5D4045C3F466FA91FE2CC6ABE79232A1A57CDF104F7A26E716E0A1E2789DF78"));

            static string Reference(string name)
            {
                var text = new StringBuilder();
                foreach (char c in name.Normalize(NormalizationForm.FormD))
                {
                    if (c == '\u00df' || c == '\u1e9e') text.Append("SS");
                    else if (char.IsLetterOrDigit(c)) text.Append(char.ToUpperInvariant(c));
                }
                return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
            }

            const string alphabet = "abcXYZ019 -'.\u00df\u1e9e\u00e9\u00fc\u00f1\u0131\u0130\u0301\u0142\u00f8\u01c6\u03c3\u0416\u4e2d\u0663";
            var random = new SimulationRandom(2026);
            var names = new string[20000];
            for (int i = 0; i < names.Length; i++)
            {
                var name = new StringBuilder("n");
                for (int length = random.NextInt(0, 40); length > 0; length--)
                    name.Append(alphabet[random.NextInt(0, alphabet.Length)]);
                names[i] = name.ToString();
            }
            string[] expected = names.Select(Reference).ToArray();

            var results = new string[8][];
            Parallel.For(0, results.Length, new ParallelOptions { MaxDegreeOfParallelism = results.Length },
                thread => results[thread] = names.Select(NameBlocklist.Fingerprint).ToArray());
            foreach (var result in results) Assert.That(result, Is.EqualTo(expected));
            Assert.That(expected.Distinct().Count(), Is.GreaterThan(18000));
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
