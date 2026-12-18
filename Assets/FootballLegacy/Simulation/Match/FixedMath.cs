using System;
using System.Numerics;

namespace FootballLegacy.Simulation.Match
{
    // Rechenkern der Match-Engine nach V15. Nur Ganzzahlen, keine Funktionen der Laufzeitbibliothek
    // für Winkel und Wurzeln. Winkel sind 65536 Teile des Vollkreises, null zeigt nach +x.
    internal static class FixedMath
    {
        internal const int One = 1 << 16;
        internal const int FullTurn = 1 << 16;
        internal const int HalfTurn = 1 << 15;
        internal const int QuarterTurn = 1 << 14;
        private const int Steps = 1024;
        private const int Precision = 96;

        // Sinus im ersten Viertelkreis mit 16 Nachkommabits, Arkustangens für 0 bis 1 in 1/256 Winkelteilen.
        private static readonly int[] SineTable = new int[Steps + 1];
        private static readonly int[] ArcTable = new int[Steps + 2];

        static FixedMath()
        {
            // Beide Tabellen entstehen aus Reihen mit ganzen Zahlen und sind auf jedem Gerät gleich.
            var pi = (BigInteger.Parse("314159265358979323846264338327950288419716939937510") << Precision)
                     / BigInteger.Pow(10, 50);
            var half = BigInteger.One << (Precision - 17);
            for (int i = 0; i <= Steps; i++)
            {
                var x = pi * i / (2 * Steps);
                BigInteger sum = x, term = x, square = (x * x) >> Precision;
                for (int n = 1; !term.IsZero; n++)
                {
                    term = -((term * square) >> Precision) / (2 * n * (2 * n + 1));
                    sum += term;
                }
                SineTable[i] = (int)((sum + half) >> (Precision - 16));
            }

            // atan((i+1)/1024) = atan(i/1024) + atan(1024 / (1024² + i(i+1))). Der Zuwachs ist klein,
            // seine Reihe braucht nur wenige Glieder.
            var angle = BigInteger.Zero;
            var scale = BigInteger.One << Precision;
            for (int i = 0; i <= Steps; i++)
            {
                ArcTable[i] = (int)((angle * (FullTurn * 256L) / (2 * pi) * 2 + 1) >> 1);
                var d = scale * Steps / (Steps * Steps + (long)i * (i + 1));
                BigInteger part = d, power = d, square = (d * d) >> Precision;
                for (int n = 1; !power.IsZero; n++)
                {
                    power = -((power * square) >> Precision);
                    part += power / (2 * n + 1);
                }
                angle += part;
            }
            ArcTable[Steps + 1] = ArcTable[Steps];
        }

        // Grösste ganze Zahl, deren Quadrat den Wert nicht übersteigt.
        internal static int Sqrt(long value)
        {
            if (value <= 0)
            {
                if (value == 0) return 0;
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            // Ziffernweise Wurzel ohne Sprünge: Die Maske ist gesetzt, wenn die Ziffer eins ist. Der Start
            // hängt nur von der Grössenklasse ab, das Ergebnis nicht.
            ulong rest = (ulong)value, root = 0;
            ulong bit = rest < 1UL << 32 ? 1UL << 30 : rest < 1UL << 44 ? 1UL << 42 : 1UL << 62;
            while (bit != 0)
            {
                ulong trial = root + bit;
                ulong mask = ~(ulong)((long)(rest - trial) >> 63);
                rest -= trial & mask;
                root = (root >> 1) + (bit & mask);
                bit >>= 2;
            }
            return (int)root;
        }

        internal static int Length(int x, int y) => Sqrt((long)x * x + (long)y * y);

        internal static int Sin(int angle)
        {
            angle &= FullTurn - 1;
            int quarter = angle & (QuarterTurn - 1);
            if ((angle & QuarterTurn) != 0) quarter = QuarterTurn - quarter;
            int index = quarter >> 4, fraction = quarter & 15;
            int value = SineTable[index];
            if (fraction != 0) value += ((SineTable[index + 1] - value) * fraction + 8) >> 4;
            return (angle & HalfTurn) != 0 ? -value : value;
        }

        internal static int Cos(int angle) => Sin(angle + QuarterTurn);

        // Winkel des Vektors von 0 bis 65535. Der Nullvektor ergibt null.
        internal static int Atan2(long y, long x)
        {
            long ax = Math.Abs(x), ay = Math.Abs(y);
            long low = Math.Min(ax, ay), high = Math.Max(ax, ay);
            if (high == 0) return 0;
            while (high >= 1L << 46)
            {
                low >>= 1;
                high >>= 1;
            }
            int ratio = (int)((low << 16) / high);
            int index = ratio >> 6, fraction = ratio & 63;
            int angle = ArcTable[index] + (((ArcTable[index + 1] - ArcTable[index]) * fraction + 32) >> 6);
            if (ay > ax) angle = QuarterTurn * 256 - angle;
            if (x < 0) angle = HalfTurn * 256 - angle;
            if (y < 0) angle = FullTurn * 256 - angle;
            return ((angle + 128) >> 8) & (FullTurn - 1);
        }

        // Kürzeste Drehung von einem Winkel zum anderen, von -32768 bis 32767.
        internal static int Turn(int from, int to) => (short)(to - from);

        // Produkt mit einem Faktor in 16 Nachkommabits, symmetrisch gerundet.
        internal static int Mul(int value, int factor)
        {
            long product = (long)value * factor;
            return (int)(product >= 0 ? (product + 32768) >> 16 : -((-product + 32768) >> 16));
        }

        // value * numerator / denominator ohne Überlauf, zur Null hin gerundet.
        internal static int Ratio(int value, int numerator, int denominator)
            => (int)((long)value * numerator / denominator);
    }
}
