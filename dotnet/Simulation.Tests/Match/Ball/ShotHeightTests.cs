using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ShotHeightTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        [TestCase(0, 1390)]
        [TestCase(-1, 1390)]
        [TestCase(20000, 0)]
        [TestCase(20000, -1)]
        public void InstepLiftRequiresPositiveDistanceAndSpeed(int distance, int speed)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BallPhysics.InstepLift(distance, speed, 1070, 266));
        }

        // Bei Startwert 660802 lauten die Ziehungen für Richtung, Schärfe und
        // Höhe 6, -3 und 5. Beim kontrollierten Kontakt runden alle auf null.
        [TestCase(1, 20000, 0)]
        [TestCase(-1, 20000, 0)]
        [TestCase(1, 24000, 180)]
        [TestCase(-1, 24000, 180)]
        [TestCase(1, 28000, -160)]
        [TestCase(-1, 28000, -160)]
        public void UncontestedInstepDriveAccountsForAirDrag(int direction, int distance, int run)
        {
            var actor = new MatchPlayer(direction > 0 ? 9 : 20,
                PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules))
            {
                X = direction > 0 ? 105000 - distance : distance, Y = 34000,
                FacingX = 1000 * direction, FacingY = 0, VX = direction * run, Fatigue = 0
            };
            foreach (var skill in new[] { PlayerAttribute.LongShots, PlayerAttribute.Technique })
                actor.Boost(skill, 20 - actor.Skill(skill));
            var ball = new MatchBall { X = actor.X, Y = actor.Y, Z = 110 };
            var rng = new SimulationRandom(660802);
            var check = new SimulationRandom(rng.State);
            Assert.That(check.NextInt(-1000, 1001), Is.EqualTo(6));
            Assert.That(check.NextInt(-1000, 1001), Is.EqualTo(-3));
            Assert.That(check.NextInt(-1000, 1001), Is.EqualTo(5));
            var shot = Kicking.Kick(ball, actor, MatchAction.Shoot, actor.X + distance * direction,
                actor.Y, 0, PitchSurface.Dry, false, Restart.None, rng);
            Assert.That(rng.State, Is.EqualTo(check.State));
            Assert.That(shot, Is.EqualTo(ShotKind.Power));
            Assert.That(ball.VX, Is.EqualTo(direction * (1390 + run)));
            Assert.That(ball.VY, Is.Zero);
            int vz = ball.VZ;
            BallExit result = BallExit.None;
            for (int tick = 0; tick < 80 && result == BallExit.None; tick++)
                result = BallPhysics.Step(ball, PitchSurface.Dry);
            Assert.That(result, Is.EqualTo(direction > 0 ? BallExit.RightGoal : BallExit.LeftGoal));
            TestContext.Progress.WriteLine($"Vollspann {direction} aus {distance} mm, Anlauf {run}, VZ {vz}, Höhe {ball.Z} mm");
            // Der Ball muss bei der vollständigen Überquerung der Torlinie
            // die geplante Höhe von 1,18 m mit seinem Radius überdecken.
            Assert.That(Math.Abs(ball.Z - 1180), Is.LessThanOrEqualTo(110));
        }
    }
}
