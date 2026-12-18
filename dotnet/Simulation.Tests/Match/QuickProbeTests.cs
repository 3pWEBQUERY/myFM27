using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Eichung der Schnellsimulation an der Vollsimulation (ME-02): dieselben Paarungen der obersten Liga in beiden Verfahren.
    [Explicit("Diagnosewerkzeug, läuft nur auf ausdrücklichen Aufruf"), Category("Diagnose")]
    public sealed class QuickProbeTests
    {
        private const int Columns = 26;
        private static string PathOf() => Environment.GetEnvironmentVariable("QUICK_FILE") ?? Path.Combine(Path.GetTempPath(), "quick-full.csv");

        internal static (int Home, int Away)[] Pairings(int teams)
        {
            var list = new System.Collections.Generic.List<(int, int)>();
            for (int home = 0; home < teams; home++)
                for (int away = 0; away < teams; away++)
                    if (home != away) list.Add((home, away));
            return list.ToArray();
        }

        // Werte einer Partie: je Mannschaft Tore, Schüsse, aufs Tor, xG, Fouls, Gelb, Rot, Ecken, Abseits, Wechsel, Tore nach Standard, per Kopf.
        internal static int[] Row(MatchResult result, int penalties)
        {
            var row = new int[Columns];
            for (int side = 0; side < 2; side++)
            {
                var team = result[side];
                int at = side * 12;
                row[at] = team.Goals;
                row[at + 1] = team.Shots;
                row[at + 2] = team.ShotsOnTarget;
                row[at + 3] = team.ExpectedGoalsMillis;
                row[at + 4] = team.Fouls;
                row[at + 5] = team.Players.Sum(p => p.YellowCards);
                row[at + 6] = team.Players.Count(p => p.SentOff);
                row[at + 7] = team.Corners;
                row[at + 8] = team.Offsides;
                row[at + 9] = result.Substitutions.Count(change => change.Side == side);
                row[at + 10] = result.Goals.Count(goal => goal.Side == side && (goal.Kind & GoalKind.SetPiece) != 0);
                row[at + 11] = result.Goals.Count(goal => goal.Side == side && (goal.Kind & GoalKind.Header) != 0);
            }
            row[24] = result.Home.PossessionPermille;
            row[25] = penalties;
            return row;
        }

        [Test]
        public void Full()
        {
            var teams = MatchKit.TopLeagueTeams();
            var pairings = Pairings(teams.Length);
            int games = int.Parse(Environment.GetEnvironmentVariable("QUICK_GAMES") ?? pairings.Length.ToString());
            var lines = new string[games];
            Parallel.For(0, games, g =>
            {
                var (home, away) = pairings[g];
                var engine = MatchKit.Play(2000 + (ulong)g, MatchKit.Side(teams[home]), MatchKit.Side(teams[away]));
                var result = MatchResult.Of(engine, MatchKit.Rules);
                int penalties = result.Goals.Count(goal => (goal.Kind & GoalKind.Penalty) != 0);
                lines[g] = $"{home},{away}," + string.Join(",", Row(result, penalties));
            });
            File.WriteAllLines(PathOf(), lines);
            TestContext.Progress.WriteLine($"QUICK {games} Partien der Vollsimulation nach {PathOf()}");
        }

        [Test]
        public void Compare()
        {
            var teams = MatchKit.TopLeagueTeams();
            var sides = teams.Select(MatchKit.Side).ToArray();
            var full = File.ReadAllLines(PathOf()).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
            int repeats = int.Parse(Environment.GetEnvironmentVariable("QUICK_REPEATS") ?? "100");
            var quick = new long[full.Length][];
            var outcomes = new int[full.Length][];
            for (int g = 0; g < full.Length; g++) (quick[g], outcomes[g]) = (new long[Columns], new int[3]);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Parallel.For(0, full.Length, g =>
            {
                var sum = quick[g];
                var wins = outcomes[g];
                for (int r = 0; r < repeats; r++)
                {
                    var result = QuickMatch.Play(MatchKit.Rules, new MatchInput(900_000 + (ulong)(g * 1000 + r), sides[full[g][0]], sides[full[g][1]], PitchState.Dry, false, 700, 150));
                    var row = Row(result, result.Goals.Count(goal => (goal.Kind & GoalKind.Penalty) != 0));
                    for (int c = 0; c < Columns; c++) sum[c] += row[c];
                    wins[result.Winner < 0 ? 1 : result.Winner == 0 ? 0 : 2]++;
                }
            });
            double micros = watch.Elapsed.TotalMilliseconds * 1000 / (full.Length * repeats);
            string[] names = { "Tore", "Schüsse", "aufs Tor", "xG", "Fouls", "Gelb", "Rot", "Ecken", "Abseits", "Wechsel", "Tore n. Standard", "Kopfballtore" };
            double Full(int column) => full.Average(row => (double)row[2 + column]);
            double Quick(int column) => quick.Average(row => (double)row[column]) / repeats;
            for (int c = 0; c < 12; c++)
            {
                double scale = c == 3 ? 1000 : 1;
                TestContext.Progress.WriteLine($"QUICK {names[c],-17} voll {(Full(c) + Full(c + 12)) / scale,6:0.00}  schnell {(Quick(c) + Quick(c + 12)) / scale,6:0.00}  Heim voll {Full(c) / scale,6:0.00} schnell {Quick(c) / scale,6:0.00}");
            }
            TestContext.Progress.WriteLine($"QUICK Ballbesitz Heim voll {Full(24) / 10:0.0} %  schnell {Quick(24) / 10:0.0} %; Strafstosstore voll {Full(25):0.000} schnell {Quick(25):0.000}");
            double homeFull = full.Count(row => row[2] > row[14]) * 100.0 / full.Length, drawFull = full.Count(row => row[2] == row[14]) * 100.0 / full.Length;
            double homeQuick = outcomes.Sum(o => o[0]) * 100.0 / (full.Length * repeats), drawQuick = outcomes.Sum(o => o[1]) * 100.0 / (full.Length * repeats);
            TestContext.Progress.WriteLine($"QUICK Heimsieg/Remis/Auswärtssieg voll {homeFull:0.0}/{drawFull:0.0}/{100 - homeFull - drawFull:0.0}  schnell {homeQuick:0.0}/{drawQuick:0.0}/{100 - homeQuick - drawQuick:0.0}");
            // Je Mannschaft: Tordifferenz je Partie in beiden Verfahren und ihr Zusammenhang.
            var differenceFull = new double[teams.Length];
            var differenceQuick = new double[teams.Length];
            for (int g = 0; g < full.Length; g++)
            {
                int home = full[g][0], away = full[g][1];
                double df = full[g][2] - full[g][14], dq = (quick[g][0] - quick[g][12]) / (double)repeats;
                differenceFull[home] += df; differenceFull[away] -= df;
                differenceQuick[home] += dq; differenceQuick[away] -= dq;
            }
            int per = 2 * (teams.Length - 1);
            double meanFull = differenceFull.Average(), meanQuick = differenceQuick.Average();
            double cov = 0, varFull = 0, varQuick = 0;
            for (int t = 0; t < teams.Length; t++)
            {
                cov += (differenceFull[t] - meanFull) * (differenceQuick[t] - meanQuick);
                varFull += Math.Pow(differenceFull[t] - meanFull, 2);
                varQuick += Math.Pow(differenceQuick[t] - meanQuick, 2);
            }
            TestContext.Progress.WriteLine($"QUICK Tordifferenz je Mannschaft und Partie: Streuung voll {Math.Sqrt(varFull / teams.Length) / per:0.000} schnell {Math.Sqrt(varQuick / teams.Length) / per:0.000}, Korrelation {cov / Math.Sqrt(varFull * varQuick):0.00}, Steigung schnell je voll {cov / varFull:0.00}");
            var order = Enumerable.Range(0, teams.Length).OrderByDescending(t => differenceFull[t]).ToArray();
            TestContext.Progress.WriteLine("QUICK Tordifferenz je Partie, Mannschaften nach Vollsimulation geordnet: "
                + string.Join(" ", order.Select(t => $"{differenceFull[t] / per:+0.00;-0.00}/{differenceQuick[t] / per:+0.00;-0.00}")));
            TestContext.Progress.WriteLine(string.Create(CultureInfo.InvariantCulture, $"QUICK Rechenzeit {micros:0.0} µs je Partie auf {Environment.ProcessorCount} Kernen parallel"));
        }
    }
}
