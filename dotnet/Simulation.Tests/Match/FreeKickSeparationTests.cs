using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static int AtEnd(int side, int x) => side == 1 ? x : MatchMath.LengthMm - x;

        [TestCase(0)]
        [TestCase(1)]
        public void FreeKickSeparationMovesTheRunningTargetNotThePlayer(int side)
        {
            // Partie 233, Schritt 27909. Die nominelle Aufstellung des
            // zweiten Stürmers lag nur 707 mm vom ersten Mauerspieler entfernt.
            var g = Game();
            int first = 11 * side;
            var runner = g.Players[first + 10];
            runner.BaseX = AtEnd(side, 32000);
            runner.BaseY = 26000;
            var start = (runner.X, runner.Y);
            g.Stop(side, Restart.DirectFreeKick, AtEnd(side, 27195), 23702, first + 9);
            Assert.That((runner.X, runner.Y), Is.EqualTo(start));
            for (int i = 1; i <= 4; i++)
            {
                var wall = g.Players[11 - first + i];
                int gap = MatchMath.Length(runner.TargetX - wall.TargetX, runner.TargetY - wall.TargetY);
                Assert.That(gap, Is.GreaterThanOrEqualTo(1000));
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FreeKickSeparationAtStationaryWallFromGame233(int side)
        {
            var g = Game();
            int first = 11 * side;
            var taker = g.Players[first + 9];
            var runner = g.Players[first + 10];
            foreach (var q in g.Players) q.Active = false;
            void Place(MatchPlayer p, int x, int y)
            {
                p.Active = true;
                p.X = p.TargetX = AtEnd(side, x);
                p.Y = p.TargetY = y;
                p.VX = p.VY = 0;
            }
            Place(taker, 27195, 23702);
            Place(runner, 18617, 25425);
            Place(g.Players[11 - first + 1], 18162, 25967);
            Place(g.Players[11 - first + 2], 18417, 26641);
            Place(g.Players[11 - first + 3], 18672, 27314);
            Place(g.Players[11 - first + 4], 18927, 27987);
            g.SetScene(taker.Index, Restart.DirectFreeKick);
            g.Step();
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Shot), Is.False);
            Assert.That(g.Events.Last().Restart, Is.EqualTo(Restart.IndirectFreeKick));
            Assert.That(g.Events.Last().Side, Is.EqualTo(1 - side));
            Assert.That((g.Ball.X, g.Ball.Y), Is.EqualTo((runner.X, runner.Y)));
        }

        [TestCase(0, 3, 999, true, true)]
        [TestCase(1, 3, 999, true, true)]
        [TestCase(0, 4, 999, true, true)]
        [TestCase(1, 4, 999, true, true)]
        [TestCase(0, 3, 1000, true, false)]
        [TestCase(1, 3, 1001, true, false)]
        [TestCase(0, 2, 999, true, false)]
        [TestCase(1, 2, 999, true, false)]
        [TestCase(0, 3, 999, false, false)]
        [TestCase(1, 4, 999, false, false)]
        public void FreeKickSeparationDependsOnActualWallSizeAndGap(int side, int count,
            int gap, bool active, bool illegal)
        {
            var g = Game();
            int first = side * 11;
            var taker = g.Players[first + 9];
            var runner = g.Players[first + 10];
            foreach (var q in g.Players) q.Active = false;
            taker.Active = true;
            taker.X = AtEnd(side, 24000);
            taker.Y = 34000;
            for (int i = 1; i <= 4; i++)
            {
                var q = g.Players[11 - first + i];
                q.Active = i <= count;
                q.X = AtEnd(side, 14750);
                q.Y = 34000 + (2 * i - 5) * 360;
            }
            runner.Active = active;
            runner.X = AtEnd(side, 14750 + gap);
            runner.Y = 32920;
            g.SetScene(taker.Index, Restart.DirectFreeKick);
            g.Step();
            bool freeKick = g.Events.Any(e => e.Kind == EventKind.Restart && e.Side != side
                && e.Restart == Restart.IndirectFreeKick);
            Assert.That(freeKick, Is.EqualTo(illegal));
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Shot || e.Kind == EventKind.Pass),
                Is.EqualTo(!illegal));
        }
    }
}
