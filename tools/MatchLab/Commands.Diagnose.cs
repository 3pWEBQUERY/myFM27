using System.Globalization;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Diagnose an einzelnen Partien: Stärken der Mannschaften, Ereignisspur und Statistik der Entscheidungen.
internal static partial class Commands
{
    private static Fixture FixtureOf(LabLeague league, Options options)
    {
        int round = options.Int("runde", 1, 1, 1000), game = options.Int("spiel", 1, 1, 100), index = 0;
        foreach (var fixture in league.Fixtures)
            if (fixture.Round == round && ++index == game) return fixture;
        throw new ArgumentException($"Runde {round} hat kein Spiel {game}.");
    }

    // Mannschaften einer Liga mit Stärke der Startelf, Formation und Anweisungen der KI.
    private static int Strengths(Options options, Output output)
    {
        var lab = Open(options);
        var league = lab.League(options.Text("liga") ?? Lab.AcceptanceLeague);
        output.Line($"Liga {league.Code} «{league.Name}» · Aufstellung durch die KI nach V10");
        var table = new TextTable("Nr", "Mannschaft", "Stärke", "Formation", "Anweisungen");
        for (int i = 0; i < league.TeamIds.Length; i++)
        {
            var side = league.Sides[i];
            var digits = new System.Text.StringBuilder();
            for (int k = 0; k < TeamInstructions.Count; k++) digits.Append(side.Instructions[(Instruction)k]);
            table.Add(league.TeamIds[i].ToString(CultureInfo.InvariantCulture), lab.TeamName(league.TeamIds[i]),
                F(side.StartingStrengthTenths / 10.0, "0.0"), side.Formation.Name, digits.ToString());
        }
        output.Block(table.ToString());
        output.Line("Anweisungen in der Reihenfolge Mentalität, Tempo, Passlänge, Breite, Aufbau, Zeitspiel, Pressinghöhe, Pressingstärke, Abwehrlinie, Härte.");
        return 0;
    }

    // Ereignisse eines Ausschnitts einer Laborpartie.
    private static int Trace(Options options, Output output)
    {
        var lab = Open(options);
        var league = lab.League(options.Text("liga") ?? Lab.AcceptanceLeague);
        int season = options.Int("saison", 1, 1, 1_000_000), from = options.Int("von", 0, 0, 120), seconds = options.Int("dauer", 60, 1, 7200);
        ulong seed = options.Seed("startwert", 1);
        var fixture = FixtureOf(league, options);
        var engine = new MatchEngine(lab.Rules, lab.Input(league, fixture, seed, season));
        while (!engine.Finished && engine.Minute < from) engine.Step();
        int first = engine.Events.Count, end = engine.Tick + seconds * Pitch.TicksPerSecond;
        while (!engine.Finished && engine.Tick < end) engine.Step();
        output.Line($"{league.Code} · Laborsaison {season} · Runde {fixture.Round} · {lab.TeamName(league.TeamIds[fixture.Home])} – {lab.TeamName(league.TeamIds[fixture.Away])} · "
            + $"ab Minute {from}, {seconds} s · Stand {engine.HomeGoals}:{engine.AwayGoals}");
        for (int i = first; i < engine.Events.Count; i++)
        {
            var e = engine.Events[i];
            output.Line(string.Create(CultureInfo.InvariantCulture,
                $"  Schritt {e.Tick,6}  {Recording.Describe(e),-46} Ort ({e.X / 20.0,6:0.0}/{e.Y / 20.0,6:0.0}) m  Ziel ({e.EndX / 20.0,6:0.0}/{e.EndY / 20.0,6:0.0}) m  Wert {e.Value}"));
        }
        return 0;
    }

    private sealed class ChoiceCounter : IMatchProbe
    {
        internal readonly SortedDictionary<string, int> Counts = new();
        internal long Options, Decisions;
        private static readonly string[] Plans = { "keine", "Pass", "Schuss", "Klärung", "Dribbling", "Halten" };

        public void Option(MatchEngine engine, Actor actor, PlanKind kind, PassKind pass, int receiver, int x, int y, int utility) => Options++;

        public void Chosen(MatchEngine engine, Actor actor, PlanKind kind, int x, int y, int utility)
        {
            Decisions++;
            int near = engine.NearestOpponent(actor) / Pitch.Metre;
            string key = (actor.Index == engine.Owner ? "am Ball  " : "direkt   ") + Plans[(int)kind].PadRight(10)
                + (near >= 4 ? "Gegner ab 4 m" : $"Gegner {near}–{near + 1} m");
            Counts[key] = Counts.TryGetValue(key, out int have) ? have + 1 : 1;
        }
    }

    // Was die Spieler am Ball wählen, nach Art der Aktion und Abstand des nächsten Gegners.
    private static int Choices(Options options, Output output)
    {
        var lab = Open(options);
        var league = lab.League(options.Text("liga") ?? Lab.AcceptanceLeague);
        int games = options.Int("partien", 4, 1, 380);
        ulong seed = options.Seed("startwert", 1);
        var counter = new ChoiceCounter();
        for (int g = 0; g < games; g++)
        {
            var engine = new MatchEngine(lab.Rules, lab.Input(league, league.Fixtures[g], seed, 1)) { Debug = counter };
            engine.Run();
        }
        output.Line($"Entscheidungen am Ball in {games} Partien der Liga {league.Code} · Basisstartwert {seed}");
        var table = new TextTable("Lage", "je Partie", "Anteil %");
        foreach (var pair in counter.Counts)
            table.Add(pair.Key, F(pair.Value / (double)games, "0.0"), F(100.0 * pair.Value / counter.Decisions, "0.0"));
        output.Block(table.ToString());
        output.Line($"{F(counter.Decisions / (double)games, "0")} Entscheidungen je Partie, im Mittel {F(counter.Options / (double)Math.Max(1, counter.Decisions), "0.0")} bewertete Optionen.");
        return 0;
    }
}
