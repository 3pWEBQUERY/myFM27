using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Auch beim Ablauf zwischen zwei Blicken darf das bisherige Ziel
        // direkt an den Füssen nicht zum Ziel einer Klärung werden.
        [TestCase(0, 22000)]
        [TestCase(1, 22000)]
        [TestCase(0, 77000)]
        [TestCase(1, 77000)]
        [TestCase(0, 98500)]
        [TestCase(1, 98500)]
        public void ShieldingEndsWithAFreshDecisionInsteadOfClearingAtOnesFeet(int side, int depth)
        {
            var game = Game(271);
            var p = game.Players[11 * side + 9];
            foreach (var player in game.Players) player.Active = player == p;
            p.X = p.TargetX = p.AimX = side == 0 ? depth : 105000 - depth;
            p.Y = p.TargetY = p.AimY = 34000;
            p.Speed = p.VX = p.VY = 0;
            p.FacingX = p.Direction * 1000;
            p.FacingY = 0;
            p.Action = MatchAction.Hold;
            game.SetScene(p.Index);
            p.NextThink = 90;
            for (int i = 0; i < 60; i++) game.Step();
            Assert.That(p.Action, Is.EqualTo(MatchAction.Hold));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch), Is.True);
            Assert.That(game.Events.Any(e => e.Kind is EventKind.Pass or EventKind.Shot), Is.False);
            // Erster Kontakt bei Schritt 4, dann jeweils acht Schritte.
            // Der erste fällige Kontakt nach der Grenze liegt bei 68.
            Assert.That(game.Events.Last(e => e.Kind == EventKind.Touch).Tick, Is.EqualTo(60));
            while (game.Tick < 68) game.Step();
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(68));
            Assert.That(p.Action, Is.Not.EqualTo(MatchAction.Hold));
            Assert.That(p.Action, Is.Not.EqualTo(MatchAction.Clear));
            Assert.That(MatchMath.Distance(p.AimX, p.AimY, p), Is.GreaterThan(1500));
            if (depth == 98500) Assert.That(p.Action, Is.EqualTo(MatchAction.Shoot));
        }

        [TestCase(42, 12, 1, 32008, 24)]
        [TestCase(89, 3, 2, 4047, 122)]
        public void AFieldPlayerDoesNotPuntAtThePreviousShieldingPoint(
            int seed, int home, int away, int tick, int player)
        {
            var game = Data.Value.Create((ulong)seed, home, away);
            while (game.Tick < tick - 1) game.Step();
            var carrier = game.Players.Single(p => p.PersonId == player);
            Assert.That(game.Query().Owner, Is.EqualTo(carrier.Index));
            game.Step();
            Assert.That(carrier.Action, Is.Not.EqualTo(MatchAction.Hold));
            Assert.That(MatchMath.Distance(carrier.AimX, carrier.AimY, carrier), Is.GreaterThan(1500));
        }
    }
}
