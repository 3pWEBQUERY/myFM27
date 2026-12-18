using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void FinalTacticSearchFixtureReachesTheFinalWhistle()
        {
            var match = Data.Value.Create(new MatchSetup(141, 3, 11)
            {
                Neutral = true, HomeCoach = false, AwayCoach = false,
                Away = new TeamPlan { Formation = 2, Mentality = 75, Press = 75 }
            });
            while (!match.Finished && match.Tick < 145000) match.Step();
            var last = match.Events.Last(e => e.Kind == EventKind.Restart);
            TestContext.Progress.WriteLine($"Startwert 141 · Schritt {match.Tick} · letzte Spielfortsetzung {last.Restart} bei {last.Tick}");
            Assert.That(match.Finished, Is.True);
            Assert.That(match.Period, Is.EqualTo(2));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KickOffKeepsCentralForwardsAndMidfieldersInSeparatePositions(int side)
        {
            var match = Data.Value.Create(new MatchSetup(141)
            {
                Home = new TeamPlan { Formation = 2 }, Away = new TeamPlan { Formation = 2 }
            });
            match.Stop(side, Restart.KickOff, 52500, 34000);
            var defending = match.Players.Where(p => p.Side != side).ToArray();
            var ten = defending[8];
            var striker = defending[10];
            int gap = (striker.TargetX - ten.TargetX) * striker.Direction;
            Assert.That(gap, Is.GreaterThanOrEqualTo(600));
            foreach (var p in defending)
            {
                Assert.That((52500 - p.TargetX) * p.Direction, Is.GreaterThanOrEqualTo(9150));
                Assert.That(defending.Where(q => q != p).All(q =>
                    MatchMath.Length(q.TargetX - p.TargetX, q.TargetY - p.TargetY) >= 600), Is.True);
            }
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 34000)]
        [TestCase(1, 34000)]
        [TestCase(0, 68000)]
        [TestCase(1, 68000)]
        public void BlockedTakerCanWalkAroundAnOpponentWithoutMovingTheBall(int side, int y)
        {
            var match = Game();
            match.Step();
            var taker = match.Players[side * 11 + 9];
            var blocker = match.Players[(1 - side) * 11 + 1];
            int sign = taker.Direction;
            var type = y == 34000 ? Restart.KickOff : Restart.ThrowIn;
            match.Stop(side, type, 52500, y, taker.Index);
            foreach (var p in match.Players) p.Active = p == taker || p == blocker || p.Index == side * 11 + 2;
            blocker.X = blocker.TargetX = 52500 - sign * 9800;
            blocker.Y = blocker.TargetY = y;
            taker.X = blocker.X - sign * 600;
            taker.Y = y;
            taker.VX = taker.VY = blocker.VX = blocker.VY = 0;
            bool sidestep = false;
            int start = match.Events.Count;
            for (int i = 0; i < 1100; i++)
            {
                int x0 = taker.X, y0 = taker.Y;
                match.Step();
                Assert.That(MatchMath.Length(taker.X - x0, taker.Y - y0), Is.LessThanOrEqualTo(500));
                sidestep |= Math.Abs(taker.Y - y) >= 600;
                if (match.Events.Skip(start).Any(e => e.Kind == EventKind.Pass))
                {
                    Assert.That(MatchMath.Length(taker.X - 52500, taker.Y - y), Is.LessThanOrEqualTo(680));
                    Assert.That(sidestep, Is.True);
                    return;
                }
                Assert.That((match.Ball.X, match.Ball.Y), Is.EqualTo((52500, y)));
            }
            Assert.Fail("Der Schütze erreicht den Ball nicht.");
        }
    }
}
