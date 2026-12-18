using System;
using System.IO;

namespace FootballLegacy.Simulation
{
    public sealed class PlayerProfile
    {
        // Ein zusammenhängender Speicher je Profil, keine separaten Listen pro Spieler.
        private const int Primary = 0, Current = 1, Ceiling = 2, Side = 3, WeakFoot = 4;
        private const int Height = 5, Weight = 6, Leap = 7;
        private const int Fitness = 8, Sharpness = 9, Fatigue = 10, Risk = 11, Mood = 12;
        private const int Attributes = Mood + 1;
        private const int Traits = Attributes + (int)PlayerAttribute.SavingPenalties + 1;
        private const int Positions = Traits + (int)HiddenTrait.Controversy + 1;
        private const int Ratings = Positions + (int)Position.Striker + 1;
        private const int FormLimit = 10;
        private const int Length = Ratings + FormLimit;
        private readonly byte[] data;

        private PlayerProfile(byte[] ownedData) => data = ownedData;

        public Position PrimaryPosition => (Position)data[Primary];
        internal int Ability => data[Current];
        internal int Potential => data[Ceiling];
        public StaffEstimate AbilityEstimate => new StaffEstimate(Ability, 10);
        public StaffEstimate PotentialEstimate => new StaffEstimate(Potential, 20);
        public Foot StrongFoot => (Foot)data[Side];
        public int WeakFootSkill => data[WeakFoot];
        public int HeightCm => data[Height];
        public int WeightKg => data[Weight];
        public int JumpReachCm => HeightCm + data[Leap];

        // Zustand als Indizes von 0 bis 100. Müdigkeit umfasst mehrere Wochen.
        public int Condition => data[Fitness];
        public int MatchSharpness => data[Sharpness];
        public int AccumulatedFatigue => data[Fatigue];
        public int InjuryRisk => data[Risk];
        public int Morale => data[Mood];

        public bool HasAttribute(PlayerAttribute attribute) => HasAttribute(PrimaryPosition, attribute);

        internal static bool HasAttribute(Position position, PlayerAttribute attribute)
        {
            if (attribute > PlayerAttribute.SavingPenalties)
                throw new ArgumentOutOfRangeException(nameof(attribute));
            if (attribute < PlayerAttribute.Anticipation)
                return position != Position.Goalkeeper;
            return attribute <= PlayerAttribute.SprintRecovery || position == Position.Goalkeeper;
        }

        public int Attribute(PlayerAttribute attribute)
        {
            if (!HasAttribute(attribute))
                throw new InvalidOperationException("Dieses Attribut gehört nicht zum Spielertyp.");
            return data[Attributes + (int)attribute];
        }

        internal int Trait(HiddenTrait trait)
        {
            if (trait > HiddenTrait.Controversy)
                throw new ArgumentOutOfRangeException(nameof(trait));
            return data[Traits + (int)trait];
        }

        public PositionSuitability Suitability(Position position)
        {
            if (position > Position.Striker)
                throw new ArgumentOutOfRangeException(nameof(position));
            return (PositionSuitability)data[Positions + (int)position];
        }

        // Die neuste Note steht zuerst. Null kennzeichnet ein noch unbesetztes Feld.
        public int FormCount
        {
            get
            {
                int count = 0;
                while (count < FormLimit && data[Ratings + count] != 0)
                    count++;
                return count;
            }
        }

        public int MatchRatingTenths(int matchesAgo)
        {
            if (matchesAgo < 0 || matchesAgo >= FormCount)
                throw new ArgumentOutOfRangeException(nameof(matchesAgo));
            return data[Ratings + matchesAgo];
        }

        internal PlayerProfile WithMatchRating(int ratingTenths)
        {
            if (ratingTenths < 10 || ratingTenths > 100)
                throw new ArgumentOutOfRangeException(nameof(ratingTenths));
            var copy = (byte[])data.Clone();
            Array.Copy(data, Ratings, copy, Ratings + 1, FormLimit - 1);
            copy[Ratings] = (byte)ratingTenths;
            return new PlayerProfile(copy);
        }

        internal static PlayerProfile Generate(SimulationRandom rng, Position position, int ability, int age, PlayerRules playerRules)
        {
            if (rng == null) throw new ArgumentNullException(nameof(rng));
            if (playerRules == null) throw new ArgumentNullException(nameof(playerRules));
            if (position > Position.Striker) throw new ArgumentOutOfRangeException(nameof(position));
            if (ability < 1 || ability > 200) throw new ArgumentOutOfRangeException(nameof(ability));
            if (age < 16 || age > 42) throw new ArgumentOutOfRangeException(nameof(age));

            var bytes = new byte[Length];
            var profile = new PlayerProfile(bytes);
            var style = playerRules.For(position);
            bytes[Primary] = (byte)position;
            bytes[Current] = (byte)ability;
            int development = Math.Max(0, 29 - age) * rng.NextInt(1, 6);
            bytes[Ceiling] = (byte)Math.Min(200, ability + development);
            bytes[Side] = (byte)(rng.NextInt(0, 100) < style.LeftFootPercent ? Foot.Left : Foot.Right);
            bytes[WeakFoot] = (byte)rng.NextInt(2, 21);
            bytes[Height] = (byte)(style.HeightCm + rng.NextInt(-10, 11));
            bytes[Weight] = (byte)(profile.HeightCm - 105 + rng.NextInt(-6, 7));
            bytes[Fitness] = (byte)rng.NextInt(80, 101);
            bytes[Sharpness] = (byte)rng.NextInt(40, 91);
            bytes[Fatigue] = (byte)rng.NextInt(0, 21);
            bytes[Mood] = (byte)rng.NextInt(45, 91);

            int baseline = 3 + (ability - 1) * 14 / 199;
            for (var skill = PlayerAttribute.FirstTouch; skill <= PlayerAttribute.SavingPenalties; skill++)
            {
                if (!profile.HasAttribute(skill)) continue;
                int score = baseline + rng.NextInt(-3, 4) + (style.Emphasises(skill) ? 3 : 0);
                bytes[Attributes + (int)skill] = (byte)Math.Clamp(score, 1, 20);
            }
            bytes[Leap] = (byte)(30 + 2 * profile.Attribute(PlayerAttribute.Jumping) + rng.NextInt(-5, 6));
            for (int i = Traits; i < Positions; i++)
                bytes[i] = (byte)rng.NextInt(1, 21);
            bytes[Risk] = (byte)(profile.Trait(HiddenTrait.InjuryProneness) + profile.AccumulatedFatigue / 2 + rng.NextInt(0, 10));

            if (position != Position.Goalkeeper)
            {
                bytes[Positions + (int)style.Secondary] = (byte)PositionSuitability.Limited;
                bytes[Positions + (int)style.Alternative] = (byte)PositionSuitability.Competent;
            }
            bytes[Positions + (int)position] = (byte)PositionSuitability.Natural;
            return profile;
        }

