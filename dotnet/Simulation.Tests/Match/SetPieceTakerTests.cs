using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine SetUpTakers(int side, PlayerAttribute attribute)
        {
            var game = Game();
            foreach (var p in game.Players.Where(p => p.Side == side && !p.Keeper))
                p.Boost(attribute, 5 - p.Skill(attribute));
            return game;
        }

        [TestCase(0, Restart.Corner, 105000, 0, PlayerAttribute.Corners)]
        [TestCase(1, Restart.Corner, 0, 68000, PlayerAttribute.Corners)]
        [TestCase(0, Restart.DirectFreeKick, 81300, 34000, PlayerAttribute.FreeKicks)]
        [TestCase(1, Restart.DirectFreeKick, 23700, 34000, PlayerAttribute.FreeKicks)]
        [TestCase(0, Restart.Penalty, 94000, 34000, PlayerAttribute.Penalties)]
        [TestCase(1, Restart.Penalty, 11000, 34000, PlayerAttribute.Penalties)]
        public void PreparedSetPieceLetsAnAvailableSpecialistRunToTheBall(int side, Restart restart,
            int x, int y, PlayerAttribute attribute)
        {
            var game = SetUpTakers(side, attribute);
            var nearby = game.Players[11 * side + 7];
            var specialist = game.Players[11 * side + 3];
            var dismissed = game.Players[11 * side + 8];
            nearby.X = x; nearby.Y = y; nearby.Boost(attribute, 9);
            specialist.X = x - specialist.Direction * 35000;
            specialist.Y = y == 34000 ? 15000 : 34000;
            specialist.Boost(attribute, 10);
            dismissed.Boost(attribute, 15);
            dismissed.Active = false;
            int start = specialist.X;
            game.Stop(side, restart, x, y);
            Assert.That(game.Events.Last().PlayerId, Is.EqualTo(specialist.PersonId));
            Assert.That(specialist.X, Is.EqualTo(start));
            int budget = restart == Restart.Penalty ? 440 : restart == Restart.Corner ? 490 : 340;
            for (int i = 0; i < budget; i++) game.Step();
            Assert.That(MatchMath.Distance(x, y, specialist), Is.LessThanOrEqualTo(680));
            game.Step();
            var kick = game.Events.Single(e => e.Kind is EventKind.Pass or EventKind.Shot);
            Assert.That(kick.PlayerId, Is.EqualTo(specialist.PersonId));
            Assert.That(kick.Restart, Is.EqualTo(restart));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void EqualCornerTakersKeepAllFiveAttackingLanesOccupied(int side, int edge)
        {
            var game = SetUpTakers(side, PlayerAttribute.Corners);
            int x = side == 0 ? 105000 : 0;
            var runner = game.Players[11 * side + 9];
            var support = game.Players[11 * side + 4];
            var farther = game.Players[11 * side + 1];
            runner.X = x; runner.Y = edge;
            support.X = x - support.Direction * 15000; support.Y = edge;
            farther.X = x - farther.Direction * 32000; farther.Y = edge;
            foreach (var p in new[] { runner, support, farther }) p.Boost(PlayerAttribute.Corners, 10);
            game.Stop(side, Restart.Corner, x, edge);
            Assert.That(game.Events.Last().PlayerId, Is.EqualTo(support.PersonId));
            var runs = game.Players.Skip(11 * side + 6).Take(5).ToArray();
            Assert.That(runs.Select(p => p.TargetY).Distinct().Count(), Is.EqualTo(5));
            Assert.That(runs.All(p => MatchMath.Distance(p.TargetX, p.TargetY, runner) > 9150), Is.True);
        }

        [TestCase(0, 77000, 34000)]
        [TestCase(0, 80000, 17000)]
        [TestCase(1, 28000, 34000)]
        [TestCase(1, 25000, 51000)]
        public void OutsideTheDirectShotAreaTheNearbyPasserCanStillRestart(int side, int x, int y)
        {
            var game = SetUpTakers(side, PlayerAttribute.FreeKicks);
            var nearby = game.Players[11 * side + 8];
            var far = game.Players[11 * side + 2];
            nearby.X = x; nearby.Y = y; nearby.Boost(PlayerAttribute.FreeKicks, 9);
            far.X = x - far.Direction * 35000;
            far.Boost(PlayerAttribute.FreeKicks, 10);
            game.Stop(side, Restart.DirectFreeKick, x, y);
            Assert.That(game.Events.Last().PlayerId, Is.EqualTo(nearby.PersonId));
        }
    }
}
