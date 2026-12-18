using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(MatchAction.Clear)]
        [TestCase(MatchAction.Switch)]
        [TestCase(MatchAction.Cross)]
        [TestCase(MatchAction.Foot)]
        public void RisingBallCannotBeCollectedByAnUnpreparedLungeInOneStep(MatchAction action)
        {
            var game = Game();
            game.SetScene(-1);
            var defender = game.Players[13];
            foreach (var p in game.Players) p.Active = p == defender;
            defender.X = defender.TargetX = 62000;
            defender.Y = defender.TargetY = 31500;
            defender.NextThink = 12;
            defender.Reaction = 9;
            defender.Boost(PlayerAttribute.FirstTouch, 20 - defender.Skill(PlayerAttribute.FirstTouch));
            var ball = game.Ball;
            ball.X = defender.X - 970; ball.Y = defender.Y - 720;
            ball.VX = 990; ball.VZ = 440; ball.Action = action;
            ball.LastTouch = 3; ball.Age = 0;
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Recovery), Is.False);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(ball.LastTouch, Is.EqualTo(3));
        }

        private static int LoftedOption(MatchAction action, int side, int obstacleX, int obstacleY, int lateralSpeed = 0)
        {
            var game = Data.Value.Create(43);
            var passer = game.Players[11 * side + 7];
            var forward = game.Players[11 * side + 9];
            var defender = game.Players[11 * (1 - side) + 4];
            var keeper = game.Players[11 * (1 - side)];
            var deep = game.Players[11 * (1 - side) + 2];
            int X(int metres) => side == 0 ? metres * 1000 : 105000 - metres * 1000;
            foreach (var p in game.Players)
                p.Active = p == passer || p == forward || p == defender || p == keeper || p == deep;
            bool cross = action == MatchAction.Cross;
            passer.X = X(cross ? 85 : 73); passer.Y = cross ? 10000 : 17000;
            passer.FacingX = 600 * passer.Direction; passer.FacingY = 800;
            forward.X = X(cross ? 94 : 81); forward.Y = cross ? 34000 : 51000;
            if (lateralSpeed > 0)
            {
                forward.Y = 67000;
                forward.VY = lateralSpeed;
            }
            defender.X = X(obstacleX); defender.Y = obstacleY * 1000;
            keeper.X = X(104); keeper.Y = 34000;
            deep.X = X(102); deep.Y = 60000;
            game.SetScene(passer.Index);
            new DecisionEngine(Data.Value.RoleText).Think(passer, game.Players, game.Ball,
                passer.Index, side, new TeamPlan(), 10, 0, new SimulationRandom(2));
            Assert.That(passer.Vision.Contacts[defender.Index].Known, Is.True);
            Assert.That(passer.Options[(int)action], Is.GreaterThan(-1000));
            return passer.Options[(int)action];
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HighSwitchRiskUsesTheActualTargetInsideThePitch(int side)
        {
            int Score(int speed) => LoftedOption(MatchAction.Switch, side, 81, 68, speed);
            Assert.That(Score(240), Is.EqualTo(Score(60)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void HighSwitchCanTravelOverTheMidfieldButNeedsASafeLanding(int side)
        {
            int Score(int x, int y) => LoftedOption(MatchAction.Switch, side, x, y);
            Assert.That(Score(77, 34), Is.GreaterThan(Score(81, 51)));
            Assert.That(Score(77, 34), Is.GreaterThan(Score(74, 20)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AHighCrossIsJudgedAtTheDeliveryPointAheadOfTheForward(int side)
        {
            int Score(int x, int y) => LoftedOption(MatchAction.Cross, side, x, y);
            Assert.That(Score(90, 22), Is.GreaterThan(Score(96, 34)));
            Assert.That(Score(93, 34), Is.GreaterThan(Score(96, 34)));
        }
    }
}
