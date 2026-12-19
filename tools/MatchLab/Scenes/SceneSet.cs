using System.Globalization;

namespace FootballLegacy.MatchLab;

// Ein Ausgang einer Szene mit seinem Korridor in Prozent der Versuche.
internal sealed record SceneOutcome(string Key, string Label, double Low, double High)
{
    internal string Range => Low == High ? Text(Low) : Text(Low) + "–" + Text(High);
    internal bool Holds(double share) => !double.IsNaN(share) && share >= Low && share <= High;
    internal static string Text(double value) => value.ToString("0.#", CultureInfo.InvariantCulture);
}

internal sealed record SceneSpec(int Number, string Title, List<SceneOutcome> Outcomes);

// Gemessener Anteil eines Ausgangs.
internal sealed record SceneRow(SceneSpec Scene, SceneOutcome Outcome, SceneCount Count)
{
    internal Estimate Share => Estimate.Share(Count.Hits, Count.Trials);
    internal bool Passed => Outcome.Holds(Share.Value);
}

// Szenendaten, Szenenlauf und Bericht nach ME-81 und V25.
internal static class SceneSet
{
    internal const int DefaultRuns = 2000;

    internal static List<SceneSpec> Load() => Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Lab", "Scenes.txt")));

    internal static List<SceneSpec> Parse(string text)
    {
        var scenes = new List<SceneSpec>();
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            var parts = line.Split('|');
            if (parts[0] == "Szene" && parts.Length == 3)
            {
                int number = int.Parse(parts[1], CultureInfo.InvariantCulture);
                if (number != scenes.Count + 1) throw new FormatException($"Szene {number} steht nicht an ihrem Platz.");
                if (parts[2].Length == 0) throw new FormatException($"Szene {number} hat keinen Titel.");
                scenes.Add(new SceneSpec(number, parts[2], new List<SceneOutcome>()));
            }
            else if (parts[0] == "Ausgang" && parts.Length == 6)
            {
                int number = int.Parse(parts[1], CultureInfo.InvariantCulture);
                if (number != scenes.Count) throw new FormatException($"Der Ausgang «{parts[2]}» gehört nicht zur Szene davor.");
                double low = double.Parse(parts[4], CultureInfo.InvariantCulture), high = double.Parse(parts[5], CultureInfo.InvariantCulture);
                if (low < 0 || high > 100 || low > high) throw new FormatException($"Der Korridor von «{parts[2]}» in Szene {number} ist ungültig.");
                var scene = scenes[^1];
                if (parts[2].Length == 0 || parts[3].Length == 0 || scene.Outcomes.Exists(o => o.Key == parts[2]))
                    throw new FormatException($"Der Ausgang «{parts[2]}» in Szene {number} ist leer oder doppelt.");
                scene.Outcomes.Add(new SceneOutcome(parts[2], parts[3], low, high));
            }
            else throw new FormatException($"Die Zeile «{line}» der Szenendaten ist ungültig.");
        }
        foreach (var scene in scenes)
            if (scene.Outcomes.Count == 0) throw new FormatException($"Szene {scene.Number} hat keinen Ausgang.");
        return scenes;
    }

    // Startwert eines Szenenlaufs aus Basisstartwert, Szene und Lauf.
    internal static ulong Seed(ulong baseSeed, int scene, int run) => Lab.Seed(baseSeed, 0, scene, run, 0);

    // Rechnet eine Szene mehrfach. Das Ergebnis hängt nur von Basisstartwert und Zahl der Läufe ab.
    internal static List<SceneCount> Run(Lab lab, SceneSides sides, SceneSpec spec, int runs, ulong baseSeed)
    {
        var total = new Dictionary<string, (long Hits, long Trials)>();
        Parallel.For(0, runs, lab.Parallel, () => new Dictionary<string, (long Hits, long Trials)>(), (run, _, local) =>
        {
            Catalogue.Scenes[spec.Number - 1](new SceneRun(lab, sides, Seed(baseSeed, spec.Number, run), local));
            return local;
        }, local =>
        {
            lock (total)
                foreach (var pair in local)
                {
                    total.TryGetValue(pair.Key, out var now);
                    total[pair.Key] = (now.Hits + pair.Value.Hits, now.Trials + pair.Value.Trials);
                }
        });
        foreach (string key in total.Keys)
            if (!spec.Outcomes.Exists(o => o.Key == key))
                throw new FormatException($"Szene {spec.Number} zählt den Ausgang «{key}», den die Szenendaten nicht kennen.");
        var counts = new List<SceneCount>();
        foreach (var outcome in spec.Outcomes)
        {
            total.TryGetValue(outcome.Key, out var count);
            counts.Add(new SceneCount(spec.Number, outcome.Key, count.Hits, count.Trials));
        }
        return counts;
    }

    internal static List<SceneRow> Rows(IReadOnlyList<SceneSpec> scenes, IReadOnlyList<SceneCount> counts)
    {
        var rows = new List<SceneRow>();
        foreach (var count in counts)
        {
            var scene = count.Scene >= 1 && count.Scene <= scenes.Count ? scenes[count.Scene - 1] : null;
            var outcome = scene?.Outcomes.Find(o => o.Key == count.Outcome);
            if (scene == null || outcome == null) throw new FormatException($"Die Szenendaten kennen «{count.Scene}|{count.Outcome}» nicht.");
            rows.Add(new SceneRow(scene, outcome, count));
        }
        return rows;
    }

    // Eine Szene ist bestanden, wenn jeder ihrer Anteile im Korridor liegt (V25).
    internal static bool Passed(IReadOnlyList<SceneRow> rows, int scene)
    {
        bool any = false;
        foreach (var row in rows)
            if (row.Scene.Number == scene)
            {
                if (!row.Passed) return false;
                any = true;
            }
        return any;
    }

    internal static List<int> Numbers(IReadOnlyList<SceneRow> rows)
    {
        var numbers = new List<int>();
        foreach (var row in rows)
            if (!numbers.Contains(row.Scene.Number)) numbers.Add(row.Scene.Number);
        return numbers;
    }

    internal static string Render(IReadOnlyList<SceneRow> rows)
    {
        var table = new TextTable("Nr", "Szene", "Ausgang", "Soll %", "Ist %", "±95 %", "Versuche", "Urteil", "Szene bestanden");
        int last = 0;
        foreach (var row in rows)
        {
            bool first = row.Scene.Number != last;
            last = row.Scene.Number;
            var share = row.Share;
            table.Add(first ? row.Scene.Number.ToString(CultureInfo.InvariantCulture) : "", first ? row.Scene.Title : "", row.Outcome.Label,
                row.Outcome.Range, double.IsNaN(share.Value) ? "–" : share.Value.ToString("0.0", CultureInfo.InvariantCulture),
                double.IsNaN(share.HalfWidth) ? "–" : share.HalfWidth.ToString("0.0", CultureInfo.InvariantCulture),
                row.Count.Trials.ToString(CultureInfo.InvariantCulture), row.Passed ? "bestanden" : "verfehlt",
                first ? Passed(rows, row.Scene.Number) ? "ja" : "nein" : "");
        }
        return table.ToString();
    }
}
