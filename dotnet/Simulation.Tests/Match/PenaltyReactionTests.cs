using System;
using System.Linq;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static MatchEngine TakeSpotKick(int side, int skill = 12)
        {
            var game = PreparePenaltyLineup(side);
            var taker = game.Players[11 * side + 9];
            taker.Boost(Penalties, skill - taker.Skill(Penalties));
            while (game.Tick < 700 && !game.Events.Any(e => e.Kind == EventKind.Shot)) game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Restart, Is.EqualTo(Restart.Penalty));
            return game;
        }

        private static void SetPenaltyReflexes(MatchPlayer p, int reflexes)
        {
            p.Fatigue = 0;
            p.Boost(Concentration, 20 - p.Skill(Concentration));
            p.Boost(Anticipation, 20 - p.Skill(Anticipation));
            p.Boost(Reflexes, reflexes - p.Skill(Reflexes));
        }

        [TestCase(0, -1, 20, 2)]
        [TestCase(0, 1, 20, 2)]
        [TestCase(1, -1, 20, 2)]
        [TestCase(1, 1, 20, 2)]
        [TestCase(0, -1, 8, 5)]
        [TestCase(0, 1, 8, 5)]
        [TestCase(1, -1, 8, 5)]
        [TestCase(1, 1, 8, 5)]
        public void PenaltyReactionFollowsObservedFlightOnlyAfterReflexDelay(int side, int sign, int reflexes, int delay)
        {
            var game = TakeSpotKick(side);
            var keeper = game.Players[11 * (1 - side)];
            SetPenaltyReflexes(keeper, reflexes);
            // Der Schütze schaut absichtlich auf die andere Seite.
            game.Players[11 * side + 9].AimY = 34000 - sign * 2100;
            int x = side == 0 ? 105000 : 0;
            game.Ball.VX = -keeper.Direction * 1200;
            game.Ball.VY = sign * 280;
            game.Ball.Spin = 0;
            for (int i = 0; i < delay; i++)
            {
                game.Step();
                Assert.That((keeper.X, keeper.Y), Is.EqualTo((x, 34000)), $"Flugschritt {i + 1}");
            }
            game.Step();
            Assert.That(keeper.VX, Is.Zero);
            Assert.That(keeper.VY * sign, Is.InRange(1, Motion.AccelerationLimit(keeper)));
            Assert.That((keeper.TargetY - 34000) * sign, Is.InRange(2400, 2700));
            Assert.That(keeper.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PenaltyReactionDoesNotChaseAReboundAwayFromGoalAsAShot(int side)
        {
            var game = TakeSpotKick(side);
            var keeper = game.Players[11 * (1 - side)];
            SetPenaltyReflexes(keeper, 20);
            game.Step();
            game.Step();
            game.Ball.VX = 1200 * keeper.Direction;
            game.Ball.VY = 1000;
            game.Step();
            Assert.That(keeper.TargetY, Is.EqualTo(34000));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PenaltyReactionMorePreciseTakerCanAimFartherFromTheCentre(int side)
        {
            int Aim(int skill) => TakeSpotKick(side, skill).Events.Single(e => e.Kind == EventKind.Shot).EndY - 34000;
            int careful = Aim(1), bold = Aim(20);
            Assert.That(Math.Sign(careful), Is.EqualTo(Math.Sign(bold)));
            Assert.That(Math.Abs(bold), Is.GreaterThan(Math.Abs(careful)));
            Assert.That(Math.Abs(bold), Is.LessThanOrEqualTo(3200));
        }

        [TestCase(20, -1)]
        [TestCase(20, 1)]
        [TestCase(4, -1)]
        [TestCase(4, 1)]
        public void PenaltyReactionShootoutClearsPreviousDelayAndUsesTheSameFirstStep(int oldDelay, int sign)
        {
            var game = Game(426);
            for (ulong seed = 426; seed < 458; seed++)
            {
                if (seed > 426) game = Game(seed);
                foreach (var p in game.Players.Where(p => p.Keeper))
                {
                    SetPenaltyReflexes(p, 20);
                    p.Reaction = oldDelay;
                    p.NextThink = 99;
                }
                game.BeginShootout();
                game.Step();
                if (sign * game.Ball.VY > 160 && game.Ball.Spin == 0) break;
            }
            Assert.That(sign * game.Ball.VY, Is.GreaterThan(160));
            Assert.That(game.Ball.Spin, Is.Zero);
            var keeper = game.Players[11 * (1 - game.Ball.LastTouch / 11)];
            Assert.That(keeper.Reaction, Is.EqualTo(4));
            Assert.That(keeper.Vision.Ball.SeenAt, Is.EqualTo(game.Tick));
            Assert.That((keeper.X, keeper.Y), Is.EqualTo((105000, 34000)));
            game.Step();
            Assert.That(keeper.Y, Is.EqualTo(34000));
            game.Step();
            Assert.That(keeper.VY * sign, Is.InRange(1, Motion.AccelerationLimit(keeper)));
            Assert.That(keeper.Distance, Is.Zero, "Die Laufstatistik endet vor dem Elfmeterschiessen.");
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PenaltyReactionAHiddenBallDoesNotRevealTheSide(int side)
        {
            var game = TakeSpotKick(side);
            var keeper = game.Players[11 * (1 - side)];
            SetPenaltyReflexes(keeper, 20);
            keeper.FacingX = -1000 * keeper.Direction;
            keeper.FacingY = 0;
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(keeper.Vision.Ball.Known, Is.False);
            Assert.That(keeper.Y, Is.EqualTo(34000));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PenaltyReactionFatigueDelaysTheFirstStep(int side)
        {
            var game = TakeSpotKick(side);
            var keeper = game.Players[11 * (1 - side)];
            SetPenaltyReflexes(keeper, 20);
            keeper.Fatigue = 25;
            game.Ball.VX = -1200 * keeper.Direction;
            game.Ball.VY = 200;
            game.Ball.Spin = 0;
            for (int i = 0; i < 3; i++) game.Step();
            Assert.That(keeper.Y, Is.EqualTo(34000));
            game.Step();
            Assert.That(keeper.Y, Is.GreaterThan(34000));
        }

        [Test]
        public void PenaltyReactionShootoutTakerUsesTheSameSafetyMargin()
        {
            int Aim(int skill)
            {
                var game = Game(426);
                foreach (var p in game.Players)
                    if (!p.Keeper) p.Boost(Penalties, skill - p.Skill(Penalties));
                game.BeginShootout();
                game.Step();
                return Math.Abs(game.Players[game.Ball.LastTouch].AimY - 34000);
            }
            Assert.That(Aim(20), Is.GreaterThan(Aim(1)));
        }
    }
}
