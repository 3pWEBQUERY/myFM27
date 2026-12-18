using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class SceneSuiteTests
    {
        private static string Data => Path.Combine(AppContext.BaseDirectory, "Data");
        private static string Source => File.ReadAllText(Path.Combine(Data, "MatchScenes.txt"));

        [Test]
        public void InputsAndLimitsAreThePreregisteredCatalogue()
        {
            var bytes = File.ReadAllBytes(Path.Combine(Data, "MatchScenes.txt"));
            var digest = Convert.ToHexString(SHA256.HashData(bytes));
            Assert.That(digest, Is.EqualTo("2007E6C9A5563500046556967744CD602CA23410610261F6679118FA085A5F60"));
        }

        [Test]
        public void CatalogueContainsTheFourRequiredSituationsAndEveryRestart()
        {
            var suite = SceneSuite.LoadDirectory(Data);
            var scenes = suite.Definitions;
            Assert.That(scenes.Count, Is.EqualTo(30));
            Assert.That(scenes.Select(s => s.Id), Is.EqualTo(Enumerable.Range(1, 30)));
            Assert.That(scenes.Select(s => s.Name).Distinct().Count(), Is.EqualTo(30));
            Assert.That(scenes.Take(4).Select(s => s.Name), Is.EqualTo(new[]
                { "Konter zwei gegen eins", "Ecke von links", "Pressingfalle an der Seitenlinie", "Eins gegen eins vor dem Tor" }));
            Assert.That(scenes.Select(s => s.Restart).Distinct(), Is.EquivalentTo(Enum.GetValues<Restart>()));
            Assert.That(scenes.All(s => s.Positions.Length == 22 && s.Ticks > 0 &&
                s.Minimum < s.Maximum && s.Maximum - s.Minimum < 1000), Is.True);
        }

        [TestCase(0, "2")]
        [TestCase(1, "")]
        [TestCase(2, "Unbekannt")]
        [TestCase(3, "22")]
        [TestCase(3, "9+2000,3000,109,20,0,0,Shoot")]
        [TestCase(3, "9+2000,3000,110,20,0,0,Unknown")]
        [TestCase(3, "9+2000,3000,110,20,0,Shoot")]
        [TestCase(4, "Unbekannt")]
        [TestCase(4, "1")]
        [TestCase(4, "Penalty")]
        [TestCase(5, "0")]
        [TestCase(6, "2")]
        [TestCase(7, "Unbekannt")]
        [TestCase(8, "1000")]
        [TestCase(9, "1001")]
        [TestCase(10, "22:600,200")]
        [TestCase(10, "1:1051,0")]
        [TestCase(10, "1:500,681")]
        [TestCase(10, "1:500,300,500,500")]
        [TestCase(10, "1:500,200 1:900,300")]
        [TestCase(10, "1:600,200 2:600,200")]
        public void InvalidInputsAreRejectedBeforeSimulation(int column, string badValue)
        {
            string first = Source.Split('\n').Single(line => line.StartsWith("1|", StringComparison.Ordinal));
            string[] fields = first.Split('|');
            fields[column] = badValue;
            Assert.Throws<FormatException>(() => SceneSuite.Parse(Source.Replace(first, string.Join("|", fields))));
        }

        [TestCase("17|", "9:524,340")]
        [TestCase("18|", "0:56,302")]
        [TestCase("19|", "1:507,10")]
        [TestCase("2|", "5:1047,5")]
        [TestCase("23|", "9:942,340")]
        public void MisplacedRestartsAreRejected(string start, string changes)
        {
            string original = Source.Split('\n').Single(line => line.StartsWith(start, StringComparison.Ordinal));
            string[] fields = original.Split('|');
            fields[10] = changes;
            Assert.Throws<FormatException>(() => SceneSuite.Parse(Source.Replace(original, string.Join("|", fields))));
        }

        [Test]
        public void MissingOrExtraScenesAreRejected()
        {
            string last = Source.Split('\n').Single(line => line.StartsWith("30|", StringComparison.Ordinal));
            Assert.Throws<FormatException>(() => SceneSuite.Parse(Source.Replace(last, "")));
            Assert.Throws<FormatException>(() => SceneSuite.Parse(Source + "\n" + last));
        }

        [Test]
        public void RequiredSampleSizeAndBothEndpointsAreStrictlyChecked()
        {
            var def = SceneSuite.Parse(Source).Definitions[0];
            bool Accepted(int hits, int total)
            {
                var tally = new SceneTally();
                for (int i = 0; i < total; i++) tally.Add((ulong)i, i < hits);
                return tally.Report(def, 0).Passed;
            }

            Assert.That(Accepted(def.Minimum, 1000), Is.True);
            Assert.That(Accepted(def.Maximum, 1000), Is.True);
            Assert.That(Accepted(def.Minimum - 1, 1000), Is.False);
            Assert.That(Accepted(def.Maximum + 1, 1000), Is.False);
            Assert.That(Accepted((def.Minimum + def.Maximum) / 20, 99), Is.False);
            Assert.That(Accepted((def.Minimum + def.Maximum) / 20, 100), Is.True);
        }

        [Test]
        public void TallyRetainsFirstObservedExamplesAndTheDenominator()
        {
            var def = SceneSuite.Parse(Source).Definitions[1];
            var tally = new SceneTally();
            tally.Add(410, false);
            tally.Add(411, true);
            tally.Add(412, true);
            var report = tally.Report(def, 410);
            Assert.That(report.FirstSeed, Is.EqualTo(410));
            Assert.That(report.FirstHitSeed, Is.EqualTo(411));
            Assert.That(report.FirstMissSeed, Is.EqualTo(410));
            Assert.That(report.Trials, Is.EqualTo(3));
            Assert.That(report.Successes, Is.EqualTo(2));
            Assert.That(report.Passed, Is.False);
        }
    }
}
