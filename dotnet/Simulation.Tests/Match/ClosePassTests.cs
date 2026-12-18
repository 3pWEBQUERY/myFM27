using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static (MatchEngine game, MatchPlayer passer, MatchPlayer rival) ClosePass(int side)
        {
            var game = Data.Value.Create(141, 9, 3);
            var p = game.Players[11 * side + 5];
            var mate = game.Players[11 * side + 8];
            var q = game.Players[11 * (1 - side) + 6];
            foreach (var player in game.Players)
                player.Active = player == p || player == mate || player == q;
            int d = p.Direction;
            p.X = side == 0 ? 80000 : 25000;
            p.Y = 34000;
            p.FacingX = p.LookX = d * 1000;
            p.FacingY = p.LookY = 0;
            p.ViewCos = -350;
            p.AimX = mate.X = p.X + 1700 * d;
            p.AimY = mate.Y = p.Y;
            p.Receiver = mate.Index;
            p.Action = MatchAction.Lead;
            q.X = mate.X; q.Y = mate.Y + 900 * d;
            game.SetScene(p.Index);
            return (game, p, q);
        }

        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        public void ClosePassRecognisesAVisibleOpponentClosingOnTheTarget(int side, MatchAction action)
        {
            // Relativ zum Ball bei Abgabe in Partie 141, Schritt 52404.
            var (game, p, q) = ClosePass(side);
            int d = p.Direction;
            p.AimX = p.X + 1590 * d; p.AimY = p.Y - 638 * d;
            p.Action = action;
            q.X = p.X + 2529 * d; q.Y = p.Y - 944 * d;
            q.VX = -127 * d; q.VY = -42 * d;
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.True);
            Assert.That(game.BlockedPass(p), Is.True);
            q.Active = false;
            Assert.That(game.BlockedPass(p), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ClosePassChecksThePathAndTheTimeToReachIt(int side)
        {
            var (game, p, q) = ClosePass(side);
            int d = p.Direction;
            q.X = p.AimX + 1450 * d; q.Y = p.AimY;
            Assert.That(game.BlockedPass(p), Is.False);
            q.VX = -150 * d;
            Assert.That(game.BlockedPass(p), Is.True);
            q.VX = 150 * d;
            Assert.That(game.BlockedPass(p), Is.False);
            q.X = p.X + 850 * d; q.VX = 0;
            Assert.That(game.BlockedPass(p), Is.True);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ClosePassLeavesFreeTargetsOpenAndHandlesZeroLength(int side)
        {
            var (game, p, q) = ClosePass(side);
            p.AimX = p.X;
            q.X = p.X + 700 * p.Direction; q.Y = p.Y;
            Assert.That(game.BlockedPass(p), Is.False);
            foreach (int gap in new[] { 1, 850, 1700, 2499 })
            {
                q.X = p.AimX = p.X + p.Direction * gap;
                q.Y = p.Y + 1250 * p.Direction;
                Assert.That(game.BlockedPass(p), Is.False);
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ClosePassCannotSeeAnOpponentBehindThePasser(int side)
        {
            var (game, p, q) = ClosePass(side);
            int d = p.Direction;
            p.LookX *= -1;
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.False);
            Assert.That(game.BlockedPass(p), Is.False);

            // In Partie 151 ist der letzte Blick auf den Gegner 19 Schritte alt.
            p.AimX = p.X - 920 * d; p.AimY = p.Y + 485 * d;
            q.X = p.X + 2256 * d; q.Y = p.Y + 139 * d;
            q.VX = -253 * d; q.VY = 46 * d;
            p.Vision.Contacts[q.Index].See(p.AimX, p.AimY, 0, 0, -19);
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.False);
            Assert.That(game.BlockedPass(p, out bool lookBehind), Is.False);
            Assert.That(lookBehind, Is.False);
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void ClosePassCanWaitForTheNextDecisionAndPlayContinues(int side, bool marked)
        {
            var (game, p, q) = ClosePass(side);
            var mate = game.Players[p.Receiver];
            if (!marked) q.Y += 1000 * p.Direction;
            foreach (var player in game.Players)
            {
                player.NextThink = 10;
                player.TargetX = player.X; player.TargetY = player.Y;
            }
            p.Vision.Contacts[mate.Index].See(mate.X, mate.Y, 0, 0, 0);
            for (int t = 0; t < 4; t++) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Pass), Is.EqualTo(!marked));
            if (marked)
            {
                Assert.That(p.NextThink, Is.EqualTo(10));
                Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            }
            while (game.Tick < 120 && game.Step()) { }
            Assert.That(game.Events.Any(e => e.Kind is EventKind.Pass or EventKind.Shot or
                EventKind.Recovery or EventKind.Restart), Is.True);
        }
    }
}
