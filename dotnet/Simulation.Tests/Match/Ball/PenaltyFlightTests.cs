using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class PenaltyFlightTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        [TestCase(1, 1800, 11)]
        [TestCase(-1, 1800, 11)]
        [TestCase(1, 2300, 15)]
        [TestCase(-1, 2300, 15)]
        [TestCase(1, 3000, 20)]
        [TestCase(-1, 3000, 20)]
        [TestCase(1, 1100, 20)]
        [TestCase(-1, 1100, 20)]
        [TestCase(1, -2600, 20)]
        [TestCase(-1, -2600, 20)]
        public void PenaltyWithCleanContactReachesTheAimedPartOfTheGoal(int direction, int offset, int technique)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 140, 26, rules);
            var p = new MatchPlayer(direction > 0 ? 9 : 20, profile)
            {
                X = direction > 0 ? 94000 : 11000, Y = 34000, Fatigue = 0
            };
            foreach (var skill in new[] { Technique, Penalties, Concentration, Strength, Composure })
                p.Boost(skill, (skill == Technique ? technique : 20) - p.Skill(skill));
            int target = p.Y + offset * direction * (profile.StrongFoot == Foot.Left ? 1 : -1);
            var b = new MatchBall { X = p.X, Y = p.Y };
            // Bei dieser Ziehung runden alle drei Ausführungsfehler auf null.
            var rng = new SimulationRandom(660802);
            var draws = new SimulationRandom(rng.State);
            for (int k = 0; k < 3; k++) draws.NextInt(-1000, 1001);
            var shot = Kicking.Kick(b, p, MatchAction.Shoot, direction > 0 ? 105000 : 0,
                target, 0, PitchSurface.Dry, false, Restart.Penalty, rng);
            Assert.That(shot, Is.EqualTo(offset < 0 ? ShotKind.Placed :
                offset < 1650 ? ShotKind.Power : ShotKind.Curled));
            Assert.That(rng.State, Is.EqualTo(draws.State));
            BallExit exit = BallExit.None;
            for (int k = 0; k < 24 && exit == BallExit.None; k++)
                exit = BallPhysics.Step(b, PitchSurface.Dry);
            int error = MatchMath.Length(b.Y - target, b.Z - 1180);
            TestContext.Progress.WriteLine($"Strafstoss {direction}/{offset}/{technique} · {shot}, seitlich {b.Y - target}, Höhe {b.Z - 1180}, Abstand {error} mm");
            Assert.That(exit, Is.EqualTo(direction > 0 ? BallExit.RightGoal : BallExit.LeftGoal));
            Assert.That(error, Is.LessThanOrEqualTo(110));
        }
    }
}
