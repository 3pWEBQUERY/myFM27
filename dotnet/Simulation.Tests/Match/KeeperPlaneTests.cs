using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class KeeperPlaneTests
    {
        private static readonly Lazy<MatchFactory> Data = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        private static MatchPlayer Keeper(int direction)
        {
            var p = Data.Value.Create(44).Players[direction == 1 ? 0 : 11];
            p.X = direction == 1 ? 0 : MatchMath.LengthMm;
            p.Y = 34000;
            p.Boost(Reflexes, 12 - p.Skill(Reflexes));
            p.Boost(SavingPenalties, 10 - p.Skill(SavingPenalties));
            p.Boost(Anticipation, 8 - p.Skill(Anticipation));
            p.Boost(GoalPositioning, 10 - p.Skill(GoalPositioning));
            p.Fatigue = 0;
            p.Reaction = 9;
            return p;
        }

        // Sechs Schritte Reaktion, danach 206 mm pro Schritt. Im achten
        // Penalty-Schritt kommen zum Stand bis zu 412 mm seitlich dazu.
        private static MatchBall Shot(MatchPlayer p, int side, int extra, int past = 0) => new()
        {
            X = p.X - p.Direction * past, Y = p.Y + side * (210 + p.Profile.HeightCm + 260 + extra + past / 4),
            VX = -p.Direction * 1200, VY = side * 300, Z = 850, Age = 8, Action = MatchAction.Shoot
        };

        [TestCase(1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, 1)]
        [TestCase(-1, -1)]
        public void DiagonalPenaltyReachesTheGlovesOnTheLine(int direction, int side)
        {
            var p = Keeper(direction);
            var b = Shot(p, side, 390);
            var rng = new SimulationRandom(52);
            var expected = new SimulationRandom(rng.State);
            expected.NextInt(0, 1000);
            int y = b.Y;
            Assert.That(Keeping.TrySave(p, b, true, rng), Is.EqualTo(SaveResult.Parried));
            Assert.That((b.X, b.Y, b.Z), Is.EqualTo((p.X, y, 850)));
            Assert.That(rng.State, Is.EqualTo(expected.State));
            Assert.That(b.VX * direction, Is.Positive);
            Assert.That(BallPhysics.Step(b, PitchSurface.Dry), Is.EqualTo(BallExit.None));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void FreeKickUsesTheSamePlaneWithTheUsualPreparation(int direction)
        {
            var p = Keeper(direction);
            var b = Shot(p, direction, 550 - 260 + 1000);
            b.Age = 5;
            Assert.That(Keeping.CanReach(p, b, false, BallPhysics.Tick, 0, out var touch), Is.True);
            Assert.That(touch.X, Is.Zero);
            Assert.That(touch.Reach, Is.EqualTo(210 + p.Profile.HeightCm + 550 + 1030));
        }

        [TestCase(1, 1080, true)]
        [TestCase(-1, 1080, true)]
        [TestCase(1, 840, false)]
        [TestCase(-1, 840, false)]
        public void GoalLineEndsTheDiveAndTheContactUsesFlightHeight(int direction, int start, bool saved)
        {
            var p = Keeper(direction);
            var b = Shot(p, 1, 375, -start);
            b.VZ = 132;
            var path = new BallPhysics.Segment[BallPhysics.MaxSegments];
            var exit = BallPhysics.Step(b, PitchSurface.Dry, path, out int count);
            Assert.That(exit, Is.EqualTo(direction == 1 ? BallExit.LeftGoal : BallExit.RightGoal));
            var end = (b.X, b.Y, b.Z);
            var rng = new SimulationRandom(17);
            var state = rng.State;
            var result = Keeping.TrySave(p, b, true, rng, path.AsSpan(0, count));
            Assert.That(result != SaveResult.Miss, Is.EqualTo(saved));
            if (saved)
            {
                Assert.That(b.X, Is.EqualTo(p.X));
                Assert.That(b.Z, Is.EqualTo(850 + start / 10).Within(1));
            }
            else
            {
                Assert.That((b.X, b.Y, b.Z), Is.EqualTo(end));
                Assert.That(rng.State, Is.EqualTo(state));
            }
        }

        [TestCase(-240, 390)]
        [TestCase(0, 450)]
        [TestCase(720, 260)]
        public void NoContactOutsideTheSegmentOrBeyondReach(int past, int extra)
        {
            var p = Keeper(-1);
            p.X -= 1000;
            var b = Shot(p, 1, extra, past);
            Assert.That(Keeping.CanReach(p, b, true, BallPhysics.Tick / 4, 0, out _), Is.False);
        }

        [Test]
        public void EarlierReachableContactIsKept()
        {
            var p = Keeper(-1);
            var b = Shot(p, 1, 40);
            Assert.That(Keeping.CanReach(p, b, true, BallPhysics.Tick, 0, out var touch), Is.True);
            Assert.That(touch.X, Is.Negative);
            Assert.That(touch.Projection, Is.Positive);
        }
    }
}
