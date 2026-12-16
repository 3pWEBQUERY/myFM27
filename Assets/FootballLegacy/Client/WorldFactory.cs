using System;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using FootballLegacy.Simulation;

namespace FootballLegacy.Client
{
    // Der Aufrufer löst den Unity-Pfad auf dem Hauptthread auf. Das Lesen
    // der Daten, der Weltaufbau und die Prüfungen laufen im Hintergrund.
    public sealed class WorldFactory
    {
        private readonly string directory;

        public WorldFactory(string directory) => this.directory = Path.GetFullPath(directory);

        public Task<World> StandardAsync(CancellationToken cancellation = default) =>
            WithRulesAsync(rules => new WorldGenerator(rules).Generate(WorldStart.Standard, cancellation), cancellation);

        public Task<World> NewAsync(CancellationToken cancellation = default) =>
            WithRulesAsync(rules =>
            {
                var bytes = new byte[sizeof(ulong)];
                using (var entropy = RandomNumberGenerator.Create()) entropy.GetBytes(bytes);
                var start = WorldStart.New(BinaryPrimitives.ReadUInt64LittleEndian(bytes));
                return new WorldGenerator(rules).Generate(start, cancellation);
            }, cancellation);

        public Task<World> LoadAsync(string path, CancellationToken cancellation = default)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Der Spielstandpfad fehlt.", nameof(path));
            return WithRulesAsync(rules => WorldSave.Load(path, rules), cancellation);
        }

        private Task<World> WithRulesAsync(Func<WorldRules, World> operation, CancellationToken cancellation)
        {
            if (cancellation.IsCancellationRequested) return Task.FromCanceled<World>(cancellation);
            return Task.Run(() =>
            {
                cancellation.ThrowIfCancellationRequested();
                var rules = WorldRules.LoadDirectory(directory);
                cancellation.ThrowIfCancellationRequested();
                var world = operation(rules);
                cancellation.ThrowIfCancellationRequested();
                return world;
            }, cancellation);
        }
    }
}
