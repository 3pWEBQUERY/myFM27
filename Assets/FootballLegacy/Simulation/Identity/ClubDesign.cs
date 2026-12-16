using System;
using System.IO;

namespace FootballLegacy.Simulation
{
    /// <summary>2D-Vereinsfarben, Wappen und Trikots. Farbwerte sind 0xRRGGBBAA.</summary>
    public sealed class ClubDesign
    {
        // Die beiden Paletten ergeben in jeder Kombination mindestens 5:1 Kontrast.
        private static readonly uint[] Dark =
        {
            0x11294BFF, 0x511D63FF, 0x8D113DFF, 0x073F39FF,
            0x1E3784FF, 0x812214FF, 0x213524FF, 0x292734FF
        };
        private static readonly uint[] Light =
        {
            0xF8FAF4FF, 0xF4C84CFF, 0x89DEF1FF, 0x9AE8B6FF,
            0xFEB8CAFF, 0xEBB4FCFF, 0xF6B772FF, 0xC7E890FF
        };

        // Die Nummern sind Teil des Spielstandformats.
        private enum Shape : byte { Shield, Round, Hexagon }
        private enum Pattern : byte { Sash, Stripes, Hoops, Chevron, CentreBand }
        private enum Collar : byte { Round, V }

        public uint PrimaryColor { get; }
        public uint SecondaryColor { get; }
        private readonly Shape shape;
        private readonly Pattern crestPattern;
        private readonly Pattern shirtPattern;
        private readonly Collar collar;

        private ClubDesign(uint primary, uint secondary, Shape shape,
            Pattern crestPattern, Pattern shirtPattern, Collar collar)
        {
            PrimaryColor = primary;
            SecondaryColor = secondary;
            this.shape = shape;
            this.crestPattern = crestPattern;
            this.shirtPattern = shirtPattern;
            this.collar = collar;
        }

        public static ClubDesign Generate(SimulationRandom rng)
        {
            if (rng == null) throw new ArgumentNullException(nameof(rng));
            uint primary = Dark[rng.NextInt(0, Dark.Length)];
            uint secondary = Light[rng.NextInt(0, Light.Length)];
            if (rng.NextInt(0, 2) == 1) (primary, secondary) = (secondary, primary);
            return new ClubDesign(primary, secondary, (Shape)rng.NextInt(0, 3),
                (Pattern)rng.NextInt(0, 5), (Pattern)rng.NextInt(0, 5), (Collar)rng.NextInt(0, 2));
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write(PrimaryColor);
            writer.Write(SecondaryColor);
            writer.Write((byte)shape);
            writer.Write((byte)crestPattern);
            writer.Write((byte)shirtPattern);
            writer.Write((byte)collar);
        }

        internal static ClubDesign Read(BinaryReader reader)
        {
            uint primary = reader.ReadUInt32();
            uint secondary = reader.ReadUInt32();
            var shape = (Shape)reader.ReadByte();
            var crest = (Pattern)reader.ReadByte();
            var shirt = (Pattern)reader.ReadByte();
            var collar = (Collar)reader.ReadByte();
            bool validPair = (Array.IndexOf(Dark, primary) >= 0 && Array.IndexOf(Light, secondary) >= 0)
                          || (Array.IndexOf(Light, primary) >= 0 && Array.IndexOf(Dark, secondary) >= 0);
            if (!validPair || shape > Shape.Hexagon || crest > Pattern.CentreBand ||
                shirt > Pattern.CentreBand || collar > Collar.V)
                throw new InvalidDataException("Ungültige Vereinsfarben, Wappenform oder Trikotdaten.");
            return new ClubDesign(primary, secondary, shape, crest, shirt, collar);
        }

        /// <summary>Quadratisches Wappen, zeilenweise ab links oben, Hintergrund transparent.</summary>
        public uint[] RenderCrest(int size) => Render(size, CrestPixel, false);