        // Referenzspieler nach V15: alle Attribute auf 12, schwacher Fuss 10, volle Kondition
        // und die Körpermasse der Position aus den Weltdaten.
        internal static PlayerProfile Reference(Position position, PlayerRules playerRules)
        {
            if (playerRules == null) throw new ArgumentNullException(nameof(playerRules));
            if (position > Position.Striker) throw new ArgumentOutOfRangeException(nameof(position));
            var bytes = new byte[Length];
            var profile = new PlayerProfile(bytes);
            var style = playerRules.For(position);
            bytes[Primary] = (byte)position;
            bytes[Current] = bytes[Ceiling] = 129;
            bytes[Side] = (byte)(style.LeftFootPercent >= 50 ? Foot.Left : Foot.Right);
            bytes[WeakFoot] = 10;
            bytes[Height] = (byte)style.HeightCm;
            bytes[Weight] = (byte)(style.HeightCm - 105);
            bytes[Leap] = 30 + 2 * 12;
            bytes[Fitness] = bytes[Sharpness] = 100;
            bytes[Mood] = 70;
            for (var skill = PlayerAttribute.FirstTouch; skill <= PlayerAttribute.SavingPenalties; skill++)
                if (profile.HasAttribute(skill)) bytes[Attributes + (int)skill] = 12;
            for (int i = Traits; i < Positions; i++) bytes[i] = 10;
            bytes[Risk] = 10;
            if (position != Position.Goalkeeper)
            {
                bytes[Positions + (int)style.Secondary] = (byte)PositionSuitability.Limited;
                bytes[Positions + (int)style.Alternative] = (byte)PositionSuitability.Competent;
            }
            bytes[Positions + (int)position] = (byte)PositionSuitability.Natural;
            profile.Validate();
            return profile;
        }

        // Kopie mit einem geänderten Attribut für die Messungen nach V20.
        internal PlayerProfile With(PlayerAttribute attribute, int value)
        {
            if (!HasAttribute(attribute)) throw new InvalidOperationException("Dieses Attribut gehört nicht zum Spielertyp.");
            if (value < 1 || value > 20) throw new ArgumentOutOfRangeException(nameof(value));
            var copy = (byte[])data.Clone();
            copy[Attributes + (int)attribute] = (byte)value;
            return new PlayerProfile(copy);
        }

        internal void Write(BinaryWriter writer) => writer.Write(data);

        internal static PlayerProfile Read(BinaryReader reader)
        {
            var bytes = reader.ReadBytes(Length);
            if (bytes.Length != Length)
                throw new InvalidDataException("Unvollständiges Spielerprofil.");
            var profile = new PlayerProfile(bytes);
            profile.Validate();
            return profile;
        }

        private void Validate()
        {
            if (PrimaryPosition > Position.Striker || Ability < 1 || Potential < Ability || Potential > 200 ||
                StrongFoot > Foot.Left || WeakFootSkill < 1 || WeakFootSkill > 20 ||
                HeightCm < 150 || HeightCm > 220 || WeightKg < 45 || WeightKg > 130 ||
                data[Leap] < 20 || data[Leap] > 100)
                throw new InvalidDataException("Ungültige Grunddaten des Spielerprofils.");
            if (Condition > 100 || MatchSharpness > 100 || AccumulatedFatigue > 100 || InjuryRisk > 100 || Morale > 100)
                throw new InvalidDataException("Ungültiger Spielerzustand.");
            for (int i = Attributes; i < Positions; i++)
            {
                bool active = i >= Traits || HasAttribute((PlayerAttribute)(i - Attributes));
                if (active ? data[i] < 1 || data[i] > 20 : data[i] != 0)
                    throw new InvalidDataException("Ungültiger Attributwert.");
            }
            for (int i = Positions; i < Ratings; i++)
                if (data[i] > (byte)PositionSuitability.Natural)
                    throw new InvalidDataException("Ungültige Positionseignung.");
            if (Suitability(PrimaryPosition) != PositionSuitability.Natural)
                throw new InvalidDataException("Die Hauptposition ist nicht vollständig beherrscht.");
            int count = FormCount;
            for (int i = 0; i < FormLimit; i++)
            {
                int rating = data[Ratings + i];
                if (i < count ? rating < 10 || rating > 100 : rating != 0)
                    throw new InvalidDataException("Ungültige oder lückenhafte Spielnoten.");
            }
        }
    }
}
