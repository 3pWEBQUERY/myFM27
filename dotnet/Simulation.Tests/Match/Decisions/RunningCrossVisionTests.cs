using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Spiegelungen des Blicks vor dem zweiten Kopfball von Gast 8
        // in Partie 267 von 4S, Schritt 76577. Nach dem Antritt hat der
        // Verteidiger keine feste Zuteilung mehr.
        private (MatchPlayer defender, MatchPlayer runner) CrossingView(int side, int wing,
            bool deflected = false, bool recent = true, bool close = true, bool moving = true)
        {
            var (m, p, r, kicker) = IncomingCorner(side, wing > 0 ? 0 : 68000, wideCover: false);
            kicker.Active = false;
            p.Boost(PlayerAttribute.Anticipation, 20);
            p.Boost(PlayerAttribute.Vision, 20);
            int xSign = -p.Direction;
            int X(int d) => side == 0 ? 105000 - d : d;
            int Y(int d) => 34000 + wing * (d - 34000);
            p.X = X(95107); p.Y = Y(33565);
            p.FacingX = -973 * xSign; p.FacingY = -233 * wing;
            r.X = X(close ? 93766 : 90766); r.Y = Y(34752);
            r.VX = -61 * xSign; r.VY = 86 * wing;
            var b = m.Ball;
            b.X = X(102426); b.Y = Y(12435);
            b.VX = -191 * xSign; b.VY = 938 * wing;
            b.Z = 5532; b.VZ = 265; b.Age = 12;
            p.Vision.Observe(p, m.Players, b, -1, 1 - side, 1);
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(1));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
            p.Vision.NextScan = 31;
            if (!recent) p.Vision.Contacts[r.Index].SeenAt = -18;
            p.Mark = -1;
            p.X = X(95479); p.Y = Y(34417);
            p.FacingX = 462 * xSign; p.FacingY = 886 * wing;
            p.VX = moving ? 64 * xSign : 0; p.VY = moving ? 137 * wing : 0;
            b.X = X(deflected ? 103500 : 100311); b.Y = Y(deflected ? 43800 : 22945);
            b.Age = 24;
            r.X = X(93034); r.Y = Y(35784);
            p.Vision.Observe(p, m.Players, b, -1, 1 - side, 13);
            return (p, r);
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void TheRunnerLeavingCloseRangeDoesNotHideTheIncomingCross(int side, int wing)
        {
            var (p, r) = CrossingView(side, wing);
            Assert.That(MatchMath.Distance(r.X, r.Y, p), Is.GreaterThan(2500));
            TestContext.Progress.WriteLine($"Flanke {side}/{wing} · letzte Ballsichtung {p.Vision.Ball.SeenAt}, Läufer {p.Vision.Contacts[r.Index].SeenAt}");
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(13));
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(13));
            Assert.That(p.Vision.NextScan, Is.EqualTo(31));
            Assert.That(MatchMath.Length(p.LookX, p.LookY), Is.InRange(998, 1002));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TheNextLookUsesOnlyThePreviousCrossAndNearbyOpponent(int side)
        {
            var (p, _) = CrossingView(side, 1);
            var (q, _) = CrossingView(side, 1, deflected: true);
            Assert.That((q.LookX, q.LookY), Is.EqualTo((p.LookX, p.LookY)));
            Assert.That(q.Vision.Ball.SeenAt, Is.EqualTo(1));
            foreach (var (a, _) in new[] { CrossingView(side, 1, recent: false),
                CrossingView(side, 1, close: false), CrossingView(side, 1, moving: false) })
                Assert.That((a.LookX, a.LookY), Is.EqualTo((a.FacingX, a.FacingY)));
        }
    }
}
