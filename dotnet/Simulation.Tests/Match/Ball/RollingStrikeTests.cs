using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class RollingStrikeTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private (long side, long height) Deviation(int direction, int distance, int along, int across,
            int pressure = 0, int reach = 400, int height = 110, bool own = true, int touch = 14,
            int strength = 8, ShotKind expected = ShotKind.Placed)
        {
            var p = new MatchPlayer(direction > 0 ? 9 : 20,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
            {
                X = 52500, Y = 34000, FacingX = direction * 1000, FacingY = 0, VX = direction * 140
            };
            p.Boost(Finishing, 12 - p.Skill(Finishing));
            p.Boost(Technique, 15 - p.Skill(Technique));
            p.Boost(FirstTouch, touch - p.Skill(FirstTouch));
            p.Boost(Strength, strength - p.Skill(Strength));
            long sideways = 0, vertical = 0;
            int reference = 0;
            for (ulong seed = 0; seed <= 128; seed++)
            {
                var b = new MatchBall
                {
                    X = p.X + direction * reach, Y = p.Y, Z = height,
                    LastTouch = own ? p.Index : p.Index - 1, VX = direction * along, VY = across,
                    Age = 5, Action = MatchAction.Dribble
                };
                var rng = new SimulationRandom(seed == 0 ? 660802UL : seed);
                var check = new SimulationRandom(rng.State);
                for (int i = 0; i < 3; i++) check.NextInt(-1000, 1001);
                var shot = Kicking.Kick(b, p, MatchAction.Shoot, b.X + distance * direction, b.Y,
                    pressure, PitchSurface.Dry, false, Restart.None, rng);
                Assert.That(shot, Is.EqualTo(expected));
                Assert.That(rng.State, Is.EqualTo(check.State));
                if (seed == 0) reference = b.VZ;
                else
                {
                    sideways += Math.Abs(b.VY);
                    vertical += Math.Abs(b.VZ - reference);
                }
            }
            return (sideways, vertical);
        }

        [TestCase(1, 10500, 8, ShotKind.Placed)]
        [TestCase(-1, 10500, 8, ShotKind.Placed)]
        [TestCase(1, 15800, 8, ShotKind.Placed)]
        [TestCase(-1, 15800, 8, ShotKind.Placed)]
        [TestCase(1, 15800, 16, ShotKind.Power)]
        [TestCase(-1, 15800, 16, ShotKind.Power)]
        public void RollingWithTheStrideAllowsAFirmerContactThanRollingAcross(int dir, int distance, int strength, ShotKind kind)
        {
            var forward = Deviation(dir, distance, 140, 0, strength: strength, expected: kind);
            var diagonal = Deviation(dir, distance, 140, 70, strength: strength, expected: kind);
            var crossing = Deviation(dir, distance, 140, 140, strength: strength, expected: kind);
            TestContext.Progress.WriteLine($"Rollrichtung {dir}/{distance}/{kind} · gerade {forward}, schräg {diagonal}, quer {crossing}");
            Assert.That(forward.side, Is.InRange(1, diagonal.side - 1));
            Assert.That(diagonal.side, Is.LessThan(crossing.side));
            Assert.That(forward.height, Is.InRange(1, diagonal.height - 1));
            Assert.That(diagonal.height, Is.LessThan(crossing.height));
            Assert.That(Deviation(dir, distance, 140, -70, strength: strength, expected: kind), Is.EqualTo(diagonal));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void FirstTouchHelpsGuideAnInsideFinishWhenTheBallMovesWithTheStriker(int dir)
        {
            var controlled = Deviation(dir, 10500, 140, 0, touch: 17);
            var difficult = Deviation(dir, 10500, 140, 0, touch: 7);
            Assert.That(controlled.side, Is.LessThan(difficult.side));
            Assert.That(controlled.height, Is.LessThan(difficult.height));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void NoRollingAdvantageForAStretchBounceForeignBallOrFullPressure(int dir)
        {
            (long, long)[] Compare(int across) => new[]
            {
                Deviation(dir, 10500, 140, across, reach: 1250),
                Deviation(dir, 10500, 140, across, own: false),
                Deviation(dir, 10500, 140, across, height: 600),
                Deviation(dir, 10500, 140, across, pressure: 100, expected: ShotKind.Power),
                Deviation(dir, 10500, -140, across),
                Deviation(dir, 10500, 500, across)
            };
            Assert.That(Compare(0), Is.EqualTo(Compare(140)));
        }
    }
}
