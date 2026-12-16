using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static (MatchAction action, int y, int value) ChooseShot(int side, int blocked,
            ulong seed, bool turned = false, bool both = false, int lateralSpeed = 0, bool keeper = false, bool central = false)
        {
            var game = Data.Value.Create(seed);
            var player = game.Players[side * 11 + 9];
            var defender = game.Players[(1 - side) * 11 + (keeper ? 0 : 3)];
            var second = game.Players[(1 - side) * 11 + 4];
            foreach (var q in game.Players)
                q.Active = q == player || ((blocked != 0 || central || lateralSpeed != 0) && q == defender) || (both && q == second);
            int sign = player.Direction;
            player.Role = 8;
            player.X = side == 0 ? 95000 : 10000;
            player.Y = 34000;
            player.FacingX = (turned ? -1000 : 1000) * sign;
            player.FacingY = 0;
            player.Boost(PlayerAttribute.Decisions, 20);
            defender.X = second.X = player.X + sign * 6000;
            defender.Y = player.Y + 1560 * blocked;
            defender.VY = lateralSpeed;
            second.Y = player.Y - 1560 * blocked;
            game.SetScene(player.Index);
            var engine = new DecisionEngine(Data.Value.RoleText);
            engine.Think(player, game.Players, game.Ball, player.Index, side,
                new TeamPlan(), 1, 0, new SimulationRandom(seed));
            return (player.Action, player.AimY, player.Options[(int)MatchAction.Shoot]);
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void AFreeOppositeCornerPreservesTheOptionToShoot(int side, int run)
        {
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var still = ChooseShot(side, 0, seed, central: true);
                var moving = ChooseShot(side, 0, seed, lateralSpeed: run * 300);
                Assert.That(moving.value, Is.EqualTo(still.value));
            }
        }

        [TestCase(0, -1, true)]
        [TestCase(0, 1, true)]
        [TestCase(1, -1, true)]
        [TestCase(1, 1, true)]
        [TestCase(0, -1, false)]
        [TestCase(0, 1, false)]
        [TestCase(1, -1, false)]
        [TestCase(1, 1, false)]
        public void ShotAvoidsTheLaneAnObservedOpponentIsRunningInto(int side, int run, bool keeper)
        {
            int away = 0;
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var choice = ChooseShot(side, 0, seed, lateralSpeed: run * 300, keeper: keeper);
                Assert.That(choice.action, Is.EqualTo(MatchAction.Shoot));
                if (Math.Sign(choice.y - 34000) == -run) away++;
            }
            TestContext.Progress.WriteLine($"Querbewegung {side}/{run}/{keeper} · {away} von 16 in die freie Ecke");
            Assert.That(away, Is.EqualTo(16));
        }

        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        public void UnseenLateralMotionCannotChangeShotSelection(int side, bool keeper)
        {
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var l = ChooseShot(side, 0, seed, turned: true, lateralSpeed: -300, keeper: keeper);
                var r = ChooseShot(side, 0, seed, turned: true, lateralSpeed: 300, keeper: keeper);
                Assert.That(l, Is.EqualTo(r));
            }
        }

        [TestCase(0, -1)]
        [TestCase(0, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 1)]
        public void OpenShotLaneCanBeUsedWhenTheOtherCornerIsVisiblyBlocked(int side, int blocked)
        {
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var choice = ChooseShot(side, blocked, seed);
                Assert.That(choice.action, Is.EqualTo(MatchAction.Shoot), $"Startwert {seed}");
                Assert.That(Math.Sign(choice.y - 34000), Is.EqualTo(-blocked));
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TwoObservedBlocksStillReduceTheShotValue(int side)
        {
            var noBlock = ChooseShot(side, 0, 7);
            var left = ChooseShot(side, -1, 7);
            var right = ChooseShot(side, 1, 7);
            var both = ChooseShot(side, 1, 7, both: true);
            Assert.That(both.value, Is.LessThan(Math.Min(left.value, right.value)));
            Assert.That(Math.Max(left.value, right.value), Is.LessThan(noBlock.value));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void UnseenShotBlockCannotRevealTheOtherCorner(int side)
        {
            for (ulong seed = 1; seed <= 8; seed++)
            {
                var clear = ChooseShot(side, 0, seed, turned: true);
                Assert.That(ChooseShot(side, 1, seed, turned: true), Is.EqualTo(clear));
                Assert.That(ChooseShot(side, -1, seed, turned: true), Is.EqualTo(clear));
            }
        }
    }
}
