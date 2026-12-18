using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Partie 117 von 4CB, Kontakt 90263. Der erste Blick nach der
        // Annahme zeigt einen vorher nicht erkannten Gegner in Reichweite.
        private (MatchEngine game, MatchPlayer p, MatchPlayer challenger) AfterDeflection(
            int side, int depth = 5839, int distance = 800, bool prepared = false)
        {
            var g = Game(117);
            g.SetScene(-1);
            var p = g.Players[side * 11 + 2];
            var q = g.Players[(1 - side) * 11 + 9];
            int d = p.Direction;
            foreach (var v in g.Players) v.Active = v == p || v == q;
            p.X = p.TargetX = side == 0 ? depth : 105000 - depth;
            p.Y = p.TargetY = 34000 - 657 * d;
            p.LookX = p.FacingX = d * 1000;
            p.LookY = p.FacingY = 0;
            q.X = q.TargetX = p.X + d * distance;
            q.Y = q.TargetY = p.Y;
            q.NextThink = q.NextChallenge = 40;
            var b = g.Ball;
            b.X = p.X; b.Y = p.Y; b.Z = 110;
            b.VX = b.VY = b.VZ = 0;
            b.LastTouch = q.Index;
            p.Boost(PlayerAttribute.FirstTouch, 14 - p.Skill(PlayerAttribute.FirstTouch));
            if (prepared)
            {
                p.Vision.Ball.See(b.X, b.Y, 0, 0, 0);
                p.Vision.Contacts[q.Index].See(q.X, q.Y, 0, 0, 0);
            }
            g.Take(p);
            g.Step();
            return (g, p, q);
        }

        private static int SecondContact(MatchEngine g, MatchPlayer p)
        {
            p.NextThink = 40;
            while (g.Tick < 25)
            {
                g.Step();
                if (g.Events.Any(e => e.Kind == EventKind.Pass && e.PlayerId == p.PersonId))
                    return g.Tick;
            }
            Assert.Fail("Kein zweiter Kontakt mit Abspiel.");
            return 0;
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void LateClearanceStartsAtFirstSightWithoutDelayingAnEarlierPreparation(int side, bool prepared)
        {
            var (g, p, q) = AfterDeflection(side, prepared: prepared);
            Assert.That(p.Vision.Contacts[q.Index].SeenAt, Is.EqualTo(1));
            Assert.That(p.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(SecondContact(g, p), Is.EqualTo((prepared ? 0 : 1) + 9 - p.Skill(PlayerAttribute.FirstTouch) / 4));
        }

        [TestCase(0, 17000, 800)]
        [TestCase(1, 17000, 800)]
        [TestCase(0, 5839, 1700)]
        [TestCase(1, 5839, 1700)]
        public void LateClearanceNeedsBothOwnBoxAndImmediateDanger(int side, int depth, int gap)
        {
            var (g, p, _) = AfterDeflection(side, depth, gap);
            p.Action = MatchAction.Clear;
            p.AimX = p.X + 26000 * p.Direction;
            p.AimY = 12000;
            Assert.That(SecondContact(g, p), Is.GreaterThan(7));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LateClearanceTimeCannotBeUsedForADifferentAction(int side)
        {
            var (g, p, _) = AfterDeflection(side);
            Assert.That(p.Action, Is.EqualTo(MatchAction.Clear));
            p.Action = MatchAction.Through;
            p.AimX = p.X + 18000 * p.Direction;
            p.AimY = p.Y;
            Assert.That(SecondContact(g, p), Is.GreaterThan(7));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LateClearanceCannotTransferToTheNextPossession(int side)
        {
            var (g, p, q) = AfterDeflection(side);
            Assert.That(p.Action, Is.EqualTo(MatchAction.Clear));
            q.Vision.Reset();
            g.Ball.X = q.X; g.Ball.Y = q.Y;
            g.Ball.VX = g.Ball.VY = 0;
            g.Take(q);
            q.Action = MatchAction.Clear;
            q.AimX = q.X + 26000 * q.Direction;
            q.AimY = 48000;
            p.NextThink = p.NextChallenge = 40;
            Assert.That(SecondContact(g, q), Is.GreaterThan(7));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LateClearanceDoesNotUseAnUnseenOpponent(int side)
        {
            var (g, p, q) = AfterDeflection(side, distance: -800);
            Assert.That(p.Vision.Contacts[q.Index].Known, Is.False);
            p.Action = MatchAction.Clear;
            p.AimX = p.X + 26000 * p.Direction;
            p.AimY = 12000;
            Assert.That(SecondContact(g, p), Is.GreaterThan(7));
        }
    }
}
