using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void AnUnpressuredDefenderCanSettleTheBallBeforeTheNextRelease()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[3]; p.X = 26000; p.Y = 29000;
            game.Ball.X = p.X; game.Ball.Y = p.Y; game.Ball.VX = 120;
            game.Take(p);
            for (int tick = 0; tick < 20; tick++) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Pass), Is.False);
            Assert.That(MatchMath.Distance(game.Ball.X, game.Ball.Y, p), Is.LessThan(1250));
            for (int tick = 0; tick < 80; tick++) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Pass), Is.True);
        }

        [Test]
        public void AControlledPassTravelsFurtherThanTheInitialTouch()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[3]; p.X = 32000; p.Y = 38000;
            game.Ball.X = p.X; game.Ball.Y = p.Y; game.Ball.VX = 320;
            game.Take(p);
            var ticks = 0;
            while (ticks++ < 110 && !game.Events.Any(e => e.Kind == EventKind.Pass)) game.Step();
            Assert.That(ticks, Is.LessThan(110));
            Assert.That(game.Ball.VX * game.Ball.VX + game.Ball.VY * game.Ball.VY, Is.GreaterThan(120 * 120));
        }
    }
}
