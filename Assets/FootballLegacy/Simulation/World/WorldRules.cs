using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace FootballLegacy.Simulation
{
    public sealed class WorldRules
    {
        internal sealed class Division
        {
            internal readonly int Clubs, Strength, Finance, Facilities;

            internal Division(string[] row, int offset)
            {
                Clubs = Number(row[offset], 4, 32);
                if (Clubs % 2 != 0) throw new FormatException("Die Ligagrösse muss gerade sein.");
                Strength = Number(row[offset+1], 1, 200);
                Finance = Number(row[offset+2], 1, 100);
                Facilities = Number(row[offset+3], 1, 20);
            }
        }

        internal sealed class Country
        {
            internal readonly string Code;
            internal readonly string[] Languages;
            internal readonly Division[] Divisions;
            internal Country(string[] row, NameGenerator names)
            {
                Code = row[0];
                Languages = row[1].Split(',');
                if (!Languages.All(names.Supports)) throw new FormatException("Unbekannter Sprachraum.");
                Divisions = new[] { new Division(row, 2), new Division(row, 6) };
            }
        }

        internal readonly Country[] Countries;
        internal readonly DateTime StartDay;
        internal readonly Position[] First, Reserve;
        internal readonly Occupation[] Staff, Pool;
        internal readonly int ClubSpread, PlayerSpread, ReserveGap, FreeGap, FinanceSpread, FacilitySpread;
        internal readonly int ProAge, ProAgeSpread, ReserveAgeFrom, ReserveAgeTo;
        // Fester Ausgleich je Kaderart. Er hält die mittlere Stärke trotz Altersabschlag auf dem Wert des Vereins.
        internal readonly int ProBalance, ReserveBalance;
        private readonly int youngRate, primeFrom, primeTo, veteranRate;
        internal readonly int ClubCount;
        internal readonly CompetitionFormat LeagueFormat, CupFormat;
        internal readonly NameGenerator Names;
        internal readonly PlayerRules Players;
        internal readonly NameBlocklist Blocklist;
        private readonly int[] sizes;

        public static WorldRules LoadDirectory(string directory)
        {
            string Read(string file) => File.ReadAllText(Path.Combine(directory, file), new UTF8Encoding(false, true));
            return new WorldRules(Read("World.txt"), Read("Names.txt"), Read("Positions.txt"), Read("Excluded.txt"));
        }

        internal WorldRules(string world, string names, string positions, string excluded)
        {
            Blocklist = new NameBlocklist(excluded);
            Names = new NameGenerator(names, Blocklist);
            Players = new PlayerRules(positions);
            using var reader = new StringReader(world);
            string[] ReadRow(string key, int length = 0)
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.Length == 0 || line[0] == '#') continue;
                    string[] row = line.Split('|');
                    if (row[0] != key || (length > 0 && row.Length != length))
                        throw new FormatException($"Fehlerhafte Weltregel für «{key}».");
                    return row;
                }
                throw new FormatException($"Fehlende Weltregel «{key}».");
            }

            StartDay = DateTime.ParseExact(ReadRow("start", 2)[1], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (StartDay.Year < 2000 || StartDay.Year > 2100) throw new FormatException("Ungültiges Startjahr.");
            sizes = ReadRow("persons", 4).Skip(1).Select(s => Number(s, 1, 200000)).ToArray();
            var formats = ReadRow("format", 3);
            LeagueFormat = Parse<CompetitionFormat>(formats[1]);
            CupFormat = Parse<CompetitionFormat>(formats[2]);
            if (LeagueFormat != CompetitionFormat.DoubleRoundRobin || CupFormat != CompetitionFormat.Knockout)
                throw new FormatException("Ungültige Wettbewerbsformate.");
            First = Squad(ReadRow("first"));
            Reserve = Squad(ReadRow("reserve"));
            Staff = ReadRow("staff").Skip(1).Select(Parse<Occupation>).ToArray();
            if (Staff.Length > 40 || !Staff.Contains(Occupation.Coach) ||
                Staff.Any(j => j != Occupation.Coach && j != Occupation.Scout && j != Occupation.Doctor))
                throw new FormatException("Ungültiger Vereinsstab.");

            var pool = new List<Occupation>();
            foreach (string entry in ReadRow("pool", 8).Skip(1))
            {
                var pair = entry.Split('=');
                if (pair.Length != 2) throw new FormatException("Ungültige Berufsverteilung.");
                var job = Parse<Occupation>(pair[0]);
                if (pool.Contains(job)) throw new FormatException("Doppelter Beruf.");
                pool.AddRange(Enumerable.Repeat(job, Number(pair[1], 1, 100)));
            }
            if (pool.Count != 100) throw new FormatException("Berufsanteile müssen 100 Prozent ergeben.");
            Pool = pool.ToArray();
            var spread = ReadRow("spread", 7);
            ClubSpread = Number(spread[1], 1, 50);
            PlayerSpread = Number(spread[2], 1, 50);
            ReserveGap = Number(spread[3], 0, 100);
            FreeGap = Number(spread[4], 0, 100);
            FinanceSpread = Number(spread[5], 1, 50);
            FacilitySpread = Number(spread[6], 1, 10);
            var age = ReadRow("age", 5);
            ProAge = Number(age[1], 16, 42);
            ProAgeSpread = Number(age[2], 0, 13);
            ReserveAgeFrom = Number(age[3], 16, 42);
            ReserveAgeTo = Number(age[4], ReserveAgeFrom, 42);
            if (ProAge - ProAgeSpread < 16 || ProAge + ProAgeSpread > 42)
                throw new FormatException("Ungültiges Alter der Profis.");
            var curve = ReadRow("agecurve", 5);
            youngRate = Number(curve[1], 0, 10);
            primeFrom = Number(curve[2], 16, 42);
            primeTo = Number(curve[3], primeFrom, 42);
            veteranRate = Number(curve[4], 0, 10);
            // Erwartungswert des Abschlags in der jeweiligen Altersverteilung, auf ganze Punkte gerundet.
            int sum = 0, count = 0;
            for (int up = 0; up <= ProAgeSpread; up++)
                for (int down = 0; down <= ProAgeSpread; down++, count++)
                    sum += AgePenalty(ProAge + up - down);
            ProBalance = (2 * sum + count) / (2 * count);
            sum = 0;
            for (int year = ReserveAgeFrom; year <= ReserveAgeTo; year++) sum += AgePenalty(year);
            count = ReserveAgeTo - ReserveAgeFrom + 1;
            ReserveBalance = (2 * sum + count) / (2 * count);

            string[] codes = { "CH","DE","AT","EN","ES","IT","FR","NL" };
            Countries = codes.Select(code => new Country(ReadRow(code, 10), Names)).ToArray();
            while (reader.ReadLine() is string rest)
                if (rest.Trim().Length != 0 && !rest.TrimStart().StartsWith("#", StringComparison.Ordinal))
                    throw new FormatException("Überzählige Weltregel.");
            // Jeder Spitzname wird je Nation nur einmal vergeben.
            foreach (var country in Countries)
                if (country.Languages.Any(l => Names.NicknameCount(l) < country.Divisions.Sum(d => d.Clubs)))
                    throw new FormatException($"Zu wenige Spitznamen für «{country.Code}».");
            ClubCount = Countries.Sum(c => c.Divisions.Sum(d => d.Clubs));
            if (sizes[0] < ClubCount * (First.Length + Reserve.Length + Staff.Length) + 100 ||
                sizes[1] <= sizes[0] || sizes[2] <= sizes[1])
                throw new FormatException("Ungültige Personenzahlen für die Kader und den Stab.");
        }

        internal int PersonCount(DatabaseSize size) => size <= DatabaseSize.Large
            ? sizes[(int)size] : throw new ArgumentOutOfRangeException(nameof(size));

        internal int AgePenalty(int age) => age < primeFrom ? youngRate * (primeFrom - age)
            : age > primeTo ? veteranRate * (age - primeTo) : 0;

        private static Position[] Squad(string[] row)
        {
            var positions = row.Skip(1).Select(Parse<Position>).ToArray();
            if (positions.Length > 50 || positions.Count(p => p == Position.Goalkeeper) < 2 ||
                positions.Distinct().Count() != Enum.GetValues(typeof(Position)).Length)
                throw new FormatException("Die Kaderplanung ist unvollständig.");
            return positions;
        }

        private static T Parse<T>(string value) where T : struct, Enum
            => Enum.IsDefined(typeof(T), value) ? (T)Enum.Parse(typeof(T), value) : throw new FormatException(value);

        private static int Number(string text, int min, int max)
        {
            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value)
                || value < min || value > max) throw new FormatException($"Wert «{text}» ausserhalb {min}–{max}.");
            return value;
        }
    }
}
