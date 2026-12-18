using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class CornerImpulseTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        [TestCase(5001, 27800)]
        [TestCase(-5001, -27800)]
        [TestCase(10300, -40200)]
        [TestCase(-10300, 40200)]
        public void CornerElevationRotatesTheImpulseWithoutChangingItsMagnitude(int dx, int dy)
        {
            var actor = new MatchPlayer(dx > 0 ? 20 : 9,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
                { X = dx > 0 ? 0 : 105000, Y = dy > 0 ? 0 : 68000, Fatigue = 0 };
            foreach (var skill in new[] { PlayerAttribute.Corners, PlayerAttribute.Technique })
                actor.Boost(skill, 10 - actor.Skill(skill));
            int distance = MatchMath.Length(dx, dy);
            actor.FacingX = dx * 1000 / distance;
            actor.FacingY = dy * 1000 / distance;
            // Bei Streuung 88 Promille runden die Richtungs- und Kraftfehler
            // auf null. Nur der Höhenwinkel streut in diesen drei Versuchen.
            (int Flat, int Lift, int Speed) Strike(ulong seed)
            {
                var ball = new MatchBall { X = actor.X, Y = actor.Y, Z = 110 };
                var rng = new SimulationRandom(seed);
                var check = new SimulationRandom(seed);
                Assert.That(check.NextInt(-1000, 1001), Is.InRange(-10, 10));
                Assert.That(check.NextInt(-1000, 1001), Is.InRange(-10, 10));
                int elevation = check.NextInt(-1000, 1001);
                Kicking.Kick(ball, actor, MatchAction.Cross, ball.X + dx, ball.Y + dy, 0,
                    PitchSurface.Dry, false, Restart.Corner, rng);
                Assert.That(rng.State, Is.EqualTo(check.State));
                int flat = MatchMath.Length(ball.VX, ball.VY);
                int speed = MatchMath.Length(flat, ball.VZ);
                TestContext.Progress.WriteLine($"Weg {distance} mm, Ziehung {elevation}, waagrecht {flat}, senkrecht {ball.VZ}, Betrag {speed}");
                return (flat, ball.VZ, speed);
            }
            var low = Strike(139037);
            var aim = Strike(660802);
            var high = Strike(32076);
            Assert.That(low.Lift, Is.LessThan(aim.Lift));
            Assert.That(high.Lift, Is.GreaterThan(aim.Lift));
            // Je eine Rundung pro Achse und für die ganzzahlige Länge.
            Assert.That(low.Speed, Is.EqualTo(aim.Speed).Within(3));
            Assert.That(high.Speed, Is.EqualTo(aim.Speed).Within(3));
            Assert.That(low.Flat, Is.GreaterThan(aim.Flat));
            Assert.That(high.Flat, Is.LessThan(aim.Flat));
        }
    }
}
