using System;
using System.Diagnostics;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    [Explicit("Diagnosewerkzeug, läuft nur auf ausdrücklichen Aufruf"), Category("Diagnose")]
    public sealed class ProbeTests
    {
        [Test]
        public void Strengths()
        {
            foreach (int id in MatchKit.TopLeagueTeams())
            {
                var eleven = MatchKit.Side(id).Squad.Take(11).Select(p => p.Profile).ToArray();
                double Mean(PlayerAttribute a) => eleven.Skip(1).Average(p => p.Attribute(a));
                TestContext.Progress.WriteLine($"STAERKE {id} Stärke {eleven.Average(p => p.Ability):0.0} Abschluss {Mean(PlayerAttribute.Finishing):0.0} Passen {Mean(PlayerAttribute.Passing):0.0} Zweikampf {Mean(PlayerAttribute.Tackling):0.0} Tempo {Mean(PlayerAttribute.Pace):0.0} Antizipation {Mean(PlayerAttribute.Anticipation):0.0}");
            }
            var reference = MatchKit.Reference(1).Squad.Take(11).Select(p => p.Profile).ToArray();
            TestContext.Progress.WriteLine($"STAERKE Referenz Stärke {reference.Average(p => p.Ability):0.0} Abschluss {reference.Skip(1).Average(p => p.Attribute(PlayerAttribute.Finishing)):0.0} Passen {reference.Skip(1).Average(p => p.Attribute(PlayerAttribute.Passing)):0.0}");
        }

        [Test]
        public void Probe()
        {
            var teams = MatchKit.TopLeagueTeams();
            int games = int.Parse(Environment.GetEnvironmentVariable("PROBE_GAMES") ?? "4");
            var watch = Stopwatch.StartNew();
            var sum = new double[48];
            var detail = new System.Collections.Generic.SortedDictionary<string, int>();
            int homeWins = 0, draws = 0;
            var gate = new object();
            var slope = new double[3];
            var buckets = new double[4, 5];
            var table = new System.Collections.Generic.SortedDictionary<string, int[]>();
            System.Threading.Tasks.Parallel.For(0, games, g =>
            {
                bool reference = Environment.GetEnvironmentVariable("PROBE_REF") == "1";
                int awayIndex = (g * 7 + 3) % teams.Length == g % teams.Length ? (g + 1) % teams.Length : (g * 7 + 3) % teams.Length;
                string boost = Environment.GetEnvironmentVariable("PROBE_BOOST") ?? "";
                int by = int.Parse(Environment.GetEnvironmentVariable("PROBE_BY") ?? "3");
                PlayerProfile Boost(int slot, PlayerProfile profile)
                {
                    for (var a = PlayerAttribute.FirstTouch; a <= PlayerAttribute.SavingPenalties; a++)
                        if (profile.HasAttribute(a) && (boost == "all" || ("," + boost + ",").Contains("," + a + ",")))
                            profile = profile.With(a, Math.Clamp(profile.Attribute(a) + by, 1, 20));
                    return profile;
                }
                var orders = TeamInstructions.Balanced;
                foreach (string part in (Environment.GetEnvironmentVariable("PROBE_INS") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
                    orders = orders.With(Enum.Parse<Instruction>(part.Split('=')[0]), int.Parse(part.Split('=')[1]));
                string form = Environment.GetEnvironmentVariable("PROBE_FORM") ?? "4-4-2";
                var home = reference ? MatchKit.Reference(teams[g % teams.Length], form, orders, boost.Length > 0 ? Boost : null) : MatchKit.Side(teams[g % teams.Length]);
                var away = reference ? MatchKit.Reference(teams[awayIndex]) : MatchKit.Side(teams[awayIndex]);
                if (Environment.GetEnvironmentVariable("PROBE_AI") == "0")
                {
                    home = new MatchSide(home.TeamId, home.Formation, home.Roles, home.Instructions, home.Squad, false, MatchKit.Rules.Tactics);
                    away = new MatchSide(away.TeamId, away.Formation, away.Roles, away.Instructions, away.Squad, false, MatchKit.Rules.Tactics);
                }
                double gap = home.Squad.Take(11).Average(p => p.Profile.Ability) - away.Squad.Take(11).Average(p => p.Profile.Ability);
                var engine = MatchKit.Play(1000 + (ulong)g, home, away);
                var counts = engine.Events.GroupBy(e => e.Type).ToDictionary(x => x.Key, x => x.Count());
                int C(MatchEventType t) => counts.TryGetValue(t, out int n) ? n : 0;
                var t0 = engine.Teams[0]; var t1 = engine.Teams[1];
                double[] row =
                {
                    t0.Goals, t1.Goals, t0.Shots + t1.Shots, t0.OnTarget + t1.OnTarget, t0.PassesTried + t1.PassesTried, t0.PassesMade + t1.PassesMade,
                    t0.Fouls + t1.Fouls, t0.Yellows + t1.Yellows, t0.Reds + t1.Reds, t0.Corners + t1.Corners, t0.Offsides + t1.Offsides,
                    t0.Penalties + t1.Penalties, (engine.RegularDistance[0] + engine.RegularDistance[1]) / 20000.0 / 1000, engine.Tick / 1200.0,
                    C(MatchEventType.ThrowIn), C(MatchEventType.GoalKick), C(MatchEventType.FreeKick), C(MatchEventType.Tackle), C(MatchEventType.AerialDuel),
                    C(MatchEventType.Save), C(MatchEventType.Block), C(MatchEventType.Reception), C(MatchEventType.Interception), C(MatchEventType.Clearance),
                    C(MatchEventType.DropBall), C(MatchEventType.ShoulderDuel), C(MatchEventType.Run), C(MatchEventType.KeeperClaim), C(MatchEventType.TakeOn),
                    t0.PossessionTicks * 100.0 / Math.Max(1, t0.PossessionTicks + t1.PossessionTicks), t0.ShotsInBox + t1.ShotsInBox, (t0.XgMillis + t1.XgMillis) / 1000.0,
                    t0.HeadedGoals + t1.HeadedGoals, t0.SetPieceGoals + t1.SetPieceGoals, engine.Events.Count, (t0.PossessionTicks + t1.PossessionTicks) / 1200.0,
                    t0.Shots, t1.Shots, t0.PassesMade, t0.PassesTried, t1.PassesMade, t1.PassesTried,
                    t0.XgMillis / 1000.0, t1.XgMillis / 1000.0, t0.ShotsInBox, t1.ShotsInBox, t0.Goals, t1.Goals
                };
                lock (gate)
                {
                    if (t0.Goals > t1.Goals) homeWins++; else if (t0.Goals == t1.Goals) draws++;
                    for (int i = 0; i < row.Length; i++) sum[i] += row[i];
                    slope[0] += gap * gap; slope[1] += gap * (t0.Goals - t1.Goals); slope[2] += Math.Abs(t0.Goals - t1.Goals) >= 4 ? 1 : 0;
                    int bucket = Math.Min(3, (int)Math.Abs(gap) / 10);
                    int favour = (t0.Goals - t1.Goals) * (gap >= 0 ? 1 : -1);
                    buckets[bucket, 0]++; buckets[bucket, 1] += favour; buckets[bucket, 2] += Math.Abs(t0.Goals - t1.Goals) >= 4 ? 1 : 0;
                    buckets[bucket, 3] += favour > 0 ? 1 : 0; buckets[bucket, 4] += favour == 0 ? 1 : 0;
                    foreach (var (side, own, other) in new[] { (home, t0, t1), (away, t1, t0) })
                    {
                        string ins = string.Join("", Enumerable.Range(0, TeamInstructions.Count).Select(k => side.Instructions[(Instruction)k]));
                        string team = $"TEAM {side.TeamId} Stärke {side.Squad.Take(11).Average(p => p.Profile.Ability):000} {side.Formation.Name} {ins}";
                        if (!table.TryGetValue(team, out var line)) table[team] = line = new int[4];
                        line[0]++; line[1] += own.Goals; line[2] += other.Goals; line[3] += own.Shots - other.Shots;
                    }
                    string score = $"Ergebnis {t0.Goals}:{t1.Goals}";
                    detail[score] = detail.TryGetValue(score, out int seen) ? seen + 1 : 1;
                    foreach (var e in engine.Events)
                        if (e.Type == MatchEventType.Goal) { string slot = $"Torminute {e.Tick / 1200 / 15 * 15:00}"; detail[slot] = detail.TryGetValue(slot, out int s2) ? s2 + 1 : 1; }
                    for (int k = 1; k < engine.Events.Count; k++)
                    {
                        if (engine.Events[k].Type != MatchEventType.Corner) continue;
                        int b = k - 1;
                        while (b > 0 && (engine.Events[b].Type == MatchEventType.OutOfPlay || engine.Events[b].Type == MatchEventType.Run || engine.Events[b].Type == MatchEventType.Touch)) b--;
                        string source = $"Ecke nach {engine.Events[b].Type} {engine.Events[b].Outcome}";
                        detail[source] = detail.TryGetValue(source, out int had) ? had + 1 : 1;
                    }
                    MatchEvent last = default;
                    foreach (var e in engine.Events)
                    {
                        if (e.Type == MatchEventType.Shot)
                        {
                            string who = $"Schütze {(e.Side == 0 ? "H" : "A")} Platz {e.Player:00}";
                            detail[who] = detail.TryGetValue(who, out int w) ? w + 1 : 1;
                            string pre = $"Vor Schuss {(e.Side == 0 ? "H" : "A")} {last.Type} {(last.Type == MatchEventType.Pass ? ((PassKind)(last.Detail & 7)).ToString() : last.Outcome.ToString())}";
                            detail[pre] = detail.TryGetValue(pre, out int q) ? q + 1 : 1;
                        }
                        if (e.Type != MatchEventType.Run && e.Type != MatchEventType.Touch && e.Type != MatchEventType.Reception) last = e;
                        string? key = e.Type switch
                        {
                            MatchEventType.Tackle => $"Tackle {e.Outcome}",
                            MatchEventType.Card => $"Karte {(CardKind)e.Detail}",
                            MatchEventType.Foul => $"Foul d{e.Detail}",
                            MatchEventType.Shot => $"Schuss {e.Outcome} {(ShotKind)(e.Detail & 3)}",
                            MatchEventType.Pass => $"Pass {(PassKind)(e.Detail & 7)} {e.Outcome}",
                            MatchEventType.Goal => $"Tor d{e.Detail & 15}",
                            MatchEventType.Save => $"Parade {e.Outcome}",
                            MatchEventType.Run => $"Lauf {(RunKind)e.Detail}",
                            MatchEventType.Reception => $"Annahme {e.Outcome}",
                            MatchEventType.KeeperClaim => $"TW {e.Outcome} d{e.Detail}",
                            MatchEventType.ShoulderDuel => $"Schulter {e.Outcome} d{e.Detail}",
                            _ => null
                        };
                        if (key != null) detail[key] = detail.TryGetValue(key, out int have) ? have + 1 : 1;
                    }
                }
            });
            double n = games;
            TestContext.Progress.WriteLine($"KORRIDOR Heim-Auswärts {(sum[0] - sum[1]) / n:0.00} Tore, Schüsse {sum[36] / n:0.0}:{sum[37] / n:0.0}, im Strafraum {sum[44] / n:0.0}:{sum[45] / n:0.0}, xG {sum[42] / n:0.00}:{sum[43] / n:0.00}, Tore {sum[46] / n:0.00}:{sum[47] / n:0.00}, Pässe {sum[39] / n:0}:{sum[41] / n:0}, Passquote {sum[38] * 100 / Math.Max(1, sum[39]):0.0}:{sum[40] * 100 / Math.Max(1, sum[41]):0.0}%, Besitz {sum[29] / n:0}%");
            foreach (var row in table)
                TestContext.Progress.WriteLine($"{row.Key}: {row.Value[0]} Spiele, Tore {row.Value[1] * 1.0 / row.Value[0]:0.00}:{row.Value[2] * 1.0 / row.Value[0]:0.00}, Schussbilanz {row.Value[3] * 1.0 / row.Value[0]:0.0}");
            for (int b = 0; b < 4; b++)
                TestContext.Progress.WriteLine($"KORRIDOR Stärkeabstand {b * 10}+: {buckets[b, 0]:0} Spiele, Tordifferenz {buckets[b, 1] / Math.Max(1, buckets[b, 0]):0.00}, Favorit siegt {buckets[b, 3] * 100 / Math.Max(1, buckets[b, 0]):0}%, Remis {buckets[b, 4] * 100 / Math.Max(1, buckets[b, 0]):0}%, Kantersiege {buckets[b, 2] * 100 / Math.Max(1, buckets[b, 0]):0}%");
            TestContext.Progress.WriteLine($"Tordifferenz_je_10_Stärkepunkte {slope[1] / Math.Max(1, slope[0]) * 10:0.00}  Kantersiege {slope[2] * 100 / n:0}%");
            TestContext.Progress.WriteLine($"KORRIDOR Tore {(sum[0] + sum[1]) / n:0.00} (2.6-3.0) | H/U/A {homeWins * 100 / n:0}/{draws * 100 / n:0}/{(games - homeWins - draws) * 100 / n:0} (42-46/23-27/28-33) | Schüsse je Team {sum[2] / n / 2:0.0} (11-14) | aufs Tor {sum[3] * 100 / Math.Max(1, sum[2]):0}% (32-38)");
            TestContext.Progress.WriteLine($"KORRIDOR Passquote {sum[5] * 100 / Math.Max(1, sum[4]):0.0}% (78-86) | Fouls je Team {sum[6] / n / 2:0.0} (10-13) | Gelb {sum[7] / n:0.00} (3.5-4.5) | Rot {sum[8] / n:0.00} (0.15-0.25)");
            TestContext.Progress.WriteLine($"KORRIDOR Ecken je Team {sum[9] / n / 2:0.0} (4.5-5.5) | Elfmeter {sum[11] / n:0.00} (0.25-0.35) | Abseits je Team {sum[10] / n / 2:0.0} (1.5-2.5) | xG {sum[31] / n:0.00} | Pässe {sum[4] / n:0} | Tacklings {sum[17] / n:0} | Spielzeit {sum[35] / n:0.0}");
            string[] names = { "ToreH", "ToreA", "Schüsse", "aufsTor", "Pässe", "angekommen", "Fouls", "Gelb", "Rot", "Ecken", "Abseits", "Elfmeter", "km", "Minuten",
                "Einwürfe", "Abstösse", "Freistösse", "Tacklings", "Luftduelle", "Paraden", "Blocks", "Annahmen", "Abgefangen", "Klärungen", "SR-Ball", "Schulter",
                "Läufe", "TW-Fang", "Dribbling", "BesitzH%", "SchüsseBox", "xG", "Kopftore", "Standardtore", "Ereignisse", "Spielzeit" };
            for (int i = 0; i < names.Length; i++) TestContext.Progress.WriteLine($"{names[i],-14}{sum[i] / games,10:0.00}");
            foreach (var pair in detail) TestContext.Progress.WriteLine($"{pair.Key,-28}{pair.Value / (double)games,8:0.00}");
            TestContext.Progress.WriteLine($"Dauer_ms {watch.ElapsedMilliseconds / (double)games:0}");
        }
    }
}
namespace FootballLegacy.Simulation.Tests
{
    [Explicit("Diagnosewerkzeug, läuft nur auf ausdrücklichen Aufruf"), Category("Diagnose")]
    public sealed class TraceTests
    {
        [NUnit.Framework.Test]
        public void Trace()
        {
            var teams = MatchKit.TopLeagueTeams();
            ulong seed = ulong.Parse(System.Environment.GetEnvironmentVariable("TRACE_SEED") ?? "1000");
            int from = int.Parse(System.Environment.GetEnvironmentVariable("TRACE_FROM") ?? "0"), to = int.Parse(System.Environment.GetEnvironmentVariable("TRACE_TO") ?? "3600");
            var engine = MatchKit.Play(seed, MatchKit.Side(teams[0]), MatchKit.Side(teams[3]));
            foreach (var e in engine.Events)
            {
                if (e.Tick < from || e.Tick > to) continue;
                NUnit.Framework.TestContext.Progress.WriteLine($"{e.Tick,6} {e.Tick / 1200,3}' T{e.Side} #{e.Player,2}->{e.Other,3} {e.Type,-13} {e.Outcome,-10} d{e.Detail,2} ({e.X,4},{e.Y,4})->({e.EndX,4},{e.EndY,4}) v{e.Value}");
            }
        }
    }
}
