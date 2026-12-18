using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (int Depth, int Width, int Speed) KeeperAfterLosingSight(int side, MatchAction observed,
            int age, int elapsed, bool changed = false)
        {
            var game = Game(84);
            game.SetScene(-1);
            var k = game.Players[side * 11];
            foreach (var p in game.Players) p.Active = p == k;
            int goal = side == 0 ? 0 : 105000;
            int sign = k.Direction;
            k.X = k.TargetX = goal + sign * 2200;
            k.Y = k.TargetY = 34000;
            k.FacingX = sign * 1000; k.FacingY = 0;
            var b = game.Ball;
            b.Action = observed;
            b.Age = age;
            bool cross = observed == MatchAction.Cross;
            b.X = goal + sign * (cross ? 3200 : 9000);
            b.Y = 34000;
            b.Z = cross ? 3000 : 900;
            b.VX = sign * (cross ? -100 : -600);
            b.VY = 100;
            b.VZ = cross ? -200 : 0;
            k.Vision.Observe(k, game.Players, b, -1, 1 - side, 0);
            Assert.That(k.Vision.Ball.Known, Is.True);
            k.FacingX = -sign * 1000;
            k.NextThink = elapsed;
            // Beide tatsächlichen Flugbahnen bleiben ausser Sicht.
            b.X = 52500;
            if (changed)
            {
                b.Action = MatchAction.Foot;
                b.Age = 0; b.Z = 110; b.VZ = 0;
                b.VX = sign * 150; b.VY = -150;
            }
            for (int tick = 0; tick < elapsed; tick++) game.Step();
            Assert.That(k.Vision.Ball.Known, Is.True);
            Assert.That(k.Vision.Ball.SeenAt, Is.Zero);
            return ((k.TargetX - goal) * sign, k.TargetY - 34000, k.Speed);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperMemoryTracksTheDescendingCrossOnce(int side)
        {
            // Nach vier Schritten liegt der Ball schon unter der Fanghöhe.
            // Vom letzten sichtbaren Ort aus wären vier weitere Schritte falsch.
            var target = KeeperAfterLosingSight(side, MatchAction.Cross, 12, 4);
            Assert.That((target.Depth, target.Width), Is.EqualTo((2800, 400)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperMemoryCountsShotAgeFromTheLastSighting(int side)
        {
            var early = KeeperAfterLosingSight(side, MatchAction.Shoot, 1, 2);
            var ready = KeeperAfterLosingSight(side, MatchAction.Shoot, 2, 2);
            Assert.That(early.Depth, Is.Not.EqualTo(2200));
            Assert.That((ready.Depth, ready.Width), Is.EqualTo((2200, 1100)));
        }

        [TestCase(0, MatchAction.Cross)]
        [TestCase(1, MatchAction.Cross)]
        [TestCase(0, MatchAction.Shoot)]
        [TestCase(1, MatchAction.Shoot)]
        public void KeeperMemoryDoesNotFollowAHiddenChangeOfAction(int side, MatchAction action)
        {
            Assert.That(KeeperAfterLosingSight(side, action, 8, 3, true),
                Is.EqualTo(KeeperAfterLosingSight(side, action, 8, 3)));
        }
    }
}
