using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void AnOrdinaryThrowIsPreparationTimeNotAFullExtraStoppage()
        {
            var game = Game();
            game.SetScene(-1);
            var b = game.Ball;
            var player = game.Players[19];
            player.X = b.X = 54000; player.Y = 566; player.NextThink = 2;
            b.Y = 80; b.VY = -300;
            game.Step();
            Assert.That(game.Events.Last().Restart, Is.EqualTo(Restart.ThrowIn));
            while (game.Tick < 600 && !game.Events.Any(e => e.Kind == EventKind.Pass)) game.Step();
            Assert.That(game.Events.Last().Kind, Is.EqualTo(EventKind.Pass));
            Assert.That(game.Tick, Is.InRange(160, 420));
        }

        [Test]
        public void DefendersUseSeparateLegalPositionsForADirectFreeKick()
        {
            var game = Game();
            game.SetScene(9);
            var kicker = game.Players[9]; kicker.X = 81500; kicker.Y = 34000;
            foreach (var p in game.Players.Skip(12))
            {
                p.X = kicker.X + 1000; p.Y = kicker.Y + 1000;
            }
            game.Foul(game.Players[17], kicker, DuelResult.Foul, false);
            var defenders = game.Players.Skip(12).Where(p => p.Active).ToList();
            Assert.That(defenders.Select(p => (p.TargetX, p.TargetY)).Distinct().Count(), Is.EqualTo(defenders.Count));
            foreach (var p in defenders)
                Assert.That(MatchMath.Length(p.TargetX - game.Ball.X, p.TargetY - game.Ball.Y), Is.AtLeast(9150));
        }

        [Test]
        public void FarPlayersMoveIntoShapeWhileWaitingForAThrow()
        {
            var game = Game();
            game.SetScene(-1);
            var b = game.Ball;
            b.X = 75250; b.Y = 90; b.VY = -370;
            game.Step();
            Assert.That(game.Events.Last().Restart, Is.EqualTo(Restart.ThrowIn));
            Assert.That(game.Players.Count(p => MatchMath.Distance(p.TargetX, p.TargetY, p) > 4000), Is.GreaterThan(9));
        }

        [Test]
        public void VisitorsRespectCentreCircleAtKickoffInEveryFormation()
        {
            for (int formation = 0; formation < 3; formation++)
            {
                var game = Data.Value.Create(new MatchSetup(33) { Away = new TeamPlan { Formation = formation } });
                while (!game.Events.Any(e => e.Kind == EventKind.Pass) && game.Tick < 50) game.Step();
                foreach (var player in game.Players.Skip(11))
                    Assert.That(MatchMath.Distance(52500, 34000, player), Is.AtLeast(9150));
            }
        }

        [Test]
        public void GoalkeeperDoesNotRushHisOwnDefenderInPossession()
        {
            var game = Game();
            var p = game.Players[3];
            p.X = 10000; p.Y = 34400;
            game.SetScene(3);
            game.Ball.Action = MatchAction.Dribble;
            game.Step();
            Assert.That(game.Players[0].TargetX, Is.LessThan(4500));
        }

        [Test]
        public void DelayFromGoalsAndSubstitutionsDoesNotRestoreEverySecondOutOfPlay()
        {
            var game = Game();
            var result = game.Run();
            int goals = result.Home.Goals + result.Away.Goals;
            Assert.That(result.PlayedTicks, Is.GreaterThan(108000 + goals * 100));
            int stoppages = game.Events.Count(e => e.Kind == EventKind.Restart);
            Assert.That(result.PlayedTicks - 108000, Is.LessThan(stoppages * 100));
        }
    }
}
