using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    [TestFixture(42, 100)]
    [TestFixture(1042, 100)]
    [TestFixture(2242, 500)]
    public sealed class SceneDistributionTests
    {
        private readonly int seed, trials;

        public SceneDistributionTests(int seed, int trials)
        {
            this.seed = seed;
            this.trials = trials;
        }

        private IReadOnlyList<SceneReport> results = null!;

        [OneTimeSetUp]
        public void MeasureFixedCatalogue()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data");
            results = SceneSuite.LoadDirectory(path).Run(MatchFactory.LoadDirectory(path), (ulong)seed, trials);
            Assert.That(results.Count, Is.EqualTo(30));
        }

        [Test]
        public void ObservedDistributionStaysWithinDeclaredLimits([Range(1, 30)] int scene)
        {
            var r = results[scene - 1];
            Assert.That(r.Id, Is.EqualTo(scene));
            Assert.That(r.FirstSeed, Is.EqualTo((ulong)seed));
            Assert.That(r.Trials, Is.EqualTo(trials));
            Assert.That(r.Passed, Is.True,
                $"{r.Name} ab {seed} · {r.Outcome} · {r.Successes}/{r.Trials} · Ziel {r.Minimum:P1}–{r.Maximum:P1}");
        }
    }
}
