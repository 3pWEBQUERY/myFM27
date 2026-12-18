using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine ShotAtStationaryKeeper(int x, int y, int z, int vx, int vz, int keeperX, int keeperY,
            PitchSurface surface = PitchSurface.Dry)
        {
            var game = Data.Value.Create(new MatchSetup(42) { Surface = surface });
            game.SetScene(-1);
            foreach (var p in game.Players) p.Active = p.Index == 11;
            var keeper = game.Players[11];
            keeper.NextThink = 12;
            keeper.X = keeper.TargetX = keeperX;
            keeper.Y = keeper.TargetY = keeperY;
            var ball = game.Ball;
            ball.Action = MatchAction.Shoot;
            ball.X = x; ball.Y = y; ball.Z = z;
            ball.VX = vx; ball.VY = 0; ball.VZ = vz;
            return game;
        }

        [Test]
        public void KeeperMeetsLevelShotAtFlightHeightBeforeEndOfStepDragAndGravity()
        {
            // Der erste halbe Schwerkraftschritt hebt die 12 mm Steigung auf.
            // Die zweite Hälfte wirkt erst nach dem Kontakt auf der geraden Bahn.
            var game = ShotAtStationaryKeeper(101000, 34000, 800, 1500, 12, 101600, 34000);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.True);
            Assert.That(game.Ball.Z, Is.EqualTo(800));
        }

        [TestCase(30170, 30980, -1)]
        [TestCase(37830, 37020, 1)]
        public void KeeperInsideTheGoalCannotSaveAnOutsidePostRebound(int y, int keeperY, int outward)
        {
            // 110 mm ausserhalb der Pfostenachse, danach noch weiter nach aussen.
            // Die seitliche Lücke zum stehenden Keeper beträgt immer mindestens 810 mm.
            var game = ShotAtStationaryKeeper(103760, y, 800, 1300, 12, 104800, keeperY);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.False);
            Assert.That(game.Ball.VY * outward, Is.Positive);
            Assert.That((game.Ball.Y - y) * outward, Is.Positive);
        }

        [Test]
        public void KeeperCanInterceptTheIncomingShotBeforeItWouldHitThePost()
        {
            var game = ShotAtStationaryKeeper(103760, 30170, 800, 1300, 12, 104160, 30170);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.True);
            Assert.That(game.Ball.X, Is.EqualTo(104160).Within(1));
        }

        [Test]
        public void KeeperCanSaveAReboundAfterThePostOnlyOnce()
        {
            // Der frühe Pfostentreffer lenkt den Ball zum wartenden Torhüter.
            var game = ShotAtStationaryKeeper(104700, 30170, 800, 1300, 12, 104860, 29400);
            game.Step();
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Save), Is.EqualTo(1));
            Assert.That(game.Ball.Y, Is.EqualTo(29400).Within(2));
        }

        [Test]
        public void KeeperMeetsTheDescendingBallBeforeItWouldBounce()
        {
            // Sinkflug um 300 mm pro Schritt. Nach 600 von 1500 mm liegt
            // die Ballmitte auf 335 − 120 = 215 mm. Erst bei 1125 mm käme der Boden.
            var game = ShotAtStationaryKeeper(101000, 34000, 335, 1500, -288, 101600, 34000);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.True);
            Assert.That(game.Ball.Z, Is.EqualTo(215).Within(1));
        }
    }
}
