using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class MovingKeeperFinishTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        // Alle Längen und Geschwindigkeiten gelten aus Sicht des Angreifers.
        private MatchPlayer Forward(int direction)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules);
            var p = new MatchPlayer(direction > 0 ? 9 : 20, profile)
            {
                FacingX = 1000 * direction, FacingY = 0, VX = 90 * direction, VY = 0, Fatigue = 0
            };
            p.Boost(Technique, 8 - p.Skill(Technique));
            p.Boost(Strength, 13 - p.Skill(Strength));
            p.Boost(Finishing, 11 - p.Skill(Finishing));
            return p;
        }

        private static ShotKind Finish(MatchPlayer p, int depth, int offset, int vx, int dx = 16000,
            int dy = 0, int seen = 3, int vy = 0)
        {
            int d = p.Direction, goal = d > 0 ? MatchMath.LengthMm : 0;
            p.X = goal - d * dx;
            p.Y = 34000 - d * dy;
            p.Vision.Ball.See(p.X, p.Y, 0, 0, 3);
            p.Vision.Contacts[11 * (1 - p.Side)].See(p.X + d * depth, p.Y + d * offset,
                d * vx, d * vy, seen);
            var ball = new MatchBall { X = p.X, Y = p.Y, Z = 110 };
            return Kicking.Kick(ball, p, MatchAction.Shoot, goal, 34000, 0, PitchSurface.Dry,
                false, Restart.None, new SimulationRandom(42));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ARetreatingKeeperHasMoreTimeToReachTheShot(int direction)
        {
            var p = Forward(direction);
            // Auf 8,5 / 9,5 / 10,5 m Tiefe bleiben 7 / 8 / 9 volle Flugschritte.
            Assert.That(Finish(p, 9500, 2200, -250), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 9500, 2200, 0), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 9500, 2200, 250), Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void OnADiagonalTheContactPointMovesEvenWithTheSameFlightTime(int direction, int flank)
        {
            var p = Forward(direction);
            // Die Linie verläuft je 2 m nach vorne um 1 m zur Seite. Bei
            // 8,2 und 8,8 m Tiefe bleiben je acht volle Flugschritte.
            Assert.That(Finish(p, 8500, flank * 6425, -75, 12000, flank * 6000), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 8500, flank * 6425, 75, 12000, flank * 6000), Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ApproachingKeeperNeedsSixStepsToDive(int direction)
        {
            var p = Forward(direction);
            Assert.That(Finish(p, 7180, 100, -100), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(p, 7179, 100, -100), Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void NoRunBehindTheGoalOrThroughTheShooterExtendsCoverage(int direction)
        {
            var p = Forward(direction);
            Assert.That(Finish(p, 9900, 2200, 250, 10000), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 9900, 0, 250, 10000), Is.EqualTo(ShotKind.Power));
            Assert.That(Finish(p, 10050, 0, -250, 10000), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 800, 0, -250), Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void MotionRequiresASharedSightingAndIncludesBothAxes(int direction)
        {
            var p = Forward(direction);
            Assert.That(Finish(p, 9500, 2200, 250, seen: 2), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 9500, 2200, 250, vy: 100), Is.EqualTo(ShotKind.Placed));
            Assert.That(Finish(p, 9500, 2600, 250, vy: -100), Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void BothFlanksGiveTheSameReachForAStraightShot(int direction)
        {
            var p = Forward(direction);
            int[] totals = new int[3];
            for (int i = 0; i < totals.Length; i++)
            {
                int vx = (i - 1) * 250;
                for (int offset = 0; offset <= 3000; offset += 50)
                {
                    var right = Finish(p, 9500, offset, vx);
                    Assert.That(Finish(p, 9500, -offset, vx), Is.EqualTo(right));
                    if (right == ShotKind.Power) totals[i]++;
                }
            }
            TestContext.Progress.WriteLine($"Vergleich {direction} · Vollspann bei 61 Querabständen je Seite, " +
                $"herauslaufend / stehend / zurückweichend · {string.Join(" / ", totals)}");
            Assert.That(totals, Is.EqualTo(new[] { 40, 44, 48 }));
        }
    }
}
