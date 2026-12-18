using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace FootballLegacy.Editor.MatchLab
{
    internal sealed class MatchLabText
    {
        private readonly Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly CultureInfo culture = CultureInfo.GetCultureInfo("de-CH");

        public MatchLabText(string directory)
        {
            foreach (string line in File.ReadLines(Path.Combine(directory, "MatchLab.de.txt")))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#", StringComparison.Ordinal)) continue;
                int split = line.IndexOf('=');
                if (split < 1 || split == line.Length - 1)
                    throw new InvalidDataException($"Ungültige Zeile in MatchLab.de.txt – {line}");
                values.Add(line.Substring(0, split), line.Substring(split + 1));
            }
        }

        public string this[string key] => values[key];

        public string MessageOrDefault(string key, string fallback) =>
            values.TryGetValue(key, out string value) ? value : fallback;

        public string Format(string key, params object[] args) => string.Format(culture, values[key], args);
    }
}
