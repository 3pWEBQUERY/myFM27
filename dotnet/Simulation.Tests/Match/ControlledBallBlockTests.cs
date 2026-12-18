using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // 4BX, 45 (4 gegen 9), ab Schritt 49467. Der Verlierer des
        // Zweikampfs darf noch nicht wieder angreifen. Sein Körper bleibt
        // im Weg. Die isolierte Szene spiegelt die Rollrichtung.
        private (MatchEngine Game, MatchPlayer Carrier, MatchPlayer Marker) ControlledRoll(
            int side, bool assigned, bool visible, MatchAction action, int offset = 0)
        {
            var g = Game(45);
            var p = g.Players[11 * side + 9];
            var q = g.Players[11 * (1 - side) + 2];
            foreach (var player in g.Players) player.Active = player == p || player == q;
            int d = p.Direction;
            p.X = p.TargetX = side == 0 ? 94500 : 10500;
            q.X = q.TargetX = p.X + d * 1060;
            p.Y = p.TargetY = 34000;
            q.Y = q.TargetY = p.Y + d * offset;
            p.FacingX = p.LookX = d * 1000;
            q.FacingX = -d * 1000;
            q.LookX = visible ? q.FacingX : -q.FacingX;
            q.ViewCos = -350;
            p.FacingY = p.LookY = q.FacingY = q.LookY = 0;
            if (assigned) g.SetScene(p.Index);
            else g.SetSceneFlight(p.Index);
            var b = g.Ball;
            b.X = q.X - d * 340; b.Y = p.Y;
            b.Z = 110; b.VX = d * 205; b.VY = b.VZ = 0;
            b.Action = action;
            p.NextThink = q.NextThink = 30;
            q.NextChallenge = 18;
            if (visible) q.Vision.Ball.See(b.X, b.Y, b.VX, 0, 0);
            else q.Vision.Ball.Known = false;
            // Beim freien Vergleichsball zusätzlich die aktive Annahme
            // ausschliessen. Es bleibt derselbe rein passive Kontakt.
            if (!assigned) g.MissedControl(q);
            return (g, p, q);
        }

        [TestCase(0, true, MatchAction.Hold)]
        [TestCase(1, true, MatchAction.Hold)]
        [TestCase(0, false, MatchAction.Hold)]
        [TestCase(1, false, MatchAction.Hold)]
        [TestCase(0, false, MatchAction.Dribble)]
        [TestCase(1, false, MatchAction.Dribble)]
        public void ControlledBallBlockUsesTheSameBodyAsAFreeBall(int side, bool visible, MatchAction action)
        {
            var (g, p, q) = ControlledRoll(side, true, visible, action);
            var free = ControlledRoll(side, false, visible, action).Game;
            Assert.That(PitchVision.Visible(q, g.Ball.X, g.Ball.Y), Is.EqualTo(visible));
            free.Step();
            g.Step();
            Assert.Multiple(() =>
            {
                Assert.That(free.Ball.LastTouch, Is.EqualTo(q.Index));
                Assert.That(free.Ball.VX * p.Direction, Is.Negative);
                Assert.That((g.Ball.X, g.Ball.Y, g.Ball.VX, g.Ball.VY),
                    Is.EqualTo((free.Ball.X, free.Ball.Y, free.Ball.VX, free.Ball.VY)));
                Assert.That(g.Ball.LastTouch, Is.EqualTo(q.Index));
                Assert.That(g.Query().Owner, Is.EqualTo(-1));
                Assert.That(g.Events.Count(e => e.Kind == EventKind.Touch &&
                    !e.Success && e.PlayerId == q.PersonId), Is.EqualTo(1));
                Assert.That(g.Events.Any(e => e.Kind is EventKind.Duel or EventKind.Recovery), Is.False);
                Assert.That(q.NextChallenge, Is.EqualTo(18));
                Assert.That(q.Vision.Ball.Known, Is.EqualTo(visible));
            });
        }

        [TestCase(0, 269, true)]
        [TestCase(1, 269, true)]
        [TestCase(0, 270, false)]
        [TestCase(1, 270, false)]
        [TestCase(0, 271, false)]
        [TestCase(1, 271, false)]
        public void ControlledBallBlockNeedsActualOverlap(int side, int offset, bool hit)
        {
            var (g, p, q) = ControlledRoll(side, true, false, MatchAction.Hold, offset);
            g.Ball.VX = 405 * p.Direction;
            g.Step();
            Assert.That(g.Ball.LastTouch, Is.EqualTo(hit ? q.Index : p.Index));
            Assert.That(g.Query().Owner, Is.EqualTo(hit ? -1 : p.Index));
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Duel), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ControlledBallBlockCannotReachThroughTheCarrier(int side)
        {
            var (g, p, q) = ControlledRoll(side, true, true, MatchAction.Hold);
            q.X = q.TargetX = p.X - p.Direction * 800;
            q.FacingX = q.LookX = p.Direction * 1000;
            q.NextChallenge = 0;
            g.Ball.X = p.X + p.Direction * 140;
            q.Vision.Ball.See(g.Ball.X, g.Ball.Y, g.Ball.VX, 0, 0);
            g.Step();
            Assert.That(g.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(g.Ball.LastTouch, Is.EqualTo(p.Index));
            Assert.That(g.Events.Any(e => e.Kind is EventKind.Touch or EventKind.Duel), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ControlledBallBlockExcludesTheCarriersOwnFeetAfterFiveTicks(int side)
        {
            var (g, p, q) = ControlledRoll(side, true, true, MatchAction.Hold);
            q.Active = false;
            g.Ball.Age = 6;
            g.Ball.X = p.X + 340 * p.Direction;
            g.Ball.VX = -205 * p.Direction;
            g.Step();
            Assert.That(g.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(g.Ball.LastTouch, Is.EqualTo(p.Index));
            Assert.That(g.Ball.VX * p.Direction, Is.Negative);
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Touch), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ControlledBallBlockPrecedesAGoalLineCrossing(int side)
        {
            var (g, p, q) = ControlledRoll(side, true, false, MatchAction.Dribble);
            int d = p.Direction;
            q.X = q.TargetX = d > 0 ? 104955 : 45;
            p.X = p.TargetX = q.X - 1060 * d;
            g.Ball.X = q.X - 340 * d;
            g.Ball.VX = 610 * d;
            g.Step();
            Assert.That(g.Ball.LastTouch, Is.EqualTo(q.Index));
            Assert.That(g.Ball.VX * d, Is.Negative);
            Assert.That(g.Query().Owner, Is.EqualTo(-1));
            Assert.That(g.Events.Any(e => e.Kind == EventKind.Goal), Is.False);
            Assert.That(g.Events.Count(e => e.Kind == EventKind.Touch && !e.Success), Is.EqualTo(1));
        }
    }
}
