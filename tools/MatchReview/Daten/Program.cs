using System.Text.Json;
using FootballLegacy.MatchLab;
using FootballLegacy.Simulation;

try
{
    Export(args);
    return 0;
}
catch (Exception error)
{
    var cause = error is AggregateException group ? group.Flatten().InnerExceptions[0] : error;
    Console.Error.WriteLine($"Sichtung abgebrochen · {cause.Message}");
    return 1;
}

static void Check(bool valid, string message)
{
    if (!valid) throw new InvalidDataException(message);
}

static string Hash(string name) => LabRunner.Digest(File.ReadAllBytes(name));

static void Export(string[] args)
{
    Check(args.Length is 3 or 4, "Aufruf mit Messordner, Berichtsordner, neuer JSON-Datei und optional der Anzahl paralleler Aufträge.");
    var folder = Path.GetFullPath(args[0]);
    var report = Path.GetFullPath(args[1]);
    var destination = Path.GetFullPath(args[2]);
    int threads = args.Length == 4 ? int.Parse(args[3]) : 1;
    Check(threads > 0, "Mindestens ein Auftrag erforderlich.");
    Check(!Path.Exists(destination), "Die Ausgabedatei existiert bereits.");
    Directory.SetCurrentDirectory(folder); // Das Labor sucht die Eingabedaten relativ zum Messordner.
    foreach (var assembly in new[] { typeof(LabRunner).Assembly, typeof(MatchFactory).Assembly })
        Check(Hash(assembly.Location) == Hash(Path.GetFileName(assembly.Location)), "Die geladenen DLLs passen nicht zum Messordner.");

    var evaluation = RunFiles.Load(report);
    var run = evaluation.Run;
    Check(run.BuildSha256 == LabRunner.BuildDigest() && run.DataSha256 == LabRunner.DataDigest(), "Build oder Spieldaten weichen vom Lauf ab.");
    Check(evaluation.Evidence?.Observations == null, "Der Lauf enthält bereits Beobachtungen.");
    using var summary = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(report, "report.json")));
    var digest = evaluation.Report.RunSha256;
    Check(summary.RootElement.GetProperty("runSha256").GetString() == digest, "Die Prüfsumme des Berichts passt nicht zum Lauf.");

    var input = Path.Combine(report, "review.json");
    var bytes = File.ReadAllBytes(input);
    using var review = JsonDocument.Parse(bytes);
    var template = review.RootElement;
    Check(template.EnumerateObject().Count() == 2 && template.GetProperty("runSha256").GetString() == digest, "Fremde Vorlage.");
    var rows = template.GetProperty("observations");
    var points = Criteria.ReviewSample(run.Seed, run.Games.Length).ToArray();
    Check(rows.GetArrayLength() == 200 && points.Length == 200, "Genau 200 Sichtproben erforderlich.");
    for (int i = 0; i < points.Length; i++)
    {
        var row = rows[i];
        Check(row.EnumerateObject().Count() == 3
            && row.GetProperty("match").GetInt32() == points[i].Match
            && row.GetProperty("tick").GetInt32() == points[i].Tick
            && row.GetProperty("plausible").ValueKind == JsonValueKind.Null,
            $"Abweichende oder bereits bewertete Sichtprobe {i + 1}.");
    }
    Check(run.Games.All(g => g.TraceHash == g.FastTraceHash && g.Home.Goals == g.FastHome && g.Away.Goals == g.FastAway), "Unterschiedliche Voll- und Schnellläufe.");
    var world = new WorldGenerator(WorldRules.LoadDirectory(LabRunner.DirectoryName)).Generate(WorldStart.Standard);
    var factory = MatchFactory.FromWorld(world, LabRunner.DirectoryName);
    var scenes = new Scene[points.Length];
    var groups = Enumerable.Range(0, points.Length).GroupBy(i => points[i].Match).ToArray();
    Parallel.ForEach(groups, new ParallelOptions { MaxDegreeOfParallelism = threads }, group =>
    {
        var recorded = run.Games[group.Key];
        var f = recorded.Input;
        Check(f.Seed <= 9007199254740991UL, "Startwert ausserhalb der exakten Ganzzahlen in JavaScript.");
        var game = recorded.Start(factory);
        // Überlappende Sichtfenster teilen sich dieselben abgefragten Zustände.
        var cache = new Dictionary<int, Frame>();
        foreach (int i in group.OrderBy(i => points[i].Tick))
        {
            int tick = points[i].Tick;
            int first = Math.Max(0, tick - 80);
            var frames = new List<Frame>(161);
            for (int t = first; t <= tick + 80; t++)
            {
                if (!cache.TryGetValue(t, out var frame))
                {
                    while (game.Tick < t && !game.Finished) game.Step();
                    if (game.Tick != t) break;
                    var state = game.Query();
                    var players = state.Players.Select(p => new[] {
                        p.X, p.Y, p.Active ? p.Number : 0, p.PersonId,
                        world.Person(p.PersonId).Profile.PrimaryPosition == Position.Goalkeeper ? 1 : 0, p.TargetX, p.TargetY, p.Mark
                    }).ToArray();
                    frame = new Frame([state.BallX, state.BallY, state.BallZ],
                        [state.HomeGoals, state.AwayGoals], state.Owner,
                        [state.HomeOffsideX, state.AwayOffsideX], players);
                    cache.Add(t, frame);
                }
                frames.Add(frame);
            }
            Check(first + frames.Count > tick, $"Sichtprobe {i + 1} liegt hinter dem Spielende.");
            scenes[i] = new Scene(f.Seed, f.Home, f.Away, tick, first, recorded.TraceHash, frames);
        }
        var result = game.Run();
        recorded.CheckEnd(game);
        Check(result.TraceHash == recorded.TraceHash && result.Home.Goals == recorded.Home.Goals && result.Away.Goals == recorded.Away.Goals,
            $"Partie mit Index {group.Key} weicht vom aufgezeichneten Verlauf ab.");
    });

    Check(LabRunner.DataDigest() == run.DataSha256 && Hash(Path.Combine(report, "run.json")) == digest
        && Hash(input) == LabRunner.Digest(bytes), "Daten während des Exports verändert.");
    using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write))
        JsonSerializer.Serialize(output, new { review = template, run.BuildSha256, run.DataSha256, scenes },
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    Console.WriteLine($"Sichtproben {scenes.Length} · Partien {groups.Length} · Zustände {scenes.Sum(s => s.Frames.Count)} · Abweichungen 0 · Bewertungen 0");
    Console.WriteLine($"Lauf {digest}");
    Console.WriteLine($"Szenendatei {Hash(destination)}");
}

sealed record Frame(int[] Ball, int[] Score, int Owner, int[] Lines, int[][] Players);
sealed record Scene(ulong Seed, int Home, int Away, int Tick, int First, string TraceHash, List<Frame> Frames);

// Der Export wird gegen die beiden DLLs des jeweiligen Messordners kompiliert.
// Erst ab 4BX hat Game eigene Methoden. Nur älteren DLLs fehlen sie.
static class LegacyReplay
{
    public static MatchEngine Start(this Game game, MatchFactory factory)
    {
        if (typeof(Game).GetProperty("History") != null)
            throw new InvalidDataException("Das Labor kann gespeicherte Startzustände nicht wiederherstellen.");
        return factory.Create(game.Input.Seed, game.Input.Home, game.Input.Away);
    }

    public static void CheckEnd(this Game game, MatchEngine engine)
    {
        if (!engine.Finished || typeof(Game).GetProperty("History") != null)
            throw new InvalidDataException($"Endzustand für Startwert {game.Input.Seed} konnte nicht geprüft werden.");
    }
}
