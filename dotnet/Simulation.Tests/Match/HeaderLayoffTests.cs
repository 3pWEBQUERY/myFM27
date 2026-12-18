using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (MatchEngine Match, MatchPlayer Passer, MatchPlayer Runner) WingHeader(int side, int wing)
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[side * 11 + 6];
            var runner = game.Players[side * 11 + 9];
            p.X = side == 0 ? 94500 : 10500;
            p.Y = 34000 + wing * 18500;
            p.FacingX = p.Direction * 600;
            p.FacingY = -800 * wing;
            runner.X = p.X - p.Direction * 1000;
            runner.Y = p.Y - wing * 8400;
            runner.VX = p.Direction * 95;
            runner.VY = 0;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y; b.Z = 1870;
            b.VZ = -110; b.VX = p.Direction * 430;
            b.Age = 37; b.Action = MatchAction.Switch;
            p.Vision.Ball.See(b.X, b.Y, b.VX, b.VY, game.Tick);
            p.Vision.Contacts[runner.Index].See(runner.X, runner.Y, runner.VX, 0, game.Tick);
            return (game, p, runner);
        }

        [TestCase(0, -1)]
        [TestCase(0, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 1)]
        public void WideHeaderFindsAnObservedRunInsideInsteadOfClearingPastTheGoal(int side, int wing)
        {
            var (game, p, runner) = WingHeader(side, wing);
            game.Take(p, airborne: true);
            var pass = game.Events.Last();
            Assert.That(pass.Kind, Is.EqualTo(EventKind.Pass));
            Assert.That(pass.Action, Is.EqualTo(MatchAction.Lead));
            Assert.That(pass.TargetId, Is.EqualTo(runner.PersonId));
            Assert.That((p.AimX - runner.X) * p.Direction, Is.Positive);
            Assert.That(p.AimY, Is.EqualTo(runner.Y));
            Assert.That(game.Ball.VY * wing, Is.Negative);
            Assert.That(pass.Success, Is.False);
            Assert.That(game.Ball.LastTouch, Is.EqualTo(p.Index));
            Assert.That(game.Ball.Z, Is.EqualTo(1870));
        }

        [TestCase("unbekannt")]
        [TestCase("veraltet")]
        [TestCase("gesperrt")]
        [TestCase("abseits")]
        [TestCase("gestreckt")]
        [TestCase("inaktiv")]
        [TestCase("zu weit")]
        [TestCase("zu nah")]
        [TestCase("eigene Hälfte")]
        [TestCase("Ball ungesehen")]
        [TestCase("Rücken")]
        public void HeaderLayoffNeedsAnAvailableObservedLane(string situation)
        {
            var (game, p, runner) = WingHeader(0, 1);
            var seen = p.Vision.Contacts;
            switch (situation)
            {
                case "unbekannt": seen[runner.Index] = default; break;
                case "veraltet": seen[runner.Index].SeenAt = -30; break;
                case "gesperrt": seen[12].See(p.X, p.Y - 4000, 0, 0, 0); break;
                case "abseits":
                    seen[runner.Index].See(p.X + 2900, runner.Y, 0, 0, 0);
                    seen[11].See(104000, 34000, 0, 0, 0);
                    seen[12].See(p.X + 700, 36500, 0, 0, 0);
                    break;
                case "gestreckt": game.Ball.X += 900; break;
                case "inaktiv": runner.Active = false; break;
                case "zu weit": seen[runner.Index].See(p.X, p.Y - 19000, 0, 0, 0); break;
                case "zu nah": seen[runner.Index].See(p.X, p.Y - 1000, 0, 0, 0); break;
                case "eigene Hälfte":
                    p.X = game.Ball.X = 36000;
                    p.Vision.Ball.See(p.X, p.Y, 0, 0, 0);
                    seen[runner.Index].See(p.X, runner.Y, 0, 0, 0);
                    break;
                case "Ball ungesehen": p.Vision.Ball = default; break;
                case "Rücken": seen[runner.Index].See(p.X - 8000, p.Y + 5100, 0, 0, 0); break;
            }
            game.Take(p, airborne: true);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Clear));
        }

        [Test]
        public void HeaderLayoffUsesTheLastSightingOnlyOnce()
        {
            var (game, p, runner) = WingHeader(1, -1);
            var seen = p.Vision.Contacts;
            int y = runner.Y;
            seen[runner.Index].See(runner.X, y - 300, 0, 100, -3);
            seen[runner.Index].Predict(0, 20, 12);
            runner.Y = 60000;
            game.Take(p, airborne: true);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Lead));
            Assert.That(p.AimY, Is.EqualTo(y + 100 * p.Skill(PlayerAttribute.Anticipation)));
        }

        [Test]
        public void AHeaderLayoffUsesHeadingAndDoesNotUsePassingOrFootTechnique()
        {
            (int X, int Y, int Z) Contact(int heading, int passing, int technique)
            {
                var (game, p, _) = WingHeader(0, 1);
                p.Boost(PlayerAttribute.Heading, heading - p.Skill(PlayerAttribute.Heading));
                p.Boost(PlayerAttribute.Passing, passing - p.Skill(PlayerAttribute.Passing));
                p.Boost(PlayerAttribute.Technique, technique - p.Skill(PlayerAttribute.Technique));
                var b = game.Ball;
                Kicking.Kick(b, p, MatchAction.Lead, b.X, b.Y - 12000, 0,
                    PitchSurface.Dry, false, Restart.None, new SimulationRandom(77));
                return (b.VX, b.VY, b.VZ);
            }
            var regular = Contact(12, 12, 12);
            Assert.That(Contact(12, 2, 3), Is.EqualTo(regular));
            Assert.That(Contact(2, 12, 12), Is.Not.EqualTo(regular));
        }

        [TestCase(70000, 750, true)]
        [TestCase(69999, 750, false)]
        [TestCase(70000, 751, false)]
        public void HeaderLayoffNeedsAnAttackingPositionAndRoomToDirectTheHeader(int depth, int gap, bool result)
        {
            var (game, p, runner) = WingHeader(0, 1);
            p.X = depth;
            game.Ball.X = depth + gap;
            p.Vision.Ball.See(game.Ball.X, p.Y, 0, 0, 0);
            p.Vision.Contacts[runner.Index].See(depth, runner.Y, 0, 0, 0);
            game.Take(p, airborne: true);
            Assert.That(game.Ball.Action, Is.EqualTo(result ? MatchAction.Lead : MatchAction.Clear));
        }

        [TestCase(1999, false)]
        [TestCase(2000, true)]
        [TestCase(14000, true)]
        [TestCase(14001, false)]
        public void HeaderLayoffHasALimitedRange(int range, bool result)
        {
            var (game, p, runner) = WingHeader(1, -1);
            p.Vision.Contacts[runner.Index].See(p.X, p.Y + range, 0, 0, game.Tick);
            game.Take(p, airborne: true);
            Assert.That(game.Ball.Action, Is.EqualTo(result ? MatchAction.Lead : MatchAction.Clear));
        }

        [TestCase(0, 1)]
        [TestCase(1, -1)]
        public void HeaderLayoffDoesNotFollowARunnerThroughTheGoalLine(int side, int wing)
        {
            var (game, p, runner) = WingHeader(side, wing);
            p.X = game.Ball.X = side == 0 ? 103000 : 2000;
            p.Vision.Ball.See(p.X, p.Y, 0, 0, 0);
            p.Vision.Contacts[runner.Index].See(p.X, runner.Y, p.Direction * 320, 0, 0);
            game.Take(p, airborne: true);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Clear));
        }

        [TestCase(0, false)]
        [TestCase(0, true)]
        [TestCase(1, false)]
        [TestCase(1, true)]
        public void HeaderLayoffWeightsScoringPositionAgainstTheRiskOfInterception(int side, bool blocked)
        {
            var (game, p, runner) = WingHeader(side, 1);
            var sight = p.Vision.Contacts;
            int other = side * 11 + 7;
            sight[other].See(p.X + p.Direction * 6000, p.Y - 1300, 0, 0, 0);
            if (blocked) sight[(1 - side) * 11 + 3].See(p.X, p.Y - 5300, 0, 0, 0);
            game.Take(p, airborne: true);
            Assert.That(p.Receiver, Is.EqualTo(blocked ? other : runner.Index));
        }

        [Test]
        public void HeaderLayoffLimitsThePaceOfLongAndShortPassesIndependently()
        {
            Assert.That(Kicking.HeaderPassSpeed(3600, 20), Is.EqualTo(360));
            Assert.That(Kicking.HeaderPassSpeed(14000, 5), Is.EqualTo(495));
            Assert.That(Kicking.HeaderPassSpeed(14000, 20), Is.LessThanOrEqualTo(690));
        }
    }
}
