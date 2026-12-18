using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ShootoutTests
    {
        private readonly Lazy<MatchFactory> data = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        private MatchEngine Game() => data.Value.Create(426, knockout: true);

        private static MatchEvent[] Kicks(MatchEngine game)
            => game.Events.Where(e => e.Kind == EventKind.Shootout).ToArray();

        // Vordefinierter Ballflug nach dem tatsächlichen Schuss. Damit lassen
        // sich die Abbruchregeln unabhängig von der Schussgüte prüfen.
        private static void LastMetre(MatchEngine game, bool inside)
        {
            int previous = Kicks(game).Length;
            game.Step();
            Assert.That(game.Ball.VX, Is.GreaterThan(0));
            Assert.That(game.Ball.X, Is.InRange(94000, 97000));
            game.Ball.X = 104000;
            game.Ball.Y = inside ? 31000 : 28000;
            game.Ball.Z = 1000;
            game.Ball.VX = 1400;
            game.Ball.VY = game.Ball.VZ = 0;
            game.Step();
            var kicks = Kicks(game);
            Assert.That(kicks.Length, Is.EqualTo(previous + 1));
            Assert.That(kicks[^1].Success, Is.EqualTo(inside));
        }

        [Test]
        public void OnlyATiedKnockoutAfterBothExtraPeriodsEntersAShootout()
        {
            var rows = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "MatchRules.txt"));
            int index = Array.FindIndex(rows, line => line.StartsWith("rules|", StringComparison.Ordinal));
            rows[index] = "rules|1|1|5|3";
            var shortMatch = new MatchFactory(data.Value.World, rows, data.Value.RoleText);
            var league = shortMatch.Create(2);
            league.Run();
            Assert.That(league.Period, Is.EqualTo(2));
            Assert.That(Kicks(league), Is.Empty);

            for (ulong seed = 1; seed <= 12; seed++)
            {
                var cup = shortMatch.Create(seed, knockout: true);
                var result = cup.Run();
                if (result.Home.Goals != result.Away.Goals)
                {
                    Assert.That(Kicks(cup), Is.Empty);
                    continue;
                }
                Assert.That(cup.Period, Is.EqualTo(4));
                Assert.That(Kicks(cup).First().Tick, Is.GreaterThanOrEqualTo(4 * 60 * 20));
                Assert.That(result.Home.PenaltyShootout, Is.Not.EqualTo(result.Away.PenaltyShootout));
                return;
            }
            Assert.Fail("Keine der kurzen Testpartien erreichte ein Unentschieden nach Verlängerung.");
        }

        [Test]
        public void RealKicksTakeSeveralTicksUseOneGoalAndLeaveRegulationTotalsUntouched()
        {
            var game = Game();
            game.BeginShootout();
            for (int i = 0; i < 5; i++) game.Step();
            Assert.That(Kicks(game), Is.Empty);
            Assert.That(game.Ball.X, Is.InRange(97000, 105000));
            for (int i = 0; i < 5000 && !game.Finished; i++) game.Step();
            Assert.That(game.Finished, Is.True);
            var result = game.Run();
            var kicks = Kicks(game);
            Assert.That(kicks.Length, Is.GreaterThanOrEqualTo(6));
            Assert.That(kicks.Select(k => k.Tick), Is.Ordered);
            Assert.That(kicks.All(k => k.Restart == Restart.Penalty && k.Action == MatchAction.Shoot &&
                (k.Shot is ShotKind.Placed or ShotKind.Power or ShotKind.Curled) &&
                k.X == 94000 && k.Y == 34000), Is.True);
            Assert.That(kicks.Where(k => k.Success).All(k => k.EndX > 105110 &&
                Math.Abs(k.EndY - 34000) < 3660), Is.True);
            Assert.That(kicks.Zip(kicks.Skip(1)).All(pair => pair.First.Side != pair.Second.Side), Is.True);
            Assert.That(game.Events.Any(k => k.Kind == EventKind.Goal || k.Kind == EventKind.Shot), Is.False);
            Assert.That(result.Home.PenaltyShootout, Is.EqualTo(kicks.Count(k => k.Side == 0 && k.Success)));
            Assert.That(result.Away.PenaltyShootout, Is.EqualTo(kicks.Count(k => k.Side == 1 && k.Success)));
            Assert.That(result.Home.PenaltyShootout, Is.Not.EqualTo(result.Away.PenaltyShootout));
            foreach (var team in new[] { result.Home, result.Away })
                Assert.That(team.Goals + team.Shots + team.Penalties + team.PenaltyGoals + team.XgMilli, Is.Zero);
            var replay = Game();
            replay.BeginShootout();
            Assert.That(replay.Run(true).TraceHash, Is.EqualTo(result.TraceHash));
        }

        [Test]
        public void DecisiveThreeGoalLeadAfterSixKicksEndsTheShootout()
        {
            var game = Game();
            game.BeginShootout();
            for (int i = 0; i < 6; i++)
            {
                Assert.That(game.Finished, Is.False);
                LastMetre(game, i % 2 == 0);
            }
            Assert.That(game.Finished, Is.True);
            Assert.That(game.Step(), Is.False);
            Assert.That(Kicks(game).Length, Is.EqualTo(6));
        }

        [Test]
        public void EqualNumbersAndActiveKickersOnlyBeforeRepeatingThenDecideInPairs()
        {
            var game = Game();
            game.Players[2].Active = false;
            game.Players[6].Active = false;
            game.Players[11].Active = false;
            game.BeginShootout();
            for (int i = 0; i < 18; i++)
            {
                LastMetre(game, true);
                Assert.That(game.Finished, Is.False);
            }
            LastMetre(game, true);
            Assert.That(game.Finished, Is.False);
            LastMetre(game, false);
            Assert.That(game.Finished, Is.True);
            var active = game.Players.Where(p => p.Active).Select(p => p.PersonId).ToArray();
            var kicks = Kicks(game);
            Assert.That(kicks.Select(k => k.PlayerId), Is.SubsetOf(active.Concat(active)));
            Assert.That(kicks.All(k => active.Contains(k.TargetId)), Is.True);
            foreach (var group in kicks.GroupBy(k => k.Side))
            {
                var kickers = group.Select(k => k.PlayerId).ToArray();
                Assert.That(kickers.Take(9).Distinct().Count(), Is.EqualTo(9));
                Assert.That(kickers[9], Is.EqualTo(kickers[0]));
            }
        }

        [Test]
        public void UnfinishedCrossingAndWoodworkDoNotCountAsASuccess()
        {
            var game = Game();
            game.BeginShootout();
            game.Step();
            game.Ball.X = 104800;
            game.Ball.Y = 31000;
            game.Ball.Z = 110;
            game.Ball.VX = 310;
            game.Ball.VY = game.Ball.VZ = 0;
            game.Step();
            Assert.That(game.Ball.X, Is.EqualTo(105110));
            Assert.That(Kicks(game), Is.Empty);
            game.Step();
            Assert.That(Kicks(game).Single().Success, Is.True);
            game.Step();
            game.Ball.X = 104600;
            game.Ball.Y = 30280;
            game.Ball.Z = 110;
            game.Ball.VX = 850;
            game.Ball.VY = game.Ball.VZ = 0;
            game.Step();
            Assert.That(game.Ball.VX, Is.Negative);
            Assert.That(Kicks(game).Length, Is.EqualTo(1));
            for (int i = 0; i < 500 && Kicks(game).Length < 2; i++) game.Step();
            Assert.That(Kicks(game)[1].Success, Is.False);
        }

        [Test]
        public void CatchingAPenaltyAboveGroundEndsTheKickImmediately()
        {
            var game = Game();
            game.BeginShootout();
            game.Step();
            var ball = game.Ball;
            var keeper = game.Players[11 * (1 - ball.LastTouch / 11)];
            keeper.Boost(PlayerAttribute.Handling, 20 - keeper.Skill(PlayerAttribute.Handling));
            keeper.Fatigue = 0;
            ball.X = keeper.X - 300;
            ball.Y = keeper.Y;
            ball.Z = 850;
            ball.VX = 500;
            ball.VY = ball.Spin = 0;
            ball.VZ = 12;
            game.Step();
            Assert.That(ball.LastTouch, Is.EqualTo(keeper.Index));
            Assert.That(ball.VX, Is.Zero);
            Assert.That(ball.Z, Is.EqualTo(850));
            Assert.That(Kicks(game), Has.Length.EqualTo(1));
            Assert.That(Kicks(game)[0].Success, Is.False);
            game.Step();
            Assert.That(game.Ball.X, Is.InRange(94000, 97000));
            Assert.That(Kicks(game), Has.Length.EqualTo(1));
        }

        [Test]
        public void KeeperCanInterceptAShotThatWouldCrossInTheSameTick()
        {
            var game = Game();
            game.BeginShootout();
            game.Step();
            game.Ball.X = 104600;
            game.Ball.Y = 34000;
            game.Ball.Z = 900;
            game.Ball.VX = 1200;
            game.Ball.VY = game.Ball.VZ = 0;
            game.Step();
            Assert.That(game.Ball.X, Is.LessThanOrEqualTo(105110));
            for (int i = 0; i < 500 && Kicks(game).Length == 0; i++) game.Step();
            Assert.That(Kicks(game).Single().Success, Is.False);
        }

        [Test]
        public void CannotStartTwiceOrWithoutEligiblePlayers()
        {
            var game = Game();
            game.BeginShootout();
            Assert.Throws<InvalidOperationException>(() => game.BeginShootout());
            Assert.Throws<InvalidOperationException>(() => game.Execute(new MatchCommand(0, 0, 9, 11)));
            var empty = Game();
            foreach (var p in empty.Players.Where(p => p.Side == 1)) p.Active = false;
            Assert.Throws<InvalidOperationException>(() => empty.BeginShootout());
        }
    }
}
