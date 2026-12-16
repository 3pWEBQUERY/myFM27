using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FootballLegacy.Simulation
{
    public enum RecordedAction : byte { Pass, Shot, Duel, Recovery, Run }
    public enum RecordedResult : byte { Failed, Success, Goal }

    // Spieltage ab Karrierestart, Geld in ganzen Einheiten, Zeit in
    // Simulationsschritten und Position in Zentimetern. Vereinslos ist 0.
    public sealed class CareerRecords
    {
        private readonly List<(int Day, int PlayerId, int FromClubId, int ToClubId, long Fee)> transfers = new();
        private readonly List<(int Id, int Day, int CompetitionId, int HomeId, int AwayId,
            ushort HomeGoals, ushort AwayGoals, ulong Seed)> matches = new();
        private readonly List<(int MatchId, int Tick, int ClubId, int PlayerId, RecordedAction Action,
            ushort Xcm, ushort Ycm, RecordedResult Result)> events = new();
        private readonly List<(int Day, int ClubId, ushort TemplateId, int PersonId)> messages = new();

        private CareerRecords()
        {
            Transfers = transfers.AsReadOnly();
            Matches = matches.AsReadOnly();
            Events = events.AsReadOnly();
            Messages = messages.AsReadOnly();
        }

        public static CareerRecords Empty => new CareerRecords();
        public IReadOnlyList<(int Day, int PlayerId, int FromClubId, int ToClubId, long Fee)> Transfers { get; }
        public IReadOnlyList<(int Id, int Day, int CompetitionId, int HomeId, int AwayId,
            ushort HomeGoals, ushort AwayGoals, ulong Seed)> Matches { get; }
        public IReadOnlyList<(int MatchId, int Tick, int ClubId, int PlayerId, RecordedAction Action,
            ushort Xcm, ushort Ycm, RecordedResult Result)> Events { get; }
        public IReadOnlyList<(int Day, int ClubId, ushort TemplateId, int PersonId)> Messages { get; }
        public (int PersonId, int ClubId, byte Level, int Experience)? Coach { get; private set; }
        public int? CoachId => Coach?.PersonId;

        internal void SetCoach(int personId, int clubId, byte level, int experience) =>
            Coach = (personId, clubId, level, experience);

        internal void AddTransfer(int day, int playerId, int fromClubId, int toClubId, long fee) =>
            transfers.Add((day, playerId, fromClubId, toClubId, fee));

        // Nur anhängen. Die Reihenfolge erhält die Kennnummern über Spielstände hinweg.
        internal int AddMatch(int day, int competitionId, int homeId, int awayId, ushort homeGoals,
            ushort awayGoals, ulong seed)
        {
            matches.Add((matches.Count + 1, day, competitionId, homeId, awayId, homeGoals, awayGoals, seed));
            return matches.Count;
        }

        internal void AddEvent(int matchId, int tick, int clubId, int playerId, RecordedAction action,
            ushort xcm, ushort ycm, RecordedResult result) =>
            events.Add((matchId, tick, clubId, playerId, action, xcm, ycm, result));

        internal void AddMessage(int day, int clubId, ushort templateId, int personId) =>
            messages.Add((day, clubId, templateId, personId));

        internal (
            IEnumerable<(int Day, int PlayerId, int FromClubId, int ToClubId, long Fee)> Transfers,
            IEnumerable<(int Id, int Day, int CompetitionId, int HomeId, int AwayId,
                ushort HomeGoals, ushort AwayGoals, ulong Seed)> Matches,
            IEnumerable<(int MatchId, int Tick, int ClubId, int PlayerId, RecordedAction Action,
                ushort Xcm, ushort Ycm, RecordedResult Result)> Events,
            IEnumerable<(int Day, int ClubId, ushort TemplateId, int PersonId)> Messages
        ) HistoryFor(int clubId)
        {
            if (clubId < 1) throw new ArgumentOutOfRangeException(nameof(clubId));
            return (transfers.Where(t => t.FromClubId == clubId || t.ToClubId == clubId),
                matches.Where(m => m.HomeId == clubId || m.AwayId == clubId),
                events.Where(e => e.ClubId == clubId),
                messages.Where(m => m.ClubId == clubId));
        }

        internal void Validate(int personCount, int clubCount, int competitionCount)
        {
            bool Person(int id) => id > 0 && id <= personCount;
            bool Club(int id) => id > 0 && id <= clubCount;
            foreach (var t in transfers)
                if (t.Day < 0 || !Person(t.PlayerId) || t.FromClubId == t.ToClubId || t.Fee < 0 ||
                    !(Club(t.FromClubId) || t.FromClubId == 0 && t.Fee == 0) ||
                    !(Club(t.ToClubId) || t.ToClubId == 0 && t.Fee == 0))
                    throw new InvalidDataException("Ungültiger Transfer im Karriereverlauf.");
            foreach (var m in matches)
                if (m.Day < 0 || m.CompetitionId < 1 || m.CompetitionId > competitionCount ||
                    !Club(m.HomeId) || !Club(m.AwayId) || m.HomeId == m.AwayId)
                    throw new InvalidDataException("Ungültige Partie im Karriereverlauf.");
            foreach (var e in events)
            {
                if (e.MatchId < 1 || e.MatchId > matches.Count || !Person(e.PlayerId) || e.Tick < 0 ||
                    e.Xcm > 10500 || e.Ycm > 6800 || e.Action > RecordedAction.Run || e.Result > RecordedResult.Goal)
                    throw new InvalidDataException("Ungültiges Spielereignis.");
                var match = matches[e.MatchId - 1];
                if (e.ClubId != match.HomeId && e.ClubId != match.AwayId)
                    throw new InvalidDataException("Verein des Spielereignisses fehlt in der Partie.");
            }
            foreach (var m in messages)
                if (m.Day < 0 || !Club(m.ClubId) || m.TemplateId == 0 || !Person(m.PersonId))
                    throw new InvalidDataException("Ungültiger Nachrichtenbezug.");
            if (Coach is { } c && (!Person(c.PersonId) || c.ClubId != 0 && !Club(c.ClubId) ||
                c.Level < 1 || c.Level > 100 || c.Experience < 0))
                throw new InvalidDataException("Ungültiges Trainerprofil.");
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write(transfers.Count);
            foreach (var t in transfers)
            {
                writer.Write(t.Day); writer.Write(t.PlayerId);
                writer.Write(t.FromClubId); writer.Write(t.ToClubId); writer.Write(t.Fee);
            }
            writer.Write(matches.Count);
            foreach (var m in matches)
            {
                writer.Write(m.Day); writer.Write(m.CompetitionId); writer.Write(m.HomeId);
                writer.Write(m.AwayId); writer.Write(m.HomeGoals); writer.Write(m.AwayGoals); writer.Write(m.Seed);
            }
            writer.Write(events.Count);
            foreach (var e in events)
            {
                writer.Write(e.MatchId); writer.Write(e.Tick); writer.Write(e.ClubId); writer.Write(e.PlayerId);
                writer.Write((byte)e.Action); writer.Write(e.Xcm); writer.Write(e.Ycm); writer.Write((byte)e.Result);
            }
            writer.Write(messages.Count);
            foreach (var m in messages)
            {
                writer.Write(m.Day); writer.Write(m.ClubId); writer.Write(m.TemplateId); writer.Write(m.PersonId);
            }
            writer.Write(Coach.HasValue);
            if (Coach is { } coach)
            {
                writer.Write(coach.PersonId); writer.Write(coach.ClubId);
                writer.Write(coach.Level); writer.Write(coach.Experience);
            }
        }

        internal static CareerRecords Read(BinaryReader reader)
        {
            int Count(int rowSize)
            {
                int n = reader.ReadInt32();
                var stream = reader.BaseStream;
                if (n < 0 || stream.CanSeek && n > (stream.Length - stream.Position) / rowSize)
                    throw new InvalidDataException("Ungültige Anzahl Einträge im Karriereverlauf.");
                return n;
            }

            try
            {
                var records = Empty;
                for (int n = Count(24); n > 0; n--)
                    records.AddTransfer(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(),
                        reader.ReadInt32(), reader.ReadInt64());
                for (int n = Count(28); n > 0; n--)
                    records.AddMatch(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(),
                        reader.ReadInt32(), reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt64());
                for (int n = Count(22); n > 0; n--)
                    records.AddEvent(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(),
                        (RecordedAction)reader.ReadByte(), reader.ReadUInt16(), reader.ReadUInt16(),
                        (RecordedResult)reader.ReadByte());
                for (int n = Count(14); n > 0; n--)
                    records.AddMessage(reader.ReadInt32(), reader.ReadInt32(), reader.ReadUInt16(), reader.ReadInt32());
                byte marker = reader.ReadByte();
                if (marker > 1) throw new InvalidDataException("Ungültige Markierung des Trainerprofils.");
                if (marker == 1)
                    records.SetCoach(reader.ReadInt32(), reader.ReadInt32(), reader.ReadByte(), reader.ReadInt32());
                return records;
            }
            catch (EndOfStreamException ex)
            {
                throw new InvalidDataException("Der Karriereverlauf ist unvollständig.", ex);
            }
        }
    }
}
