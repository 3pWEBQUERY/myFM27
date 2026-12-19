using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

internal static partial class Commands
{
    // ME-82: schreibt den 2D-Debugger als eigenständige HTML-Datei für einen Szenenlauf oder einen Ausschnitt einer Laborpartie.
    private static int Debugger(Options options, Output output)
    {
        var lab = Open(options);
        string target = options.Text("ziel") ?? throw new ArgumentException("Der Debugger braucht «--ziel Datei.html».");
        ulong seed = options.Seed("startwert", 1);
        var recording = Record(lab, options, seed);
        recording.State = $"Programm {lab.ProgramId} · Regeldaten {lab.RulesId}";
        string full = Path.GetFullPath(target), temporary = full + ".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(temporary, recording.ToHtml(lab.Rules));
        File.Move(temporary, full, true);
        output.Line($"2D-Debugger (ME-82): {recording.Title}");
        output.Line($"{recording.Frames} Rechenschritte, {F(recording.Frames / 20.0, "0.0")} s · Datei {full} · {new FileInfo(full).Length / 1024} KB");
        output.Line("Ebenen: Sichtfelder, bewertete Optionen, Laufziele, Deckungszuordnungen, Abseitslinien. Die Datei läuft ohne Netz im Browser.");
        return 0;
    }

    internal static Recording Record(Lab lab, Options options, ulong seed)
    {
        var recording = new Recording();
        int scene = options.Int("szene", 0, 0, Catalogue.Count);
        if (scene > 0)
        {
            int run = options.Int("lauf", 0, 0, 1_000_000);
            var spec = SceneSet.Load()[scene - 1];
            var counts = new Dictionary<string, (long Hits, long Trials)>();
            Catalogue.Scenes[scene - 1](new SceneRun(lab, new SceneSides(lab), SceneSet.Seed(seed, scene, run), counts) { Recording = recording });
            recording.Title = $"Szene {scene} «{spec.Title}» · Lauf {run} · Basisstartwert {seed}";
            return recording;
        }
        var league = lab.League(options.Text("liga") ?? Lab.AcceptanceLeague);
        int season = options.Int("saison", 1, 1, 1_000_000), round = options.Int("runde", 1, 1, 1000), game = options.Int("spiel", 1, 1, 100);
        int from = options.Int("von", 0, 0, 89), seconds = options.Int("dauer", 20, 1, 180);
        Fixture? found = null;
        int index = 0;
        foreach (var fixture in league.Fixtures)
            if (fixture.Round == round && ++index == game) found = fixture;
        if (found == null) throw new ArgumentException($"Runde {round} hat kein Spiel {game}.");
        var engine = new MatchEngine(lab.Rules, lab.Input(league, found.Value, seed, season));
        while (!engine.Finished && engine.Minute < from) engine.Step();
        recording.Attach(engine);
        for (int tick = 0; tick < seconds * Pitch.TicksPerSecond && !engine.Finished; tick++)
        {
            engine.Step();
            recording.Capture();
        }
        recording.Title = string.Create(CultureInfo.InvariantCulture,
            $"{league.Code} · Laborsaison {season} · Runde {round} · {lab.TeamName(league.TeamIds[found.Value.Home])} – {lab.TeamName(league.TeamIds[found.Value.Away])} · ab Minute {from} · Basisstartwert {seed}");
        return recording;
    }
}
