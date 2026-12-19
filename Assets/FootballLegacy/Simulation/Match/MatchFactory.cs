using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace FootballLegacy.Simulation
{
    internal readonly struct Slot
    {
        internal readonly int X, Y, Role, DefRole;
        internal readonly Position Position;
        internal Slot(string spec)
        {
            var fields = spec.Split(':');
            if (fields.Length != 5 || !Enum.IsDefined(typeof(Position), fields[4]))
                throw new FormatException("Ungültige Formation.");
            int Value(int index) => int.Parse(fields[index], NumberStyles.None, CultureInfo.InvariantCulture);
            X = checked(Value(0) * 1000); Y = checked(Value(1) * 1000);
            Role = Value(2); DefRole = Value(3);
            Position = (Position)Enum.Parse(typeof(Position), fields[4]);
            if (X > 105000 || Y > 68000 || Role > 8 || DefRole < 9 || DefRole > 15 ||
                (Position == Position.Goalkeeper) != (Role == 0) || (Role == 0) != (DefRole == 9))
                throw new FormatException("Ungültige Rolle oder Feldposition.");
        }
    }

    public sealed class MatchFactory
    {
        internal readonly World World;
        public int ClubCount => World.Clubs.Count;
        internal readonly Slot[][] Formations;
        internal readonly int HalfTicks, ExtraTicks, MaxChanges, MaxWindows;
        internal readonly string RoleText;
        private readonly int[][] rosters;

        public static MatchFactory LoadDirectory(string directory)
        {
            var world = new WorldGenerator(WorldRules.LoadDirectory(directory)).Generate(WorldStart.Standard);
            return FromWorld(world, directory);
        }

        public static MatchFactory FromWorld(World world, string directory) =>
            new MatchFactory(world, File.ReadAllLines(Path.Combine(directory, "MatchRules.txt")),
                File.ReadAllText(Path.Combine(directory, "MatchRoles.txt")));

        internal MatchFactory(World world, string[] rows, string roles)
        {
            World = world ?? throw new ArgumentNullException(nameof(world));
            var data = rows.Where(r => r.Length > 0 && r[0] != '#').Select(r => r.Split('|')).ToArray();
            if (data.Length != 4 || data[0].Length != 5 || data[0][0] != "rules") throw new FormatException("Fehlende Spielregeln.");
            int Rule(int n, int min, int max)
            {
                int value = int.Parse(data[0][n], NumberStyles.None, CultureInfo.InvariantCulture);
                if (value < min || value > max) throw new FormatException("Ungültige Spielregel.");
                return value;
            }
            HalfTicks = Rule(1, 1, 60) * 1200;
            ExtraTicks = Rule(2, 1, 30) * 1200;
            MaxChanges = Rule(3, 1, 14);
            MaxWindows = Rule(4, 1, MaxChanges);
            RoleText = roles;
            Formations = data.Skip(1).Select(row => row.Skip(1).Select(text => new Slot(text)).ToArray()).ToArray();
            if (Formations.Any(f => f.Length != 11 || f[0].Position != Position.Goalkeeper ||
                f.Count(s => s.Position == Position.Goalkeeper) != 1 || f.Select(s => (s.X, s.Y)).Distinct().Count() != 11))
                throw new FormatException("Unvollständige Startformation.");
            rosters = world.Teams.Where(t => !t.Reserve).OrderBy(t => t.ClubId).Select(t => t.PlayerIds.ToArray()).ToArray();
        }

        internal int[] Lineup(int clubId, int formation)
        {
            if (clubId < 1 || clubId > rosters.Length || (uint)formation >= Formations.Length)
                throw new ArgumentException("Unbekannter Verein oder Formation.");
            var remaining = new List<int>(rosters[clubId - 1]);
            var ids = new List<int>();
            foreach (var slot in Formations[formation])
            {
                int id = remaining.Where(i => World.Person(i).Profile.PrimaryPosition == slot.Position)
                    .OrderByDescending(i => World.Person(i).Profile.Ability).First();
                ids.Add(id);
                remaining.Remove(id);
            }
            ids.AddRange(remaining);
            return ids.ToArray();
        }

        public int Strength(int clubId, int formation = 0) => Lineup(clubId, formation).Take(11)
            .Sum(id => World.Person(id).Profile.Ability) / 11;

        public MatchEngine Create(ulong seed, int homeId = 1, int awayId = 2, bool knockout = false)
            => Create(new MatchSetup(seed, homeId, awayId) { Knockout = knockout });

        public MatchEngine Create(MatchSetup setup)
        {
            if (setup == null) throw new ArgumentNullException(nameof(setup));
            if (setup.HomeId < 1 || setup.HomeId > ClubCount || setup.AwayId < 1 || setup.AwayId > ClubCount)
                throw new ArgumentException("Unbekannter Verein.");
            if (setup.HomeId == setup.AwayId) throw new ArgumentException("Selbstpaarung.");
            return new MatchEngine(this, setup.Copy());
        }
    }

    public sealed class MatchSetup
    {
        public ulong Seed { get; }
        public int HomeId { get; }
        public int AwayId { get; }
        public bool Knockout { get; set; }
        public bool Neutral { get; set; }
        public bool Rain { get; set; }
        public PitchSurface Surface { get; set; }
        public bool HomeCoach { get; set; } = true;
        public bool AwayCoach { get; set; } = true;
        public TeamPlan Home { get; set; } = new TeamPlan();
        public TeamPlan Away { get; set; } = new TeamPlan();
        public TacticalHistory HomeHistory { get; set; } = TacticalHistory.Empty;
        public TacticalHistory AwayHistory { get; set; } = TacticalHistory.Empty;
        public MatchSetup(ulong seed, int homeId = 1, int awayId = 2) => (Seed, HomeId, AwayId) = (seed, homeId, awayId);
        internal MatchSetup Copy()
        {
            if (Surface > PitchSurface.Poor || Home == null || Away == null) throw new ArgumentException(nameof(MatchSetup));
            if (HomeHistory == null || AwayHistory == null) throw new ArgumentException(nameof(MatchSetup));
            HomeHistory.CheckClub(HomeId);
            AwayHistory.CheckClub(AwayId);
            var copy = (MatchSetup)MemberwiseClone();
            copy.Home = Home.Copy(); copy.Away = Away.Copy();
            return copy;
        }
    }
}
