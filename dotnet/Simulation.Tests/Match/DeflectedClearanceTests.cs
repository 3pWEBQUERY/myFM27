using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, true, false)]
        [TestCase(1, true, false)]
        [TestCase(0, true, true)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(1, false, false)]
        [TestCase(0, false, true)]
        [TestCase(1, false, true)]
        public void KeeperMayCatchBlockedClearanceButNotDeliberateBackPass(int side, bool block, bool ownBlockOrClearance)
        {
            var game = Game(84);
            var defender = game.Players[side * 11 + 4];
            var blocker = game.Players[(ownBlockOrClearance ? side : 1 - side) * 11 + 9];
            var keeper = game.Players[side * 11];
            int X(int x) => side == 0 ? x : 105000 - x;
            game.SetScene(defender.Index);
            foreach (var p in game.Players)
            {
                p.Active = p == defender || p == keeper || (block && p == blocker);
                p.X = p.TargetX = X(p == keeper ? 1000 : p == blocker ? 3350 : 7000);
                p.Y = p.TargetY = 34000;
                p.NextThink = 50;
            }
            keeper.Boost(PlayerAttribute.Handling, 20);
            keeper.Fatigue = 0;
            var b = game.Ball;
            b.X = X(block ? 2000 : 3000);
            b.Y = 34000;
            b.Z = block ? 1520 : 110;
            b.VZ = block ? 50 : 0;
            b.VX = (block ? 1200 : -360) * keeper.Direction;
            b.Action = block || ownBlockOrClearance ? MatchAction.Clear : MatchAction.Foot;
            game.Step();
            if (block)
            {
                Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch && e.PlayerId == blocker.PersonId), Is.True);
                Assert.That(b.LastTouch, Is.EqualTo(blocker.Index));
                Assert.That(b.VX * keeper.Direction, Is.Negative);
            }
            for (int i = 0; i < 9 && game.Query().Owner < 0; i++) game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(keeper.Index));
            game.Step();
            Assert.That(b.Z, Is.EqualTo(block ? 1400 : 110));
        }
    }
}
