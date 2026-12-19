using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class DecisionProbeTests
    {
        private MatchFactory factory = null!;

        [OneTimeSetUp]
        public void Prepare()
        {
            factory = MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
        }

        [TestCase("Vision")]
        [TestCase("Concentration")]
        [TestCase("Anticipation")]
        [TestCase("Decisions")]
        [TestCase("Flair")]
        [TestCase("Bravery")]
        [TestCase("Composure")]
        [TestCase("Determination")]
        [TestCase("Teamwork")]
        [TestCase("OffTheBall")]
        [TestCase("Positioning")]
        [TestCase("Marking")]
        [TestCase("WorkRate")]
        [TestCase("Leadership")]
        [TestCase("Communication")]
        [TestCase("Dribbling")]
        [TestCase("Footwork")]
        [TestCase("Mentality")]
        [TestCase("Tempo")]
        [TestCase("Width")]
        [TestCase("Passing")]
        [TestCase("Risk")]
        [TestCase("Press")]
        [TestCase("Line")]
        [TestCase("Tackling")]
        [TestCase("TimeWasting")]
        public void PairedSamplesChangeOnlyTheExpectedIndicator(string name)
        {
            var result = DecisionProbes.Measure(factory, name, 256);
            Assert.That(result.Change, Is.Positive, name);
            Assert.That(result.UnrelatedChange, Is.Zero, name);
            Assert.That(DecisionProbes.Measure(factory, name, 256), Is.EqualTo(result));
            var minimum = DecisionProbes.Measure(factory, name, 100);
            Assert.That(minimum.Change, Is.Positive, name);
            Assert.That(minimum.UnrelatedChange, Is.Zero, name);
            TestContext.Progress.WriteLine(FormattableString.Invariant(
                $"{name} · 256 Paare · Veränderung {result.Change:F4} · Kontrolle {result.UnrelatedChange:F4}"));
        }

        [Test]
        public void UnknownMeasurementsAndEmptySamplesAreRejected()
        {
            Assert.Throws<ArgumentException>(() => DecisionProbes.Measure(factory, "Unknown", 100));
            Assert.Throws<ArgumentOutOfRangeException>(() => DecisionProbes.Measure(factory, "Vision", 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => DecisionProbes.Measure(factory, "Vision", 99));
        }
    }
}
