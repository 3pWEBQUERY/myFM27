using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Metrische Abstände der beiden zu weit entfernten Kontakte
        // und der körpernahen Gegenprobe aus dem Lauf mit 4E.
        [TestCase(0, 1, -707, false)]
        [TestCase(1, 1, -707, false)]
        [TestCase(0, 3, 756, false)]
        [TestCase(1, 3, 756, false)]
        [TestCase(0, 1, 310, true)]
        [TestCase(1, 1, 310, true)]
        [TestCase(0, 12, 756, true)]
        [TestCase(1, 12, 756, true)]
        public void HeaderAfterAClearanceNeedsTimeToAdjust(int side, int age, int offset, bool contact)
        {
            var match = HeaderAfterDeflection(side, age, offset);
            match.Step();
            var player = match.Players[side * 11 + 9];
            Assert.That(match.Ball.LastTouch == player.Index, Is.EqualTo(contact));
            Assert.That(match.Events.Any(e => e.Kind is EventKind.Shot or EventKind.Pass), Is.EqualTo(contact));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void RecentSightOfTheDeflectedBallMattersForAHeaderBehindThePlayer(int side, bool tracked)
        {
            var match = HeaderAfterDeflection(side, 15, -800);
            var p = match.Players[side * 11 + 9];
            if (tracked) p.Vision.Ball.See(match.Ball.X, match.Ball.Y, 0, 0, 0);
            match.Step();
            Assert.That(match.Ball.LastTouch == p.Index, Is.EqualTo(tracked));
        }

        [TestCase(13)]
        [TestCase(9)]
        public void KeeperMissDoesNotGiveAnotherPlayerTimeToReachAnUnexpectedCross(int other)
        {
            var match = CrossAtKeeper(700, 1750, other);
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(-1));
            Assert.That(match.Ball.LastTouch, Is.EqualTo(7));
            Assert.That(match.Events.Any(e => e.Kind is EventKind.Duel or EventKind.Shot or EventKind.Pass), Is.False);
        }

        private MatchEngine HeaderAfterDeflection(int side, int age, int offset)
        {
            var match = Game(85);
            match.SetScene(-1);
            var p = match.Players[side * 11 + 9];
            foreach (var q in match.Players) q.Active = q == p;
            p.X = p.TargetX = side == 0 ? 97500 : 7500;
            p.Y = p.TargetY = 34000;
            p.FacingX = 1000 * p.Direction;
            p.FacingY = 0;
            p.NextThink = 20;
            p.Reaction = 11;
            p.Boost(PlayerAttribute.Anticipation, 20);
            p.Boost(PlayerAttribute.Jumping, 20);
            var b = match.Ball;
            b.Age = age - 1;
            b.LastTouch = (1 - side) * 11 + 4;
            b.Action = MatchAction.Clear;
            b.VX = -520 * p.Direction;
            b.X = p.X + offset * p.Direction - b.VX;
            b.Y = p.Y;
            b.Z = 1650;
            b.VZ = 120;
            return match;
        }
    }
}
