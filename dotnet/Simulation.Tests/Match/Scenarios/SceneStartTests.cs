using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(3, 1, "0")]
        [TestCase(4, 9, "1")]
        [TestCase(15, 10, "2")]
        [TestCase(16, 17, "1")]
        [TestCase(28, -1, "1")] // Flankengeber links, der Ball fliegt bereits im mittleren Drittel.
        public void SceneStartKeepsTheInitialBallThirdUntilPossessionChanges(int id, int owner, string third)
        {
            var suite = SceneSuite.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));
            var game = suite.Start(TimedFactory(1), id - 1, 42);
            Assert.That(game.Query().Owner, Is.EqualTo(owner));

            // Den ersten Angriff ohne weiteren Kontakt durch die Tormitte abschliessen.
            int side = game.Ball.LastTouch / 11;
            var ball = game.Ball;
            (ball.X, ball.Y, ball.Z) = (side == 0 ? 105000 : 0, 34000, 110);
            (ball.VX, ball.VY, ball.VZ) = (side == 0 ? 400 : -400, 0, 0);
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Goal).Side, Is.EqualTo(side));

            var result = game.Run(true);
            var stats = side == 0 ? result.Home : result.Away;
            Assert.That(stats.Patterns[0].Split('/')[2], Is.EqualTo(third));
        }

        [TestCase(18, false)]
        [TestCase(7, true)]
        public void SceneStartCountsRecoveryAgainstTheLastTeamInFlight(int receiver, bool recovery)
        {
            // Zusätzlicher Gastpass nur im Speicher. Der Katalog beginnt alle Flugbahnen mit Heimkontakt.
            var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "MatchScenes.txt"));
            var suite = SceneSuite.Parse(text.Replace("|6+47800,", "|17+47800,"));
            var game = suite.Start(Data.Value, 29, 42);
            Assert.That(game.Ball.LastTouch, Is.EqualTo(17));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));

            game.Take(game.Players[receiver]);
            Assert.That(game.Query().Owner, Is.EqualTo(receiver));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Recovery), Is.EqualTo(recovery));
        }
    }
}
