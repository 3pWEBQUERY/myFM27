using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using FootballLegacy.Simulation;

namespace FootballLegacy.MatchLab;

public static class LabRunner
{
    public const string DirectoryName = "Assets/StreamingAssets/FootballLegacy";

    public static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    public static string BuildDigest() => Digest(File.ReadAllBytes(typeof(MatchFactory).Assembly.Location));

    public static string DataDigest()
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var file in Directory.EnumerateFiles(DirectoryName, "*.txt").Order(StringComparer.Ordinal))
        {
            if (Path.GetFileName(file) is "MatchReference.txt" or "MatchLab.de.txt") continue;
            hash.AppendData(Encoding.UTF8.GetBytes(Path.GetFileName(file) + "\n"));
            hash.AppendData(SHA256.HashData(File.ReadAllBytes(file)));
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    public static Run Measure(ulong seed, int count, int repetitions, int threads, bool extraStrength,
        bool tacticalMemory = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(repetitions);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threads);
        bool probes = extraStrength || count >= Criteria.MinimumGames;
        long consumed = count + (probes ? Criteria.StrengthLimits.Length * (long)Criteria.MinimumTrials : 0);
        if (seed > ulong.MaxValue - (ulong)(Math.Max(consumed, repetitions) - 1))
            throw new ArgumentException("Die Startwertreihe überschreitet UInt64.");

        string build = BuildDigest(), data = DataDigest();
        var factory = MatchFactory.LoadDirectory(DirectoryName);
        var suite = SceneSuite.LoadDirectory(DirectoryName);
        var parallel = new ParallelOptions { MaxDegreeOfParallelism = threads };
        var games = new Game[count];
        int completed = 0;
        var timer = Stopwatch.StartNew();
        var history = new TacticalHistory[Fixture.Teams + 1];
        void Play(int i)
        {
            var input = Fixture.At(seed, i);
            var setup = new MatchSetup(input.Seed, input.Home, input.Away)
            {
                HomeHistory = history[input.Home],
                AwayHistory = history[input.Away]
            };
            var fullEngine = factory.Create(setup);
            var fastEngine = factory.Create(setup);
            var full = fullEngine.Run();
            var fast = fastEngine.Run(true);
            var game = new Game(input, Snapshot(full.Home), Snapshot(full.Away), fast.Home.Goals,
                fast.Away.Goals, full.TraceHash, fast.TraceHash);
            if (tacticalMemory)
            {
                var home = fullEngine.NextHistory(0);
                var away = fullEngine.NextHistory(1);
                game = game with { History = GameHistory.Create(game, setup.HomeHistory.ToString(),
                    setup.AwayHistory.ToString(), home.ToString(), away.ToString()) };
                game.CheckEnd(fastEngine);
                history[input.Home] = home;
                history[input.Away] = away;
            }
            games[i] = game;
            if (count >= Criteria.MinimumGames)
            {
                int pairs = Interlocked.Increment(ref completed);
                if (pairs % 500 == 0 || pairs == count)
                    Console.WriteLine($"Ligaspiele je Modus · {pairs}/{count} in {timer.ElapsedMilliseconds} ms");
            }
        }

        // Je Spieltag spielt jeder Verein genau einmal. Erst nach dem letzten Abpfiff
        // dürfen die Mannschaften ihre Erinnerung in den nächsten Spieltag mitnehmen.
        const int perRound = Fixture.Teams / 2;
        for (int first = 0; first < games.Length; first += perRound)
        {
            if (first % Fixture.PerSeason == 0) Array.Fill(history, TacticalHistory.Empty);
            Parallel.For(first, Math.Min(first + perRound, games.Length), parallel, Play);
        }
        long matchTime = timer.ElapsedMilliseconds;
        timer.Restart();
        var scenes = suite.Run(factory, seed, repetitions).Select(s =>
            new Scenario(s.Id, s.Name, s.Outcome, s.FirstSeed, s.Trials, s.Successes,
                (decimal)s.Minimum, (decimal)s.Maximum, s.Passed, s.FirstHitSeed, s.FirstMissSeed)).ToArray();
        long sceneTime = timer.ElapsedMilliseconds;
        timer.Restart();
        var pairs = probes ? ProbeFixtures(factory, seed + (ulong)count) : Array.Empty<Fixture>();
        var strength = new StrengthProbe[pairs.Length];
        Parallel.For(0, pairs.Length, parallel, i =>
        {
            var f = pairs[i];
            var match = factory.Create(f.Seed, f.Home, f.Away).Run();
            strength[i] = new StrengthProbe(f, match.Home.Strength, match.Away.Strength, match.Home.Goals, match.Away.Goals);
        });
        long strengthTime = timer.ElapsedMilliseconds;
        if (data != DataDigest()) throw new InvalidDataException("Spieldaten während der Messung geändert.");
        return new Run(build, data, $"{RuntimeInformation.OSDescription} / {RuntimeInformation.ProcessArchitecture}",
            seed, threads, matchTime, sceneTime, strengthTime, games, scenes, strength, tacticalMemory);
    }

    private static Side Snapshot(TeamStats s) => new(
        s.Goals, s.Shots, s.OnTarget, s.Passes, s.Completed, s.Fouls, s.Yellow, s.Red, s.Corners, s.Penalties,
        s.Offsides, s.SecondHalfGoals, s.BoxShots, s.XgMilli, s.SetPieceGoals, s.PenaltyGoals, s.HeaderGoals,
        s.Distance, s.Strength, s.Patterns.ToArray());

    // Je ausgewählter Paarung einmal zu Hause und einmal auswärts. Leere Gruppen bleiben offen.
    private static Fixture[] ProbeFixtures(MatchFactory factory, ulong seed)
    {
        var strengths = Enumerable.Range(1, factory.ClubCount).Select(i => factory.Strength(i)).ToArray();
        var candidates = Criteria.StrengthLimits.Select(_ => new List<(int A, int B)>()).ToArray();
        for (int i = 0; i < strengths.Length; i++)
        for (int j = i + 1; j < strengths.Length; j++)
        {
            int band = Criteria.StrengthBand(Math.Abs(strengths[i] - strengths[j]));
            if (band >= 0) candidates[band].Add((i + 1, j + 1));
        }

        var random = new SimulationRandom(seed);
        var games = new List<Fixture>();
        foreach (var pool in candidates.Where(x => x.Count > 0))
        {
            for (int i = 0; i < Criteria.MinimumTrials / 2; i++)
            {
                int offset = i % pool.Count;
                int next = random.NextInt(offset, pool.Count);
                (pool[next], pool[offset]) = (pool[offset], pool[next]);
                var (a, b) = pool[offset];
                games.Add(new Fixture(a, b, seed++));
                games.Add(new Fixture(b, a, seed++));
            }
        }
        return games.ToArray();
    }
}
