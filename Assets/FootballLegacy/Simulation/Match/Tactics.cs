using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    // Die zehn Teamanweisungen nach V4. Die Reihenfolge ist Teil der Matchaufzeichnung.
    public enum Instruction : byte
    {
        Mentality, Tempo, PassLength, Width, BuildUp, TimeWasting,
        PressHeight, PressIntensity, DefensiveLine, TackleHardness
    }

    // Der Standardwert ist «ausgewogen»: überall die mittlere Stufe, Zeitspiel aus.
    public readonly struct TeamInstructions : IEquatable<TeamInstructions>
    {
        public const int Count = 10;
        private const int BalancedBits = 2 | 1 << 3 | 1 << 6 | 1 << 9 | 1 << 12 | 1 << 18 | 1 << 21 | 1 << 24 | 1 << 27;
        private readonly int delta;

        private TeamInstructions(int bits) => delta = bits ^ BalancedBits;

        public static TeamInstructions Balanced => default;

        public static int Levels(Instruction instruction)
        {
            if ((int)instruction >= Count) throw new ArgumentOutOfRangeException(nameof(instruction));
            return instruction == Instruction.Mentality ? 5 : instruction == Instruction.TimeWasting ? 2 : 3;
        }

        public int this[Instruction instruction]
        {
            get
            {
                if ((int)instruction >= Count) throw new ArgumentOutOfRangeException(nameof(instruction));
                return ((delta ^ BalancedBits) >> (3 * (int)instruction)) & 7;
            }
        }

        public TeamInstructions With(Instruction instruction, int level)
        {
            if (level < 0 || level >= Levels(instruction)) throw new ArgumentOutOfRangeException(nameof(level));
            int shift = 3 * (int)instruction;
            return new TeamInstructions(((delta ^ BalancedBits) & ~(7 << shift)) | level << shift);
        }

        internal int Packed => delta ^ BalancedBits;

        internal static TeamInstructions FromPacked(int bits)
        {
            if (bits < 0 || bits >> (3 * Count) != 0) throw new FormatException("Ungültige Teamanweisungen.");
            for (int i = 0; i < Count; i++)
                if (((bits >> (3 * i)) & 7) >= Levels((Instruction)i))
                    throw new FormatException("Ungültige Teamanweisungen.");
            return new TeamInstructions(bits);
        }

        public bool Equals(TeamInstructions other) => delta == other.delta;
        public override bool Equals(object obj) => obj is TeamInstructions other && Equals(other);
        public override int GetHashCode() => delta;
    }

    // Formation mit elf Plätzen. Platz null ist der Torhüter.
    public sealed class FormationShape
    {
        public const int Slots = 11;
        public int Id { get; }
        public string Name { get; }
        public IReadOnlyList<Position> Positions { get; }
        private readonly int[] depth, side;

        internal FormationShape(int id, string name, Position[] positions, int[] depth, int[] side)
        {
            (Id, Name, this.depth, this.side) = (id, name, depth, side);
            Positions = Array.AsReadOnly(positions);
        }

        // Tiefe von 0 bis 100 vom eigenen zum gegnerischen Tor, Seite von -100 bis 100.
        public int Depth(int slot) => depth[slot];
        public int Side(int slot) => side[slot];
    }

    // Rolle mit Ball nach V1. Alle Werte stammen aus den Taktikdaten.
    public sealed class BallRole
    {
        public int Id { get; }
        public string Name { get; }
        private readonly bool[] allowed;
        internal readonly int Advance, RunBehind, ComeShort, Overlap, CutInside, Box, Risk, Dribble, Shoot, Cross, Cover;

        internal BallRole(int id, string name, bool[] allowed, int[] values)
        {
            (Id, Name, this.allowed) = (id, name, allowed);
            (Advance, RunBehind, ComeShort, Overlap, CutInside, Box) =
                (values[0], values[1], values[2], values[3], values[4], values[5]);
            (Risk, Dribble, Shoot, Cross, Cover) = (values[6], values[7], values[8], values[9], values[10]);
        }

        public bool Allows(Position position) => allowed[(int)position];
    }

    // Rolle gegen den Ball nach V1. Sie folgt in E1 aus der Linie der Position.
    public sealed class GuardRole
    {
        public int Id { get; }
        public string Name { get; }
        private readonly bool[] allowed;
        internal readonly int Press, TrackBack, Tightness;

        internal GuardRole(int id, string name, bool[] allowed, int press, int trackBack, int tightness)
        {
            (Id, Name, this.allowed) = (id, name, allowed);
            (Press, TrackBack, Tightness) = (press, trackBack, tightness);
        }

        public bool Allows(Position position) => allowed[(int)position];
    }

    // Handschrift eines KI-Trainers nach V10.
    internal sealed class CoachStyle
    {
        internal readonly FormationShape First, Second;
        internal readonly TeamInstructions Instructions;

        internal CoachStyle(FormationShape first, FormationShape second, TeamInstructions instructions) =>
            (First, Second, Instructions) = (first, second, instructions);
    }
}
