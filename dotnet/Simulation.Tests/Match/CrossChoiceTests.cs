using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static MatchPlayer WideDelivery(int side, int wing, int depth, int speed, int width = 28000,
            bool outlet = false, bool hidden = false, ulong seed = 2)
        {
            var game = Data.Value.Create(43);
            var passer = game.Players[11 * side + 7];
            var runner = game.Players[11 * side + 9];
            var support = game.Players[11 * side + 3];
            int X(int x) => side == 0 ? x : 105000 - x;
            foreach (var q in game.Players)
                q.Active = q == passer || q == runner || outlet && q == support;
            passer.X = X(98400); passer.Y = 34000 + wing * width;
            passer.FacingX = -600 * passer.Direction; passer.FacingY = -800 * wing;
            runner.X = X(depth); runner.Y = 34000 - wing * 1000;
            runner.VX = speed * passer.Direction;
            support.X = X(84500); support.Y = 34000 + wing * 22200;
            game.SetScene(passer.Index);
            if (hidden)
            {
                passer.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 0, 0, 9);
                passer.FacingX *= -1; passer.FacingY *= -1;
            }
            new DecisionEngine(Data.Value.RoleText).Think(passer, game.Players, game.Ball,
                passer.Index, side, new TeamPlan(), 10, 0, new SimulationRandom(seed));
            Assert.That(passer.Vision.Contacts[runner.Index].SeenAt, Is.EqualTo(hidden ? 9 : 10));
            Assert.That(passer.Options[(int)MatchAction.Cross], Is.GreaterThan(-1000));
            return passer;
        }

        [TestCase(0, -1)]
        [TestCase(0, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 1)]
        public void CrossChoiceValuesTheRunTowardsTheLandingPoint(int side, int wing)
        {
            int Score(int speed) => WideDelivery(side, wing, 81000, speed).Options[(int)MatchAction.Cross];
            int arriving = Score(220), leaving = Score(-220);
            TestContext.Progress.WriteLine($"Flanke {side}/{wing} · zum Ziel {arriving} · vom Ziel weg {leaving}");
            Assert.That(arriving, Is.GreaterThan(leaving));
        }

        [TestCase(0, 1)]
        [TestCase(1, -1)]
        public void CrossChoiceAllowsMoreTimeForALongerFlight(int side, int wing)
        {
            int Difference(int width)
            {
                int Score(int speed) => WideDelivery(side, wing, 86100, speed, width).Options[(int)MatchAction.Cross];
                // Aus derselben Position braucht der abgewandte Läufer
                // mehr Zeit, um vor der Landung noch umzudrehen.
                return Score(220) - Score(-220);
            }
            Assert.That(Difference(16000), Is.GreaterThan(Difference(31000)));
        }

        [TestCase(0, -1)]
        [TestCase(1, 1)]
        public void CrossChoiceCannotReadAnUnseenChangeOfDirection(int side, int wing)
        {
            int Score(int speed) => WideDelivery(side, wing, 81000, speed, hidden: true).Options[(int)MatchAction.Cross];
            Assert.That(Score(220), Is.EqualTo(Score(-220)));
        }

        [TestCase(0, 1, 2)]
        [TestCase(1, -1, 1)]
        public void CrossChoiceCanYieldToAnOpenPassBackWhenTheRunnerTurnsAway(int side, int wing, int seed)
        {
            var towards = WideDelivery(side, wing, 81000, 220, outlet: true, seed: (ulong)seed);
            var away = WideDelivery(side, wing, 81000, -220, outlet: true, seed: (ulong)seed);
            int pass = towards.Options[(int)MatchAction.Foot];
            int forward = towards.Options[(int)MatchAction.Cross];
            int retreat = away.Options[(int)MatchAction.Cross];
            TestContext.Progress.WriteLine($"Flügel {side}/{wing} · Flanke {forward} oder {retreat} · Fusspass {pass}");
            Assert.That(away.Options[(int)MatchAction.Foot], Is.EqualTo(pass));
            Assert.That(forward, Is.GreaterThan(pass));
            Assert.That(retreat, Is.LessThan(pass));
            Assert.That(towards.Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(towards.Receiver, Is.EqualTo(side * 11 + 9));
            Assert.That(towards.AimX, Is.EqualTo(side == 0 ? 87800 : 17200));
            Assert.That(away.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(away.Receiver, Is.EqualTo(side * 11 + 3));
        }
    }
}
