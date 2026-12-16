using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, false, false)]
        [TestCase(1, false, false)]
        [TestCase(0, false, true)]
        [TestCase(1, false, true)]
        [TestCase(0, true, false)]
        [TestCase(1, true, false)]
        [TestCase(0, true, true)]
        [TestCase(1, true, true)]
        public void HeaderSelectionCountsOnlyPlayersWhoCanReachTheCross(
            int side, bool secondPlayer, bool rival)
        {
            bool won = false;
            for (ulong seed = 352; seed < (secondPlayer && rival ? 372UL : 353UL); seed++)
            {
                var match = Game(seed);
                match.SetScene(-1);
                var field = match.Players.Where(p => !p.Keeper)
                    .OrderBy(p => p.Profile.JumpReachCm).ToArray();
                var near = field.First(p => p.Side == side);
                var cover = field.Last(p => p.Side == side);
                var attacker = field.Last(p => p.Side != side);
                near.Boost(PlayerAttribute.Jumping, -20);
                cover.Boost(PlayerAttribute.Jumping, 20);
                attacker.Boost(PlayerAttribute.Jumping, 20);
                foreach (var p in match.Players)
                {
                    p.Active = p == near || p == cover && secondPlayer || p == attacker && rival;
                    p.NextThink = 30;
                    p.X = p.TargetX = 52500;
                    p.Y = p.TargetY = 34000 + (p == near ? 150 : p == cover ? 800 : -620);
                }

                var ball = match.Ball;
                ball.LastTouch = match.Players.First(p => !p.Active && !p.Keeper).Index;
                ball.Action = MatchAction.Cross;
                ball.Age = 38;
                ball.VX = 160;
                ball.X = 52500 - ball.VX;
                ball.Y = 34000;
                ball.VZ = 12;
                ball.Z = Duels.HeaderReach(near, ball.Age, out _) + 1;
                Assert.That(Duels.CanReachHeader(near, ball), Is.False);
                Assert.That(Duels.CanReachHeader(cover, ball), Is.True);
                Assert.That(Duels.CanReachHeader(attacker, ball), Is.True);
                int previous = ball.LastTouch;

                match.Step();

                Assert.That(match.Events.Any(e => e.Kind == EventKind.Duel), Is.EqualTo(secondPlayer && rival));
                if (secondPlayer && rival)
                {
                    Assert.That(ball.LastTouch, Is.AnyOf(cover.Index, attacker.Index));
                    won |= ball.LastTouch == cover.Index;
                }
                else
                    Assert.That(ball.LastTouch, Is.EqualTo(secondPlayer ? cover.Index : rival ? attacker.Index : previous));
            }
            if (secondPlayer && rival)
                Assert.That(won, Is.True, "Der zweite Spieler muss zum Luftduell zugelassen werden.");
        }
    }
}
