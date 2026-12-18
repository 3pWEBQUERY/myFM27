using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace FootballLegacy.Simulation.Match
{
    // Matchaufzeichnung nach ME-04: Startwert und Eingaben statt Positions- oder Videodaten. Mit denselben
    // Regeldaten entsteht daraus auf jedem Gerät exakt dieselbe Partie. Die Prüfsumme des Verlaufs belegt das (QS-02).
    public sealed class MatchRecord
    {
        public const byte Version = 1;
        private const uint Magic = 0x314D4C46; // «FLM1»

        // Eingaben mit allen ausgeführten Eingriffen von der Seitenlinie.
        public MatchInput Input { get; }
        // Länge der aufgezeichneten Partie in Rechenschritten.
        public int Ticks { get; }
        public int HomeGoals { get; }
        public int AwayGoals { get; }
        public int ShootoutHome { get; }
        public int ShootoutAway { get; }
        // SHA-256 des Verlaufs bis zum letzten Rechenschritt und der Regeldaten, mit denen er entstand.
        public string Checksum { get; }
        public string RulesFingerprint { get; }

        private MatchRecord(MatchInput input, int ticks, int homeGoals, int awayGoals, int shootoutHome, int shootoutAway,
            string checksum, string rulesFingerprint) =>
            (Input, Ticks, HomeGoals, AwayGoals, ShootoutHome, ShootoutAway, Checksum, RulesFingerprint) =
                (input, ticks, homeGoals, awayGoals, shootoutHome, shootoutAway, checksum, rulesFingerprint);

        // Zeichnet die Partie bis zum aktuellen Rechenschritt auf, auch mitten im Spiel.
        public static MatchRecord Of(MatchEngine engine, MatchRules rules)
        {
            if (engine == null) throw new ArgumentNullException(nameof(engine));
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            var source = engine.Input;
            var input = new MatchInput(source.Seed, source.Home, source.Away, source.Pitch, source.NeedsWinner, source.CrowdPermille,
                source.TravelKm, Played(engine));
            return new MatchRecord(input, engine.Tick, engine.HomeGoals, engine.AwayGoals, engine.ShootoutHome, engine.ShootoutAway,
                ChecksumOf(engine), rules.Fingerprint);
        }

        // Ausgeführte Eingriffe und solche, deren Zeitpunkt noch nicht erreicht ist.
        private static List<MatchCommand> Played(MatchEngine engine)
        {
            var list = new List<MatchCommand>(engine.Issued);
            foreach (var command in engine.Input.Commands)
                if (command.Tick > engine.Tick) list.Add(command);
            return list;
        }

        // Spielt die Partie bis zum genannten Rechenschritt nach, höchstens bis zum Ende der Aufzeichnung.
        // So lässt sich jede Szene wiederholen.
        public MatchEngine Replay(MatchRules rules, int untilTick = int.MaxValue)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (untilTick < 0) throw new ArgumentOutOfRangeException(nameof(untilTick));
            if (rules.Fingerprint != RulesFingerprint)
                throw new InvalidOperationException("Die Aufzeichnung stammt von anderen Regeldaten und lässt sich damit nicht abspielen.");
            var engine = new MatchEngine(rules, Input);
            int end = Math.Min(untilTick, Ticks);
            while (engine.Tick < end && engine.Step()) { }
            return engine;
        }

        // Prüft, ob das Nachspielen denselben Verlauf und dasselbe Ergebnis liefert.
        public bool Verify(MatchRules rules)
        {
            var engine = Replay(rules);
            return engine.Tick == Ticks && engine.HomeGoals == HomeGoals && engine.AwayGoals == AwayGoals
                && engine.ShootoutHome == ShootoutHome && engine.ShootoutAway == ShootoutAway && ChecksumOf(engine) == Checksum;
        }

        // SHA-256 über alle Ereignisse und den Zustand von Ball und Spielern im aktuellen Rechenschritt.
        public static string ChecksumOf(MatchEngine engine)
        {
            if (engine == null) throw new ArgumentNullException(nameof(engine));
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(engine.Tick);
            writer.Write((byte)engine.Period);
            writer.Write(engine.HomeGoals);
            writer.Write(engine.AwayGoals);
            writer.Write(engine.ShootoutHome);
            writer.Write(engine.ShootoutAway);
            var ball = engine.Ball;
            writer.Write(ball.X); writer.Write(ball.Y); writer.Write(ball.Z);
            writer.Write(ball.VX); writer.Write(ball.VY); writer.Write(ball.VZ);
            foreach (var actor in engine.Actors)
            {
                writer.Write(actor != null);
                if (actor == null) continue;
                writer.Write((byte)actor.SquadIndex);
                writer.Write(actor.X); writer.Write(actor.Y); writer.Write(actor.VX); writer.Write(actor.VY);
                writer.Write(actor.Energy);
            }
            var events = engine.Events;
            writer.Write(events.Count);
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                writer.Write(e.Tick);
                writer.Write((byte)e.Type); writer.Write((byte)e.Outcome); writer.Write(e.Side); writer.Write(e.Player);
                writer.Write(e.Other); writer.Write(e.Detail);
                writer.Write(e.X); writer.Write(e.Y); writer.Write(e.EndX); writer.Write(e.EndY);
                writer.Write(e.Value);
            }
            writer.Flush();
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(stream.GetBuffer(), 0, (int)stream.Length)).Replace("-", "");
        }

        public byte[] ToBytes()
        {
            using var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream)) Write(writer);
            return stream.ToArray();
        }

        public static MatchRecord FromBytes(byte[] bytes, MatchRules rules)
        {
            if (bytes == null) throw new ArgumentNullException(nameof(bytes));
            using var stream = new MemoryStream(bytes, false);
            using var reader = new BinaryReader(stream);
            var record = Read(reader, rules);
            if (stream.Position != stream.Length) throw new InvalidDataException("Nach der Matchaufzeichnung folgen weitere Daten.");
            return record;
        }

        public void Write(BinaryWriter writer)
        {
            if (writer == null) throw new ArgumentNullException(nameof(writer));
            writer.Write(Magic);
            writer.Write(Version);
            writer.Write(Input.Seed);
            writer.Write((byte)Input.Pitch);
            writer.Write(Input.NeedsWinner);
            writer.Write((ushort)Input.CrowdPermille);
            writer.Write((ushort)Input.TravelKm);
            WriteSide(writer, Input.Home);
            WriteSide(writer, Input.Away);
            writer.Write(checked((ushort)Input.Commands.Count));
            foreach (var command in Input.Commands)
            {
                writer.Write(command.Tick);
                writer.Write((byte)(command.Side | (int)command.Type << 1));
                // Auch ein ungültiger Eingriff bleibt Teil der Aufzeichnung, deshalb die volle Breite.
                writer.Write(command.A);
                writer.Write(command.B);
            }
            writer.Write(Ticks);
            writer.Write(checked((byte)HomeGoals));
            writer.Write(checked((byte)AwayGoals));
            writer.Write(checked((byte)ShootoutHome));
            writer.Write(checked((byte)ShootoutAway));
            writer.Write(Hex(Checksum));
            writer.Write(Hex(RulesFingerprint));
        }

        public static MatchRecord Read(BinaryReader reader, MatchRules rules)
        {
            if (reader == null) throw new ArgumentNullException(nameof(reader));
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            try
            {
                if (reader.ReadUInt32() != Magic) throw new InvalidDataException("Das ist keine Matchaufzeichnung.");
                byte version = reader.ReadByte();
                if (version != Version) throw new InvalidDataException($"Unbekannte Version {version} der Matchaufzeichnung.");
                ulong seed = reader.ReadUInt64();
                byte pitch = reader.ReadByte();
                if (pitch > (byte)PitchState.Poor) throw new InvalidDataException("Ungültiger Platzzustand.");
                bool needsWinner = Flag(reader);
                int crowd = reader.ReadUInt16(), travel = reader.ReadUInt16();
                var home = ReadSide(reader, rules.Tactics);
                var away = ReadSide(reader, rules.Tactics);
                var commands = new MatchCommand[reader.ReadUInt16()];
                for (int i = 0; i < commands.Length; i++)
                {
                    int tick = reader.ReadInt32(), packed = reader.ReadByte();
                    if (packed >> 1 > (int)MatchCommandType.SetRole) throw new InvalidDataException("Ungültiger Eingriff.");
                    commands[i] = new MatchCommand(tick, packed & 1, (MatchCommandType)(packed >> 1), reader.ReadInt32(), reader.ReadInt32());
                }
                int ticks = reader.ReadInt32();
                if (ticks < 0) throw new InvalidDataException("Ungültige Länge der Partie.");
                int homeGoals = reader.ReadByte(), awayGoals = reader.ReadByte(), shootoutHome = reader.ReadByte(), shootoutAway = reader.ReadByte();
                string checksum = Hex(reader), fingerprint = Hex(reader);
                var input = new MatchInput(seed, home, away, (PitchState)pitch, needsWinner, crowd, travel, commands);
                return new MatchRecord(input, ticks, homeGoals, awayGoals, shootoutHome, shootoutAway, checksum, fingerprint);
            }
            catch (Exception error) when (error is EndOfStreamException || error is ArgumentException || error is FormatException)
            {
                // Abgeschnittene oder widersprüchliche Daten sind ein Datenfehler, kein Programmfehler.
                throw new InvalidDataException("Die Matchaufzeichnung ist beschädigt: " + error.Message, error);
            }
        }

        private static void WriteSide(BinaryWriter writer, MatchSide side)
        {
            writer.Write(side.TeamId);
            writer.Write(checked((byte)side.Formation.Id));
            writer.Write(side.Instructions.Packed);
            writer.Write(side.AiCoach);
            foreach (var role in side.Roles) writer.Write(checked((byte)role.Id));
            writer.Write(checked((byte)side.Squad.Count));
            foreach (var player in side.Squad)
            {
                writer.Write(player.PersonId);
                player.Profile.Write(writer);
            }
        }

        private static MatchSide ReadSide(BinaryReader reader, TacticRules tactics)
        {
            int teamId = reader.ReadInt32(), formation = reader.ReadByte();
            if (formation >= tactics.Formations.Count) throw new InvalidDataException("Unbekannte Formation.");
            var instructions = TeamInstructions.FromPacked(reader.ReadInt32());
            bool aiCoach = Flag(reader);
            var roles = new BallRole[FormationShape.Slots];
            for (int slot = 0; slot < roles.Length; slot++)
            {
                int role = reader.ReadByte();
                if (role >= tactics.BallRoles.Count) throw new InvalidDataException("Unbekannte Rolle.");
                roles[slot] = tactics.BallRoles[role];
            }
            var squad = new MatchSquadPlayer[reader.ReadByte()];
            for (int i = 0; i < squad.Length; i++)
            {
                int personId = reader.ReadInt32();
                squad[i] = new MatchSquadPlayer(personId, PlayerProfile.Read(reader));
            }
            return new MatchSide(teamId, tactics.Formations[formation], roles, instructions, squad, aiCoach, tactics);
        }

        private static bool Flag(BinaryReader reader)
        {
            byte value = reader.ReadByte();
            return value <= 1 ? value == 1 : throw new InvalidDataException("Ungültiger Wahrheitswert.");
        }

        private static byte[] Hex(string text)
        {
            var bytes = new byte[32];
            for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(text.Substring(2 * i, 2), 16);
            return bytes;
        }

        private static string Hex(BinaryReader reader)
        {
            var bytes = reader.ReadBytes(32);
            if (bytes.Length != 32) throw new EndOfStreamException();
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}
