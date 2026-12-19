using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ShootingAlignmentTests
    {
        private static readonly Lazy<MatchFactory> Factory = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        private static (int Shot, int Run, MatchAction Choice, bool Ready, int Shield) Assess(
            int side, int offset, bool faceGoal, bool diagonal = false)
        {
            var game = Factory.Value.Create(42);
            var p = game.Players[side * 11 + 9];
            foreach (var q in game.Players) q.Active = q == p;
            int goal = side == 0 ? MatchMath.LengthMm : 0;
            p.X = goal - 2000 * p.Direction;
            p.Y = 34000 + offset;
            p.Role = 8;
            p.FacingX = 1000 * p.Direction;
            p.FacingY = 0;
            if (faceGoal)
                for (int step = 0; step < 8; step++) Motion.Face(p, goal, 34000);
            if (diagonal)
            {
                p.FacingX = p.Direction * 600;
                p.FacingY = 800;
            }
            game.SetScene(p.Index);
            new DecisionEngine(Factory.Value.RoleText).Think(p, game.Players, game.Ball, p.Index,
                side, new TeamPlan(), 1, 0, new SimulationRandom(1));
            return (p.Options[(int)MatchAction.Shoot], p.Options[(int)MatchAction.Dribble],
                p.Action, Motion.OpenForShot(p), p.Options[(int)MatchAction.Hold]);
        }

        [TestCase(0, -6200)]
        [TestCase(0, 6200)]
        [TestCase(1, -6200)]
        [TestCase(1, 6200)]
        public void FacingTheGoalFromTheSideCostsLessThanFacingDownThePitch(int side, int offset)
        {
            var ready = Assess(side, offset, true);
            var closed = Assess(side, offset, false);
            Assert.That(ready.Ready, Is.True);
            Assert.That(closed.Ready, Is.False);
            Assert.That(ready.Run, Is.EqualTo(closed.Run));
            Assert.That(ready.Shot, Is.GreaterThan(closed.Shot));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AChangeInGoalBearingDoesNotImproveShieldingAgainstAnEmptyField(int side)
        {
            var inside = Assess(side, -6200, false, diagonal: true);
            var outside = Assess(side, 6200, false, diagonal: true);
            Assert.That(inside.Ready, Is.True);
            Assert.That(outside.Ready, Is.False);
            Assert.That(inside.Shot, Is.GreaterThan(outside.Shot));
            Assert.That(outside.Shield, Is.EqualTo(inside.Shield));
        }

        [TestCase(-6200)]
        [TestCase(6200)]
        public void TurningTowardsTheGoalCanMakeTheShotTheBestChoice(int offset)
        {
            Assert.That(Assess(1, offset, true).Choice, Is.EqualTo(MatchAction.Shoot));
            Assert.That(Assess(1, offset, false).Choice, Is.EqualTo(MatchAction.Dribble));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void StraightAheadAndFacingTheGoalAgreeFromTheCentre(int side)
        {
            Assert.That(Assess(side, 0, true), Is.EqualTo(Assess(side, 0, false)));
        }
    }
}
