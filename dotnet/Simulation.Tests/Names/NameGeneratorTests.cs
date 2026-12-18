using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class NameGeneratorTests
    {
        private static string Data => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Names.txt"));
        private static readonly NameBlocklist NoMatches = new(NameBlocklist.Fingerprint("Sperrprobe"));
        private static readonly string[] Languages = { "de", "fr", "it", "en", "es", "nl" };

        [TestCaseSource(nameof(Languages))]
        public void GeneratesReproducibleNamesInEveryLanguage(string language)
        {
            var names = new NameGenerator(Data, NoMatches);
            Assert.That(names.Supports(language), Is.True);
            var rng = new SimulationRandom(123);
            var replay = new SimulationRandom(123);
            for (int i = 0; i < 25; i++)
            {
                string[] sample = DrawAll(names, language, rng);
                Assert.That(sample, Is.EqualTo(DrawAll(names, language, replay)));
                Assert.That(sample[2], Does.Contain("Valterna"));
                Assert.That(sample[3], Does.Contain("Valterna"));
                Assert.That(sample.Distinct().Count(), Is.EqualTo(sample.Length));
                foreach (string name in sample)
                    Assert.That(name, Does.Match(@"^\p{L}[-\p{L} ’']*\p{L}$"));
            }
        }

        [Test]
        public void EveryGeneratedCategoryRetriesBlockedCombinations()
        {
            var original = new NameGenerator(Data, NoMatches);
            // Jede Kategorie beginnt mit demselben Startwert, damit eine Neuziehung
            // nicht die erste Kombination einer anderen Kategorie verändert.
            foreach (var draw in Draws)
            {
                string blocked = draw(original, "es", new SimulationRandom(17));
                var filter = new NameBlocklist(NameBlocklist.Fingerprint(blocked));
                var names = new NameGenerator(Data, filter);
                string replacement = draw(names, "es", new SimulationRandom(17));
                Assert.That(filter.Contains(replacement), Is.False, blocked);
                Assert.That(draw(names, "es", new SimulationRandom(17)), Is.EqualTo(replacement));
            }
        }

        [Test]
        public void CompleteBlockageFailsInsteadOfDeliveringAForbiddenName()
        {
            string data = string.Join("\n", Data.Split('\n').Select(line =>
                line.StartsWith("cup=", StringComparison.Ordinal) ? "cup=Farnenkelch" : line));
            var names = new NameGenerator(data, new NameBlocklist(NameBlocklist.Fingerprint("Farnenkelch")));
            Assert.Throws<InvalidOperationException>(() => names.Competition("de", true, 0, new SimulationRandom(1)));
        }

        [Test]
        public void DoesNotRepeatAnEntireNameFragmentAtTheJoin()
        {
            string data = string.Join("\n", Data.Split('\n').Select(line => line.Split('=')[0] switch
            {
                "placeRoot" => "placeRoot=Ried",
                "placeEnd" => "placeEnd=ried|wald",
                "familyRoot" => "familyRoot=Brunnen",
                "familyEnd" => "familyEnd=nen|hof",
                _ => line
            }));
            var names = new NameGenerator(data, NoMatches);
            var rng = new SimulationRandom(78);
            for (int i = 0; i < 20; i++)
            {
                Assert.That(names.Place("de", rng), Is.EqualTo("Riedwald"));
                Assert.That(names.Person("de", rng), Does.EndWith(" Brunnenhof"));
            }
        }

        [Test]
        public void EnoughDistinctCombinationsForAMediumWorld()
        {
            var names = new NameGenerator(Data, NoMatches);
            var rng = new SimulationRandom(371);
            var people = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < 100_000 && people.Count < 80_000; i++)
                people.Add(names.Person(Languages[i % Languages.Length], rng));
            Assert.That(people.Count, Is.EqualTo(80_000));
        }

        [Test]
        public void InvalidLanguageAndCompetitionNeverSilentlyFallBack()
        {
            var names = new NameGenerator(Data, NoMatches);
            var rng = new SimulationRandom(123);
            Assert.That(names.Supports("xx"), Is.False);
            Assert.Throws<ArgumentException>(() => names.Person("xx", rng));
            Assert.Throws<ArgumentOutOfRangeException>(() => names.Competition("fr", true, 1, rng));
            Assert.Throws<ArgumentOutOfRangeException>(() => names.Competition("fr", false, 0, rng));
            Assert.Throws<ArgumentOutOfRangeException>(() => names.Competition("fr", false, 3, rng));
            Assert.Throws<ArgumentException>(() => names.Stadium("de", " ", rng));
            Assert.Throws<ArgumentException>(() => names.Nickname("xx", rng, new HashSet<string>()));
            Assert.Throws<ArgumentException>(() => names.NicknameCount("xx"));
            Assert.Throws<ArgumentNullException>(() => names.Nickname("de", rng, null!));
        }

        [TestCaseSource(nameof(Languages))]
        public void NicknamesAreDrawnWithoutReplacementUntilTheSupplyIsExhausted(string language)
        {
            var names = new NameGenerator(Data, NoMatches);
            int supply = names.NicknameCount(language);
            Assert.That(supply, Is.AtLeast(48));
            var rng = new SimulationRandom(2026);
            var replay = new SimulationRandom(2026);
            var taken = new HashSet<string>(StringComparer.Ordinal);
            var repeated = new HashSet<string>(StringComparer.Ordinal);
            var drawn = new List<string>();
            for (int i = 0; i < supply; i++)
            {
                drawn.Add(names.Nickname(language, rng, taken));
                Assert.That(names.Nickname(language, replay, repeated), Is.EqualTo(drawn[i]));
            }
            Assert.That(drawn.Distinct().Count(), Is.EqualTo(supply));
            Assert.That(taken, Is.EquivalentTo(drawn));
            Assert.Throws<InvalidOperationException>(() => names.Nickname(language, rng, taken));
            // Eine andere Nation beginnt mit dem vollen Vorrat.
            Assert.That(drawn, Does.Contain(names.Nickname(language, rng, new HashSet<string>(StringComparer.Ordinal))));
        }

        [Test]
        public void BlockedNicknamesLeaveTheSupplyBeforeTheFirstDraw()
        {
            var original = new NameGenerator(Data, NoMatches);
            string blocked = original.Nickname("nl", new SimulationRandom(5), new HashSet<string>(StringComparer.Ordinal));
            var names = new NameGenerator(Data, new NameBlocklist(NameBlocklist.Fingerprint(blocked)));
            Assert.That(names.NicknameCount("nl"), Is.EqualTo(original.NicknameCount("nl") - 1));
            Assert.That(names.NicknameCount("de"), Is.EqualTo(original.NicknameCount("de")));
            var taken = new HashSet<string>(StringComparer.Ordinal);
            var rng = new SimulationRandom(5);
            for (int i = names.NicknameCount("nl"); i > 0; i--)
                Assert.That(names.Nickname("nl", rng, taken), Is.Not.EqualTo(blocked));
            Assert.Throws<InvalidOperationException>(() => names.Nickname("nl", rng, taken));
        }

        [Test]
        public void TheSameNicknameInTwoLanguagesOrSpellingsIsRejected()
        {
            string first = new NameGenerator(Data, NoMatches).Nickname("de", new SimulationRandom(1), new HashSet<string>());
            // Die Schweiz zieht aus drei Sprachräumen. Derselbe Spitzname darf deshalb in keinem zweiten stehen.
            string Append(string language, string nickname)
            {
                string section = "";
                return string.Join("\n", Data.Split('\n').Select(line =>
                {
                    if (line.StartsWith("[", StringComparison.Ordinal)) section = line.Trim();
                    return section == "[" + language + "]" && line.StartsWith("nickname=", StringComparison.Ordinal)
                        ? line.TrimEnd('\r') + "|" + nickname : line;
                }));
            }
            Assert.DoesNotThrow(() => new NameGenerator(Append("fr", "Les Feuilles de Givre"), NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Append("fr", first), NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Append("de", first.ToUpperInvariant()), NoMatches));
        }

        [Test]
        public void IncompleteDuplicatedOrMalformedNameDataIsRejected()
        {
            Assert.Throws<FormatException>(() => new NameGenerator("[de]\ncup=Farnenkelch", NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Data + "\n" + Data, NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Data.Replace("cup=", "cup=|"), NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Data.Replace("{place}", "{unknown}"), NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Data.Replace("placeRoot=", "placeRoot=Wo rt|"), NoMatches));
            Assert.Throws<FormatException>(() => new NameGenerator(Data.Replace("familyEnd=", "familyEnd=er21|"), NoMatches));
        }

        private static readonly Func<NameGenerator, string, SimulationRandom, string>[] Draws =
        {
            (names, language, rng) => names.Person(language, rng),
            (names, language, rng) => names.Place(language, rng),
            (names, language, rng) => names.Club(language, "Valterna", rng),
            (names, language, rng) => names.Stadium(language, "Valterna", rng),
            (names, language, rng) => names.Competition(language, true, 0, rng),
            (names, language, rng) => names.Competition(language, false, 1, rng),
            (names, language, rng) => names.Competition(language, false, 2, rng),
            (names, language, rng) => names.Nickname(language, rng, new HashSet<string>())
        };

        private static string[] DrawAll(NameGenerator names, string language, SimulationRandom rng)
            => Draws.Select(draw => draw(names, language, rng)).ToArray();
    }
}
