using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine GroundShot(int side, int ahead, int across, out MatchPlayer player)
        {
            var game = Game(305);
            player = game.Players[11 * side + 9];
            foreach (var q in game.Players) q.Active = q == player;
            int sign = player.Direction;
            player.X = player.TargetX = side == 0 ? 94000 : 11000;
            player.Y = player.TargetY = 34000;
            game.SetScene(player.Index);
            game.Ball.X += ahead * sign;
            game.Ball.Y += across * sign;
            player.VX = player.VY = player.Speed = 0;
            player.FacingX = sign * 1000;
            player.FacingY = 0;
            player.Action = MatchAction.Shoot;
            player.AimX = side == 0 ? 105000 : 0;
            player.AimY = 34000;
            player.NextThink = 40;
            return game;
        }

        [TestCase(0, -296, 0)]
        [TestCase(1, -296, 0)]
        [TestCase(0, -700, 160)]
        [TestCase(1, -700, -160)]
        [TestCase(0, -1100, -190)]
        [TestCase(1, -1100, 190)]
        public void GroundShotBehindStandingLegRequiresASideTouch(int side, int ahead, int across)
        {
            var game = GroundShot(side, ahead, across, out var p);
            int x = game.Ball.X, y = game.Ball.Y;
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Shot), Is.False);
            var first = game.Events.Single(e => e.Kind == EventKind.Touch);
            Assert.That((first.Tick, first.EndX, first.EndY), Is.EqualTo((4, x, y)));
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(game.Ball.Y, Is.Not.EqualTo(y));
            Assert.That(Math.Abs(game.Ball.Y - y), Is.LessThan(220));
            if (across != 0) Assert.That((game.Ball.Y - y) * p.Direction * across, Is.Positive);
            for (int i = 0; i < 12 && !game.Events.Any(e => e.Kind == EventKind.Shot); i++) game.Step();
            var shot = game.Events.Single(e => e.Kind == EventKind.Shot);
            Assert.That(shot.Tick, Is.GreaterThan(first.Tick));
            Assert.That(shot.PlayerId, Is.EqualTo(p.PersonId));
            Assert.That(Math.Abs(shot.Y - p.Y), Is.GreaterThanOrEqualTo(270));
            Assert.That(shot.Shot, Is.Not.EqualTo(ShotKind.Header));
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 240)]
        [TestCase(1, 240)]
        public void SideTouchBringsATrailingBallWithinOneStrideOfThePlantFoot(int side, int pace)
        {
            var game = GroundShot(side, -740, 70, out var p);
            p.VX = pace * p.Direction;
            p.Speed = 75;
            p.TargetX = p.AimX;
            game.Ball.VX = p.VX;
            for (int i = 0; i < 15 && !game.Events.Any(e => e.Kind == EventKind.Shot); i++) game.Step();
            var shot = game.Events.Single(e => e.Kind == EventKind.Shot);
            Assert.That(shot.Tick, Is.GreaterThan(4));
            Assert.That((p.X - shot.X) * p.Direction, Is.LessThanOrEqualTo(270));
            Assert.That(Math.Abs(shot.Y - p.Y), Is.GreaterThanOrEqualTo(270));
        }

        // Im Fussraum steht der Spieler bereits direkt über dem Ball.
        // Dort reicht ein Schritt mit dem Standbein für den Abschluss.
        [TestCase(0, -133, 138)]
        [TestCase(1, -133, 138)]
        [TestCase(0, -269, 0)]
        [TestCase(1, -269, 0)]
        [TestCase(0, 400, 0)]
        [TestCase(1, 400, 0)]
        [TestCase(0, -240, 550)]
        [TestCase(1, -240, -550)]
        [TestCase(0, 0, 0)]
        [TestCase(1, 0, 0)]
        public void FreeShootingLegAllowsAnImmediateShot(int side, int ahead, int across)
        {
            var game = GroundShot(side, ahead, across, out _);
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Tick, Is.EqualTo(4));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch), Is.False);
        }
    }
}
