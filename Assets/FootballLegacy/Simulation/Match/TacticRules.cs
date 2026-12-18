using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace FootballLegacy.Simulation.Match
{
    // Liest Formationen, Rollen und die Handschrift der KI-Trainer aus Tactics.txt und prüft sie vollständig.
    public sealed class TacticRules
    {
        private const int PositionCount = (int)Position.Striker + 1;
        private readonly List<FormationShape> formations = new List<FormationShape>();
        private readonly List<BallRole> ballRoles = new List<BallRole>();
        private readonly List<GuardRole> guardRoles = new List<GuardRole>();
        private readonly BallRole[] defaults = new BallRole[PositionCount];
        private readonly GuardRole[] guards = new GuardRole[PositionCount];
        private readonly CoachStyle[] styles = new CoachStyle[(int)Philosophy.Defence + 1];
        private readonly Dictionary<string, int> coach = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly int[] suitability = new int[4];

        public IReadOnlyList<FormationShape> Formations { get; }
        public IReadOnlyList<BallRole> BallRoles { get; }
        public IReadOnlyList<GuardRole> GuardRoles { get; }
        internal int TiredFromMinute { get; }
        internal int TiredBelowPermille { get; }
        internal int ChaseFromMinute { get; }
        internal int ChaseHarderFromMinute { get; }
        internal int ProtectFromMinute { get; }
        public int Substitutes { get; }
        public int Substitutions { get; }
        public int Windows { get; }
        public int ExtraTimeSubstitutions { get; }
        public int ExtraTimeWindows { get; }
        // Der gelesene Text. Er geht in den Fingerabdruck der Regeldaten ein.
        internal string Source { get; }

        public TacticRules(string text)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            Source = text;
            Formations = formations.AsReadOnly();
            BallRoles = ballRoles.AsReadOnly();
            GuardRoles = guardRoles.AsReadOnly();
            var philosophies = new List<string[]>();
            var defaultRows = new List<string[]>();
            bool hasSuitability = false;
            using var reader = new StringReader(text);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                string[] fields = line.Split('|');
                switch (fields[0])
                {
                    case "formation": AddFormation(fields, line); break;
                    case "with": AddBallRole(fields, line); break;
                    case "against": AddGuardRole(fields, line); break;
                    case "default": defaultRows.Add(Need(fields, 3, line)); break;
                    case "philosophy": philosophies.Add(Need(fields, 5, line)); break;
                    case "coach":
                        Need(fields, 3, line);
                        if (!coach.TryAdd(fields[1], Number(fields[2], 0, 1000, line)))
                            throw new FormatException($"Doppelter Trainerwert «{fields[1]}».");
                        break;
                    case "suitability":
                        Need(fields, 5, line);
                        if (hasSuitability) throw new FormatException("Doppelte Zeile «suitability».");
                        hasSuitability = true;
                        for (int i = 0; i < 4; i++)
                        {
                            suitability[i] = Number(fields[i + 1], 500, 1000, line);
                            if (i > 0 && suitability[i] < suitability[i - 1])
                                throw new FormatException("Die Eignung muss mit der Stufe steigen.");
                        }
                        break;
                    default: throw new FormatException($"Unbekannte Taktikzeile «{line}».");
                }
            }

            if (formations.Count == 0) throw new FormatException("Es fehlt eine Formation.");
            if (!hasSuitability) throw new FormatException("Es fehlt die Zeile «suitability».");
            var covered = new bool[PositionCount];
            foreach (var formation in formations)
                foreach (var position in formation.Positions)
                    covered[(int)position] = true;
            for (int p = 0; p < PositionCount; p++)
            {
                var position = (Position)p;
                if (!covered[p]) throw new FormatException($"Keine Formation nutzt die Position «{position}».");
                if (!ballRoles.Exists(role => role.Allows(position)))
                    throw new FormatException($"Keine Rolle mit Ball für «{position}».");
                var matching = guardRoles.FindAll(role => role.Allows(position));
                if (matching.Count != 1)
                    throw new FormatException($"Genau eine Rolle gegen den Ball je Position, «{position}» hat {matching.Count}.");
                guards[p] = matching[0];
            }
            foreach (var row in defaultRows)
            {
                var position = Name<Position>(row[1]);
                var role = BallRole(row[2]);
                if (!role.Allows(position)) throw new FormatException($"Die Rolle «{role.Name}» passt nicht zu «{position}».");
                if (defaults[(int)position] != null) throw new FormatException($"Doppelte Standardrolle für «{position}».");
                defaults[(int)position] = role;
            }
            for (int p = 0; p < PositionCount; p++)
                if (defaults[p] == null) throw new FormatException($"Keine Standardrolle für «{(Position)p}».");
            foreach (var row in philosophies)
            {
                var philosophy = Name<Philosophy>(row[1]);
                if (styles[(int)philosophy] != null) throw new FormatException($"Doppelte Philosophie «{philosophy}».");
                var first = Formation(row[2]);
                var second = Formation(row[3]);
                if (first == second) throw new FormatException($"«{philosophy}» braucht zwei verschiedene Formationen.");
                var instructions = TeamInstructions.Balanced;
                var seen = new HashSet<Instruction>();
                if (row[4].Length > 0)
                    foreach (string part in row[4].Split(','))
                    {
                        string[] pair = part.Split('=');
                        if (pair.Length != 2) throw new FormatException($"Ungültige Abweichung «{part}».");
                        var instruction = Name<Instruction>(pair[0]);
                        if (!seen.Add(instruction)) throw new FormatException($"Doppelte Anweisung «{instruction}».");
                        int level = Number(pair[1], 0, TeamInstructions.Levels(instruction) - 1, part);
                        instructions = instructions.With(instruction, level);
                    }
                styles[(int)philosophy] = new CoachStyle(first, second, instructions);
            }
            for (int i = 0; i < styles.Length; i++)
                if (styles[i] == null) throw new FormatException($"Es fehlt die Philosophie «{(Philosophy)i}».");

            TiredFromMinute = Coach("TiredFromMinute", 1, 90);
            TiredBelowPermille = Coach("TiredBelowPermille", 0, 1000);
            ChaseFromMinute = Coach("ChaseFromMinute", 1, 90);
            ChaseHarderFromMinute = Coach("ChaseHarderFromMinute", ChaseFromMinute, 90);
            ProtectFromMinute = Coach("ProtectFromMinute", 1, 90);
            Substitutes = Coach("Substitutes", 0, 12);
            Substitutions = Coach("Substitutions", 0, Math.Max(0, Substitutes));
            Windows = Coach("Windows", Substitutions == 0 ? 0 : 1, 5);
            ExtraTimeSubstitutions = Coach("ExtraTimeSubstitutions", 0, 3);
            ExtraTimeWindows = Coach("ExtraTimeWindows", 0, 3);
            if (coach.Count != 0)
                foreach (string name in coach.Keys)
                    throw new FormatException($"Unbekannter Trainerwert «{name}».");
        }

        public static TacticRules LoadDirectory(string directory) =>
            new TacticRules(File.ReadAllText(Path.Combine(directory, "Tactics.txt"), new System.Text.UTF8Encoding(false, true)));

        public FormationShape Formation(string name) =>
            formations.Find(f => f.Name == name) ?? throw new FormatException($"Unbekannte Formation «{name}».");

        public BallRole BallRole(string name) =>
            ballRoles.Find(r => r.Name == name) ?? throw new FormatException($"Unbekannte Rolle «{name}».");

        public BallRole DefaultRole(Position position) => defaults[Index(position)];
        public GuardRole GuardRole(Position position) => guards[Index(position)];
        internal CoachStyle Style(Philosophy philosophy) => styles[(int)philosophy];
        internal int Suitability(PositionSuitability level) => suitability[(int)level];

        private static int Index(Position position) =>
            position <= Position.Striker ? (int)position : throw new ArgumentOutOfRangeException(nameof(position));

        private int Coach(string name, int minimum, int maximum)
        {
            if (!coach.TryGetValue(name, out int value)) throw new FormatException($"Es fehlt der Trainerwert «{name}».");
            if (value < minimum || value > maximum) throw new FormatException($"Der Trainerwert «{name}» liegt ausserhalb von {minimum} bis {maximum}.");
            coach.Remove(name);
            return value;
        }

        private void AddFormation(string[] fields, string line)
        {
            Need(fields, 2 + FormationShape.Slots - 1, line);
            if (fields[1].Length == 0 || formations.Exists(f => f.Name == fields[1]))
                throw new FormatException($"Fehlender oder doppelter Formationsname in «{line}».");
            var positions = new Position[FormationShape.Slots];
            var depth = new int[FormationShape.Slots];
            var side = new int[FormationShape.Slots];
            positions[0] = Position.Goalkeeper;
            depth[0] = 5;
            for (int slot = 1; slot < FormationShape.Slots; slot++)
            {
                string[] parts = fields[slot + 1].Split(':');
                if (parts.Length != 3) throw new FormatException($"Ungültiger Platz «{fields[slot + 1]}».");
                positions[slot] = Name<Position>(parts[0]);
                if (positions[slot] == Position.Goalkeeper) throw new FormatException("Der Torhüter steht nur auf Platz null.");
                depth[slot] = Number(parts[1], 8, 92, line);
                side[slot] = Number(parts[2], -100, 100, line);
                for (int other = 1; other < slot; other++)
                    if (depth[other] == depth[slot] && side[other] == side[slot])
                        throw new FormatException($"Zwei Plätze liegen in «{fields[1]}» am selben Ort.");
            }
            formations.Add(new FormationShape(formations.Count, fields[1], positions, depth, side));
        }

        private void AddBallRole(string[] fields, string line)
        {
            Need(fields, 15, line);
            if (Number(fields[1], 0, 255, line) != ballRoles.Count)
                throw new FormatException($"Die Rollennummern mit Ball müssen lückenlos ab null steigen: «{line}».");
            if (fields[2].Length == 0 || ballRoles.Exists(r => r.Name == fields[2]))
                throw new FormatException($"Fehlender oder doppelter Rollenname in «{line}».");
            var values = new int[11];
            for (int i = 0; i < values.Length; i++)
                values[i] = i == 6 ? Number(fields[i + 4], -50, 50, line) : Number(fields[i + 4], 0, 100, line);
            ballRoles.Add(new BallRole(ballRoles.Count, fields[2], Allowed(fields[3]), values));
        }

        private void AddGuardRole(string[] fields, string line)
        {
            Need(fields, 7, line);
            if (Number(fields[1], 0, 255, line) != guardRoles.Count)
                throw new FormatException($"Die Rollennummern gegen den Ball müssen lückenlos ab null steigen: «{line}».");
            if (fields[2].Length == 0 || guardRoles.Exists(r => r.Name == fields[2]))
                throw new FormatException($"Fehlender oder doppelter Rollenname in «{line}».");
            guardRoles.Add(new GuardRole(guardRoles.Count, fields[2], Allowed(fields[3]),
                Number(fields[4], 0, 100, line), Number(fields[5], 0, 100, line), Number(fields[6], 0, 100, line)));
        }

        private static bool[] Allowed(string list)
        {
            var allowed = new bool[PositionCount];
            foreach (string name in list.Split(','))
            {
                int index = (int)Name<Position>(name);
                if (allowed[index]) throw new FormatException($"Doppelte Position «{name}» in einer Rolle.");
                allowed[index] = true;
            }
            return allowed;
        }

        private static string[] Need(string[] fields, int count, string line) =>
            fields.Length == count ? fields : throw new FormatException($"Die Zeile «{line}» benötigt {count} Felder.");

        private static int Number(string text, int minimum, int maximum, string context)
        {
            if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) ||
                value < minimum || value > maximum || text != value.ToString(CultureInfo.InvariantCulture))
                throw new FormatException($"Ungültige Zahl «{text}» in «{context}», erlaubt sind {minimum} bis {maximum}.");
            return value;
        }

        private static T Name<T>(string name) where T : struct, Enum
        {
            if (!Enum.TryParse(name, out T value) || Enum.GetName(typeof(T), value) != name)
                throw new FormatException($"Unbekannter Name «{name}».");
            return value;
        }
    }
}
