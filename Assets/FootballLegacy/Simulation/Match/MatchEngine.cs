using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    internal enum MatchPhase : byte { Play, Restart, Shootout, Finished }

    // Zustand einer Mannschaft in der Partie.
    internal sealed class TeamState
    {
        internal int Index, Dir, Goals;
        internal MatchSide Side;
        internal FormationShape Formation;
        internal readonly BallRole[] Roles = new BallRole[FormationShape.Slots];
        internal TeamInstructions Ins, Chosen;
        internal int[] SlotOf;
        internal bool[] Left;
        internal int Subs, Windows, ExtraSubs, ExtraWindows, Back, Presser = -1, Second = -1, Chaser = -1, Chaser2 = -1;
        internal readonly int[] AnchorX = new int[FormationShape.Slots], AnchorY = new int[FormationShape.Slots];
        internal bool WindowOpen;
        // Zählwerte der Mannschaft.
        internal int Shots, OnTarget, ShotsInBox, XgMillis, PassesTried, PassesMade, Fouls, Yellows, Reds, Corners;
        internal int Offsides, Penalties, PenaltiesScored, PossessionTicks, HeadedGoals, SetPieceGoals, ShootoutGoals;
        internal long Distance;
        internal int CoachShift;
        internal PlayerLine[] Lines;
    }

    // Vollsimulation einer Partie (Kapitel 11). Gleicher Startwert und gleiche Eingriffe ergeben
    // dieselbe Partie (ME-04). Kein Ergebnis ist vorgegeben (ME-01).
    public sealed partial class MatchEngine
    {
        private const int M = Pitch.Metre;
        private const int Slots = FormationShape.Slots;
        private const int PathLength = 120;
        private readonly MatchRules rules;
        private readonly int[] v;
        private readonly SimulationRandom rng;
        private readonly PitchState pitch;
        public MatchInput Input { get; }
        internal readonly Ball Ball = new Ball();
        internal readonly Actor[] Actors = new Actor[Actor.Players];
        internal readonly TeamState[] Teams = new TeamState[2];
        internal readonly List<MatchEvent> Log = new List<MatchEvent>(4096);
        private readonly List<MatchCommand> issued = new List<MatchCommand>();
        private int nextCommand;

        internal int Tick, Period, PeriodStart, PeriodTicks, Added = -1, LostTicks;
        internal MatchPhase Phase;
        // Ballbesitz: Owner führt den Ball, Holder hält ihn als Torhüter in den Händen.
        internal int Owner = -1, Holder = -1, Possession = -1, LastTouch = -1, HolderSince;
        private readonly int[] pathX = new int[PathLength + 1], pathY = new int[PathLength + 1], pathZ = new int[PathLength + 1];
        private int pathBase, pathEnd;
        private readonly Ball probe = new Ball();
        private readonly int[] eta = new int[Actor.Players], etaX = new int[Actor.Players], etaY = new int[Actor.Players];
        private int etaTick = -1000;

        public MatchEngine(MatchRules rules, MatchInput input)
        {
            this.rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Input = input ?? throw new ArgumentNullException(nameof(input));
            v = rules.V;
            rng = new SimulationRandom(input.Seed);
            pitch = input.Pitch;
            for (int side = 0; side < 2; side++)
            {
                var source = side == 0 ? input.Home : input.Away;
                var team = Teams[side] = new TeamState
                {
                    Index = side, Dir = side == 0 ? 1 : -1, Side = source, Formation = source.Formation,
                    Ins = source.Instructions, Chosen = source.Instructions,
                    SlotOf = new int[source.Squad.Count], Left = new bool[source.Squad.Count]
                };
                team.Lines = new PlayerLine[source.Squad.Count];
                for (int i = 0; i < team.SlotOf.Length; i++)
                {
                    team.SlotOf[i] = i < Slots ? i : -1;
                    team.Lines[i] = new PlayerLine { Started = i < Slots };
                }
                for (int slot = 0; slot < Slots; slot++)
                {
                    team.Roles[slot] = source.Roles[slot];
                    Enter(team, slot, slot);
                }
            }
            // Anreise der Gäste (ME-63): ein Teil des Ausdauerspeichers fehlt von Beginn an.
            int travel = Math.Min(input.TravelKm, V(P.TravelCap)) * V(P.TravelCost) / 100;
            for (int i = Slots; i < Actor.Players; i++)
                Actors[i].Energy -= (int)((long)rules.EnergyCapacity * travel / 1_000_000);
            kickOffTeam = rng.NextInt(0, 2);
            StartPeriod(1);
            ApplyCommands();
        }

        private int V(P parameter) => v[(int)parameter];
        internal TeamState TeamOf(Actor actor) => Teams[actor.Team];
        public int Minute => Period == 0 ? 0 : PeriodOffset(Period) + (Tick - PeriodStart) / Pitch.TicksOfMinutes(1);
        public int HomeGoals => Teams[0].Goals;
        public int AwayGoals => Teams[1].Goals;
        public bool Finished => Phase == MatchPhase.Finished;
        public IReadOnlyList<MatchEvent> Events => Log;

        private static int PeriodOffset(int period) => period <= 1 ? 0 : period == 2 ? 45 : period == 3 ? 90 : 105;

        // Etwa normalverteilte Streuung mit der Standardabweichung sigma aus einem Zug.
        internal int Gauss(int sigma)
        {
            ulong bits = rng.NextUInt64();
            int sum = (int)(bits & 0xffff) + (int)((bits >> 16) & 0xffff) + (int)((bits >> 32) & 0xffff) + (int)(bits >> 48) - 131070;
            return (int)((long)sum * sigma / 37837);
        }

        internal bool Chance(int permille) => permille > 0 && rng.NextInt(0, 1000) < permille;

        private void Enter(TeamState team, int slot, int squadIndex)
        {
            var actor = new Actor(rules, team.Side.Squad[squadIndex], team.Index)
            {
                Index = team.Index * Slots + slot, Slot = slot, SquadIndex = squadIndex, EnteredTick = Tick
            };
            Actors[actor.Index] = actor;
            team.SlotOf[squadIndex] = slot;
            Assign(team, actor);
            for (int i = 0; i < Actor.Players; i++) actor.SeenTick[i] = -100_000;
        }

        // Position, Rollen und Eignung des Spielers für seinen Platz in der Formation.
        private void Assign(TeamState team, Actor actor)
        {
            actor.Pos = team.Formation.Positions[actor.Slot];
            actor.Role = team.Roles[actor.Slot];
            actor.Guard = rules.Tactics.GuardRole(actor.Pos);
            actor.Keeper = actor.Slot == 0;
            actor.Suitability = rules.Tactics.Suitability(actor.Profile.Suitability(actor.Pos));
        }

        internal void Emit(MatchEventType type, EventOutcome outcome, Actor actor, int other = 255, int detail = 0,
            int endX = 0, int endY = 0, int value = 0) =>
            Log.Add(new MatchEvent(Tick, type, outcome, actor?.Team ?? 0, actor?.SquadIndex ?? 255, other, detail,
                actor?.X ?? Ball.X, actor?.Y ?? Ball.Y, endX, endY, value));

        internal void EmitTeam(MatchEventType type, int team, int detail = 0, int value = 0) =>
            Log.Add(new MatchEvent(Tick, type, EventOutcome.None, team, 255, 255, detail, Ball.X, Ball.Y, 0, 0, value));

        // Ein Rechenschritt von 50 ms. Gibt false zurück, sobald die Partie beendet ist.
        public bool Step()
        {
            if (Phase == MatchPhase.Finished) return false;
            switch (Phase)
            {
                case MatchPhase.Restart: RestartStep(); break;
                case MatchPhase.Shootout: ShootoutStep(); break;
                default: PlayStep(); break;
            }
            if (Phase != MatchPhase.Finished && Phase != MatchPhase.Shootout) Clock();
            Tick++;
            if (Phase == MatchPhase.Finished) return false;
            // Nach jedem Rechenschritt sind alle Eingriffe bis zu diesem Schritt ausgeführt. So stimmt der Stand
            // einer Aufzeichnung mitten im Spiel mit dem Nachspielen bis zu diesem Schritt überein (ME-04).
            ApplyCommands();
            return true;
        }

        public void Run()
        {
            while (Step()) { }
        }

        private void PlayStep()
        {
            if ((Tick & 3) == 0)
            {
                UpdateShape(Teams[0]);
                UpdateShape(Teams[1]);
                Assignments();
            }
            int first = Tick & 1;
            for (int n = 0; n < Actor.Players; n++)
            {
                // Die Reihenfolge wechselt jeden Schritt, damit keine Mannschaft im Vorteil ist.
                int i = (n + first * Slots) % Actor.Players;
                var actor = Actors[i];
                if (actor != null && actor.NextDecision <= Tick) Decide(actor);
            }
            BallActions();
            MoveAll();
            BallStep();
            if (Possession >= 0) Teams[Possession].PossessionTicks++;
            Advantage();
            TrackCarry(false);
            Watchdog();
        }

        private void MoveAll()
        {
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                if (actor.DownUntil > Tick) { actor.VX = actor.VX * 3 / 4; actor.VY = actor.VY * 3 / 4; actor.X += actor.VX; actor.Y += actor.VY; }
                else actor.Move(rules);
                if (actor.Airborne > 0) actor.Airborne--;
                if ((Tick + i) % Pitch.TicksPerSecond == 0) actor.Refresh(rules);
            }
            int minimum = 2 * rules.BodyRadius * (M / 1000);
            for (int i = 0; i < Actor.Players; i++)
            {
                var a = Actors[i];
                if (a == null) continue;
                for (int j = i + 1; j < Actor.Players; j++)
                    if (Actors[j] != null && Actor.Separate(a, Actors[j], minimum) && Phase == MatchPhase.Play) Bump(a, Actors[j]);
            }
        }

        // Formationsanker beider Zustände (TAK-01 in E1: eine Formation). Mit Ball rückt der Block vor und
        // wird breit, gegen den Ball folgt er dem Ball, wird eng und verschiebt zur Ballseite (ME-16).
        private void UpdateShape(TeamState team)
        {
            int dir = team.Dir, ballX = (shapeOverride ? shapeX : Ball.X) * dir, ballY = shapeOverride ? shapeY : Ball.Y;
            bool attacking = Possession == team.Index;
            int back, length, width, shift;
            if (attacking)
            {
                back = Math.Clamp(ballX - V(P.AttackGap) * M + rules.MentalityAdvance[team.Ins[Instruction.Mentality]] * M,
                    -Pitch.HalfLength + V(P.AttackBackMin) * M, V(P.AttackBackMax) * M);
                length = V(P.AttackLength) * M;
                width = rules.WidthScale[team.Ins[Instruction.Width]];
                shift = ballY * V(P.AttackShift) / 1000;
            }
            else
            {
                int line = team.Ins[Instruction.DefensiveLine];
                back = Math.Clamp(ballX - rules.LineGap[line] * M, -Pitch.HalfLength + V(P.DefendBackMin) * M, rules.LineHigh[line] * M);
                // Offensiv eingestellte Mannschaften stehen ohne Ball gestreckter, defensive kompakter.
                length = V(P.DefendLength) * M / 1000 * rules.MentalityDefend[team.Ins[Instruction.Mentality]];
                width = V(P.DefendWidth);
                shift = ballY * V(P.DefendShift) / 1000;
            }
            team.Back = back;
            int commit = rules.MentalityCommit[team.Ins[Instruction.Mentality]];
            int offside = OffsideLine(team) * dir - M / 2;
            for (int slot = 1; slot < Slots; slot++)
            {
                var role = team.Roles[slot];
                int x = back + (team.Formation.Depth(slot) - V(P.BackDepth)) * length / (100 - 2 * V(P.BackDepth) - 13);
                int y = (int)((long)team.Formation.Side(slot) * Pitch.HalfWidth / 100 * width / 1000) + shift;
                if (attacking)
                {
                    x += role.Advance * V(P.AdvanceScale) * (M / 100) * commit / 1000;
                    if (role.CutInside > 50 && ballX > 0) y = y * (100 - role.CutInside / 2) / 100;
                    if (x > offside) x = offside;
                }
                x = Math.Clamp(x, -Pitch.HalfLength + 2 * M, Pitch.HalfLength - 3 * M);
                y = Math.Clamp(y, -Pitch.HalfWidth + M, Pitch.HalfWidth - M);
                team.AnchorX[slot] = x * dir;
                team.AnchorY[slot] = y;
            }
        }

        // Abseitslinie für die Angreifer dieser Mannschaft: der vorletzte Gegner, der Ball oder die Mittellinie.
        internal int OffsideLine(TeamState attackers)
        {
            int dir = attackers.Dir, first = int.MinValue, second = int.MinValue;
            int from = (1 - attackers.Index) * Slots;
            for (int i = from; i < from + Slots; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                int x = actor.X * dir;
                if (x > first) { second = first; first = x; }
                else if (x > second) second = x;
            }
            return Math.Max(Math.Max(second, Ball.X * dir), 0) * dir;
        }

        // Geschätzte Rechenschritte, bis der Spieler den Punkt erreicht.
        internal int TicksTo(Actor actor, int x, int y)
        {
            int dx = x - actor.X, dy = y - actor.Y;
            int distance = FixedMath.Length(dx, dy);
            if (distance < M / 2) return 0;
            int top = Math.Max(1000, actor.TopSpeedNow);
            long along = distance == 0 ? 0 : ((long)actor.VX * dx + (long)actor.VY * dy) / distance;
            int lost = (int)Math.Min((top - Math.Clamp(along, 0, top)) / 500, FixedMath.Sqrt(distance / 250));
            int turn = Math.Abs(FixedMath.Turn(actor.Facing, FixedMath.Atan2(dy, dx))) > 20000 ? 3 : 0;
            return distance / top + lost + turn;
        }

        internal static int Distance(Actor a, Actor b) => FixedMath.Length(a.X - b.X, a.Y - b.Y);
        internal int ToBall(Actor a) => FixedMath.Length(a.X - Ball.X, a.Y - Ball.Y);

        // Bahn des freien Balls für die nächsten sechs Sekunden, ohne Zufall und ohne Berührung.
        internal void Predict()
        {
            probe.CopyFrom(Ball);
            pathBase = Tick;
            pathEnd = PathLength;
            pathContact = 0;
            (pathX[0], pathY[0], pathZ[0]) = (probe.X, probe.Y, probe.Z);
            for (int i = 1; i <= PathLength; i++)
            {
                if (i <= pathEnd)
                {
                    var contact = probe.Step(rules, pitch, null);
                    if ((contact & (BallContact.Goal | BallContact.OverGoalLine | BallContact.OverTouchLine)) != 0)
                    {
                        pathEnd = i;
                        pathContact = (int)(contact & (BallContact.Goal | BallContact.OverGoalLine | BallContact.OverTouchLine));
                    }
                }
                (pathX[i], pathY[i], pathZ[i]) = (probe.X, probe.Y, probe.Z);
            }
            etaTick = -1000;
        }

        // Frühester Punkt der Ballbahn, an dem der Spieler den Ball spielen kann. Gibt die Schritte bis dahin zurück.
        internal int Intercept(Actor actor, out int x, out int y)
        {
            int start = Math.Max(0, Tick - pathBase), reach = actor.Keeper ? rules.KeeperReachHigh(actor) : rules.HeadReach(actor);
            int top = Math.Max(1000, actor.TopSpeedNow);
            for (int i = start; i <= pathEnd; i += 2)
            {
                if (pathZ[i] > reach) continue;
                // Grobe Prüfung ohne Wurzel: Was auch im Höchsttempo zu weit weg ist, entfällt.
                long range = (long)top * (i - start + 1);
                int dx = pathX[i] - actor.X, dy = pathY[i] - actor.Y;
                if (dx > range || dx < -range || dy > range || dy < -range) continue;
                if (TicksTo(actor, pathX[i], pathY[i]) <= i - start)
                {
                    (x, y) = (pathX[i], pathY[i]);
                    return i - start;
                }
            }
            (x, y) = (pathX[pathEnd], pathY[pathEnd]);
            return (pathEnd - start) + TicksTo(actor, x, y) + (pathEnd < PathLength ? 400 : 0);
        }

        // Wer geht zum freien Ball, wer läuft den Ballführenden an? Je Mannschaft die zwei Schnellsten.
        private void Assignments()
        {
            bool loose = Owner < 0 && Holder < 0;
            if (loose && Tick - etaTick >= 4)
            {
                etaTick = Tick;
                for (int i = 0; i < Actor.Players; i++)
                    eta[i] = Actors[i] == null || Actors[i].DownUntil > Tick ? int.MaxValue : Intercept(Actors[i], out etaX[i], out etaY[i]);
            }
            for (int side = 0; side < 2; side++)
            {
                var team = Teams[side];
                int best = -1, next = -1, bestCost = int.MaxValue, nextCost = int.MaxValue;
                for (int i = side * Slots; i < side * Slots + Slots; i++)
                {
                    var actor = Actors[i];
                    if (actor == null || actor.DownUntil > Tick) continue;
                    int cost;
                    if (loose) cost = eta[i];
                    else
                    {
                        if (actor.Keeper) continue;
                        cost = TicksTo(actor, Ball.X, Ball.Y) * (160 - actor.Guard.Press) / 100;
                        // Wer hinter dem Ball steht, muss erst zurück.
                        if ((actor.X - Ball.X) * team.Dir > 0) cost += V(P.PressBehindPenalty);
                    }
                    if (cost < bestCost) { (next, nextCost) = (best, bestCost); (best, bestCost) = (i, cost); }
                    else if (cost < nextCost) (next, nextCost) = (i, cost);
                }
                if (loose) (team.Chaser, team.Chaser2, team.Presser, team.Second) = (best, next, -1, -1);
                else (team.Presser, team.Second, team.Chaser, team.Chaser2) = (best, next, -1, -1);
            }
        }
    }
}
