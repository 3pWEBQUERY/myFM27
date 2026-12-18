using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static MatchPlayer ChooseNearGoal(int x, bool backward, bool blocked, bool wide = false)
        {
            var game = Data.Value.Create(42);
            var p = game.Players[9];
            foreach (var q in game.Players) q.Active = q == p;
            p.X = x; p.Y = wide ? 27000 : 34000;
            p.FacingX = backward ? -1000 : 1000;
            p.FacingY = 0;
            if (blocked)
            {
                var marker = game.Players[13];
                marker.Active = true;
                marker.X = x + (backward ? -850 : 850);
                marker.Y = p.Y;
            }
            game.SetScene(p.Index);
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball, p.Index,
                0, new TeamPlan(), 1, 0, new SimulationRandom(42));
            return p;
        }

        [Test]
        public void BackToGoalCostsTimeEvenWhenNoMarkerIsVisible()
        {
            int Shoot(bool back) => ChooseNearGoal(92400, back, false).Options[(int)MatchAction.Shoot];
            Assert.That(Shoot(true), Is.LessThan(Shoot(false)));
        }

        [Test]
        public void APlayerFacingHisOwnNetCanClearBehindForACornerWhenPressed()
        {
            var p = ChooseNearGoal(4500, true, true, true);
            Assert.That(p.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(p.AimX, Is.LessThan(p.X));
            Assert.That(p.AimY, Is.LessThan(27000));
        }

        [Test]
        public void APlayerWithNoSightOfGoalDoesNotForceAShotThroughAMarker()
        {
            var p = ChooseNearGoal(86000, false, true);
            Assert.That(p.Action, Is.Not.EqualTo(MatchAction.Shoot));
        }
    }
}
