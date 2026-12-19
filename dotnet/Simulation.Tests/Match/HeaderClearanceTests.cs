using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 1, MatchAction.Cross)]
        [TestCase(1, 1, MatchAction.Cross)]
        [TestCase(0, -1, MatchAction.Cross)]
        [TestCase(1, -1, MatchAction.Cross)]
        [TestCase(0, 1, MatchAction.Switch)]
        [TestCase(1, -1, MatchAction.Switch)]
        public void FacingUpfieldWithSpaceAllowsAForwardHeader(int side, int wing, MatchAction delivery)
        {
            var game = Game(42);
            game.SetScene(-1);
            var defender = game.Players[side * 11 + 2];
            var opponent = game.Players[(1 - side) * 11 + 9];
            foreach (var p in game.Players) p.Active = p == defender || p == opponent;
            defender.X = side == 0 ? 6900 : 98100;
            defender.Y = 34000 + wing * 6100;
            defender.FacingX = defender.Direction * 1000;
            defender.FacingY = 0;
            opponent.X = defender.X + defender.Direction * 3000;
            opponent.Y = defender.Y;
            defender.Vision.Contacts[opponent.Index].See(opponent.X, opponent.Y, 0, 0, 0);
            var ball = game.Ball;
            ball.X = defender.X; ball.Y = defender.Y; ball.Z = 1830;
            ball.VY = -wing * 620; ball.Action = delivery;
            Assert.That(game.Pressure(defender), Is.GreaterThan(40));
            game.Take(defender, airborne: true);
            Assert.That(ball.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That((defender.AimX - defender.X) * defender.Direction, Is.Positive);
            Assert.That(ball.VX * defender.Direction, Is.Positive);
            Assert.That(ball.VY * wing, Is.Positive);
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void EmergencyHeaderNearTheLineAimsOutsideTheGoal(int side, int wing)
        {
            var game = Game(42);
            game.SetScene(-1);
            var defender = game.Players[side * 11 + 2];
            defender.X = side == 0 ? 420 : 104580;
            defender.Y = 34000 + wing * 2900;
            defender.FacingX = -defender.Direction * 1000;
            defender.FacingY = 0;
            defender.VX = -180 * defender.Direction;
            var ball = game.Ball;
            ball.X = defender.X; ball.Y = defender.Y; ball.Z = 1880;
            ball.VY = 500 * wing; ball.Action = MatchAction.Cross;
            game.Take(defender, airborne: true);
            Assert.That(ball.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(defender.AimX, Is.EqualTo(side == 0 ? 0 : 105000));
            Assert.That((defender.AimY - 34000) * wing, Is.GreaterThan(3770));
        }

        [TestCase(0, 1500, 0, 0, true)]
        [TestCase(1, 1500, 0, 0, true)]
        [TestCase(0, 1501, 0, 0, false)]
        [TestCase(1, 1501, 0, 0, false)]
        [TestCase(0, 2100, -180, 4, true)]
        [TestCase(1, 2100, -180, 4, true)]
        [TestCase(0, 1150, 200, 4, false)]
        [TestCase(1, 1150, 200, 4, false)]
        [TestCase(0, 950, 0, 30, false)]
        [TestCase(1, 950, 0, 30, false)]
        public void EmergencyHeaderUsesTheObservedRunWithinThePredictionWindow(
            int side, int distance, int velocity, int age, bool emergency)
        {
            var game = Game(42);
            game.SetScene(-1);
            var defender = game.Players[side * 11 + 2];
            var striker = game.Players[(1 - side) * 11 + 9];
            defender.X = side == 0 ? 8100 : 96900;
            defender.Y = 28500;
            defender.FacingX = defender.Direction * 1000;
            defender.FacingY = 0;
            striker.X = defender.X + defender.Direction * 950;
            striker.Y = defender.Y;
            defender.Vision.Contacts[striker.Index].See(defender.X + defender.Direction * distance,
                defender.Y, defender.Direction * velocity, 0, game.Tick - age);
            var b = game.Ball;
            b.X = defender.X; b.Y = defender.Y; b.Z = 1830;
            b.Action = MatchAction.Cross;
            game.Take(defender, airborne: true);
            Assert.That((defender.AimX - defender.X) * defender.Direction < 0, Is.EqualTo(emergency));
        }
    }
}
