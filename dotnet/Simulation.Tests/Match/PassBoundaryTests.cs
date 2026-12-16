using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        [TestCase(0, MatchAction.Through)]
        [TestCase(1, MatchAction.Through)]
        public void GroundPassRiskUsesTheSameTouchlineTargetAsThePass(int side, MatchAction action)
        {
            int Score(int pace, bool blocked)
            {
                var match = Game();
                var passer = match.Players[11 * side + 7];
                var runner = match.Players[11 * side + 9];
                var defender = match.Players[11 * (1 - side) + 3];
                foreach (var p in match.Players) p.Active = p == passer || p == runner || p == defender;
                int X(int x) => side == 0 ? x : 105000 - x;
                int Y(int y) => side == 0 ? y : 68000 - y;
                passer.X = X(70000); passer.Y = Y(10000);
                runner.X = X(92000); runner.Y = Y(1000);
                runner.VY = -passer.Direction * pace;
                defender.X = X(81000); defender.Y = Y(blocked ? 5000 : 21000);
                match.SetScene(passer.Index);
                new DecisionEngine(Data.Value.RoleText).Think(passer, match.Players, match.Ball,
                    passer.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(42));
                return passer.Options[(int)action];
            }

            // Bei beiden Tempi liegt der anvisierte Punkt auf der Seitenlinie.
            // Der Vergleich isoliert das Risiko vom Tempo des Empfängers.
            int Penalty(int pace) => Score(pace, false) - Score(pace, true);
            int slow = Penalty(100);
            Assert.That(slow, Is.Positive);
            Assert.That(Penalty(250), Is.EqualTo(slow));
        }
    }
}
