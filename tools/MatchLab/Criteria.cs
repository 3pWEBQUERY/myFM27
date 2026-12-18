using FootballLegacy.Simulation;

namespace FootballLegacy.MatchLab;

public static class Criteria
{
    public const int MinimumGames = 10_000;
    public const int MinimumTrials = 100;
    public const int RequiredScenes = 30;
    public const int ReviewCount = 200;
    public static readonly int[] StrengthLimits = { 5, 10, 20, 35, 199 };

    public static Report Evaluate(Run run, string digest, Evidence? evidence = null)
    {
        if (evidence != null && digest != evidence.RunSha256)
            throw new InvalidDataException("Die Zusatznachweise beziehen sich auf einen anderen Lauf.");
        var checks = MatchStatistics(run.Games)
            .Concat(Distributions(run.Scenes))
            .Concat(StrengthCurve(run))
            .Concat(AdditionalChecks(run, evidence));
        return new Report(digest, checks.ToArray());
    }

    private static decimal? Percent(long count, long total) => total == 0 ? null : 100m * count / total;

    public static IEnumerable<Criterion> MatchStatistics(Game[] games)
    {
        int n = games.Length;
        if (n == 0) throw new InvalidDataException("Keine Partien im Lauf.");
        decimal teams = 2m * n;
        long Sum(Func<Side, long> measure) => games.Sum(g => measure(g.Home) + measure(g.Away));
        long shots = Sum(s => s.Shots), goals = Sum(s => s.Goals), penalties = Sum(s => s.Penalties);
        int home = games.Count(g => g.Home.Goals > g.Away.Goals);
        int away = games.Count(g => g.Home.Goals < g.Away.Goals);
        int draw = n - home - away;
        int quickHome = games.Count(g => g.FastHome > g.FastAway);
        int quickAway = games.Count(g => g.FastHome < g.FastAway);
        int quickDraw = n - quickHome - quickAway;
        long quickGoals = games.Sum(g => (long)g.FastHome + g.FastAway);
        yield return new("games", "Partien der obersten Liga", "", MinimumGames, null, n);
        yield return new("goals", "Tore je Partie", "", 2.6m, 3, (decimal)goals / n);
        yield return new("home", "Heimsiege", "%", 42, 46, Percent(home, n));
        yield return new("draw", "Unentschieden", "%", 23, 27, Percent(draw, n));
        yield return new("away", "Auswärtssiege", "%", 28, 33, Percent(away, n));
        yield return new("shots", "Schüsse je Team", "", 11, 14, shots / teams);
        yield return new("onTarget", "Schüsse aufs Tor", "%", 32, 38, Percent(Sum(s => s.OnTarget), shots));
        yield return new("passes", "Passquote", "%", 78, 86, Percent(Sum(s => s.Completed), Sum(s => s.Passes)));
        yield return new("fouls", "Fouls je Team", "", 10, 13, Sum(s => s.Fouls) / teams);
        yield return new("yellow", "Gelbe Karten je Partie", "", 3.5m, 4.5m, (decimal)Sum(s => s.Yellow) / n);
        yield return new("red", "Rote Karten je Partie", "", 0.15m, 0.25m, (decimal)Sum(s => s.Red) / n);
        yield return new("corners", "Ecken je Team", "", 4.5m, 5.5m, Sum(s => s.Corners) / teams);
        yield return new("penalties", "Strafstösse je Partie", "", 0.25m, 0.35m, (decimal)penalties / n);
        yield return new("offsides", "Abseits je Team", "", 1.5m, 2.5m, Sum(s => s.Offsides) / teams);
        yield return new("scoreless", "Partien ohne Tore", "%", 6, 9,
            Percent(games.Count(g => g.Home.Goals + g.Away.Goals == 0), n));
        yield return new("secondHalf", "Tore in der zweiten Halbzeit", "%", 53, 57, Percent(Sum(s => s.SecondHalfGoals), goals));
        yield return new("box", "Schüsse aus dem Strafraum", "%", 55, 65, Percent(Sum(s => s.BoxShots), shots));
        yield return new("xg", "Erwartete Tore je Schuss", "", 0.09m, 0.12m,
            shots == 0 ? null : Sum(s => s.XgMilli) / (1000m * shots));
        yield return new("setPieces", "Standardtore inkl. Strafstösse", "%", 25, 32, Percent(Sum(s => s.SetPieceGoals), goals));
        yield return new("converted", "Verwandelte Strafstösse", "%", 74, 80, Percent(Sum(s => s.PenaltyGoals), penalties));
        yield return new("headers", "Kopfballtore", "%", 14, 20, Percent(Sum(s => s.HeaderGoals), goals));
        yield return new("distance", "Laufleistung je Team", "km", 105, 116, Sum(s => s.Distance) / (1_000_000m * teams));
        yield return Patterns(games);
        yield return new("deltaGoals", "Voll / schnell · Tore je Partie", "", 0, 0.05m,
            Math.Abs(goals - quickGoals) / (decimal)n, $"{goals} / {quickGoals} Tore");
        yield return Delta("deltaHome", "Heimsiege", home, quickHome);
        yield return Delta("deltaDraw", "Unentschieden", draw, quickDraw);
        yield return Delta("deltaAway", "Auswärtssiege", away, quickAway);
        yield return new("trace", "Abweichende Verläufe oder Ergebnisse voll / schnell", "", 0, 0,
            games.Count(g => g.TraceHash != g.FastTraceHash || g.Home.Goals != g.FastHome || g.Away.Goals != g.FastAway));

        Criterion Delta(string key, string label, int regular, int quick) =>
            new(key, $"Voll / schnell · {label}", "Prozentpunkte", 0, 1,
                Percent(Math.Abs(regular - quick), n), $"{regular} / {quick} von je {n}");
    }

