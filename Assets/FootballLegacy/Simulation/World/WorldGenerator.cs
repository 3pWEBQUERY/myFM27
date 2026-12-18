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
            // Vier getrennte Ströme aus dem Startwert. Neue Namen oder Farben verschieben damit
            // keine Werte von Vereinen und Personen. Der Zustand der Wurzel gehört danach der Welt.
            private readonly SimulationRandom names, identity, squads, free;
            private readonly ulong state;
            private readonly CancellationToken cancellation;
            private readonly HashSet<string> people = new HashSet<string>(StringComparer.Ordinal);
            private readonly HashSet<string> competitions = new HashSet<string>(StringComparer.Ordinal);
            private int clubCount, teamCount, personCount, competitionCount;

            internal Builder(WorldRules rules, ulong seed, DatabaseSize size, CancellationToken cancellation)
            {
                this.rules = rules;
                this.cancellation = cancellation;
                tables = new WorldTables(rules.Countries.Length, rules.ClubCount, rules.PersonCount(size));
                var root = new SimulationRandom(seed);
                names = new SimulationRandom(root.NextUInt64());
                identity = new SimulationRandom(root.NextUInt64());
                squads = new SimulationRandom(root.NextUInt64());
                free = new SimulationRandom(root.NextUInt64());
                state = root.State;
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
                    int nationId = tables.Clubs[free.NextInt(0, clubCount)].NationId;
                    var country = rules.Countries[nationId - 1];
                    var job = rules.Pool[(personCount - firstFree) % rules.Pool.Length];
                    int strength = country.Divisions[1].Strength - rules.FreeGap + Spread(free, rules.ClubSpread);
                    AddPerson(free, nationId, Language(country), job, 0, 0, strength, false,
                        rules.First[free.NextInt(0, rules.First.Length)]);
                }
                var season = new Season(rules.StartDay.Year, rules.StartDay);
                return new World(tables, start, size, season, state, CareerRecords.Empty);
            }

            private void AddNation(int id, WorldRules.Country country)
            {
                tables.Nations[id - 1] = new Nation(id, country.Code);
                var taken = new Taken();
                int firstId = clubCount + 1;
                for (int i = 0; i < country.Divisions.Length; i++)
                {
                    var division = country.Divisions[i];
                    int from = clubCount + 1;
                    var bands = Enumerable.Range(0, division.Clubs).ToArray();
                    for (int j = bands.Length - 1; j > 0; j--)
                    {
                        int k = squads.NextInt(0, j + 1);
                        (bands[j], bands[k]) = (bands[k], bands[j]);
                    }
                    for (int j = 0; j < division.Clubs; j++)
                    {
                        cancellation.ThrowIfCancellationRequested();
                        // Paarweise zugeordnete Rivalen sind immer wechselseitig.
                        int percentile = 200 * bands[j] / (division.Clubs - 1) - 100;
                        AddClub(id, country, division, from + (j ^ 1), taken, percentile);
                    }
                    Register(i + 1, from, division.Clubs, rules.LeagueFormat);
                }
                Register(0, firstId, clubCount - firstId + 1, rules.CupFormat);

                // Zwei Vereine am selben Ort werden Rivalen. Ihre bisherigen Partner bilden ein neues Paar.
                var waiting = new Dictionary<string, int>(StringComparer.Ordinal);
                for (int clubId = firstId; clubId <= clubCount; clubId++)
                {
                    string place = tables.Clubs[clubId - 1].Place;
                    if (!waiting.Remove(place, out int neighbour))
                    {
                        waiting.Add(place, clubId);
                        continue;
                    }
                    int left = tables.Clubs[neighbour - 1].RivalId, right = tables.Clubs[clubId - 1].RivalId;
                    if (left == clubId) continue;
                    Pair(neighbour, clubId);
                    Pair(left, right);
                }

                void Pair(int a, int b)
                {
                    tables.Clubs[a - 1] = tables.Clubs[a - 1].WithRival(b);
                    tables.Clubs[b - 1] = tables.Clubs[b - 1].WithRival(a);
                }

                void Register(int tier, int from, int count, CompetitionFormat format)
                {
                    string name = Unique(competitions, () => rules.Names.Competition(country.Languages[0], tier == 0, tier, names), n => n);
                    var entry = new Competition(competitionCount + 1, id, name, tier, format, Enumerable.Range(from, count).ToArray());
                    tables.Competitions[competitionCount++] = entry;
                }
            }

            // Was innerhalb einer Nation nur einmal vorkommen darf.
            private sealed class Taken
            {
                internal readonly HashSet<string> Names = new HashSet<string>(StringComparer.Ordinal);
                internal readonly HashSet<string> Nicknames = new HashSet<string>(StringComparer.Ordinal);
                internal readonly HashSet<(uint, uint)> Colours = new HashSet<(uint, uint)>();
            }

            private void AddClub(int nationId, WorldRules.Country country, WorldRules.Division division,
                int rivalId, Taken taken, int percentile)
            {
                int id = clubCount + 1;
                string language = Language(country);
                string place = rules.Names.Place(language, names);
                string name = Unique(taken.Names, () => rules.Names.Club(language, place, names), NameBlocklist.Fingerprint);
                // Geschichtete Stichprobe für kleine Ligen. Eine dichtere Mitte und
                // unabhängige Abweichungen erhalten die Überlappung der Stufen.
                int band = percentile * (100 + Math.Abs(percentile)) / 200;
                int strength = division.Strength + band * rules.ClubSpread / 100 + Spread(squads, 3);
                int finance = Math.Clamp(division.Finance + band * rules.FinanceSpread / 100 + Spread(squads, 5), 1, 100);
                int facilities = Math.Clamp(division.Facilities + band * rules.FacilitySpread / 100 + Spread(squads, 1), 1, 20);
                int seats = Math.Clamp((finance + facilities * 2 + Spread(squads, 24)) * 500, 2000, 90000);
                var stadium = new Stadium(id, rules.Names.Stadium(language, place, names), seats);
                string nickname = rules.Names.Nickname(language, names, taken.Nicknames);
                // Je Verein ein eigener Zweig. Neu gezogene Farben verschieben keinen anderen Verein.
                var own = new SimulationRandom(identity.NextUInt64());
                var philosophy = (Philosophy)own.NextInt(0, (int)Philosophy.Defence + 1);
                int founded = own.NextInt(1870, rules.StartDay.Year - 4);
                int fans = seats * own.NextInt(2, 12);
                var design = Unique(taken.Colours, () => ClubDesign.Generate(own), d => (d.PrimaryColor, d.SecondaryColor));
                var club = new Club(id, nationId, name, place, nickname, founded, rivalId, fans, philosophy,
                    finance, facilities, stadium, design);
                tables.Clubs[clubCount++] = club;
                AddTeam(club, language, strength, false, rules.First);
                AddTeam(club, language, strength - rules.ReserveGap, true, rules.Reserve);
                foreach (var job in rules.Staff)
                    AddPerson(squads, nationId, language, job, id, finance, 0, false, default);
            }

            private void AddTeam(Club club, string language, int strength, bool reserve, Position[] layout)
            {
                var ids = new int[layout.Length];
                for (int i = 0; i < layout.Length; i++)
                {
                    AddPerson(squads, club.NationId, language, Occupation.Player, club.Id, club.FinancialPower,
                        strength, reserve, layout[i]);
                    ids[i] = personCount;
                }
                var team = new Team(teamCount + 1, club.Id, reserve, ids);
                tables.Teams[teamCount++] = team;
            }

            // Der Name kommt aus dem Namensstrom, alle Werte aus dem Strom der Kader oder der freien Personen.
            private void AddPerson(SimulationRandom values, int nationId, string language, Occupation job, int clubId,
                int finance, int strength, bool reserve, Position position)
            {
                string name = Unique(people, () => rules.Names.Person(language, names), n => n);
                int age;
                PlayerProfile profile = null;
                if (job == Occupation.Player)
                {
                    age = reserve ? values.NextInt(rules.ReserveAgeFrom, rules.ReserveAgeTo + 1)
                        : rules.ProAge + Spread(values, rules.ProAgeSpread);
                    // Junge und alte Spieler sind schwächer. Der Ausgleich hält das Mittel des Kaders.
                    int ability = Math.Clamp(strength + Spread(values, rules.PlayerSpread) - rules.AgePenalty(age)
                        + (reserve ? rules.ReserveBalance : rules.ProBalance), 1, 200);
                    profile = PlayerProfile.Generate(values, position, ability, age, rules.Players);
                }
                else age = values.NextInt(25, 66);

                Contract contract = default;
                if (clubId != 0)
                {
                    int wageFactor = profile == null ? 20 : reserve ? 10 : profile.Ability;
                    int salary = 18000 + finance * finance * wageFactor * values.NextInt(2, 6);
                    contract = new Contract(clubId, rules.StartDay.Year + values.NextInt(1, 6), salary);
                }
                var person = new Person(personCount + 1, nationId, name, job, age, contract, profile);
                tables.Persons[personCount++] = person;
            }

            private string Language(WorldRules.Country country) => country.Languages[names.NextInt(0, country.Languages.Length)];

            private static int Spread(SimulationRandom random, int width)
                => random.NextInt(0, width + 1) - random.NextInt(0, width + 1);

            // Zieht neu, bis das Merkmal noch frei ist.
            private static T Unique<T, TKey>(HashSet<TKey> used, Func<T> draw, Func<T, TKey> key)
            {
                for (int attempt = 0; attempt < 128; attempt++)
                {
                    var candidate = draw();
                    if (used.Add(key(candidate))) return candidate;
                }
                throw new InvalidOperationException("Der Vorrat an Namen oder Farben ist erschöpft.");
            }
        }
    }
}
