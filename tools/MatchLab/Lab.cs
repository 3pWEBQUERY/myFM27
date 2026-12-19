using System.Security.Cryptography;
using FootballLegacy.Simulation;
using FootballLegacy.Simulation.Match;

namespace FootballLegacy.MatchLab;

// Eine Paarung des festen Spielplans: Runde ab 1, Heim und Gast als Platz in der Liste der Liga.
internal readonly record struct Fixture(int Round, int Home, int Away);

// Eine Liga der Standardwelt mit ihren Aufstellungen und dem festen Spielplan einer Laborsaison (V15).
internal sealed class LabLeague
{
    internal string Code { get; }
    internal string Name { get; }
    internal int[] TeamIds { get; }
    internal MatchSide[] Sides { get; }
    internal Fixture[] Fixtures { get; }

    internal LabLeague(string code, string name, int[] teamIds, MatchSide[] sides)
    {
        (Code, Name, TeamIds, Sides) = (code, name, teamIds, sides);
        Fixtures = Schedule(teamIds.Length);
    }

    // Hin- und Rückrunde nach dem Kreisverfahren. Jede Mannschaft empfängt jede andere genau einmal.
    internal static Fixture[] Schedule(int teams)
    {
        if (teams < 2) throw new ArgumentOutOfRangeException(nameof(teams));
        int size = teams + (teams & 1), rounds = size - 1;
        var list = new List<Fixture>(teams * (teams - 1));
        for (int half = 0; half < 2; half++)
            for (int round = 0; round < rounds; round++)
                for (int i = 0; i < size / 2; i++)
                {
                    int a = i == 0 ? size - 1 : (round + i) % rounds, b = (round + rounds - i) % rounds;
                    // Bei ungerader Zahl hat die Mannschaft spielfrei, die auf den freien Platz trifft.
                    if (a >= teams || b >= teams) continue;
                    bool swap = ((round + i) & 1) == 1 ^ half == 1;
                    list.Add(new Fixture(half * rounds + round + 1, swap ? b : a, swap ? a : b));
                }
        return list.ToArray();
    }
}

// Gemeinsame Grundlage des Labors: Regeldaten, Standardwelt und die festen Eingaben der Laborpartien.
internal sealed class Lab
{
    internal const string AcceptanceLeague = "EN1";

    internal string DataPath { get; }
    internal MatchRules Rules { get; }
    internal World World { get; }
    // Laborwerte für den Heimvorteil nach ME-63, bis der Saisonbetrieb Zuschauer und Reisewege liefert.
    internal int CrowdPermille { get; init; } = 700;
    internal int TravelKm { get; init; } = 150;
    internal PitchState Pitch { get; init; } = PitchState.Dry;
    internal int Threads { get; init; } = Environment.ProcessorCount;

    private readonly Dictionary<string, LabLeague> leagues = new();
    private string? program;

    // Die Sperrliste der Namen zerlegt Umlaute und Akzente mit den Unicode-Daten der Laufzeit. Fehlen sie, zum Beispiel
    // im Invariant-Modus von .NET, entsteht eine andere Welt als im Spiel.
    internal static bool NormalizesUnicode => "é".Normalize(System.Text.NormalizationForm.FormD).Length == 2;

    internal Lab(string? dataPath = null)
    {
        if (!NormalizesUnicode)
            throw new InvalidOperationException("Die Laufzeit zerlegt Unicode-Zeichen nicht. Das Labor braucht dieselben Unicode-Regeln wie das Spiel.");
        DataPath = Path.GetFullPath(dataPath ?? Path.Combine(AppContext.BaseDirectory, "Data"));
        Rules = MatchRules.LoadDirectory(DataPath);
        World = new WorldGenerator(WorldRules.LoadDirectory(DataPath)).Generate(WorldStart.Standard);
    }

    internal PlayerRules Players => Rules.Players;
    internal ParallelOptions Parallel => new() { MaxDegreeOfParallelism = Math.Max(1, Threads) };

