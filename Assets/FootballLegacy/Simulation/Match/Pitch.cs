namespace FootballLegacy.Simulation.Match
{
    // Feld nach ME-03. Eine Längeneinheit ist ein Zwanzigstel Millimeter, damit ein Tempo in
    // Millimetern je Sekunde in einem Rechenschritt von 50 ms genau einer Einheit je mm/s entspricht.
    // Der Ursprung liegt im Mittelpunkt, x läuft zum Tor der Gäste, y nach rechts aus Sicht der Heimelf.
    internal static class Pitch
    {
        internal const int Metre = 20_000;
        internal const int TicksPerSecond = 20;
        internal const int HalfLength = 1_050_000;
        internal const int HalfWidth = 680_000;
        internal const int GoalHalfWidth = 73_200;
        internal const int GoalHeight = 48_800;
        internal const int PostRadius = 1_200;
        internal const int BallRadius = 2_200;
        internal const int AreaDepth = 330_000;
        internal const int AreaHalfWidth = 403_200;
        internal const int SmallAreaDepth = 110_000;
        internal const int SmallAreaHalfWidth = 183_200;
        internal const int SpotDistance = 220_000;
        internal const int CircleRadius = 183_000;
        internal const int HalfMinutes = 45;
        internal const int ExtraHalfMinutes = 15;

        internal static int FromMetres(int metres) => metres * Metre;
        internal static int FromCentimetres(int centimetres) => centimetres * (Metre / 100);
        internal static int TicksOfMinutes(int minutes) => minutes * 60 * TicksPerSecond;

        // Liegt der Punkt im Strafraum vor dem Tor auf der Seite mit dem Vorzeichen side?
        internal static bool InArea(int x, int y, int side) =>
            x * side >= HalfLength - AreaDepth && x * side <= HalfLength && y >= -AreaHalfWidth && y <= AreaHalfWidth;

        internal static bool InSmallArea(int x, int y, int side) =>
            x * side >= HalfLength - SmallAreaDepth && x * side <= HalfLength &&
            y >= -SmallAreaHalfWidth && y <= SmallAreaHalfWidth;
    }
}
