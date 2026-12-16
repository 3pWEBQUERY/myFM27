using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace FootballLegacy.Simulation
{
    public sealed class WorldGenerator
    {
        private readonly WorldRules rules;
        public WorldGenerator(WorldRules rules) => this.rules = rules ?? throw new ArgumentNullException(nameof(rules));

        public World Generate(WorldStart start, CancellationToken cancellation = default, DatabaseSize size = DatabaseSize.Medium)
        {
            if (start == null) throw new ArgumentNullException(nameof(start));
            cancellation.ThrowIfCancellationRequested();
            var builder = new Builder(rules, start.Seed, size, cancellation);
            var world = builder.Create(start, size);
            WorldValidator.Check(world, rules, rules.Blocklist, cancellation);
            return world;
        }

        // Pro Aufruf ein eigener Zustand. Weder die Reihenfolge anderer Aufrufe noch
        // ein abgebrochener Aufbau beeinflussen die nächste Welt.
        private sealed class Builder
        {
            private readonly WorldRules rules;
            private readonly WorldTables tables;
            private readonly SimulationRandom rng;
            private readonly CancellationToken cancellation;
            private readonly HashSet<string> people = new HashSet<string>(StringComparer.Ordinal);
            private readonly HashSet<string> competitions = new HashSet<string>(StringComparer.Ordinal);
            private int clubCount, teamCount, personCount, competitionCount;

            internal Builder(WorldRules rules, ulong seed, DatabaseSize size, CancellationToken cancellation)
            {
                this.rules = rules;
                this.cancellation = cancellation;
                tables = new WorldTables(rules.Countries.Length, rules.ClubCount, rules.PersonCount(size));
                rng = new SimulationRandom(seed);
            }

            internal World Create(WorldStart start, DatabaseSize size)
            {
                for (int i = 0; i < rules.Countries.Length; i++)
                    AddNation(i + 1, rules.Countries[i]);

                // Die Vereinskennnummern sind zugleich die Gewichte der Nationen.
                // Der freie Pool kommt zuletzt, damit die Kader in allen Grössen gleich bleiben.
                int firstFree = personCount;
                while (personCount < tables.Persons.Length)
                {
                    if ((personCount & 255) == 0) cancellation.ThrowIfCancellationRequested();
                    int nationId = tables.Clubs[rng.NextInt(0, clubCount)].NationId;
                    var country = rules.Countries[nationId - 1];
                    var job = rules.Pool[(personCount - firstFree) % rules.Pool.Length];
                    int strength = country.Divisions[1].Strength - rules.FreeGap + Spread(rules.ClubSpread);
                    AddPerson(nationId, Language(country), job, 0, 0, strength, false,
                        rules.First[rng.NextInt(0, rules.First.Length)]);
                }
                var season = new Season(rules.StartDay.Year, rules.StartDay);
                return new World(tables, start, size, season, rng.State, CareerRecords.Empty);
            }

            private void AddNation(int id, WorldRules.Country country)
            {
                tables.Nations[id - 1] = new Nation(id, country.Code);
                var names = new HashSet<string>(StringComparer.Ordinal);
                int firstId = clubCount + 1;
                for (int i = 0; i < country.Divisions.Length; i++)
                {
                    var division = country.Divisions[i];
                    int from = clubCount + 1;
                    var bands = Enumerable.Range(0, division.Clubs).ToArray();
                    for (int j = bands.Length - 1; j > 0; j--)
                    {
                        int k = rng.NextInt(0, j + 1);
                        (bands[j], bands[k]) = (bands[k], bands[j]);
                    }
                    for (int j = 0; j < division.Clubs; j++)
                    {
                        cancellation.ThrowIfCancellationRequested();
                        // Paarweise zugeordnete Rivalen sind immer wechselseitig.
                        int percentile = 200 * bands[j] / (division.Clubs - 1) - 100;
                        AddClub(id, country, division, from + (j ^ 1), names, percentile);
                    }
                    Register(i + 1, from, division.Clubs, rules.LeagueFormat);
                }
                Register(0, firstId, clubCount - firstId + 1, rules.CupFormat);

                void Register(int tier, int from, int count, CompetitionFormat format)
                {
                    string name = Unique(competitions, () => rules.Names.Competition(country.Languages[0], tier == 0, tier, rng));
                    var entry = new Competition(competitionCount + 1, id, name, tier, format, Enumerable.Range(from, count).ToArray());
                    tables.Competitions[competitionCount++] = entry;
                }
            }

            private void AddClub(int nationId, WorldRules.Country country, WorldRules.Division division,
                int rivalId, HashSet<string> names, int percentile)
            {
                int id = clubCount + 1;
                string language = Language(country);
                string place = rules.Names.Place(language, rng);
                string name = Unique(names, () => rules.Names.Club(language, place, rng), normalize: true);
                // Geschichtete Stichprobe für kleine Ligen. Eine dichtere Mitte und
                // unabhängige Abweichungen erhalten die Überlappung der Stufen.
                int band = percentile * (100 + Math.Abs(percentile)) / 200;
                int strength = division.Strength + band * rules.ClubSpread / 100 + Spread(3);
                int finance = Math.Clamp(division.Finance + band * rules.FinanceSpread / 100 + Spread(5), 1, 100);
                int facilities = Math.Clamp(division.Facilities + band * rules.FacilitySpread / 100 + Spread(1), 1, 20);
                int seats = Math.Clamp((finance + facilities * 2 + Spread(24)) * 500, 2000, 90000);
                var stadium = new Stadium(id, rules.Names.Stadium(language, place, rng), seats);
                var club = new Club(id, nationId, name, place, rules.Names.Nickname(language, rng),
                    rng.NextInt(1870, rules.StartDay.Year - 4), rivalId, seats * rng.NextInt(2, 12),
                    (Philosophy)rng.NextInt(0, (int)Philosophy.Defence + 1), finance, facilities,
                    stadium, ClubDesign.Generate(rng));
                tables.Clubs[clubCount++] = club;
                AddTeam(club, language, strength, false, rules.First);
                AddTeam(club, language, strength - rules.ReserveGap, true, rules.Reserve);
                foreach (var job in rules.Staff)
                    AddPerson(nationId, language, job, id, finance, 0, false, default);
            }

            private void AddTeam(Club club, string language, int strength, bool reserve, Position[] layout)
            {
                var ids = new int[layout.Length];
                for (int i = 0; i < layout.Length; i++)
                {
                    AddPerson(club.NationId, language, Occupation.Player, club.Id, club.FinancialPower,
                        strength, reserve, layout[i]);
                    ids[i] = personCount;
                }
                var team = new Team(teamCount + 1, club.Id, reserve, ids);
                tables.Teams[teamCount++] = team;
            }

            private void AddPerson(int nationId, string language, Occupation job, int clubId, int finance,
                int strength, bool reserve, Position position)
            {
                string name = Unique(people, () => rules.Names.Person(language, rng));
                int age;
                PlayerProfile profile = null;
                if (job == Occupation.Player)
                {
                    age = reserve ? rng.NextInt(16, 24) : 27 + Spread(10);
                    int ability = Math.Clamp(strength + Spread(rules.PlayerSpread), 1, 200);
                    profile = PlayerProfile.Generate(rng, position, ability, age, rules.Players);
                }
                else age = rng.NextInt(25, 66);

                Contract contract = default;
                if (clubId != 0)
                {
                    int wageFactor = profile == null ? 20 : reserve ? 10 : profile.Ability;
                    int salary = 18000 + finance * finance * wageFactor * rng.NextInt(2, 6);
                    contract = new Contract(clubId, rules.StartDay.Year + rng.NextInt(1, 6), salary);
                }
                var person = new Person(personCount + 1, nationId, name, job, age, contract, profile);
                tables.Persons[personCount++] = person;
            }

            private string Language(WorldRules.Country country) => country.Languages[rng.NextInt(0, country.Languages.Length)];
            private int Spread(int width) => rng.NextInt(0, width + 1) - rng.NextInt(0, width + 1);

            private static string Unique(HashSet<string> used, Func<string> draw, bool normalize = false)
            {
                for (int attempt = 0; attempt < 128; attempt++)
                {
                    string candidate = draw();
                    if (used.Add(normalize ? NameBlocklist.Fingerprint(candidate) : candidate)) return candidate;
                }
                throw new InvalidOperationException("Der Namensvorrat ist erschöpft.");
            }
        }
    }
}
