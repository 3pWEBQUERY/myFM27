using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation
{
    public enum MatchAction : byte { Foot, Lead, Through, Switch, Cross, Dribble, Shoot, Hold, Clear }
    public enum ShotKind : byte { None, Power, Placed, Curled, Header }
    public enum PitchSurface : byte { Dry, Wet, Poor }
    public enum Restart : byte { None, KickOff, GoalKick, ThrowIn, Corner, DirectFreeKick, IndirectFreeKick, Penalty, DropBall }
    public enum EventKind : byte { Pass, Shot, Duel, Recovery, Run, Goal, Foul, Yellow, Red, Offside, Save, Restart, Change, Period, Touch, Shootout }
    internal enum DuelResult : byte { Miss, Won, Deflected, Foul, TacticalFoul, Reckless }
    internal enum SaveResult : byte { Miss, Caught, Punched, Parried }

    internal static class MatchMath
    {
        internal const int LengthMm = 105000, WidthMm = 68000, Hertz = 20;
        internal static int Length(int dx, int dy)
        {
            long square = (long)dx * dx + (long)dy * dy;
            int d = (int)Math.Sqrt(square);
            // Ganzzahlig festgelegtes Ergebnis auch an einer Rundungsgrenze.
            if ((long)d * d > square) return d - 1;
            if ((long)(d + 1) * (d + 1) <= square) return d + 1;
            return d;
        }

        internal static long IntegerRoot(long value)
        {
            long result = value;
            long next = (value + 1) / 2;
            while (next < result)
            {
                result = next;
                next = (result + value / result) / 2;
            }
            return result;
        }

        internal static int Distance(int x, int y, MatchPlayer p) => Length(x - p.X, y - p.Y);
    }

    public sealed class TeamPlan
    {
        public int Formation { get; set; }
        public int Mentality { get; set; } = 50;
        public int Tempo { get; set; } = 50;
        public int Width { get; set; } = 50;
        public int Passing { get; set; } = 50;
        public int Risk { get; set; } = 50;
        public int Press { get; set; } = 50;
        public int Line { get; set; } = 50;
        public int Tackling { get; set; } = 50;
        public int TimeWasting { get; set; } = 50;

        internal TeamPlan Copy()
        {
            if (Formation < 0 || Formation > 2) throw new ArgumentOutOfRangeException(nameof(Formation));
            foreach (int value in new[] { Mentality, Tempo, Width, Passing, Risk, Press, Line, Tackling, TimeWasting })
                if ((uint)value > 100) throw new ArgumentOutOfRangeException(nameof(TeamPlan));
            return (TeamPlan)MemberwiseClone();
        }
    }

    internal sealed class MatchBall
    {
        public int X = 52500, Y = 34000, Z = 110;
        public int VX, VY, VZ, Spin, Age, LastTouch = 9;
        public MatchAction Action;
    }

    internal sealed partial class MatchPlayer
    {
        public readonly int Index, Side;
        public int PersonId, Number, Direction;
        public PlayerProfile Profile;
        public int X, Y, VX, VY, FacingX, FacingY, LookX, LookY, ViewCos;
        public int BaseX, BaseY, TargetX, TargetY, Speed, AimX, AimY;
        public int Mark = -1, Receiver = -1, NextThink, NextChallenge, Reaction, Role, DefRole;
        public int Sprint = 1000, Fatigue;
        public long Exertion, Distance;
        public bool Active = true;
        public bool Keeper => Profile.PrimaryPosition == Position.Goalkeeper;
        public MatchAction Action = MatchAction.Hold;
        public readonly int[] Options = new int[9];
        private readonly byte[] skills = new byte[51];

        public MatchPlayer(int index, PlayerProfile profile, int personId = 0)
        {
            if ((uint)index >= 22) throw new ArgumentOutOfRangeException(nameof(index));
            Index = index;
            Side = index / 11;
            Number = index % 11 + 1;
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            PersonId = personId;
            Direction = Side == 0 ? 1 : -1;
            LookX = FacingX = 1000 * Direction;
            Array.Fill(Options, -1000);
            Fatigue = Math.Clamp(100 - Profile.Condition + Profile.AccumulatedFatigue / 4, 0, 100);
            for (int i = 0; i < skills.Length; i++)
                if (profile.HasAttribute((PlayerAttribute)i)) skills[i] = (byte)profile.Attribute((PlayerAttribute)i);
        }

        internal int Skill(PlayerAttribute attribute) => skills[(int)attribute];
        internal void Boost(PlayerAttribute attribute, int delta)
        {
            if (!Profile.HasAttribute(attribute)) throw new ArgumentException(nameof(attribute));
            skills[(int)attribute] = (byte)Math.Clamp(Skill(attribute) + delta, 1, 20);
        }
    }

    public readonly struct MatchEvent
    {
        public readonly int Tick, Side, PlayerId, X, Y, EndX, EndY, TargetId, XgMilli;
        public readonly bool Success;
        public readonly EventKind Kind;
        public readonly Restart Restart;
        public readonly MatchAction Action;
        public readonly ShotKind Shot;

        // Nach einem Abpraller kann ein Treffer die Wertung ändern. Positionen,
        // Personen und Kontaktzeit bleiben dabei die des ursprünglichen Ereignisses.
        internal MatchEvent(MatchEvent original, bool success)
        {
            this = original;
            Success = success;
        }

        internal MatchEvent(int tick, MatchPlayer player, EventKind kind, bool success,
            int x, int y, int endX, int endY, int targetId = 0, MatchAction action = MatchAction.Hold,
            ShotKind shot = ShotKind.None, Restart restart = Restart.None, int xgMilli = 0, int awardedSide = -1)
        {
            (Tick, Side, PlayerId, Kind, Success) = (tick, awardedSide < 0 ? player.Side : awardedSide, player.PersonId, kind, success);
            (X, Y, EndX, EndY, TargetId) = (x, y, endX, endY, targetId);
            (Action, Shot, Restart, XgMilli) = (action, shot, restart, xgMilli);
        }
    }
}
