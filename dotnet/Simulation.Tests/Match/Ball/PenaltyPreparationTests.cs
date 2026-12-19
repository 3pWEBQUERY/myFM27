using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class PenaltyPreparationTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private MatchPlayer Player(int direction, int penalties = 14, int technique = 8)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 140, 26, rules);
            var p = new MatchPlayer(direction > 0 ? 9 : 20, profile)
            {
                X = direction > 0 ? 94000 : 11000, Y = 34000, Fatigue = 0
            };
            p.Boost(Technique, technique - p.Skill(Technique));
            p.Boost(Penalties, penalties - p.Skill(Penalties));
            p.Boost(Strength, 13 - p.Skill(Strength));
            p.Boost(Composure, 13 - p.Skill(Composure));
            return p;
        }

        private static (ShotKind Kind, MatchBall Ball) Strike(MatchPlayer p, int offset,
            Restart restart = Restart.Penalty)
        {
            int side = p.Direction * (p.Profile.StrongFoot == Foot.Left ? 1 : -1);
            var ball = new MatchBall { X = p.X, Y = p.Y };
            var random = new SimulationRandom(660802);
            var draws = new SimulationRandom(random.State);
            for (int i = 0; i < 3; i++) draws.NextInt(-1000, 1001);
            var shot = Kicking.Kick(ball, p, MatchAction.Shoot,
                p.X + p.Direction * 11000, p.Y + side * offset, 0, PitchSurface.Dry, false, restart, random);
            Assert.That(random.State, Is.EqualTo(draws.State));
            return (shot, ball);
        }

        [TestCase(1, 11)]
        [TestCase(-1, 11)]
        [TestCase(1, 14)]
        [TestCase(-1, 14)]
        public void PenaltyPracticeAllowsABendWhereThereIsPostClearance(int direction, int penalties)
        {
            var p = Player(direction, penalties);
            Assert.That(Strike(p, 1200).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(p, -2200).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 2900).Kind, Is.EqualTo(ShotKind.Placed));
            var (kind, ball) = Strike(p, 2200);
            Assert.That(kind, Is.EqualTo(ShotKind.Curled));
            int bend = p.Profile.StrongFoot == Foot.Left ? 1 : -1;
            Assert.That(Math.Sign(ball.Spin), Is.EqualTo(bend));
            var result = BallExit.None;
            for (int i = 0; i < 25 && result == BallExit.None; i++)
                result = BallPhysics.Step(ball, PitchSurface.Dry);
            Assert.That(result, Is.EqualTo(direction > 0 ? BallExit.RightGoal : BallExit.LeftGoal));
            Assert.That(Math.Abs(ball.Y - p.Y - 2200 * bend * direction), Is.LessThanOrEqualTo(BallPhysics.Radius));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void OnlyAPreparedPenaltyGainsThisOption(int direction)
        {
            Assert.That(Strike(Player(direction, 10), 2200).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(Player(direction), 2200, Restart.None).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(Player(direction), 2200, Restart.DirectFreeKick).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(Player(direction, 20, 2), 2200).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(Player(direction, 20, 11), 2900).Kind, Is.EqualTo(ShotKind.Curled));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void PreparationRequiresAnApproachAlongTheShot(int direction)
        {
            var p = Player(direction);
            p.VX = -80 * direction;
            Assert.That(Strike(p, 2200).Kind, Is.EqualTo(ShotKind.Placed));
            p.VX = 90 * direction;
            p.VY = 110;
            Assert.That(Strike(p, 2200).Kind, Is.EqualTo(ShotKind.Placed));
            p.VY = 0;
            p.FacingX = 0;
            p.FacingY = 1000;
            Assert.That(Strike(p, 2200).Kind, Is.EqualTo(ShotKind.Placed));
            p.FacingX = 1000 * direction;
            p.FacingY = 0;
            Assert.That(Strike(p, 2200).Kind, Is.EqualTo(ShotKind.Curled));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void BetterFootControlAllowsALessAngledBendAndANarrowerMargin(int direction)
        {
            var p = Player(direction);
            Assert.That(Strike(p, 1900).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 2650).Kind, Is.EqualTo(ShotKind.Placed));
            p.Boost(Technique, 2);
            Assert.That(Strike(p, 1900).Kind, Is.EqualTo(ShotKind.Curled));
            Assert.That(Strike(p, 2650).Kind, Is.EqualTo(ShotKind.Curled));
        }
    }
}
