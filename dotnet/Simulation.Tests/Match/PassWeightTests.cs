using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void ASetPasserCanUseTheInsideOfTheFootUnderPressure()
        {
            var p = Game().Players[7];
            p.X = 34000; p.Y = 36000;
            p.FacingX = 1000; p.FacingY = 0;
            int MaxError(MatchAction action)
            {
                int error = 0;
                for (ulong seed = 0; seed < 100; seed++)
                {
                    var b = new MatchBall { X = p.X, Y = p.Y };
                    Kicking.Kick(b, p, action, p.X + 11500, p.Y, 85, PitchSurface.Dry,
                        false, Restart.None, new SimulationRandom(seed));
                    for (int tick = 0; tick < 60 && b.X < p.X + 11500; tick++)
                        BallPhysics.Step(b, PitchSurface.Dry);
                    Assert.That(b.X, Is.GreaterThanOrEqualTo(p.X + 11500));
                    error = Math.Max(error, Math.Abs(b.Y - p.Y));
                }
                return error;
            }
            int placed = MaxError(MatchAction.Foot);
            Assert.That(placed, Is.LessThan(850));
            Assert.That(placed, Is.LessThan(MaxError(MatchAction.Through)));
        }

        [Test]
        public void UnmarkedPlayerCanBringDownAHighSwitchWithHisChest()
        {
            var match = Game();
            match.SetScene(-1);
            var p = match.Players[7];
            p.X = p.TargetX = 44000; p.Y = p.TargetY = 5000; p.NextThink = 20;
            var b = match.Ball;
            b.Action = MatchAction.Switch; b.Age = 45; b.LastTouch = 4;
            b.X = p.X; b.Y = p.Y - 1000; b.Z = 2240; b.VZ = -360; b.VY = 610;
            match.Step();
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(b.Z, Is.EqualTo(110));
            Assert.That(b.Action, Is.EqualTo(MatchAction.Hold));
        }
    }
}
