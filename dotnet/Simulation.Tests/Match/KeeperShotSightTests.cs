using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine KeeperWithFixedGaze(int side)
        {
            var game = side == 0 ? Data.Value.Create(137, 11, 10) : Data.Value.Create(137, 10, 11);
            game.SetSceneFlight(11 * (1 - side) + 9);
            var k = game.Players[side * 11];
            foreach (var p in game.Players) p.Active = p == k;
            k.NextThink = 40;
            k.Reaction = 11;
            k.Fatigue = 25;
            k.ViewCos = -368;
            k.X = k.TargetX = side == 0 ? 3000 : 102000;
            k.Y = k.TargetY = 34000;
            k.LookX = -k.Direction * 707;
            k.LookY = -707;
            k.Vision.Ball.See(96464, 31467, -144, -654, 0);
            k.Vision.BallAction = MatchAction.Cross;
            game.Ball.Action = MatchAction.Shoot;
            return game;
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(0, 2)]
        [TestCase(1, 2)]
        [TestCase(0, 8)]
        [TestCase(1, 8)]
        public void KeeperShotSightCountsOnlyTheTimeSinceTheFirstVisibleFlightStep(int side, int first)
        {
            // Diagonaler Kopfball nach einer Ecke. Zwischen zwei Entscheidungen
            // gelangt er im achten Schritt kurz ins Sichtfeld des Torhüters.
            var game = KeeperWithFixedGaze(side);
            var k = game.Players[side * 11];
            var b = game.Ball;
            int X(int x) => side == 0 ? 105000 - x : x;
            int sign = -k.Direction;
            k.X = X(102283); k.Y = 33484; k.TargetY = 32711;
            k.VX = -65 * sign; k.VY = -178; k.Speed = 170 + 4 * k.Skill(PlayerAttribute.GoalPositioning);
            b.X = X(95900); b.Y = 28893; b.Z = 2415;
            b.VX = 694 * sign; b.VY = 630; b.VZ = -125;
            Assert.That(Keeping.ReactionTime(k), Is.EqualTo(8));
            var visible = new List<int>();
            for (int step = 1; step <= 10; step++)
            {
                k.LookX = sign * (step <= 8 ? 382 : -67);
                k.LookY = step <= 8 ? 924 : -998;
                if (step == first && step < 8) { k.LookX = -1000 * sign; k.LookY = 0; }
                if (PitchVision.Visible(k, b.X, b.Y)) visible.Add(step);
                if (step == 10) Assert.That((b.X, b.Y, b.Z), Is.EqualTo((X(101825), 34263, 352)));
                game.Step();
            }
            TestContext.Progress.WriteLine($"Seite {side} · Sicht {string.Join(",", visible)} · Torhüter {k.X}/{k.Y} · Ball {b.X}/{b.Y}/{b.Z} · Eingriff {game.Events.Any(e => e.Kind == EventKind.Save)}");
            Assert.That((k.X, k.Y), Is.EqualTo((X(101969), 32624)));
            Assert.That(visible, Is.EqualTo(first < 8 ? new[] { first, 8 } : new[] { 8 }));
            bool sawRelease = first == 1;
            Assert.That(k.Vision.BallAction, Is.EqualTo(MatchAction.Cross));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.EqualTo(sawRelease));
            if (!sawRelease) Assert.That(b.Action, Is.EqualTo(MatchAction.Shoot));
        }

        [TestCase(0, 450, 800)]
        [TestCase(1, 450, 800)]
        [TestCase(0, 450, 1490)]
        [TestCase(1, 450, 1490)]
        [TestCase(0, 1100, 800)]
        [TestCase(1, 1100, 800)]
        public void KeeperShotSightDoesNotTurnABlindBodyBlockIntoAControlledSave(int side, int speed, int height)
        {
            var game = KeeperWithFixedGaze(side);
            var k = game.Players[side * 11];
            k.Boost(PlayerAttribute.Handling, 20);
            var b = game.Ball;
            b.X = k.X + 415 * k.Direction; b.Y = k.Y; b.Z = height;
            b.VX = -speed * k.Direction; b.VZ = 12;
            Assert.That(PitchVision.Visible(k, b.X, b.Y), Is.False);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.False);
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Touch), Is.EqualTo(1));
            Assert.That(b.LastTouch, Is.EqualTo(k.Index));
            Assert.That(b.VX * k.Direction, Is.Positive);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperShotSightStartsAgainWithTheNextRelease(int side)
        {
            var game = KeeperWithFixedGaze(side);
            var k = game.Players[side * 11];
            var b = game.Ball;
            b.X = k.X + 7200 * k.Direction; b.Y = k.Y; b.Z = 800;
            b.VX = -650 * k.Direction;
            for (int step = 0; step < 5; step++) game.Step();
            Assert.That(game.Events, Is.Empty);
            k.LookX = 1000 * k.Direction; k.LookY = 0;
            b.Age = 0;
            b.X = k.X + 650 * k.Direction; b.Z = 800;
            b.VX = -950 * k.Direction; b.VZ = 12;
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.True);
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 1)]
        [TestCase(1, 1)]
        public void KeeperShotSightAllowsControlOnlyWhenReactionFinishesByContact(int side, int past)
        {
            var game = KeeperWithFixedGaze(side);
            var k = game.Players[side * 11];
            var b = game.Ball;
            // Den ersten Schritt verpasst. Der Ball erreicht den Keeper genau
            // am Ende der Reaktionszeit oder einen Millimeter früher.
            b.Z = 800; b.VZ = 100; b.VX = -800 * k.Direction; b.Y = k.Y;
            var flight = new MatchBall { X = 52500, VX = 800, Z = b.Z, VZ = b.VZ };
            int ticks = Keeping.ReactionTime(k) + 1;
            for (int i = 0; i < ticks; i++) BallPhysics.Step(flight, PitchSurface.Dry);
            b.X = k.X + k.Direction * (flight.X - 52500 - past);
            game.Step();
            k.LookX = 1000 * k.Direction; k.LookY = 0;
            while (game.Tick < ticks) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.EqualTo(past == 0));
            if (past != 0) Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch), Is.True);
        }

        [TestCase(0, 1, 2300)]
        [TestCase(1, 1, 2300)]
        [TestCase(0, 2, 2300)]
        [TestCase(1, 2, 2300)]
        [TestCase(0, 2, 850)]
        [TestCase(1, 2, 850)]
        [TestCase(0, 0, 850)]
        [TestCase(1, 0, 850)]
        public void KeeperShotSightKeepsAVisibleStepBetweenDecisionsAfterTurningAway(int side, int first, int offset)
        {
            var game = KeeperWithFixedGaze(side);
            var k = game.Players[side * 11];
            var b = game.Ball;
            b.X = k.X + 17500 * k.Direction; b.Y = k.Y + offset; b.Z = 900;
            b.VX = -900 * k.Direction; b.VZ = 265;
            for (int step = 1; step <= 27 && b.Action == MatchAction.Shoot; step++)
            {
                bool visible = step == first;
                k.LookX = (visible ? 1000 : -707) * k.Direction;
                k.LookY = visible ? 0 : -707;
                game.Step();
            }
            Assert.That(k.Vision.Ball.SeenAt, Is.Zero);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Save), Is.EqualTo(first != 0));
        }
    }
}
