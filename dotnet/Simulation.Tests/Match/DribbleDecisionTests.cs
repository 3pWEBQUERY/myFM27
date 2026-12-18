using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer RateRun(int side, int pursuerSpeed, int gap = 3000,
            bool observed = true, MatchAction last = MatchAction.Dribble)
        {
            var match = Game();
            var runner = match.Players[11 * side + 9];
            var rival = match.Players[11 * (1 - side) + 3];
            foreach (var p in match.Players) p.Active = p == runner || p == rival;
            runner.X = side == 0 ? 82500 : 22500;
            runner.Y = 37400;
            runner.VX = runner.Direction * 200;
            rival.X = runner.X - runner.Direction * gap;
            rival.Y = runner.Y;
            rival.VX = runner.Direction * pursuerSpeed;
            match.SetScene(runner.Index);
            match.Ball.Action = last;
            match.Ball.VX = runner.Direction * 240;
            match.Ball.X += runner.Direction * 500;
            // Die letzte Sichtung im Rücken stammt vom vorigen Schritt.
            if (observed)
                runner.Vision.Contacts[rival.Index].See(rival.X - rival.VX, rival.Y, rival.VX, 0, 0);
            new DecisionEngine(Data.Value.RoleText).Think(runner, match.Players, match.Ball,
                runner.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(42));
            return runner;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PullingAwayFromThePursuerFavoursContinuingTheRunOverALongShot(int side)
        {
            var opening = RateRun(side, 60);
            var closing = RateRun(side, 300);
            Assert.That(opening.Options[(int)MatchAction.Shoot], Is.EqualTo(closing.Options[(int)MatchAction.Shoot]));
            Assert.That(opening.Options[(int)MatchAction.Dribble], Is.GreaterThan(closing.Options[(int)MatchAction.Dribble]));
        }

        [TestCase(1100, true, MatchAction.Dribble)]
        [TestCase(3000, false, MatchAction.Dribble)]
        [TestCase(3000, true, MatchAction.Hold)]
        public void NoRunProjectionWithinReachWithoutSightOrBeforeDribbling(int gap, bool observed, MatchAction last)
        {
            var opening = RateRun(0, 60, gap, observed, last);
            var closing = RateRun(0, 300, gap, observed, last);
            Assert.That(opening.Options, Is.EqualTo(closing.Options));
        }
    }
}
