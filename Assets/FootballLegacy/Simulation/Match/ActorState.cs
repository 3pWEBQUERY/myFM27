namespace FootballLegacy.Simulation.Match
{
    internal enum Intent : byte
    {
        Shape, Chase, Receive, Carry, Press, Cover, Mark, RunDepth, ComeShort, Overlap, BoxRun, GetFree,
        Keeper, Restart, Down
    }

    internal enum PlanKind : byte { None, Pass, Shot, Clear, Dribble, Hold }

    // Zustand eines Spielers in der Partie neben Bewegung und Kondition.
    internal sealed partial class Actor
    {
        internal const int Players = 22;
        internal int Index, Slot, SquadIndex;
        internal Position Pos;
        internal BallRole Role;
        internal GuardRole Guard;
        internal bool Keeper;
        internal int Suitability = 1000;

        internal Intent Intent;
        internal int NextDecision, NextTouch, NextTackle, DownUntil, Mark = -1;
        internal int RunKindNow, RunSince, RunEvent = -1;

        // Geplante Aktion am Ball.
        internal PlanKind Plan;
        internal int PlanX, PlanY, PlanReceiver = -1, PlanTick, PlanFan, FirstLook = -1;
        // Höchsttempo in Promille: Mit dem Ball am Fuss ist ein Spieler langsamer.
        internal int SpeedCap = 1000;
        // Bis zu diesem Schritt greift der Verteidiger den Ball an, statt Abstand zu halten.
        internal int CommitUntil;
        internal PassKind PlanPass;
        internal ShotKind PlanShot;
        internal bool FirstTime;

        // Gedächtnis der Wahrnehmung (ME-10): zuletzt gesehener Ort, Tempo und Zeitpunkt je Spieler.
        internal readonly int[] SeenX = new int[Players], SeenY = new int[Players];
        internal readonly int[] SeenVX = new int[Players], SeenVY = new int[Players], SeenTick = new int[Players];
        internal int NextScan, Scans;

        // Regelzustand.
        internal int Yellow;
        internal bool Offside;
        internal int Airborne;           // Rechenschritte bis zur Landung nach einem Sprung
        internal int DiveX, DiveY, DiveZ, DiveUntil, SetSince;

        // Zählwerte je Spieler.
        internal int Passes, PassesMade, Shots, ShotsOnTarget, Goals, Assists, Tackles, TacklesWon, Fouls, Minutes;
        internal int Receptions, ReceptionsClose, Decisions, ReactionSum, LooksSeen, EnteredTick;
    }
}
