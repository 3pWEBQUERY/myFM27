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

        // Partie 89 (3 gegen 2) in 4X. Der Spieler will nach einem
        // Dribbling abschirmen. Der nächste Kontakt ist acht Schritte
        // vor dem nächsten geplanten Blick fällig. Frühere Paraden
        // dieser Partie dürfen den Aufbau der Szene nicht beeinflussen.
        [Test]
        public void AFieldPlayerDoesNotPuntAtThePreviousShieldingPoint()
        {
            var game = Data.Value.Create(89, 3, 2);
            var carrier = game.Players.Single(p => p.PersonId == 122);
            var keeper = game.Players.Single(p => p.PersonId == 56);
            foreach (var p in game.Players) p.Active = p == carrier;
            carrier.X = carrier.TargetX = carrier.AimX = 95145;
            carrier.Y = carrier.TargetY = carrier.AimY = 22801;
            carrier.VX = carrier.VY = carrier.Speed = 0;
            carrier.Action = MatchAction.Hold;
            game.SetScene(carrier.Index);
            carrier.NextThink = 76;
            while (game.Tick < 67) game.Step();

            // Ball, Laufrichtung und altes Ziel direkt vor Schritt 4047.
            keeper.Active = true;
            keeper.NextThink = 76;
            (keeper.X, keeper.Y, keeper.VX, keeper.VY) = (102774, 31665, -14, -8);
            carrier.Vision.Contacts[keeper.Index].See(102778, 31667, 26, 15, 65);
            (carrier.X, carrier.Y, carrier.VX, carrier.VY) = (95553, 23062, 120, 77);
            (carrier.FacingX, carrier.FacingY) = (996, 93);
            (game.Ball.X, game.Ball.Y, game.Ball.Z) = (96319, 23754, 110);
            game.Ball.Action = MatchAction.Dribble;
            Assert.That(game.Query().Owner, Is.EqualTo(carrier.Index));
            Assert.That(carrier.Action, Is.EqualTo(MatchAction.Hold));
            Assert.That((carrier.AimX, carrier.AimY), Is.EqualTo((95145, 22801)));

            game.Step();
            TestContext.Progress.WriteLine($"Spieler 122 · {carrier.Action} · Ziel {carrier.AimX}/{carrier.AimY}");
            Assert.That(carrier.Action, Is.Not.EqualTo(MatchAction.Hold));
            Assert.That(carrier.Action, Is.Not.EqualTo(MatchAction.Clear));
            Assert.That(MatchMath.Distance(carrier.AimX, carrier.AimY, carrier), Is.GreaterThan(1500));
            Assert.That(carrier.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
        }
    }
}
