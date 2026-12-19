using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, -1)]
        [TestCase(0, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 1)]
        public void ADrivenSecondBallCanBeHeadedWideOfTheNearPost(int side, int wing)
        {
            var game = SecondBall(side, wing, -410, 6100, true);
            var defender = game.Players[side * 11 + 3];
            var clearance = game.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(clearance.PlayerId, Is.EqualTo(defender.PersonId));
            Assert.That(clearance.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(clearance.EndX, Is.EqualTo(side == 0 ? 0 : 105000));
            Assert.That((clearance.EndY - 34000) * wing, Is.GreaterThan(3660));
            Assert.That(game.Events.Any(e => e.Restart == Restart.Corner), Is.False);
            Assert.That(game.Ball.VX * defender.Direction, Is.Negative);
        }

        [TestCase(0, 410, 6100, true)]
        [TestCase(1, -410, 2500, true)]
        [TestCase(1, -410, 6100, false)]
        [TestCase(0, -110, 6100, true)]
        public void TheEscapeRouteMustNotDirectAnUnthreateningHeaderBackToGoal(
            int side, int pace, int lateral, bool retreating)
        {
            var game = SecondBall(side, 1, pace, lateral, retreating);
            var clearance = game.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(clearance.EndX, Is.Not.EqualTo(side == 0 ? 0 : 105000));
        }

        private MatchEngine SecondBall(int side, int wing, int pace, int lateral, bool retreating)
        {
            var game = Game(84);
            game.SetScene(-1);
            var p = game.Players[side * 11 + 3];
            var attacker = game.Players[(1 - side) * 11 + 9];
            p.X = side == 0 ? 6500 : 98500;
            p.Y = 34000 + lateral * wing;
            p.VX = retreating ? -180 * p.Direction : 0;
            p.FacingX = (retreating ? -1000 : 1000) * p.Direction;
            p.FacingY = 0;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y; b.Z = 1850; b.VZ = -160;
            b.LastTouch = attacker.Index; b.Action = MatchAction.Clear; b.Age = 16;
            b.VX = pace * p.Direction; b.VY = -300 * wing;
            p.Vision.Ball.See(b.X, b.Y, b.VX, b.VY, game.Tick);
            game.Take(p, airborne: true);
            return game;
        }
    }
}
