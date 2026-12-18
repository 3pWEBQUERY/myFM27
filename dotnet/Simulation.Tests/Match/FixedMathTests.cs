using System;
using System.Linq;
using System.Security.Cryptography;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // V15: eigene, getestete Tabellenfunktionen ohne Gleitkommazahlen.
    public sealed class FixedMathTests
    {
        [Test]
        public void SineAndCosineMatchTheReferenceOverTheFullCircle()
        {
            double worst = 0;
            for (int angle = 0; angle < FixedMath.FullTurn; angle++)
            {
                double radians = angle * Math.PI / 32768;
                worst = Math.Max(worst, Math.Abs(FixedMath.Sin(angle) - Math.Sin(radians) * 65536));
                worst = Math.Max(worst, Math.Abs(FixedMath.Cos(angle) - Math.Cos(radians) * 65536));
            }
            TestContext.Progress.WriteLine(FormattableString.Invariant($"Sinus und Kosinus: grösste Abweichung {worst:F3} von 65536 Teilen."));
            Assert.That(worst, Is.LessThan(1.0));
        }

        [Test]
        public void SineIsExactAtTheAxesAndSymmetric()
        {
            Assert.That(FixedMath.Sin(0), Is.Zero);
            Assert.That(FixedMath.Sin(FixedMath.QuarterTurn), Is.EqualTo(FixedMath.One));
            Assert.That(FixedMath.Sin(FixedMath.HalfTurn), Is.Zero);
            Assert.That(FixedMath.Sin(3 * FixedMath.QuarterTurn), Is.EqualTo(-FixedMath.One));
            Assert.That(FixedMath.Cos(0), Is.EqualTo(FixedMath.One));
            Assert.That(FixedMath.Cos(FixedMath.HalfTurn), Is.EqualTo(-FixedMath.One));
            for (int angle = 0; angle < FixedMath.FullTurn; angle += 7)
            {
                Assert.That(FixedMath.Sin(-angle), Is.EqualTo(-FixedMath.Sin(angle)));
                Assert.That(FixedMath.Sin(angle + FixedMath.HalfTurn), Is.EqualTo(-FixedMath.Sin(angle)));
                Assert.That(FixedMath.Sin(FixedMath.HalfTurn - angle), Is.EqualTo(FixedMath.Sin(angle)));
                Assert.That(FixedMath.Sin(angle + FixedMath.FullTurn * 3), Is.EqualTo(FixedMath.Sin(angle)));
                long unit = (long)FixedMath.Sin(angle) * FixedMath.Sin(angle) + (long)FixedMath.Cos(angle) * FixedMath.Cos(angle);
                Assert.That(unit, Is.EqualTo(1L << 32).Within(1L << 18));
            }
        }

        [Test]
        public void ArcTangentMatchesTheReferenceInAllQuadrants()
        {
            var random = new SimulationRandom(15);
            double worst = 0;
            for (int i = 0; i < 200_000; i++)
            {
                int x = random.NextInt(-2_100_000, 2_100_001), y = random.NextInt(-1_400_000, 1_400_001);
                if (x == 0 && y == 0) continue;
                double expected = Math.Atan2(y, x) * 32768 / Math.PI;
                if (expected < 0) expected += 65536;
                double difference = Math.Abs(FixedMath.Atan2(y, x) - expected);
                worst = Math.Max(worst, Math.Min(difference, 65536 - difference));
            }
            TestContext.Progress.WriteLine(FormattableString.Invariant($"Arkustangens: grösste Abweichung {worst:F3} von 65536 Winkelteilen."));
            Assert.That(worst, Is.LessThan(0.75));
        }

        [Test]
        public void ArcTangentIsExactOnAxesAndDiagonalsAndHandlesExtremes()
        {
            Assert.That(FixedMath.Atan2(0, 0), Is.Zero);
            Assert.That(FixedMath.Atan2(0, 5), Is.Zero);
            Assert.That(FixedMath.Atan2(5, 5), Is.EqualTo(8192));
            Assert.That(FixedMath.Atan2(5, 0), Is.EqualTo(16384));
            Assert.That(FixedMath.Atan2(5, -5), Is.EqualTo(24576));
            Assert.That(FixedMath.Atan2(0, -5), Is.EqualTo(32768));
            Assert.That(FixedMath.Atan2(-5, -5), Is.EqualTo(40960));
            Assert.That(FixedMath.Atan2(-5, 0), Is.EqualTo(49152));
            Assert.That(FixedMath.Atan2(-5, 5), Is.EqualTo(57344));
            Assert.That(FixedMath.Atan2(long.MaxValue, long.MaxValue), Is.EqualTo(8192));
            Assert.That(FixedMath.Atan2(-long.MaxValue, 1), Is.EqualTo(49152));
            Assert.That(FixedMath.Atan2(1, long.MaxValue), Is.Zero);
        }

        [Test]
        public void AngleAndVectorSurviveTheRoundTrip()
        {
            for (int angle = 0; angle < FixedMath.FullTurn; angle += 3)
            {
                int back = FixedMath.Atan2(FixedMath.Sin(angle), FixedMath.Cos(angle));
                Assert.That(Math.Abs(FixedMath.Turn(angle, back)), Is.LessThanOrEqualTo(1), angle.ToString());
            }
        }

        [Test]
        public void SquareRootIsTheExactFloorIncludingTheLimits()
        {
            Assert.That(FixedMath.Sqrt(0), Is.Zero);
            Assert.That(new long[] { 1, 2, 3, 4, 8, 9, 15, 16, 17 }.Select(FixedMath.Sqrt), Is.EqualTo(new[] { 1, 1, 1, 2, 2, 3, 3, 4, 4 }));
            Assert.That(FixedMath.Sqrt((long)int.MaxValue * int.MaxValue), Is.EqualTo(int.MaxValue));
            Assert.That(FixedMath.Sqrt((long)int.MaxValue * int.MaxValue - 1), Is.EqualTo(int.MaxValue - 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => FixedMath.Sqrt(-1));
            var random = new SimulationRandom(4);
            for (int i = 0; i < 200_000; i++)
            {
                long value = (long)(random.NextUInt64() >> random.NextInt(2, 64));
                long root = FixedMath.Sqrt(value);
                Assert.That(root * root <= value && (root + 1) * (root + 1) > value, Is.True, value.ToString());
            }
            Assert.That(FixedMath.Length(3_000_000, 4_000_000), Is.EqualTo(5_000_000));
        }

        [Test]
        public void TurnIsTheShortestSignedRotationAndProductsRoundSymmetrically()
        {
            Assert.That(FixedMath.Turn(100, 300), Is.EqualTo(200));
            Assert.That(FixedMath.Turn(300, 100), Is.EqualTo(-200));
            Assert.That(FixedMath.Turn(65000, 500), Is.EqualTo(1036));
            Assert.That(FixedMath.Turn(500, 65000), Is.EqualTo(-1036));
            Assert.That(FixedMath.Turn(0, 32768), Is.EqualTo(-32768));
            Assert.That(FixedMath.Mul(1000, FixedMath.One / 2), Is.EqualTo(500));
            Assert.That(FixedMath.Mul(-1000, FixedMath.One / 2), Is.EqualTo(-500));
            Assert.That(FixedMath.Mul(3, FixedMath.One / 2), Is.EqualTo(2));
            Assert.That(FixedMath.Mul(-3, FixedMath.One / 2), Is.EqualTo(-2));
            Assert.That(FixedMath.Mul(40_000, -FixedMath.One), Is.EqualTo(-40_000));
            Assert.That(FixedMath.Ratio(2_000_000, 3_000, 1_000), Is.EqualTo(6_000_000));
        }

        // Die Tabellen müssen auf jedem Gerät Bit für Bit gleich sein (ME-04).
        [Test]
        public void TablesHaveTheSameFingerprintOnEveryDevice()
        {
            using var sha = SHA256.Create();
            var bytes = new byte[FixedMath.FullTurn * 8];
            for (int angle = 0; angle < FixedMath.FullTurn; angle++)
            {
                BitConverter.TryWriteBytes(bytes.AsSpan(angle * 8), FixedMath.Sin(angle));
                BitConverter.TryWriteBytes(bytes.AsSpan(angle * 8 + 4),
                    FixedMath.Atan2(FixedMath.Sin(angle * 5), 40_000 + (angle & 255)));
            }
            string fingerprint = Convert.ToHexString(sha.ComputeHash(bytes));
            TestContext.Progress.WriteLine("SHA-256 Rechentabellen " + fingerprint);
            Assert.That(fingerprint, Is.EqualTo(Expected));
        }

        private const string Expected = "005B39BFA4B7E23E791DAE5C8E5E516894574BA241C6A3E269BA148A503D0EB1";
    }
}
