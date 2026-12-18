using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void ChangesWithinOneStoppageAreOneWindow()
        {
            var game = Game();
            var roster = Data.Value.Lineup(1, 0);
            var field = Enumerable.Range(11, 14)
                .Where(i => Data.Value.World.Person(roster[i]).Profile.PrimaryPosition != Position.Goalkeeper).ToArray();
            for (int i = 0; i < 5; i++) game.Queue(new MatchCommand(i, 0, 1 + i, field[i]));
            for (int i = 0; i < 6; i++) game.Step();
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Change && e.Success), Is.EqualTo(5));
            Assert.That(game.Players.Skip(1).Take(5).Select(p => p.PersonId), Is.EqualTo(field.Take(5).Select(i => roster[i])));
        }

        [Test]
        public void AParryCannotBeInstantlyCaughtAgainOnTheNextTick()
        {
            var game = Game();
            game.SetScene(-1);
            var keeper = game.Players[11];
            keeper.X = 103000; keeper.Y = 34000;
            var ball = game.Ball;
            ball.LastTouch = 11; ball.X = 102980; ball.Y = 34000; ball.Z = 1250;
            ball.Age = 0; ball.VX = -120; ball.Action = MatchAction.Clear;
            game.Step();
            Assert.That(ball.Age, Is.EqualTo(1));
            Assert.That(ball.VX, Is.LessThan(0));
            Assert.That(game.Events, Is.Empty);
        }

        [Test]
        public void KeepersObserveThePlayOnTheirOwnReactionClock()
        {
            var game = Game();
            for (int i = 0; i < 120; i++) game.Step();
            foreach (int i in new[] { 0, 11 })
            {
                var p = game.Players[i];
                Assert.That(p.Vision.Ball.Known, Is.True);
                Assert.That(p.Reaction, Is.InRange(4, 20));
            }
        }

        [Test]
        public void AGameMustNotContinueWithFewerThanSevenPlayers()
        {
            var game = Game();
            for (int i = 1; i <= 5; i++) game.Card(game.Players[i], true);
            Assert.That(game.Finished, Is.True);
            Assert.That(game.Step(), Is.False);
            Assert.That(game.Suspended.Count, Is.EqualTo(5));
        }

        [Test]
        public void ADefenderMovingAwayFromACoveredBallDoesNotLaunchABlindSlide()
        {
            int attempts = 0;
            for (ulong seed = 1; seed <= 40; seed++)
            {
                var game = Game(seed);
                game.SetScene(9);
                var p = game.Players[9]; var opponent = game.Players[13];
                p.X = 55000; p.Y = 31000; p.VX = 220;
                opponent.X = 54050; opponent.Y = 31000; opponent.VX = -220;
                opponent.FacingX = -1000;
                game.Ball.X = p.X + 350; game.Ball.Y = p.Y;
                game.Step();
                attempts += game.Events.Count(e => e.Kind == EventKind.Duel);
            }
            Assert.That(attempts, Is.Zero);
        }

        [Test]
        public void ManualInputsAndSubstitutionsHaveAnIdenticalFastReplay()
        {
            var settings = new MatchSetup(83, 4, 6) { HomeCoach = false, AwayCoach = false, Rain = true, Surface = PitchSurface.Wet };
            var a = Data.Value.Create(settings);
            var b = Data.Value.Create(settings);
            var plan = new TeamPlan { Formation = 1, Mentality = 75, Press = 72 };
            var change = new MatchCommand(3200, 0, plan);
            foreach (var game in new[] { a, b })
            {
                game.Execute(change);
                game.Execute(new MatchCommand(7500, 1, 10, 24));
            }
            plan.Press = 11;
            var full = a.Run();
            var fast = b.Run(true);
            Assert.That(full.TraceHash, Is.EqualTo(fast.TraceHash));
            Assert.That(a.Events.Where(e => e.Kind == EventKind.Change).Count(e => e.Success), Is.EqualTo(2));
            Assert.That(a.Events, Is.EqualTo(b.Events));
            Assert.Throws<InvalidOperationException>(() => a.Execute(change));
        }
    }
}
