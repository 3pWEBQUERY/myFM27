using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace FootballLegacy.Simulation
{
    internal sealed class PlayerRules
    {
        private readonly Dictionary<Position, StartingPosition> profiles = new();

        internal PlayerRules(string text)
        {
            using var reader = new StringReader(text);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                string[] fields = line.Split('|');
                if (fields.Length != 8)
                    throw new FormatException($"Die Positionszeile «{line}» benötigt acht Felder.");

                var main = ParseName<Position>(fields[0]);
                var alternative = ParseName<Position>(fields[3]);
                var secondary = ParseName<Position>(fields[4]);
                if (main == Position.Goalkeeper
                    ? alternative != main || secondary != main
                    : alternative == main || secondary == main || alternative == secondary ||
                      alternative == Position.Goalkeeper || secondary == Position.Goalkeeper)
                    throw new FormatException($"Unzulässige Nebenpositionen für «{main}».");

                // Streuung der Grösse und des abgeleiteten Gewichts berücksichtigen.
                if (!int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int height) ||
                    height < 166 || height > 210 ||
                    !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int leftFoot) ||
                    leftFoot < 0 || leftFoot > 100)
                    throw new FormatException($"Ungültige Grösse oder Fussverteilung für «{main}».");

                var first = ParseName<PlayerAttribute>(fields[5]);
                var second = ParseName<PlayerAttribute>(fields[6]);
                var third = ParseName<PlayerAttribute>(fields[7]);
                if (first == second || first == third || second == third ||
                    !PlayerProfile.HasAttribute(main, first) || !PlayerProfile.HasAttribute(main, second) ||
                    !PlayerProfile.HasAttribute(main, third))
                    throw new FormatException($"Unzulässige Attributschwerpunkte für «{main}».");

                var style = new StartingPosition(height, leftFoot, alternative, secondary, first, second, third);
                if (!profiles.TryAdd(main, style))
                    throw new FormatException($"Doppelte Position «{main}».");
            }
            foreach (Position position in Enum.GetValues(typeof(Position)))
                if (!profiles.ContainsKey(position))
                    throw new FormatException($"Fehlende Position «{position}».");
        }

        internal StartingPosition For(Position position) => profiles[position];

        private static T ParseName<T>(string name) where T : struct, Enum
        {
            if (!Enum.TryParse(name, out T value) || Enum.GetName(typeof(T), value) != name)
                throw new FormatException($"Unbekannte Position oder unbekanntes Attribut «{name}».");
            return value;
        }
    }
}
