using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class MatchRatingsTests
    {
        private static string Data => Path.Combine(AppContext.BaseDirectory, "Data");
        private static readonly int[] Starting = Enumerable.Range(1, 22).ToArray();
        private readonly PlayerRules rules = new(File.ReadAllText(Path.Combine(Data, "Positions.txt")));

        private MatchEvent Event(int id, EventKind kind, int tick = 1, int target = 0, bool success = true, int awardedSide = -1)
        {
            int slot = id == 23 ? 1 : id - 1;
            var profile = PlayerProfile.Generate(new SimulationRandom((ulong)id),
                slot % 11 == 0 ? Position.Goalkeeper : Position.CentralMidfield, 100, 26, rules);
            return new MatchEvent(tick, new MatchPlayer(slot, profile, id), kind, success, 1, 1, 2, 2, target,
                awardedSide: awardedSide);
        }

        [Test]
        public void UncreditedKeeperContactDoesNotImproveEitherRating()
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(10, EventKind.Shot, success: false), Event(12, EventKind.Save, success: false)
            }, 20);
            Assert.That((stats[9].Shots, stats[9].ShotsOnTarget, stats[9].RatingTenths), Is.EqualTo((1, 0, 60)));
            Assert.That((stats[11].Saves, stats[11].RatingTenths), Is.EqualTo((0, 60)));
        }

        [Test]
        public void DirectGoalUsesSenderRecipientAndShotIncludingAnInterveningRun()
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(6, EventKind.Pass, target: 8), Event(8, EventKind.Pass, target: 10),
                Event(10, EventKind.Touch), Event(2, EventKind.Run), Event(10, EventKind.Shot), Event(10, EventKind.Goal)
            }, 200);
            Assert.That(stats[5].Assists, Is.Zero);
            Assert.That((stats[7].Passes, stats[7].CompletedPasses, stats[7].Assists), Is.EqualTo((1, 1, 1)));
            Assert.That((stats[9].Goals, stats[9].Shots, stats[9].ShotsOnTarget), Is.EqualTo((1, 1, 1)));
            Assert.That(stats[9].RatingTenths, Is.GreaterThan(stats[7].RatingTenths));
            Assert.That(stats[7].RatingTenths, Is.GreaterThan(stats[0].RatingTenths));
            Assert.That(stats[0].RatingTenths, Is.EqualTo(60));
        }

        [TestCase(EventKind.Recovery)]
        [TestCase(EventKind.Restart)]
        [TestCase(EventKind.Save)]
        [TestCase(EventKind.Offside)]
        [TestCase(EventKind.Touch)]
        [TestCase(EventKind.Period)]
        public void InterruptedPassesCannotEarnAnAssist(EventKind interruption)
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(8, EventKind.Pass, target: 10), Event(12, interruption),
                Event(10, EventKind.Shot), Event(10, EventKind.Goal)
            }, 120);
            Assert.That(stats.Sum(p => p.Assists), Is.Zero);
        }

        [Test]
        public void OwnGoalsAndSavesStayWithTheActualPlayer()
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(8, EventKind.Pass, target: 10), Event(10, EventKind.Shot), Event(12, EventKind.Save),
                Event(14, EventKind.Goal, awardedSide: 0), Event(10, EventKind.Shot, success: false),
                Event(8, EventKind.Pass, target: 0, success: false)
            }, 120);
            Assert.That(stats.Sum(p => p.Assists + p.Goals), Is.Zero);
            Assert.That(stats[13].OwnGoals, Is.EqualTo(1));
            Assert.That(stats[13].RatingTenths, Is.LessThan(60));
            Assert.That(stats[11].Saves, Is.EqualTo(1));
            Assert.That(stats[11].RatingTenths, Is.GreaterThan(60));
            Assert.That((stats[9].Shots, stats[9].ShotsOnTarget), Is.EqualTo((2, 1)));
            Assert.That((stats[7].Passes, stats[7].CompletedPasses), Is.EqualTo((2, 1)));
        }

        [Test]
        public void GoalAfterUnclearedParryBelongsToTheCreditedShooter()
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(10, EventKind.Shot, 40), Event(12, EventKind.Save, 45),
                Event(10, EventKind.Goal, 49, awardedSide: 0)
            }, 150);
            Assert.That((stats[9].Goals, stats[9].ShotsOnTarget), Is.EqualTo((1, 1)));
            Assert.That(stats.Sum(p => p.OwnGoals), Is.Zero);
        }

        [TestCase(EventKind.Change, 70)]
        [TestCase(EventKind.Red, 70)]
        [TestCase(EventKind.Change, 60)]
        [TestCase(EventKind.Red, 60)]
        public void FormerPlayersCannotScoreAfterLeavingEvenWithinTheSameTick(EventKind departure, int goalTick)
        {
            var events = new[]
            {
                Event(2, departure, 60, departure == EventKind.Change ? 23 : 0),
                Event(2, EventKind.Goal, goalTick)
            };
            Assert.Throws<InvalidDataException>(() => MatchRatings.Calculate(Starting, events, 150));
        }

        [Test]
        public void OrderedEventsAtTheSubstitutionTickAndRejectedCommandsAfterDismissalAreLegal()
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(2, EventKind.Goal, 60), Event(2, EventKind.Change, 60, 23),
                Event(23, EventKind.Restart, 60), Event(23, EventKind.Recovery, 61),
                Event(1, EventKind.Red, 70), Event(1, EventKind.Change, 75, 24, false),
                Event(1, EventKind.Change, 80)
            }, 150);
            Assert.That(stats.Count, Is.EqualTo(23));
            Assert.That((stats[1].PlayedTicks, stats[1].Goals), Is.EqualTo((60, 1)));
            Assert.That((stats[22].PlayedTicks, stats[22].Recoveries), Is.EqualTo((90, 1)));
            Assert.That((stats[0].PlayedTicks, stats[0].RedCards), Is.EqualTo((70, 1)));
        }

        [Test]
        public void OnlyAcceptedSubstitutionsChangePlayingTimeAndDismissalsStopTheClock()
        {
            var stats = MatchRatings.Calculate(Starting, new[]
            {
                Event(1, EventKind.Change), Event(2, EventKind.Change, 20, 23, false),
                Event(2, EventKind.Change, 60, 23), Event(23, EventKind.Recovery, 70),
                Event(23, EventKind.Duel, 80), Event(23, EventKind.Duel, 90, success: false),
                Event(23, EventKind.Yellow, 90), Event(23, EventKind.Yellow, 115),
                Event(23, EventKind.Red, 115), Event(12, EventKind.Shootout, 166)
            }, 150);
            Assert.That(stats.Count, Is.EqualTo(23));
            Assert.That(stats[0].PlayedTicks, Is.EqualTo(150));
            Assert.That(stats[1].PlayedTicks, Is.EqualTo(60));
            var sub = stats[22];
            Assert.That((sub.PlayerId, sub.Side, sub.PlayedTicks), Is.EqualTo((23, 0, 55)));
            Assert.That((sub.Duels, sub.DuelsWon, sub.Recoveries), Is.EqualTo((2, 1, 1)));
            Assert.That((sub.YellowCards, sub.RedCards), Is.EqualTo((2, 1)));
            Assert.That(sub.RatingTenths, Is.LessThan(60));
        }

        [Test]
        public void RatingRewardsPositiveContributionsAndRespectsBothLimits()
        {
            var events = Enumerable.Repeat(Event(8, EventKind.Pass, target: 10), 10)
                .Concat(Enumerable.Repeat(Event(8, EventKind.Duel), 3))
                .Concat(Enumerable.Repeat(Event(8, EventKind.Recovery), 4))
                .Append(Event(8, EventKind.Shot))
                .Concat(Enumerable.Repeat(Event(10, EventKind.Goal), 6))
                .Concat(Enumerable.Repeat(Event(13, EventKind.Goal, awardedSide: 0), 6))
                .ToArray();
            var stats = MatchRatings.Calculate(Starting, events, 120);
            Assert.That(stats[7].RatingTenths, Is.EqualTo(64));
            Assert.That(stats[9].RatingTenths, Is.EqualTo(100));
            Assert.That(stats[12].RatingTenths, Is.EqualTo(10));
        }

        [Test]
        public void RejectsMissingAndDuplicateStartersOrUnknownParticipants()
        {
            var noEvents = Array.Empty<MatchEvent>();
            Assert.Throws<InvalidDataException>(() => MatchRatings.Calculate(Starting.Take(21).ToArray(), noEvents, 120));
            Assert.Throws<InvalidDataException>(() =>
                MatchRatings.Calculate(Starting.Take(21).Append(1).ToArray(), noEvents, 120));
            Assert.Throws<InvalidDataException>(() =>
                MatchRatings.Calculate(Starting, new[] { Event(23, EventKind.Goal) }, 120));
        }

        [Test]
        public void ShootoutAfterOpenPlayDoesNotExtendAppearancesOrAddPersonalShots()
        {
            var engine = MatchFactory.LoadDirectory(Data).Create(81, knockout: true);
            engine.Step();
            int played = engine.Tick;
            engine.BeginShootout();
            var result = engine.Run();
            Assert.That(result.Events.Any(e => e.Kind == EventKind.Shootout && e.Success), Is.True);
            Assert.That(result.Ticks, Is.GreaterThan(played));
            Assert.That(result.PlayedTicks, Is.EqualTo(played));
            var stats = MatchRatings.Calculate(result);
            Assert.That(stats.Select(s => s.PlayedTicks), Is.All.EqualTo(played));
            Assert.That(stats.Sum(s => s.Shots + s.Goals + s.Saves), Is.Zero);
        }

        [Test]
        public void BothModesProduceTotalsConsistentWithTheMatchAndTheLineup()
        {
            var world = new WorldGenerator(WorldRules.LoadDirectory(Data)).Generate(WorldStart.Standard, size: DatabaseSize.Small);
            var factory = MatchFactory.FromWorld(world, Data);
            var home = factory.Lineup(1, 0);
            int bench = Array.FindIndex(home, 11, id => world.Person(id).Profile.PrimaryPosition != Position.Goalkeeper);
            foreach (bool fast in new[] { false, true })
            {
                var engine = factory.Create(349);
                engine.Queue(new MatchCommand(1, 0, 1, bench));
                var match = engine.Run(fast);
                var stats = MatchRatings.Calculate(match);
                Assert.That(match.PlayedTicks, Is.GreaterThanOrEqualTo(90 * 60 * MatchMath.Hertz));
                Assert.That(stats.Take(22).Select(p => p.PlayerId), Is.EqualTo(match.StartingIds));
                Assert.That(stats[22].PlayerId, Is.EqualTo(home[bench]));
                Assert.That(stats.Select(p => p.RatingTenths), Is.All.InRange(10, 100));
                foreach (int side in new[] { 0, 1 })
                {
                    var players = stats.Where(p => p.Side == side).ToArray();
                    var team = side == 0 ? match.Home : match.Away;
                    Assert.That(players.Sum(p => p.Goals) + stats.Where(p => p.Side != side).Sum(p => p.OwnGoals),
                        Is.EqualTo(team.Goals));
                    Assert.That(players.Sum(p => p.Shots), Is.EqualTo(team.Shots));
                    Assert.That(players.Sum(p => p.ShotsOnTarget), Is.EqualTo(team.OnTarget));
                    Assert.That(players.Sum(p => p.Passes), Is.EqualTo(team.Passes));
                    Assert.That(players.Sum(p => p.CompletedPasses), Is.EqualTo(team.Completed));
                    Assert.That(players.Sum(p => p.RedCards), Is.EqualTo(team.Red));
                    Assert.That(players.Sum(p => p.YellowCards), Is.EqualTo(team.Yellow));
                    int lost = match.Events.Where(e => e.Side == side && e.Kind == EventKind.Red)
                        .Sum(e => match.PlayedTicks - e.Tick);
                    Assert.That(players.Sum(p => p.PlayedTicks), Is.EqualTo(match.PlayedTicks * 11 - lost));
                }
            }
        }
    }
}
