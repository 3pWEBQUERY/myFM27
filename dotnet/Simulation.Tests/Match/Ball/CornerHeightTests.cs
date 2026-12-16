using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class CornerHeightTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        [TestCase(0, 0, 5001, 27800)]
        [TestCase(0, 68000, 5001, 27800)]
        [TestCase(105000, 0, 5001, 27800)]
        [TestCase(105000, 68000, 5001, 27800)]
        [TestCase(0, 0, 10300, 40200)]
        [TestCase(0, 68000, 10300, 40200)]
        [TestCase(105000, 0, 10300, 40200)]
        [TestCase(105000, 68000, 10300, 40200)]
        public void CornerReachesHeadingHeightOnDescent(int x, int y, int depth, int width)
        {
            var actor = new MatchPlayer(x == 0 ? 20 : 9,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
                { X = x, Y = y, Fatigue = 0 };
            foreach (var skill in new[] { PlayerAttribute.Corners, PlayerAttribute.Technique })
                actor.Boost(skill, 20 - actor.Skill(skill));
            int dx = x == 0 ? depth : -depth;
            int dy = y == 0 ? width : -width;
            int distance = MatchMath.Length(dx, dy);
            actor.FacingX = dx * 1000 / distance;
            actor.FacingY = dy * 1000 / distance;
            var ball = new MatchBall { X = x, Y = y, Z = 110 };
            // Wie beim Vollspann ergeben die Ziehungen 6, -3, 5 hier keine Streuung.
            var rng = new SimulationRandom(660802);
            var check = new SimulationRandom(rng.State);
            Assert.That(check.NextInt(-1000, 1001), Is.EqualTo(6));
            Assert.That(check.NextInt(-1000, 1001), Is.EqualTo(-3));
            Assert.That(check.NextInt(-1000, 1001), Is.EqualTo(5));
            Kicking.Kick(ball, actor, MatchAction.Cross, x + dx, y + dy, 0, PitchSurface.Dry, false, Restart.Corner, rng);
            Assert.That(rng.State, Is.EqualTo(check.State));
            int speed = Math.Min(1150, 710 + distance / 100);
            Assert.That(ball.VX, Is.EqualTo(actor.FacingX * speed / 1000));
            Assert.That(ball.VY, Is.EqualTo(actor.FacingY * speed / 1000));
            int initial = ball.VZ;
            long remaining = (long)dx * dx + (long)dy * dy;
            bool bounced = false;
            for (int step = 1; step <= 90; step++)
            {
                int z = ball.Z, vz = ball.VZ;
                long travel = (long)ball.VX * dx + (long)ball.VY * dy;
                Assert.That(BallPhysics.Step(ball, PitchSurface.Dry), Is.EqualTo(BallExit.None));
                bounced |= vz < 0 && ball.VZ > 0;
                if (travel < remaining) { remaining -= travel; continue; }
                // Ebenenschnitt zwischen zwei 50-ms-Schritten. Der Ball muss die
                // Zielhöhe 1680 mm vor dem ersten Aufprall mit seinem Radius bedecken.
                int height = z + (int)((ball.Z - z) * remaining / travel);
                TestContext.Progress.WriteLine($"Ecke {x}/{y}, Weg {distance} mm, VZ {initial}, Höhe {height} mm, Boden {bounced}");
                Assert.That(height, Is.InRange(1570, 1790));
                Assert.That(bounced, Is.False);
                Assert.That(ball.Z, Is.LessThan(z));
                return;
            }
            Assert.Fail("Zielebene verfehlt.");
        }
    }
}
