using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // KI-Trainer nach ME-71 und V10 sowie ME-73: offene Regeln, dieselben Eingriffe wie der Mensch, keine verdeckten Vorteile.
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchCoachTests
    {
        private const int Slots = FormationShape.Slots;
        private const int Games = 12;
        private static readonly int Minute = Pitch.TicksOfMinutes(1);

        // Eine Handlung eines KI-Trainers mit dem Spielstand und der Minute, in der sie fiel.
        private readonly struct Action
        {
            public readonly int Game, Tick, Side, Minute, Difference, Period;
            public readonly MatchEvent Event;
            public readonly int TimeWasting, Mentality;

            public Action(int game, MatchEngine engine, MatchEvent ev, int minute, int period)
            {
                (Game, Tick, Side, Minute, Period, Event) = (game, ev.Tick, ev.Side, minute, period, ev);
                Difference = engine.Teams[ev.Side].Goals - engine.Teams[1 - ev.Side].Goals;
                TimeWasting = engine.Teams[ev.Side].Ins[Instruction.TimeWasting];
                Mentality = engine.Teams[ev.Side].Ins[Instruction.Mentality];
            }
        }

        private sealed class Run
        {
            public MatchEngine[] Engines = new MatchEngine[Games];
            public List<Action>[] Actions = new List<Action>[Games];
        }

        private static int Offset(int period) => period <= 1 ? 0 : period == 2 ? 45 : period == 3 ? 90 : 105;

        // Zwölf Partien zweier Referenzmannschaften mit KI-Trainern, Schritt für Schritt mitgelesen.
        private static readonly Lazy<Run> watched = new Lazy<Run>(() =>
        {
            var run = new Run();
            System.Threading.Tasks.Parallel.For(0, Games, g =>
            {
                var engine = MatchKit.Engine(300 + (ulong)g, MatchKit.Reference(1, aiCoach: true), MatchKit.Reference(2, aiCoach: true), needsWinner: g >= 8);
                var actions = new List<Action>();
                int seen = engine.Events.Count;
                bool more = true;
                while (more)
                {
                    int period = engine.Period, start = engine.PeriodStart;
                    more = engine.Step();
                    for (; seen < engine.Events.Count; seen++)
                    {
                        var ev = engine.Events[seen];
                        if (ev.Type != MatchEventType.Tactic && ev.Type != MatchEventType.Substitution) continue;
                        // Die Minute gilt für die Halbzeit, in der die Handlung fiel, auch wenn sie in die Pause fällt.
                        actions.Add(new Action(g, engine, ev, Offset(period) + (ev.Tick - start) / Minute, period));
                    }
                }
                (run.Engines[g], run.Actions[g]) = (engine, actions);
            });
            return run;
        });

        private static int Shift(int difference, int minute)
        {
            var tactics = MatchKit.Rules.Tactics;
            return difference < 0 ? (minute >= tactics.ChaseHarderFromMinute ? 2 : minute >= tactics.ChaseFromMinute ? 1 : 0)
                : difference > 0 && minute >= tactics.ProtectFromMinute ? -1 : 0;
        }

        [Test]
        public void TheAiCoachChasesWhenBehindAndProtectsALateLead()
        {
            var tactics = MatchKit.Rules.Tactics;
            Assert.That((tactics.ChaseFromMinute, tactics.ChaseHarderFromMinute, tactics.ProtectFromMinute), Is.EqualTo((70, 80, 80)), "Die Zahlen aus V10 liegen als Daten vor.");
            var seen = new Dictionary<int, int>();
            foreach (var action in watched.Value.Actions.SelectMany(a => a).Where(a => a.Event.Type == MatchEventType.Tactic))
            {
                Assert.That(action.Event.Detail, Is.EqualTo((int)Instruction.Mentality), "Der KI-Trainer verstellt nur die Mentalität und das Zeitspiel.");
                int shift = Shift(action.Difference, action.Minute);
                string where = $"Partie {action.Game}, Minute {action.Minute}, Tordifferenz {action.Difference}";
                Assert.That(action.Event.Value, Is.EqualTo(2 + shift), where);
                Assert.That(action.Mentality, Is.EqualTo(2 + shift), where);
                Assert.That(action.TimeWasting, Is.EqualTo(shift < 0 ? 1 : 0), "Zeitspiel gilt genau bei später Führung. " + where);
                seen[shift] = seen.GetValueOrDefault(shift) + 1;
            }
            TestContext.Progress.WriteLine($"KI-Trainer in {Games} Partien: Mentalität +1 {seen.GetValueOrDefault(1)}-mal, +2 {seen.GetValueOrDefault(2)}-mal, "
                + $"-1 mit Zeitspiel {seen.GetValueOrDefault(-1)}-mal, zurück auf den Ausgangswert {seen.GetValueOrDefault(0)}-mal");
            Assert.That(seen.GetValueOrDefault(1), Is.GreaterThan(0), "Rückstand ab Minute 70: Mentalität +1.");
            Assert.That(seen.GetValueOrDefault(2), Is.GreaterThan(0), "Rückstand ab Minute 80: Mentalität +2.");
            Assert.That(seen.GetValueOrDefault(-1), Is.GreaterThan(0), "Führung ab Minute 80: Mentalität -1 und Zeitspiel.");
        }

        [Test]
        public void TheAiCoachReactsAtTheFirstStoppageAfterTheMinuteIsReached()
        {
            // Am Ende jeder Partie entspricht die Mentalität dem Stand der letzten Unterbrechung.
            int late = 0;
            for (int g = 0; g < Games; g++)
            {
                var engine = watched.Value.Engines[g];
                if (engine.Period > 2) continue;
                var stops = engine.Events.Where(e => e.Type == MatchEventType.KickOff || e.Type == MatchEventType.ThrowIn || e.Type == MatchEventType.GoalKick
                    || e.Type == MatchEventType.Corner || e.Type == MatchEventType.FreeKick).ToArray();
                int second = engine.Events.First(e => e.Type == MatchEventType.PeriodStart && e.Detail == 2).Tick;
                for (int side = 0; side < 2; side++)
                {
                    // Erste Unterbrechung nach Minute 80, vor der kein Tor mehr fällt: Dann steht der Endstand schon fest.
                    int lastGoal = engine.Events.Where(e => e.Type == MatchEventType.Goal).Select(e => e.Tick).DefaultIfEmpty(0).Max();
                    bool stopped = stops.Any(e => e.Tick > Math.Max(lastGoal, second + 36 * Minute));
                    if (!stopped) continue;
                    int difference = engine.Teams[side].Goals - engine.Teams[1 - side].Goals;
                    int expected = difference < 0 ? 4 : difference > 0 ? 1 : 2;
                    Assert.That(engine.Teams[side].Ins[Instruction.Mentality], Is.EqualTo(expected), $"Partie {g}, Seite {side}, Endstand {engine.HomeGoals}:{engine.AwayGoals}");
                    if (difference != 0) late++;
                }
            }
            Assert.That(late, Is.GreaterThan(4));
        }

        [Test]
        public void TheAiCoachReplacesTiredPlayersLikeForLikeFromMinuteSixty()
        {
            var tactics = MatchKit.Rules.Tactics;
            Assert.That((tactics.TiredFromMinute, tactics.Substitutions, tactics.Windows), Is.EqualTo((60, 5, 3)));
            int changes = 0, earliest = int.MaxValue, extra = 0;
            for (int g = 0; g < Games; g++)
            {
                var engine = watched.Value.Engines[g];
                foreach (var action in watched.Value.Actions[g].Where(a => a.Event.Type == MatchEventType.Substitution))
                {
                    var team = engine.Teams[action.Side];
                    var squad = team.Side.Squad;
                    int on = action.Event.Player, off = action.Event.Other, slot = action.Event.Detail;
                    string where = $"Partie {g}, Minute {action.Minute}";
                    Assert.That(action.Minute, Is.GreaterThanOrEqualTo(tactics.TiredFromMinute), "Gewechselt wird ab Minute 60. " + where);
                    Assert.That(slot, Is.GreaterThan(0), "Der Torhüter bleibt im Tor.");
                    Assert.That(squad[on].Profile.PrimaryPosition, Is.EqualTo(team.Formation.Positions[slot]), "Der Ersatz spielt auf seiner Hauptposition. " + where);
                    Assert.That(squad[on].Profile.PrimaryPosition, Is.EqualTo(squad[off].Profile.PrimaryPosition), where);
                    Assert.That(team.Lines[off].EnergyPermille, Is.LessThan(tactics.TiredBelowPermille), "Ausgewechselt wird nur, wer müde ist. " + where);
                    Assert.That(team.Lines[off].Started, Is.True);
                    changes++;
                    earliest = Math.Min(earliest, action.Minute);
                    if (action.Period >= 3) extra++;
                }
                for (int side = 0; side < 2; side++)
                {
                    bool extraTime = engine.Period >= 3;
                    Assert.That(engine.Teams[side].Subs, Is.LessThanOrEqualTo(tactics.Substitutions + (extraTime ? tactics.ExtraTimeSubstitutions : 0)));
                    Assert.That(engine.Teams[side].Windows, Is.LessThanOrEqualTo(tactics.Windows + (extraTime ? tactics.ExtraTimeWindows : 0)));
                }
            }
            TestContext.Progress.WriteLine($"KI-Trainer in {Games} Partien: {changes} Wechsel, der früheste in Minute {earliest}, {extra} in einer Verlängerung");
            Assert.That(changes, Is.GreaterThan(Games * 2), "Die KI-Trainer wechseln regelmässig.");
        }

        [Test]
        public void ATeamWithoutAnAiCoachIsLeftAlone()
        {
            var engine = MatchKit.Engine(300, MatchKit.Reference(1), MatchKit.Reference(2, aiCoach: true));
            engine.Run();
            Assert.That(engine.Count(MatchEventType.Substitution, 0) + engine.Count(MatchEventType.Tactic, 0), Is.EqualTo(0), "Ohne KI-Trainer geschieht nichts ohne Eingriff.");
            Assert.That(engine.Teams[0].Ins, Is.EqualTo(default(TeamInstructions)));
            Assert.That(engine.Count(MatchEventType.Substitution, 1) + engine.Count(MatchEventType.Tactic, 1), Is.GreaterThan(0));
        }

        [Test]
        public void TheAiCoachChangesNothingBeforeItsFirstAction()
        {
            // ME-73: Bis zur ersten Handlung eines KI-Trainers verläuft die Partie genau wie ohne KI-Trainer.
            for (int g = 0; g < 3; g++)
            {
                var with = watched.Value.Engines[g];
                int first = watched.Value.Actions[g].Min(a => a.Tick);
                var without = MatchKit.Engine(300 + (ulong)g, MatchKit.Reference(1), MatchKit.Reference(2));
                while (without.Tick < first && without.Step()) { }
                // Pässe und Schüsse erhalten ihren Ausgang nachträglich: verglichen wird bis 20 Sekunden vor der ersten Handlung.
                var expected = with.Events.TakeWhile(e => e.Tick < first - 400).ToArray();
                var actual = without.Events.TakeWhile(e => e.Tick < first - 400).ToArray();
                Assert.That(expected.Length, Is.GreaterThan(1500), "Die erste Handlung fällt erst spät in der Partie.");
                Assert.That(actual.SequenceEqual(expected), Is.True, $"Partie {g}: Die Ereignisse bis Schritt {first} stimmen überein.");
            }
        }

        [Test]
        public void AHumanCanDoEverythingTheAiCoachDoes()
        {
            // ME-73: Dieselben Schritte als Eingriffe eines Menschen ergeben dieselbe Partie. Der KI-Trainer hat keine eigenen Hebel.
            for (int g = 0; g < 4; g++)
            {
                var ai = watched.Value.Engines[g];
                var commands = new List<MatchCommand>();
                foreach (var action in watched.Value.Actions[g].OrderBy(a => a.Tick))
                {
                    if (action.Event.Type == MatchEventType.Substitution)
                        commands.Add(new MatchCommand(action.Tick, action.Side, MatchCommandType.Substitute, action.Event.Other, action.Event.Player));
                    else
                    {
                        commands.Add(new MatchCommand(action.Tick, action.Side, MatchCommandType.SetInstruction, (int)Instruction.Mentality, action.Event.Value));
                        commands.Add(new MatchCommand(action.Tick, action.Side, MatchCommandType.SetInstruction, (int)Instruction.TimeWasting, action.TimeWasting));
                    }
                }
                var human = MatchKit.Engine(300 + (ulong)g, MatchKit.Reference(1), MatchKit.Reference(2), commands: commands);
                human.Run();
                Assert.That((human.HomeGoals, human.AwayGoals), Is.EqualTo((ai.HomeGoals, ai.AwayGoals)), $"Partie {g}");
                var left = ai.Events.Where(e => e.Type != MatchEventType.Tactic).ToArray();
                var right = human.Events.Where(e => e.Type != MatchEventType.Tactic).ToArray();
                Assert.That(right.Length, Is.EqualTo(left.Length), $"Partie {g}");
                Assert.That(right.SequenceEqual(left), Is.True, $"Partie {g}: Alle Ereignisse ausser den Taktikmeldungen stimmen überein.");
            }
        }
    }
}
