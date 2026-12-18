using System;
using System.Collections.Generic;
using System.IO;

namespace FootballLegacy.Simulation
{
    public sealed class NameGenerator
    {
        private const int AttemptLimit = 128;
        private static readonly string[] Fields =
        {
            "given", "familyRoot", "familyEnd", "placeRoot", "placeEnd",
            "club", "stadium", "cup", "first", "second", "nickname"
        };
        private readonly Dictionary<string, Dictionary<string, string[]>> languages = new(StringComparer.Ordinal);
        private readonly NameBlocklist blocklist;

        public NameGenerator(string nameData, NameBlocklist blocklist)
        {
            this.blocklist = blocklist ?? throw new ArgumentNullException(nameof(blocklist));
            using var reader = new StringReader(nameData);
            Dictionary<string, string[]> entries = null;
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0 || line[0] == '#')
                    continue;
                if (line[0] == '[' && line.EndsWith("]", StringComparison.Ordinal))
                {
                    string code = line.Substring(1, line.Length - 2).Trim();
                    entries = new Dictionary<string, string[]>(StringComparer.Ordinal);
                    if (code.Length == 0 || !languages.TryAdd(code, entries))
                        throw new FormatException($"Leerer oder doppelter Sprachraum «{code}».");
                    continue;
                }

                int separator = line.IndexOf('=');
                if (entries == null || separator <= 0)
                    throw new FormatException("Namensdaten benötigen Sprachraum und Feldname.");
                string field = line.Substring(0, separator);
                string[] choices = line.Substring(separator + 1).Split('|');
                if (Array.IndexOf(Fields, field) < 0 || !entries.TryAdd(field, choices))
                    throw new FormatException($"Unbekanntes oder doppeltes Feld «{field}».");
                bool template = field == "club" || field == "stadium";
                bool fragment = field is "familyRoot" or "familyEnd" or "placeRoot" or "placeEnd";
                foreach (string choice in choices)
                {
                    if (template != choice.Contains("{place}") || choice.Length == 0 ||
                        (fragment && choice.Contains(" ")) ||
                        choice.Trim() != choice || !ValidCharacters(choice.Replace("{place}", "")))
                        throw new FormatException($"Ungültige Namensvorlage «{choice}» im Feld «{field}».");
                }
            }
            if (languages.Count == 0)
                throw new FormatException("Die Namensdaten enthalten keine Sprachräume.");
            foreach (var language in languages)
                foreach (string field in Fields)
                    if (!language.Value.ContainsKey(field))
                        throw new FormatException($"Im Sprachraum «{language.Key}» fehlt «{field}».");

            // Spitznamen sind fertige Namen. Gesperrte entfallen, bevor der erste gezogen wird.
            var nicknames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var language in languages.Values)
            {
                foreach (string choice in language["nickname"])
                    if (!nicknames.Add(NameBlocklist.Fingerprint(choice)))
                        throw new FormatException($"Doppelter Spitzname «{choice}».");
                language["nickname"] = Array.FindAll(language["nickname"], choice => !blocklist.Contains(choice));
            }
        }

        private static bool ValidCharacters(string text)
        {
            foreach (char c in text)
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '’' && c != '\'')
                    return false;
            return true;
        }

        public bool Supports(string language) => language != null && languages.ContainsKey(language);

        public string Person(string language, SimulationRandom rng) => Generate(language, "person", rng);
        public string Place(string language, SimulationRandom rng) => Generate(language, "place", rng);

        internal int NicknameCount(string language) => Entries(language)["nickname"].Length;

        // Zieht ohne Zurücklegen. Der Aufrufer führt je Nation die vergebenen Spitznamen.
        public string Nickname(string language, SimulationRandom rng, ISet<string> taken)
        {
            if (rng == null) throw new ArgumentNullException(nameof(rng));
            if (taken == null) throw new ArgumentNullException(nameof(taken));
            var free = Array.FindAll(Entries(language)["nickname"], choice => !taken.Contains(choice));
            if (free.Length == 0)
                throw new InvalidOperationException($"Alle Spitznamen in «{language}» sind vergeben oder gesperrt.");
            string name = free[rng.NextInt(0, free.Length)];
            taken.Add(name);
            return name;
        }

        public string Club(string language, string place, SimulationRandom rng)
            => Generate(language, "club", rng, place);

        public string Stadium(string language, string place, SimulationRandom rng)
            => Generate(language, "stadium", rng, place);

        public string Competition(string language, bool isCup, int tier, SimulationRandom rng)
        {
            if (isCup ? tier != 0 : tier != 1 && tier != 2)
                throw new ArgumentOutOfRangeException(nameof(tier));
            return Generate(language, isCup ? "cup" : tier == 1 ? "first" : "second", rng);
        }

        private Dictionary<string, string[]> Entries(string language)
            => language != null && languages.TryGetValue(language, out var entries) ? entries
                : throw new ArgumentException($"Unbekannter Sprachraum «{language}».", nameof(language));

        private string Generate(string language, string kind, SimulationRandom rng, string place = null)
        {
            if (rng == null)
                throw new ArgumentNullException(nameof(rng));
            var entries = Entries(language);
            if ((kind == "club" || kind == "stadium") && string.IsNullOrWhiteSpace(place))
                throw new ArgumentException("Ortsname fehlt.", nameof(place));

            string Pick(string field)
            {
                string[] choices = entries[field];
                return choices[rng.NextInt(0, choices.Length)];
            }

            // Immer die vollständige Kombination prüfen, auch nach dem Einsetzen des Ortsnamens.
            for (int attempt = 0; attempt < AttemptLimit; attempt++)
            {
                string name;
                if (kind is "person" or "place")
                {
                    bool person = kind == "person";
                    string root = Pick(person ? "familyRoot" : "placeRoot");
                    string ending = Pick(person ? "familyEnd" : "placeEnd");
                    if (root.EndsWith(ending, StringComparison.OrdinalIgnoreCase) ||
                        ending.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        continue;
                    name = person ? Pick("given") + " " + root + ending : root + ending;
                }
                else
                {
                    name = kind is "club" or "stadium" ? Pick(kind).Replace("{place}", place) : Pick(kind);
                }
                if (!blocklist.Contains(name))
                    return name;
            }
            throw new InvalidOperationException($"Nach {AttemptLimit} Versuchen ist kein Name für «{kind}» in «{language}» zulässig.");
        }
    }
}
