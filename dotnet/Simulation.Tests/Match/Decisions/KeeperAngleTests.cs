using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer AimAgainstKeeper(int side, int offset, ulong seed, int movement = 0,
            bool covered = false, bool turned = false, int distance = 12000)
        {
            var m = Game();
            var p = m.Players[11 * side + 9];
            var keeper = m.Players[11 * (1 - side)];
            var back = m.Players[keeper.Index + 2];
            foreach (var q in m.Players) q.Active = q == p || q == keeper || covered && q == back;
            int goal = side == 0 ? 105000 : 0;
            p.X = goal - distance * p.Direction;
            p.Y = 34000;
            p.FacingX = p.Direction * (turned ? -1000 : 1000);
            p.FacingY = 0;
            p.Role = 8;
            p.Boost(PlayerAttribute.Decisions, 20);
            keeper.X = goal - 1500 * p.Direction;
            keeper.Y = 34000 + offset;
            keeper.VY = movement;
            back.X = p.X + p.Direction * distance / 2;
            back.Y = 34000 - Math.Sign(offset) * 1300;
            m.SetScene(p.Index);
            new DecisionEngine(Data.Value.RoleText).Think(p, m.Players, m.Ball,
                p.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(seed));
            return p;
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(0, -1)]
        [TestCase(1, -1)]
        public void FinisherUsesTheSpaceLeftByTheKeeper(int side, int wing)
        {
            int open = 0;
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var p = AimAgainstKeeper(side, wing * 660, seed);
                Assert.That(p.Action, Is.EqualTo(MatchAction.Shoot));
                if ((p.AimY - 34000) * wing < 0) open++;
            }
            TestContext.Progress.WriteLine($"Torhüterversatz {side}/{wing} · {open} von 16 zur freien Seite");
            Assert.That(open, Is.EqualTo(16));
        }

        [TestCase(0, -1)]
        [TestCase(1, 1)]
        public void FinisherAccountsForTheKeepersFirstSteps(int side, int wing)
        {
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var p = AimAgainstKeeper(side, wing * 380, seed, movement: -wing * 250);
                Assert.That(p.Action, Is.EqualTo(MatchAction.Shoot));
                Assert.That(Math.Sign(p.AimY - 34000), Is.EqualTo(wing));
            }
        }

        [TestCase(0, 1)]
        [TestCase(1, -1)]
        public void FinisherDoesNotShootThroughTheDefenderToAvoidTheKeeper(int side, int wing)
        {
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var p = AimAgainstKeeper(side, wing * 660, seed, covered: true);
                Assert.That(p.Action, Is.EqualTo(MatchAction.Shoot));
                Assert.That(Math.Sign(p.AimY - 34000), Is.EqualTo(wing));
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void SmallOrUnseenKeeperOffsetsLeaveTheOriginalChoiceAlone(int side)
        {
            for (ulong seed = 1; seed <= 16; seed++)
            {
                int Aim(int y, bool turned = false, int distance = 12000) =>
                    AimAgainstKeeper(side, y, seed, turned: turned, distance: distance).AimY;
                Assert.That(Aim(50), Is.EqualTo(Aim(-50)));
                Assert.That(Aim(660, true), Is.EqualTo(Aim(-660, true)));
                Assert.That(Aim(660, distance: 25000), Is.EqualTo(Aim(-660, distance: 25000)));
            }
        }
    }
}
