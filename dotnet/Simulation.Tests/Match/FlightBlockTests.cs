using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, MatchAction.Cross, 1270, 360)]
        [TestCase(1, MatchAction.Cross, 1270, -360)]
        [TestCase(0, MatchAction.Switch, 1610, -235)]
        [TestCase(1, MatchAction.Switch, 1610, 235)]
        public void FlightBlockAfterMissedControlCanDeflectAnAirbornePassBehind(int side,
            MatchAction action, int height, int offset)
        {
            var game = LooseAtBoundary(side, offset, 500);
            var b = game.Ball;
            b.Z = height;
            b.Action = action;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo((1 - side) * 11 + 2));
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.VY * offset, Is.Positive);
            Assert.That(b.X, Is.InRange(0, 105000));
            for (int i = 0; i < 4 && game.Events.Count == 1; i++) game.Step();
            Assert.That(game.Events[1].Restart, Is.EqualTo(Restart.Corner));
            Assert.That(game.Events[1].Side, Is.EqualTo(side));
        }

        [TestCase(0, 1270, 390)]
        [TestCase(1, 1610, -250)]
        [TestCase(0, 2200, 0)]
        public void FlightBlockRequiresActualOverlapOnTheWayToTheEndLine(int side, int height, int offset)
        {
            var game = LooseAtBoundary(side, offset, 500);
            game.Ball.Action = MatchAction.Cross;
            game.Ball.Z = height;
            game.Step();
            Assert.That(game.Events, Is.Empty);
            game.Step();
            Assert.That(game.Events.Single().Restart, Is.EqualTo(Restart.GoalKick));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FlightBlockOfAFastCrossBeforeBounceRetainsTheDescendingVelocity(int side)
        {
            var game = LooseAtBoundary(side, 255, 670);
            var b = game.Ball;
            b.Action = MatchAction.Cross;
            b.Z = 240;
            b.VZ = -210;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.VZ, Is.EqualTo(-222));
            Assert.That(b.Z, Is.InRange(160, 180));
        }
    }
}
