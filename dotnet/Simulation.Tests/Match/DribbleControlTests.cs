using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 850)]
        [TestCase(1, 850)]
        [TestCase(0, 1100)]
        [TestCase(1, 1100)]
        public void AStretchedDribbleUnderPressureLeavesLessControlOverTheNextTouch(int side, int lead)
        {
            var p = Game().Players[11 * side + 10];
            p.FacingX = p.Direction * 1000; p.FacingY = 0;
            p.Speed = 200; p.VX = p.Direction * p.Speed;
            int Advance(int pressure)
            {
                var rng = new SimulationRandom(71);
                int result = 0;
                for (int i = 0; i < 128; i++)
                {
                    var ball = new MatchBall { X = p.X + lead * p.Direction, Y = p.Y };
                    Kicking.Kick(ball, p, MatchAction.Dribble, p.X + 6200 * p.Direction, p.Y,
                        pressure, PitchSurface.Dry, false, Restart.None, rng);
                    for (int j = 0; j < 5; j++) BallPhysics.Step(ball, PitchSurface.Dry);
                    result += (ball.X - p.X) * p.Direction;
                }
                return result / 128;
            }
            Assert.That(Advance(90), Is.GreaterThan(Advance(0) + 110));
        }

        [TestCase(0, 200)]
        [TestCase(1, 200)]
        [TestCase(0, 310)]
        [TestCase(1, 310)]
        public void ADribblerCanSustainAnUnopposedStraightRun(int side, int pace)
        {
            var match = Game(59);
            var p = match.Players[side * 11 + 10];
            foreach (var q in match.Players) q.Active = q == p;
            int sign = p.Direction;
            p.X = side == 0 ? 74000 : 31000;
            p.Y = p.TargetY = 34000;
            match.SetScene(p.Index);
            p.FacingX = 1000 * sign; p.FacingY = 0;
            p.Speed = pace; p.VX = pace * sign; p.VY = 0;
            p.TargetX = p.AimX = p.X + sign * 24000; p.AimY = p.Y;
            p.NextThink = 60;
            p.Action = MatchAction.Dribble;
            match.Ball.VX = pace * sign;
            var originalX = p.X;
            int minimum = int.MaxValue, maximum = int.MinValue;
            for (int i = 0; i < 45; i++)
            {
                match.Step();
                Assert.That(match.Query().Owner, Is.EqualTo(p.Index), $"Schritt {match.Tick}");
                int gap = sign * (match.Ball.X - p.X);
                minimum = Math.Min(minimum, gap);
                maximum = Math.Max(maximum, gap);
            }
            Assert.That(sign * (p.X - originalX), Is.GreaterThan(7500));
            Assert.That(maximum - minimum, Is.GreaterThan(100));
            Assert.That(match.Events.Count(e => e.Kind == EventKind.Touch), Is.EqualTo(9));
        }

        [TestCase(0, 200)]
        [TestCase(1, 200)]
        [TestCase(0, 330)]
        [TestCase(1, 330)]
        public void DribbleTouchAccountsForTheLeadAlreadyInFrontOfTheFoot(int side, int pace)
        {
            var p = Game().Players[11 * side + 10];
            p.FacingX = p.Direction * 1000; p.FacingY = 0;
            p.Speed = pace; p.VX = p.Direction * pace;
            int KickSpeed(int gap)
            {
                var ball = new MatchBall { X = p.X + gap * p.Direction, Y = p.Y };
                Kicking.Kick(ball, p, MatchAction.Dribble, p.X + 6400 * p.Direction, p.Y,
                    0, PitchSurface.Dry, false, Restart.None, new SimulationRandom(13));
                Assert.That(ball.X, Is.EqualTo(p.X + gap * p.Direction));
                return ball.VX * p.Direction;
            }
            Assert.That(KickSpeed(760), Is.InRange(1, KickSpeed(0) - 75));
        }
    }
}
