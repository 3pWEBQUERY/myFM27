using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer FirstCarry(int side, int speed, int markerSpeed = 0, int gap = 4600,
            bool forwardView = true, int margin = 0, int time = 100, int depth = 83500, int ballSpeed = 0)
        {
            var game = Game();
            var p = game.Players[side * 11 + 9];
            var marker = game.Players[(1 - side) * 11 + 4];
            foreach (var q in game.Players) q.Active = q == p || q == marker;
            p.Boost(PlayerAttribute.Anticipation, 20);
            p.Boost(PlayerAttribute.Concentration, 20);
            p.Fatigue = 0;
            p.X = side == 0 ? depth : 105000 - depth;
            p.Y = 34000;
            p.VX = p.Direction * speed;
            p.FacingX = p.Direction * (forwardView ? 1000 : -1000);
            marker.X = p.X + p.Direction * gap;
            marker.Y = p.Y;
            marker.VX = p.Direction * markerSpeed;
            game.SetScene(p.Index);
            game.Ball.Action = MatchAction.Hold;
            game.Ball.X += p.Direction * 450;
            game.Ball.VX = p.VX + p.Direction * ballSpeed;
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball,
                p.Index, side, new TeamPlan(), 100, margin, new SimulationRandom(91), time);
            Assert.That(p.Reaction, Is.EqualTo(4));
            return p;
        }

        private static int FirstCarryValue(MatchPlayer p) => p.Options[(int)MatchAction.Dribble];

        [TestCase(0)]
        [TestCase(1)]
        public void FirstCarryInStrideAccountsForClosingOrRetreatingMarkers(int side)
        {
            var away = FirstCarry(side, 200, 240);
            var closing = FirstCarry(side, 200, -240);
            var still = FirstCarry(side, 200);
            TestContext.Progress.WriteLine($"Annahme {side} · weicht zurück {FirstCarryValue(away)}, steht {FirstCarryValue(still)}, rückt vor {FirstCarryValue(closing)}");
            Assert.That(FirstCarryValue(away), Is.GreaterThan(FirstCarryValue(still)));
            Assert.That(FirstCarryValue(still), Is.GreaterThan(FirstCarryValue(closing)));
            Assert.That(away.Options[(int)MatchAction.Shoot], Is.EqualTo(closing.Options[(int)MatchAction.Shoot]));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FirstCarryAndContinuationSeeTheSameFreeSpaceAhead(int side)
        {
            int fresh = FirstCarryValue(FirstCarry(side, 200));
            Assert.That(fresh, Is.GreaterThan(FirstCarryValue(FirstCarry(side, 0))));
            Assert.That(fresh, Is.EqualTo(FirstCarryValue(DribbleWindow(side, 4600, 0, 0, 0))));
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 45)]
        [TestCase(1, 45)]
        [TestCase(0, -200)]
        [TestCase(1, -200)]
        public void FirstCarryFromASlowOrBackwardReceptionDoesNotAssumeAFreeRun(int side, int speed)
        {
            Assert.That(FirstCarry(side, speed, 240, depth: 83700).Options,
                Is.EqualTo(FirstCarry(side, speed, -240, depth: 83700).Options));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FirstCarryCannotClaimAnUnseenLaneOrIgnoreAnImmediateTackle(int side)
        {
            Assert.That(FirstCarry(side, 200, 240, forwardView: false).Options,
                Is.EqualTo(FirstCarry(side, 200, -240, forwardView: false).Options));
            Assert.That(FirstCarryValue(FirstCarry(side, 200, 240, gap: 1600)),
                Is.LessThanOrEqualTo(FirstCarryValue(FirstCarry(side, 0, 240, gap: 1600))));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FirstCarryDoesNotEraseTheLateDeficitIncentiveToShoot(int side)
        {
            int Margin(int time)
            {
                var p = FirstCarry(side, 200, margin: -1, time: time);
                return p.Options[(int)MatchAction.Shoot] - FirstCarryValue(p);
            }
            Assert.That(Margin(105000), Is.GreaterThan(Margin(100)));
        }

        [TestCase(0, 2600)]
        [TestCase(1, 2600)]
        [TestCase(0, 3000)]
        [TestCase(1, 3000)]
        public void FirstCarryRequiresSpaceToSecureTheTouchBeforeCreditingAFreeRun(int side, int gap)
        {
            // Bei maximaler Vorlage von 1,25 m könnte der Gegner den Ball
            // noch im Zweikampf erreichen, selbst wenn er gerade zurückweicht.
            Assert.That(FirstCarryValue(FirstCarry(side, 200, 240, gap)),
                Is.EqualTo(FirstCarryValue(FirstCarry(side, 0, 240, gap))));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FirstCarryCannotAssumeControlOfABallEscapingBeforeTheNextStep(int side)
        {
            Assert.That(FirstCarry(side, 200, 240, ballSpeed: 900).Options,
                Is.EqualTo(FirstCarry(side, 200, -240, ballSpeed: 900).Options));
        }

        [TestCase(0, 80000)]
        [TestCase(1, 80000)]
        [TestCase(0, 93000)]
        [TestCase(1, 93000)]
        public void FirstCarryNeedsAnImprovedThreatOutsideTheCloseShotZone(int side, int depth)
        {
            // Bei 80 m reichen 4 × 100 mm für keinen höheren Gefahrenwert.
            Assert.That(FirstCarry(side, 100, 240, depth: depth).Options,
                Is.EqualTo(FirstCarry(side, 100, -240, depth: depth).Options));
        }
    }
}