        /// <summary>Quadratisches Trikotbild im selben Format. Auswärts sind die Farben vertauscht.</summary>
        public uint[] RenderShirt(int size, bool away = false) => Render(size, ShirtPixel, away);

        private enum Ink { Transparent, Base, Accent }

        private uint[] Render(int size, Func<int, int, Ink> sample, bool away)
        {
            if (size < 16 || size > 1024) throw new ArgumentOutOfRangeException(nameof(size));
            uint baseColor = away ? SecondaryColor : PrimaryColor;
            uint accent = away ? PrimaryColor : SecondaryColor;
            var pixels = new uint[size * size];
            // Pixelmitten in einem ganzzahligen Raster um den Ursprung, unabhängig von der Auflösung.
            for (int row = 0; row < size; row++)
            {
                int y = (2 * row + 1 - size) * 128 / size;
                for (int column = 0; column < size; column++)
                {
                    int x = (2 * column + 1 - size) * 128 / size;
                    var ink = sample(x, y);
                    if (ink != Ink.Transparent)
                        pixels[row * size + column] = ink == Ink.Base ? baseColor : accent;
                }
            }
            return pixels;
        }

        private bool InsideCrest(int x, int y, int inset) => shape switch
        {
            Shape.Round => x * x + y * y <= (116 - inset) * (116 - inset),
            Shape.Hexagon => Math.Abs(x) <= 104 - inset && Math.Abs(x) + 2 * Math.Abs(y) <= 238 - 2 * inset,
            _ => Math.Abs(x) <= 102 - inset && y >= -108 + inset &&
                 (y <= 12 || x * x + (y - 12) * (y - 12) <= (102 - inset) * (102 - inset))
        };

        private Ink CrestPixel(int x, int y)
        {
            if (!InsideCrest(x, y, 0)) return Ink.Transparent;
            if (!InsideCrest(x, y, 8)) return Ink.Base;
            if (!InsideCrest(x, y, 16)) return Ink.Accent;
            if (!InsideCrest(x, y, 24)) return Ink.Base;
            // Eine kleine, eingefasste Raute als gemeinsames Motiv.
            int diamond = Math.Abs(x) + Math.Abs(y);
            if (diamond <= 43) return diamond <= 25 ? Ink.Accent : Ink.Base;
            return PatternPixel(crestPattern, x, y);
        }

        private Ink ShirtPixel(int x, int y)
        {
            int dx = Math.Abs(x);
            int shoulder = -106 + Math.Max(0, dx - 36) / 2;
            if (y < shoulder || y > 112) return Ink.Transparent;
            if (dx > 73)
            {
                // Ärmel mit schrägem Bündchen.
                int cuff = 8 - (dx - 73) / 2;
                if (y > cuff || y < 2 * (dx - 96) - 76) return Ink.Transparent;
                return y >= cuff - 14 ? Ink.Accent : Ink.Base;
            }
            // Beim V-Kragen die Distanz zur Spitze, beim Rundkragen den Radius prüfen.
            int depth = y + 106;
            bool vNeck = collar == Collar.V;
            int distance = vNeck ? dx + depth : x * x + depth * depth;
            if (distance < (vNeck ? 36 : 32 * 32)) return Ink.Transparent;
            if (distance <= (vNeck ? 49 : 42 * 42) || y >= 102) return Ink.Accent;
            return PatternPixel(shirtPattern, x, y);
        }

        private static Ink PatternPixel(Pattern pattern, int x, int y)
        {
            bool accent = pattern switch
            {
                Pattern.Sash => Math.Abs(x + y) <= 24,
                Pattern.Stripes => Math.Abs(Math.Abs(x) - 37) <= 12,
                Pattern.Hoops => Math.Abs(Math.Abs(y) - 40) <= 13,
                Pattern.Chevron => Math.Abs(y + Math.Abs(x) - 8) <= 14,
                _ => Math.Abs(x) <= 22
            };
            return accent ? Ink.Accent : Ink.Base;
        }
    }
}
