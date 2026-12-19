using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 255, true)]
        [TestCase(1, 255, true)]
        [TestCase(0, 270, false)]
        [TestCase(1, 270, false)]
        public void SaveOrderChecksTheDefendersShinBeforeTheGloves(int side, int offset, bool touches)
        {
            var game = AtBoundary(side, 0);
            var defender = game.Players[(1 - side) * 11 + 2];
            var keeper = game.Players[(1 - side) * 11];
            int X(int x) => side == 0 ? x : 105000 - x;
            defender.X = defender.TargetX = X(104000);
            defender.Y = defender.TargetY = 37400 - offset;
            keeper.X = keeper.TargetX = X(104900);
            keeper.Y = keeper.TargetY = 36600;
            var b = game.Ball;
            b.X = X(103300);
            b.Y = 37400;
            b.VX = 1400 * -keeper.Direction;
            b.Action = MatchAction.Shoot;
            b.Age = 15;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(touches ? defender.Index : keeper.Index));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.EqualTo(!touches));
            if (!touches) return;
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.VY, Is.Positive);
            for (int i = 0; i < 4 && game.Events.Count == 1; i++) game.Step();
            Assert.That(game.Events[1].Restart, Is.EqualTo(Restart.Corner));
            Assert.That(game.Events[1].Side, Is.EqualTo(side));
        }
    }
}
