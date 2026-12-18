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

        public void Execute(MatchCommand command) => Queue(command);

        public void Queue(MatchCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (Finished || shootout || command.Tick < Tick || inputs.Count > 0 && inputs[inputs.Count - 1].Tick > command.Tick)
                throw new InvalidOperationException("Befehle müssen in zeitlicher Reihenfolge eintreffen.");
            inputs.Add(command.Copy());
        }

        private void ApplyCommands()
        {
            if (shootout) return;
            while (commandIndex < inputs.Count && inputs[commandIndex].Tick == Tick)
            {
                var c = inputs[commandIndex++];
                if (c.Slot < 0) ChangePlan(c.Side, c.Plan.Copy());
                else substitutions.Add(c);
            }
            if (pending != Restart.None && substitutions.Count > 0) ProcessWindow();
            if (Tick == 0 || Tick % 1200 != 0) return;
            for (int side = 0; side < 2; side++)
            {
                if (side == 0 ? !setup.HomeCoach : !setup.AwayCoach) continue;
                int minute = (Period - 1) * 45 + periodTicks / 1200;
                if (minute < 55 || minute == lastCoachMinute[side] || minute % 5 != 0) continue;
                lastCoachMinute[side] = minute;
                Adjust(side, minute);
            }
        }

        private void ChangePlan(int side, TeamPlan plan)
        {
            plans[side] = plan;
            SetShape(side);
            Log(Players[side * 11], EventKind.Change, true);
        }

        private void Adjust(int side, int minute)
        {
            var plan = plans[side].Copy();
            int margin = score(side), style = (ClubId(side) % 3) - 1;
            if (margin < 0 && minute >= 65 - style * 5)
            {
                plan.Mentality = minute >= 80 ? 95 : 70;
                plan.Press = Math.Min(100, 71 + style * 10);
                plan.Risk = minute >= 80 ? 90 : 65;
                plan.Formation = style > 0 ? 1 : 2;
                plan.TimeWasting = 15;
                ChangePlan(side, plan);
            }
            else if (margin > 0 && minute >= 75 + style * 5)
            {
                plan.Mentality = 34 + style * 5;
                plan.TimeWasting = 85;
                plan.Formation = 0;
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
            int choice = -1, best = -1;
            for (int j = 11; j < rosters[side].Length; j++)
            {
                if (used[side, j]) continue;
                var profile = factory.World.Person(rosters[side][j]).Profile;
                if (profile.PrimaryPosition == Position.Goalkeeper) continue;
                int fit = (int)profile.Suitability(Players[side * 11 + slot].Profile.PrimaryPosition);
                int value = 50 * fit + profile.AbilityEstimate.Minimum + profile.Condition;
                if (value > best) { best = value; choice = j; }
            }
            if (choice >= 0) substitutions.Add(new MatchCommand(Tick, side, slot, choice));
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
