using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class WorldTests
    {
        private static string DirectoryPath => Path.Combine(AppContext.BaseDirectory, "Data");
        private WorldRules rules = null!;
        private World world = null!;
        private long generationMs;

        [OneTimeSetUp]
        public void BuildStandardWorld()
        {
            var time = Stopwatch.StartNew();
            rules = WorldRules.LoadDirectory(DirectoryPath);
            world = new WorldGenerator(rules).Generate(WorldStart.Standard);
            generationMs = time.ElapsedMilliseconds;
        }

        [Test]
        public void MediumWorldHasAllCountriesCompetitionsPeopleAndSquads()
        {
            Assert.That(world.Nations.Select(n => n.Code), Is.EqualTo(new[] { "CH","DE","AT","EN","ES","IT","FR","NL" }));
            Assert.That(world.Competitions.Count, Is.EqualTo(24));
            Assert.That(world.Persons.Count, Is.EqualTo(80000));
            Assert.That(world.Teams.Count, Is.EqualTo(world.Clubs.Count * 2));
            Assert.That(world.Persons.Select(p => p.Job).Distinct(), Is.EquivalentTo(Enum.GetValues<Occupation>()));
            Assert.That(world.Persons.Count(p => p.Job == Occupation.Player && p.ClubId == 0), Is.Positive);
            Assert.That(world.Persons.Select((p,i) => p.Id == i+1).All(b => b), Is.True);
            foreach (var team in world.Teams)
            {
                Assert.That(team.PlayerIds.Count, Is.EqualTo(team.Reserve ? 20 : 25));
                var players = team.PlayerIds.Select(world.Person).ToArray();
                Assert.That(players.All(p => p.ClubId == team.ClubId && p.Contract.AnnualSalary > 0 &&
                    p.Contract.EndYear > world.Season.StartYear), Is.True);
                Assert.That(players.Count(p => p.Profile.PrimaryPosition == Position.Goalkeeper), Is.AtLeast(2));
            }
            foreach (Club c in world.Clubs)
            {
                Assert.That(world.Club(c.RivalId).RivalId, Is.EqualTo(c.Id));
                Assert.That(c.Stadium.Capacity, Is.Positive);
                Assert.That(c.Fans, Is.Positive);
                Assert.That(c.Design.PrimaryColor, Is.Not.EqualTo(c.Design.SecondaryColor));
            }
            TestContext.Progress.WriteLine($"Datenprüfung: {world.Nations.Count} Nationen, {world.Clubs.Count} Vereine, " +
                $"{world.Teams.Count} vollständige Kader, {world.Competitions.Count} gültige Wettbewerbe, " +
                $"{world.Persons.Count} Personen, {rules.Blocklist.Count} Sperreinträge, keine Namen beanstandet.");
            foreach (var group in world.Persons.GroupBy(p => p.Job))
                TestContext.Progress.WriteLine($"{group.Key}: {group.Count()}");
        }

        [Test]
        public void NationalLevelsHaveSpreadWithHigherTopDivisionAverages()
        {
            foreach (var nation in world.Nations)
            {
                var competitions = world.Competitions.Where(c => c.NationId == nation.Id).ToArray();
                var leagues = competitions.Where(c => c.Format == CompetitionFormat.DoubleRoundRobin).OrderBy(c => c.Tier).ToArray();
                var cup = competitions.Single(c => c.Format == CompetitionFormat.Knockout);
                Assert.That(leagues.Select(l => l.Tier), Is.EqualTo(new[] {1,2}));
                Assert.That(cup.ClubIds, Is.EquivalentTo(leagues.SelectMany(l => l.ClubIds)));
                var means = new List<(double strength,double wealth,double facilities)>();
                foreach (var league in leagues)
                {
                    var clubs = league.ClubIds.Select(world.Club).ToArray();
                    var strengths = world.Teams.Where(t => !t.Reserve && league.ClubIds.Contains(t.ClubId))
                        .Select(t => t.PlayerIds.Average(id => world.Person(id).Profile.Ability)).ToArray();
                    Assert.That(strengths.Max() - strengths.Min(), Is.GreaterThan(6));
                    Assert.That(clubs.Select(c => c.FinancialPower).Distinct().Count(), Is.GreaterThan(3));
                    Assert.That(clubs.Select(c => c.Infrastructure).Distinct().Count(), Is.GreaterThan(2));
                    var m = (strengths.Average(), clubs.Average(c => c.FinancialPower), clubs.Average(c => c.Infrastructure));
                    means.Add(m);
                    TestContext.Progress.WriteLine(FormattableString.Invariant(
                        $"{nation.Code}{league.Tier} Vereine={clubs.Length} Stärke={m.Item1:F1} Finanzkraft={m.Item2:F1} Infrastruktur={m.Item3:F1}"));
                }
                Assert.That(means[0].strength, Is.GreaterThan(means[1].strength));
                Assert.That(means[0].wealth, Is.GreaterThan(means[1].wealth));
                Assert.That(means[0].facilities, Is.GreaterThan(means[1].facilities));
            }
        }

        [Test, SetCulture("tr-TR")]
        public void StandardWorldReplaysExactlyAcrossLocales()
        {
            var repeat = new WorldGenerator(rules).Generate(WorldStart.Standard);
            var fingerprint = world.Fingerprint();
            Assert.That(repeat.Fingerprint(), Is.EqualTo(fingerprint));
            TestContext.Progress.WriteLine("SHA-256 Standardwelt " + fingerprint);
            Assert.That(fingerprint, Is.EqualTo("F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F"));
        }

        [Test]
        public void NewWorldHasOneExternalSeedAndCanBeRecreated()
        {
            var generator = new WorldGenerator(rules);
            var other = generator.Generate(WorldStart.New(ulong.MaxValue), size: DatabaseSize.Small);
            Assert.That(other.Seed, Is.EqualTo(ulong.MaxValue));
            Assert.That(other.Persons.Count, Is.EqualTo(25000));
            Assert.That(other.Clubs.First().Name, Is.Not.EqualTo(world.Clubs.First().Name));
            Assert.That(generator.Generate(WorldStart.New(other.Seed), size: DatabaseSize.Small).Fingerprint(),
                Is.EqualTo(other.Fingerprint()));
            Assert.That(generator.Generate(WorldStart.New(0), size: DatabaseSize.Small).Fingerprint(),
                Is.Not.EqualTo(other.Fingerprint()));
        }

        [Test]
        public void CancelledGenerationReturnsNoPartialWorld()
        {
            Assert.Throws<OperationCanceledException>(() =>
                new WorldGenerator(rules).Generate(WorldStart.New(7), new CancellationToken(true)));
        }

        [Test]
        public void NamesInAllGeneratedTablesAreCheckedAgainAtBuild()
        {
            var first = world.Clubs[0];
            foreach (string name in new[] { first.Name, first.Place, first.Stadium.Name, first.Nickname,
                         world.Competitions[0].Name, world.Persons[0].Name })
            {
                var blocked = new NameBlocklist(NameBlocklist.Fingerprint(name));
                Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, blocked));
            }
        }

        [Test]
        public void InvalidCompetitionDuplicateClubAndMissingKeeperAreRejected()
        {
            var data = world.Tables;
            var league = data.Competitions[0];
            var club = data.Clubs[1];
            var team = data.Teams[0];
            try
            {
                data.Competitions[0] = new Competition(league.Id, league.NationId, league.Name, league.Tier,
                    CompetitionFormat.Knockout, league.ClubIds.ToArray());
                Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, rules.Blocklist));
                data.Competitions[0] = league;
                data.Clubs[1] = new Club(club.Id, club.NationId, data.Clubs[0].Name, club.Place, club.Nickname,
                    club.Founded, club.RivalId, club.Fans, club.Philosophy, club.FinancialPower,
                    club.Infrastructure, club.Stadium, club.Design);
                Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, rules.Blocklist));
                data.Clubs[1] = club;
                data.Teams[0] = new Team(team.Id, team.ClubId, team.Reserve, team.PlayerIds.Skip(1).ToArray());
                Assert.Throws<InvalidDataException>(() => WorldValidator.Check(world, rules, rules.Blocklist));
            }
            finally
            {
                data.Teams[0] = team;
                data.Clubs[1] = club;
                data.Competitions[0] = league;
            }
        }
    }
}
