using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    // Ereignisdaten nach DAT-01. Die Reihenfolge der Werte ist Teil der Auswertung im Labor.
    public enum MatchEventType : byte
    {
        PeriodStart, PeriodEnd, KickOff, Pass, Reception, Shot, Goal, Save, Block, Tackle, Foul, Card,
        Offside, Recovery, Interception, Clearance, AerialDuel, ShoulderDuel, TakeOn, Run, Touch,
        ThrowIn, GoalKick, Corner, FreeKick, Penalty, DropBall, Substitution, Tactic, OutOfPlay,
        KeeperClaim, KeeperPunch, KeeperRelease, ShootoutKick, Advantage, Carry
    }

    public enum PassKind : byte { Flat, High, Through, Cross, Back, Direct, Throw }
    public enum ShotKind : byte { Instep, SideFoot, Header, Volley }
    public enum RunKind : byte { Depth, ComeShort, GetFree, Overlap, CutInside, Box, Press, Track }
    public enum CardKind : byte { Yellow, SecondYellow, Red }
    public enum RestartKind : byte { None, KickOff, GoalKick, ThrowIn, Corner, DirectFreeKick, IndirectFreeKick, Penalty, DropBall }

    // Ausgang eines Ereignisses. Die Bedeutung hängt von der Art ab.
    public enum EventOutcome : byte
    {
        None, Completed, Failed, OnTarget, OffTarget, Blocked, Woodwork, Scored, Won, Lost, Clean, Deflected,
        Missed, Held, Parried, Advantage, Whistled
    }

    // Ein Ereignis mit Ort, Zeit, Spieler und Ergebnis. Orte in Schritten von 5 cm ab Feldmitte.
    public readonly struct MatchEvent
    {
        public int Tick { get; }
        public MatchEventType Type { get; }
        public EventOutcome Outcome { get; }
        public byte Side { get; }
        // Platz im Kader der Mannschaft, 255 ohne Spieler.
        public byte Player { get; }
        public byte Other { get; }
        public byte Detail { get; }
        public short X { get; }
        public short Y { get; }
        public short EndX { get; }
        public short EndY { get; }
        public int Value { get; }

        internal MatchEvent(int tick, MatchEventType type, EventOutcome outcome, int side, int player, int other,
            int detail, int x, int y, int endX, int endY, int value)
        {
            (Tick, Type, Outcome, Side, Player, Other, Detail) =
                (tick, type, outcome, (byte)side, (byte)player, (byte)other, (byte)detail);
            (X, Y, EndX, EndY, Value) = ((short)(x / 1000), (short)(y / 1000), (short)(endX / 1000), (short)(endY / 1000), value);
        }

        internal MatchEvent With(EventOutcome outcome, int endX, int endY, int other) =>
            new MatchEvent(Tick, Type, outcome, Side, Player, other, Detail, X * 1000, Y * 1000, endX, endY, Value);

        internal MatchEvent WithValue(EventOutcome outcome, int value) =>
            new MatchEvent(Tick, Type, outcome, Side, Player, Other, Detail, X * 1000, Y * 1000, EndX * 1000, EndY * 1000, value);
    }
}
