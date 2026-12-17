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

        private static (int x, int y, int z) Prepared(MatchPlayer p, ulong seed, int age, MatchAction previous,
            int lateral = 0, int pressure = 0, int distance = 22000, int offset = 0, int speed = 0,
            int height = 110, bool own = true, Restart restart = Restart.None)
        {
            var b = new MatchBall
            {
                X = p.X + offset * p.Direction, Y = p.Y, Z = height, Age = age, Action = previous,
                LastTouch = own ? p.Index : p.Index - 1, VX = p.VX + speed * p.Direction
            };
            var rng = new SimulationRandom(seed);
            var check = new SimulationRandom(seed);
            for (int i = 0; i < 3; i++) check.NextInt(-1000, 1001);
            Kicking.Kick(b, p, MatchAction.Shoot, b.X + distance * p.Direction, b.Y + lateral,
                pressure, PitchSurface.Dry, false, restart, rng);
            Assert.That(rng.State, Is.EqualTo(check.State));
            return (b.VX, b.VY, b.VZ);
        }

        [TestCase(1, 15000, 0)]
        [TestCase(-1, 15000, 0)]
        [TestCase(1, 15000, 3300)]
        [TestCase(-1, 15000, -3300)]
        [TestCase(1, 22000, 0)]
        [TestCase(-1, 22000, 0)]
        [TestCase(1, 22000, 3300)]
        [TestCase(-1, 22000, -3300)]
        public void SettingUpTheStrikeAlsoControlsBallSpeed(int direction, int distance, int lateral)
        {
            var p = Striker(direction, 12, 12);
            int intended = lateral == 0 ? 1390 : 1280;
            int Sum(int age)
            {
                int error = 0;
                for (ulong seed = 1; seed <= 128; seed++)
                {
                    var b = Prepared(p, seed, age, MatchAction.Dribble, lateral, distance: distance);
                    error += Math.Abs(MatchMath.Length(b.x, b.y) - intended);
                }
                return error;
            }
            int instant = Sum(0), shortTouch = Sum(2), settled = Sum(5);
            TestContext.Progress.WriteLine($"Schärfe {direction}/{distance}/{lateral} · {instant}, {shortTouch}, {settled}");
            Assert.That(settled, Is.InRange(1, shortTouch - 1));
            // Die Verbesserung muss über der Rundung von 1 mm je Versuch liegen.
            Assert.That(shortTouch, Is.LessThan(instant - 128));
            Assert.That(Sum(10), Is.EqualTo(settled));
        }

        [TestCase(1, 0)]
        [TestCase(-1, 0)]
        [TestCase(1, 3300)]
        [TestCase(-1, -3300)]
        public void ControlOfAShotFromFifteenMetresStillRequiresACleanSetup(int dir, int lateral)
        {
            var p = Striker(dir, 12, 12);
            for (ulong i = 1; i <= 32; i++)
            {
                (int, int, int)[] OtherContacts(int age) => new[]
                {
                    Prepared(p, i, age, MatchAction.Dribble, lateral, distance: 15000, pressure: 100),
                    Prepared(p, i, age, MatchAction.Hold, lateral, distance: 15000, speed: 320),
                    Prepared(p, i, age, MatchAction.Hold, lateral, distance: 15000, own: false),
                    Prepared(p, i, age, MatchAction.Hold, lateral, distance: 15000, offset: 1250),
                    Prepared(p, i, age, MatchAction.Hold, lateral, distance: 15000, height: 451),
                    Prepared(p, i, age, MatchAction.Hold, lateral, distance: 13000)
                };
                Assert.That(OtherContacts(0), Is.EqualTo(OtherContacts(5)));
            }
        }

        [TestCase(1, MatchAction.Hold, 0)]
        [TestCase(-1, MatchAction.Dribble, 0)]
        [TestCase(1, MatchAction.Dribble, 3300)]
        [TestCase(-1, MatchAction.Hold, -3300)]
        public void AControlledTouchReducesLongShotScatterInBothAxes(int dir, MatchAction action, int lateral)
        {
            var p = Striker(dir, 12, 12);
            p.VX = dir * 145;
            (long side, long height) Error(int age)
            {
                long side = 0, height = 0;
                var clean = Prepared(p, 660802, age, action, lateral);
                for (ulong seed = 1; seed <= 128; seed++)
                {
                    var b = Prepared(p, seed, age, action, lateral);
                    side += Math.Abs(b.y * 10000L / b.x - clean.y * 10000L / clean.x);
                    height += Math.Abs(b.z - clean.z);
                }
                return (side, height);
            }
            var direct = Error(0);
            var shortTouch = Error(2);
            var settled = Error(5);
            TestContext.Progress.WriteLine($"22 m · {dir}/{action}/{lateral} · Winkel und Höhe {direct}, {shortTouch}, {settled}");
            Assert.That(settled.side, Is.InRange(1L, shortTouch.side - 1));
            Assert.That(shortTouch.side, Is.LessThan(direct.side));
            Assert.That(settled.height, Is.InRange(1L, shortTouch.height - 1));
            Assert.That(shortTouch.height, Is.LessThan(direct.height));
            Assert.That(Error(10), Is.EqualTo(settled));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void PreparationRequiresAnOwnControlledBallAndTimeForADistanceShot(int dir)
        {
            var p = Striker(dir, 12, 12);
            for (ulong i = 1; i <= 16; i++)
            {
                (int, int, int)[] OtherContacts(int age) => new[]
                {
                    Prepared(p, i, age, MatchAction.Foot),
                    Prepared(p, i, age, MatchAction.Dribble, own: false),
                    Prepared(p, i, age, MatchAction.Dribble, pressure: 100),
                    Prepared(p, i, age, MatchAction.Dribble, speed: 350),
                    Prepared(p, i, age, MatchAction.Dribble, offset: 1250),
                    Prepared(p, i, age, MatchAction.Hold, height: 700),
                    Prepared(p, i, age, MatchAction.Hold, height: 1700),
                    Prepared(p, i, age, MatchAction.Hold, distance: 12000),
                    Prepared(p, i, age, MatchAction.Hold, restart: Restart.DirectFreeKick)
                };
                Assert.That(OtherContacts(0), Is.EqualTo(OtherContacts(5)));
            }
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
