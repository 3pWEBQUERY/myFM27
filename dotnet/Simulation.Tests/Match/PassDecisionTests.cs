using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer PassToMovingForward(int side, int lateralSpeed)
        {
            var match = Game();
            var passer = match.Players[11 * side + 8];
            var runner = match.Players[11 * side + 9];
            foreach (var p in match.Players) p.Active = p == passer || p == runner;
            // Gleiches Passfenster, gleicher Ausgangsort und gleiches Tempo.
            // Nur die Bewegung zum Zentrum oder zur Seitenlinie unterscheidet sich.
            int X(int depth) => side == 0 ? depth : 105000 - depth;
            int Y(int offset) => 34000 + passer.Direction * offset;
            passer.X = X(84000); passer.Y = Y(-16000);
            passer.FacingX = 0; passer.FacingY = passer.Direction * 1000;
            runner.X = X(86700); runner.Y = Y(9000);
            runner.VY = passer.Direction * lateralSpeed;
            match.SetScene(passer.Index);
            new DecisionEngine(Data.Value.RoleText).Think(passer, match.Players, match.Ball,
                passer.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(42));
            return passer;
        }

        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        [TestCase(0, MatchAction.Through)]
        [TestCase(1, MatchAction.Through)]
        [TestCase(0, MatchAction.Switch)]
        [TestCase(1, MatchAction.Switch)]
        [TestCase(0, MatchAction.Cross)]
        [TestCase(1, MatchAction.Cross)]
        public void EqualPassesAreWorthMoreWhenTheReceiverArrivesAtABetterAngle(int side, MatchAction action)
        {
            var inside = PassToMovingForward(side, -190);
            var outside = PassToMovingForward(side, 190);
            Assert.That(outside.Options[(int)action], Is.GreaterThan(-1000));
            Assert.That(inside.Options[(int)action], Is.GreaterThan(outside.Options[(int)action]));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingAngleDoesNotChangeTheCarriersOwnShotOrDribble(int side)
        {
            var inside = PassToMovingForward(side, -190);
            var outside = PassToMovingForward(side, 190);
            foreach (var action in new[] { MatchAction.Shoot, MatchAction.Dribble, MatchAction.Hold, MatchAction.Clear })
                Assert.That(inside.Options[(int)action], Is.EqualTo(outside.Options[(int)action]));
        }
    }
}
