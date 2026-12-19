using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FootballLegacy.Simulation
{
    // Eigene Kontakte der letzten Partie und gemeinsame Einsatzzeiten.
    // Alle Koordinaten zeigen in Angriffsrichtung.
    public sealed class TacticalHistory
    {
        private const byte CornerVersion = 2;
        private const int MaxPlayers = 22;
        private const byte PracticeVersion = 3;
        internal const int MaxChars = 2304;
        internal TeamPractice Practice { get; private set; } = TeamPractice.Empty;
        private readonly SortedDictionary<int, AttackMemory.Previous> players = new SortedDictionary<int, AttackMemory.Previous>();
        public static TacticalHistory Empty { get; } = new TacticalHistory(0);
        public int ClubId { get; }

        private TacticalHistory(int clubId) => ClubId = clubId;

        public void CheckClub(int clubId)
        {
            if (ClubId != 0 && ClubId != clubId)
                throw new ArgumentException("Taktische Erinnerung eines anderen Vereins.");
        }

        internal AttackMemory.Previous For(int personId) =>
            players.TryGetValue(personId, out var memory) ? memory : default;

        internal static TacticalHistory Capture(int clubId, IEnumerable<MatchPlayer> participants)
        {
            var result = new TacticalHistory(clubId);
            foreach (var player in participants)
            {
                if (player.CompletedPractice != null) result.Practice = player.CompletedPractice;
                var memory = player.Attack.Current();
                if (memory.Flags != 0) result.players.Add(player.PersonId, memory);
            }
            return result;
        }

        public override string ToString()
        {
            if (ClubId == 0) return "";
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(Practice.Count != 0 ? PracticeVersion :
                players.Values.Any(p => p.CornerTarget != 0) ? CornerVersion : (byte)1);
            writer.Write(ClubId);
            writer.Write(checked((byte)players.Count));
            foreach (var pair in players)
            {
                writer.Write(pair.Key);
                writer.Write(pair.Value.Flags);
                if (pair.Value.Pass.Direction != 0) Write(writer, pair.Value.Pass);
                if (pair.Value.Shot.Direction != 0) Write(writer, pair.Value.Shot);
                if (pair.Value.CornerTarget != 0) writer.Write(pair.Value.CornerTarget);
            }
            if (Practice.Count != 0) Practice.Write(writer);
            return Convert.ToBase64String(stream.ToArray());
        }

        private static void Write(BinaryWriter writer, AttackMemory.Release release)
        {
            writer.Write(release.X);
            writer.Write(release.Y);
            writer.Write(release.TargetY);
        }

        private static AttackMemory.Release Read(BinaryReader reader, bool prepared)
        {
            int x = reader.ReadInt32(), y = reader.ReadInt32(), targetY = reader.ReadInt32();
            if ((uint)x > MatchMath.LengthMm || (uint)y > MatchMath.WidthMm || (uint)targetY > MatchMath.WidthMm)
                throw Invalid();
            return new AttackMemory.Release { Direction = 1, X = x, Y = y, TargetY = targetY, Prepared = prepared };
        }

        private static ArgumentException Invalid() => new ArgumentException("Ungültige taktische Erinnerung.");

        public static TacticalHistory Parse(string text)
        {
            if (text == "") return Empty;
            if (text == null || text.Length > MaxChars) throw Invalid();
            try
            {
                using var reader = new BinaryReader(new MemoryStream(Convert.FromBase64String(text), false));
                int version = reader.ReadByte();
                if (version != 1 && version != CornerVersion && version != PracticeVersion) throw Invalid();
                int clubId = reader.ReadInt32(), count = reader.ReadByte();
                if (clubId <= 0 || count > MaxPlayers) throw Invalid();
                var result = new TacticalHistory(clubId);
                int previousId = 0;
                for (int i = 0; i < count; i++)
                {
                    int id = reader.ReadInt32(), flags = reader.ReadByte();
                    if (id <= previousId || flags == 0 || flags > (version >= CornerVersion ? 15 : 7) || (flags & 3) == 2) throw Invalid();
                    previousId = id;
                    var pass = (flags & 1) != 0 ? Read(reader, (flags & 2) != 0) : default;
                    var shot = (flags & 4) != 0 ? Read(reader, false) : default;
                    int corner = 0;
                    if ((flags & 8) != 0)
                    {
                        corner = reader.ReadInt32();
                        if (corner <= 0 || corner == id) throw Invalid();
                    }
                    result.players.Add(id, new AttackMemory.Previous(pass, shot, corner));
                }
                if (version == PracticeVersion) result.Practice = TeamPractice.Read(reader);
                if (result.ToString() != text) throw Invalid();
                return result;
            }
            catch (Exception e) when (e is FormatException || e is EndOfStreamException)
            {
                throw Invalid();
            }
        }
    }

    public sealed partial class MatchEngine
    {
        // Bei der Auswechslung bleibt der vorherige Spieler mit den eigenen
        // Kontakten erhalten. Ein Feldplatz ist kein Identitätsmerkmal.
        private readonly List<MatchPlayer> participants = new List<MatchPlayer>(34);

        private void Register(MatchPlayer player)
        {
            var history = player.Side == 0 ? setup.HomeHistory : setup.AwayHistory;
            player.Attack = new AttackMemory(history.For(player.PersonId));
            participants.Add(player);
        }

        public TacticalHistory NextHistory(int side)
        {
            if ((uint)side > 1) throw new ArgumentOutOfRangeException(nameof(side));
            if (!Finished) throw new InvalidOperationException("Die Partie läuft noch.");
            return TacticalHistory.Capture(ClubId(side), participants.Where(p => p.Side == side));
        }
    }
}
