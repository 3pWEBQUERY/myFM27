using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace FootballLegacy.Simulation.Match
{
    // Alle Zahlen der Engine stammen aus Match.txt und Tactics.txt. Unbekannte und fehlende Namen
    // sind Fehler, damit kein Wert unbemerkt aus dem Code stammt.
    public sealed partial class MatchRules
    {
        private readonly Dictionary<string, int[]> tables = new Dictionary<string, int[]>(StringComparer.Ordinal);
        public TacticRules Tactics { get; }
        internal PlayerRules Players { get; }
        // SHA-256 über Match.txt und Tactics.txt ohne Rücksicht auf Zeilenenden. Eine Matchaufzeichnung gilt nur
        // für die Regeldaten, mit denen sie entstand (ME-04, ME-83).
        public string Fingerprint { get; }

        public static MatchRules LoadDirectory(string directory)
        {
            string Read(string file) => File.ReadAllText(Path.Combine(directory, file), new UTF8Encoding(false, true));
            return new MatchRules(Read("Match.txt"), new TacticRules(Read("Tactics.txt")), new PlayerRules(Read("Positions.txt")));
        }

        internal MatchRules(string text, TacticRules tactics, PlayerRules players)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            Tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
            Players = players ?? throw new ArgumentNullException(nameof(players));
            using (var reader = new StringReader(text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.Length == 0 || line[0] == '#') continue;
                    string[] fields = line.Split('|');
                    if (fields.Length < 2 || fields[0].Length == 0)
                        throw new FormatException($"Die Zeile «{line}» benötigt einen Namen und mindestens einen Wert.");
                    var values = new int[fields.Length - 1];
                    for (int i = 0; i < values.Length; i++)
                        if (!int.TryParse(fields[i + 1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out values[i]) ||
                            fields[i + 1] != values[i].ToString(CultureInfo.InvariantCulture))
                            throw new FormatException($"Ungültige Zahl «{fields[i + 1]}» in «{line}».");
                    if (!tables.TryAdd(fields[0], values))
                        throw new FormatException($"Doppelter Wert «{fields[0]}».");
                }
            }
            LoadBall();
            LoadMovement();
            LoadEngine();
            LoadQuick();
            foreach (string name in tables.Keys)
                throw new FormatException($"Unbekannter Wert «{name}».");
            using (var sha = System.Security.Cryptography.SHA256.Create())
                Fingerprint = BitConverter.ToString(sha.ComputeHash(new UTF8Encoding(false).GetBytes(
                    text.Replace("\r", "") + "\0" + tactics.Source.Replace("\r", "")))).Replace("-", "");
        }

        private int[] Take(string name, int count, int minimum, int maximum)
        {
            if (!tables.TryGetValue(name, out var values)) throw new FormatException($"Es fehlt der Wert «{name}».");
            if (values.Length != count) throw new FormatException($"«{name}» benötigt {count} Werte.");
            foreach (int value in values)
                if (value < minimum || value > maximum)
                    throw new FormatException($"«{name}» liegt ausserhalb von {minimum} bis {maximum}.");
            tables.Remove(name);
            return values;
        }

        private int One(string name, int minimum, int maximum) => Take(name, 1, minimum, maximum)[0];
    }
}
