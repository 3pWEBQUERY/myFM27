using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static int ThreadBall(int skill, int depth)
        {
            var match = Data.Value.Create(42);
            var p = match.Players[7];
            var runner = match.Players[9];
            var marker = match.Players[13];
            var goalkeeper = match.Players[11];
            foreach (var other in match.Players)
                other.Active = other == p || other == runner || other == marker || other == goalkeeper;
            p.X = 68000; p.Y = 35000; p.FacingX = 1000; p.FacingY = 0;
            p.Boost(PlayerAttribute.Anticipation, skill - p.Skill(PlayerAttribute.Anticipation));
            runner.X = depth; runner.Y = 33000; runner.VX = 250;
            marker.X = 79000; marker.Y = 45000;
            goalkeeper.X = 101000; goalkeeper.Y = 34000;
            match.SetScene(p.Index);
            new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball, p.Index,
                p.Side, new TeamPlan(), 20, 0, new SimulationRandom(5));
            return p.Options[(int)MatchAction.Through];
        }

        [Test]
        public void ExperiencedPasserRecognisesAnEarlyRunBeyondTheLastDefender()
        {
            Assert.That(ThreadBall(18, 80400), Is.LessThan(ThreadBall(5, 80400)));
            Assert.That(ThreadBall(18, 77300), Is.EqualTo(ThreadBall(5, 77300)));
            Assert.That(ThreadBall(5, 85600), Is.LessThan(ThreadBall(5, 77300) - 30));
        }

        [TestCase(74900, 210, true)]
        [TestCase(74900, -120, false)]
        [TestCase(73400, 230, true)]
        [TestCase(73400, 65, false)]
        [TestCase(80500, 230, true)]
        [TestCase(81200, 230, false)]
        public void RunnerTimesHisBreakAccordingToSpeedAndDistanceToTheLine(int x, int velocity, bool pastLine)
        {
            var match = Game(76);
            var passer = match.Players[7];
            var forward = match.Players[9];
            foreach (var p in match.Players) p.Active = false;
            passer.Active = forward.Active = match.Players[13].Active = match.Players[11].Active = true;
            passer.X = 68000; passer.Y = 34000;
            forward.X = x; forward.Y = 27000; forward.VX = velocity;
            match.Players[13].X = 79000; match.Players[13].Y = 41000;
            match.Players[11].X = 101000; match.Players[11].Y = 34000;
            forward.FacingX = 0; forward.FacingY = 1000;
            match.SetScene(passer.Index);
            new DecisionEngine(Data.Value.RoleText).Think(forward, match.Players, match.Ball, passer.Index,
                passer.Side, new TeamPlan(), 0, 0, new SimulationRandom(5));
            Assert.That(forward.TargetX > 79000, Is.EqualTo(pastLine));
        }
    }
}
