using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;

namespace FootballLegacy.Simulation
{
    public sealed class TeamStats
    {
        public int Goals { get; internal set; }
        public int Shots { get; internal set; }
        public int OnTarget { get; internal set; }
        public int Passes { get; internal set; }
        public int Completed { get; internal set; }
        public int Fouls { get; internal set; }
        public int Yellow { get; internal set; }
        public int Red { get; internal set; }
        public int Corners { get; internal set; }
        public int Penalties { get; internal set; }
        public int Offsides { get; internal set; }
        public int SecondHalfGoals { get; internal set; }
        public int BoxShots { get; internal set; }
        public int XgMilli { get; internal set; }
        public int SetPieceGoals { get; internal set; }
        public int PenaltyGoals { get; internal set; }
        public int HeaderGoals { get; internal set; }
        public int Strength { get; internal set; }
        public long Distance { get; internal set; }
        public int ProgressivePasses { get; internal set; }
        public int ShortPasses { get; internal set; }
        public int MediumPasses { get; internal set; }
        public int LongPasses { get; internal set; }
        public int HighRecoveries { get; internal set; }
        public int PenaltyShootout { get; internal set; }
        private readonly List<string> patterns = new List<string>();
        public IReadOnlyList<string> Patterns => patterns.AsReadOnly();
        internal void AddPattern(int seconds, int passes, int zone, ShotKind finish, Restart restart)
        {
            var duration = seconds < 7 ? "schnell" : seconds < 18 ? "mittel" : "langsam";
            var build = passes < 2 ? "direkt" : passes < 5 ? "kurz" : "lang";
            patterns.Add(string.Join("/", restart.ToString(), build, zone.ToString(CultureInfo.InvariantCulture), duration, finish.ToString()));
        }
    }

    public sealed class MatchResult
    {
        public TeamStats Home { get; }
        public TeamStats Away { get; }
        public string TraceHash { get; }
        public IReadOnlyList<MatchEvent> Events { get; }
        public int Ticks { get; }
        public int PlayedTicks { get; }
        public IReadOnlyList<int> StartingIds { get; }
        internal MatchResult(TeamStats[] totals, string hash, IReadOnlyList<MatchEvent> events, int ticks, int played, int[][] rosters)
        {
            (Home, Away, TraceHash, Events, Ticks, PlayedTicks) = (totals[0], totals[1], hash, events, ticks, played);
            int[] ids = new int[22];
            for (int i = 0; i < 22; i++) ids[i] = rosters[i / 11][i % 11];
            StartingIds = Array.AsReadOnly(ids);
        }
    }

    // Jeder feste Schritt einschliesslich der Bewegungsziele und des Ballflugs
    // fliesst in die Verlaufskontrolle ein. Nur die Prüfsumme wird aufbewahrt.
    internal sealed class Trace
    {
        private ulong bodies = 14695981039346656037UL, intentions = 14695981039346656037UL;
        private ulong ball = 14695981039346656037UL, state = 14695981039346656037UL;
        private static ulong Mix(ulong hash, int a, int b)
            => unchecked((hash ^ (((ulong)(uint)a << 32) | (uint)b)) * 1099511628211UL);
        internal void Add(MatchPlayer[] players, MatchBall b, int tick, int owner, ulong random)
        {
            ball = Mix(Mix(Mix(Mix(ball, b.X, b.Y), b.Z, b.VZ), b.VX, b.VY), b.Spin, b.LastTouch);
            ball = Mix(ball, b.Age, (int)b.Action);
            state = Mix(Mix(state, tick, owner), unchecked((int)random), unchecked((int)(random >> 32)));
            foreach (var p in players)
            {
                intentions = Mix(Mix(intentions, p.Speed, p.NextThink), p.Mark, p.Receiver);
                bodies = Mix(Mix(Mix(bodies, p.X, p.Y), p.VX, p.VY), p.FacingX, p.FacingY);
                intentions = Mix(Mix(Mix(intentions, p.TargetX, p.TargetY), p.AimX, p.AimY),
                    p.Active ? p.PersonId : 0, ((int)p.Action << 24) | (p.Fatigue << 16) | p.Sprint);
            }
        }

        internal string Finish(IReadOnlyList<MatchEvent> events)
        {
            using var stream = new MemoryStream();
            using var w = new BinaryWriter(stream);
            w.Write(bodies); w.Write(intentions); w.Write(ball); w.Write(state);
            foreach (var e in events)
            {
                w.Write(e.Tick); w.Write(e.Side); w.Write(e.PlayerId);
                w.Write(e.X); w.Write(e.Y); w.Write(e.EndX); w.Write(e.EndY);
                w.Write(e.TargetId); w.Write(e.XgMilli); w.Write(e.Success);
                w.Write((byte)e.Kind); w.Write((byte)e.Restart); w.Write((byte)e.Action); w.Write((byte)e.Shot);
            }
            w.Flush();
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(stream.GetBuffer(), 0, (int)stream.Length)).Replace("-", "");
        }
    }

    public sealed class PlayerFrame
    {
        public readonly int X, Y, TargetX, TargetY, FacingX, FacingY, LookX, LookY, ViewCos, Mark, Receiver, AimX, AimY, PersonId, Side, Index, Number;
        public readonly bool Active;
        public readonly uint Color;
        public readonly MatchAction Action;
        public readonly IReadOnlyList<int> Options;
        internal PlayerFrame(MatchPlayer p, uint color)
        {
            (X, Y, TargetX, TargetY) = (p.X, p.Y, p.TargetX, p.TargetY);
            (FacingX, FacingY, LookX, LookY, ViewCos) = (p.FacingX, p.FacingY, p.LookX, p.LookY, p.ViewCos);
            (Mark, Receiver, AimX, AimY) = (p.Mark, p.Receiver, p.AimX, p.AimY);
            (PersonId, Side, Index, Number) = (p.PersonId, p.Side, p.Index, p.Number);
            (Active, Color, Action) = (p.Active, color, p.Action);
            Options = Array.AsReadOnly((int[])p.Options.Clone());
        }
    }

    public sealed class MatchFrame
    {
        public readonly int Tick, HomeGoals, AwayGoals, BallX, BallY, BallZ, Owner, HomeOffsideX, AwayOffsideX;
        public readonly IReadOnlyList<PlayerFrame> Players;
        internal MatchFrame(MatchEngine engine, TeamStats[] totals, int owner, uint[] colors)
        {
            Tick = engine.Tick;
            HomeGoals = totals[0].Goals;
            AwayGoals = totals[1].Goals;
            (BallX, BallY, BallZ) = (engine.Ball.X, engine.Ball.Y, engine.Ball.Z);
            Owner = owner;
            HomeOffsideX = engine.OffsideLine(0); AwayOffsideX = engine.OffsideLine(1);
            var players = new PlayerFrame[22];
            for (int i = 0; i < 22; i++) players[i] = new PlayerFrame(engine.Players[i], colors[i / 11]);
            Players = Array.AsReadOnly(players);
        }
    }
}
