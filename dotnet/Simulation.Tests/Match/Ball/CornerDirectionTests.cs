using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class CornerDirectionTests
    {
        [TestCase(10300, 40200)]
        [TestCase(-10300, -40200)]
        public void CornerDirectionPreservesPowerWhileTheForceErrorChangesIt(int dx, int dy)
        {
            var rules = new PlayerRules(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));
            var actor = new MatchPlayer(dx > 0 ? 20 : 9,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
                { X = dx > 0 ? 0 : 105000, Y = dy > 0 ? 0 : 68000, Fatigue = 0 };
            foreach (var skill in new[] { PlayerAttribute.Corners, PlayerAttribute.Technique })
                actor.Boost(skill, 5 - actor.Skill(skill));
            int distance = MatchMath.Length(dx, dy);
            actor.FacingX = dx * 1000 / distance;
            actor.FacingY = dy * 1000 / distance;
            (int Speed, int Cross) Strike(ulong seed)
            {
                var ball = new MatchBall { X = actor.X, Y = actor.Y, Z = 110 };
                Kicking.Kick(ball, actor, MatchAction.Cross, ball.X + dx, ball.Y + dy, 0,
                    PitchSurface.Dry, false, Restart.Corner, new SimulationRandom(seed));
                int speed = MatchMath.Length(MatchMath.Length(ball.VX, ball.VY), ball.VZ);
                return (speed, (dx * ball.VY - dy * ball.VX) / distance);
            }
            // Bei 128 Promille Streuung bleibt jeder Betrag unter acht wirkungslos.
            var aim = Strike(660802);   // 6, -3, 5
            var left = Strike(145697);  // -982, -2, 4
            var right = Strike(188373); // 938, 2, -1
            Assert.That(left.Cross, Is.Negative);
            Assert.That(right.Cross, Is.Positive);
            Assert.That(left.Speed, Is.EqualTo(aim.Speed).Within(3));
            Assert.That(right.Speed, Is.EqualTo(aim.Speed).Within(3));
            Assert.That(Strike(63998).Speed, Is.LessThan(aim.Speed));     // 8, -932, -4
            Assert.That(Strike(78099).Speed, Is.GreaterThan(aim.Speed));  // 4, 991, 1
        }
    }
}
