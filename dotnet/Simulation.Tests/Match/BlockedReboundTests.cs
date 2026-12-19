using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0)]
        [TestCase(1)]
        public void KeeperCanGatherOwnParryAfterABlockedClearance(int side)
        {
            var game = Game(30);
            var defender = game.Players[side * 11 + 4];
            var blocker = game.Players[(1 - side) * 11 + 9];
            var keeper = game.Players[side * 11];
            int X(int x) => side == 0 ? x : 105000 - x;
            game.SetScene(defender.Index);
            foreach (var p in game.Players)
            {
                p.Active = p == defender || p == keeper || p == blocker;
                p.X = p.TargetX = X(p == keeper ? 1430 : p == blocker ? 3350 : 7000);
                p.Y = p.TargetY = 34000;
                p.NextThink = 50;
            }
            keeper.Boost(PlayerAttribute.Handling, -20);
            keeper.Boost(PlayerAttribute.Pace, 20);
            keeper.Fatigue = 0;
            keeper.Y = 32182;
            keeper.TargetY = 45000;
            keeper.Speed = keeper.VY = 452;
            var b = game.Ball;
            b.X = X(2000); b.Y = 34000; b.Z = 1520;
            b.VZ = 50; b.VX = keeper.Direction * 1200;
            b.Action = MatchAction.Clear;

            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(blocker.Index));
            Assert.That(b.VX * keeper.Direction, Is.Negative);
            for (int i = 0; i < 3; i++) game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(keeper.Index));
            Assert.That(b.Age, Is.Zero);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(b.VY, Is.Positive);

            // Der Torhüter läuft quer zum Tor mit dem abgewehrten Ball mit.
            // Bis zur erneuten Freigabe ist kein zweiter Zugriff möglich.
            for (int i = 1; i < 5; i++)
            {
                game.Step();
                Assert.That(b.Age, Is.EqualTo(i));
                Assert.That(game.Query().Owner, Is.EqualTo(-1));
            }
            game.Step();
            TestContext.Progress.WriteLine($"Seite {side} · Schritt {game.Tick} · Ball {b.X}/{b.Y}/{b.Z} · Torhüter {keeper.X}/{keeper.Y} · Besitzer {game.Query().Owner}");
            Assert.That(game.Query().Owner, Is.EqualTo(keeper.Index));
            game.Step();
            Assert.That(b.Z, Is.EqualTo(1400));
        }
    }
}
