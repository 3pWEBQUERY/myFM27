using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Steilpass aus der Partie 984, Heim 4 gegen Gast 12. In der
        // Annahmephase wird der Gegner bereits auf Armlänge erkannt.
        private (MatchEngine game, MatchPlayer defender, MatchPlayer rival) PressedInterception(
            int side, int age = 0, int depth = 13539, MatchAction pass = MatchAction.Through)
        {
            var game = Game(984);
            var player = game.Players[11 * side + 3];
            var rival = game.Players[11 * (1 - side) + 9];
            var passer = game.Players[11 * (1 - side) + 8];
            int dir = player.Direction;
            game.SetScene(passer.Index);
            foreach (var other in game.Players)
                other.Active = other == player || other == rival || other == passer;
            player.X = side == 0 ? depth : 105000 - depth;
            player.Y = 34000 + dir * 1922;
            player.FacingX = dir * 1000; player.FacingY = 0;
            player.Reaction = 11;
            rival.X = player.X - dir * 604; rival.Y = player.Y + dir * 189;
            var b = game.Ball;
            b.X = player.X + dir * 133; b.Y = player.Y + dir * 166;
            b.VX = -760 * dir; b.VY = -162 * dir;
            b.Action = pass; b.Age = 25 + age; b.LastTouch = passer.Index;
            var view = player.Vision;
            view.Owner = -1; view.BallAction = b.Action;
            view.AttackingSide = passer.Side; view.BallAge = 24;
            view.Ball.See(b.X - (age + 1) * b.VX, b.Y - (age + 1) * b.VY, b.VX, b.VY, -age);
            view.Contacts[rival.Index].See(rival.X, rival.Y, 0, 0, -age);
            return (game, player, rival);
        }

        [TestCase(0, MatchAction.Through)]
        [TestCase(1, MatchAction.Through)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Cross)]
        [TestCase(1, MatchAction.Cross)]
        [TestCase(0, MatchAction.Switch)]
        [TestCase(1, MatchAction.Switch)]
        public void ObservedLowPassUnderImmediatePressureIsClearedAtFirstContact(int side, MatchAction pass)
        {
            var (game, p, _) = PressedInterception(side, 3, pass: pass);
            int x = game.Ball.X, y = game.Ball.Y;
            game.Take(p);
            var b = game.Ball;
            Assert.That(b.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(b.Age, Is.Zero);
            Assert.That((b.X, b.Y, b.LastTouch), Is.EqualTo((x, y, p.Index)));
            Assert.That(b.VY * p.Direction, Is.Positive);
            Assert.That(b.VX * p.Direction, Is.Positive);
            var release = game.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(release.Tick, Is.EqualTo(game.Tick));
            Assert.That(release.PlayerId, Is.EqualTo(p.PersonId));
            Assert.That(release.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch), Is.False);
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Recovery), Is.EqualTo(1));
            game.Step();
            Assert.That((b.X, b.Y), Is.Not.EqualTo((x, y)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void APreviouslySeenMarkerStillMattersButHisHiddenMovementDoesNot(int side)
        {
            var (game, p, rival) = PressedInterception(side, 3);
            rival.X = 51000;
            game.Take(p);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Clear));
            var (other, q, unseen) = PressedInterception(side);
            q.Vision.Contacts[unseen.Index].Known = false;
            other.Take(q);
            Assert.That(other.Ball.Action, Is.EqualTo(MatchAction.Hold));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void UnpreparedOrUncontestedReceiverRetainsTheNormalFirstTouch(int side)
        {
            foreach (var change in new Action<MatchEngine, MatchPlayer, MatchPlayer>[]
            {
                (m, p, q) => p.Vision.Ball.Known = false,
                (m, p, q) => p.Vision.BallAge--,
                (m, p, q) => p.Vision.BallAction = MatchAction.Foot,
                (m, p, q) => p.Vision.AttackingSide = p.Side,
                (m, p, q) => p.Vision.Owner = q.Index,
                (m, p, q) => p.Vision.Contacts[q.Index].SeenAt = -12,
                (m, p, q) => p.Vision.Contacts[q.Index].See(p.X + 5500, p.Y, 0, 0, 0),
                (m, p, q) => m.Ball.Z = 1150,
                (m, p, q) => m.Ball.Action = p.Vision.BallAction = MatchAction.Shoot
            })
            {
                var (game, p, rival) = PressedInterception(side);
                change(game, p, rival);
                game.Take(p);
                Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Hold));
                Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            }
        }

        [TestCase(0, 16500, 0, false)]
        [TestCase(1, 16500, 0, false)]
        [TestCase(0, 16367, 0, true)]
        [TestCase(1, 16367, 0, true)]
        [TestCase(0, 9000, 11, true)]
        [TestCase(1, 9000, 11, true)]
        [TestCase(0, 9000, 12, false)]
        [TestCase(1, 9000, 12, false)]
        public void ClearanceRequiresTheBallInTheBoxAndARecentObservation(int side, int depth, int age, bool clear)
        {
            var (game, p, _) = PressedInterception(side, age, depth);
            game.Take(p);
            Assert.That(game.Ball.Action, Is.EqualTo(clear ? MatchAction.Clear : MatchAction.Hold));
        }
    }
}
