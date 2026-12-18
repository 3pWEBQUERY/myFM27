using System.Text;
using System.Text.Json.Serialization;
using FootballLegacy.Simulation;

namespace FootballLegacy.MatchLab;

// Hin- und Rückrunde nur für das Labor. Kein Zugriff auf den Karrierekalender.
public sealed record Fixture(int Home, int Away, ulong Seed)
{
    public const int Teams = 12;
    public const int PerSeason = Teams * (Teams - 1);

    public static Fixture At(ulong firstSeed, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        int firstLeg = index % (PerSeason / 2);
        int round = firstLeg / (Teams / 2);
        int offset = firstLeg % (Teams / 2);
        int home = offset == 0 ? Teams : 1 + (round + offset) % (Teams - 1);
        int away = 1 + (round - offset + Teams - 1) % (Teams - 1);
        bool reverse = index % PerSeason >= PerSeason / 2;
        if (reverse != (round % 2 == 1))
            (home, away) = (away, home);
        return new Fixture(home, away, unchecked(firstSeed + (ulong)index));
    }
}

public sealed record Side(
    int Goals, int Shots, int OnTarget, int Passes, int Completed, int Fouls,
    int Yellow, int Red, int Corners, int Penalties, int Offsides, int SecondHalfGoals,
    int BoxShots, int XgMilli, int SetPieceGoals, int PenaltyGoals, int HeaderGoals,
    long Distance, int Strength, string[] Patterns);

public sealed record Game(Fixture Input, Side Home, Side Away, int FastHome, int FastAway,
    string TraceHash, string FastTraceHash,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] GameHistory? History = null)
{
    public MatchEngine Start(MatchFactory factory) =>
        factory.Create(History?.ReadSetup(this) ?? new MatchSetup(Input.Seed, Input.Home, Input.Away));

    public void CheckEnd(MatchEngine engine)
    {
        if (History != null && (engine.NextHistory(0).ToString() != History.HomeAfter ||
                                engine.NextHistory(1).ToString() != History.AwayAfter))
            throw new InvalidDataException($"Abweichender taktischer Folgezustand bei Startwert {Input.Seed}.");
    }
}

// Die Prüfsumme bindet auch den letzten Folgezustand einer Saison an Paarung und beide Verläufe.
public sealed record GameHistory(string HomeBefore, string AwayBefore, string HomeAfter, string AwayAfter, string Digest)
{
    public static GameHistory Create(Game game, string homeBefore, string awayBefore, string homeAfter, string awayAfter)
    {
        var f = game.Input;
        var text = FormattableString.Invariant(
            $"series-v1\n{f.Seed}\n{f.Home}\n{f.Away}\n{game.TraceHash}\n{game.FastTraceHash}\n{homeBefore}\n{awayBefore}\n{homeAfter}\n{awayAfter}");
        return new GameHistory(homeBefore, awayBefore, homeAfter, awayAfter, LabRunner.Digest(Encoding.UTF8.GetBytes(text)));
    }

    internal MatchSetup ReadSetup(Game game)
    {
        var f = game.Input;
        if (HomeBefore == null || AwayBefore == null || string.IsNullOrEmpty(HomeAfter) || string.IsNullOrEmpty(AwayAfter)
            || this != Create(game, HomeBefore, AwayBefore, HomeAfter, AwayAfter))
            throw new InvalidDataException($"Ungesicherte taktische Erinnerung bei Startwert {f.Seed}.");

        static TacticalHistory Read(string text, int club)
        {
            var history = TacticalHistory.Parse(text);
            history.CheckClub(club);
            if (history.ToString() != text) throw new InvalidDataException("Nicht kanonische taktische Erinnerung.");
            return history;
        }

        try
        {
            Read(HomeAfter, f.Home);
            Read(AwayAfter, f.Away);
            return new MatchSetup(f.Seed, f.Home, f.Away)
            {
                HomeHistory = Read(HomeBefore, f.Home),
                AwayHistory = Read(AwayBefore, f.Away)
            };
        }
        catch (ArgumentException error)
        {
            throw new InvalidDataException($"Ungültige taktische Erinnerung bei Startwert {f.Seed}.", error);
        }
    }
}

public sealed record Scenario(int Id, string Name, string Outcome, ulong FirstSeed, int Trials,
    int Successes, decimal Minimum, decimal Maximum, bool Passed, ulong? FirstHitSeed, ulong? FirstMissSeed);

public sealed record StrengthProbe(Fixture Input, int HomeStrength, int AwayStrength, int HomeGoals, int AwayGoals);

public sealed record Run(string BuildSha256, string DataSha256, string Platform, ulong Seed, int Threads,
    long MatchMilliseconds, long SceneMilliseconds, long ProbeMilliseconds, Game[] Games,
    Scenario[] Scenes, StrengthProbe[] StrengthProbes,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool TacticalMemory = false);

public sealed record Effect(
    [property: JsonRequired] string Name,
    [property: JsonRequired] int Trials,
    [property: JsonRequired] decimal Change,
    [property: JsonRequired] decimal UnrelatedChange);

public sealed record Strategy(
    [property: JsonRequired] string Name,
    [property: JsonRequired] int Trials,
    [property: JsonRequired] int Wins);

public sealed record Observation(
    [property: JsonRequired] int Match,
    [property: JsonRequired] int Tick,
    [property: JsonRequired] bool Plausible);

public sealed record Evidence(
    [property: JsonRequired] string RunSha256,
    Effect[]? Attributes = null, Effect[]? Instructions = null,
    Strategy[]? Tactics = null, Observation[]? Observations = null, Pressing? Pressing = null)
{
    public Evidence WithEffects((Effect[] Attributes, Effect[] Instructions) effects) =>
        this with { Attributes = effects.Attributes, Instructions = effects.Instructions };
}

// Fehlende Messwerte sind nicht mit der Zahl null gleichzusetzen.
public sealed record Criterion(string Key, string Name, string Unit, decimal? Min, decimal? Max,
    decimal? Actual, string Detail = "", bool Complete = true)
{
    public decimal? Deviation => Actual == null ? null
        : Actual < Min ? Actual - Min : Actual > Max ? Actual - Max : 0m;
    public bool Passed => Complete && Deviation == 0m;
    public string Status => Passed ? "erfüllt" : !Complete || !Actual.HasValue ? "offen" : "verfehlt";
}

public sealed record Report(string RunSha256, Criterion[] Criteria)
{
    public bool Passed => Criteria.Length > 0 && Criteria.All(x => x.Passed);
}
