using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0)]
        [TestCase(2)]
        [TestCase(5)]
        public void TripAffectsTheVisitingSquadIncludingSubstitutes(int load)
        {
            var factory = Data.Value;
            var clubs = factory.World.Clubs;
            var pair = (from home in clubs
                        from away in clubs
                        where home.Id != away.Id
                        where (home.Place == away.Place ? 0 : home.NationId == away.NationId ? 2 : 5) == load
                        select (home.Id, away.Id)).First();
            var neutral = factory.Create(new MatchSetup(42, pair.Item1, pair.Item2) { Neutral = true });
            var fixture = factory.Create(42, pair.Item1, pair.Item2);
            void Check(int slot, int expected)
            {
                var player = fixture.Players[slot];
                var baseline = neutral.Players[slot];
                Assert.That(player.PersonId, Is.EqualTo(baseline.PersonId));
                Assert.That(player.Fatigue, Is.EqualTo(Math.Min(100, baseline.Fatigue + expected)));
            }
            Check(3, 0);
            Check(14, load);
            for (int side = 0; side < 2; side++)
            {
                var ids = factory.Lineup(side == 0 ? pair.Item1 : pair.Item2, 0);
                int bench = Array.FindIndex(ids, 11,
                    id => factory.World.Person(id).Profile.PrimaryPosition != Position.Goalkeeper);
                var change = new MatchCommand(0, side, 3, bench);
                neutral.Queue(change);
                fixture.Queue(change);
            }
            neutral.Step();
            fixture.Step();
            Assert.That(fixture.Players[3].Number, Is.GreaterThan(11));
            Assert.That(fixture.Players[14].Number, Is.GreaterThan(11));
            Check(3, 0);
            Check(14, load);
        }

        [Test]
        public void CrowdNoiseCanDelayTheResponseToAnUnexpectedTurnoverButNotSteadyPossession()
        {
            (int turn, int settled) Timing(int side, bool neutral, int concentration)
            {
                var match = Data.Value.Create(new MatchSetup(42) { Neutral = neutral });
                var p = match.Players[side * 11 + 4];
                var rival = match.Players[(1 - side) * 11 + 10];
                var b = match.Ball;
                p.Boost(PlayerAttribute.Concentration, concentration - p.Skill(PlayerAttribute.Concentration));
                p.X = 54000; p.Y = 34000; p.FacingX = 1000; p.FacingY = 0; p.Fatigue = 0;
                rival.X = b.X = 58500; rival.Y = b.Y = 34000;
                p.Vision.Observe(p, match.Players, b, -1, p.Side, 0);
                p.Vision.Observe(p, match.Players, b, rival.Index, rival.Side, 10);
                int turn = p.Reaction;
                Assert.That(p.NextThink, Is.EqualTo(10 + turn));
                p.Vision.Observe(p, match.Players, b, rival.Index, rival.Side, 20);
                return (turn, p.Reaction);
            }
            var quiet = Timing(1, true, 6);
            var away = Timing(1, false, 6);
            Assert.That(away.turn, Is.GreaterThan(quiet.turn));
            Assert.That(away.settled, Is.EqualTo(quiet.settled));
            Assert.That(Timing(0, false, 6), Is.EqualTo(Timing(0, true, 6)));
            Assert.That(Timing(1, false, 20), Is.EqualTo(Timing(1, true, 20)));
        }

        [TestCase(11)]
        [TestCase(17)]
        public void NoiseNearEitherGoalLineIncreasesPressureOnVisitors(int index)
        {
            var game = Game();
            var player = game.Players[index];
            foreach (var q in game.Players.Where(q => q.Side == 0)) q.Active = false;
            player.Boost(player.Keeper ? PlayerAttribute.Concentration : PlayerAttribute.Composure, -19);
            int At(int x)
            {
                player.X = x;
                return game.Pressure(player);
            }
            int centre = At(52500);
            Assert.That(At(20000), Is.EqualTo(centre));
            Assert.That(At(10000), Is.GreaterThan(centre));
            Assert.That(At(0), Is.GreaterThan(At(10000)));
            Assert.That(At(0), Is.LessThanOrEqualTo(centre * 14 / 10));
            Assert.That(At(0), Is.EqualTo(At(105000)));
            Assert.That(At(10000), Is.EqualTo(At(95000)));
        }

        [TestCase(0, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void GoalLineNoiseDoesNotAffectHostsOrNeutralVenues(int side, bool neutral)
        {
            var game = Data.Value.Create(new MatchSetup(42) { Neutral = neutral });
            var player = game.Players[side * 11 + 6];
            foreach (var q in game.Players.Where(q => q.Side != side)) q.Active = false;
            foreach (int x in new[] { 0, 52500, 105000 })
            {
                player.X = x;
                Assert.That(game.Pressure(player), Is.Zero);
            }
        }
    }
}
