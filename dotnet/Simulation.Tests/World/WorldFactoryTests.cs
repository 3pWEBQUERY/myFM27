using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FootballLegacy.Client;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class WorldFactoryTests
    {
        private static readonly string Data = Path.Combine(AppContext.BaseDirectory, "Data");

        [Test]
        public async Task ExternalSeedIsStoredAndReplaysWithoutFurtherEntropy()
        {
            var factory = new WorldFactory(Data);
            var first = await factory.NewAsync();
            Assert.That(first.Start.IsStandard, Is.False);
            var replay = new WorldGenerator(WorldRules.LoadDirectory(Data)).Generate(WorldStart.New(first.Seed));
            Assert.That(replay.Fingerprint(), Is.EqualTo(first.Fingerprint()));
        }

        [Test]
        public async Task AsyncStartAndLoadPreserveTheStandardWorld()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "client-" + Guid.NewGuid().ToString("N") + ".fls");
            var factory = new WorldFactory(Data);
            try
            {
                var sample = await factory.StandardAsync();
                Assert.That(sample.Start.IsStandard, Is.True);
                WorldSave.Save(path, sample);
                var loaded = await factory.LoadAsync(path);
                Assert.That(loaded.Fingerprint(), Is.EqualTo(sample.Fingerprint()));
            }
            finally { File.Delete(path); }
        }

        [Test]
        public void CancelledRequestsDoNotReadFiles()
        {
            var factory = new WorldFactory(Path.Combine(Data, "nonexistent"));
            var cancelled = new CancellationToken(true);
            Assert.That(factory.StandardAsync(cancelled).IsCanceled, Is.True);
            Assert.That(factory.NewAsync(cancelled).IsCanceled, Is.True);
            Assert.That(factory.LoadAsync("missing.fls", cancelled).IsCanceled, Is.True);
        }
    }
}
