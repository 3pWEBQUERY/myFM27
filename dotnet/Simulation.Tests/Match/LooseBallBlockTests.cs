using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Vor der Torauslinie verbleibt noch ein ganzer Schritt. Eine
        // misslungene Annahme verhindert den bewussten Zugriff, das Schienbein
        // steht aber weiterhin in der Flugbahn.
        private MatchEngine LooseAtBoundary(int side, int offset, int speed, bool missed = true)
        {
            var game = AtBoundary(side, offset);
            var player = game.Players[(1 - side) * 11 + 2];
            player.X = player.TargetX = side == 0 ? 104600 : 400;
            var b = game.Ball;
            b.X = side == 0 ? 104300 : 700;
            b.VX = side == 0 ? speed : -speed;
            if (missed) game.MissedControl(player);
            return game;
        }

        [TestCase(0, 255, MatchAction.Through, 660)]
        [TestCase(1, -255, MatchAction.Through, 660)]
        [TestCase(0, -255, MatchAction.Shoot, 520)]
        [TestCase(1, 255, MatchAction.Shoot, 520)]
        public void LooseBallBlockBeforeLastStepCanProduceCorner(int side, int offset, MatchAction action, int speed)
        {
            var game = LooseAtBoundary(side, offset, speed);
            var b = game.Ball;
            b.Action = action;
            game.Step();
            Assert.That(game.Events.Select(e => e.Kind), Is.EqualTo(new[] { EventKind.Touch }));
            Assert.That(b.LastTouch, Is.EqualTo((1 - side) * 11 + 2));
            Assert.That(b.VY * offset, Is.Positive);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            for (int i = 0; i < 3 && game.Events.Count == 1; i++) game.Step();
            Assert.That(game.Events.Count, Is.EqualTo(2));
            Assert.That(game.Events[1].Restart, Is.EqualTo(Restart.Corner));
            Assert.That(game.Events[1].Side, Is.EqualTo(side));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LooseBallBlockRequiresOverlapBeforeLastStep(int side)
        {
            var game = LooseAtBoundary(side, 270, 660);
            game.Step();
            Assert.That(game.Events, Is.Empty);
            game.Step();
            Assert.That(game.Events.Single().Restart, Is.EqualTo(Restart.GoalKick));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LooseBallBlockBeforeBounceUsesIncomingVelocity(int side)
        {
            var game = LooseAtBoundary(side, 255, 660);
            var b = game.Ball;
            b.Z = 240; b.VZ = -210;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.Z, Is.InRange(160, 180));
            Assert.That(b.VZ, Is.Negative);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LooseBallBlockMissPreservesFlightAndSpin(int side)
        {
            var game = LooseAtBoundary(side, 720, 660);
            var b = game.Ball;
            b.Z = 240; b.VZ = -210; b.Spin = 12;
            var expected = new MatchBall { X = b.X, Y = b.Y, Z = b.Z, VX = b.VX, VZ = b.VZ, Spin = b.Spin };
            BallPhysics.Step(expected, PitchSurface.Dry);
            game.Step();
            Assert.That(game.Events, Is.Empty);
            Assert.That((b.X, b.Y, b.Z, b.VX, b.VY, b.VZ, b.Spin), Is.EqualTo(
                (expected.X, expected.Y, expected.Z, expected.VX, expected.VY, expected.VZ, expected.Spin)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LooseBallBlockDoesNotReplayIncomingPathAfterDirectClearance(int side)
        {
            var game = LooseAtBoundary(side, 0, 900, false);
            var defender = game.Players[(1 - side) * 11 + 2];
            var rival = game.Players[side * 11 + 9];
            var b = game.Ball;
            b.X = defender.X + 1050 * defender.Direction;
            defender.FacingX = -1000 * defender.Direction;
            defender.FacingY = 0;
            rival.X = rival.TargetX = defender.X + 700 * defender.Direction;
            rival.Y = rival.TargetY = defender.Y;
            game.MissedControl(rival);
            defender.Vision.Ball.See(b.X, b.Y, b.VX, b.VY, 0);
            defender.Vision.Contacts[rival.Index].See(rival.X, rival.Y, 0, 0, 0);

            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Pass && e.Action == MatchAction.Clear), Is.True);
            Assert.That(b.LastTouch, Is.EqualTo(defender.Index));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch && !e.Success), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LooseBallBlockDoesNotReplaceSuccessfulControl(int side)
        {
            var game = LooseAtBoundary(side, 0, 240, false);
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo((1 - side) * 11 + 2));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch && !e.Success), Is.False);
        }
    }
}
