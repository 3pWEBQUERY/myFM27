using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class DistanceStrikeTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private MatchPlayer Striker(int direction, int finish, int distance)
        {
            var p = new MatchPlayer(direction > 0 ? 9 : 20,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
            {
                X = 52500, Y = 34000, FacingX = 1000 * direction, FacingY = 0, Fatigue = 0
            };
            p.Boost(Technique, 20 - p.Skill(Technique));
            p.Boost(Finishing, finish - p.Skill(Finishing));
            p.Boost(LongShots, distance - p.Skill(LongShots));
            return p;
        }

        private static MatchBall Strike(MatchPlayer p, int distance, int lateral, ulong seed)
        {
            var b = new MatchBall { X = p.X, Y = p.Y, Z = 110 };
            var rng = new SimulationRandom(seed);
            var check = new SimulationRandom(seed);
            for (int i = 0; i < 3; i++) check.NextInt(-1000, 1001);
            var kind = Kicking.Kick(b, p, MatchAction.Shoot, b.X + distance * p.Direction,
                b.Y + lateral, 0, PitchSurface.Dry, false, Restart.None, rng);
            Assert.That(kind, Is.EqualTo(lateral == 0 ? ShotKind.Power : ShotKind.Curled));
            Assert.That(rng.State, Is.EqualTo(check.State));
            return b;
        }

        [TestCase(1, 20, 4)]
        [TestCase(-1, 20, 4)]
        [TestCase(1, 4, 20)]
        [TestCase(-1, 4, 20)]
        [TestCase(1, 12, 12)]
        [TestCase(-1, 12, 12)]
        public void OneMillimetrePastEighteenMetresCannotChangeTheContact(int direction, int finish, int distance)
        {
            var p = Striker(direction, finish, distance);
            int max = 0;
            for (ulong seed = 1; seed <= 64; seed++)
            {
                var a = Strike(p, 18000, 0, seed);
                var b = Strike(p, 18001, 0, seed);
                max = Math.Max(max, Math.Max(Math.Abs(a.VX - b.VX), Math.Abs(a.VY - b.VY)));
            }
            TestContext.Progress.WriteLine($"18 m / 18,001 m · {direction}, {finish}/{distance} · grösste Änderung {max} mm/Schritt");
            Assert.That(max, Is.LessThanOrEqualTo(6));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void BothSkillsContributeAroundTheEdgeAndOnlyOneAtEachEnd(int direction)
        {
            var regular = Striker(direction, 10, 10);
            var finisher = Striker(direction, 15, 10);
            var specialist = Striker(direction, 10, 15);
            long Error(MatchPlayer p, int distance)
            {
                long sum = 0;
                for (ulong seed = 1; seed <= 64; seed++)
                {
                    var b = Strike(p, distance, 0, seed);
                    sum += Math.Abs(b.VY * 10000L / b.VX);
                }
                return sum;
            }
            Assert.That(Error(finisher, 16000), Is.LessThan(Error(regular, 16000)));
            Assert.That(Error(specialist, 16000), Is.EqualTo(Error(regular, 16000)));
            Assert.That(Error(finisher, 18000), Is.LessThan(Error(regular, 18000)));
            Assert.That(Error(specialist, 18000), Is.EqualTo(Error(finisher, 18000)));
            Assert.That(Error(finisher, 20000), Is.EqualTo(Error(regular, 20000)));
            Assert.That(Error(specialist, 20000), Is.LessThan(Error(regular, 20000)));
        }

        [TestCase(1, 16000, 3200)]
        [TestCase(-1, 16000, 3200)]
        [TestCase(1, 20000, -6000)]
        [TestCase(-1, 20000, -6000)]
        [TestCase(1, 24000, 4000)]
        [TestCase(-1, 24000, 4000)]
        [TestCase(1, 27000, -7000)]
        [TestCase(-1, 27000, -7000)]
        public void ControlledCurlReachesTheChosenPointInFreeFlight(int direction, int distance, int lateral)
        {
            var p = Striker(direction, 20, 20);
            p.X = direction > 0 ? 105000 - distance : distance;
            p.Y -= lateral;
            // Die drei Ziehungen 6, -3 und 5 ergeben jeweils null Streuung.
            var b = Strike(p, distance, lateral, 660802);
            Assert.That(Math.Sign(b.Spin), Is.EqualTo(Math.Sign(lateral) * direction));
            BallExit exit = BallExit.None;
            for (int tick = 0; tick < 80 && exit == BallExit.None; tick++)
            {
                exit = BallPhysics.Step(b, PitchSurface.Dry);
                if (b.Z <= 110) break;
            }
            int error = MatchMath.Length(b.Y - 34000, b.Z - 1180);
            TestContext.Progress.WriteLine($"Schlenzer {direction} · {distance}/{lateral} mm · Y {b.Y}, Z {b.Z}, Fehler {error} mm");
            Assert.That(exit, Is.EqualTo(direction > 0 ? BallExit.RightGoal : BallExit.LeftGoal));
            Assert.That(error, Is.LessThanOrEqualTo(110));
        }
    }
}
