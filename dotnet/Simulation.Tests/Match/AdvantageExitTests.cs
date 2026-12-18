using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, false)]
        [TestCase(1, 0, false)]
        [TestCase(0, 68000, false)]
        [TestCase(1, 68000, false)]
        [TestCase(0, 0, true)]
        [TestCase(1, 68000, true)]
        public void ImmediateLossOverTheTouchlineRecallsAdvantage(int side, int edge, bool opponentTouch)
        {
            var game = Game();
            var victim = game.Players[side * 11 + 8];
            var defender = game.Players[(1 - side) * 11 + 4];
            int outward = edge == 0 ? -1 : 1;
            victim.X = 52500; victim.Y = edge - 360 * outward;
            victim.VX = victim.Direction * 150;
            defender.X = victim.X - victim.Direction * 700; defender.Y = victim.Y;
            game.SetScene(victim.Index);
            game.Ball.Y = edge - 80 * outward;
            game.Ball.VY = outward * 300;
            game.Foul(defender, victim, DuelResult.Foul, false);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            int x = defender.X, y = defender.Y;
            if (opponentTouch) game.Ball.LastTouch = defender.Index;

            game.Step();

            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Restart, Is.EqualTo(opponentTouch ? Restart.ThrowIn : Restart.DirectFreeKick));
            Assert.That(kick.Side, Is.EqualTo(side));
            if (!opponentTouch) Assert.That((kick.EndX, kick.EndY), Is.EqualTo((x, y)));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Foul), Is.EqualTo(1));
        }

        [TestCase(0, 0, 4700)]
        [TestCase(1, 0, 4700)]
        [TestCase(0, 68000, 4700)]
        [TestCase(1, 68000, 4700)]
        [TestCase(0, 0, 4900)]
        [TestCase(1, 0, 4900)]
        [TestCase(0, 68000, 4900)]
        [TestCase(1, 68000, 4900)]
        public void AdvantageCountsGroundGainedOnTheLastStepBeforeTheThrow(int side, int edge, int lead)
        {
            var game = Game();
            var victim = game.Players[side * 11 + 8];
            var defender = game.Players[(1 - side) * 11 + 4];
            int outward = edge == 0 ? -1 : 1;
            victim.X = 52500; victim.Y = edge - 360 * outward;
            victim.VX = victim.Direction * 150;
            defender.X = victim.X; defender.Y = victim.Y - outward * 700;
            game.SetScene(victim.Index);
            game.Foul(defender, victim, DuelResult.Foul, false);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            game.Ball.X = victim.X + victim.Direction * lead;
            game.Ball.Y = edge - 80 * outward;
            game.Ball.VX = victim.Direction * 300;
            game.Ball.VY = outward * 300;

            game.Step();

            bool used = lead == 4900;
            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Restart, Is.EqualTo(used ? Restart.ThrowIn : Restart.DirectFreeKick));
            Assert.That(kick.Side, Is.EqualTo(used ? 1 - side : side));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void ImmediateLossOverTheGoalLineRecallsAdvantageButKeepsAnEarnedCorner(int side, bool deflected)
        {
            var game = Game();
            var victim = game.Players[side * 11 + 8];
            var defender = game.Players[(1 - side) * 11 + 4];
            victim.X = side == 0 ? 104720 : 280;
            victim.Y = 9900;
            victim.VX = victim.Direction * 140;
            defender.X = victim.X - victim.Direction * 700; defender.Y = victim.Y;
            game.SetScene(victim.Index);
            game.Ball.VX = 450 * victim.Direction;
            game.Foul(defender, victim, DuelResult.Foul, false);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            int x = defender.X, y = defender.Y;
            if (deflected) game.Ball.LastTouch = defender.Index;

            game.Step();

            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Restart, Is.EqualTo(deflected ? Restart.Corner : Restart.DirectFreeKick));
            Assert.That(kick.Side, Is.EqualTo(side));
            if (!deflected) Assert.That((kick.EndX, kick.EndY), Is.EqualTo((x, y)));
        }
    }
}
