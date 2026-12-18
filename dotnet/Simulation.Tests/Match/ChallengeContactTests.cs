using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 87400, 88800, 88500, true)]
        [TestCase(1, 87400, 88800, 88500, true)]
        [TestCase(0, 87399, 88799, 88499, false)]
        [TestCase(1, 87399, 88799, 88499, false)]
        [TestCase(0, 89600, 88200, 88500, true)]
        [TestCase(1, 89600, 88200, 88500, true)]
        [TestCase(0, 89599, 88199, 88499, false)]
        [TestCase(1, 89599, 88199, 88499, false)]
        [TestCase(0, 87800, 88800, 88500, true)]
        [TestCase(1, 87800, 88800, 88500, true)]
        [TestCase(0, 89199, 88199, 88499, false)]
        [TestCase(1, 89199, 88199, 88499, false)]
        public void ExtendedLegUsesPointOfContactAtTheArea(int side, int origin, int runner, int contact, bool inside)
        {
            var game = Game();
            var attacker = game.Players[side * 11 + 9];
            var defender = game.Players[(1 - side) * 11 + 3];
            int X(int depth) => side == 0 ? depth : MatchMath.LengthMm - depth;
            attacker.X = X(runner); defender.X = X(origin);
            attacker.Y = defender.Y = 34000;
            game.SetScene(attacker.Index);
            game.Ball.X = defender.X;

            game.Foul(defender, attacker, DuelResult.Foul, false);

            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Side, Is.EqualTo(side));
            Assert.That(kick.Restart, Is.EqualTo(inside ? Restart.Penalty : Restart.DirectFreeKick));
            Assert.That(kick.EndX, Is.EqualTo(X(inside ? 94000 : contact)));
            Assert.That(kick.EndY, Is.EqualTo(34000));
        }

        [TestCase(0, 12740, 14140, true)]
        [TestCase(1, 55260, 53860, true)]
        [TestCase(1, 12739, 14139, false)]
        [TestCase(0, 55261, 53861, false)]
        public void ExtendedLegAcrossTheSideOfTheAreaCanAlsoBeReckless(int side, int from, int to, bool penalty)
        {
            var game = Game();
            var runner = game.Players[side * 11 + 9];
            var defender = game.Players[(1 - side) * 11 + 3];
            runner.X = defender.X = side == 0 ? 91000 : 14000;
            runner.Y = to; defender.Y = from;
            game.SetScene(runner.Index);
            game.Ball.Y = from;

            game.Foul(defender, runner, DuelResult.Reckless, false);

            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That(kick.Restart, Is.EqualTo(penalty ? Restart.Penalty : Restart.DirectFreeKick));
            Assert.That(kick.EndY, Is.EqualTo(penalty ? 34000 : to + 300 * System.Math.Sign(from - to)));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Yellow), Is.EqualTo(1));
        }

        [TestCase(0, 88800, true)]
        [TestCase(1, 88800, true)]
        [TestCase(0, 88799, false)]
        [TestCase(1, 88799, false)]
        public void ExtendedLegDenialUsesTheSamePointForTheCardAndTheRestart(int side, int depth, bool penalty)
        {
            var game = Game();
            foreach (var player in game.Players) player.X = 52500;
            var striker = game.Players[side * 11 + 10];
            var defender = game.Players[(1 - side) * 11 + 3];
            striker.X = side == 0 ? depth : 105000 - depth;
            striker.VX = 170 * striker.Direction;
            defender.X = striker.X - 1400 * striker.Direction;
            striker.Y = defender.Y = 34000;
            game.SetScene(striker.Index);

            game.Foul(defender, striker, DuelResult.Foul, false);

            Assert.That(game.Events.Single(e => e.Kind == EventKind.Restart).Restart,
                Is.EqualTo(penalty ? Restart.Penalty : Restart.DirectFreeKick));
            Assert.That(game.Events.Single(e => e.Kind is EventKind.Yellow or EventKind.Red).Kind,
                Is.EqualTo(penalty ? EventKind.Yellow : EventKind.Red));
            Assert.That(defender.Active, Is.EqualTo(penalty));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExtendedLegDiagonalContactRemainsFixedOnRecall(int side)
        {
            var game = Game();
            var runner = game.Players[side * 11 + 9];
            var defender = game.Players[(1 - side) * 11 + 3];
            runner.X = 52500; runner.Y = 28000;
            runner.VX = 130 * runner.Direction;
            defender.X = runner.X - 800 * runner.Direction; defender.Y = 28600;
            game.SetScene(runner.Index);
            game.Foul(defender, runner, DuelResult.Foul, false);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            runner.X += 150 * runner.Direction;
            defender.Y += 120;
            game.Take(defender);
            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That((kick.Restart, kick.EndX, kick.EndY),
                Is.EqualTo((Restart.DirectFreeKick, 52500 - 240 * runner.Direction, 28180)));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void CollisionRiskDependsOnThePathsOfBothBodies(int side, bool booked)
        {
            var game = Game();
            var runner = game.Players[side * 11 + 9];
            var defender = game.Players[(1 - side) * 11 + 3];
            runner.X = 52500;
            defender.X = runner.X + 900 * runner.Direction;
            runner.Y = defender.Y = 34000;
            runner.VX = 90 * runner.Direction;
            defender.VX = -runner.VX;

            int Count(int across, int drift)
            {
                runner.VY = drift + across; defender.VY = drift - across;
                var random = new SimulationRandom(912);
                int fouls = 0;
                for (int n = 0; n < 10000; n++)
                    if (Duels.Challenge(defender, runner, 50, random, booked) >= DuelResult.Foul) fouls++;
                return fouls;
            }
            int front = Count(0, 0), passing = Count(160, 0);
            TestContext.Progress.WriteLine($"Zweikampf {side}/{booked} · frontal {front}, kreuzend {passing} von je 10000");
            Assert.That(front, Is.GreaterThan(passing));
            Assert.That(Count(0, 100), Is.EqualTo(front));
            Assert.That(Count(-160, 0), Is.EqualTo(passing));
        }
    }
}