    private static Criterion Patterns(Game[] games)
    {
        int completeSeasons = games.Length / Fixture.PerSeason;
        int missing = 0, low = 0, failed = 0;
        decimal? worst = null;
        string worstCase = "";
        for (int season = 0; season < completeSeasons; season++)
        {
            var sides = games.Skip(season * Fixture.PerSeason).Take(Fixture.PerSeason)
                .SelectMany(g => new[] { (Team: g.Input.Home, Stats: g.Home), (Team: g.Input.Away, Stats: g.Away) });
            foreach (var group in sides.GroupBy(s => s.Team))
            {
                int goals = group.Sum(s => s.Stats.Goals);
                if (goals == 0) { missing++; continue; }
                if (goals < 7) low++;
                var top = group.SelectMany(s => s.Stats.Patterns).GroupBy(x => x).MaxBy(x => x.Count())!;
                decimal share = 100m * top.Count() / goals;
                if (share > 15) failed++;
                if (worst.HasValue && share <= worst) continue;
                worst = share;
                worstCase = $"Maximum in Saison {season + 1} bei Team {group.Key} ({top.Count()} von {goals}, {top.Key}).";
            }
        }
        string details = $"{completeSeasons} volle Saisons, {games.Length % Fixture.PerSeason} Restspiele. " +
            $"In {failed} Fällen lag ein Team über 15 %, in {low} Fällen erzielte es 1–6 Tore, in {missing} Fällen kein Tor. {worstCase}";
        return new("patterns", "Häufigstes Muster je Team und Saison", "%", 0, 15, worst, details.Trim(),
            failed > 0 || (missing == 0 && completeSeasons > 0));
    }

    public static IEnumerable<Criterion> Distributions(Scenario[] scenes)
    {
        bool complete = scenes.Length == RequiredScenes && scenes.Select(s => s.Id)
            .OrderBy(id => id).SequenceEqual(Enumerable.Range(1, RequiredScenes));
        yield return new("scenes", "Szenen mit mindestens 100 Wiederholungen", "", RequiredScenes, RequiredScenes,
            scenes.Count(s => s.Trials >= MinimumTrials), Complete: complete && scenes.All(s => s.Trials >= MinimumTrials));
        foreach (var s in scenes.OrderBy(x => x.Id))
        {
            decimal? actual = Percent(s.Successes, s.Trials);
            yield return new($"scene{s.Id:D2}", $"Szene {s.Id} · {s.Name}", "%", 100 * s.Minimum, 100 * s.Maximum,
                actual, $"{s.Outcome} · {s.Successes}/{s.Trials}, Startwert {s.FirstSeed}. " +
                    $"Erster Treffer {s.FirstHitSeed?.ToString() ?? "–"}, erster Fehlversuch {s.FirstMissSeed?.ToString() ?? "–"}.",
                s.Trials >= MinimumTrials && (s.Passed || actual < 100 * s.Minimum || actual > 100 * s.Maximum));
        }
    }

    public static int StrengthBand(int difference)
    {
        if (difference is < 1 or > 199) return -1;
        return Array.FindIndex(StrengthLimits, limit => difference <= limit);
    }

    public static IEnumerable<Criterion> StrengthCurve(Run run)
    {
        int[] games = new int[StrengthLimits.Length], wins = new int[games.Length];
        void Count(int home, int away, int homeGoals, int awayGoals)
        {
            int band = StrengthBand(Math.Abs(home - away));
            if (band < 0) return;
            games[band]++;
            if (home > away ? homeGoals > awayGoals : awayGoals > homeGoals) wins[band]++;
        }
        foreach (var game in run.Games) Count(game.Home.Strength, game.Away.Strength, game.Home.Goals, game.Away.Goals);
        foreach (var p in run.StrengthProbes) Count(p.HomeStrength, p.AwayStrength, p.HomeGoals, p.AwayGoals);

        decimal? previous = null;
        int flat = 0;
        decimal maxJump = 0;
        for (int i = 0; i < games.Length; i++)
        {
            int lower = i == 0 ? 1 : StrengthLimits[i - 1] + 1;
            bool last = i == games.Length - 1;
            string range = last ? $">{lower - 1}" : $"{lower}–{StrengthLimits[i]}";
            var share = Percent(wins[i], games[i]);
            yield return new($"strength{i}", $"Stärkeunterschied {range} · Siegquote", "%", last ? 90 : 0, 100,
                share, $"Gewonnen · {wins[i]}/{games[i]}. Erforderlich sind mindestens {MinimumTrials} Partien je Gruppe.",
                games[i] >= MinimumTrials);
            if (previous.HasValue && share.HasValue)
            {
                if (share <= previous) flat++;
                maxJump = Math.Max(maxJump, share.Value - previous.Value);
            }
            previous = share;
        }
        bool complete = games.All(n => n >= MinimumTrials);
        yield return new("strengthFlat", "Gleichbleibende oder sinkende Siegquoten", "", 0, 0, complete ? flat : null);
        yield return new("strengthJump", "Grösster Anstieg der Siegquote", "Prozentpunkte", 0, 25, complete ? maxJump : null);
    }

