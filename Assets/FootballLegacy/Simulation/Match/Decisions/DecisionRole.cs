using System;
using System.Globalization;
using System.IO;

namespace FootballLegacy.Simulation
{
    internal sealed class DecisionRole
    {
        internal readonly int Depth, Width, Runs, Pass, Carry, Shoot, Cross, Press, Mark;
        internal readonly string Name;

        private DecisionRole(string[] row)
        {
            Name = row[1];
            Depth = Number(row[2], -10000, 10000);
            Width = Number(row[3], 40, 160);
            Runs = Number(row[4], 0, 100);
            Pass = Number(row[5], -100, 100);
            Carry = Number(row[6], -100, 100);
            Shoot = Number(row[7], -100, 100);
            Cross = Number(row[8], -100, 100);
            Press = Number(row[9], 0, 25000);
            Mark = Number(row[10], 0, 25000);
        }

        private static int Number(string value, int min, int max)
        {
            if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n)
                || n < min || n > max)
                throw new FormatException($"Ungültiger Rollenparameter «{value}».");
            return n;
        }

        internal static DecisionRole[] Read(string data)
        {
            using var reader = new StringReader(data);
            var roles = new DecisionRole[16];
            int count = 0;
            while (reader.ReadLine() is string line)
            {
                line = line.Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                string[] row = line.Split('|');
                if (row.Length != 11 || string.IsNullOrWhiteSpace(row[1]))
                    throw new FormatException("Unvollständige Fussballrolle.");
                int id = Number(row[0], 0, roles.Length - 1);
                if (roles[id] != null) throw new FormatException("Doppelte Rollenkennnummer.");
                roles[id] = new DecisionRole(row);
                count++;
            }
            if (count != roles.Length) throw new FormatException("E1 benötigt 16 Fussballrollen.");
            return roles;
        }
    }
}
