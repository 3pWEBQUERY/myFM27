using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Regeln der Startwelt aus F13 (V28 bis V32 im Messprotokoll).
    public sealed partial class WorldTests
    {
        private static string Read(string file) => File.ReadAllText(Path.Combine(DirectoryPath, file));

        private static WorldRules Rules(Func<string, string>? world = null, Func<string, string>? names = null)
            => new WorldRules((world ?? (text => text))(Read("World.txt")), (names ?? (text => text))(Read("Names.txt")),
                Read("Positions.txt"), Read("Excluded.txt"));

        private static string Lines(string text, Func<string, string> change)
            => string.Join("\n", text.Split('\n').Select(change));

        // Zwölf Orte je Sprachraum. Jede Nation erhält damit mehrere Vereine am selben Ort.
        private static string FewPlaces(string names) => Lines(names, line =>
            line.StartsWith("placeRoot=", StringComparison.Ordinal) ? "placeRoot=Birken|Eichen|Linden|Tannen|Ulmen|Weiden"
            : line.StartsWith("placeEnd=", StringComparison.Ordinal) ? "placeEnd=tal|berg" : line);

        // Ändert die Spitznamen eines einzelnen Sprachraums.
        private static string Nicknames(string names, string language, Func<string[], IEnumerable<string>> change)
        {
            string section = "";
            return Lines(names, line =>
            {
                if (line.StartsWith("[", StringComparison.Ordinal)) section = line.Trim();
                return section == "[" + language + "]" && line.StartsWith("nickname=", StringComparison.Ordinal)
                    ? "nickname=" + string.Join("|", change(line.TrimEnd('\r').Substring(9).Split('|'))) : line;
            });
        }

        private static string OneReserveLess(string world) => Lines(world, line =>
            line.StartsWith("reserve|", StringComparison.Ordinal) ? line.Substring(0, line.LastIndexOf('|')) : line);

        private static string Bytes(PlayerProfile? profile)
        {
            if (profile == null) return "";
            using var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream)) profile.Write(writer);
            return Convert.ToHexString(stream.ToArray());
        }

        // Bestätigte Kurve aus V28, unabhängig von den Weltdaten festgehalten.
        private static int ConfirmedPenalty(int age) => age < 24 ? 4 * (24 - age) : age > 31 ? 2 * (age - 31) : 0;

        [Test]
        public void AgeCurveAndBalanceMatchTheConfirmedValues()
        {
            foreach (var (age, penalty) in new[] { (16, 32), (17, 28), (23, 4), (24, 0), (27, 0), (31, 0), (32, 2), (37, 12), (42, 22) })
                Assert.That(rules.AgePenalty(age), Is.EqualTo(penalty), $"{age} Jahre");
            for (int age = 16; age <= 42; age++)
                Assert.That(rules.AgePenalty(age), Is.EqualTo(ConfirmedPenalty(age)), $"{age} Jahre");

            // Der Ausgleich ist der Erwartungswert des Abschlags, auf ganze Punkte gerundet.
            int sum = 0;
            for (int up = 0; up <= 10; up++)
                for (int down = 0; down <= 10; down++) sum += ConfirmedPenalty(27 + up - down);
            Assert.That(sum, Is.EqualTo(448));
            Assert.That(rules.ProBalance, Is.EqualTo((int)Math.Round(sum / 121.0)).And.EqualTo(4));
            Assert.That(rules.ReserveBalance, Is.EqualTo(Enumerable.Range(16, 8).Sum(ConfirmedPenalty) / 8).And.EqualTo(18));

            // Ohne Kurve entfällt auch der Ausgleich.
            var flat = Rules(world: text => text.Replace("agecurve|4|24|31|2", "agecurve|0|24|31|0"));
            Assert.That((flat.ProBalance, flat.ReserveBalance, flat.AgePenalty(16), flat.AgePenalty(42)), Is.EqualTo((0, 0, 0, 0)));
        }

        [Test]
        public void PlayerAgesStayInsideTheRangesOfTheWorldData()
        {
            var first = world.Teams.Where(t => !t.Reserve).SelectMany(t => t.PlayerIds).Select(id => world.Person(id).Age).ToArray();
            var second = world.Teams.Where(t => t.Reserve).SelectMany(t => t.PlayerIds).Select(id => world.Person(id).Age).ToArray();
            var free = world.Persons.Where(p => p.ClubId == 0 && p.Job == Occupation.Player).Select(p => p.Age).ToArray();
            Assert.That((first.Min(), first.Max()), Is.EqualTo((17, 37)));
            Assert.That((second.Min(), second.Max()), Is.EqualTo((16, 23)));
            Assert.That((free.Min(), free.Max()), Is.EqualTo((17, 37)));
            Assert.That(first.Average(), Is.EqualTo(27).Within(0.2));
            Assert.That(second.Average(), Is.EqualTo(19.5).Within(0.2));
            TestContext.Progress.WriteLine(FormattableString.Invariant(
                $"Alter: Profis {first.Min()}–{first.Max()} im Mittel {first.Average():F2}, Reserve {second.Min()}–{second.Max()} im Mittel {second.Average():F2}, vereinslose Spieler {free.Min()}–{free.Max()} im Mittel {free.Average():F2}."));
        }

        [Test]
        public void AbilityFollowsTheConfirmedAgeCurveInSquadsAndAmongFreePlayers()
        {
            var report = new List<string>();
            void Check(string label, IEnumerable<Person[]> pools, double meanPenalty, params (int from, int to)[] groups)
            {
                var players = pools.SelectMany(pool =>
                {
                    double mean = pool.Average(p => p.Profile.Ability);
                    // Der Spieler zählt selbst zum Mittel seiner Gruppe.
                    double share = (pool.Length - 1) / (double)pool.Length;
                    return pool.Select(p => (p.Age, Residual: p.Profile.Ability - mean,
                        Expected: -share * (ConfirmedPenalty(p.Age) - meanPenalty)));
                }).ToArray();
                foreach (var (from, to) in groups)
                {
                    var group = players.Where(p => p.Age >= from && p.Age <= to).ToArray();
                    Assert.That(group.Length, Is.GreaterThan(300), $"{label} {from}–{to}");
                    double residual = group.Average(p => p.Residual), expected = group.Average(p => p.Expected);
                    report.Add(FormattableString.Invariant(
                        $"{label} {from}–{to} Jahre: {group.Length} Spieler, Abstand zum Mittel der Gruppe {residual:F2}, erwartet {expected:F2}"));
                    Assert.That(residual, Is.EqualTo(expected).Within(1.0), $"{label} {from}–{to}");
                }
            }

            IEnumerable<Person[]> Squads(bool reserve) => world.Teams.Where(t => t.Reserve == reserve)
                .Select(t => t.PlayerIds.Select(world.Person).ToArray());
            // Erwarteter Abschlag: 448/121 bei 27 ± 10 Jahren, 18 bei gleichverteilten 16 bis 23 Jahren.
            Check("Profis", Squads(false), 448 / 121.0, (17, 19), (20, 23), (24, 31), (32, 34), (35, 37));
            Check("Reserve", Squads(true), 18, (16, 17), (18, 19), (20, 21), (22, 23));
            // Vereinslose Spieler haben je Nation dieselbe mittlere Stärke und das Alter der Profis.
            Check("Vereinslose", world.Persons.Where(p => p.ClubId == 0 && p.Job == Occupation.Player)
                .GroupBy(p => p.NationId).Select(g => g.ToArray()), 448 / 121.0, (17, 19), (20, 23), (24, 31), (32, 34), (35, 37));
            foreach (string line in report) TestContext.Progress.WriteLine(line);
        }

        [Test]
        public void EverySquadTypeKeepsTheMeanStrengthOfItsLeague()
        {
            foreach (var nation in world.Nations)
                foreach (var league in world.Competitions.Where(c => c.NationId == nation.Id && c.Tier > 0))
                {
                    var division = rules.Countries[nation.Id - 1].Divisions[league.Tier - 1];
                    double Mean(bool reserve) => world.Teams.Where(t => t.Reserve == reserve && league.ClubIds.Contains(t.ClubId))
                        .SelectMany(t => t.PlayerIds).Average(id => world.Person(id).Profile.Ability);
                    double first = Mean(false), second = Mean(true);
                    TestContext.Progress.WriteLine(FormattableString.Invariant(
                        $"{nation.Code}{league.Tier} Profis {first:F1} bei Vorgabe {division.Strength}, Reserve {second:F1} bei Vorgabe {division.Strength - rules.ReserveGap}"));
                    Assert.That(first, Is.EqualTo(division.Strength).Within(2.0), $"{nation.Code}{league.Tier} Profis");
                    Assert.That(second, Is.EqualTo(division.Strength - rules.ReserveGap).Within(2.0), $"{nation.Code}{league.Tier} Reserve");
                }
        }

        [Test]
        public void NicknamesAndColourPairsAreUniqueWithinEveryNation()
        {
            var samples = new[] { world, new WorldGenerator(rules).Generate(WorldStart.New(20261218), size: DatabaseSize.Small) };
            foreach (var sample in samples)
                foreach (var nation in sample.Nations)
                {
                    var clubs = sample.Clubs.Where(c => c.NationId == nation.Id).ToArray();
                    Assert.That(clubs.Select(c => NameBlocklist.Fingerprint(c.Nickname)).Distinct().Count(),
                        Is.EqualTo(clubs.Length), $"Spitznamen {nation.Code}");
                    Assert.That(clubs.Select(c => (c.Design.PrimaryColor, c.Design.SecondaryColor)).Distinct().Count(),
                        Is.EqualTo(clubs.Length), $"Farbpaare {nation.Code}");
                }
        }

        // Ausgangslage sind die Paare benachbarter Vereine einer Liga. Danach werden je Nation in
        // Reihenfolge der Kennnummern je zwei Vereine am selben Ort Rivalen, ihre Partner ein neues Paar.
        private static int AssertSamePlaceClubsAreRivals(World sample)
        {
            int pairs = 0;
            foreach (var nation in sample.Nations)
            {
                var expected = new Dictionary<int, int>();
                foreach (var league in sample.Competitions.Where(c => c.NationId == nation.Id && c.Tier > 0))
                    for (int i = 0; i < league.ClubIds.Count; i++) expected[league.ClubIds[i]] = league.ClubIds[i ^ 1];
                var waiting = new Dictionary<string, int>(StringComparer.Ordinal);
                var clubs = sample.Clubs.Where(c => c.NationId == nation.Id).ToArray();
                foreach (var club in clubs)
                {
                    if (!waiting.Remove(club.Place, out int first))
                    {
                        waiting.Add(club.Place, club.Id);
                        continue;
                    }
                    pairs++;
                    Assert.That(club.RivalId, Is.EqualTo(first), $"{club.Name} und {sample.Club(first).Name} in {club.Place}");
                    Assert.That(sample.Club(first).RivalId, Is.EqualTo(club.Id));
                    int left = expected[first], right = expected[club.Id];
                    if (left == club.Id) continue;
                    (expected[first], expected[club.Id], expected[left], expected[right]) = (club.Id, first, right, left);
                }
                foreach (var club in clubs)
                    Assert.That(club.RivalId, Is.EqualTo(expected[club.Id]), $"Rivale von {club.Name}");
            }
            return pairs;
        }

        [Test]
        public void ClubsInTheSamePlaceBecomeRivalsAndTheirFormerPartnersFormANewPair()
        {
            int standard = AssertSamePlaceClubsAreRivals(world);
            var crowded = new WorldGenerator(Rules(names: FewPlaces)).Generate(WorldStart.New(31), size: DatabaseSize.Small);
            Assert.That(crowded.Clubs.GroupBy(c => (c.NationId, c.Place)).Max(g => g.Count()), Is.AtLeast(3));
            int pairs = AssertSamePlaceClubsAreRivals(crowded);
            Assert.That(pairs, Is.GreaterThan(80));
            TestContext.Progress.WriteLine($"Rivalen am selben Ort: {standard} Paare in der Standardwelt, {pairs} Paare in der Welt mit zwölf Orten je Sprachraum.");
        }

        [Test]
        public void ChangedNameDataShiftsNoOtherValue()
        {
            var plain = new WorldGenerator(rules).Generate(WorldStart.New(5), size: DatabaseSize.Small);
            var renamed = new WorldGenerator(Rules(names: FewPlaces)).Generate(WorldStart.New(5), size: DatabaseSize.Small);
            Assert.That(renamed.Clubs.Select(c => c.Place), Is.Not.EqualTo(plain.Clubs.Select(c => c.Place)));
            // Rivalen hängen nach V31 vom Ort ab und gehören deshalb nicht zum Vergleich.
            Assert.That(renamed.Clubs.Select(c => (c.Founded, c.Fans, c.Philosophy, c.FinancialPower, c.Infrastructure,
                    c.Stadium.Capacity, c.Design.PrimaryColor, c.Design.SecondaryColor)),
                Is.EqualTo(plain.Clubs.Select(c => (c.Founded, c.Fans, c.Philosophy, c.FinancialPower, c.Infrastructure,
                    c.Stadium.Capacity, c.Design.PrimaryColor, c.Design.SecondaryColor))));
            Assert.That(renamed.Persons.Select(p => (p.NationId, p.Job, p.Age, p.ClubId, p.Contract.EndYear, p.Contract.AnnualSalary, Bytes(p.Profile))),
                Is.EqualTo(plain.Persons.Select(p => (p.NationId, p.Job, p.Age, p.ClubId, p.Contract.EndYear, p.Contract.AnnualSalary, Bytes(p.Profile)))));
            Assert.That(renamed.RandomState, Is.EqualTo(plain.RandomState));
        }

        [Test]
        public void ChangedSquadSizeShiftsNeitherClubIdentityNorFreePersons()
        {
            var plain = new WorldGenerator(rules).Generate(WorldStart.New(6), size: DatabaseSize.Small);
            var smaller = new WorldGenerator(Rules(world: OneReserveLess)).Generate(WorldStart.New(6), size: DatabaseSize.Small);
            Assert.That(smaller.Teams.Single(t => t.Id == 2).PlayerIds.Count, Is.EqualTo(19));
            Assert.That(smaller.Clubs.Select(c => (c.Founded, c.Philosophy, c.Design.PrimaryColor, c.Design.SecondaryColor)),
                Is.EqualTo(plain.Clubs.Select(c => (c.Founded, c.Philosophy, c.Design.PrimaryColor, c.Design.SecondaryColor))));
            (int, Occupation, int, string)[] Free(World sample) => sample.Persons.Where(p => p.ClubId == 0).Take(5000)
                .Select(p => (p.NationId, p.Job, p.Age, Bytes(p.Profile))).ToArray();
            Assert.That(Free(smaller), Is.EqualTo(Free(plain)));
        }

        [Test]
        public void TooFewOrBlockedNicknamesFailBeforeTheFirstDraw()
        {
            // England hat 44 Vereine und einen Sprachraum.
            Assert.DoesNotThrow(() => Rules(names: text => Nicknames(text, "en", list => list.Take(44))));
            var few = Assert.Throws<FormatException>(() => Rules(names: text => Nicknames(text, "en", list => list.Take(43))))!;
            Assert.That(few.Message, Does.Contain("EN"));
            // Gesperrte Spitznamen zählen nicht zum Vorrat.
            string[] english = null!;
            Nicknames(Read("Names.txt"), "en", list => english = list);
            Assert.That(english.Length, Is.EqualTo(48));
            string blocked = string.Join("\n", english.Take(5).Select(NameBlocklist.Fingerprint));
            Assert.That(Assert.Throws<FormatException>(() =>
                new WorldRules(Read("World.txt"), Read("Names.txt"), Read("Positions.txt"), blocked))!.Message, Does.Contain("EN"));
            // Jeder Sprachraum einer Nation muss für alle ihre Vereine reichen.
            // Italienisch dient hier nur noch der Schweiz mit 24 Vereinen.
            string Swiss(string text) => text.Replace("IT|it|", "IT|es|");
            Assert.DoesNotThrow(() => Rules(Swiss, text => Nicknames(text, "it", list => list.Take(24))));
            var third = Assert.Throws<FormatException>(() => Rules(Swiss, text => Nicknames(text, "it", list => list.Take(23))))!;
            Assert.That(third.Message, Does.Contain("CH"));
        }

        [Test]
        public void EveryLanguageShipsAtLeastFortyEightDistinctUnblockedNicknames()
        {
            var all = new List<string>();
            foreach (string language in new[] { "de", "fr", "it", "en", "es", "nl" })
            {
                string[] entries = null!;
                Nicknames(Read("Names.txt"), language, list => entries = list);
                Assert.That(entries.Length, Is.AtLeast(48), language);
                Assert.That(rules.Names.NicknameCount(language), Is.EqualTo(entries.Length), language);
                Assert.That(entries.Any(rules.Blocklist.Contains), Is.False, language);
                all.AddRange(entries);
            }
            Assert.That(all.Select(NameBlocklist.Fingerprint).Distinct().Count(), Is.EqualTo(all.Count));
            TestContext.Progress.WriteLine($"Spitznamen: {all.Count} Einträge in sechs Sprachräumen, alle verschieden, keiner gesperrt.");
        }

        [Test]
        public void DuplicateNicknameOrColourPairInOneNationIsRejectedButAllowedAcrossNations()
        {
            // Dieselben Spitznamen und Farben dürfen in verschiedenen Nationen vorkommen.
            Assert.That(world.Clubs.GroupBy(c => c.Nickname).Any(g => g.Select(c => c.NationId).Distinct().Count() > 1), Is.True);
            Assert.That(world.Clubs.GroupBy(c => (c.Design.PrimaryColor, c.Design.SecondaryColor))
                .Any(g => g.Select(c => c.NationId).Distinct().Count() > 1), Is.True);
            var data = world.Tables;
            Club first = data.Clubs[0], second = data.Clubs[1];
            Assert.That(second.NationId, Is.EqualTo(first.NationId));
            Club Copy(string nickname, ClubDesign design) => new Club(second.Id, second.NationId, second.Name, second.Place,
                nickname, second.Founded, second.RivalId, second.Fans, second.Philosophy, second.FinancialPower,
                second.Infrastructure, second.Stadium, design);
            try
            {
                data.Clubs[1] = Copy(first.Nickname, second.Design);
                var nickname = Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, rules.Blocklist))!;
                Assert.That(nickname.Message, Is.EqualTo("Doppelter Spitzname."));
                // Gross- und Kleinschreibung sowie Akzente unterscheiden nicht.
                data.Clubs[1] = Copy(first.Nickname.ToUpperInvariant(), second.Design);
                Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, rules.Blocklist));
                data.Clubs[1] = Copy(second.Nickname, first.Design);
                var colours = Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, rules.Blocklist))!;
                Assert.That(colours.Message, Is.EqualTo("Doppeltes Farbpaar."));
            }
            finally { data.Clubs[1] = second; }
            Assert.DoesNotThrow(() => WorldValidator.Check(world, rules, rules.Blocklist));
        }

        [Test]
        public void ColourPairsAreRedrawnInsideTheClubBranchUntilFree()
        {
            // 44 Vereine einer Nation bei 128 Paaren. Ohne Neuziehung wären Dubletten praktisch sicher.
            var sample = new WorldGenerator(rules).Generate(WorldStart.New(404), size: DatabaseSize.Small);
            var identity = IdentityStream(404);
            var taken = new HashSet<(int, uint, uint)>();
            int redrawn = 0;
            foreach (var club in sample.Clubs)
            {
                var own = new SimulationRandom(identity.NextUInt64());
                own.NextInt(0, (int)Philosophy.Defence + 1);
                own.NextInt(1870, sample.Season.StartYear - 4);
                own.NextInt(2, 12);
                ClubDesign design;
                int draws = 0;
                do
                {
                    design = ClubDesign.Generate(own);
                    draws++;
                } while (!taken.Add((club.NationId, design.PrimaryColor, design.SecondaryColor)));
                if (draws > 1) redrawn++;
                Assert.That((club.Design.PrimaryColor, club.Design.SecondaryColor),
                    Is.EqualTo((design.PrimaryColor, design.SecondaryColor)), club.Name);
            }
            Assert.That(redrawn, Is.GreaterThan(10));
            TestContext.Progress.WriteLine($"Farbpaare: {redrawn} von {sample.Clubs.Count} Vereinen neu gezogen, alle Paare je Nation verschieden.");
        }

        // Zweiter Zweig der Wurzel. Reihenfolge: Namen, Vereinsidentität, Kader, freie Personen.
        private static SimulationRandom IdentityStream(ulong seed)
        {
            var root = new SimulationRandom(seed);
            root.NextUInt64();
            return new SimulationRandom(root.NextUInt64());
        }

        [Test]
        public void ClubIdentityDependsOnlyOnSeedAndClubNumber()
        {
            foreach (var sample in new[] { world, new WorldGenerator(rules).Generate(WorldStart.New(77), size: DatabaseSize.Small) })
            {
                var identity = IdentityStream(sample.Seed);
                foreach (var club in sample.Clubs)
                {
                    var own = new SimulationRandom(identity.NextUInt64());
                    Assert.That(club.Philosophy, Is.EqualTo((Philosophy)own.NextInt(0, (int)Philosophy.Defence + 1)), club.Name);
                    Assert.That(club.Founded, Is.EqualTo(own.NextInt(1870, sample.Season.StartYear - 4)), club.Name);
                    Assert.That(club.Fans, Is.EqualTo(club.Stadium.Capacity * own.NextInt(2, 12)), club.Name);
                }
                // Der Zustand der Wurzel nach den vier Zweigen gehört der Welt.
                var root = new SimulationRandom(sample.Seed);
                for (int i = 0; i < 4; i++) root.NextUInt64();
                Assert.That(sample.RandomState, Is.EqualTo(root.State));
            }
        }

        [Test]
        public void RandomStreamsOfTheStandardWorldNeverOverlap()
        {
            // Jeder Zug erhöht den Zustand um dieselbe ungerade Konstante. Alle Ströme liegen damit auf
            // einem Kreis mit 2^64 Plätzen. Der Platz eines Zustands ist Zustand mal Kehrwert der Konstante.
            const ulong step = 0x9e3779b97f4a7c15UL;
            var probe = new SimulationRandom(0);
            probe.NextUInt64();
            Assert.That(probe.State, Is.EqualTo(step));
            ulong inverse = step;
            for (int i = 0; i < 6; i++) inverse *= 2 - step * inverse;
            Assert.That(unchecked(step * inverse), Is.EqualTo(1UL));

            var root = new SimulationRandom(world.Seed);
            var starts = new List<ulong>();
            for (int i = 0; i < 4; i++) starts.Add(root.NextUInt64());
            var identity = new SimulationRandom(starts[1]);
            foreach (var _ in world.Clubs) starts.Add(identity.NextUInt64());
            starts.Add(world.RandomState);
            var places = starts.Select(start => unchecked(start * inverse)).OrderBy(place => place).ToArray();
            ulong gap = unchecked(places[0] - places[^1]);
            for (int i = 1; i < places.Length; i++) gap = Math.Min(gap, places[i] - places[i - 1]);
            // Die ganze Welt braucht weit weniger als 2^32 Züge je Strom.
            Assert.That(gap, Is.GreaterThan(1UL << 32));
            TestContext.Progress.WriteLine(FormattableString.Invariant(
                $"Zufallsströme: {places.Length} Startpunkte, kleinster Abstand 2^{Math.Log2(gap):F1} Züge."));
        }
    }
}
