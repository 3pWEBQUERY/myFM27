using System;
using System.IO;
using System.Security.Cryptography;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine
    {
        private const int ReplayMagic = 0x50524C46; // FLRP
        private const int HistoryVersion = 2;

        private static bool HasHistory(MatchSetup input) =>
            input.HomeHistory.ClubId != 0 || input.AwayHistory.ClubId != 0;

        private static void WriteHistory(BinaryWriter writer, MatchSetup input)
        {
            if (!HasHistory(input)) return;
            foreach (var history in new[] { input.HomeHistory, input.AwayHistory })
            {
                byte[] bytes = Convert.FromBase64String(history.ToString());
                writer.Write(checked((ushort)bytes.Length));
                writer.Write(bytes);
            }
        }

        private static TacticalHistory ReadHistory(BinaryReader reader)
        {
            int length = reader.ReadUInt16();
            if (length > TacticalHistory.MaxChars * 3 / 4)
                throw new InvalidDataException("Taktische Erinnerung ist zu gross.");
            var bytes = reader.ReadBytes(length);
            if (bytes.Length != length) throw new EndOfStreamException();
            return TacticalHistory.Parse(Convert.ToBase64String(bytes));
        }

        // ME-04. Keine Momentaufnahmen, nur Startbedingungen und Befehle.
        public byte[] Record()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(ReplayMagic);
            writer.Write(factory.World.Seed);
            writer.Write(factory.World.Start.IsStandard);
            writer.Write((byte)factory.World.Size);
            writer.Write(ReplayContext(factory, setup));
            writer.Write(setup.Seed);
            writer.Write(setup.HomeId);
            writer.Write(setup.AwayId);
            writer.Write((byte)((setup.Knockout ? 1 : 0) | (setup.Neutral ? 2 : 0) | (setup.Rain ? 4 : 0)
                | (setup.HomeCoach ? 8 : 0) | (setup.AwayCoach ? 16 : 0)));
            writer.Write((byte)setup.Surface);
            WritePlan(writer, setup.Home);
            WritePlan(writer, setup.Away);
            WriteHistory(writer, setup);
            writer.Write(inputs.Count);
            foreach (var input in inputs)
            {
                writer.Write(input.Tick);
                // Bit 0 ist die Mannschaft, Bit 1 unterscheidet Wechsel und Taktik.
                writer.Write((byte)(input.Side | (input.Slot < 0 ? 0 : 2)));
                if (input.Slot < 0) WritePlan(writer, input.Plan);
                else
                {
                    writer.Write((byte)input.Slot);
                    writer.Write((byte)input.Substitute);
                }
            }
            return SaveContainer.Encode(stream.ToArray(), HasHistory(setup) ? HistoryVersion : 1);
        }

        public static MatchEngine Replay(MatchFactory factory, byte[] record)
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            byte[] bytes = SaveContainer.Decode(record, out int version);
            using var reader = new BinaryReader(new MemoryStream(bytes, false));
            try
            {
                if ((version != 1 && version != HistoryVersion) || reader.ReadInt32() != ReplayMagic)
                    throw new InvalidDataException("Unbekanntes Format der Matchaufzeichnung.");
                var world = factory.World;
                if (reader.ReadUInt64() != world.Seed || reader.ReadByte() != (world.Start.IsStandard ? 1 : 0)
                    || reader.ReadByte() != (byte)world.Size)
                    throw new InvalidDataException("Die Aufnahme gehört zu einer anderen Spielwelt.");

                byte[] fingerprint = reader.ReadBytes(32);
                var setup = new MatchSetup(reader.ReadUInt64(), reader.ReadInt32(), reader.ReadInt32());
                byte flags = reader.ReadByte();
                if (flags > 31 || setup.HomeId == setup.AwayId ||
                    setup.HomeId < 1 || setup.AwayId < 1 || setup.HomeId > world.Clubs.Count || setup.AwayId > world.Clubs.Count)
                    throw new InvalidDataException("Ungültige Ausgangslage der Partie.");
                setup.Knockout = (flags & 1) != 0;
                setup.Neutral = (flags & 2) != 0;
                setup.Rain = (flags & 4) != 0;
                setup.HomeCoach = (flags & 8) != 0;
                setup.AwayCoach = (flags & 16) != 0;
                setup.Surface = (PitchSurface)reader.ReadByte();
                setup.Home = ReadPlan(reader);
                setup.Away = ReadPlan(reader);
                if (version == HistoryVersion)
                {
                    setup.HomeHistory = ReadHistory(reader);
                    setup.AwayHistory = ReadHistory(reader);
                    if (!HasHistory(setup)) throw new InvalidDataException("Leere taktische Vorgeschichte.");
                }
                if (!fingerprint.AsSpan().SequenceEqual(ReplayContext(factory, setup)))
                    throw new InvalidDataException("Die Kader oder Spielregeln weichen von der Aufnahme ab.");
                int count = reader.ReadInt32();
                if (count < 0 || count > (bytes.Length - reader.BaseStream.Position) / 7)
                    throw new InvalidDataException("Ungültige Anzahl an Matchbefehlen.");
                var engine = factory.Create(setup);
                for (int i = 0; i < count; i++)
                {
                    int tick = reader.ReadInt32();
                    byte type = reader.ReadByte();
                    if (type > 3) throw new InvalidDataException("Unbekannter Matchbefehl.");
                    engine.Queue(type < 2
                        ? new MatchCommand(tick, type, ReadPlan(reader))
                        : new MatchCommand(tick, type & 1, reader.ReadByte(), reader.ReadByte()));
                }
                if (reader.BaseStream.Position != bytes.Length)
                    throw new InvalidDataException("Überzählige Daten in der Matchaufzeichnung.");
                return engine;
            }
            catch (Exception error) when (error is EndOfStreamException or ArgumentException or InvalidOperationException)
            {
                throw new InvalidDataException("Unvollständige oder ungültige Matchaufzeichnung.", error);
            }
        }

        private static void WritePlan(BinaryWriter writer, TeamPlan plan)
        {
            writer.Write((byte)plan.Formation);
            writer.Write((byte)plan.Mentality);
            writer.Write((byte)plan.Tempo);
            writer.Write((byte)plan.Width);
            writer.Write((byte)plan.Passing);
            writer.Write((byte)plan.Risk);
            writer.Write((byte)plan.Press);
            writer.Write((byte)plan.Line);
            writer.Write((byte)plan.Tackling);
            writer.Write((byte)plan.TimeWasting);
        }

        private static TeamPlan ReadPlan(BinaryReader reader) => new TeamPlan
        {
            Formation = reader.ReadByte(),
            Mentality = reader.ReadByte(),
            Tempo = reader.ReadByte(),
            Width = reader.ReadByte(),
            Passing = reader.ReadByte(),
            Risk = reader.ReadByte(),
            Press = reader.ReadByte(),
            Line = reader.ReadByte(),
            Tackling = reader.ReadByte(),
            TimeWasting = reader.ReadByte()
        };

        // Der Weltstartwert allein unterscheidet keine später geänderten
        // Aufstellungen. Andere Vereine und der Kalender bleiben unabhängig.
        private static byte[] ReplayContext(MatchFactory factory, MatchSetup setup)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(factory.HalfTicks);
            writer.Write(factory.ExtraTicks);
            writer.Write(factory.MaxChanges);
            writer.Write(factory.MaxWindows);
            writer.Write(factory.RoleText.Replace("\r", ""));
            foreach (var formation in factory.Formations)
                foreach (var slot in formation)
                {
                    writer.Write(slot.X); writer.Write(slot.Y);
                    writer.Write(slot.Role); writer.Write(slot.DefRole);
                    writer.Write((byte)slot.Position);
                }
            foreach (int id in new[] { setup.HomeId, setup.AwayId })
            {
                var club = factory.World.Club(id);
                writer.Write(club.NationId); writer.Write(club.Place);
                writer.Write(club.Fans); writer.Write(club.Stadium.Capacity);
                int formation = id == setup.HomeId ? setup.Home.Formation : setup.Away.Formation;
                foreach (int playerId in factory.Lineup(id, formation))
                {
                    writer.Write(playerId);
                    factory.World.Person(playerId).Profile.Write(writer);
                }
            }
            WriteHistory(writer, setup);
            using var sha = SHA256.Create();
            return sha.ComputeHash(stream.GetBuffer(), 0, checked((int)stream.Length));
        }
    }
}
