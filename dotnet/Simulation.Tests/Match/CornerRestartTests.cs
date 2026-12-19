using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchEngine PrepareCorner(int side, int y, ulong seed = 979)
        {
            var match = Game(seed);
            int x = side == 0 ? 105000 : 0;
            var taker = match.Players[side * 11 + 4];
            taker.X = x; taker.Y = y;
            match.Stop(side, Restart.Corner, x, y, taker.Index);
            return match;
        }

        private static MatchEvent DeliverCorner(MatchEngine match)
        {
            while (match.Tick < 600)
            {
                match.Step();
                var last = match.Events.Last();
                if (last.Kind == EventKind.Pass && last.Restart == Restart.Corner)
                    return last;
            }
            throw new AssertionException("Die Ecke wurde nicht ausgeführt.");
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerMarkersStandGoalSideWithoutOverlappingTheirOpponents(int side, int y)
        {
            var match = PrepareCorner(side, y);
            for (int lane = 0; lane < 5; lane++)
            {
                var runner = match.Players[11 * side + lane + 6];
                var marker = match.Players[11 * (1 - side) + lane + 1];
                Assert.That(marker.TargetY, Is.EqualTo(runner.TargetY));
                Assert.That((marker.TargetX - runner.TargetX) * runner.Direction, Is.EqualTo(1150));
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CornerLanesMirrorAcrossThePitch(int side)
        {
            var top = PrepareCorner(side, 0);
            var bottom = PrepareCorner(side, 68000);
            foreach (var player in top.Players)
            {
                var mirrored = bottom.Players[player.Index];
                Assert.That(mirrored.TargetX, Is.EqualTo(player.TargetX));
                Assert.That(mirrored.TargetY + player.TargetY, Is.EqualTo(68000));
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CornerDeliveryKeepsTheSamePostAfterMirroring(int side)
        {
            var first = DeliverCorner(PrepareCorner(side, 0));
            var opposite = DeliverCorner(PrepareCorner(side, 68000));
            Assert.That(first.EndX, Is.EqualTo(opposite.EndX));
            Assert.That(first.EndY + opposite.EndY, Is.EqualTo(68000));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerTakerFacesIntoTheFieldAlongTheDelivery(int side, int y)
        {
            var match = PrepareCorner(side, y);
            var kick = DeliverCorner(match);
            var taker = match.Players[side * 11 + 4];
            int dx = kick.EndX - kick.X, dy = kick.EndY - kick.Y;
            int dot = dx * taker.FacingX + dy * taker.FacingY;
            Assert.That(dot, Is.GreaterThan(998 * MatchMath.Length(dx, dy)));
            Assert.That(taker.FacingX * taker.Direction, Is.Negative);
            Assert.That((34000 - y) * taker.FacingY, Is.Positive);
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerDeliveryIdentifiesTheTeammateClosestToTheIntendedLanding(int side, int y)
        {
            var match = PrepareCorner(side, y);
            var kick = DeliverCorner(match);
            var target = match.Players.Where(p => p.Active && !p.Keeper && p.Side == side && p.PersonId != kick.PlayerId)
                .OrderBy(p => MatchMath.Distance(kick.EndX, kick.EndY, p)).First();
            Assert.That(kick.TargetId, Is.EqualTo(target.PersonId));
            Assert.That(match.Players[side * 11 + 4].Receiver, Is.EqualTo(target.Index));
        }
    }
}
