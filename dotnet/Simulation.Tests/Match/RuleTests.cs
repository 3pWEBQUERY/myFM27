using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(Restart.None, true)]
        [TestCase(Restart.DirectFreeKick, true)]
        [TestCase(Restart.Corner, false)]
        [TestCase(Restart.ThrowIn, false)]
        [TestCase(Restart.GoalKick, false)]
        public void OffsideIsFrozenAtPassAndOnlyPenalisedOnInvolvement(Restart kind, bool punish)
        {
            var game = Game(); game.SetScene(-1);
            foreach (var p in game.Players) { p.X = p.Side == 0 ? 46000 : 70000; p.Y = 32000; }
            game.Players[11].X = 102000;
            var runner = game.Players[10];
            runner.X = 80000;
            game.Ball.X = 65000;
            game.MarkOffside(game.Players[9], kind);
            Assert.That(game.Events, Is.Empty);
            runner.X = 68000;
            game.Take(runner);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Offside), Is.EqualTo(punish));
        }

        [TestCase(Restart.KickOff)]
        [TestCase(Restart.GoalKick)]
        [TestCase(Restart.ThrowIn)]
        [TestCase(Restart.Corner)]
        [TestCase(Restart.DirectFreeKick)]
        [TestCase(Restart.IndirectFreeKick)]
        [TestCase(Restart.Penalty)]
        [TestCase(Restart.DropBall)]
        public void EveryRestartMovesTheBallPhysically(Restart restart)
        {
            var game = Game();
            game.SetScene(restart == Restart.GoalKick ? 0 : 9, restart);
            game.Step();
            var b = game.Ball;
            Assert.That(Math.Abs(b.VX) + Math.Abs(b.VY) + Math.Abs(b.VZ) + b.Z, Is.GreaterThan(110));
            Assert.That(game.Query().HomeGoals + game.Query().AwayGoals, Is.Zero);
        }

        [Test]
        public void RecklessFoulsInTheBoxProduceACardAndAPhysicalPenalty()
        {
            var game = Game();
            game.SetScene(9);
            var defender = game.Players[12]; defender.X = 96000; defender.Y = 34000;
            game.Players[9].X = 96000;
            game.Foul(defender, game.Players[9], DuelResult.Reckless, false);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Red || e.Kind == EventKind.Yellow), Is.True);
            Assert.That(game.Events.Any(e => e.Restart == Restart.Penalty), Is.True);
            Assert.That(game.Query().HomeGoals, Is.Zero);
        }

        [Test]
        public void ExpectedGoalsDescribeTheSituationBeforeTheKick()
        {
            int Xg(int d, int y, int pressure) => MatchEngine.ExpectedGoals(d, y, pressure, ShotKind.Power, Restart.None);
            Assert.That(Xg(5500, 0, 10), Is.GreaterThan(Xg(22000, 0, 10)));
            Assert.That(Xg(10000, 0, 10), Is.GreaterThan(Xg(10000, 9000, 10)));
            Assert.That(Xg(10000, 0, 10), Is.GreaterThan(Xg(10000, 0, 90)));
        }
    }
}
