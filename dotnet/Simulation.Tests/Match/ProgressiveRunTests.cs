using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer RateApproach(int side, int pace, int lateral, bool looking = true,
            int distance = 22000, MatchAction last = MatchAction.Dribble)
        {
            var match = Game();
            var p = match.Players[11 * side + 9];
            var marker = match.Players[11 * (1 - side) + 3];
            foreach (var q in match.Players) q.Active = q == p || q == marker;
            p.X = side == 0 ? 105000 - distance : distance;
            p.Y = 37000;
            p.VX = p.Direction * pace;
            p.FacingX = (looking ? 1000 : -1000) * p.Direction;
            // Der Gegner läuft entweder in den Weg oder vom Laufweg weg.
            marker.X = p.X + 1400 * p.Direction;
            marker.Y = p.Y + 2200;
            marker.VY = lateral;
            match.SetScene(p.Index);
            match.Ball.Action = last;
            match.Ball.VX = p.Direction * pace;
            match.Ball.X += p.Direction * 440;
            new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball,
                p.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(42));
            return p;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ABetterShootingPositionCountsOnlyWhenTheRunnerCanReachIt(int side)
        {
            var open = RateApproach(side, 200, 270);
            var closing = RateApproach(side, 200, -270);
            Assert.That(open.Options[(int)MatchAction.Shoot], Is.EqualTo(closing.Options[(int)MatchAction.Shoot]));
            Assert.That(open.Options[(int)MatchAction.Dribble], Is.GreaterThan(closing.Options[(int)MatchAction.Dribble]));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ProjectedRunBeyondTheGoalLineCannotImproveTheShootingPosition(int side)
        {
            int Value(MatchAction action)
            {
                var match = Game();
                var player = match.Players[side * 11 + 9];
                foreach (var p in match.Players) p.Active = p == player;
                player.X = side == 0 ? 104500 : 500;
                player.Y = 54000;
                player.VX = 180 * player.Direction;
                player.VY = -170;
                player.FacingX = 1000 * player.Direction;
                match.SetScene(player.Index);
                match.Ball.Action = action;
                new DecisionEngine(Data.Value.RoleText).Think(player, match.Players, match.Ball,
                    player.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(42));
                return player.Options[(int)MatchAction.Dribble];
            }

            Assert.That(Value(MatchAction.Dribble), Is.EqualTo(Value(MatchAction.Hold)));
        }

        [TestCase(0, true, 22000, MatchAction.Dribble)]
        [TestCase(200, false, 22000, MatchAction.Dribble)]
        [TestCase(200, true, 9000, MatchAction.Dribble)]
        [TestCase(200, true, 22000, MatchAction.Hold)]
        public void NoLongShotAlternativeWithoutASightedForwardRun(int pace, bool looking, int distance, MatchAction last)
        {
            var open = RateApproach(0, pace, 270, looking, distance, last);
            var closing = RateApproach(0, pace, -270, looking, distance, last);
            Assert.That(open.Options, Is.EqualTo(closing.Options));
        }
    }
}
