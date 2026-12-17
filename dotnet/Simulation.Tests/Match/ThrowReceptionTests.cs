using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der Einwurf wird regulär ausgeführt. Für den Vergleich setzen wir
        // seine letzte Flugphase bei unverändertem Passereignis auf beiden
        // Seiten gleich an. Bei der ersten Berührung ist der Ball 1,788 m hoch.
        private (MatchEngine match, MatchPlayer receiver) FallingThrow(int side, int edge, bool watched = true)
        {
            var m = Game(104);
            var taker = m.Players[side * 11 + 4];
            var receiver = m.Players[side * 11 + 6];
            foreach (var p in m.Players) p.Active = p == taker || p == receiver;
            taker.X = 52500; taker.Y = edge;
            receiver.X = receiver.TargetX = 52500;
            receiver.Y = receiver.TargetY = edge == 0 ? 9000 : 59000;
            m.SetScene(taker.Index, Restart.ThrowIn);
            m.Step();
            Assert.That(m.Events.Last().Restart, Is.EqualTo(Restart.ThrowIn));
            foreach (var p in m.Players) p.NextThink = 50;
            int inward = edge == 0 ? 1 : -1;
            var ball = m.Ball;
            ball.X = receiver.X;
            ball.Y = receiver.Y - inward * 900;
            ball.Z = 2020;
            ball.VX = 0; ball.VY = 450 * inward; ball.VZ = -220;
            ball.Age = 16;
            receiver.FacingX = 0; receiver.FacingY = -1000 * inward;
            if (watched)
                receiver.Vision.Observe(receiver, m.Players, ball, -1, side, m.Tick);
            return (m, receiver);
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void UnmarkedPlayerCanLetTheThrowDropBeforeHisFirstTouch(int side, int edge)
        {
            var (m, p) = FallingThrow(side, edge);
            var b = m.Ball;
            m.Step();
            Assert.That(b.Z, Is.EqualTo(1788));
            Assert.That(b.LastTouch, Is.EqualTo(side * 11 + 4));
            Assert.That(b.Age, Is.EqualTo(17));
            Assert.That(m.Events.Count(e => e.Kind == EventKind.Pass), Is.EqualTo(1));
            Assert.That(m.Query().Owner, Is.EqualTo(-1));
            m.Step();
            Assert.That(m.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(b.Action, Is.EqualTo(MatchAction.Hold));
            Assert.That(b.Z, Is.EqualTo(110));
            var pass = m.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(pass.Success, Is.True);
            Assert.That(pass.TargetId, Is.EqualTo(p.PersonId));
        }

        [TestCase("Gegnerdruck")]
        [TestCase("steigend")]
        [TestCase("zu weit")]
        [TestCase("kein Sichtkontakt")]
        [TestCase("zu schnell")]
        [TestCase("zu tief im Folgeschritt")]
        [TestCase("andere Mannschaft")]
        public void ThrowReceptionDoesNotGiveAwayTheFirstReachableHeader(string reason)
        {
            var (m, p) = FallingThrow(0, 0, reason != "kein Sichtkontakt");
            var b = m.Ball;
            switch (reason)
            {
                case "Gegnerdruck":
                    var rival = m.Players[12];
                    rival.Active = true;
                    rival.X = rival.TargetX = p.X + 1700;
                    rival.Y = rival.TargetY = p.Y;
                    break;
                case "steigend": b.Z = 1630; b.VZ = 100; break;
                case "zu weit": b.Y = p.Y + 50; break;
                case "zu schnell": b.VY = 790; break;
                case "zu tief im Folgeschritt": b.Z = 2130; b.VZ = -510; break;
                case "andere Mannschaft":
                    p.Active = false;
                    var other = m.Players[17];
                    other.Active = true;
                    other.X = other.TargetX = p.X; other.Y = other.TargetY = p.Y;
                    other.FacingX = 0; other.FacingY = -1000;
                    other.Vision.Observe(other, m.Players, b, -1, 0, m.Tick);
                    p = other;
                    break;
            }
            m.Step();
            Assert.That(b.LastTouch, Is.EqualTo(p.Index));
            Assert.That(b.Action, Is.EqualTo(MatchAction.Clear));
        }

        [TestCase(0, true)]
        [TestCase(1, false)]
        public void ThrowReceptionUsesTheSameAnticipationHorizonAsTheHeader(int extra, bool canWait)
        {
            var (m, p) = FallingThrow(0, 68000);
            p.Boost(PlayerAttribute.Anticipation, 7 - p.Skill(PlayerAttribute.Anticipation));
            p.Vision.Ball.SeenAt = m.Tick + 1 - (3 + 7 + extra);
            m.Step();
            Assert.That(m.Ball.Action, Is.EqualTo(canWait ? MatchAction.Foot : MatchAction.Clear));
        }

        [TestCase(0, false)]
        [TestCase(1, true)]
        public void ThrowReceptionRequiresASightingAfterRelease(int delay, bool canWait)
        {
            var (m, p) = FallingThrow(1, 0);
            m.Ball.Age = 6;
            p.Boost(PlayerAttribute.Anticipation, 12 - p.Skill(PlayerAttribute.Anticipation));
            p.Vision.Ball.SeenAt = m.Tick - m.Ball.Age + delay;
            m.Step();
            Assert.That(m.Ball.Action, Is.EqualTo(canWait ? MatchAction.Foot : MatchAction.Clear));
        }

        [TestCase(799, true)]
        [TestCase(800, false)]
        public void ThrowReceptionUsesTheProjectedRelativeDistance(int separation, bool canWait)
        {
            var (m, p) = FallingThrow(0, 0);
            // Die Flugstrecke des folgenden Schritts nutzt die bereits
            // durch den Luftwiderstand reduzierte Geschwindigkeit.
            var b = m.Ball;
            var probe = new MatchBall { X = b.X, Y = b.Y, Z = b.Z, VY = b.VY, VZ = b.VZ };
            BallPhysics.Step(probe, PitchSurface.Dry);
            b.Y += p.Y + separation - (probe.Y + probe.VY);
            m.Step();
            Assert.That(b.Action, Is.EqualTo(canWait ? MatchAction.Foot : MatchAction.Clear));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void WaitingForAThrowDoesNotReserveTheBall(int side, int edge)
        {
            var (m, p) = FallingThrow(side, edge);
            m.Step();
            var b = m.Ball;
            Assert.That(m.Query().Owner, Is.EqualTo(-1));
            var mate = m.Players[side * 11 + 8];
            mate.Active = true;
            mate.X = mate.TargetX = b.X;
            mate.Y = mate.TargetY = b.Y + b.VY;
            // Ein zweiter Spieler steht nun näher an der abfallenden Flugbahn.
            p.X = p.TargetX = mate.X - 1100;
            m.Step();
            Assert.That(m.Query().Owner, Is.EqualTo(mate.Index));
            Assert.That(m.Events.Single(e => e.Kind == EventKind.Pass).TargetId, Is.EqualTo(mate.PersonId));
        }

        [Test]
        public void ThrowReceptionCannotChangeAnUnrelatedHighPass()
        {
            var (m, _) = FallingThrow(0, 0);
            m.Ball.Action = MatchAction.Cross;
            m.Step();
            Assert.That(m.Ball.Action, Is.EqualTo(MatchAction.Clear));
        }
    }
}
