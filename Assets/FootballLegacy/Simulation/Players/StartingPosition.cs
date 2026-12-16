namespace FootballLegacy.Simulation
{
    // Ausgangswerte für die Erzeugung. Sie gelten weder als Spielregeln
    // noch als Einschränkung der später erlernbaren Positionen.
    internal readonly struct StartingPosition
    {
        internal readonly int HeightCm;
        internal readonly int LeftFootPercent;
        internal readonly Position Alternative;
        internal readonly Position Secondary;
        private readonly PlayerAttribute first, second, third;

        internal StartingPosition(int heightCm, int leftFootPercent, Position alternative,
            Position secondary, PlayerAttribute first, PlayerAttribute second, PlayerAttribute third)
        {
            HeightCm = heightCm;
            LeftFootPercent = leftFootPercent;
            Alternative = alternative;
            Secondary = secondary;
            this.first = first;
            this.second = second;
            this.third = third;
        }

        internal bool Emphasises(PlayerAttribute skill) => skill == first || skill == second || skill == third;
    }
}
