using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void KeeperLineContactPrecedesTheFullCrossingOnAnInwardDiagonal(int side, int flank)
        {
            var game = Game(42);
            game.SetSceneFlight(side * 11 + 9);
            var keeper = game.Players[(1 - side) * 11];
            int X(int x) => side == 0 ? x : 105000 - x;
            foreach (var p in game.Players) p.NextThink = 12;
            keeper.X = keeper.TargetX = X(104950);
            keeper.Y = keeper.TargetY = 34000;
            var b = game.Ball;
            b.X = X(104600);
            b.Y = 34000 - flank * 1500;
            b.Z = 800;
            b.VX = -keeper.Direction * 800;
            b.VY = flank * 900;
            b.VZ = 12;
            b.Age = 15;
            b.Action = MatchAction.Shoot;
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.True);
            int contact = X(b.X);
            int returnSpeed = keeper.Direction * b.VX;
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            game.Step();
            TestContext.Progress.WriteLine($"Seite {side}/{flank} · Abwehr bei {contact} mm · zurück {returnSpeed} mm pro Schritt · Fortsetzung {game.Events.Last().Restart}");
            Assert.That(contact, Is.InRange(104600, 105110));
            Assert.That(game.Events.Any(e => e.Restart == Restart.Corner), Is.False);
        }
    }
}
