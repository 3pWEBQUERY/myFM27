using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FootballLegacy.Client;
using FootballLegacy.Simulation;
using NUnit.Framework;
using UnityEngine;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace FootballLegacy.Tests
{
    public sealed class WorldFactoryTests
    {
        private static WorldFactory CreateFactory() =>
            new WorldFactory(Path.Combine(Application.streamingAssetsPath, "FootballLegacy"));

        [Test]
        public async Task StandardWorldMatchesTheIndependentBuildAndSurvivesSaveAndLoad()
        {
            var path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Build", "Tests",
                $"world-{Guid.NewGuid():N}.fls"));
            var factory = CreateFactory();
            var time = Stopwatch.StartNew();
            var world = await factory.StandardAsync();
            long created = time.ElapsedMilliseconds;
            Assert.That(world.Nations.Count, Is.EqualTo(8));
            Assert.That(world.Clubs.Count, Is.EqualTo(288));
            Assert.That(world.Persons.Count, Is.EqualTo(80000));
            var fingerprint = await Task.Run(() => world.Fingerprint());
            Assert.That(fingerprint, Is.EqualTo("F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F"));

            try
            {
                time.Restart();
                await Task.Run(() => WorldSave.Save(path, world));
                long saved = time.ElapsedMilliseconds;
                time.Restart();
                var restored = await factory.LoadAsync(path);
                long loaded = time.ElapsedMilliseconds;
                Assert.That(restored.Seed, Is.EqualTo(world.Seed));
                Assert.That(await Task.Run(() => restored.Fingerprint()), Is.EqualTo(fingerprint));
                Debug.Log($"Standardwelt Unity · Aufbau {created} ms · Speichern {saved} ms · Laden {loaded} ms · " +
                    $"{new FileInfo(path).Length} Bytes · SHA-256 {fingerprint}");
            }
            finally { File.Delete(path); }
        }

        [Test]
        public void PreCancelledRequestsStopBeforeReadingOrGeneratingWorlds()
        {
            var factory = CreateFactory();
            var cancelled = new CancellationToken(true);
            Assert.That(factory.StandardAsync(cancelled).IsCanceled, Is.True);
            Assert.That(factory.NewAsync(cancelled).IsCanceled, Is.True);
            Assert.That(factory.LoadAsync("missing.fls", cancelled).IsCanceled, Is.True);
        }
    }
}
