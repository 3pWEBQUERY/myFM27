namespace FootballLegacy.Simulation
{
    // Die Reihenfolge ist Teil des binären Spielstands.
    public enum Position : byte
    {
        Goalkeeper, LeftBack, CentreBack, RightBack, LeftWingBack, RightWingBack,
        DefensiveMidfield, CentralMidfield, LeftMidfield, RightMidfield,
        AttackingMidfield, LeftWing, RightWing, SecondStriker, Striker
    }

    public enum PositionSuitability : byte { Unfamiliar, Limited, Competent, Natural }
    public enum Foot : byte { Right, Left }

    public enum PlayerAttribute : byte
    {
        // Technik der Feldspieler
        FirstTouch, Dribbling, Passing, Crossing, Finishing, LongShots, Heading,
        Tackling, Marking, Technique, FreeKicks, Corners, Penalties, LongThrows,
        // Mentale und körperliche Attribute aller Spieler
        Anticipation, Decisions, Positioning, OffTheBall, Vision, Concentration,
        Composure, Determination, WorkRate, Teamwork, Leadership, Aggression, Bravery, Flair,
        Acceleration, Pace, Stamina, Strength, Jumping, Agility, Balance, NaturalFitness,
        Resilience, SprintRecovery,
        // Torhüter
        Handling, Reflexes, OneOnOnes, CommandOfArea, ClaimingCrosses, RushingOut,
        Punching, Throwing, Kicking, Footwork, Communication, GoalPositioning, SavingPenalties
    }

    internal enum HiddenTrait : byte
    {
        Consistency, ImportantMatches, InjuryProneness, Versatility, Adaptability, Ambition,
        Loyalty, Professionalism, PressureResistance, Sportsmanship, Temperament, Controversy
    }

    public readonly struct StaffEstimate
    {
        public int Minimum { get; }
        public int Maximum { get; }

        // Ein ganzes Stärkeintervall teilt sich eine Einschätzung. Auch am Rand
        // der Skala ist aus den Grenzen kein einzelner interner Wert ablesbar.
        internal StaffEstimate(int value, int bandWidth)
        {
            Minimum = 1 + (value - 1) / bandWidth * bandWidth;
            Maximum = System.Math.Min(200, Minimum + bandWidth - 1);
        }
    }
}
