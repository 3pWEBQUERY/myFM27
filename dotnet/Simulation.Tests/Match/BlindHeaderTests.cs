using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void UnseenClearanceBehindTheHeadReboundsWithoutStartingAnAttack(int side, bool stale)
        {
            var game = HeaderAfterDeflection(side, 12, -200);
            var p = game.Players[side * 11 + 9];
            var b = game.Ball;
            b.VZ = 28;
            if (stale)
                p.Vision.Ball.See(b.X, b.Y, -b.VX, 0, game.Tick - b.Age);

            game.Step();

            Assert.That(game.Events.Select(e => e.Kind), Is.EqualTo(new[] { EventKind.Touch }));
            Assert.That(game.Events.Single().Success, Is.False);
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(b.LastTouch, Is.EqualTo(p.Index));
            Assert.That(b.Age, Is.Zero);
            Assert.That(b.VX * p.Direction, Is.Positive.And.LessThan(520));
            Assert.That((b.X - p.X) * p.Direction, Is.Positive);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void UnseenClearanceThatMissesTheHeadStaysInFlight(int side)
        {
            var game = HeaderAfterDeflection(side, 12, -200);
            var b = game.Ball;
            b.VZ = 28;
            b.Y += 300;
            int prior = b.LastTouch;

            game.Step();

            Assert.That(game.Events, Is.Empty);
            Assert.That(b.LastTouch, Is.EqualTo(prior));
            Assert.That(b.Age, Is.EqualTo(12));
            Assert.That(b.VX * game.Players[side * 11 + 9].Direction, Is.Negative);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void SeeingTheNewFlightAllowsADirectedHeaderBehindTheBody(int side)
        {
            var game = HeaderAfterDeflection(side, 12, -200);
            var p = game.Players[side * 11 + 9];
            var b = game.Ball;
            b.VZ = 28;
            p.Vision.Ball.See(b.X, b.Y, b.VX, b.VY, game.Tick);

            game.Step();

            Assert.That(b.LastTouch, Is.EqualTo(p.Index));
            Assert.That(game.Events.Any(e => e.Kind is EventKind.Shot or EventKind.Pass), Is.True);
        }
    }
}
