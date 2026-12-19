using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (MatchEngine Game, MatchPlayer Keeper, MatchPlayer Runner) KeeperHandsScene(int side, int gap = 4000)
        {
            var game = Game();
            var keeper = game.Players[11 * side];
            var runner = game.Players[11 * (1 - side) + 9];
            foreach (var p in game.Players) p.Active = p == keeper || p == runner;
            keeper.X = keeper.TargetX = side == 0 ? 3000 : 102000;
            runner.X = runner.TargetX = keeper.X + gap * keeper.Direction;
            runner.Y = keeper.Y = runner.TargetY = keeper.TargetY = 34000;
            runner.FacingX = 1000 * runner.Direction;
            game.SetScene(keeper.Index);
            return (game, keeper, runner);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ObservedCatchEndsPressingWithoutCancellingMomentum(int side)
        {
            var (game, keeper, runner) = KeeperHandsScene(side);
            runner.VX = 230 * runner.Direction;
            int x = runner.X;
            game.Take(keeper, hands: true);
            game.Step();
            Assert.That(runner.Vision.Owner, Is.EqualTo(keeper.Index));
            Assert.That(runner.Mark, Is.Not.EqualTo(keeper.Index));
            Assert.That((runner.TargetX - x) * runner.Direction, Is.Negative);
            int step = (runner.X - x) * runner.Direction;
            Assert.That(step, Is.InRange(230 - Motion.BrakingLimit(runner), 229));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperHandsDoNotMoveNearbyOpponentsByForce(int side)
        {
            var (game, keeper, runner) = KeeperHandsScene(side, 850);
            game.Take(keeper, hands: true);
            runner.NextThink = 8;
            int x = runner.X;
            game.Step();
            Assert.That(runner.X, Is.EqualTo(x));
            Assert.That(game.Query().Owner, Is.EqualTo(keeper.Index));
        }

        [TestCase(0, true, true)]
        [TestCase(0, true, false)]
        [TestCase(1, true, true)]
        [TestCase(1, true, false)]
        [TestCase(0, false, true)]
        [TestCase(0, false, false)]
        [TestCase(1, false, true)]
        [TestCase(1, false, false)]
        public void KeeperHandAndFootAreDistinguishedOnlyAfterLooking(int side, bool hands, bool looking)
        {
            var (game, keeper, runner) = KeeperHandsScene(side);
            game.Take(keeper, hands: !hands);
            game.Step();
            game.Take(keeper, hands: hands);
            runner.FacingX = (looking ? 1000 : -1000) * runner.Direction;
            runner.FacingY = 0;
            runner.NextThink = 2;
            game.Step();
            Assert.That(runner.Vision.Ball.SeenAt, Is.EqualTo(looking ? 2 : 1));
            Assert.That(runner.Mark == keeper.Index, Is.EqualTo(looking ? !hands : hands));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LooseBallAtHandHeightCanStillBeChased(int side)
        {
            var (game, keeper, runner) = KeeperHandsScene(side);
            game.SetSceneFlight(keeper.Index);
            game.Ball.X = keeper.X + 1500 * keeper.Direction;
            game.Ball.Z = 1400;
            game.Ball.Action = MatchAction.Hold;
            game.Step();
            Assert.That(runner.Vision.Owner, Is.EqualTo(-1));
            Assert.That((runner.TargetX - runner.X) * runner.Direction, Is.Positive);
        }
    }
}
