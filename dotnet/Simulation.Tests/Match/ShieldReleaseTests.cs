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

        // Partie 42 (12 gegen 1) in 4Y, direkt vor Schritt 32008.
        // Die Szene hängt so nicht von jeder früher ausgeführten Ecke ab.
        [Test]
        public void ShieldingUnderPressureDoesNotTurnIntoAPuntAtTheCarriersFeet()
        {
            var game = Data.Value.Create(42, 12, 1);
            var carrier = game.Players.Single(p => p.PersonId == 24);
            var mate = game.Players.Single(p => p.PersonId == 25);
            var marker = game.Players.Single(p => p.PersonId == 600);
            foreach (var p in game.Players) p.Active = p == carrier;
            carrier.X = carrier.AimX = carrier.TargetX = 25845;
            carrier.Y = carrier.AimY = carrier.TargetY = 44906;
            carrier.VX = carrier.VY = carrier.Speed = 0;
            carrier.Action = MatchAction.Hold;
            game.SetScene(carrier.Index);
            carrier.NextThink = 72;
            while (game.Tick < 67) game.Step();

            // Die beiden nächsten Spieler kommen für den fälligen Kontakt
            // hinzu. Der Empfänger ist aus der letzten Sichtung bekannt.
            mate.Active = marker.Active = true;
            mate.NextThink = marker.NextThink = 72;
            (mate.X, mate.Y, mate.VX, mate.VY) = (20374, 26854, -177, 44);
            (marker.X, marker.Y, marker.VX, marker.VY) = (26577, 45560, 14, 23);
            (carrier.FacingX, carrier.FacingY) = (934, 355);
            (game.Ball.X, game.Ball.Y) = (25962, 44990);
            carrier.Vision.Contacts[mate.Index].See(mate.X - 6 * mate.VX, mate.Y - 6 * mate.VY, mate.VX, mate.VY, 62);
            Assert.That(game.Query().Owner, Is.EqualTo(carrier.Index));
            Assert.That(carrier.Action, Is.EqualTo(MatchAction.Hold));
            Assert.That(MatchMath.Distance(carrier.AimX, carrier.AimY, carrier), Is.Zero);
            game.Step();
            Assert.That(carrier.Action, Is.Not.EqualTo(MatchAction.Hold));
            Assert.That(MatchMath.Distance(carrier.AimX, carrier.AimY, carrier), Is.GreaterThan(1500));
            Assert.That(carrier.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
            TestContext.Progress.WriteLine($"Abschirmen unter Druck · {carrier.Action}, Ziel {carrier.AimX}/{carrier.AimY}");
        }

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