    // Kennung des geprüften Stands: Programm der Simulation und Regeldaten.
    internal string ProgramId => program ??= Hash(File.ReadAllBytes(typeof(MatchEngine).Assembly.Location));
    internal string RulesId => Rules.Fingerprint[..12];

    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes))[..12];

    internal IEnumerable<string> LeagueCodes()
    {
        foreach (var nation in World.Tables.Nations)
            foreach (var competition in World.Tables.Competitions)
                if (competition.NationId == nation.Id && competition.Format == CompetitionFormat.DoubleRoundRobin)
                    yield return nation.Code + competition.Tier;
    }

    // Liga nach Ländercode und Stufe, zum Beispiel «EN1». Die Aufstellung wählt die KI nach V10 aus dem
    // gespeicherten Startzustand der Kader. Müdigkeit, Sperren und Verletzungen werden nicht übertragen.
    internal LabLeague League(string code)
    {
        lock (leagues)
        {
            if (leagues.TryGetValue(code, out var known)) return known;
            var tables = World.Tables;
            Competition? found = null;
            foreach (var nation in tables.Nations)
                foreach (var competition in tables.Competitions)
                    if (competition.NationId == nation.Id && competition.Format == CompetitionFormat.DoubleRoundRobin
                        && nation.Code + competition.Tier == code) found = competition;
            if (found == null) throw new ArgumentException($"Die Liga «{code}» gibt es in der Standardwelt nicht.");
            var teams = new int[found.ClubIds.Count];
            var sides = new MatchSide[teams.Length];
            for (int i = 0; i < teams.Length; i++)
            {
                int club = found.ClubIds[i];
                teams[i] = Array.Find(tables.Teams, team => team.ClubId == club && !team.Reserve)!.Id;
                sides[i] = LineupBuilder.ForTeam(World, teams[i], Rules.Tactics);
            }
            return leagues[code] = new LabLeague(code, found.Name, teams, sides);
        }
    }

    // Name des Vereins einer Mannschaft der Standardwelt.
    internal string TeamName(int teamId)
    {
        var team = Array.Find(World.Tables.Teams, t => t.Id == teamId);
        var club = team == null ? null : Array.Find(World.Tables.Clubs, c => c.Id == team.ClubId);
        return club?.Name ?? "Mannschaft " + teamId;
    }

    // Startwert einer Laborpartie aus Basisstartwert, Saison, Runde und beiden Mannschaftsnummern (V15).
    internal static ulong Seed(ulong baseSeed, int season, int round, int homeTeamId, int awayTeamId)
    {
        ulong value = Mix(baseSeed);
        value = Mix(value ^ (ulong)season);
        value = Mix(value ^ (ulong)round);
        value = Mix(value ^ (ulong)homeTeamId);
        return Mix(value ^ (ulong)awayTeamId);
    }

    private static ulong Mix(ulong x)
    {
        x += 0x9E3779B97F4A7C15UL;
        x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
        x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
        return x ^ (x >> 31);
    }

    internal MatchInput Input(LabLeague league, Fixture fixture, ulong baseSeed, int season) =>
        Input(Seed(baseSeed, season, fixture.Round, league.TeamIds[fixture.Home], league.TeamIds[fixture.Away]),
            league.Sides[fixture.Home], league.Sides[fixture.Away]);

    internal MatchInput Input(ulong seed, MatchSide home, MatchSide away, bool needsWinner = false) =>
        new(seed, home, away, Pitch, needsWinner, CrowdPermille, TravelKm);

    internal MatchEngine Play(MatchInput input)
    {
        var engine = new MatchEngine(Rules, input);
        engine.Run();
        return engine;
    }

    // Mannschaft aus Referenzspielern nach V15: alle Attribute 12, schwacher Fuss 10, volle Kondition.
    internal MatchSide Reference(int teamId, string formation = "4-4-2", TeamInstructions instructions = default,
        Func<int, PlayerProfile, PlayerProfile>? change = null, bool aiCoach = false)
    {
        var shape = Rules.Tactics.Formation(formation);
        var squad = new List<MatchSquadPlayer>();
        for (int slot = 0; slot < FormationShape.Slots; slot++)
        {
            var profile = PlayerProfile.Reference(shape.Positions[slot], Players);
            squad.Add(new MatchSquadPlayer(teamId * 100 + slot, change?.Invoke(slot, profile) ?? profile));
        }
        for (int slot = 0; slot < 7; slot++)
            squad.Add(new MatchSquadPlayer(teamId * 100 + 20 + slot,
                PlayerProfile.Reference(shape.Positions[slot == 0 ? 0 : slot * 10 / 7 + 1], Players)));
        var roles = new BallRole[FormationShape.Slots];
        for (int slot = 0; slot < roles.Length; slot++) roles[slot] = Rules.Tactics.DefaultRole(shape.Positions[slot]);
        return new MatchSide(teamId, shape, roles, instructions, squad, aiCoach, Rules.Tactics);
    }

    // Kader einheitlicher Stärke aus dem Profilgenerator im 4-4-2, ausgewogen eingestellt (V19).
    internal MatchSide Generated(int teamId, int ability, ulong seed, string formation = "4-4-2",
        TeamInstructions instructions = default)
    {
        var shape = Rules.Tactics.Formation(formation);
        var random = new SimulationRandom(seed);
        var squad = new List<MatchSquadPlayer>();
        for (int slot = 0; slot < FormationShape.Slots; slot++)
            squad.Add(new MatchSquadPlayer(teamId * 100 + slot, PlayerProfile.Generate(random, shape.Positions[slot], ability, 25, Players)));
        for (int slot = 0; slot < 7; slot++)
            squad.Add(new MatchSquadPlayer(teamId * 100 + 20 + slot,
                PlayerProfile.Generate(random, shape.Positions[slot == 0 ? 0 : slot * 10 / 7 + 1], ability, 25, Players)));
        var roles = new BallRole[FormationShape.Slots];
        for (int slot = 0; slot < roles.Length; slot++) roles[slot] = Rules.Tactics.DefaultRole(shape.Positions[slot]);
        return new MatchSide(teamId, shape, roles, instructions, squad, false, Rules.Tactics);
    }
}