    public static IEnumerable<(int Match, int Tick)> ReviewSample(ulong seed, int gameCount)
    {
        var random = new SimulationRandom(seed ^ 0x59C52023b9F1833AUL);
        var selected = new HashSet<(int, int)>();
        while (selected.Count < ReviewCount)
        {
            var pair = (random.NextInt(0, gameCount), random.NextInt(0, 90 * 60 * 20));
            if (selected.Add(pair)) yield return pair;
        }
    }

    public static IEnumerable<Criterion> AdditionalChecks(Run run, Evidence? evidence)
    {
        string[] instructions = { "Mentality", "Tempo", "Width", "Passing", "Risk", "Press", "Line", "Tackling", "TimeWasting" };
        yield return Effects("attributes", "Attributwirkungen bei +5 ohne sachfremde Änderung", evidence?.Attributes,
            Enum.GetNames<PlayerAttribute>(), true);
        yield return Effects("instructions", "Anweisungen mit messbarer Wirkung", evidence?.Instructions, instructions, false);
        foreach (var row in PressingProbe.Checks(evidence?.Pressing)) yield return row;

        int[] levels = { 25, 50, 75 };
        var names = from formation in Enumerable.Range(0, 3)
                    from mentality in levels from press in levels select $"{formation}/{mentality}/{press}";
        var tactics = evidence?.Tactics ?? Array.Empty<Strategy>();
        if (tactics.Any(t => t == null || t.Wins < 0 || t.Wins > t.Trials))
            throw new InvalidDataException("Ungültige Taktikergebnisse.");
        bool complete = tactics.Length == 27 && names.ToHashSet().SetEquals(tactics.Select(t => t.Name))
            && tactics.All(t => t.Trials >= MinimumTrials);
        var strongest = tactics.MaxBy(t => Percent(t.Wins, t.Trials));
        string detail = $"{tactics.Count(t => t.Trials >= MinimumTrials)}/27 Taktiken mit je mindestens {MinimumTrials} Partien.";
        if (strongest != null) detail += $" Maximum bei {strongest.Name} ({strongest.Wins}/{strongest.Trials}).";
        yield return new("tactics", "Höchste Siegquote gegen ausgeglichene Gegner", "%", 0, 60,
            strongest == null ? null : Percent(strongest.Wins, strongest.Trials), detail, complete);

        var observations = evidence?.Observations ?? Array.Empty<Observation>();
        if (observations.Any(o => o == null)) throw new InvalidDataException("Ungültige Beobachtung.");
        bool covered = observations.Length == ReviewCount && ReviewSample(run.Seed, run.Games.Length)
            .ToHashSet().SetEquals(observations.Select(o => (o.Match, o.Tick)));
        int errors = observations.Count(o => !o.Plausible);
        string observed = observations.Length == 0 ? "Keine Beobachtungen erfasst." :
            $"Unplausible Szenen · {errors}/{observations.Length}.";
        yield return new("review", "Unplausible Szenen in der Sichtprüfung", "%", 0, 2,
            Percent(errors, observations.Length), $"{observed} Stichprobe von {ReviewCount} Szenen in review.json.", covered);
    }

    private static Criterion Effects(string key, string label, Effect[]? data, string[] names, bool attribute)
    {
        var effects = data ?? Array.Empty<Effect>();
        if (effects.Any(e => e == null || e.Trials < 0)) throw new InvalidDataException("Ungültige Wirkungsmessung.");
        var missing = names.Except(effects.Where(e => e.Trials >= MinimumTrials).Select(e => e.Name)).ToArray();
        var failed = effects.Where(e => e.Change <= 0 || attribute && e.UnrelatedChange != 0).Select(e => e.Name).ToArray();
        string detail = $"{effects.Length}/{names.Length} Messreihen, mindestens {MinimumTrials} Durchgänge je Reihe.";
        if (effects.Length > 0 && missing.Length > 0) detail += $" Offen bleiben {string.Join(", ", missing)}.";
        if (failed.Length > 0) detail += $" Ohne passende Wirkung bleiben {string.Join(", ", failed)}.";
        return new(key, label, "", names.Length, names.Length, effects.Length == 0 ? null : effects.Length - failed.Length,
            detail, missing.Length == 0 && effects.Length == names.Length);
    }
}
