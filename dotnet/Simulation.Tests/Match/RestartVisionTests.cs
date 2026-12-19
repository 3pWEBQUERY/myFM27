using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Anders als in der isolierten Standardszene haben die Spieler vor
        // der Unterbrechung schon Ball und Gegenspieler beobachtet.
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void ExperiencedCornerMarkerSeesTheDeliveryAsEarlyAsAFreshPlayer(int side, int y)
        {
            var game = PrepareCorner(side, y);
            var fresh = PrepareCorner(side, y);
            var defender = game.Players[(1 - side) * 11 + 2];
            var other = fresh.Players[defender.Index];
            defender.Vision.Observe(defender, game.Players, game.Ball, -1, side, 0);
            var kick = DeliverCorner(game);
            DeliverCorner(fresh);
            Assert.That(defender.Vision.NextScan, Is.LessThan(kick.Tick));
            fresh.Step();
            game.Step();
            Assert.That(other.Vision.Ball.SeenAt, Is.EqualTo(fresh.Tick));
            Assert.That(defender.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
            Assert.That(defender.Vision.Ball.Known, Is.True);
            Assert.That(defender.Vision.Ball.VY, Is.EqualTo(other.Vision.Ball.VY));
            Assert.That(defender.Vision.NextScan, Is.EqualTo(other.Vision.NextScan));
            Assert.That(defender.Reaction, Is.EqualTo(other.Reaction));
        }

        [TestCase(0, Restart.Corner)]
        [TestCase(1, Restart.Corner)]
        [TestCase(0, Restart.Penalty)]
        [TestCase(1, Restart.Penalty)]
        [TestCase(0, Restart.DirectFreeKick)]
        [TestCase(1, Restart.DirectFreeKick)]
        [TestCase(0, Restart.ThrowIn)]
        [TestCase(1, Restart.ThrowIn)]
        public void KeeperFacingTheRestartDoesNotLookAwayBecauseOfAnOverdueScan(int side, Restart type)
        {
            var game = Game(104);
            var keeper = game.Players[(1 - side) * 11];
            keeper.Vision.Observe(keeper, game.Players, game.Ball, -1, 1 - side, game.Tick);
            var taker = game.Players[side * 11 + 4];
            int x = type switch { Restart.Corner => 105000, Restart.Penalty => 94000, _ => 83500 };
            taker.X = side == 0 ? x : 105000 - x;
            taker.Y = type is Restart.Corner or Restart.ThrowIn ? 68000 : 34000;
            game.Stop(side, type, taker.X, taker.Y, taker.Index);
            while (game.Tick < 700 && !game.Events.Any(e => e.Restart == type &&
                e.Kind is EventKind.Shot or EventKind.Pass)) game.Step();
            Assert.That(game.Tick, Is.LessThan(700));
            Assert.That((keeper.FacingX * (game.Ball.X - keeper.X) +
                keeper.FacingY * (game.Ball.Y - keeper.Y)), Is.Positive);
            game.Step();
            Assert.That(keeper.Vision.Ball.Known, Is.True);
            Assert.That(keeper.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void RestartDoesNotRevealContactsBehindThePlayerOrRestoreOldPositions(int side)
        {
            var game = PrepareCorner(side, 0);
            var defender = game.Players[11 * (1 - side) + 3];
            var rival = game.Players[11 * side + 7];
            Motion.Face(defender, rival.X, rival.Y);
            defender.Vision.Observe(defender, game.Players, game.Ball, -1, side, 0);
            Assert.That(defender.Vision.Contacts[rival.Index].Known, Is.True);
            DeliverCorner(game);
            rival.X = defender.X;
            rival.Y = defender.Y + 5000;
            defender.FacingX = 0;
            defender.FacingY = -1000;
            game.Step();
            Assert.That(defender.Vision.Contacts[rival.Index].Known, Is.False);
            Assert.That(defender.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
        }
    }
}
