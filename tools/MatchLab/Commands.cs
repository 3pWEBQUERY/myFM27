using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

internal static partial class Commands
{
    internal static int Run(string command, Options options, Output output) => command switch
    {
        "masse" => Mass(options, output),
        "vergleich" => Compare(options, output),
        "szenen" => Scenes(options, output),
        "debugger" => Debugger(options, output),
        "pruefsummen" => Checksums(options, output),
        "build" => Build(options, output),
        "kurve" => Curve(options, output),
        "staerken" => Strengths(options, output),
        "spur" => Trace(options, output),
        "optionen" => Choices(options, output),
        _ => throw new ArgumentException($"Den Befehl «{command}» gibt es nicht. «lab hilfe» zeigt alle Befehle.")
    };

    private static string F(double value, string format = "0.00") => value.ToString(format, CultureInfo.InvariantCulture);

    private static Lab Open(Options options) => new(options.Text("daten"))
    {
        CrowdPermille = options.Int("auslastung", 700, 0, 1000),
        TravelKm = options.Int("anreise", 150, 0, 5000),
        Threads = options.Int("kerne", Environment.ProcessorCount, 1, 1024)
    };

    private static void Head(Lab lab, Output output, string title)
    {
        output.Line(title);
        output.Line($"Stand: Programm {lab.ProgramId} · Regeldaten {lab.RulesId} · Standardwelt {lab.World.Fingerprint()[..12]}");
        output.Line($"Eingaben: Auslastung {lab.CrowdPermille} ‰ · Anreise {lab.TravelKm} km · Platz trocken · Aufstellung und Wechsel durch die KI nach V10");
    }

    private static Action<int, int> Progress(string what)
    {
        int last = -1;
        var gate = new object();
        return (done, total) =>
        {
            int tenth = done * 10 / total;
            lock (gate)
            {
                if (tenth <= last) return;
                last = tenth;
            }
            Output.Progress($"  {what}: {done} von {total}");
        };
    }

    // ME-80: Laborsaisons einer Liga mit Bericht über Soll, Ist und Abweichung.
    private static int Mass(Options options, Output output)
    {
        var lab = Open(options);
        string code = options.Text("liga") ?? Lab.AcceptanceLeague;
        int seasons = options.Int("saisons", 1, 1, 5000), first = options.Int("erste", 1, 1, 1_000_000);
        int limit = options.Int("partien", int.MaxValue, 1);
        ulong seed = options.Seed("startwert", 1);
        bool teams = options.Flag("mannschaften");
        string? runPath = options.Text("lauf");
        var targets = Targets.Load();
        var codes = code == "alle" ? new List<string>(lab.LeagueCodes()) : new List<string> { code };
        if (runPath != null && codes.Count != 1) throw new ArgumentException("Ein Lauf lässt sich nur für eine einzelne Liga speichern.");
        Head(lab, output, "Massensimulation der Vollsimulation (ME-80)");
        int failed = 0;
        foreach (string leagueCode in codes)
        {
            var league = lab.League(leagueCode);
            var clock = new Clock();
            var samples = MassRun.Play(lab, league, seed, first, seasons, Progress(leagueCode), limit);
            double seconds = clock.Seconds;
            var rows = MassReport.Rows(samples, targets);
            output.Line();
            output.Line($"Liga {leagueCode} «{league.Name}» · {league.TeamIds.Length} Mannschaften · {samples.Length} Partien · "
                + $"Laborsaison {first}{(seasons > 1 ? "–" + (first + seasons - 1) : "")} · Basisstartwert {seed}");
            output.Block(MassReport.Render(rows));
            int passed = MassReport.Passed(rows);
            failed += rows.Count - passed;
            output.Line($"Bestanden: {passed} von {rows.Count} Zielwerten.");
            output.Block(MassRun.Extras(samples));
            if (teams)
            {
                output.Line();
                output.Block(MassRun.Teams(league, samples));
            }
            int cores = Math.Min(lab.Threads, Environment.ProcessorCount);
            output.Line($"Rechenzeit: {F(seconds, "0.0")} s auf {cores} Kernen, {F(seconds * cores / samples.Length)} Kernsekunden je Partie.");
            if (runPath != null)
            {
                var run = LabRun.Start(lab, options.Text("name") ?? "Lauf");
                run.Header["Liga"] = leagueCode;
                run.Header["Basisstartwert"] = seed.ToString(CultureInfo.InvariantCulture);
                run.Header["Erste"] = first.ToString(CultureInfo.InvariantCulture);
                run.Samples.AddRange(samples);
                run.Save(runPath);
                Output.Progress("Lauf in " + Path.GetFullPath(runPath));
            }
        }
        return failed == 0 ? 0 : 1;
    }
}
