using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer CheckGoalView(int side, int distance, bool scanning, int hidden = 0,
            int score = 0, int time = 10)
        {
            var game = Game();
            var p = game.Players[side * 11 + 9];
            var marker = game.Players[(1 - side) * 11 + 4];
            foreach (var q in game.Players) q.Active = q == p;
            p.X = side == 0 ? 105000 - distance : distance;
            p.Y = 34000;
            p.FacingX = p.Direction * 1000;
            p.FacingY = 0;
            game.SetScene(p.Index);
            var engine = new DecisionEngine(Data.Value.RoleText);
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 1);
            p.Vision.NextScan = scanning ? 10 : 30;
            if (hidden != 0)
            {
                marker.Active = true;
                marker.X = p.X + p.Direction * (distance / 2);
                marker.Y = p.Y + hidden * 1300;
            }
            engine.Think(p, game.Players, game.Ball, p.Index, side,
                new TeamPlan(), 10, score, new SimulationRandom(73), time);
            int goal = side == 0 ? 105000 : 0;
            Assert.That(PitchVision.Visible(p, goal, 31400), Is.EqualTo(!scanning));
            Assert.That(PitchVision.Visible(p, goal, 36600), Is.EqualTo(!scanning));
            return p;
        }

        [TestCase(0, 21000)]
        [TestCase(1, 21000)]
        [TestCase(0, 26000)]
        [TestCase(1, 26000)]
        public void ShoulderCheckCannotConfirmAnOpenLongShot(int side, int distance)
        {
            var goal = CheckGoalView(side, distance, false);
            var scan = CheckGoalView(side, distance, true);
            Assert.That(scan.Options[(int)MatchAction.Shoot],
                Is.LessThan(goal.Options[(int)MatchAction.Shoot]));
            Assert.That(scan.Options[(int)MatchAction.Dribble],
                Is.EqualTo(goal.Options[(int)MatchAction.Dribble]));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ShoulderCheckCannotLocateANewBlockInFront(int side)
        {
            var options = CheckGoalView(side, 23000, true).Options;
            foreach (int wing in new[] { -1, 1 })
                Assert.That(CheckGoalView(side, 23000, true, wing).Options, Is.EqualTo(options));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ATeamChasingALateEqualiserCanRiskAFirstTimeLongShot(int side)
        {
            int Score(bool scan, int margin, int time) =>
                CheckGoalView(side, 22000, scan, score: margin, time: time).Options[(int)MatchAction.Shoot];
            Assert.That(Score(true, -1, 100000), Is.EqualTo(Score(false, -1, 100000)));
            Assert.That(Score(true, 0, 100000), Is.LessThan(Score(false, 0, 100000)));
            Assert.That(Score(true, -1, 15000), Is.LessThan(Score(false, -1, 15000)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CloseShotDoesNotPayTheLongRangeSightPenalty(int side)
        {
            Assert.That(CheckGoalView(side, 8000, true).Options,
                Is.EqualTo(CheckGoalView(side, 8000, false).Options));
        }
    }
}
