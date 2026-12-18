using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ShotImpulseTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        [TestCase(1)]
        [TestCase(-1)]
        public void AWeakContactCannotReverseTheDirectionOfAnInstepDrive(int direction)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules);
            var actor = new MatchPlayer(direction > 0 ? 9 : 20, profile)
            {
                X = direction > 0 ? 82750 : 22250, Y = 34000,
                VX = direction * 100, VY = 250, FacingX = direction * 1000, FacingY = 0, Fatigue = 0
            };
            foreach (var skill in new[] { PlayerAttribute.LongShots, PlayerAttribute.Technique })
                actor.Boost(skill, 1 - actor.Skill(skill));
            var ball = new MatchBall { X = actor.X + direction * 1250, Y = actor.Y, Z = 110 };
            var kind = Kicking.Kick(ball, actor, MatchAction.Shoot, ball.X + direction * 21000, ball.Y,
                90, PitchSurface.Dry, false, Restart.None, new SimulationRandom(106));
            TestContext.Progress.WriteLine($"Schwacher Kontakt {direction} · {ball.VX}/{ball.VY}/{ball.VZ} mm/Schritt");
            Assert.That(kind, Is.EqualTo(ShotKind.Power));
            Assert.That(ball.VX * direction, Is.GreaterThanOrEqualTo(0));
            Assert.That(ball.VZ, Is.Positive);
        }

        [TestCase(ShotKind.Power, 27000, 0, 110)]
        [TestCase(ShotKind.Power, -27000, 0, 110)]
        [TestCase(ShotKind.Curled, 21000, 6000, 110)]
        [TestCase(ShotKind.Placed, 9000, 0, 110)]
        [TestCase(ShotKind.Header, 9000, -1800, 1600)]
        public void AimErrorCannotAddHorizontalSpeedAtEqualPower(ShotKind kind, int dx, int dy, int z)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules);
            var actor = new MatchPlayer(dx > 0 ? 9 : 20, profile) { X = 52500, Y = 34000, Fatigue = 0 };
            actor.Boost(PlayerAttribute.Technique, 14 - actor.Skill(PlayerAttribute.Technique));
            var random = new SimulationRandom(42);
            var draws = new SimulationRandom(random.State);
            var byPower = new Dictionary<int, (int Angle, double Speed)>();
            int pairs = 0;
            double largest = 0;
            for (int i = 0; i < 512; i++)
            {
                int angle = draws.NextInt(-1000, 1001);
                int power = draws.NextInt(-1000, 1001);
                draws.NextInt(-1000, 1001); // Vertikale Streuung
                var ball = new MatchBall { X = actor.X, Y = actor.Y, Z = z };
                var actual = Kicking.Kick(ball, actor, MatchAction.Shoot, actor.X + dx, actor.Y + dy,
                    0, PitchSurface.Dry, false, Restart.None, random);
                Assert.That(actual, Is.EqualTo(kind));
                Assert.That(random.State, Is.EqualTo(draws.State));
                double speed = Math.Sqrt((long)ball.VX * ball.VX + (long)ball.VY * ball.VY);
                if (byPower.TryGetValue(power, out var other) && angle != other.Angle)
                {
                    pairs++;
                    largest = Math.Max(largest, Math.Abs(speed - other.Speed));
                }
                else byPower[power] = (angle, speed);
            }
            TestContext.Progress.WriteLine($"{kind} ({dx}, {dy}) · {pairs} Paare · grösste Differenz {largest:F3} mm/Schritt");
            Assert.That(pairs, Is.Positive);
            // Die beiden ganzzahligen Komponenten können sich je um eine
            // Rundungseinheit unterscheiden. Der Betrag darf um höchstens
            // eine Diagonale des Millimeterrasters schwanken.
            Assert.That(largest, Is.LessThanOrEqualTo(Math.Sqrt(2)));
        }
    }
}
