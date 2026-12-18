using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void DelayedPassKeepsThePlayerMovingWithAControllableBall(int side, bool escaping)
        {
            var match = Game(393);
            match.SetScene(-1);
            var p = match.Players[11 * side + 2];
            var mate = match.Players[11 * side + 6];
            var rival = match.Players[11 * (1 - side) + 9];
            int d = p.Direction;
            foreach (var q in match.Players)
            {
                q.Active = q == p || q == mate || q == rival;
                q.X = q.TargetX = 52500 + d * (q == p ? 0 : q == mate ? 8200 : 2800);
                q.Y = q.TargetY = 34000;
                q.NextThink = 40;
                q.FacingX = q.LookX = 1000 * q.Direction;
            }
            var b = match.Ball;
            b.X = p.X; b.Y = p.Y;
            match.Take(p);
            p.NextThink = 32;
            p.Speed = 0;
            p.Receiver = mate.Index;
            p.Action = MatchAction.Lead;
            p.AimX = p.TargetX = mate.X;
            p.AimY = p.TargetY = mate.Y;
            Assert.That(match.BlockedPass(p), Is.True);
            for (int i = 0; i < 22; i++) match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.False);

            // Relativposition aus Partie 393 in Schritt 19 170.
            p.Speed = 75;
            p.VX = -37 * d; p.VY = -21;
            b.X = p.X - d * 957; b.Y = p.Y - 322;
            b.VX = d * (escaping ? -720 : -32); b.VY = -14;
            var free = new MatchBall { X = b.X, Y = b.Y, Z = b.Z, VX = b.VX, VY = b.VY };
            for (int i = 0; i < (escaping ? 1 : 9); i++)
            {
                BallPhysics.Step(free, PitchSurface.Dry);
                match.Step();
                Assert.That((b.X, b.Y), Is.EqualTo((free.X, free.Y)));
            }
            Assert.That(match.Query().Owner, Is.EqualTo(escaping ? -1 : p.Index));
            Assert.That(MatchMath.Distance(b.X, b.Y, p) <= 1250, Is.EqualTo(!escaping));
        }
    }
}
