using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine CornerWithOverlap(int side, int edge, int depth = 80000, int width = 9000,
            int passing = 50, int press = 50)
        {
            var setup = new MatchSetup(979);
            (side == 0 ? setup.Home : setup.Away).Passing = passing;
            (side == 0 ? setup.Away : setup.Home).Press = press;
            var game = Data.Value.Create(setup);
            var taker = game.Players[11 * side + 4];
            var overlap = game.Players[11 * side + 5];
            taker.X = side == 0 ? 105000 : 0;
            taker.Y = edge;
            overlap.X = side == 0 ? depth : 105000 - depth;
            overlap.Y = edge == 0 ? width : 68000 - width;
            game.Stop(side, Restart.Corner, taker.X, edge, taker.Index);
            return game;
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 68000)]
        public void CornerOverlapOnTheBallSideOffersAShortFirstCornerAgainstTightMarking(int side, int edge)
        {
            var game = CornerWithOverlap(side, edge);
            var outlet = game.Players[11 * side + 5];
            int start = outlet.X;
            var kick = DeliverCorner(game);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(kick.TargetId, Is.EqualTo(outlet.PersonId));
            Assert.That((outlet.X - start) * outlet.Direction, Is.Positive);
            Assert.That(game.Ball.VZ, Is.Zero);
            for (int i = 0; i < 35 && game.Ball.LastTouch != outlet.Index; i++) game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(outlet.Index));
            Assert.That(TakeAnotherCorner(game, side, edge, 4).Action, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        public void CornerOverlapStillCrossesWhenACentralRunnerShakesHisMarker(int side, int edge)
        {
            var game = CornerWithOverlap(side, edge);
            for (int i = 0; i < 490; i++) game.Step();
            var outlet = game.Players[11 * side + 5];
            Assert.That(MatchMath.Distance(game.Ball.X, game.Ball.Y, outlet), Is.LessThan(13500));
            game.Players[(1 - side) * 11 + 3].X = 52500;
            Assert.That(DeliverCorner(game).Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(game.Ball.VZ, Is.Positive);
        }

        [TestCase(65000, 9000, 50, 50)]
        [TestCase(80000, 59000, 50, 50)]
        [TestCase(80000, 33000, 50, 50)]
        [TestCase(80000, 9000, 75, 50)]
        [TestCase(80000, 9000, 50, 75)]
        public void CornerOverlapRespectsStartingZonePassingPlanAndOpponent(int depth, int width,
            int passing, int press)
        {
            var game = CornerWithOverlap(0, 0, depth, width, passing, press);
            Assert.That(DeliverCorner(game).Action, Is.EqualTo(MatchAction.Cross));
        }
    }
}
