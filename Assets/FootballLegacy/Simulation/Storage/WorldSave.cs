using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FootballLegacy.Simulation
{
    public static class WorldSave
    {
        private const int CurrentVersion = 2;
        private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        public static void Save(string path, World world) => AtomicSaveFile.Write(path, Encode(world));

        public static World Load(string path, WorldRules rules)
        {
            using var file = File.OpenRead(path);
            if (file.Length > SaveContainer.MaxFileBytes) throw new InvalidDataException("Spielstand zu gross.");
            using var reader = new BinaryReader(file);
            return Decode(reader.ReadBytes((int)file.Length), rules);
        }

        public static bool TryAutosave(World world, AutosaveRotation rotation, AutosaveInterval interval, DateTime previousDay)
            => rotation.TrySave(interval, previousDay, world.Season.Day, () => Encode(world));

        public static byte[] Encode(World world) => SaveContainer.Encode(Payload(world), CurrentVersion);

        // Reihenfolge und IDs bleiben Teil des Formats. Alle Zahlen sind Little Endian.
        internal static byte[] Payload(World world)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream, Utf8, true);
            void Text(string value)
            {
                byte[] bytes = Utf8.GetBytes(value);
                writer.Write(checked((ushort)bytes.Length));
                writer.Write(bytes);
            }
            void Ids(IReadOnlyList<int> ids)
            {
                writer.Write(checked((byte)ids.Count));
                foreach (int id in ids) writer.Write(id);
            }

            writer.Write(world.Seed);
            writer.Write(world.Start.IsStandard);
            writer.Write(world.RandomState);
            writer.Write((byte)world.Size);
            writer.Write(world.Season.StartYear);
            writer.Write(world.Season.Day.Ticks);
            writer.Write(world.Nations.Count);
            writer.Write(world.Clubs.Count);
            writer.Write(world.Persons.Count);
            foreach (var n in world.Nations)
            {
                writer.Write(n.Id);
                Text(n.Code);
            }
            foreach (var c in world.Competitions)
            {
                writer.Write(c.Id);
                writer.Write(c.NationId);
                Text(c.Name);
                writer.Write((byte)c.Tier);
                writer.Write((byte)c.Format);
                Ids(c.ClubIds);
            }
            foreach (var club in world.Clubs)
            {
                writer.Write(club.Id);
                writer.Write(club.NationId);
                Text(club.Name);
                Text(club.Place);
                Text(club.Nickname);
                writer.Write(club.Founded);
                writer.Write(club.RivalId);
                writer.Write(club.Fans);
                writer.Write((byte)club.Philosophy);
                writer.Write(club.FinancialPower);
                writer.Write(club.Infrastructure);
                writer.Write(club.Stadium.Id);
                Text(club.Stadium.Name);
                writer.Write(club.Stadium.Capacity);
                club.Design.Write(writer);
            }
            foreach (var team in world.Teams)
            {
                writer.Write(team.Id);
                writer.Write(team.ClubId);
                writer.Write(team.Reserve);
                Ids(team.PlayerIds);
            }
            foreach (var p in world.Persons)
            {
                writer.Write(p.Id);
                writer.Write(p.NationId);
                Text(p.Name);
                writer.Write((byte)p.Job);
                writer.Write((byte)p.Age);
                writer.Write(p.ClubId);
                if (p.ClubId != 0)
                {
                    writer.Write(p.Contract.EndYear);
                    writer.Write(p.Contract.AnnualSalary);
                }
                p.Profile?.Write(writer);
            }
            world.Records.Write(writer);
            writer.Flush();
            return stream.ToArray();
        }

        public static World Decode(byte[] data, WorldRules rules)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            return Decode(SaveContainer.Decode(data, out int version), version, rules);
        }

        // Gegenstück zu Payload. Liest und prüft den entpackten Inhalt.
        internal static World Decode(byte[] payload, int version, WorldRules rules)
        {
            if (version > CurrentVersion) throw new InvalidDataException("Die Spielstandversion ist zu neu.");
            using var stream = new MemoryStream(payload, false);
            using var reader = new BinaryReader(stream, Utf8);
            try
            {
                var world = Read(reader, version, rules);
                if (stream.Position != stream.Length) throw new InvalidDataException("Überzählige Spielstanddaten.");
                WorldValidator.Check(world, rules, rules.Blocklist);
                return world;
            }
            catch (Exception e) when (e is EndOfStreamException || e is ArgumentException || e is OverflowException)
            {
                throw new InvalidDataException("Unvollständige oder ungültige Weltdaten.", e);
            }
        }

        private static World Read(BinaryReader reader, int version, WorldRules rules)
        {
            int Int() => reader.ReadInt32();
            bool Flag() => reader.ReadByte() switch
            {
                0 => false, 1 => true, _ => throw new InvalidDataException("Ungültiger Wahrheitswert.")
            };
            string Text()
            {
                int length = reader.ReadUInt16();
                if (length == 0 || length > 512) throw new InvalidDataException("Ungültige Textlänge.");
                byte[] bytes = reader.ReadBytes(length);
                if (bytes.Length != length) throw new EndOfStreamException();
                return Utf8.GetString(bytes);
            }
            int[] Ids()
            {
                int[] ids = new int[reader.ReadByte()];
                for (int i = 0; i < ids.Length; i++) ids[i] = Int();
                return ids;
            }

            ulong seed = reader.ReadUInt64();
            var start = Flag() ? WorldStart.Standard : WorldStart.New(seed);
            ulong state = reader.ReadUInt64();
            var size = (DatabaseSize)reader.ReadByte();
            var season = new Season(Int(), new DateTime(reader.ReadInt64(), DateTimeKind.Unspecified));
            int nations = Int(), clubs = Int(), persons = Int();
            if (seed != start.Seed || size > DatabaseSize.Large || nations != rules.Countries.Length ||
                clubs != rules.ClubCount || persons != rules.PersonCount(size) || season.Day.TimeOfDay != TimeSpan.Zero)
                throw new InvalidDataException("Weltgrösse, Spieltag oder Startwert passen nicht.");
            var tables = new WorldTables(nations, clubs, persons);
            for (int i = 0; i < nations; i++) tables.Nations[i] = new Nation(Int(), Text());
            for (int i = 0; i < tables.Competitions.Length; i++)
                tables.Competitions[i] = new Competition(Int(), Int(), Text(), reader.ReadByte(),
                    (CompetitionFormat)reader.ReadByte(), Ids());
            for (int i = 0; i < clubs; i++)
                tables.Clubs[i] = new Club(Int(), Int(), Text(), Text(), Text(), Int(), Int(), Int(),
                    (Philosophy)reader.ReadByte(), Int(), Int(), new Stadium(Int(), Text(), Int()), ClubDesign.Read(reader));
            for (int i = 0; i < tables.Teams.Length; i++) tables.Teams[i] = new Team(Int(), Int(), Flag(), Ids());
            for (int i = 0; i < persons; i++)
            {
                int id = Int(), nation = Int();
                string name = Text();
                var job = (Occupation)reader.ReadByte();
                int age = reader.ReadByte(), club = Int();
                Contract contract = club == 0 ? default : new Contract(club, Int(), Int());
                var profile = job == Occupation.Player ? PlayerProfile.Read(reader) : null;
                tables.Persons[i] = new Person(id, nation, name, job, age, contract, profile);
            }
            // Version 1 enthält nur die Welt. Beim ersten Laden beginnt ihre Karrierechronik leer.
            var history = version == 1 ? CareerRecords.Empty : CareerRecords.Read(reader);
            return new World(tables, start, size, season, state, history);
        }
    }
}
