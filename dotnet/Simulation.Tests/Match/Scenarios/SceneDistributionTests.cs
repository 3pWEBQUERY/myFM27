using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class SceneDistributionTests
    {
        private IReadOnlyList<SceneReport> results = null!;

        [OneTimeSetUp]
        public void MeasureFixedCatalogue()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data");
            results = SceneSuite.LoadDirectory(path).Run(MatchFactory.LoadDirectory(path), 42, 100);
            Assert.That(results.Count, Is.EqualTo(30));
        }

        [Test]
        public void ObservedDistributionStaysWithinDeclaredLimits([Range(1, 30)] int scene)
        {
            var r = results[scene - 1];
            Assert.That(r.Id, Is.EqualTo(scene));
            Assert.That(r.Trials, Is.EqualTo(100));
            Assert.That(r.Passed, Is.True,
                $"{r.Name} · {r.Outcome} · {r.Successes}/{r.Trials} · Ziel {r.Minimum:P1}–{r.Maximum:P1}");
        }
    }
}
