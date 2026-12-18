using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void ARunnersSingleStepAcrossTheLineIsNotJudgedWithMillimetrePrecision()
        {
            int Rating(int x)
            {
                var match = Game();
                var p = match.Players[7];
                var runner = match.Players[9];
                foreach (var other in match.Players) other.Active = false;
                p.Active = runner.Active = match.Players[13].Active = match.Players[11].Active = true;
                p.X = 68000; p.Y = 35000;
                runner.X = x; runner.Y = 35000; runner.VX = 190;
                match.Players[13].X = 79000; match.Players[13].Y = 42000;
                match.Players[11].X = 101000; match.Players[11].Y = 34000;
                match.SetScene(p.Index);
                new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball, p.Index, p.Side,
                    new TeamPlan(), 20, 0, new SimulationRandom(5));
                return p.Options[(int)MatchAction.Through];
            }
            var justOn = Rating(78950);
            var justOff = Rating(79050);
            Assert.That(justOn - justOff, Is.InRange(0, 5));
            Assert.That(Rating(84000), Is.LessThan(justOff - 30));
        }

        [Test]
        public void ThroughPassRequiresAForwardRunToBeatAnOrdinaryCombination()
        {
            int Rating(int vx)
            {
                var match = Game();
                var p = match.Players[7];
                var runner = match.Players[9];
                foreach (var other in match.Players) other.Active = false;
                p.Active = runner.Active = true;
                p.X = 56000; p.Y = 35000;
                runner.X = 63500; runner.Y = 35000; runner.VX = vx;
                match.SetScene(p.Index);
                new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball, p.Index, p.Side,
                    new TeamPlan(), 20, 0, new SimulationRandom(5));
                return p.Options[(int)MatchAction.Through];
            }
            Assert.That(Rating(-180), Is.LessThan(Rating(180) - 12));
        }

        [Test]
        public void PressureMakesAPassAcrossTheBodyRiskierThanAStraightOutlet()
        {
            int Rating(int facing)
            {
                var match = Game();
                var p = match.Players[7];
                var runner = match.Players[9];
                var marker = match.Players[13];
                foreach (var other in match.Players) other.Active = false;
                p.Active = runner.Active = marker.Active = true;
                p.X = 42000; p.Y = 34000; p.FacingX = facing; p.FacingY = 968;
                runner.X = 55000; runner.Y = 34000;
                marker.X = p.X; marker.Y = p.Y + 1600;
                match.SetScene(p.Index);
                new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball, p.Index, p.Side,
                    new TeamPlan(), 20, 0, new SimulationRandom(5));
                return p.Options[(int)MatchAction.Foot];
            }
            Assert.That(Rating(-250), Is.LessThan(Rating(250)));
        }

        [Test]
        public void ForwardAlreadyInStrideCanAttackTheSpaceBehindTheLineAtRelease()
        {
            var match = Game();
            var sender = match.Players[7];
            var runner = match.Players[9];
            foreach (var other in match.Players) other.Active = false;
            sender.Active = runner.Active = match.Players[13].Active = match.Players[11].Active = true;
            sender.X = 68000; sender.Y = 34000;
            runner.X = 78200; runner.Y = 27000; runner.VX = 190;
            match.Players[13].X = 79000; match.Players[13].Y = 41000;
            match.Players[11].X = 101000; match.Players[11].Y = 34000;
            runner.FacingX = 0; runner.FacingY = 1000;
            match.SetScene(sender.Index);
            new DecisionEngine(Data.Value.RoleText).Think(runner, match.Players, match.Ball, sender.Index, sender.Side,
                new TeamPlan(), 0, 0, new SimulationRandom(5));
            Assert.That(runner.TargetX, Is.GreaterThan(79000));
            Assert.That(runner.Speed, Is.GreaterThan(150));
        }

        [Test]
        public void AReceiverRunningAcrossAPassAccountsForHisOwnBrakingDistance()
        {
            var match = Game();
            var runner = match.Players[9];
            foreach (var other in match.Players) other.Active = false;
            runner.Active = true;
            runner.X = 50000; runner.Y = 34000; runner.VY = 240;
            runner.FacingX = -1000; runner.FacingY = 0;
            var ball = new MatchBall { X = 43000, Y = 34000, VX = 590, Action = MatchAction.Foot };
            new DecisionEngine(Data.Value.RoleText).Think(runner, match.Players, ball, -1, runner.Side,
                new TeamPlan(), 0, 0, new SimulationRandom(1));
            Assert.That(runner.TargetX, Is.GreaterThanOrEqualTo(49000));
        }

        [Test]
        public void SupportingMidfielderMovesAwayFromAMarkerInTheReceivingLane()
        {
            var match = Game();
            var sender = match.Players[5];
            var runner = match.Players[7];
            var marker = match.Players[13];
            foreach (var other in match.Players) other.Active = false;
            sender.Active = runner.Active = marker.Active = true;
            sender.X = 44000; sender.Y = 34000;
            runner.X = runner.BaseX = 51000; runner.Y = runner.BaseY = 38000;
            runner.FacingX = -1000; runner.FacingY = 0;
            marker.X = 50000; marker.Y = 36000;
            match.SetScene(sender.Index);
            var think = new DecisionEngine(Data.Value.RoleText);
            think.Think(runner, match.Players, match.Ball, sender.Index, sender.Side,
                new TeamPlan(), 0, 0, new SimulationRandom(5));
            int marked = runner.TargetY;
            marker.Active = false;
            think.Think(runner, match.Players, match.Ball, sender.Index, sender.Side,
                new TeamPlan(), 0, 0, new SimulationRandom(5));
            Assert.That(marked, Is.GreaterThan(runner.TargetY));
        }

        [Test]
        public void ClosingMarkerCanContestALongPassBeforeTheReceiverTurns()
        {
            int Rating(int offset)
            {
                var match = Game();
                var p = match.Players[7];
                var runner = match.Players[9];
                var marker = match.Players[13];
                foreach (var other in match.Players) other.Active = false;
                p.Active = runner.Active = marker.Active = true;
                p.X = 42000; p.Y = 34000;
                runner.X = 59500; runner.Y = 34000;
                marker.X = runner.X; marker.Y = runner.Y + offset; marker.VY = -100;
                match.SetScene(p.Index);
                new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball, p.Index, p.Side,
                    new TeamPlan(), 20, 0, new SimulationRandom(5));
                return p.Options[(int)MatchAction.Foot];
            }
            Assert.That(Rating(6300), Is.LessThan(Rating(11000)));
        }

        [Test]
        public void PassLaneRiskDoesNotDependOnTheOrderOfDefenders()
        {
            int Rating(bool swap)
            {
                var match = Game();
                var p = match.Players[7];
                var runner = match.Players[9];
                var closer = match.Players[swap ? 14 : 13];
                var farther = match.Players[swap ? 13 : 14];
                foreach (var other in match.Players) other.Active = false;
                p.Active = runner.Active = closer.Active = farther.Active = true;
                p.X = 42000; p.Y = 34000;
                runner.X = 52500; runner.Y = 34000;
                closer.X = 49000; closer.Y = 37000;
                farther.X = 55300; farther.Y = 36800;
                match.SetScene(p.Index);
                new DecisionEngine(Data.Value.RoleText).Think(p, match.Players, match.Ball, p.Index, p.Side,
                    new TeamPlan(), 20, 0, new SimulationRandom(5));
                return p.Options[(int)MatchAction.Foot];
            }
            Assert.That(Rating(false), Is.EqualTo(Rating(true)));
        }
    }
}
