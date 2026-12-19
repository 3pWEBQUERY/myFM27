using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (MatchEngine Next, int Target) NewCornerFixture(int previousSide, int side, int edge,
            bool shortLast = false, int passing = 50)
        {
            var first = PrepareCorner(previousSide, edge);
            int runner = DeliverCorner(first).TargetId;
            if (shortLast)
                Assert.That(TakeAnotherCorner(first, previousSide, edge, 4).Action, Is.EqualTo(MatchAction.Foot));
            var memory = TacticalHistory.Capture(previousSide + 1, first.Players.Skip(previousSide * 11).Take(11));
            var setup = side == previousSide ? new MatchSetup(979) : new MatchSetup(979, 2, 1);
            if (side == 0) setup.HomeHistory = TacticalHistory.Parse(memory.ToString());
            else setup.AwayHistory = TacticalHistory.Parse(memory.ToString());
            (side == 0 ? setup.Home : setup.Away).Passing = passing;
            return (Data.Value.Create(setup), runner);
        }

        [TestCase(0, 0, 0)]
        [TestCase(0, 1, 0)]
        [TestCase(0, 0, 68000)]
        [TestCase(0, 1, 68000)]
        [TestCase(1, 0, 0)]
        [TestCase(1, 1, 0)]
        [TestCase(1, 0, 68000)]
        [TestCase(1, 1, 68000)]
        public void CornerHistoryRecognisesTheMarkedRunnerAcrossFixtures(int previousSide, int side, int edge)
        {
            var (next, runner) = NewCornerFixture(previousSide, side, edge);
            var replay = MatchEngine.Replay(Data.Value, next.Record());
            var kick = TakeAnotherCorner(next, side, edge, 4);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(kick.TargetId, Is.Positive.And.Not.EqualTo(runner));
            Assert.That(TakeAnotherCorner(replay, side, edge, 4), Is.EqualTo(kick));
            Assert.That(TakeAnotherCorner(next, side, edge, 4).Action, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CornerHistoryChecksCurrentMarkingAndTheOutlet(int side)
        {
            var (next, runner) = NewCornerFixture(side, side, 0);
            var target = next.Players.Single(p => p.PersonId == runner);
            var free = TakeAnotherCorner(next, side, 0, 4, () =>
            {
                foreach (var q in next.Players.Where(q => q.Side != side &&
                    MatchMath.Distance(target.X, target.Y, q) < 3000)) q.X = 52500;
            });
            Assert.That(free.Action, Is.EqualTo(MatchAction.Cross));

            var closed = NewCornerFixture(side, side, 0).Next;
            var kick = TakeAnotherCorner(closed, side, 0, 4, () =>
            {
                var blocker = closed.Players[(1 - side) * 11 + 6];
                blocker.X = side == 0 ? 97500 : 7500;
                blocker.Y = 7000;
            });
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CornerHistoryDoesNotAssumeAShortCornerOrAnAbsentRunner(int side)
        {
            var (afterShort, _) = NewCornerFixture(side, side, 0, shortLast: true);
            Assert.That(TakeAnotherCorner(afterShort, side, 0, 4).Action, Is.EqualTo(MatchAction.Cross));
            var (other, _) = NewCornerFixture(side, side, 0);
            Assert.That(TakeAnotherCorner(other, side, 0, 3).Action, Is.EqualTo(MatchAction.Cross));
            var (absent, id) = NewCornerFixture(side, side, 0);
            absent.Players.Single(p => p.PersonId == id).Active = false;
            Assert.That(TakeAnotherCorner(absent, side, 0, 4).Action, Is.EqualTo(MatchAction.Cross));
            var (direct, _) = NewCornerFixture(side, side, 0, passing: 75);
            Assert.That(TakeAnotherCorner(direct, side, 0, 4).Action, Is.EqualTo(MatchAction.Cross));
        }

        [Test]
        public void CornerHistoryDoesNotSurviveAMatchWithoutADelivery()
        {
            var (next, _) = NewCornerFixture(0, 0, 0);
            var forgotten = TacticalHistory.Capture(1, next.Players.Take(11));
            var third = Data.Value.Create(new MatchSetup(979) { HomeHistory = forgotten });
            Assert.That(TakeAnotherCorner(third, 0, 0, 4).Action, Is.EqualTo(MatchAction.Cross));
        }

        [Test]
        public void CornerHistoryRejectsEmptyUnknownAndSelfTargets()
        {
            var first = PrepareCorner(0, 0);
            var kick = DeliverCorner(first);
            var text = TacticalHistory.Capture(1, first.Players.Take(11)).ToString();
            var bytes = Convert.FromBase64String(text);
            Assert.That(bytes[0], Is.EqualTo(2));
            Assert.That(bytes[5], Is.EqualTo(1));
            Assert.That(bytes[10], Is.EqualTo(8));
            Assert.That(System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(11)), Is.EqualTo(kick.TargetId));
            foreach (int target in new[] { -1, 0, kick.PlayerId })
            {
                System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(11), target);
                Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(Convert.ToBase64String(bytes)));
            }
            bytes = Convert.FromBase64String(text);
            bytes[0] = 1;
            Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(Convert.ToBase64String(bytes)));
            bytes = Convert.FromBase64String(FirstPass().ToString());
            bytes[0] = 2;
            Assert.Throws<ArgumentException>(() => TacticalHistory.Parse(Convert.ToBase64String(bytes)));
        }
    }
}
