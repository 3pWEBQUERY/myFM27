using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FootballLegacy.Simulation
{
    public sealed class SceneReport
    {
        public int Id { get; }
        public string Name { get; }
        public string Outcome { get; }
        public int Trials { get; }
        public int Successes { get; }
        public double Minimum { get; }
        public double Maximum { get; }
        public bool Passed { get; }
        public ulong FirstSeed { get; }
        public ulong? FirstHitSeed { get; }
        public ulong? FirstMissSeed { get; }

        internal SceneReport(SceneDefinition definition, ulong seed, SceneTally tally)
        {
            Id = definition.Id;
            Name = definition.Name;
            Outcome = definition.Outcome;
            Trials = tally.Trials;
            Successes = tally.Successes;
            Minimum = definition.Minimum / 1000.0;
            Maximum = definition.Maximum / 1000.0;
            FirstSeed = seed;
            FirstHitSeed = tally.FirstHit;
            FirstMissSeed = tally.FirstMiss;
            // Gerundete Berichtswerte dürfen nie über die Freigabe entscheiden.
            long measured = Successes * 1000L;
            Passed = Trials >= 100 && measured >= (long)Trials * definition.Minimum &&
                measured <= (long)Trials * definition.Maximum;
        }
    }

    internal sealed class SceneTally
    {
        internal int Trials { get; private set; }
        internal int Successes { get; private set; }
        internal ulong? FirstHit { get; private set; }
        internal ulong? FirstMiss { get; private set; }

        internal void Add(ulong seed, bool success)
        {
            Trials++;
            if (success)
            {
                Successes++;
                FirstHit ??= seed;
            }
            else FirstMiss ??= seed;
        }

        internal SceneReport Report(SceneDefinition definition, ulong seed) => new SceneReport(definition, seed, this);
    }

    public sealed class SceneSuite
    {
        internal IReadOnlyList<SceneDefinition> Definitions { get; }
        public int Count => Definitions.Count;
        public string Name(int index) => Definitions[index].Name;
        public string Outcome(int index) => Definitions[index].Outcome;
        public int Ticks(int index) => Definitions[index].Ticks;

        private SceneSuite(string text) => Definitions = SceneDefinition.Read(text);
        internal static SceneSuite Parse(string text) => new SceneSuite(text);
        public static SceneSuite LoadDirectory(string directory) =>
            Parse(File.ReadAllText(Path.Combine(directory, "MatchScenes.txt"), new UTF8Encoding(false, true)));

        public MatchEngine Start(MatchFactory factory, int index, ulong seed)
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            var scene = Definitions[index];
            var engine = factory.Create(seed);
            for (int i = 0; i < scene.Positions.Length; i++)
            {
                var pos = scene.Positions[i];
                var p = engine.Players[i];
                p.X = p.TargetX = pos.X;
                p.Y = p.TargetY = pos.Y;
                p.VX = pos.VX;
                p.VY = pos.VY;
                p.Speed = MatchMath.Length(p.VX, p.VY);
                p.LookX = p.FacingX = p.Speed == 0 ? p.Direction * 1000 : p.VX * 1000 / p.Speed;
                p.LookY = p.FacingY = p.Speed == 0 ? 0 : p.VY * 1000 / p.Speed;
            }
            if (scene.Flight is { } flight)
            {
                engine.SetScene(-1);
                var ball = engine.Ball;
                (ball.X, ball.Y, ball.Z) = (flight.X, flight.Y, flight.Z);
                (ball.VX, ball.VY, ball.VZ) = (flight.VX, flight.VY, flight.VZ);
                ball.LastTouch = scene.Contact;
                ball.Action = flight.Action;
                ball.Age = 1;
                ball.Spin = 0;
            }
            else engine.SetScene(scene.Contact, scene.Restart);
            return engine;
        }

        public IReadOnlyList<SceneReport> Run(MatchFactory factory, ulong seed, int repetitions)
        {
            if (repetitions < 1) throw new ArgumentOutOfRangeException(nameof(repetitions));
            if (seed > ulong.MaxValue - (ulong)(repetitions - 1)) throw new ArgumentOutOfRangeException(nameof(seed));
            var results = new SceneReport[Count];
            for (int i = 0; i < Count; i++)
            {
                var tally = new SceneTally();
                for (int j = 0; j < repetitions; j++)
                {
                    ulong current = seed + (ulong)j;
                    var engine = Start(factory, i, current);
                    int offset = engine.Events.Count;
                    for (int tick = 0; tick < Ticks(i); tick++)
                        if (!engine.Step()) break;
                    tally.Add(current, Definitions[i].Matches(engine.Events, offset));
                }
                results[i] = tally.Report(Definitions[i], seed);
            }
            return Array.AsReadOnly(results);
        }
    }
}
