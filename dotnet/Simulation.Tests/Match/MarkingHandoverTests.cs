using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der Gegenspieler in der Zonenmitte steht schon in Reichweite des
        // Nebenmanns. Ein zweiter Angreifer startet auf der freien Seite.
        private MatchPlayer DefendPair(int side, int wing = 1, byte coordination = 20, bool free = false,
            Action<MatchPlayer, MatchPlayer, MatchPlayer, MatchPlayer, MatchPlayer[]>? change = null)
        {
            var game = Game();
            int home = 11 * side, away = 11 - home;
            foreach (var player in game.Players) player.Active = false;
            MatchPlayer Place(int index, int depth, int offset)
            {
                var player = game.Players[index];
                player.Active = true;
                player.X = side == 0 ? depth : 105000 - depth;
                player.Y = 34000 + wing * offset;
                player.FacingX = 1000 * player.Direction;
                player.FacingY = 0;
                return player;
            }
            var p = Place(home + 3, 22000, 2700);
            p.BaseX = side == 0 ? 27000 : 78000;
            p.BaseY = 34000;
            p.DefRole = 10;
            var mate = Place(home + 2, 23870, 0);
            var runner = Place(away + 9, 24870, 0);
            var other = Place(away + 8, 23450, 2900);
            var carrier = Place(away + 6, 44000, 0);
            game.SetScene(carrier.Index);
            p.Mark = runner.Index;
            p.Partnership[2] = coordination;
            change?.Invoke(p, mate, runner, other, game.Players);
            int owner = free ? -1 : carrier.Index;
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball, owner,
                1 - side, new TeamPlan(), 20, 0, new SimulationRandom(42));
            Assert.That(p.Vision.Owner, Is.EqualTo(owner));
            return p;
        }

        [TestCase(0, -1)]
        [TestCase(0, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 1)]
        public void MarkingHandoverCoversTheSecondRunWithATrustedPartner(int side, int wing)
        {
            int away = (1 - side) * 11;
            var cold = DefendPair(side, wing, 0);
            var trained = DefendPair(side, wing);
            Assert.That(cold.Mark, Is.EqualTo(away + 9));
            Assert.That(trained.Mark, Is.EqualTo(away + 8));
            Assert.That((trained.TargetY - cold.TargetY) * wing, Is.Positive);
            Assert.That((trained.Vision.Contacts[trained.Mark].X - trained.TargetX) * trained.Direction, Is.Positive);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void MarkingHandoverNeedsAHigherLevelOfCoordinationForALargerDetour(int side)
        {
            int away = (1 - side) * 11;
            Assert.That(DefendPair(side, coordination: 10).Mark, Is.EqualTo(away + 9));
            var close = DefendPair(side, coordination: 10, change: (p, mate, runner, other, all) =>
            {
                p.Mark = -1;
                other.X = runner.X;
                other.Y = 36300;
            });
            Assert.That(close.Mark, Is.EqualTo(away + 8));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void MarkingHandoverDoesNotLeaveAPlayerWithoutAnAlternative(int side)
        {
            var p = DefendPair(side, change: (_, _, _, other, _) => other.Active = false);
            Assert.That(p.Mark, Is.EqualTo((1 - side) * 11 + 9));
        }

        [TestCase(0, 500, 0)]
        [TestCase(1, 500, 0)]
        [TestCase(0, -1000, 300)]
        [TestCase(1, -1000, -300)]
        [TestCase(0, -1800, 0)]
        [TestCase(1, -1800, 0)]
        public void MarkingHandoverRequiresSustainedGoalSideCover(int side, int gap, int speed)
        {
            var p = DefendPair(side, change: (p, mate, runner, _, _) =>
            {
                mate.X = runner.X + p.Direction * gap;
                mate.VX = p.Direction * speed;
            });
            Assert.That(p.Mark, Is.EqualTo((1 - side) * 11 + 9));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void MarkingHandoverDoesNotDoubleMarkASecondPlayer(int side)
        {
            var p = DefendPair(side, change: (p, _, _, other, all) =>
            {
                var cover = all[side * 11 + 4];
                cover.Active = true;
                cover.X = other.X - p.Direction * 750;
                cover.Y = other.Y;
            });
            Assert.That(p.Mark, Is.EqualTo((1 - side) * 11 + 9));
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 1)]
        [TestCase(1, 2)]
        public void MarkingHandoverRequiresFreshSightOfBothRunnersAndThePartner(int side, int hidden)
        {
            var p = DefendPair(side, change: (p, mate, runner, other, _) =>
            {
                var q = hidden == 0 ? mate : hidden == 1 ? runner : other;
                p.Vision.Contacts[q.Index].See(q.X, q.Y, 0, 0, 19);
                q.X = p.X - p.Direction * 5000;
            });
            var index = hidden == 0 ? side * 11 + 2 : (1 - side) * 11 + (hidden == 1 ? 9 : 8);
            Assert.That(p.Vision.Contacts[index].Known, Is.True);
            Assert.That(p.Vision.Contacts[index].SeenAt, Is.EqualTo(19));
            Assert.That(p.Mark, Is.EqualTo((1 - side) * 11 + 9));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void MarkingHandoverLeavesTheFreeBallAndTheGoalkeeperToTheirOwnRules(int side)
        {
            int first = side * 11;
            var p = DefendPair(side, change: (p, mate, _, _, all) =>
            {
                var keeper = all[first];
                keeper.Active = true;
                keeper.X = mate.X;
                keeper.Y = mate.Y;
                p.Partnership[0] = 20;
                mate.Active = false;
            });
            int runner = 11 - first + 9;
            Assert.That(p.Mark, Is.EqualTo(runner));
            Assert.That(DefendPair(side, free: true).Mark, Is.EqualTo(runner));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void MarkingHandoverKeepsTheOriginalZoneLimit(int side)
        {
            var p = DefendPair(side, change: (p, _, _, other, _) => p.Y = other.Y = 48000);
            Assert.That(p.Mark, Is.EqualTo((1 - side) * 11 + 9));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void MarkingHandoverKeepsTheCloserDefenderOnTheFirstRunner(int side)
        {
            var p = DefendPair(side, change: (p, _, runner, other, _) =>
            {
                p.X = runner.X - p.Direction * 850;
                p.Y = runner.Y;
                other.X = p.X + p.Direction * 150;
                other.Y = p.Y + 750;
            });
            Assert.That(p.Mark, Is.EqualTo((1 - side) * 11 + 9));
        }
    }
}
