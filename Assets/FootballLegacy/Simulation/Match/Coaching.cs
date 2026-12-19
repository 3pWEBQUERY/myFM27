using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation
{
    public sealed partial class MatchEngine : ISimulationCommands<MatchCommand>
    {
        private readonly List<MatchCommand> inputs = new List<MatchCommand>();
        private readonly List<MatchCommand> substitutions = new List<MatchCommand>();
        private readonly int[] changes = new int[2], windows = new int[2], lastCoachMinute = { -1, -1 };
        private readonly bool[,] used = new bool[2, 25];
        private int commandIndex;
        internal enum Response { Original, Protect, Attack, FinalPush }
        private readonly Response[] responses = new Response[2];
        private readonly TeamPlan[] previousPlans = new TeamPlan[2];

        public void Execute(MatchCommand command) => Queue(command);

        public void Queue(MatchCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (Finished || shootout || command.Tick < Tick || inputs.Count > 0 && inputs[inputs.Count - 1].Tick > command.Tick)
                throw new InvalidOperationException("Befehle müssen in zeitlicher Reihenfolge eintreffen.");
            inputs.Add(command.Copy());
        }

        internal int? CoachCheckMinute =>
            periodTicks > 0 && periodTicks % 1200 == 0 ? TacticalTick / 1200 : (int?)null;

        private void ApplyCommands()
        {
            if (shootout) return;
            while (commandIndex < inputs.Count && inputs[commandIndex].Tick == Tick)
            {
                var c = inputs[commandIndex++];
                if (c.Slot < 0)
                {
                    responses[c.Side] = Response.Original;
                    previousPlans[c.Side] = null;
                    ChangePlan(c.Side, c.Plan.Copy());
                }
                else substitutions.Add(c);
            }
            if (pending != Restart.None && substitutions.Count > 0) ProcessWindow();
            if (!(CoachCheckMinute is int minute)) return;
            for (int side = 0; side < 2; side++)
            {
                if (side == 0 ? !setup.HomeCoach : !setup.AwayCoach) continue;
                if (minute < 55 || minute == lastCoachMinute[side] || minute % 5 != 0) continue;
                lastCoachMinute[side] = minute;
                Adjust(side, minute);
            }
        }

        private void ChangePlan(int side, TeamPlan plan)
        {
            AccumulatePractice(side);
            if (combinationRunner?.Side == side) ResetCombination();
            plans[side] = plan;
            SetShape(side);
            Log(Players[side * 11], EventKind.Change, true);
        }

        private void Adjust(int side, int minute)
        {
            var philosophy = factory.World.Club(ClubId(side)).Philosophy;
            int style = philosophy == Philosophy.HighPress ? 1 : philosophy == Philosophy.Defence ? -1 : 0;
            var response = ResponseFor(score(side), minute, style);
            if (response != responses[side])
            {
                // Jede Anpassung bezieht sich auf die letzte Grundordnung.
                // Nach dem Ausgleich gilt wieder der Plan vor dem Rückstand.
                if (responses[side] == Response.Original) previousPlans[side] = plans[side];
                var plan = TacticalPlan(previousPlans[side], response, philosophy);
                responses[side] = response;
                ChangePlan(side, plan);
            }
            if (minute < 60 + style * 5 || changes[side] >= factory.MaxChanges || windows[side] >= factory.MaxWindows) return;
            int slot = -1, most = 0;
            for (int i = 1; i < 11; i++)
            {
                var p = Players[11 * side + i];
                if (p.Active && p.Fatigue > most) { slot = i; most = p.Fatigue; }
            }
            if (slot < 0 || most < 35 && minute < 70) return;
            var position = factory.Formations[plans[side].Formation][slot].Position;
            int choice = -1, best = -1;
            for (int j = 11; j < rosters[side].Length; j++)
            {
                if (used[side, j]) continue;
                var profile = factory.World.Person(rosters[side][j]).Profile;
                if (profile.PrimaryPosition == Position.Goalkeeper) continue;
                int fit = (int)profile.Suitability(position);
                int value = 50 * fit + profile.AbilityEstimate.Minimum + profile.Condition;
                if (value > best) { best = value; choice = j; }
            }
            if (choice >= 0) substitutions.Add(new MatchCommand(Tick, side, slot, choice));
        }

        internal static Response ResponseFor(int margin, int minute, int style)
        {
            if (margin > 0 && minute >= 80 + 5 * style) return Response.Protect;
            if (margin >= 0 || minute < 70 - 5 * style) return Response.Original;
            return minute >= 80 ? Response.FinalPush : Response.Attack;
        }

        internal static TeamPlan TacticalPlan(TeamPlan original, Response response, Philosophy philosophy)
        {
            var plan = original.Copy();
            if (response == Response.Original) return plan;
            if (response == Response.Protect)
            {
                plan.Mentality = philosophy == Philosophy.Defence ? 37 : 44;
                plan.TimeWasting = philosophy == Philosophy.Counter ? 58 : 70;
                return plan;
            }
            // Gegen hoch stehende Gegner bleiben Anspielstationen für den
            // Konter nötig. Die letzten Minuten erlauben grösseres Risiko.
            bool closing = response == Response.FinalPush;
            plan.Mentality = closing ? 77 : 61;
            plan.Press = philosophy == Philosophy.HighPress ? 75 : closing ? 65 : 57;
            plan.Tempo = Math.Max(plan.Tempo, closing ? 65 : 54);
            plan.Line = Math.Max(plan.Line, closing ? 63 : 53);
            plan.Risk = closing ? 73 : 60;
            plan.Formation = philosophy == Philosophy.HighPress ? 1 : 2;
            plan.TimeWasting = closing ? 15 : 35;
            return plan;
        }

        private readonly int[] lastStoppage = { -1, -1 };
        private void ProcessWindow()
        {
            foreach (var c in substitutions)
            {
                int side = c.Side, i = side * 11 + c.Slot;
                var old = Players[i];
                bool same = lastStoppage[side] == stoppage;
                if (!old.Active || c.Substitute >= rosters[side].Length || used[side, c.Substitute] ||
                    changes[side] >= factory.MaxChanges || !same && windows[side] >= factory.MaxWindows)
                {
                    Log(old, EventKind.Change, false);
                    continue;
                }
                int id = rosters[side][c.Substitute];
                var profile = factory.World.Person(id).Profile;
                if (old.Keeper != (profile.PrimaryPosition == Position.Goalkeeper))
                {
                    Log(old, EventKind.Change, false);
                    continue;
                }
                AccumulatePractice(side);
                if (combinationRunner?.Side == side) ResetCombination();
                EndRun(i);
                totals[side].Distance += old.Distance;
                Players[i] = new MatchPlayer(i, profile, id)
                {
                    X = old.X,
                    Y = old.Y,
                    TargetX = old.TargetX,
                    TargetY = old.TargetY,
                    Number = c.Substitute + 1,
                    FacingX = old.Direction * 1000,
                    Speed = old.Speed
                };
                Register(Players[i]);
                ApplyAwayConditions(Players[i]);
                SetShape(side);
                used[side, c.Substitute] = true;
                changes[side]++;
                if (!same)
                {
                    windows[side]++;
                    lastStoppage[side] = stoppage;
                    if (periodTicks > 0) wait += 300;
                }
                Log(old, EventKind.Change, true, target: id);
            }
            substitutions.Clear();
        }
    }
}
