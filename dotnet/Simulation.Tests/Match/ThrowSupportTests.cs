using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (MatchEngine Game, MatchPlayer Taker, MatchPlayer Mate) ThrowAtLine(int side, int edge, int along)
        {
            var m = Game(104);
            var taker = m.Players[side * 11 + 4];
            var mate = m.Players[side * 11 + 6];
            foreach (var player in m.Players) player.Active = player == taker || player == mate;
            m.Players[(1 - side) * 11].Active = true;
            taker.X = taker.TargetX = 52500;
            taker.Y = taker.TargetY = edge;
            mate.X = mate.TargetX = 52500 + along;
            mate.Y = mate.TargetY = edge == 0 ? 6200 : 61800;
            m.SetScene(taker.Index, Restart.ThrowIn);
            m.Step();
            var pass = m.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(pass.Restart, Is.EqualTo(Restart.ThrowIn));
            Assert.That(pass.TargetId, Is.EqualTo(mate.PersonId));
            return (m, taker, mate);
        }

        [TestCase(0, 0, 6100)]
        [TestCase(0, 68000, -6100)]
        [TestCase(1, 0, -6100)]
        [TestCase(1, 68000, 6100)]
        public void ThrowerOffersSupportInsideInsteadOfChasingHisOwnDelivery(int side, int edge, int along)
        {
            var (m, taker, mate) = ThrowAtLine(side, edge, along);
            int inward = edge == 0 ? 1 : -1;
            var flight = new MatchBall { X = m.Ball.X, Y = m.Ball.Y, Z = m.Ball.Z,
                VX = m.Ball.VX, VY = m.Ball.VY, VZ = m.Ball.VZ };
            m.Step();
            BallPhysics.Step(flight, PitchSurface.Dry);
            Assert.That((m.Ball.X, m.Ball.Y, m.Ball.Z), Is.EqualTo((flight.X, flight.Y, flight.Z)));
            Assert.That(m.Query().Owner, Is.EqualTo(-1));
            Assert.That(m.Ball.LastTouch, Is.EqualTo(taker.Index));
            Assert.That(taker.TargetX, Is.EqualTo(52500));
            Assert.That(taker.TargetY, Is.EqualTo(edge + inward * 3000));
            Assert.That(taker.X, Is.EqualTo(52500));
            Assert.That((taker.Y - edge) * inward, Is.InRange(1, Motion.AccelerationLimit(taker)));
            Assert.That(mate.TargetX, Is.Not.EqualTo(taker.TargetX));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void ThrowerKeepsTheOfferOpenDuringTheFirstFlight(int side, int edge)
        {
            var (m, taker, _) = ThrowAtLine(side, edge, 6500);
            m.Step();
            int next = taker.NextThink;
            while (m.Tick < next) m.Step();
            Assert.That(m.Ball.LastTouch, Is.EqualTo(taker.Index));
            Assert.That(taker.X, Is.EqualTo(52500));
            Assert.That(taker.TargetY, Is.EqualTo(edge == 0 ? 3000 : 65000));
            Assert.That(taker.Vision.Ball.SeenAt, Is.EqualTo(m.Tick));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void ThrowerStillCannotBeFirstToTouchTheBallAgain(int side, int edge)
        {
            var (m, taker, _) = ThrowAtLine(side, edge, 6100);
            m.Step();
            m.Take(taker);
            var restart = m.Events.Last();
            Assert.That(restart.Restart, Is.EqualTo(Restart.IndirectFreeKick));
            Assert.That(restart.Side, Is.EqualTo(1 - side));
        }

        [TestCase(0, 0)]
        [TestCase(1, 68000)]
        public void OnlyTheThrowerRemembersTheReleaseAndTheNextRestartClearsIt(int side, int edge)
        {
            var (m, p, _) = ThrowAtLine(side, edge, 6100);
            Assert.That(m.Players.Count(q => q.Vision.OwnThrow.HasValue), Is.EqualTo(1));
            Assert.That(p.Vision.OwnThrow, Is.EqualTo((m.Tick, 52500, edge)));
            m.Step();
            Assert.That(p.Speed, Is.EqualTo(155));
            m.Stop(side, Restart.Corner, side == 0 ? 105000 : 0, edge, p.Index);
            while (!m.Events.Any(e => e.Kind == EventKind.Pass && e.Restart == Restart.Corner) && m.Tick < 800)
                m.Step();
            Assert.That(m.Tick, Is.LessThan(800));
            Assert.That(p.Vision.OwnThrow.HasValue, Is.False);
        }

        [TestCase(20, true)]
        [TestCase(21, false)]
        public void ThrowerResumesOrdinaryMovementAfterOneSecond(int elapsed, bool support)
        {
            var (m, p, _) = ThrowAtLine(0, 0, 6100);
            int start = m.Tick;
            m.Step();
            p.FacingX = 0; p.FacingY = 1000;
            p.Vision.NextScan = start + 40;
            var b = m.Ball;
            b.X = 58000; b.Y = 6700; b.Age = elapsed - 1;
            new DecisionEngine(Data.Value.RoleText).Think(p, m.Players, b, -1, 0, new TeamPlan(),
                start + elapsed, 0, new SimulationRandom(41));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(start + elapsed));
            Assert.That(p.Vision.OwnThrow.HasValue, Is.EqualTo(support));
            Assert.That((p.TargetX, p.TargetY) == (52500, 3000), Is.EqualTo(support));
        }

        [TestCase("Rückgabe", true)]
        [TestCase("Rückgabe", false)]
        [TestCase("neuer Flug", true)]
        [TestCase("neuer Flug", false)]
        [TestCase("Ballkontrolle", true)]
        [TestCase("Ballkontrolle", false)]
        [TestCase("Ballverlust", true)]
        [TestCase("Ballverlust", false)]
        public void OnlyAnObservedChangeEndsThrowSupportEarly(string change, bool visible)
        {
            var (m, p, mate) = ThrowAtLine(0, 0, 6100);
            m.Step();
            int lastSeen = p.Vision.Ball.SeenAt;
            int now = p.NextThink;
            p.FacingX = 0; p.FacingY = visible ? 1000 : -1000;
            p.Vision.NextScan = now + 10;
            var b = m.Ball;
            b.X = p.X; b.Y = 5000;
            b.VX = 0; b.VY = -305;
            b.Age = now - lastSeen;
            mate.X = b.X; mate.Y = b.Y;
            int owner = -1, attacking = 0;
            switch (change)
            {
                case "Rückgabe": b.Action = MatchAction.Lead; break;
                case "neuer Flug": b.Age = 1; break;
                case "Ballkontrolle": owner = mate.Index; break;
                case "Ballverlust": attacking = 1; break;
            }
            new DecisionEngine(Data.Value.RoleText).Think(p, m.Players, b, owner, attacking,
                new TeamPlan(), now, 0, new SimulationRandom(66));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(visible ? now : lastSeen));
            Assert.That(p.Vision.OwnThrow.HasValue, Is.EqualTo(!visible));
            Assert.That((p.TargetX, p.TargetY) == (52500, 3000), Is.EqualTo(!visible));
        }
    }
}
