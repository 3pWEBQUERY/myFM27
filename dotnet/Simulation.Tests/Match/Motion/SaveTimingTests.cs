using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class SaveTimingTests
    {
        private readonly Lazy<MatchFactory> data = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        // Sechs Schritte Reaktion, danach 206 mm Sprungweite pro Schritt.
        // 310 mm zusätzlich zur ruhenden Reichweite verlangen 1,5 Schritte.
        private static int OutsideRestingReach(MatchPlayer keeper)
        {
            keeper.Boost(Reflexes, 12 - keeper.Skill(Reflexes));
            keeper.Boost(SavingPenalties, 10 - keeper.Skill(SavingPenalties));
            keeper.Fatigue = 0;
            keeper.Reaction = 9;
            return 210 + keeper.Profile.HeightCm + 260 + 310;
        }

        [TestCase(0)]
        [TestCase(11)]
        public void KeeperCannotFinishDivingAfterTheBallHasPassed(int index)
        {
            var keeper = data.Value.Create(44).Players[index];
            int gap = OutsideRestingReach(keeper);
            SaveResult Contact(int passed)
            {
                var ball = new MatchBall
                {
                    X = keeper.X - passed * keeper.Direction, Y = keeper.Y + gap,
                    VX = -1200 * keeper.Direction, Z = 850, Age = 8, Action = MatchAction.Shoot
                };
                return Keeping.TrySave(keeper, ball, true, new SimulationRandom(52));
            }

            // Kontakt 10 bzw. 40 ms nach Beginn des achten Flugschritts.
            Assert.That(Contact(960), Is.EqualTo(SaveResult.Miss));
            Assert.That(Contact(240), Is.Not.EqualTo(SaveResult.Miss));
        }

        [TestCase(240, true)]
        [TestCase(960, false)]
        public void ShootoutEndsDiveAtContactEvenWhenFlightStopsAtTheGoalLine(int distance, bool scored)
        {
            var game = data.Value.Create(44, knockout: true);
            game.BeginShootout();
            game.Step();
            var ball = game.Ball;
            var keeper = game.Players[11 * (1 - ball.LastTouch / 11)];
            ball.X = keeper.X - distance;
            ball.Y = keeper.Y + OutsideRestingReach(keeper);
            ball.VX = 1200;
            ball.VY = ball.VZ = ball.Spin = 0;
            ball.Z = 850;
            ball.Age = 7;
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Shootout && e.Success), Is.EqualTo(scored));
            if (!scored) Assert.That(ball.LastTouch, Is.EqualTo(keeper.Index));
        }
    }
}
