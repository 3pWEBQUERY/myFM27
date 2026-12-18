using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine CrossAtKeeper(int lateral, int height, int other = -1)
        {
            var game = Game(84);
            game.SetScene(-1);
            foreach (var p in game.Players)
            {
                p.Active = p.Index == 11 || p.Index == other;
                p.NextThink = 12;
                p.Reaction = 20;
                p.X = p.TargetX = 100000;
                p.Y = p.TargetY = p.Index == 11 ? 34000 : 35550;
            }
            var keeper = game.Players[11];
            keeper.Boost(PlayerAttribute.Handling, 20);
            keeper.Boost(PlayerAttribute.ClaimingCrosses, 20);
            var ball = game.Ball;
            ball.Action = MatchAction.Cross;
            ball.LastTouch = 7;
            ball.VX = height > 110 ? 400 : 160;
            ball.X = keeper.X - ball.VX;
            ball.Y = keeper.Y + lateral;
            ball.Z = height;
            ball.VZ = height > 110 ? 12 : 0;
            return game;
        }

        [TestCase(MatchAction.Cross)]
        [TestCase(MatchAction.Clear)]
        [TestCase(MatchAction.Switch)]
        public void KeeperCannotCatchAnUnreachableHighBallOnASecondAttemptInTheSameStep(MatchAction action)
        {
            var game = CrossAtKeeper(700, 1750);
            game.Ball.Action = action;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(game.Ball.LastTouch, Is.EqualTo(7));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Recovery), Is.False);
        }

        [TestCase(13)]
        [TestCase(9)]
        public void KeeperWhoMissesACrossLeavesTheHeaderToThePlayerWithinReach(int other)
        {
            var game = CrossAtKeeper(700, 1750, other);
            // Der zweite Spieler hat Zeit, sich zur Flanke zu stellen.
            game.Ball.Age = 5;
            game.Players[other].Vision.Ball.See(game.Ball.X, game.Ball.Y, game.Ball.VX, 0, 0);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Duel), Is.False);
            Assert.That(game.Ball.LastTouch, Is.EqualTo(other));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Recovery &&
                e.PlayerId == game.Players[11].PersonId), Is.False);
        }

        [Test]
        public void KeeperStillCatchesAReachableCrossWithHisHands()
        {
            var game = CrossAtKeeper(100, 1750);
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(11));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Recovery), Is.EqualTo(1));
            game.Step();
            Assert.That(game.Ball.Z, Is.EqualTo(1400));
        }

        [Test]
        public void KeeperCanControlALowCrossWithHisFootEvenIfHeCannotReachItWithHisHands()
        {
            var game = CrossAtKeeper(700, 110);
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(11));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Recovery), Is.EqualTo(1));
            game.Step();
            Assert.That(game.Ball.Z, Is.EqualTo(110));
        }

        [TestCase(0, 640, 120, 14, true)]
        [TestCase(1, 640, 120, 14, true)]
        [TestCase(0, 640, 120, 1, false)]
        [TestCase(1, 640, 350, 14, false)]
        [TestCase(1, -840, 120, 14, false)]
        [TestCase(0, 1000, 120, 14, false)]
        public void KeeperCanReachForwardForASlowDribbleAfterReacting(int side, int depth,
            int speed, int age, bool caught)
        {
            var keeper = Game().Players[side * 11];
            keeper.Boost(PlayerAttribute.Handling, 20);
            keeper.Boost(PlayerAttribute.OneOnOnes, 20);
            keeper.Reaction = 9;
            var ball = new MatchBall
            {
                X = keeper.X + depth * keeper.Direction, Y = keeper.Y, Z = 110,
                VX = -speed * keeper.Direction, Age = age, Action = MatchAction.Dribble
            };
            var outcome = Keeping.TrySave(keeper, ball, false, new SimulationRandom(127));
            Assert.That(outcome, Is.EqualTo(caught ? SaveResult.Caught : SaveResult.Miss));
        }
    }
}
