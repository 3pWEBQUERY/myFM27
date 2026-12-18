using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Beide laufen aufeinander zu. Kann der Verteidiger Ball und
        // Gegner schon im nächsten Schritt im Stehen erreichen?
        [TestCase(0, 1830, 140, 400, 0, true)]
        [TestCase(1, 1830, 140, 400, 0, true)]
        [TestCase(0, 1710, 160, 400, 0, false)]
        [TestCase(1, 1710, 160, 400, 0, false)]
        [TestCase(0, 1710, 160, 400, 700, true)]
        [TestCase(1, 1710, 160, 400, -700, true)]
        [TestCase(0, 1830, 140, 140, 0, false)]
        [TestCase(1, 1830, 140, 140, 0, false)]
        public void SlidingChallengeWeighsTheNextStandingOpportunity(
            int side, int startGap, int speed, int lead, int lateral, bool expected)
        {
            var match = ApproachForSlide(side, startGap, speed, lead, lateral);
            match.Step();
            var carrier = match.Players[11 * side + 9];
            var defender = match.Players[11 * (1 - side) + 3];
            Assert.That(System.Math.Abs(defender.X - carrier.X), Is.InRange(1251, 1519));
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Duel), Is.EqualTo(expected));
        }

        [TestCase(0, 7, 140, true)]
        [TestCase(1, 7, 140, true)]
        [TestCase(0, 12, 0, true)]
        [TestCase(1, 12, 0, true)]
        [TestCase(0, 12, 140, false)]
        [TestCase(1, 12, 140, false)]
        public void SlidingChallengeRequiresCommitmentSpeedAndSight(int side, int aggression, int speed, bool sees)
        {
            var match = ApproachForSlide(side, speed == 0 ? 1480 : 1830, speed, 400, 0, aggression, sees);
            match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Duel), Is.False);
        }

        private MatchEngine ApproachForSlide(int side, int startGap, int speed, int lead, int lateral,
            int aggression = 12, bool sees = true)
        {
            var match = Game(59);
            var carrier = match.Players[11 * side + 9];
            var defender = match.Players[11 * (1 - side) + 3];
            int sign = carrier.Direction;
            carrier.X = 52500; carrier.Y = 34000;
            defender.X = carrier.X + startGap * sign; defender.Y = 34000;
            defender.Boost(PlayerAttribute.Aggression, aggression - defender.Skill(PlayerAttribute.Aggression));
            carrier.VX = speed * sign; defender.VX = -speed * sign;
            match.SetScene(carrier.Index);
            match.Ball.X = carrier.X + lead * sign;
            match.Ball.VY = lateral;
            foreach (var p in match.Players)
            {
                p.Active = p == carrier || p == defender;
                p.TargetX = p.X + p.Direction * 6000; p.TargetY = p.Y;
                p.FacingX = p.Direction * 1000; p.FacingY = 0;
                p.LookX = p.FacingX; p.LookY = 0; p.NextThink = 20;
                if (sees) p.Vision.Ball.See(match.Ball.X, match.Ball.Y, 0, lateral, 0);
                else p.LookX = -p.FacingX;
            }
            return match;
        }
    }
}
