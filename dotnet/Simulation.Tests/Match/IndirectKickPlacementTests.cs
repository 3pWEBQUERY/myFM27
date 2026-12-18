using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, 0, 5500)]
        [TestCase(1, 0, 0, 5500)]
        [TestCase(0, 1200, 9160, 5500)]
        [TestCase(1, 1200, -9160, 5500)]
        [TestCase(0, 5499, -3400, 5500)]
        [TestCase(1, 5499, 3400, 5500)]
        [TestCase(0, 1200, -9161, 1200)]
        [TestCase(1, 1200, 9161, 1200)]
        [TestCase(0, 5501, 0, 5501)]
        [TestCase(1, 5501, 0, 5501)]
        [TestCase(0, 103000, 0, 103000)]
        [TestCase(1, 103000, 0, 103000)]
        public void AttackingIndirectFreeKickMovesOnlyToNearestPointOnGoalAreaLine(int side,
            int distance, int lateral, int expected)
        {
            var match = Game(73);
            int X(int d) => side == 0 ? 105000 - d : d;
            int y = 34000 + lateral;
            var player = match.Players[11 * side + 9];
            player.X = X(distance);
            player.Y = y;
            match.Stop(side, Restart.IndirectFreeKick, player.X, y, player.Index);
            Assert.That((match.Ball.X, match.Ball.Y), Is.EqualTo((X(expected), y)));
            Assert.That((player.TargetX, player.TargetY), Is.EqualTo((X(expected), y)));
            Assert.That((player.X, player.Y), Is.EqualTo((X(distance), y)));
            while (match.Tick < 600 && !match.Events.Any(e => e.Kind == EventKind.Pass)) match.Step();
            var kick = match.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(kick.Restart, Is.EqualTo(Restart.IndirectFreeKick));
            Assert.That((kick.X, kick.Y), Is.EqualTo((X(expected), y)));
            Assert.That(match.Ball.VX != 0 || match.Ball.VY != 0, Is.True);
        }
    }
}
