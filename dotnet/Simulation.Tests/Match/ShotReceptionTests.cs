using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der Ball passiert den Spieler quer zur Blickrichtung. Ein
        // Körperblock und eine bewusste Annahme sind getrennte Kontakte.
        private MatchEngine PassingShot(int side, int age, int offset, bool seen,
            int speed = 500, int height = 110, MatchAction action = MatchAction.Shoot)
        {
            var game = Game(85);
            var defender = game.Players[side * 11 + 2];
            var shooter = game.Players[(1 - side) * 11 + 9];
            game.SetScene(shooter.Index);
            foreach (var p in game.Players)
            {
                p.Active = p == defender || p == shooter;
                p.NextThink = 30;
            }
            int dir = defender.Direction;
            defender.X = defender.TargetX = side == 0 ? 14500 : 90500;
            defender.Y = defender.TargetY = 34000;
            defender.FacingX = 0;
            defender.FacingY = 1000;
            defender.Boost(PlayerAttribute.FirstTouch, 20);
            defender.Reaction = 11;
            defender.Fatigue = 0;
            shooter.X = shooter.TargetX = defender.X + dir * 8500;
            shooter.Y = shooter.TargetY = defender.Y;
            var b = game.Ball;
            b.X = defender.X + dir * speed;
            b.Y = defender.Y + offset;
            b.Z = height;
            b.VX = -dir * speed;
            b.VY = b.VZ = 0;
            b.LastTouch = shooter.Index;
            b.Action = action;
            b.Age = age - 1;
            if (seen) defender.Vision.Ball.See(b.X, b.Y, b.VX, 0, 0);
            game.Step();
            return game;
        }

        [TestCase(0, 2, 740, true, false)]
        [TestCase(1, 2, 740, true, false)]
        [TestCase(0, 6, 740, false, false)]
        [TestCase(1, 6, 740, false, false)]
        [TestCase(0, 12, -740, false, false)]
        [TestCase(1, 12, -740, false, false)]
        [TestCase(0, 2, 310, true, true)]
        [TestCase(1, 2, 310, true, true)]
        [TestCase(0, 12, 740, true, true)]
        [TestCase(1, 12, 740, true, true)]
        [TestCase(0, 12, -740, true, true)]
        [TestCase(1, 12, -740, true, true)]
        public void ControllingAShotRequiresTimeAndSightJustLikeAPass(int side, int age, int offset,
            bool seen, bool control)
        {
            var pass = PassingShot(side, age, offset, seen, action: MatchAction.Foot);
            var shot = PassingShot(side, age, offset, seen);
            int expected = control ? side * 11 + 2 : -1;
            Assert.That(pass.Query().Owner, Is.EqualTo(expected));
            Assert.That(shot.Query().Owner, Is.EqualTo(expected));
            Assert.That(shot.Events.Any(e => e.Kind == EventKind.Recovery), Is.EqualTo(control));
            if (!control) Assert.That(shot.Ball.Action, Is.EqualTo(MatchAction.Shoot));
        }

        [TestCase(0, 2, false)]
        [TestCase(1, 2, false)]
        [TestCase(0, 12, true)]
        [TestCase(1, 12, true)]
        public void ReachingAcrossForAHighShotRequiresTimeToo(int side, int age, bool touched)
        {
            var game = PassingShot(side, age, 740, true, height: 1400);
            Assert.That(game.Ball.LastTouch == side * 11 + 2, Is.EqualTo(touched));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AnUnexpectedShotStillReboundsFromTheBody(int side)
        {
            var game = PassingShot(side, 1, 100, false, speed: 940);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(game.Ball.LastTouch, Is.EqualTo(side * 11 + 2));
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch), Is.True);
        }
    }
}
