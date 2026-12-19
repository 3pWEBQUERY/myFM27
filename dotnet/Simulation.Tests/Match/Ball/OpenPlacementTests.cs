using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class OpenPlacementTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private ShotKind Finish(int direction, int keeperOffset = 4300, int keeperMotion = 0, int lastSeen = 7,
            bool own = true, int along = 190, int across = 0, int distance = 19500,
            int pressure = 76, int height = 110, int gap = 500, Restart restart = Restart.None)
        {
            int goal = direction > 0 ? MatchMath.LengthMm : 0;
            var p = new MatchPlayer(direction > 0 ? 9 : 20,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
            {
                X = goal - direction * (distance + gap), Y = 34000 - direction * 2600,
                VX = direction * 112, FacingX = 1000 * direction, FacingY = 0, Fatigue = 0
            };
            p.Boost(Technique, 8 - p.Skill(Technique));
            p.Boost(FirstTouch, 11 - p.Skill(FirstTouch));
            p.Boost(Finishing, 11 - p.Skill(Finishing));
            p.Boost(Strength, 7 - p.Skill(Strength));
            var ball = new MatchBall
            {
                X = p.X + direction * gap, Y = p.Y, Z = height, Age = 5,
                VX = direction * along, VY = direction * across, Action = MatchAction.Dribble,
                LastTouch = own ? p.Index : p.Index - 1
            };
            p.Vision.Ball.See(ball.X, ball.Y, ball.VX, ball.VY, 7);
            p.Vision.Contacts[11 * (1 - p.Side)].See(goal - direction * 4000, p.Y + direction * keeperOffset,
                0, direction * keeperMotion, lastSeen);
            var rng = new SimulationRandom(598);
            var expected = new SimulationRandom(598);
            for (int i = 0; i < 3; i++) expected.NextInt(-1000, 1001);
            var result = Kicking.Kick(ball, p, MatchAction.Shoot, goal, p.Y, pressure,
                PitchSurface.Dry, false, restart, rng);
            Assert.That(rng.State, Is.EqualTo(expected.State));
            return result;
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void AControlledRollCanSupplyTheMissingPaceToAnOpenCorner(int direction)
        {
            Assert.That(Finish(direction), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(direction, -4300), Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheOpeningMustAllowForKeeperMotionAndShootingError(int direction)
        {
            Assert.That(Finish(direction, 3600), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, 3600, 170), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(direction, -3600, -170), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(direction, 4300, -170), Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheShooterNeedsACurrentViewAndHisOwnControlledTouch(int direction)
        {
            Assert.That(Finish(direction, lastSeen: 6), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, own: false), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, along: 0), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, along: -190), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, across: 130), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, gap: 1250), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, pressure: 100), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, distance: 24500, keeperOffset: 5500), Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void AHighBallOrRestartCannotUseTheRollOfADribble(int direction)
        {
            Assert.That(Finish(direction, height: 800), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(direction, height: 1320), Is.EqualTo(ShotKind.Header));
            Assert.That(Finish(direction, restart: Restart.DirectFreeKick), Is.EqualTo(ShotKind.Power));
        }
    }
}
