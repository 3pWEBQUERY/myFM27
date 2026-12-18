using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine ShotOffShin(int y, int keeperOffset)
        {
            var game = Game();
            var striker = game.Players[9];
            game.SetSceneFlight(7);
            foreach (var p in game.Players) p.NextThink = 100;
            striker.X = striker.TargetX = 94700;
            striker.Y = striker.TargetY = 34000;
            striker.Boost(PlayerAttribute.Heading, 20 - striker.Skill(PlayerAttribute.Heading));
            var b = game.Ball;
            b.X = striker.X; b.Y = striker.Y - 600; b.VY = 600;
            b.Z = Duels.HeaderReach(striker, 6, out _); b.Action = MatchAction.Cross; b.Age = 29;
            game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Shot, Is.EqualTo(ShotKind.Header));

            // Derselbe reguläre Abschluss vor der Abwehr. Nur die seitliche
            // Lage von Ball, Schienbein und Handschuhen ändert sich.
            var keeper = game.Players[11];
            var defender = game.Players[13];
            defender.X = defender.TargetX = 104000;
            defender.Y = defender.TargetY = y - 255;
            keeper.X = keeper.TargetX = 104900;
            keeper.Y = keeper.TargetY = y + keeperOffset;
            b.X = 103300; b.Y = y; b.Z = 110; b.Age = 15; b.Spin = 0;
            b.VX = 1400; b.VY = 0; b.VZ = 0;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(defender.Index));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Success, Is.False);
            return game;
        }

        [TestCase(34000, true)]
        [TestCase(37400, false)]
        public void BlockedShotCreditDependsOnTheReboundWhenTheKeeperCannotIntervene(int y, bool goal)
        {
            var game = ShotOffShin(y, -800);
            for (int i = 0; i < 4 && !game.Events.Any(e => e.Kind == EventKind.Restart); i++) game.Step();

            var stats = MatchRatings.Calculate(game.Players.Select(p => p.PersonId).ToArray(), game.Events, game.Tick);
            var shot = game.Events.Single(e => e.Kind == EventKind.Shot);
            TestContext.Progress.WriteLine($"Querposition {y} · Abschluss {shot.Success} · Tore {stats[9].Goals} · aufs Tor {stats[9].ShotsOnTarget} · Paraden {stats[11].Saves}");
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.False);
            Assert.That(shot.Success, Is.EqualTo(goal));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Restart).Restart,
                Is.EqualTo(goal ? Restart.KickOff : Restart.Corner));
            Assert.That(stats[9].Shots, Is.EqualTo(1));
            Assert.That(stats[9].Goals, Is.EqualTo(goal ? 1 : 0));
            Assert.That(stats[9].ShotsOnTarget, Is.EqualTo(stats[9].Goals));
            Assert.That(stats[11].Saves, Is.Zero);
            Assert.That(stats.Sum(p => p.OwnGoals), Is.Zero);
        }

        [TestCase(34000, true)]
        [TestCase(37400, false)]
        public void BlockedShotCreditWhenTheKeeperMeetsTheDeflection(int y, bool onTarget)
        {
            var game = ShotOffShin(y, 550);
            game.Step();
            Assert.That(game.Ball.LastTouch, Is.EqualTo(11));
            var stats = MatchRatings.Calculate(game.Players.Select(p => p.PersonId).ToArray(), game.Events, game.Tick);
            TestContext.Progress.WriteLine($"Querposition {y} · Torwartkontakt · Tore {stats[9].Goals} · aufs Tor {stats[9].ShotsOnTarget} · Paraden {stats[11].Saves}");
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Save), Is.EqualTo(1));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Save).Success, Is.EqualTo(onTarget));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Success, Is.EqualTo(onTarget));
            Assert.That(stats[9].ShotsOnTarget, Is.EqualTo(onTarget ? 1 : 0));
            Assert.That(stats[11].Saves, Is.EqualTo(stats[9].ShotsOnTarget));
        }
    }
}
