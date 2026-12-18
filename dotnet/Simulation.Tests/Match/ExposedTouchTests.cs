using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Schritt 30780, Startwert 47, Heim 6 gegen Gast 7. Spieler 335
        // hat den Ball über die eigene Reichweite vor den Fuss von 282 gelegt.
        private MatchEngine LongTouch(int side, Action<MatchEngine, MatchPlayer, MatchPlayer>? adjust = null)
        {
            var game = Game(47);
            var p = game.Players[11 * side + 9];
            var q = game.Players[11 * (1 - side) + 3];
            int d = p.Direction;
            foreach (var player in game.Players) player.Active = player == p || player == q;
            p.X = p.TargetX = 52500 - d * 19007;
            p.Y = p.TargetY = 34000 - d * 2945;
            q.X = q.TargetX = p.X - d * 1215;
            q.Y = q.TargetY = p.Y - d * 541;
            game.SetScene(p.Index);
            p.NextThink = q.NextThink = 20;
            var b = game.Ball;
            b.Action = MatchAction.Dribble;
            b.X = p.X - d * 1152;
            b.Y = p.Y - d * 230;
            b.VX = -250 * d;
            b.VY = 12 * d;
            b.Z = 110;
            b.Age = 11;
            q.LookX = q.FacingX = d * 200;
            q.LookY = q.FacingY = d * 980;
            q.Boost(PlayerAttribute.Anticipation, 20);
            q.Vision.Ball.See(b.X - 6 * b.VX + d * 81, b.Y - 6 * b.VY, b.VX, b.VY, -5);
            adjust?.Invoke(game, p, q);
            return game;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExposedTouchIsCollectedBeforeTheNextRoll(int side)
        {
            var g = LongTouch(side);
            var q = g.Players[11 * (1 - side) + 3];
            int x = g.Ball.X, y = g.Ball.Y;
            g.Step();
            Assert.That(g.Query().Owner, Is.EqualTo(q.Index));
            Assert.That(g.Ball.LastTouch, Is.EqualTo(q.Index));
            Assert.That((g.Ball.X, g.Ball.Y), Is.EqualTo((x, y)));
            Assert.That(g.Events.Single(e => e.Kind == EventKind.Recovery).PlayerId, Is.EqualTo(q.PersonId));
            Assert.That(g.Events.Any(e => e.Kind is EventKind.Duel or EventKind.Foul), Is.False);
            Assert.That(q.NextChallenge, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ExposedTouchRequiresSightReachAndReadiness(int side)
        {
            foreach (var adjust in new Action<MatchEngine, MatchPlayer, MatchPlayer>[] {
                (g,p,q) => q.NextChallenge = 2,
                (g,p,q) => g.MissedControl(q),
                (g,p,q) => q.Vision.Ball.Known = false,
                (g,p,q) => q.Vision.Ball.SeenAt = -24,
                (g,p,q) => { q.LookX *= -1; q.LookY *= -1; q.ViewCos = 0; },
                (g,p,q) => { q.FacingX *= -1; q.FacingY *= -1; },
                (g,p,q) => q.Vision.Ball.See(g.Ball.X, g.Ball.Y + 547 * p.Direction, 0, 0, 0),
                (g,p,q) => q.Y = q.TargetY = g.Ball.Y - 325 * p.Direction,
                (g,p,q) => g.Ball.VX = 271 * p.Direction,
                (g,p,q) => g.Ball.Z = 230,
                (g,p,q) => { p.X = p.TargetX = g.Ball.X + p.Direction * 1080; }
            })
            {
                var g = LongTouch(side, adjust);
                g.Step();
                Assert.That(g.Events.Any(e => e.Kind == EventKind.Recovery), Is.False, adjust.Method.Name);
                Assert.That(g.Events.Any(e => e.Kind == EventKind.Duel), Is.False, adjust.Method.Name);
            }
        }

        [TestCase(0, 320, true)]
        [TestCase(1, 320, true)]
        [TestCase(0, 321, false)]
        [TestCase(1, 321, false)]
        public void ExposedTouchUsesThePhysicalContactLimit(int side, int gap, bool expected)
        {
            var g = LongTouch(side, (match, p, q) =>
            {
                q.X = q.TargetX = match.Ball.X;
                q.Y = q.TargetY = match.Ball.Y - gap * p.Direction;
                match.Ball.VX = -270 * p.Direction;
                match.Ball.VY = 0;
                match.Ball.Action = MatchAction.Hold;
            });
            g.Step();
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Recovery), Is.EqualTo(expected));
        }
    }
}
