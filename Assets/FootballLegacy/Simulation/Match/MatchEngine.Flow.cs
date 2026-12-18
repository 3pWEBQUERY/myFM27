using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    // Zählwerte eines Spielers über die ganze Partie, auch nach Auswechslung oder Platzverweis.
    public sealed class PlayerLine
    {
        public bool Played { get; internal set; }
        public bool Started { get; internal set; }
        public int Ticks { get; internal set; }
        public int Goals { get; internal set; }
        public int Assists { get; internal set; }
        public int Shots { get; internal set; }
        public int ShotsOnTarget { get; internal set; }
        public int Passes { get; internal set; }
        public int PassesMade { get; internal set; }
        public int Tackles { get; internal set; }
        public int TacklesWon { get; internal set; }
        public int Fouls { get; internal set; }
        public int Yellows { get; internal set; }
        public bool SentOff { get; internal set; }
        public long Distance { get; internal set; }
        public int Sprints { get; internal set; }
        public int Receptions { get; internal set; }
        public int ReceptionsClose { get; internal set; }
        public int Decisions { get; internal set; }
        public int ReactionTicks { get; internal set; }
        public int Scans { get; internal set; }
        public int EnergyPermille { get; internal set; }
    }

    // Ablauf der Partie: Halbzeiten, Nachspielzeit, Verlängerung, Elfmeterschiessen, Eingriffe, Wechsel
    // und die offenen Regeln der KI-Trainer (ME-52, ME-71, ME-73, V7, V10).
    public sealed partial class MatchEngine
    {
        private readonly List<(int Off, int On)>[] pending = { new List<(int, int)>(), new List<(int, int)>() };
        private int shootKicks0, shootKicks1, shootNext, shootTeam, shootLiveSince = -1;
        private readonly int[] shootOrder = new int[2];
        internal int RegularGoalsHome = -1, RegularGoalsAway = -1;
        internal readonly long[] RegularDistance = new long[2];

        public int ShootoutHome => Teams[0].ShootoutGoals;
        public int ShootoutAway => Teams[1].ShootoutGoals;
        public IReadOnlyList<MatchCommand> Issued => issued;

        private void StartPeriod(int period)
        {
            if (period == 1) firstKick = kickOffTeam;
            else
            {
                Teams[0].Dir = -Teams[0].Dir;
                Teams[1].Dir = -Teams[1].Dir;
                kickOffTeam = period == 3 ? rng.NextInt(0, 2) : 1 - firstKick;
                if (period == 3) firstKick = kickOffTeam;
            }
            (Period, PeriodStart, Added, LostTicks, breakOpen) = (period, Tick, -1, 0, period > 1);
            PeriodTicks = Pitch.TicksOfMinutes(period <= 2 ? Pitch.HalfMinutes : Pitch.ExtraHalfMinutes);
            Log.Add(new MatchEvent(Tick, MatchEventType.PeriodStart, EventOutcome.None, kickOffTeam, 255, 255, period, 0, 0, 0, 0, 0));
            // In der Pause nehmen die Spieler ihre Plätze für den Anstoss ein.
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                var team = TeamOf(actor);
                Spot(team, actor.Slot, out int x, out int y);
                actor.Place(x, y, team.Dir > 0 ? 0 : 32768);
                (actor.DownUntil, actor.NextDecision, actor.NextTouch, actor.NextTackle, actor.Airborne) = (0, Tick, Tick, Tick, 0);
            }
            SetRestart(RestartKind.KickOff, kickOffTeam, 0, 0, V(P.KickOffDelay), false);
        }

        private void Clock()
        {
            int elapsed = Tick - PeriodStart;
            if (elapsed < PeriodTicks) return;
            if (Added < 0)
            {
                // Nachspielzeit aus den tatsächlichen Unterbrechungen dieser Halbzeit, auf ganze Minuten gerundet (V7).
                int minute = Pitch.TicksOfMinutes(1);
                Added = (LostTicks + minute / 2) / minute * minute;
            }
            if (elapsed < PeriodTicks + Added) return;
            // Kein Pfiff in einen Strafstoss oder in eine Szene vor dem Tor hinein.
            bool wait = Phase == MatchPhase.Restart ? restart == RestartKind.Penalty
                : shotLive || Math.Abs(Ball.X) > Pitch.HalfLength - Pitch.AreaDepth - 4 * M;
            if (wait && elapsed < PeriodTicks + Added + V(P.WhistleWait)) return;
            EndPeriod();
        }

        private void EndPeriod()
        {
            FinishShot(EventOutcome.OffTarget);
            FailPass();
            TrackCarry(true);
            (advantageUntil, Owner, Holder, kickReceiver, savePlane) = (-1, -1, -1, -1, 0);
            if (pendingCard != null)
            {
                var booked = Actors[pendingCard.Value.Index];
                if (booked != null) Book(booked, pendingCard.Value.Kind);
                pendingCard = null;
            }
            Log.Add(new MatchEvent(Tick, MatchEventType.PeriodEnd, EventOutcome.None, 0, 255, 255, Period, 0, 0, 0, 0, Added));
            bool level = Teams[0].Goals == Teams[1].Goals;
            if (Period == 2)
            {
                (RegularGoalsHome, RegularGoalsAway) = (Teams[0].Goals, Teams[1].Goals);
                for (int side = 0; side < 2; side++)
                {
                    long distance = Teams[side].Distance;
                    for (int i = side * Slots; i < side * Slots + Slots; i++)
                        if (Actors[i] != null) distance += Actors[i].Distance;
                    RegularDistance[side] = distance;
                }
            }
            if (Period == 2 && !(Input.NeedsWinner && level) || Period == 4 && !level) { Finish(); return; }
            if (Period == 4) { StartShootout(); return; }
            // Pause: Erholung, Umstellungen und Wechsel ohne Wechselfenster.
            for (int i = 0; i < Actor.Players; i++)
                Actors[i]?.Rest(rules, Period == 1 ? rules.HalfTimeRecovery : rules.HalfTimeRecovery / 4);
            // Der KI-Trainer urteilt in der Pause mit der Minute des Pausenpfiffs.
            int next = Period + 1, minute = Minute;
            Period = next;
            for (int side = 0; side < 2; side++)
            {
                Coach(Teams[side], minute);
                Substitute(Teams[side], false);
            }
            StartPeriod(next);
        }

        private void Finish()
        {
            Phase = MatchPhase.Finished;
            for (int i = 0; i < Actor.Players; i++)
                if (Actors[i] != null) { Actors[i].Minutes += Tick - Actors[i].EnteredTick; Retire(Actors[i]); }
        }

        private void Retire(Actor actor)
        {
            var line = TeamOf(actor).Lines[actor.SquadIndex];
            line.Played = true;
            line.Ticks += Tick - actor.EnteredTick;
            (line.Goals, line.Assists, line.Shots, line.ShotsOnTarget) = (actor.Goals, actor.Assists, actor.Shots, actor.ShotsOnTarget);
            (line.Passes, line.PassesMade, line.Tackles, line.TacklesWon, line.Fouls) = (actor.Passes, actor.PassesMade, actor.Tackles, actor.TacklesWon, actor.Fouls);
            (line.Yellows, line.Distance, line.Sprints) = (actor.Yellow, actor.Distance, actor.Sprints);
            (line.Receptions, line.ReceptionsClose, line.Decisions, line.ReactionTicks, line.Scans) =
                (actor.Receptions, actor.ReceptionsClose, actor.Decisions, actor.ReactionSum, actor.Scans);
            line.EnergyPermille = (int)((long)actor.Energy * 1000 / rules.EnergyCapacity);
            line.SentOff = sendingOff;
        }

        private bool sendingOff, breakOpen;

        // Eingriff von der Seitenlinie während der Partie. Er wird Teil der Matchaufzeichnung (ME-04).
        public void Issue(MatchCommandType type, int side, int a, int b = 0)
        {
            var command = new MatchCommand(Tick, side, type, a, b);
            issued.Add(command);
            Apply(command);
        }

        private void ApplyCommands()
        {
            var commands = Input.Commands;
            while (nextCommand < commands.Count && commands[nextCommand].Tick <= Tick)
            {
                issued.Add(commands[nextCommand]);
                Apply(commands[nextCommand++]);
            }
        }

        // Ungültige Eingriffe bleiben ohne Wirkung, damit eine Aufzeichnung immer abspielbar ist.
        private void Apply(MatchCommand command)
        {
            var team = Teams[command.Side];
            var tactics = rules.Tactics;
            switch (command.Type)
            {
                case MatchCommandType.Substitute:
                    pending[command.Side].Add((command.A, command.B));
                    // Bis zum Anstoss nach einer Pause gilt der Wechsel als Pausenwechsel: sofort und ohne Wechselfenster.
                    if (breakOpen) Substitute(team, false);
                    break;
                case MatchCommandType.SetInstruction:
                    if (command.A < 0 || command.A >= TeamInstructions.Count) return;
                    var instruction = (Instruction)command.A;
                    if (command.B < 0 || command.B >= TeamInstructions.Levels(instruction)) return;
                    team.Ins = team.Chosen = team.Chosen.With(instruction, command.B);
                    team.CoachShift = 0;
                    EmitTeam(MatchEventType.Tactic, team.Index, command.A, command.B);
                    break;
                case MatchCommandType.SetFormation:
                    if (command.A < 0 || command.A >= tactics.Formations.Count) return;
                    team.Formation = tactics.Formations[command.A];
                    for (int slot = 0; slot < Slots; slot++)
                        if (!team.Roles[slot].Allows(team.Formation.Positions[slot])) team.Roles[slot] = tactics.DefaultRole(team.Formation.Positions[slot]);
                    for (int i = team.Index * Slots; i < team.Index * Slots + Slots; i++)
                        if (Actors[i] != null) Assign(team, Actors[i]);
                    EmitTeam(MatchEventType.Tactic, team.Index, 100 + command.A);
                    break;
                default:
                    if (command.A < 0 || command.A >= Slots || command.B < 0 || command.B >= tactics.BallRoles.Count) return;
                    if (!tactics.BallRoles[command.B].Allows(team.Formation.Positions[command.A])) return;
                    team.Roles[command.A] = tactics.BallRoles[command.B];
                    var actor = Actors[team.Index * Slots + command.A];
                    if (actor != null) Assign(team, actor);
                    EmitTeam(MatchEventType.Tactic, team.Index, 200 + command.A, command.B);
                    break;
            }
        }

        // Führt anstehende Wechsel aus: fünf Wechsel in drei Fenstern, in der Verlängerung je eines mehr (V7).
        private bool Substitute(TeamState team, bool window)
        {
            var list = pending[team.Index];
            if (list.Count == 0) return false;
            var tactics = rules.Tactics;
            int subs = tactics.Substitutions + (Period >= 3 ? tactics.ExtraTimeSubstitutions : 0);
            int windows = tactics.Windows + (Period >= 3 ? tactics.ExtraTimeWindows : 0);
            bool done = false;
            if (!window || team.Windows < windows)
                foreach (var (off, on) in list)
                {
                    if (team.Subs >= subs || off < 0 || on < 0 || off >= team.SlotOf.Length || on >= team.SlotOf.Length) continue;
                    int slot = team.SlotOf[off];
                    if (slot < 0 || team.SlotOf[on] >= 0 || team.Left[on]) continue;
                    var leaving = Actors[team.Index * Slots + slot];
                    if (leaving == null) continue;
                    leaving.Minutes += Tick - leaving.EnteredTick;
                    Retire(leaving);
                    team.Distance += leaving.Distance;
                    team.Left[off] = true;
                    team.SlotOf[off] = -1;
                    Enter(team, slot, on);
                    var entering = Actors[team.Index * Slots + slot];
                    if (window) entering.Place(-team.Dir * 3 * M, -Pitch.HalfWidth, 16384);
                    else
                    {
                        // In der Pause steht der neue Spieler zum Anstoss auf seinem Platz.
                        Spot(team, slot, out int spotX, out int spotY);
                        entering.Place(spotX, spotY, team.Dir > 0 ? 0 : 32768);
                    }
                    team.Subs++;
                    done = true;
                    Log.Add(new MatchEvent(Tick, MatchEventType.Substitution, EventOutcome.None, team.Index, on, off, slot, 0, 0, 0, 0, Minute));
                }
            list.Clear();
            if (done && window) team.Windows++;
            return done;
        }

        // Offene Regeln aller KI-Trainer (V10): müde Spieler ersetzen, bei Rückstand offensiver, bei später Führung absichern.
        private void Coach(TeamState team, int minute)
        {
            if (!team.Side.AiCoach || Period == 0 || Period > 4) return;
            var tactics = rules.Tactics;
            int difference = team.Goals - Teams[1 - team.Index].Goals;
            int shift = difference < 0 ? (minute >= tactics.ChaseHarderFromMinute ? 2 : minute >= tactics.ChaseFromMinute ? 1 : 0)
                : difference > 0 && minute >= tactics.ProtectFromMinute ? -1 : 0;
            if (shift != team.CoachShift)
            {
                team.CoachShift = shift;
                int mentality = Math.Clamp(team.Chosen[Instruction.Mentality] + shift, 0, 4);
                team.Ins = team.Chosen.With(Instruction.Mentality, mentality)
                    .With(Instruction.TimeWasting, shift < 0 ? 1 : team.Chosen[Instruction.TimeWasting]);
                EmitTeam(MatchEventType.Tactic, team.Index, (int)Instruction.Mentality, mentality);
            }
            if (minute < tactics.TiredFromMinute || pending[team.Index].Count > 0) return;
            int subs = tactics.Substitutions + (Period >= 3 ? tactics.ExtraTimeSubstitutions : 0) - team.Subs;
            int windows = tactics.Windows + (Period >= 3 ? tactics.ExtraTimeWindows : 0) - team.Windows;
            if (subs <= 0 || windows <= 0) return;
            var squad = team.Side.Squad;
            uint taken = 0;
            for (int n = 0; n < subs; n++)
            {
                // Der müdeste Feldspieler, für den ein Ersatz mit derselben Hauptposition bereitsteht.
                int worst = -1, worstEnergy = tactics.TiredBelowPermille, replacement = -1;
                for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
                {
                    var actor = Actors[i];
                    if (actor == null || (taken & 1u << actor.SquadIndex) != 0) continue;
                    int energy = (int)((long)actor.Energy * 1000 / rules.EnergyCapacity);
                    if (energy >= worstEnergy) continue;
                    int best = -1;
                    for (int s = Slots; s < squad.Count; s++)
                    {
                        if (team.SlotOf[s] >= 0 || team.Left[s] || (taken & 1u << s) != 0 || squad[s].Profile.PrimaryPosition != actor.Pos) continue;
                        if (best < 0 || squad[s].Profile.Ability > squad[best].Profile.Ability) best = s;
                    }
                    if (best >= 0) (worst, worstEnergy, replacement) = (actor.SquadIndex, energy, best);
                }
                if (worst < 0) break;
                taken |= 1u << worst | 1u << replacement;
                pending[team.Index].Add((worst, replacement));
            }
        }

        // Elfmeterschiessen: je fünf Schützen im Wechsel, danach paarweise bis zur Entscheidung.
        private void StartShootout()
        {
            Phase = MatchPhase.Shootout;
            (shootKicks0, shootKicks1, shootTeam, shootNext, shootLiveSince) = (0, 0, rng.NextInt(0, 2), Tick + V(P.ShootoutDelay), -1);
            (shootOrder[0], shootOrder[1]) = (0, 0);
            Log.Add(new MatchEvent(Tick, MatchEventType.PeriodStart, EventOutcome.None, shootTeam, 255, 255, 5, 0, 0, 0, 0, 0));
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null) continue;
                actor.Place((i % Slots - 5) * 2 * M, (actor.Team == 0 ? -1 : 1) * 3 * M, 0);
                actor.Rest(rules, 0);
            }
            Ball.Place(0, 0);
        }

        private bool ShootoutDecided()
        {
            int a = Teams[0].ShootoutGoals, b = Teams[1].ShootoutGoals;
            if (shootKicks0 <= 5 && shootKicks1 <= 5 && !(shootKicks0 == 5 && shootKicks1 == 5))
                return a > b + (5 - shootKicks1) || b > a + (5 - shootKicks0);
            return shootKicks0 == shootKicks1 && a != b;
        }

        private void ShootoutStep()
        {
            if (shootLiveSince >= 0)
            {
                int fromX = Ball.X, fromY = Ball.Y;
                var contact = Ball.Step(rules, pitch, rng);
                // Wie im Spiel: Wehrt der Torhüter den Ball in diesem Schritt ab, hat er die Linie nicht überquert.
                if (SaveStep(fromX, fromY)) (shootSaved, contact) = (true, default);
                bool goal = (contact & BallContact.Goal) != 0 && Holder < 0;
                bool over = Holder >= 0 || goal || (contact & (BallContact.OverGoalLine | BallContact.OverTouchLine)) != 0
                    || Tick - shootLiveSince > V(P.ShootoutLive) || Ball.Speed < 300 && Tick - shootLiveSince > 10;
                if (!over) return;
                var team = Teams[shootTeam];
                if (goal) team.ShootoutGoals++;
                var kick = Log[shootEvent];
                Log[shootEvent] = kick.WithValue(goal ? EventOutcome.Scored : shootSaved ? EventOutcome.Held : EventOutcome.Missed, kick.Value);
                (shotEvent, shotLive, shootLiveSince, Holder, Owner, savePlane, penaltyDirect) = (-1, false, -1, -1, -1, 0, false);
                if (shootTeam == 0) shootKicks0++; else shootKicks1++;
                if (ShootoutDecided()) { Finish(); return; }
                shootTeam = 1 - shootTeam;
                shootNext = Tick + V(P.ShootoutDelay);
                return;
            }
            if (Tick < shootNext) return;
            // Nächster Schütze: nach Elfmeterstärke, reihum durch alle Spieler auf dem Feld.
            var kicking = Teams[shootTeam];
            int from = shootTeam * Slots, count = 0;
            for (int i = from; i < from + Slots; i++)
                if (Actors[i] != null) rankA[count++] = i;
            for (int a = 1; a < count; a++)
            {
                int item = rankA[a], key = Actors[item].Skill(PlayerAttribute.Penalties) * 2 - (Actors[item].Keeper ? 100 : 0), b = a - 1;
                while (b >= 0 && Actors[rankA[b]].Skill(PlayerAttribute.Penalties) * 2 - (Actors[rankA[b]].Keeper ? 100 : 0) < key) { rankA[b + 1] = rankA[b]; b--; }
                rankA[b + 1] = item;
            }
            var taker = Actors[rankA[shootOrder[shootTeam]++ % count]];
            var keeper = Actors[(1 - shootTeam) * Slots];
            int dir = kicking.Dir, goalX = dir * Pitch.HalfLength;
            Ball.Place(goalX - dir * Pitch.SpotDistance, 0);
            taker.Place(Ball.X - dir * (M / 2), 0, dir > 0 ? 0 : 32768);
            if (keeper != null) { keeper.Place(goalX - dir * (M / 4), 0, dir > 0 ? 32768 : 0); keeper.DownUntil = 0; }
            (taker.Plan, taker.PlanX, taker.PlanY, taker.PlanReceiver) = (PlanKind.Shot, goalX, 0, -1);
            (Possession, lastTeam, strikeRestart, inShootout) = (shootTeam, shootTeam, RestartKind.Penalty, true);
            Strike(taker, false);
            inShootout = false;
            shootLiveSince = Tick;
        }

        private bool inShootout, shootSaved;
        private int shootEvent;
    }
}
