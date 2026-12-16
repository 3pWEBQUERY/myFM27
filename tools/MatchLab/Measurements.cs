using System.Text.Json.Serialization;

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
    string TraceHash, string FastTraceHash);

public sealed record Scenario(int Id, string Name, string Outcome, ulong FirstSeed, int Trials,
    int Successes, decimal Minimum, decimal Maximum, bool Passed, ulong? FirstHitSeed, ulong? FirstMissSeed);

public sealed record StrengthProbe(Fixture Input, int HomeStrength, int AwayStrength, int HomeGoals, int AwayGoals);

public sealed record Run(string BuildSha256, string DataSha256, string Platform, ulong Seed, int Threads,
    long MatchMilliseconds, long SceneMilliseconds, long ProbeMilliseconds, Game[] Games,
    Scenario[] Scenes, StrengthProbe[] StrengthProbes);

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
