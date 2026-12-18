using System;
using System.Collections.Generic;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    [Explicit("Diagnosewerkzeug, läuft nur auf ausdrücklichen Aufruf"), Category("Diagnose")]
    public sealed class ChoiceProbeTests
    {
        private sealed class Counter : IMatchProbe
        {
            internal readonly SortedDictionary<string, int> Counts = new SortedDictionary<string, int>();
            internal int Show;
            public void Option(MatchEngine engine, Actor actor, PlanKind kind, PassKind pass, int receiver, int x, int y, int utility)
            {
                if (Show > 0 && actor.Index == engine.Owner && engine.NearestOpponent(actor) < 20000)
                    TestContext.Progress.WriteLine($"    Option {kind,-8} {pass,-8} an {receiver,2} ({x / 2000},{y / 2000}) Nutzen {utility}");
            }
            public void Chosen(MatchEngine engine, Actor actor, PlanKind kind, int x, int y, int utility)
            {
                int near = engine.NearestOpponent(actor) / 10000;
                if (Show > 0 && actor.Index == engine.Owner && near < 2)
                {
                    Show--;
                    TestContext.Progress.WriteLine($"Tick {engine.Tick} Spieler {actor.Index} bei ({actor.X / 2000},{actor.Y / 2000}) Ball ({engine.Ball.X / 2000},{engine.Ball.Y / 2000}) Dir {engine.Teams[actor.Team].Dir} wählt {kind} ({x / 2000},{y / 2000}) Nutzen {utility} Gegner {engine.NearestOpponent(actor) / 2000}");
                }
                string key = $"{(actor.Index == engine.Owner ? "am Ball" : "direkt ")} {kind,-8} Gegner {(near >= 8 ? ">4m" : near / 2 + "-" + (near / 2 + 1) + "m")}";
                Counts[key] = Counts.TryGetValue(key, out int have) ? have + 1 : 1;
            }
        }

        [Test]
        public void Choices()
        {
            var teams = MatchKit.TopLeagueTeams();
            var counter = new Counter { Show = int.Parse(Environment.GetEnvironmentVariable("SHOW") ?? "0") };
            int games = 4;
            for (int g = 0; g < games; g++)
            {
                var engine = new MatchEngine(MatchKit.Rules, new MatchInput(2000 + (ulong)g, MatchKit.Side(teams[g]), MatchKit.Side(teams[g + 5]), PitchState.Dry, false, 700, 150, null)) { Debug = counter };
                engine.Run();
            }
            foreach (var pair in counter.Counts) TestContext.Progress.WriteLine($"{pair.Key,-40}{pair.Value / (double)games,8:0.0}");
        }
    }
}
