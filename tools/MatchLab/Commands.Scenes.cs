using System.Globalization;

namespace FootballLegacy.MatchLab;

internal static partial class Commands
{
    // ME-81: die 30 Szenen nach V25 mit ihren tatsächlichen Verteilungen.
    private static int Scenes(Options options, Output output)
    {
        var lab = Open(options);
        int runs = options.Int("laeufe", SceneSet.DefaultRuns, 1, 1_000_000), trace = options.Int("spur", 0, 0, 50);
        ulong seed = options.Seed("startwert", 1);
        string? only = options.Text("nur"), runPath = options.Text("lauf"), wanted = options.Text("ausgang");
        var scenes = SceneSet.Load();
        if (scenes.Count != Catalogue.Count) throw new FormatException($"Die Szenendaten nennen {scenes.Count} statt {Catalogue.Count} Szenen.");
        var chosen = new List<SceneSpec>();
        if (only == null) chosen.AddRange(scenes);
        else
            foreach (string part in only.Split(','))
            {
                if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out int number) || number < 1 || number > scenes.Count)
                    throw new ArgumentException($"«{part}» ist keine Szene von 1 bis {scenes.Count}.");
                chosen.Add(scenes[number - 1]);
            }
        var sides = new SceneSides(lab);
        output.Line("Szenentests der Vollsimulation (ME-81, V25)");
        output.Line($"Stand: Programm {lab.ProgramId} · Regeldaten {lab.RulesId}");
        output.Line($"Eingaben: Referenzspieler nach V15 · trockener Platz · ohne Publikum und Anreise · {runs} Läufe je Szene · Basisstartwert {seed}");
        if (trace > 0)
        {
            // Mit --ausgang werden die ersten Läufe gesucht, die diesen Ausgang zählen, sonst die ersten Läufe überhaupt.
            foreach (var spec in chosen)
                for (int run = 0, shown = 0; shown < trace && run < (wanted == null ? trace : runs); run++)
                {
                    var counts = new Dictionary<string, (long Hits, long Trials)>();
                    var scene = new SceneRun(lab, sides, SceneSet.Seed(seed, spec.Number, run), counts);
                    Catalogue.Scenes[spec.Number - 1](scene);
                    if (wanted != null && !(counts.TryGetValue(wanted, out var hit) && hit.Hits > 0)) continue;
                    shown++;
                    output.Line();
                    output.Line($"Szene {spec.Number} «{spec.Title}» · Lauf {run}");
                    output.Block(scene.Stage!.Trace());
                    foreach (var pair in counts) output.Line($"  {pair.Key}: {pair.Value.Hits} von {pair.Value.Trials}");
                }
            return 0;
        }
        var clock = new Clock();
        var all = new List<SceneCount>();
        foreach (var spec in chosen)
        {
            all.AddRange(SceneSet.Run(lab, sides, spec, runs, seed));
            Output.Progress($"  Szene {spec.Number} von {scenes.Count} gerechnet");
        }
        var rows = SceneSet.Rows(scenes, all);
        int passed = 0;
        foreach (int number in SceneSet.Numbers(rows)) if (SceneSet.Passed(rows, number)) passed++;
        output.Line();
        output.Block(SceneSet.Render(rows));
        output.Line($"Bestanden: {passed} von {chosen.Count} Szenen.");
        output.Line($"Rechenzeit: {F(clock.Seconds, "0.0")} s auf {Math.Min(lab.Threads, Environment.ProcessorCount)} Kernen.");
        if (runPath != null)
        {
            var run = File.Exists(runPath) ? LabRun.Load(runPath) : LabRun.Start(lab, options.Text("name") ?? "Lauf");
            if (run["Programm"] != lab.ProgramId || run["Regeldaten"] != lab.RulesId)
                throw new ArgumentException("Der Lauf stammt von einem anderen Stand. Szenen gehören in einen Lauf desselben Stands.");
            run.Header["Szenenstartwert"] = seed.ToString(CultureInfo.InvariantCulture);
            run.Header["Szenenlaeufe"] = runs.ToString(CultureInfo.InvariantCulture);
            run.Scenes.RemoveAll(old => all.Exists(now => now.Scene == old.Scene));
            run.Scenes.AddRange(all);
            run.Scenes.Sort((a, b) => a.Scene.CompareTo(b.Scene));
            run.Save(runPath);
            Output.Progress("Lauf in " + Path.GetFullPath(runPath));
        }
        return passed == chosen.Count ? 0 : 1;
    }
}
