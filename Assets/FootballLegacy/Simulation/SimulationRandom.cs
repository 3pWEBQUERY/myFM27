using System;

namespace FootballLegacy.Simulation
{
    // SplitMix64. Der Zustand vor dem nächsten Schritt ist der gesamte Speicherbedarf.
    public sealed class SimulationRandom
    {
        public ulong State { get; private set; }

        public SimulationRandom(ulong state) => State = state;

        public ulong NextUInt64()
        {
            unchecked
            {
                State += 0x9e3779b97f4a7c15UL;
                ulong value = State;
                value = (value ^ (value >> 30)) * 0xbf58476d1ce4e5b9UL;
                value = (value ^ (value >> 27)) * 0x94d049bb133111ebUL;
                return value ^ (value >> 31);
            }
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (minInclusive >= maxExclusive)
                throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            ulong width = (ulong)((long)maxExclusive - minInclusive);
            // Nur ein ganzzahliges Vielfaches der Intervallbreite akzeptieren.
            ulong threshold = unchecked(0UL - width) % width;
            ulong value;
            do value = NextUInt64(); while (value < threshold);
            return (int)(minInclusive + (long)(value % width));
        }
    }
}
