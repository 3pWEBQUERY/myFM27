using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void AutomaticAndHumanManagementAreIdenticalBeforeAnyInstruction()
        {
            var ai = Data.Value.Create(new MatchSetup(47) { HomeCoach = true, AwayCoach = true, Neutral = true });
            var user = Data.Value.Create(new MatchSetup(47) { HomeCoach = false, AwayCoach = false, Neutral = true });
            for (int i = 0; i < 12000; i++)
            {
                ai.Step(); user.Step();
                Assert.That((ai.Ball.X, ai.Ball.Y, ai.Ball.Z), Is.EqualTo((user.Ball.X, user.Ball.Y, user.Ball.Z)));
            }
            Assert.That(user.Events, Is.EqualTo(ai.Events));
            Assert.That(user.Query().Players.Select(p => p.PersonId), Is.EqualTo(ai.Query().Players.Select(p => p.PersonId)));
        }

        [Test]
        public void CardsAndSuspensionsFollowPlayersAndSecondCautionSendsOff()
        {
            var game = Game();
            var p = game.Players[1];
            game.Card(p, false);
            Assert.That(p.Active, Is.True);
            game.Card(p, false);
            Assert.That(p.Active, Is.False);
            Assert.That(game.Suspended, Is.EquivalentTo(new[] { p.PersonId }));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Red), Is.EqualTo(1));
        }

        [Test]
        public void LostAdvantageRestoresOriginalFreeKick()
        {
            var game = Game();
            game.SetScene(8);
            var victim = game.Players[8]; victim.X = game.Ball.X = 46000; victim.VX = 160;
            var tackler = game.Players[17]; tackler.X = 46300; tackler.Y = 34000;
            game.Foul(tackler, victim, DuelResult.Foul, false);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            game.Take(game.Players[21]);
            var restart = game.Events.Last(e => e.Kind == EventKind.Restart);
            Assert.That((restart.Restart, restart.Side, restart.EndX), Is.EqualTo((Restart.DirectFreeKick, 0, 46300)));
        }

        [Test]
        public void AnObviousScoringChanceOutsideTheAreaIsProtected()
        {
            var game = Game();
            game.SetScene(10);
            foreach (var q in game.Players.Where(q => q.Side == 1 && !q.Keeper)) q.X = 50000;
            var p = game.Players[10]; p.X = game.Ball.X = 86400; p.Y = game.Ball.Y = 34000; p.VX = 170;
            var q1 = game.Players[12]; q1.X = 86000; q1.Y = 34000;
            game.Foul(q1, p, DuelResult.Foul, false);
            Assert.That(q1.Active, Is.False);
            Assert.That(game.Events.Last().Restart, Is.EqualTo(Restart.DirectFreeKick));
        }

        [Test]
        public void KeeperDoesNotLeaveHisGoalForAnUnreachableCross()
        {
            var p = Game().Players[11]; p.X = 103500; p.Y = 34000;
            var b = new MatchBall { X = 96500, Y = 25600, VX = 60, VY = 430, VZ = -90, Z = 2340, Action = MatchAction.Cross };
            Keeping.Position(p, b);
            Assert.That(p.TargetX, Is.GreaterThan(100500));
        }

        [Test]
        public void AReleaseAfterAHandSaveDoesNotCarryTheBallOverTheGoalLine()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[11]; p.X = 104950; p.Y = 34000; p.VX = 145;
            var b = game.Ball; b.X = p.X; b.Y = p.Y; b.VX = 250;
            game.Take(p, true);
            for (int i = 0; i < 5; i++) game.Step();
            Assert.That(game.Query().HomeGoals, Is.Zero);
            Assert.That(game.Ball.X, Is.LessThanOrEqualTo(105000));
        }
    }
}
