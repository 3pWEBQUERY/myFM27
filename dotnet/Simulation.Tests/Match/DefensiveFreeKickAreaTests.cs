using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Zwei Abseitspfiffe aus 4AW, 220 (4 gegen 1). Die zweite Lage
        // ist in die erste Halbzeit zurückgedreht. Der Abstand von
        // 9,15 m allein genügt nicht, wenn der Ball im Strafraum liegt.
        [TestCase(0, 7221, 35343, Restart.IndirectFreeKick)]
        [TestCase(0, 15233, 38747, Restart.IndirectFreeKick)]
        [TestCase(1, 7221, 35343, Restart.IndirectFreeKick)]
        [TestCase(1, 15233, 38747, Restart.IndirectFreeKick)]
        [TestCase(0, 7221, 35343, Restart.DirectFreeKick)]
        [TestCase(0, 15233, 38747, Restart.DirectFreeKick)]
        [TestCase(1, 7221, 35343, Restart.DirectFreeKick)]
        [TestCase(1, 15233, 38747, Restart.DirectFreeKick)]
        [TestCase(0, 16500, 54160, Restart.DirectFreeKick)]
        [TestCase(1, 16500, 54160, Restart.IndirectFreeKick)]
        public void OpponentsLeaveBoxBeforeDefensiveFreeKick(int side, int depth, int lateral, Restart kind)
        {
            var match = Data.Value.Create(220, side == 0 ? 4 : 1, side == 0 ? 1 : 4);
            int X(int d) => side == 0 ? d : 105000 - d;
            int x = X(depth), y = side == 0 ? lateral : 68000 - lateral;
            var kicker = match.Players[11 * side + (depth == 7221 ? 2 : 3)];
            kicker.X = x; kicker.Y = y;
            match.Stop(side, kind, x, y, kicker.Index);
            for (int step = 0; step < 341; step++) match.Step();
            var kick = match.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That((kick.X, kick.Y, kick.Restart), Is.EqualTo((x, y, kind)));
            foreach (var opponent in match.Players.Where(p => p.Active && p.Side != side))
            {
                Assert.That(MatchMath.Distance(x, y, opponent), Is.AtLeast(9150));
                Assert.That(X(opponent.X) > 16500 || Math.Abs(opponent.Y - 34000) > 20160, Is.True,
                    $"Gegner {opponent.PersonId} bei {X(opponent.X)}/{opponent.Y}");
            }
        }

        [TestCase(0, 16500, 34000, false)]
        [TestCase(1, 16500, 34000, false)]
        [TestCase(0, 16501, 34000, true)]
        [TestCase(1, 16500, 54161, true)]
        public void EarlyIndirectFreeKickChecksActualOpponentPositionInsideBox(int side,
            int depth, int lateral, bool quick)
        {
            int X(int d) => side == 0 ? d : 105000 - d;
            var plan = new TeamPlan { Tempo = 65, TimeWasting = 15 };
            var match = Data.Value.Create(new MatchSetup(41) { Home = plan, Away = plan });
            var kicker = match.Players[11 * side + 6];
            var outlet = match.Players[11 * side + 4];
            var opponent = match.Players[11 * (1 - side) + 9];
            match.Stop(side, Restart.IndirectFreeKick, X(depth), lateral, kicker.Index);
            foreach (var p in match.Players) p.Active = false;
            void Place(MatchPlayer p, int d, int y)
            {
                p.Active = true;
                p.X = p.TargetX = X(d); p.Y = p.TargetY = y;
                p.VX = p.VY = p.Speed = 0;
            }
            Place(kicker, depth, lateral);
            Place(outlet, depth + 7000, lateral);
            Place(opponent, 5000, 34000);
            for (int i = 0; i < 260; i++) match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.EqualTo(quick));
        }
    }
}
