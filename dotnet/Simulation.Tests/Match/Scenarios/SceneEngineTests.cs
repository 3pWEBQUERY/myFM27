using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class SceneEngineTests
    {
        private readonly SceneSuite suite = SceneSuite.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
        private MatchFactory factory = null!;

        [OneTimeSetUp]
        public void LoadWorld() => factory = MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));

        [Test]
        public void AllPositionsAndFlightPathsReachTheRealEngine()
        {
            for (int i = 0; i < suite.Count; i++)
            {
                var scene = suite.Definitions[i];
                var game = suite.Start(factory, i, 348);
                var view = game.Query();
                Assert.That(view.Tick, Is.Zero);
                Assert.That(view.Players.Select(p => (p.X, p.Y)), Is.EqualTo(scene.Positions.Select(p => (p.X, p.Y))));
                Assert.That(view.Owner, Is.EqualTo(scene.Flight == null ? scene.Contact : -1));
                if (scene.Flight is { } flight)
                {
                    Assert.That((view.BallX, view.BallY, view.BallZ), Is.EqualTo((flight.X, flight.Y, flight.Z)));
                    Assert.That(game.Ball.Action, Is.EqualTo(flight.Action));
                    Assert.That(game.Ball.LastTouch, Is.EqualTo(scene.Contact));
                }
                else Assert.That((view.BallX, view.BallY),
                    Is.EqualTo((view.Players[scene.Contact].X, view.Players[scene.Contact].Y)));
            }
        }

        [Test]
        public void IndependentRunsReproduceTheObservedCountsAndCannotReleaseTheModel()
        {
            const ulong seed = 34567;
            var reports = suite.Run(factory, seed, 2);
            Assert.That(reports.Count, Is.EqualTo(30));
            foreach (var report in reports)
            {
                int i = report.Id - 1;
                Assert.That(report.Name, Is.EqualTo(suite.Name(i)));
                Assert.That(report.Outcome, Is.EqualTo(suite.Outcome(i)));
                Assert.That(report.Trials, Is.EqualTo(2));
                Assert.That(report.Passed, Is.False);
                int hits = 0;
                for (ulong s = seed; s <= seed + 1; s++)
                {
                    var game = suite.Start(factory, i, s);
                    int offset = game.Events.Count;
                    for (int step = 0; step < suite.Ticks(i); step++) game.Step();
                    if (suite.Definitions[i].Matches(game.Events, offset)) hits++;
                }
                Assert.That(report.Successes, Is.EqualTo(hits), report.Name);
            }
        }

        [Test]
        public void EmptySampleOverflowAndInvalidIndicesAreRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => suite.Run(factory, 3, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => suite.Run(factory, ulong.MaxValue, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => suite.Start(factory, -1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => suite.Start(factory, 30, 0));
        }

        [Test]
        public void EventClassificationRespectsTeamSuccessTypeAndFirstStoppage()
        {
            var game = suite.Start(factory, 0, 0);
            MatchEvent Event(EventKind kind, int side = 0, bool success = true,
                MatchAction action = MatchAction.Hold, ShotKind shot = ShotKind.None) =>
                new MatchEvent(1, game.Players[side * 11 + 9], kind, success, 73000, 34500, 77000, 28000,
                    action: action, shot: shot);
            bool Matches(int id, params MatchEvent[] events) => suite.Definitions[id - 1].Matches(events, 0);

            Assert.That(Matches(1, Event(EventKind.Shot, success: false)), Is.True);
            Assert.That(Matches(1, Event(EventKind.Shot, 1)), Is.False);
            Assert.That(Matches(2, Event(EventKind.Restart), Event(EventKind.Shot)), Is.False);
            Assert.That(Matches(3, Event(EventKind.Recovery, 1)), Is.True);
            Assert.That(Matches(3, Event(EventKind.Recovery)), Is.False);
            Assert.That(Matches(4, Event(EventKind.Shot), Event(EventKind.Goal)), Is.True);
            Assert.That(Matches(5, Event(EventKind.Pass, success: false)), Is.False);
            Assert.That(Matches(5, Event(EventKind.Pass)), Is.True);
            Assert.That(Matches(7, Event(EventKind.Pass, action: MatchAction.Foot)), Is.False);
            Assert.That(Matches(7, Event(EventKind.Pass, action: MatchAction.Cross)), Is.True);
            Assert.That(Matches(11, Event(EventKind.Duel, 1, false)), Is.True);
            Assert.That(Matches(13, Event(EventKind.Shot, success: false)), Is.False);
            Assert.That(Matches(13, Event(EventKind.Shot)), Is.True);
            Assert.That(Matches(23, Event(EventKind.Save, 1), Event(EventKind.Goal)), Is.False);
            Assert.That(Matches(23, Event(EventKind.Save, 1, false), Event(EventKind.Goal)), Is.True);
            Assert.That(Matches(23, Event(EventKind.Save, 1, false), Event(EventKind.Shot), Event(EventKind.Goal)), Is.False);
            Assert.That(Matches(25, Event(EventKind.Shot, shot: ShotKind.Header)), Is.True);
            Assert.That(Matches(25, Event(EventKind.Shot, shot: ShotKind.Power)), Is.False);
            Assert.That(Matches(26, Event(EventKind.Save, 1)), Is.True);
            Assert.That(Matches(26, Event(EventKind.Save, 1, success: false)), Is.False);
            Assert.That(Matches(26, Event(EventKind.Goal), Event(EventKind.Save, 1)), Is.False);
        }
    }
}
