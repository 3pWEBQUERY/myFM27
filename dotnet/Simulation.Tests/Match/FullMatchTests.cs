using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static readonly Lazy<MatchFactory> Data = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));
        private MatchEngine Game(ulong seed = 42) => Data.Value.Create(seed);

        [Test]
        public void TwentyTwoAgentsHaveIndependentObservationsAndNoSharedMutableView()
        {
            var game = Game();
            var view = game.Query();
            Assert.That(view.Players.Count, Is.EqualTo(22));
            Assert.That(view.Players.Select(p => p.PersonId).Distinct().Count(), Is.EqualTo(22));
            Assert.That(game.Players.Count(p => p.Keeper), Is.EqualTo(2));
            for (int i = 0; i < 270; i++) game.Step();
            Assert.That(view.Tick, Is.Zero);
            Assert.That(game.Tick, Is.EqualTo(270));
            Assert.That(view.Players.Zip(game.Query().Players).Count(t => t.First.X != t.Second.X), Is.GreaterThan(5));
            Assert.That(game.Players.All(p => p.NextThink > 0), Is.True);
        }

        [TestCase(1, 1)]
        [TestCase(0, 2)]
        [TestCase(1, 289)]
        public void InvalidContestIsRejected(int home, int away)
            => Assert.Throws<ArgumentException>(() => Data.Value.Create(42, home, away));

        [Test]
        public void OnlyACompletePhysicalCrossingCanScore()
        {
            var game = Game();
            game.SetScene(-1);
            var b = game.Ball;
            b.X = 105000; b.Y = 34000; b.VX = 85;
            game.Step();
            Assert.That(game.Query().HomeGoals, Is.Zero);
            game.Step();
            Assert.That(game.Query().HomeGoals, Is.EqualTo(1));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Goal), Is.EqualTo(1));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Goal).X, Is.GreaterThan(105110));
        }

        [Test]
        public void OwnGoalsFollowLastContactAndTheActualLine()
        {
            var game = Game();
            game.SetScene(-1);
            game.Ball.LastTouch = 4;
            game.Ball.X = 100; game.Ball.Y = 34000; game.Ball.VX = -400;
            game.Step();
            Assert.That(game.Query().AwayGoals, Is.EqualTo(1));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Goal).PlayerId, Is.EqualTo(game.Players[4].PersonId));
        }

        [Test]
        public void FastForwardAndSteppingHaveOnePhysicalTimeline()
        {
            var a = Game();
            var b = Game();
            var normal = a.Run();
            var fast = b.Run(true);
            Assert.That(normal.TraceHash, Is.EqualTo(fast.TraceHash));
            Assert.That(normal.TraceHash.Length, Is.EqualTo(64));
            Assert.That(a.Tick, Is.GreaterThan(90 * 60 * 20));
            Assert.That(a.Step(), Is.False);
            Assert.That(a.Events.Count, Is.EqualTo(b.Events.Count));
            Assert.That(a.Events.Count(e => e.Kind == EventKind.Goal), Is.EqualTo(normal.Home.Goals + normal.Away.Goals));
            Assert.That(a.Events.Where(e => e.Kind == EventKind.Goal).All(e => e.X < -110 || e.X > 105110), Is.True);
            foreach (var kind in new[] { EventKind.Pass, EventKind.Shot, EventKind.Run, EventKind.Duel, EventKind.Recovery })
                Assert.That(a.Events.Any(e => e.Kind == kind), Is.True, kind.ToString());
            Assert.That(a.Events.Select(e => e.Tick), Is.Ordered);
            Assert.That(normal.Home.Distance, Is.Positive);
            var reference = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "MatchReference.txt")).Trim();
            Assert.That(normal.TraceHash, Is.EqualTo(reference), "QS-02 · Gemeinsame Referenz für .NET und Unity");
            TestContext.Progress.WriteLine($"Partie 42 · {a.Tick} Schritte · {a.Events.Count} Ereignisse · {normal.Home.Goals}:{normal.Away.Goals} · {normal.TraceHash}");
        }
    }
}
