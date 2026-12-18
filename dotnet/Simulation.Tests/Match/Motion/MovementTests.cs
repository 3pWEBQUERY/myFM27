using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        private readonly PlayerRules rules = new PlayerRules(File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private MatchPlayer Player(int index = 5, Position position = Position.CentralMidfield)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(147), position, 85, 23, rules);
            return new MatchPlayer(index, profile)
            {
                X = 20000,
                Y = 34000,
                TargetX = 100000,
                TargetY = 34000,
                Speed = 500,
                FacingX = 1000,
                FacingY = 0,
                Sprint = 1000,
                Fatigue = 0,
                Reaction = 5
            };
        }

        private MatchPlayer Keeper()
        {
            var p = Player(0, Position.Goalkeeper);
            p.X = 1200;
            return p;
        }

        private static void Run(MatchPlayer player, int ticks)
        {
            for (int i = 0; i < ticks; i++) Motion.Step(player);
        }

        [Test]
        public void AccelerationBrakingAndStoppingRespectMomentum()
        {
            var p = Player();
            Motion.Step(p);
            Assert.That(p.VX, Is.InRange(1, 32));
            Run(p, 40);
            int maxSpeed = p.VX;
            Assert.That(maxSpeed, Is.InRange(250, 490));
            Assert.That(p.Distance, Is.EqualTo(p.X - 20000));
            p.TargetX = 5000;
            Motion.Step(p);
            Assert.That(p.VX, Is.InRange(1, maxSpeed - 1));
            Run(p, 150);
            Assert.That(p.X, Is.EqualTo(5000));
            Assert.That(p.VX, Is.Zero);
            long length = p.Distance;
            Run(p, 10);
            Assert.That(p.Distance, Is.EqualTo(length));
        }

        [Test]
        public void PitchLimitsAndMeasuredPathAlsoApplyDiagonally()
        {
            var p = Player();
            p.TargetX = 110000;
            p.TargetY = 70000;
            long measured = 0;
            for (int i = 0; i < 800; i++)
            {
                int x = p.X, y = p.Y;
                Motion.Step(p);
                int dx = p.X - x, dy = p.Y - y;
                measured += (long)Math.Sqrt(dx * dx + dy * dy);
                Assert.That(dx * dx + dy * dy, Is.LessThanOrEqualTo(500 * 500));
            }
            Assert.That((p.X, p.Y), Is.EqualTo((105000, 68000)));
            Assert.That(p.Distance, Is.EqualTo(measured));
        }

        [Test]
        public void SprintNeedsMoreRoomToTurnThanWalking()
        {
            var fast = Player();
            var slow = Player();
            fast.VX = 370;
            slow.VX = 70;
            fast.TargetX = slow.TargetX = fast.X;
            fast.TargetY = slow.TargetY = 64000;
            Run(fast, 8);
            Run(slow, 8);
            Assert.That(fast.X, Is.GreaterThan(slow.X));
            Assert.That(fast.FacingY, Is.LessThan(slow.FacingY));
        }

        [Test]
        public void TurningFromBackToGoalTakesSeveralSteps()
        {
            var p = Player();
            p.Speed = 0;
            p.FacingX = -1000;
            Assert.That(Motion.OpenForShot(p), Is.False);
            Motion.Step(p);
            Assert.That(Motion.OpenForShot(p), Is.False);
            Run(p, 32);
            Assert.That(Motion.OpenForShot(p), Is.True);
            Assert.That(p.Distance, Is.Zero);
            Assert.That(p.FacingX, Is.EqualTo(1000));
            var away = Player(15);
            away.FacingX = -1000;
            Assert.That(Motion.OpenForShot(away), Is.True);
        }

        [Test]
        public void SprintRecoveryDoesNotEraseLongTermFatigue()
        {
            var p = Player();
            Run(p, 90);
            Assert.That(p.Sprint, Is.LessThan(1000));
            p.Speed = 0;
            Run(p, 500);
            Assert.That(p.Sprint, Is.EqualTo(1000));
            var fresh = Player();
            var tired = Player();
            tired.Fatigue = 90;
            Run(fresh, 40);
            Run(tired, 40);
            Assert.That(tired.Distance, Is.LessThan(fresh.Distance));
            int fatigue = FatigueAfterMatch(p);
            Assert.That(fatigue, Is.InRange(20, 95));
            p.Speed = 0;
            Run(p, 100);
            Assert.That(p.Fatigue, Is.GreaterThanOrEqualTo(fatigue));
        }

        private static int FatigueAfterMatch(MatchPlayer p)
        {
            p.Speed = 105;
            for (int i = 0; i < 90 * 60 * 20; i++)
            {
                if (p.X > 100000) p.TargetX = 0;
                if (p.X < 5000) p.TargetX = 105000;
                Motion.Step(p);
            }
            Assert.That(p.Distance, Is.InRange(10500000L, 11600000L));
            return p.Fatigue;
        }

        [Test]
        public void AShoulderContactStopsBodiesPassingThroughEachOther()
        {
            var a = Player();
            var b = Player(17);
            a.VX = 380;
            b.VX = -380;
            b.X = a.X - 80;
            Motion.Separate(a, b);
            Assert.That(b.X - a.X, Is.GreaterThanOrEqualTo(600));
            Assert.That(a.VX, Is.LessThanOrEqualTo(b.VX + 1));
            a.X = b.X = 0;
            a.Y = b.Y = 0;
            a.VX = b.VX = 0;
            Motion.Separate(a, b);
            Assert.That((a.X, a.Y), Is.Not.EqualTo((b.X, b.Y)));
            Assert.That(Math.Min(a.X, b.X), Is.GreaterThanOrEqualTo(0));
            Assert.That(Math.Min(a.Y, b.Y), Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void MinimalDiagonalOverlapDoesNotAmplifyAContact()
        {
            var a = Player();
            var b = Player(17);
            b.X++;
            b.Y++;
            a.VX = a.VY = 120;
            Motion.Separate(a, b);
            Assert.That(MatchMath.Distance(a.X, a.Y, b), Is.InRange(600, 602));
            int speed2 = a.VX * a.VX + a.VY * a.VY + b.VX * b.VX + b.VY * b.VY;
            Assert.That(speed2, Is.LessThanOrEqualTo(2 * 120 * 120));
        }

        [Test]
        public void ASlidingTackleAtHighClosingSpeedIsMoreRecklessThanASlowReach()
        {
            int Reckless(int speed)
            {
                var carrier = Player();
                var tackler = Player(16);
                carrier.X = 52700;
                tackler.X = carrier.X + 1350;
                tackler.VX = -speed;
                tackler.FacingX = -1000;
                var rng = new SimulationRandom(132);
                int count = 0;
                for (int i = 0; i < 10000; i++)
                    if (Duels.Challenge(tackler, carrier, 85, rng) == DuelResult.Reckless) count++;
                return count;
            }
            Assert.That(Reckless(170), Is.GreaterThan(Reckless(10)));
        }

        [Test]
        public void RepeatedExertionAffectsTheFirstStepEvenBelowFullSprintSpeed()
        {
            int Acceleration(int fatigue, int sprint)
            {
                var p = Player();
                p.X = 25000;
                p.TargetX = 45000;
                p.TargetY = p.Y;
                p.Fatigue = fatigue;
                p.Sprint = sprint;
                p.Speed = 220;
                p.VX = p.VY = 0;
                p.FacingX = 1000; p.FacingY = 0;
                Motion.Step(p);
                return p.VX;
            }
            var fresh = Acceleration(5, 1000);
            Assert.That(Acceleration(55, 1000), Is.LessThan(fresh));
            Assert.That(Acceleration(55, 0), Is.Positive);
            Assert.That(Acceleration(5, 0), Is.EqualTo(fresh));
        }

        [Test]
        public void ContactFromBehindIsRiskierAndRemoteTacklesCannotWinTheBall()
        {
            var tackler = Player(16);
            var carrier = Player();
            tackler.X = 14000;
            var rng = new SimulationRandom(7);
            Assert.That(Duels.Challenge(tackler, carrier, 100, rng), Is.EqualTo(DuelResult.Miss));
            int fromFront = Fouls(tackler, carrier, false);
            int fromBehind = Fouls(tackler, carrier, true);
            Assert.That(fromBehind, Is.GreaterThan(fromFront));
        }

        private static int Fouls(MatchPlayer tackler, MatchPlayer carrier, bool behind)
        {
            tackler.X = carrier.X + (behind ? -900 : 900);
            tackler.FacingX = behind ? 1000 : -1000;
            var rng = new SimulationRandom(135);
            int fouls = 0;
            var seen = new bool[6];
            for (int i = 0; i < 2500; i++)
            {
                var outcome = Duels.Challenge(tackler, carrier, 85, rng);
                seen[(int)outcome] = true;
                if (outcome is DuelResult.Foul or DuelResult.TacticalFoul or DuelResult.Reckless) fouls++;
            }
            if (behind) Assert.That(seen, Is.All.True);
            return fouls;
        }

        [Test]
        public void HighBallsCanBeOutOfReachOrReachOnlyOnePlayer()
        {
            var a = Player();
            var b = Player(17);
            var ball = new MatchBall { X = a.X, Y = a.Y, Z = 4200, Age = 24 };
            var rng = new SimulationRandom(79);
            Assert.That(Duels.Air(a, b, ball, rng), Is.Null);
            ball.Z = 1800;
            b.X += 5000;
            Assert.That(Duels.Air(a, b, ball, rng), Is.SameAs(a));
            ball.Z = a.Profile.JumpReachCm * 10;
            ball.Age = 0;
            Assert.That(Duels.Air(a, b, ball, rng), Is.Null);
            ball.Age = 20;
            Assert.That(Duels.Air(a, b, ball, rng), Is.SameAs(a));
        }
    }
}
