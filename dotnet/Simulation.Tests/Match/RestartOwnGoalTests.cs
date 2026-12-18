using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine ReleasedRestart(int side, Restart type)
        {
            var game = Game();
            var taker = game.Players[side * 11 + (type == Restart.GoalKick ? 0 : 4)];
            int depth = type switch
            {
                Restart.KickOff => 52500,
                Restart.Corner => 105000,
                Restart.GoalKick => 5500,
                _ => 16000
            };
            taker.X = side == 0 ? depth : 105000 - depth;
            taker.Y = type is Restart.ThrowIn or Restart.Corner ? 0 : 34000;
            game.SetScene(taker.Index, type);
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).Restart, Is.EqualTo(type));
            Assert.That(game.Ball.LastTouch, Is.EqualTo(taker.Index));
            return game;
        }

        private static void CrossUnattendedLine(MatchEngine game, int defending)
        {
            // Letztes Flugstück ohne weiteren Kontakt, Torhüter ausser Reichweite.
            var b = game.Ball;
            game.Players[defending * 11].Y = 20000;
            b.X = defending == 0 ? 0 : 105000;
            b.Y = 33600; b.Z = 110;
            b.VX = defending == 0 ? -85 : 85;
            b.VY = b.VZ = b.Spin = 0;
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind is EventKind.Goal or EventKind.Restart), Is.False);
            game.Step();
        }

        [TestCase(0, Restart.DirectFreeKick)]
        [TestCase(1, Restart.DirectFreeKick)]
        [TestCase(0, Restart.GoalKick)]
        [TestCase(1, Restart.KickOff)]
        [TestCase(0, Restart.Corner)]
        [TestCase(1, Restart.IndirectFreeKick)]
        [TestCase(0, Restart.ThrowIn)]
        public void DirectRestartOwnGoalAwardsOpposingCorner(int side, Restart type)
        {
            var game = ReleasedRestart(side, type);
            CrossUnattendedLine(game, side);
            Assert.That(game.Query().HomeGoals + game.Query().AwayGoals, Is.Zero);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Goal), Is.False);
            var corner = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That((corner.Side, corner.Restart), Is.EqualTo((1 - side, Restart.Corner)));
            Assert.That((game.Ball.X, game.Ball.Y), Is.EqualTo((side == 0 ? 0 : 105000, 0)));
        }

        [TestCase(0, Restart.DirectFreeKick)]
        [TestCase(1, Restart.IndirectFreeKick)]
        public void ControlledOwnGoalDoesNotGiveOpponentsASetPiece(int side, Restart type)
        {
            var game = ReleasedRestart(side, type);
            var defender = game.Players[side * 11 + 5];
            game.Ball.X = defender.X;
            game.Ball.Y = defender.Y;
            game.Take(defender);
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).Success, Is.True);
            CrossUnattendedLine(game, side);
            var goal = game.Events.Single(e => e.Kind == EventKind.Goal);
            Assert.That((goal.Side, goal.PlayerId), Is.EqualTo((1 - side, defender.PersonId)));
            Assert.That(goal.Restart, Is.EqualTo(Restart.None));
        }

        [TestCase(Restart.DirectFreeKick, false, true)]
        [TestCase(Restart.IndirectFreeKick, false, false)]
        [TestCase(Restart.ThrowIn, false, false)]
        [TestCase(Restart.Corner, true, true)]
        [TestCase(Restart.IndirectFreeKick, true, true)]
        public void OpponentGoalAfterRestartRespectsDeflections(Restart type, bool deflected, bool counts)
        {
            var game = ReleasedRestart(0, type);
            if (deflected) game.Ball.LastTouch = 13;
            CrossUnattendedLine(game, 1);
            Assert.That(game.Query().HomeGoals, Is.EqualTo(counts ? 1 : 0));
            if (counts)
                Assert.That(game.Events.Single(e => e.Kind == EventKind.Goal).Restart, Is.EqualTo(type));
            else
                Assert.That(game.Events.Single(e => e.Kind == EventKind.Restart).Restart, Is.EqualTo(Restart.GoalKick));
        }
    }
}
