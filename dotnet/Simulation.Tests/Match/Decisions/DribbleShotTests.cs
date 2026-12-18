using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer DribbleShot(int side, int wing, int offset, int motion = 0,
            bool turned = false, int distance = 16500, bool blocked = true, bool carried = true)
        {
            var m = Game();
            var p = m.Players[11 * side + 9];
            var q = m.Players[11 * (1 - side) + 3];
            foreach (var other in m.Players) other.Active = other == p || blocked && other == q;
            p.X = side == 0 ? 105000 - distance : distance;
            p.Y = 34000;
            p.VX = p.Direction * 170;
            p.FacingX = (turned ? -1000 : 1000) * p.Direction;
            p.FacingY = 0;
            p.Role = 8;
            p.Boost(PlayerAttribute.Decisions, 20);
            q.X = p.X + 3300 * p.Direction;
            q.Y = p.Y - 100 * wing;
            q.VY = motion * wing;
            m.SetScene(p.Index);
            m.Ball.X += p.Direction * 330;
            m.Ball.Y += offset * wing;
            m.Ball.Action = carried ? MatchAction.Dribble : MatchAction.Hold;
            new DecisionEngine(Data.Value.RoleText).Think(p, m.Players, m.Ball, p.Index,
                side, new TeamPlan(), 1, 0, new SimulationRandom(77));
            return p;
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void AControlledTouchToTheFreeSideOpensTheShotPastTheScreen(int side, int wing)
        {
            var shielded = DribbleShot(side, wing, 0);
            var free = DribbleShot(side, wing, 960);
            int Value(MatchPlayer p) => p.Options[(int)MatchAction.Shoot];
            TestContext.Progress.WriteLine($"Vorlage {side}/{wing} · mittig {Value(shielded)}, freie Seite {Value(free)}, Wahl {free.Action}");
            Assert.That(Value(free), Is.GreaterThan(Value(shielded)));
            Assert.That(free.Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(Math.Sign(free.AimY - 34000), Is.EqualTo(wing));
        }

        [TestCase(0, -1)]
        [TestCase(1, 1)]
        public void TheFreshlySeenCoverCanCloseTheNewShotLane(int side, int wing)
        {
            int Score(int v) => DribbleShot(side, wing, 960, motion: v).Options[(int)MatchAction.Shoot];
            Assert.That(Score(310), Is.LessThan(Score(0)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ALooseBallOrAnUnseenGoalCannotOpenTheShot(int side)
        {
            int Score(int offset, bool turned = false, bool carried = true, bool blocked = true, int distance = 16500)
                => DribbleShot(side, 1, offset, turned: turned, carried: carried, blocked: blocked, distance: distance)
                    .Options[(int)MatchAction.Shoot];
            Assert.That(Score(1300), Is.EqualTo(Score(0)));
            Assert.That(Score(960, turned: true), Is.EqualTo(Score(0, turned: true)));
            Assert.That(Score(960, carried: false), Is.EqualTo(Score(0, carried: false)));
            Assert.That(Score(960, blocked: false), Is.EqualTo(Score(0, blocked: false)));
            Assert.That(Score(960, distance: 45000), Is.EqualTo(Score(0, distance: 45000)));
        }
    }
}
