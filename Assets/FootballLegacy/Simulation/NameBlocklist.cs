using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FootballLegacy.Simulation
{
    public sealed class NameBlocklist
    {
        private const string HexDigits = "0123456789ABCDEF";
        // Ein Rechenwerk je Thread. Seine Erzeugung kostet mehr als die Prüfsumme eines Namens.
        [ThreadStatic] private static SHA256 hasher;
        private readonly HashSet<string> blocked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public NameBlocklist(string sha256Lines)
        {
            using var reader = new StringReader(sha256Lines);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0) continue;
                if (line.Length != 64) throw new FormatException("Invalid SHA-256 length.");
                foreach (char c in line)
                    if (!Uri.IsHexDigit(c)) throw new FormatException("Invalid SHA-256 character.");
                blocked.Add(line);
            }
            if (blocked.Count == 0) throw new FormatException("Empty name blocklist.");
        }

        public int Count => blocked.Count;

        public static string Fingerprint(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            var normalized = new StringBuilder(name.Length);
            foreach (char c in name.Normalize(NormalizationForm.FormD))
            {
                if (c == '\u00df' || c == '\u1e9e') normalized.Append("SS");
                else if (char.IsLetterOrDigit(c)) normalized.Append(char.ToUpperInvariant(c));
            }
            if (normalized.Length == 0) throw new ArgumentException(nameof(name));
            var digest = (hasher ??= SHA256.Create()).ComputeHash(Encoding.UTF8.GetBytes(normalized.ToString()));
            var hex = new char[digest.Length * 2];
            for (int i = 0; i < digest.Length; i++)
            {
                hex[2 * i] = HexDigits[digest[i] >> 4];
                hex[2 * i + 1] = HexDigits[digest[i] & 15];
            }
            return new string(hex);
        }

        public bool Contains(string name) => blocked.Contains(Fingerprint(name));
    }
}
