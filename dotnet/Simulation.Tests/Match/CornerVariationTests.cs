using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static MatchEvent TakeAnotherCorner(MatchEngine game, int side, int edge, int slot,
            Action? beforeKick = null)
        {
            var taker = game.Players[side * 11 + slot];
            taker.X = side == 0 ? 105000 : 0;
            taker.Y = edge;
            game.Stop(side, Restart.Corner, taker.X, edge, taker.Index);
            int preparation = game.Tick;
            for (int i = 0; i < 490; i++) game.Step();
            beforeKick?.Invoke();
            while (game.Tick < preparation + 560)
            {
                game.Step();
                var last = game.Events.Last();
                if (last.Kind == EventKind.Pass && last.Restart == Restart.Corner) return last;
            }
            throw new AssertionException("Ausführung fehlt.");
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerVariationUsesTheFreeSupportWhenTheLastRunnerIsMarked(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            var first = DeliverCorner(game);
            var second = TakeAnotherCorner(game, side, edge, 4);
            Assert.That(first.Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(first.TargetId, Is.Positive);
            Assert.That(second.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(second.TargetId, Is.Not.EqualTo(first.TargetId));
            Assert.That(game.Ball.VZ, Is.Zero);
            Assert.That(game.Ball.LastTouch, Is.EqualTo(side * 11 + 4));
            var receiver = game.Players.Single(p => p.PersonId == second.TargetId);
            for (int i = 0; i < 35 && game.Ball.LastTouch != receiver.Index; i++) game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(receiver.Index));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Offside), Is.False);

            // Eine kurze Ablage ist keine weitere beobachtete Flanke.
            var third = TakeAnotherCorner(game, side, edge, 4);
            Assert.That(third.Action, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        public void CornerVariationRechecksTheMarkAtTheMomentOfRelease(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            var first = DeliverCorner(game);
            var runner = game.Players.Single(p => p.PersonId == first.TargetId);
            var second = TakeAnotherCorner(game, side, edge, 4, () =>
            {
                foreach (var q in game.Players.Where(q => q.Side != side &&
                    MatchMath.Distance(runner.X, runner.Y, q) < 3000)) q.X = 52500;
            });
            Assert.That(second.Action, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void CornerVariationDoesNotReadTheOtherTakersMemory(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            DeliverCorner(game);
            Assert.That(TakeAnotherCorner(game, 1 - side, edge, 4).Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(TakeAnotherCorner(game, side, edge, 3).Action, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void CornerVariationAllowsTheOpponentToShutTheShortOption(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            DeliverCorner(game);
            var second = TakeAnotherCorner(game, side, edge, 4, () =>
            {
                var marker = game.Players[(1 - side) * 11 + 6];
                marker.X = side == 0 ? 97500 : 7500;
                marker.Y = edge == 0 ? 7000 : 61000;
            });
            Assert.That(second.Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(game.Ball.VZ, Is.GreaterThan(100));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerVariationLeavesAnOutletForASecondBallOutsideTheBox(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            DeliverCorner(game);
            TakeAnotherCorner(game, side, edge, 4);
            var back = game.Players.Where(p => p.Side == side && !p.Keeper &&
                (side == 0 ? 105000 - p.X : p.X) is > 16500 and < 20000 &&
                Math.Abs(p.Y - 34000) < 7000).ToArray();
            Assert.That(back.Length, Is.EqualTo(1));
            Assert.That((back[0].Y - 34000) * (edge == 0 ? -1 : 1), Is.Positive);
        }
    }
}
