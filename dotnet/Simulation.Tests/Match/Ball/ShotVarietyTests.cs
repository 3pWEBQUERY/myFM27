using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ShotVarietyTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private MatchPlayer Striker(int direction = 1)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 140, 26, rules);
            var p = new MatchPlayer(direction > 0 ? 9 : 20, profile)
                { X = direction > 0 ? 94000 : 11000, Y = 34000, Fatigue = 0 };
            Set(p, PlayerAttribute.Technique, 16);
            Set(p, PlayerAttribute.Strength, 15);
            Set(p, PlayerAttribute.Composure, 14);
            Set(p, PlayerAttribute.Finishing, 13);
            return p;
        }

        private static void Set(MatchPlayer p, PlayerAttribute skill, int value) =>
            p.Boost(skill, value - p.Skill(skill));

        private static (ShotKind Kind, MatchBall Ball) Strike(MatchPlayer p, int side,
            Restart restart = Restart.None, ulong seed = 137, int height = 110, int pressure = 0)
        {
            var ball = new MatchBall { X = p.X, Y = p.Y, Z = height };
            var kind = Kicking.Kick(ball, p, MatchAction.Shoot, p.X + p.Direction * 11000,
                p.Y + side, pressure, PitchSurface.Dry, false, restart, new SimulationRandom(seed));
            return (kind, ball);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void RunUpBehindTheBallEnablesPowerInTheArea(int direction)
        {
            var p = Striker(direction);
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Placed));
            p.VX = 210 * direction;
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(p, 0, height: 1600).Kind, Is.EqualTo(ShotKind.Header));
            p.VX *= -1;
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1, Restart.None)]
        [TestCase(-1, Restart.None)]
        [TestCase(1, Restart.Penalty)]
        [TestCase(-1, Restart.Penalty)]
        public void InsideCurlNeedsTechniqueAndTheStrongFootOnTheRightSide(int direction, Restart restart)
        {
            var p = Striker(direction);
            int side = direction * (p.Profile.StrongFoot == Foot.Left ? 2600 : -2600);
            var bent = Strike(p, side, restart);
            Assert.That(bent.Kind, Is.EqualTo(ShotKind.Curled));
            Assert.That(Math.Sign(bent.Ball.Spin), Is.EqualTo(Math.Sign(side) * direction));
            int vx = bent.Ball.VX, vy = bent.Ball.VY;
            BallPhysics.Step(bent.Ball, PitchSurface.Dry);
            Assert.That(Math.Sign(vx * bent.Ball.VY - vy * bent.Ball.VX), Is.EqualTo(Math.Sign(side) * direction));
            Assert.That(Strike(p, -side, restart).Kind, Is.EqualTo(ShotKind.Placed));
            Set(p, PlayerAttribute.Technique, 5);
            var simple = Strike(p, side, restart);
            Assert.That(simple.Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(simple.Ball.Spin, Is.Zero);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ATechnicalPlayerCanBendAFinishPastTheKeeperAtASlightAngle(int direction)
        {
            var p = Striker(direction);
            int angle = direction * (p.Profile.StrongFoot == Foot.Left ? 1500 : -1500);
            Assert.That(Strike(p, angle).Kind, Is.EqualTo(ShotKind.Curled));
            Assert.That(Strike(p, angle, Restart.Penalty).Kind, Is.EqualTo(ShotKind.Power));
            Set(p, PlayerAttribute.Technique, 9);
            Assert.That(Strike(p, angle).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [Test]
        public void ForwardCanStrikeThroughTheBallWhenApproachingAtAnAngle()
        {
            var p = Striker();
            p.VX = 205;
            p.FacingX = 900;
            p.FacingY = 436;
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void AStrikerUnderPressureCanUseTheInstepWithAShortApproach(int direction)
        {
            var p = Striker(direction);
            p.VX = 90 * direction;
            Assert.That(Strike(p, 0, pressure: 40).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 0, pressure: 90).Kind, Is.EqualTo(ShotKind.Power));
            Set(p, PlayerAttribute.Finishing, 19);
            Assert.That(Strike(p, 0, pressure: 90).Kind, Is.EqualTo(ShotKind.Placed));
            p.VX = 0;
            Assert.That(Strike(p, 0, pressure: 100).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ARunningStrikerCanCurlWithATrainedSecondFoot(int direction)
        {
            var random = new SimulationRandom(182);
            var profiles = Enumerable.Range(0, 80).Select(_ =>
                PlayerProfile.Generate(random, Position.Striker, 145, 25, rules)).ToArray();
            foreach (bool proficient in new[] { true, false })
            {
                var profile = profiles.First(a => proficient ? a.WeakFootSkill >= 16 : a.WeakFootSkill <= 6);
                var p = new MatchPlayer(direction > 0 ? 9 : 20, profile)
                {
                    X = direction > 0 ? 94000 : 11000, Y = 34000, VX = 95 * direction
                };
                Set(p, PlayerAttribute.Technique, 16);
                Set(p, PlayerAttribute.Strength, 12);
                Set(p, PlayerAttribute.Finishing, 16);
                int weakSide = direction * (profile.StrongFoot == Foot.Left ? -2800 : 2800);
                var finish = Strike(p, weakSide);
                Assert.That(finish.Kind == ShotKind.Curled, Is.EqualTo(proficient));
                if (proficient)
                    Assert.That(Math.Sign(finish.Ball.Spin), Is.EqualTo(Math.Sign(weakSide) * direction));
                p.VX = 0;
                Assert.That(Strike(p, weakSide).Kind, Is.EqualTo(ShotKind.Placed));
                Assert.That(Strike(p, weakSide, Restart.Penalty).Kind, Is.EqualTo(ShotKind.Placed));
            }
        }

        [Test]
        public void PowerUnderTimePressureStillRequiresAFacingRun()
        {
            var p = Striker();
            p.VX = 170;
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 0, pressure: 65).Kind, Is.EqualTo(ShotKind.Power));
            p.FacingX = 0;
            p.FacingY = 1000;
            Assert.That(Strike(p, 0, pressure: 65).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [Test]
        public void APlacementSpecialistCanGuideTheBallWithoutSlowingToAStop()
        {
            var p = Striker();
            p.VX = 210;
            Set(p, PlayerAttribute.Finishing, 19);
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Placed));
            Set(p, PlayerAttribute.Finishing, 11);
            Assert.That(Strike(p, 0).Kind, Is.EqualTo(ShotKind.Power));
        }

        [Test]
        public void ComposureFavoursPlacementWhileStrengthFavoursPower()
        {
            var p = Striker();
            Assert.That(Strike(p, 1600, Restart.Penalty).Kind, Is.EqualTo(ShotKind.Power));
            Set(p, PlayerAttribute.Composure, 20);
            Assert.That(Strike(p, 1600, Restart.Penalty).Kind, Is.EqualTo(ShotKind.Placed));
            Set(p, PlayerAttribute.Composure, 14);
            Set(p, PlayerAttribute.Strength, 8);
            Assert.That(Strike(p, 1600, Restart.Penalty).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [Test]
        public void CentralPenaltyUsesTheInstepWithAHigherAverageSpeedThanPlacement()
        {
            var p = Striker();
            int far = p.Profile.StrongFoot == Foot.Left ? -2600 : 2600;
            long nearSpeed = 0, farSpeed = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                var a = Strike(p, 1100, Restart.Penalty, seed);
                var b = Strike(p, far, Restart.Penalty, seed);
                Assert.That(a.Kind, Is.EqualTo(ShotKind.Power));
                Assert.That(b.Kind, Is.EqualTo(ShotKind.Placed));
                nearSpeed += MatchMath.Length(a.Ball.VX, a.Ball.VY);
                farSpeed += MatchMath.Length(b.Ball.VX, b.Ball.VY);
            }
            Assert.That(nearSpeed, Is.GreaterThan(farSpeed));
        }

        [Test]
        public void ConcentrationHelpsToKeepThePenaltyOnItsIntendedLine()
        {
            var p = Striker();
            long Error(int skill, Restart restart)
            {
                Set(p, PlayerAttribute.Concentration, skill);
                long error = 0;
                for (ulong seed = 0; seed < 100; seed++)
                {
                    var b = Strike(p, 0, restart, seed).Ball;
                    error += Math.Abs(11000L * b.VY / b.VX);
                }
                return error;
            }
            Assert.That(Error(15, Restart.Penalty), Is.LessThan(Error(10, Restart.Penalty)));
            Assert.That(Error(15, Restart.None), Is.EqualTo(Error(10, Restart.None)));
        }

        [Test]
        public void ShootoutsUseTheSameRangeOfGroundShots()
        {
            var factory = MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
            var kicks = Enumerable.Range(0, 16).SelectMany(seed =>
            {
                var match = factory.Create((ulong)seed, 1 + seed % 12, 1 + (seed + 1) % 12, knockout: true);
                match.BeginShootout();
                return match.Run().Events.Where(e => e.Kind == EventKind.Shootout).Select(e => e.Shot);
            });
            Assert.That(kicks.Distinct(), Is.EquivalentTo(new[] { ShotKind.Placed, ShotKind.Power, ShotKind.Curled }));
        }
    }
}
