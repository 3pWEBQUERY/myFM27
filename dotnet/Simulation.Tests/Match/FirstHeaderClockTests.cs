using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(1, 9)]
        [TestCase(-1, 9)]
        [TestCase(1, 13)]
        [TestCase(-1, 13)]
        public void EarlierHeadInterceptsTheCrossBeforeTheGloves(int wing, int field)
        {
            var game = HighCross(wing, field, 150, 950);
            game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(field));
            Assert.That(game.Ball.Y, Is.EqualTo(34000 + wing * 150));
            Assert.That(game.Ball.Z, Is.EqualTo(2110));
        }

        [TestCase(1, 950, 150, 0)]
        [TestCase(-1, 950, 150, 0)]
        [TestCase(1, 500, 500, 300)]
        [TestCase(-1, 500, 500, 300)]
        public void KeeperKeepsAnEarlierOrSimultaneousClaim(int wing, int playerY, int keeperY, int offset)
        {
            var game = HighCross(wing, 9, playerY, keeperY);
            var field = game.Players[9];
            field.X = field.TargetX = 100000 - offset;
            var keeper = game.Players[11];
            keeper.X = keeper.TargetX = 100000 + offset;
            game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(11));
        }

        [TestCase(1, true)]
        [TestCase(-1, true)]
        [TestCase(1, false)]
        [TestCase(-1, false)]
        public void AnUnavailableHeaderDoesNotCancelTheCatch(int wing, bool tooHigh)
        {
            var game = HighCross(wing, 9, 150, 950);
            var field = game.Players[9];
            if (tooHigh)
            {
                field.Boost(PlayerAttribute.Jumping, -40);
                game.Ball.Z = Duels.HeaderReach(field, game.Ball.Age, out _) + 100;
                game.Ball.VZ = -238;
            }
            else field.Active = false;

            game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(11));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ContestedEarlyHeaderIncludesBothJumpers(int wing)
        {
            var game = HighCross(wing, 9, 150, 950);
            var defender = game.Players[13];
            defender.Active = true;
            defender.X = defender.TargetX = 100740;
            defender.Y = defender.TargetY = 34000 + wing * 150;
            defender.Boost(PlayerAttribute.Jumping, 20);
            game.Step();
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Duel), Is.EqualTo(1));
            Assert.That(game.Ball.LastTouch, Is.AnyOf(9, 13));
        }

        private MatchEngine HighCross(int wing, int field, int playerY, int keeperY)
        {
            var game = Game(84);
            game.SetScene(-1);
            foreach (var p in game.Players)
            {
                p.Active = p.Index == field || p.Index == 11;
                p.NextThink = 30;
                p.X = p.TargetX = 100000;
                p.Y = p.TargetY = 34000 + wing * (p.Keeper ? keeperY : playerY);
            }
            game.Players[field].Boost(PlayerAttribute.Jumping, 20);
            var ball = game.Ball;
            ball.LastTouch = 7;
            ball.Action = MatchAction.Cross;
            ball.Age = 32;
            ball.X = 100000;
            ball.Y = 34000;
            ball.Z = 2125;
            ball.VY = wing * 1000;
            ball.VZ = -88;
            return game;
        }
    }
}
