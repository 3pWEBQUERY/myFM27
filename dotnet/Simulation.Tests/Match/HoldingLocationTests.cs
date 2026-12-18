using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Beim Festhalten liegt der Kontakt am Körper des Gegners.
        // Ball und Standbein des Verteidigers sind auf der anderen Seite der Linie.
        [TestCase(0, 87900, 34000, 88500, 34000, true)]
        [TestCase(1, 87900, 34000, 88500, 34000, true)]
        [TestCase(0, 88600, 34000, 87900, 34000, false)]
        [TestCase(1, 88600, 34000, 87900, 34000, false)]
        [TestCase(0, 91200, 13200, 91200, 13840, true)]
        [TestCase(1, 91200, 54800, 91200, 54160, true)]
        [TestCase(0, 91200, 13900, 91200, 13200, false)]
        [TestCase(1, 91200, 54100, 91200, 54800, false)]
        public void HoldingUsesTheHeldPlayerAtThePenaltyAreaBoundary(int side,
            int from, int y, int held, int heldY, bool inside)
        {
            var game = Game();
            var victim = game.Players[11 * side + 8];
            var offender = game.Players[11 * (1 - side) + 3];
            int X(int depth) => side == 0 ? depth : MatchMath.LengthMm - depth;
            victim.X = X(held); victim.Y = heldY;
            game.SetScene(victim.Index);
            game.Ball.X = offender.X = X(from);
            game.Ball.Y = offender.Y = y;

            game.Foul(offender, victim, DuelResult.TacticalFoul, false);

            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Side, Is.EqualTo(side));
            Assert.That(kick.Restart, Is.EqualTo(inside ? Restart.Penalty : Restart.DirectFreeKick));
            Assert.That(kick.EndX, Is.EqualTo(inside ? X(94000) : victim.X));
            Assert.That(kick.EndY, Is.EqualTo(inside ? 34000 : victim.Y));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Yellow), Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HoldingInsideRemainsASendingOffWhenTheDefenderStandsOutside(int side)
        {
            var game = Game();
            var victim = game.Players[11 * side + 10];
            var offender = game.Players[11 * (1 - side) + 3];
            foreach (var p in game.Players) p.X = 52500;
            victim.X = side == 0 ? 88800 : 16200;
            victim.Y = 34000; victim.VX = 170 * victim.Direction;
            game.SetScene(victim.Index);
            offender.X = victim.X - 700 * victim.Direction;
            offender.Y = victim.Y;

            game.Foul(offender, victim, DuelResult.TacticalFoul, false);

            Assert.That(game.Suspended, Is.EquivalentTo(new[] { offender.PersonId }));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Restart).Restart, Is.EqualTo(Restart.Penalty));
        }
    }
}
