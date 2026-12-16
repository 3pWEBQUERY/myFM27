using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(-1)]
        [TestCase(1)]
        public void AHeaderUsesTheFlightTimeOfTheIncomingCrossBeforeStartingItsOwnFlight(int wing)
        {
            MatchBall Redirect(int age)
            {
                var game = Game();
                game.SetScene(-1);
                var p = game.Players[9];
                foreach (var player in game.Players) player.Active = player == p;
                p.X = p.TargetX = 94700;
                p.Y = p.TargetY = 34000;
                p.NextThink = 100;
                p.Boost(PlayerAttribute.Heading, 20 - p.Skill(PlayerAttribute.Heading));
                p.Boost(PlayerAttribute.Anticipation, 12 - p.Skill(PlayerAttribute.Anticipation));
                var ball = game.Ball;
                ball.X = p.X; ball.Y = p.Y - wing * 600; ball.VY = wing * 600;
                ball.Z = Duels.HeaderReach(p, 6, out _);
                ball.Age = age; ball.Action = MatchAction.Cross; ball.LastTouch = 7;
                game.Step();
                Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Shot, Is.EqualTo(ShotKind.Header));
                Assert.That(ball.Age, Is.Zero);
                return ball;
            }
            var late = Redirect(5);
            var ready = Redirect(29);
            TestContext.Progress.WriteLine($"Flanke {wing} · früher Kontakt {late.VX}/{late.VY}, vorbereitet {ready.VX}/{ready.VY}");
            Assert.That(wing * late.VY, Is.GreaterThan(wing * ready.VY));
            Assert.That(late.VX, Is.LessThan(ready.VX));
        }

        [Test]
        public void ADefensiveHeaderIsNotAFullPowerKickToTheOpposingGoal()
        {
            var game = Game();
            var p = game.Players[4];
            game.SetScene(4);
            p.X = game.Ball.X = 32000; p.Y = game.Ball.Y = 32500;
            game.Ball.Z = 1870;
            game.Take(p, false, true);
            Assert.That(MatchMath.Length(game.Ball.VX, game.Ball.VY), Is.LessThan(1000));
            Assert.That(Math.Abs(game.Ball.VY), Is.GreaterThan(100));
        }

        [Test]
        public void AFastBallCannotTunnelThroughTheLastDefenderOnTheLine()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[13]; p.X = 104400; p.Y = 34000; p.TargetX = p.X; p.TargetY = p.Y;
            p.NextThink = 5;
            var b = game.Ball;
            b.X = 103600; b.Y = 34000; b.VX = 1640; b.Z = 860; b.Action = MatchAction.Shoot;
            game.Step();
            Assert.That(game.Query().HomeGoals, Is.Zero);
            Assert.That(b.LastTouch, Is.EqualTo(13));
            Assert.That(b.VX, Is.Negative);
        }

        [Test]
        public void ABodyBehindARecedingBallDoesNotCountAsAnotherTouch()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[13]; p.X = 82000; p.Y = 34000; p.TargetX = p.X; p.TargetY = p.Y;
            p.NextThink = 5;
            var b = game.Ball;
            b.X = 82070; b.Y = 34000; b.VX = 1350; b.Z = 810; b.Action = MatchAction.Shoot;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(9));
            Assert.That(b.VX, Is.Positive);
        }

        [Test]
        public void AGoalImmediatelyAfterAParryRetainsTheHeaderAndShooter()
        {
            var game = Game();
            var p = game.Players[9];
            game.SetScene(9);
            p.X = game.Ball.X = 93100; p.Y = game.Ball.Y = 34000; game.Ball.Z = 1760;
            game.Take(p, false, true);
            var b = game.Ball;
            var keeper = game.Players[11]; keeper.X = 104000; keeper.Y = 34000;
            b.X = 102800; b.Y = 34730; b.VX = 1480; b.VY = 0; b.VZ = 0; b.Z = 880; b.Age = 19;
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.True);
            Assert.That(b.LastTouch, Is.EqualTo(11));
            Assert.That(b.Action, Is.EqualTo(MatchAction.Clear));
            b.X = 104890; b.Y = 34000; b.VX = 400;
            game.Step();
            var goal = game.Events.Single(e => e.Kind == EventKind.Goal);
            Assert.That(goal.PlayerId, Is.EqualTo(p.PersonId));
            Assert.That(goal.Shot, Is.EqualTo(ShotKind.Header));
        }
    }
}
