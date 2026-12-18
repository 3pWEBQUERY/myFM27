using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, 1, 7)]
        [TestCase(0, 68000, 1, 7)]
        [TestCase(1, 0, 1, 7)]
        [TestCase(1, 68000, 1, 7)]
        [TestCase(0, 0, 11, 8)]
        [TestCase(0, 68000, 11, 8)]
        [TestCase(1, 0, 11, 8)]
        [TestCase(1, 68000, 11, 8)]
        [TestCase(0, 0, 5, 9)]
        [TestCase(0, 68000, 5, 9)]
        [TestCase(1, 0, 5, 9)]
        [TestCase(1, 68000, 5, 9)]
        public void CornerDeliveryAvoidsTheTakersVacantLane(int side, int edge, int seed, int slot)
        {
            var baseline = DeliverCorner(PrepareCorner(side, edge, (ulong)seed));
            var game = Game((ulong)seed);
            var taker = game.Players[11 * side + slot];
            taker.X = side == 0 ? 105000 : 0;
            taker.Y = edge;
            game.Stop(side, Restart.Corner, taker.X, edge, taker.Index);
            var kick = DeliverCorner(game);
            var runners = game.Players.Where(q => q.Active && q.Side == side && !q.Keeper &&
                q != taker && Math.Abs(q.X - kick.X) <= 16500).ToArray();
            int gap = runners.Min(q => Math.Abs(baseline.EndY - q.Y));
            int adjusted = runners.Min(q => Math.Abs(kick.EndY - q.Y));
            TestContext.Progress.WriteLine($"Spurwechsel {seed}/{side}/{edge} · Abstand quer {gap} → {adjusted} mm");
            Assert.That(gap, Is.GreaterThan(2750));
            Assert.That(adjusted, Is.EqualTo(5500 - gap));
            Assert.That(kick.EndX, Is.EqualTo(baseline.EndX));
            var nearest = runners.OrderBy(q => MatchMath.Distance(kick.EndX, kick.EndY, q)).First();
            Assert.That(kick.TargetId, Is.EqualTo(nearest.PersonId));
            Assert.That(PitchVision.Visible(taker, nearest.X, nearest.Y), Is.True);
            Assert.That(kick.Tick, Is.EqualTo(baseline.Tick));
            Assert.That(game.Ball.LastTouch, Is.EqualTo(taker.Index));
            Assert.That(game.Ball.VZ, Is.Positive);
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerDeliveryUsesActualRunnersAtRelease(int side, int edge)
        {
            var game = PrepareCorner(side, edge, 11);
            var runner = game.Players[side * 11 + 8];
            for (int t = 0; t < 490; t++) game.Step();
            // Ein zunächst besetzter Raum wird noch vor dem Schuss frei.
            runner.X = 52500;
            var kick = DeliverCorner(game);
            Assert.That(kick.TargetId, Is.Not.EqualTo(runner.PersonId));
            Assert.That(Math.Abs(kick.EndY - 34000), Is.GreaterThanOrEqualTo(2750));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerDeliveryKeepsTheOriginalAimWhenTheZoneIsOccupied(int side, int edge)
        {
            var kick = DeliverCorner(PrepareCorner(side, edge, 11));
            Assert.That(kick.EndX, Is.EqualTo(side == 0 ? 94713 : 10287));
            Assert.That(kick.EndY, Is.EqualTo(edge == 0 ? 33406 : 34594));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerDeliveryDoesNotLeadBeyondTheOnlyRemainingRunner(int side, int edge)
        {
            var game = PrepareCorner(side, edge, 11);
            for (int i = 6; i < 10; i++) game.Players[side * 11 + i].Active = false;
            var kick = DeliverCorner(game);
            var runner = game.Players[side * 11 + 10];
            Assert.That(kick.EndY, Is.EqualTo(runner.Y));
            Assert.That(kick.TargetId, Is.EqualTo(runner.PersonId));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CornerDeliveryWithoutRunnersLeavesNoFictitiousAddressee(int side)
        {
            var game = PrepareCorner(side, 0, 11);
            for (int i = 6; i <= 10; i++) game.Players[side * 11 + i].Active = false;
            var kick = DeliverCorner(game);
            Assert.That(kick.EndY, Is.EqualTo(33406));
            Assert.That(kick.TargetId, Is.Zero);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Cross));
        }
    }
}
