using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static MatchEngine PreparePenaltyLineup(int side)
        {
            var game = Data.Value.Create(new MatchSetup(84, side == 0 ? 1 : 2, side == 0 ? 2 : 1)
                { Neutral = true });
            int x = side == 0 ? 94000 : 11000;
            int kicker = side * 11 + 9;
            game.Players[kicker].X = x;
            game.Players[kicker].Y = 34000;
            game.Stop(side, Restart.Penalty, x, 34000, kicker);
            return game;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PenaltyPreparationAlsoMovesAnAttackingKeeperOutOfTheArea(int side)
        {
            var game = PreparePenaltyLineup(side);
            var keeper = game.Players[11 * side];
            keeper.X = game.Ball.X;
            keeper.Y = game.Ball.Y;
            game.Stop(side, Restart.Penalty, game.Ball.X, game.Ball.Y, side * 11 + 9);
            Assert.That(MatchMath.Length(keeper.TargetX - keeper.X, keeper.TargetY - keeper.Y), Is.AtLeast(9150));
            Assert.That(side == 0 ? keeper.TargetX : MatchMath.LengthMm - keeper.TargetX, Is.LessThan(88500));
        }

        [TestCase(0, 90000, 10000, true)]
        [TestCase(1, 90000, 58000, true)]
        [TestCase(0, 90000, 13840, false)]
        [TestCase(1, 90000, 54160, false)]
        [TestCase(0, 94000, 10000, false)]
        [TestCase(1, 95000, 58000, false)]
        public void AttackingKeeperMayWaitWideButMustStayBehindTheSpot(int side, int depth, int y, bool legal)
        {
            var game = PreparePenaltyLineup(side);
            var keeper = game.Players[11 * side];
            keeper.X = side == 0 ? depth : MatchMath.LengthMm - depth;
            keeper.Y = y;
            game.Stop(side, Restart.Penalty, game.Ball.X, game.Ball.Y, side * 11 + 9);
            Assert.That(keeper.TargetY, Is.EqualTo(y));
            Assert.That(keeper.TargetX == keeper.X, Is.EqualTo(legal));
            Assert.That(side == 0 ? keeper.TargetX : MatchMath.LengthMm - keeper.TargetX, Is.LessThan(94000));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void OffBallPlayersWaitBehindThePenaltyArc(int side, bool atKick)
        {
            var game = PreparePenaltyLineup(side);
            int mark = game.Ball.X;
            if (atKick)
            {
                while (game.Tick < 700 && !game.Events.Any(e => e.Kind == EventKind.Shot)) game.Step();
                Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Restart, Is.EqualTo(Restart.Penalty));
            }
            foreach (var player in game.Players)
            {
                if (player.Index == 11 * side + 9 || player.Keeper && player.Side != side) continue;
                int x = atKick ? player.X : player.TargetX;
                int y = atKick ? player.Y : player.TargetY;
                Assert.That(side == 0 ? x : MatchMath.LengthMm - x, Is.LessThan(88500));
                Assert.That(MatchMath.Length(x - mark, y - 34000), Is.AtLeast(9150),
                    $"Spieler {player.PersonId} bei ({x}, {y})");
            }
        }
    }
}
