using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine AtBoundary(int side, int offset, bool possession = false)
        {
            var game = Game();
            var passer = game.Players[side * 11 + 5];
            var defender = game.Players[(1 - side) * 11 + 2];
            // Die letzte Mannschaft bleibt am Ball. Ausser beim Dribbling löst
            // sich der Ball im ersten Schritt aus der Reichweite des Passgebers.
            game.SetScene(passer.Index);
            foreach (var p in game.Players) p.NextThink = 20;
            int X(int x) => side == 0 ? x : 105000 - x;
            defender.X = defender.TargetX = X(104800);
            defender.Y = defender.TargetY = 21600;
            var b = game.Ball;
            b.X = X(104550); b.Y = defender.Y + offset;
            b.VX = passer.Direction * 660;
            b.Action = possession ? MatchAction.Dribble : MatchAction.Through;
            b.LastTouch = passer.Index;
            if (possession)
            {
                passer.X = passer.TargetX = X(104100);
                passer.Y = passer.TargetY = b.Y;
            }
            return game;
        }

        [TestCase(0, 255)]
        [TestCase(1, 255)]
        [TestCase(0, -255)]
        [TestCase(1, -255)]
        [TestCase(0, 255, true)]
        [TestCase(1, 255, true)]
        [TestCase(0, -255, true)]
        [TestCase(1, -255, true)]
        public void ExitBlockOffShinLeadsToCornerOnlyAfterBallCrosses(int side, int offset, bool possession = false)
        {
            var game = AtBoundary(side, offset, possession);
            var b = game.Ball;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.LastTouch, Is.EqualTo((1 - side) * 11 + 2));
            Assert.That(b.X, Is.InRange(0, 105000));
            Assert.That(b.VY * offset, Is.Positive);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            game.Step();
            Assert.That(game.Events.Count, Is.EqualTo(2));
            Assert.That(game.Events[1].Restart, Is.EqualTo(Restart.Corner));
            Assert.That(game.Events[1].Side, Is.EqualTo(side));
        }

        [TestCase(0, 270)]
        [TestCase(1, 271)]
        [TestCase(0, 270, true)]
        [TestCase(1, 271, true)]
        public void ExitBlockRequiresOverlapRegardlessOfPossession(int side, int offset, bool possession = false)
        {
            var game = AtBoundary(side, offset, possession);
            game.Step();
            var restart = game.Events.Single();
            Assert.That(restart.Restart, Is.EqualTo(Restart.GoalKick));
            Assert.That(restart.Side, Is.EqualTo(1 - side));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExitBlockOnGoalLineCanKeepSlowShotInPlay(int side)
        {
            var game = AtBoundary(side, 0);
            var p = game.Players[(1 - side) * 11 + 2];
            var b = game.Ball;
            b.X = side == 0 ? 104620 : 380;
            p.X = p.TargetX = side == 0 ? 104950 : 50;
            p.Y = p.TargetY = b.Y = 34000;
            b.Action = MatchAction.Shoot;
            b.VX = side == 0 ? 520 : -520;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.VX * p.Direction, Is.Positive);
            Assert.That(game.Query().HomeGoals + game.Query().AwayGoals, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExitBlockDoesNotDuplicateKeeperSave(int side)
        {
            var game = AtBoundary(side, 0);
            var k = game.Players[(1 - side) * 11];
            var b = game.Ball;
            b.X = side == 0 ? 104620 : 380;
            k.X = k.TargetX = side == 0 ? 104950 : 50;
            k.Y = k.TargetY = b.Y = 34000;
            b.Action = MatchAction.Shoot;
            b.VX = side == 0 ? 520 : -520;
            game.Step();
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Save), Is.EqualTo(1));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch && !e.Success), Is.False);
            Assert.That(b.LastTouch, Is.EqualTo(k.Index));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExitBlockAtTouchlineChangesThrowInSide(int edge)
        {
            var game = AtBoundary(0, 0);
            var p = game.Players[13];
            var b = game.Ball;
            p.X = p.TargetX = 90000;
            p.Y = p.TargetY = edge == 0 ? 200 : 67800;
            b.X = p.X + 255; b.Y = edge == 0 ? 450 : 67550;
            b.VX = 0; b.VY = edge == 0 ? -660 : 660;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            game.Step();
            Assert.That(game.Events.Count, Is.EqualTo(2));
            Assert.That(game.Events[1].Restart, Is.EqualTo(Restart.ThrowIn));
            Assert.That(game.Events[1].Side, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExitBlockBeforeBounceUsesIncomingVelocity(int side)
        {
            var game = AtBoundary(side, 255);
            var b = game.Ball;
            b.Z = 240; b.VZ = -210;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(EventKind.Touch));
            Assert.That(b.Z, Is.InRange(180, 200));
            Assert.That(b.VZ, Is.Negative);
        }

        [TestCase(0, 90, 284, 21, 72, true)]
        [TestCase(1, 90, 284, 21, 72, true)]
        [TestCase(0, 90, 330, 21, 72, false)]
        [TestCase(1, 90, 330, 21, 72, false)]
        [TestCase(0, 110, 246, 1, 1, true)]
        [TestCase(1, 110, 246, 1, 1, true)]
        [TestCase(0, 110, 248, 1, 1, false)]
        [TestCase(1, 110, 248, 1, 1, false)]
        public void ExitBlockOnLastMillimetresRequiresContactBeforeExit(int side, int over, int offset,
            int vx, int vy, bool contact)
        {
            var game = AtBoundary(side, 0);
            var p = game.Players[(1 - side) * 11 + 2];
            var b = game.Ball;
            p.X = p.TargetX = side == 0 ? 105000 : 0;
            b.X = side == 0 ? 105000 + over : -over;
            b.Y = p.Y - offset;
            b.VX = side == 0 ? vx : -vx;
            b.VY = vy;
            game.Step();
            Assert.That(game.Events.Single().Kind, Is.EqualTo(contact ? EventKind.Touch : EventKind.Restart));
            if (contact) Assert.That(b.X, Is.InRange(-110, 105110));
            else Assert.That(game.Events[0].Restart, Is.EqualTo(Restart.GoalKick));
        }
    }
}
