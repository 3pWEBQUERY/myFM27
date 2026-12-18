using System;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    [Explicit("Diagnosewerkzeug, läuft nur auf ausdrücklichen Aufruf"), Category("Diagnose")]
    public sealed class StateTraceTests
    {
        [Test]
        public void State()
        {
            var teams = MatchKit.TopLeagueTeams();
            ulong seed = ulong.Parse(Environment.GetEnvironmentVariable("TRACE_SEED") ?? "1000");
            int from = int.Parse(Environment.GetEnvironmentVariable("TRACE_FROM") ?? "0"), to = int.Parse(Environment.GetEnvironmentVariable("TRACE_TO") ?? "600");
            int every = int.Parse(Environment.GetEnvironmentVariable("TRACE_EVERY") ?? "10");
            var engine = new MatchEngine(MatchKit.Rules, new MatchInput(seed, MatchKit.Side(teams[0]), MatchKit.Side(teams[3]), PitchState.Dry, false, 700, 150, null));
            while (engine.Tick < to && engine.Step())
            {
                if (engine.Tick < from || engine.Tick % every != 0) continue;
                var b = engine.Ball;
                string line = $"{engine.Tick,6} {engine.Phase,-8} own {engine.Owner,2} hold {engine.Holder,2} pos {engine.Possession,2} ball ({b.X / 2000,4},{b.Y / 2000,4},{b.Z / 200,3}) v({b.VX / 100,4},{b.VY / 100,4})";
                if (engine.Owner >= 0)
                {
                    var o = engine.Actors[engine.Owner];
                    line += $" owner ({o.X / 2000,4},{o.Y / 2000,4}) v({o.VX / 100},{o.VY / 100}) plan {o.Plan} ->({o.PlanX / 2000},{o.PlanY / 2000}) nt {o.NextTouch - engine.Tick} nd {o.NextDecision - engine.Tick} press {engine.NearestOpponent(o) / 2000}";
                }
                else
                {
                    for (int t = 0; t < 2; t++)
                    {
                        int c = engine.Teams[t].Chaser;
                        if (c < 0 || engine.Actors[c] == null) continue;
                        var a = engine.Actors[c];
                        line += $" | ch{t} #{c} ({a.X / 2000},{a.Y / 2000}) {a.Intent} nt {a.NextTouch - engine.Tick} off {a.Offside}";
                    }
                }
                TestContext.Progress.WriteLine(line);
            }
        }
    }
}
