using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class WorldTests
    {
        [Test]
        public void StrengthFinanceAndFacilityRangesOverlapAcrossDivisions()
        {
            foreach (var country in world.Nations)
            {
                var divisions = world.Competitions.Where(c => c.NationId == country.Id && c.Tier > 0)
                    .OrderBy(c => c.Tier).ToArray();
                var top = divisions[0].ClubIds.Select(world.Club).ToArray();
                var lower = divisions[1].ClubIds.Select(world.Club).ToArray();
                double Strength(Club c) => world.Teams.Single(t => t.ClubId == c.Id && !t.Reserve)
                    .PlayerIds.Average(id => world.Person(id).Profile.Ability);
                void Overlap(string metric, Func<Club, double> selector)
                {
                    double a = top.Min(selector), b = lower.Max(selector);
                    Assert.That(a, Is.LessThanOrEqualTo(b), $"{country.Code} {metric} Min. 1 = {a} / Max. 2 = {b}");
                }
                Assert.Multiple(() =>
                {
                    Overlap("Stärke", Strength);
                    Overlap("Finanzkraft", c => c.FinancialPower);
                    Overlap("Infrastruktur", c => c.Infrastructure);
                });
            }
        }

        [TestCase("DoubleRoundRobin", "Knockout")]
        [TestCase("CH|", "FR|")]
        [TestCase("FR|fr|18", "FR|fr|19")]
        [TestCase("IT|it|", "IT|xy|")]
        [TestCase("25000", "100")]
        [TestCase("Agent=5", "Doctor=5")]
        [TestCase("Scout=5", "Scout=6")]
        [TestCase("first|Goalkeeper", "first|Unknown")]
        [TestCase("reserve|Goalkeeper", "reserve|Striker")]
        [TestCase("2026-07-01", "2026-02-29")]
        [TestCase("age|27|10|16|23", "age|27|12|16|23")]
        [TestCase("age|27|10|16|23", "age|33|10|16|23")]
        [TestCase("age|27|10|16|23", "age|27|10|23|16")]
        [TestCase("age|27|10|16|23", "age|27|10|15|23")]
        [TestCase("age|27|10|16|23", "age|27|10|16")]
        [TestCase("age|27|10|16|23", "# ohne Alter")]
        [TestCase("agecurve|4|24|31|2", "agecurve|4|31|24|2")]
        [TestCase("agecurve|4|24|31|2", "agecurve|11|24|31|2")]
        [TestCase("agecurve|4|24|31|2", "agecurve|4|24|31|-2")]
        [TestCase("agecurve|4|24|31|2", "# ohne Alterskurve")]
        public void InvalidGenerationRulesFailBeforeTheFirstDraw(string before, string after)
        {
            string Read(string filename) => File.ReadAllText(Path.Combine(DirectoryPath, filename));
            string original = Read("World.txt");
            Assert.That(original, Does.Contain(before));
            Assert.Throws<FormatException>(() => new WorldRules(original.Replace(before, after),
                Read("Names.txt"), Read("Positions.txt"), Read("Excluded.txt")));
        }

        [Test]
        public void BundledBlocklistIsCompleteSortedAndContainsOnlyDigests()
        {
            var lines = File.ReadAllLines(Path.Combine(DirectoryPath, "Excluded.txt"));
            Assert.That(lines.Length, Is.AtLeast(17979));
            Assert.That(lines.Length, Is.EqualTo(rules.Blocklist.Count));
            Assert.That(lines.SequenceEqual(lines.OrderBy(s => s, StringComparer.Ordinal)), Is.True);
            Assert.That(lines.All(s => s.Length == 64 && s.All(c => char.IsAsciiHexDigitUpper(c))), Is.True);
        }

        [Test]
        public void AccentVariantsAreRedrawnBeforeTheFinalClubCheck()
        {
            string Read(string filename) => File.ReadAllText(Path.Combine(DirectoryPath, filename));
            // Wenige Orte zwingen den Generator, Wortformen mit derselben
            // normalisierten Schreibweise in derselben Nation neu zu ziehen.
            var clubs = Enumerable.Range(0, 60).Select(i =>
                $"Spielkreis {(char)('A' + i / 20)}{(char)('a' + i % 20)} {{place}}");
            string Replace(string line)
            {
                if (line.StartsWith("placeRoot=", StringComparison.Ordinal)) return "placeRoot=Aue|Aué|Aüe";
                if (line.StartsWith("placeEnd=", StringComparison.Ordinal)) return "placeEnd=berg";
                if (line.StartsWith("club=", StringComparison.Ordinal)) return "club=" + string.Join("|", clubs);
                return line;
            }
            var names = string.Join("\n", Read("Names.txt").Split('\n').Select(Replace));
            var custom = new WorldRules(Read("World.txt"), names, Read("Positions.txt"), Read("Excluded.txt"));
            var sample = new WorldGenerator(custom).Generate(WorldStart.New(881), size: DatabaseSize.Small);
            Assert.That(sample.Clubs.Select(c => (c.NationId, NameBlocklist.Fingerprint(c.Name))).Distinct().Count(),
                Is.EqualTo(sample.Clubs.Count));
        }

        [Test]
        public void AllSizesHaveTheSameClubsAndPlayersBeforeTheFreePool()
        {
            var generator = new WorldGenerator(rules);
            var small = generator.Generate(WorldStart.Standard, size: DatabaseSize.Small);
            var large = generator.Generate(WorldStart.Standard, size: DatabaseSize.Large);
            Assert.That(large.Persons.Count, Is.EqualTo(200000));
            foreach (var variant in new[] { small, large })
            {
                Assert.That(variant.Clubs.Select(c => (c.Id,c.Name)), Is.EqualTo(world.Clubs.Select(c => (c.Id,c.Name))));
                Assert.That(variant.Persons.Where(p => p.ClubId > 0).Select(p => (p.Id,p.Name)),
                    Is.EqualTo(world.Persons.Where(p => p.ClubId > 0).Select(p => (p.Id,p.Name))));
            }
        }
    }
}
