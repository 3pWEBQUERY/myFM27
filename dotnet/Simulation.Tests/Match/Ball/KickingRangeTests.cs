using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class KickingRangeTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private MatchPlayer Player() => new MatchPlayer(7,
            PlayerProfile.Generate(new SimulationRandom(99), Position.CentralMidfield, 105, 26, rules))
            { Fatigue = 12, X = 18000, Y = 13000, FacingX = 800, FacingY = 600 };

        [TestCase(12000, PitchSurface.Dry)]
        [TestCase(24000, PitchSurface.Wet)]
        [TestCase(38000, PitchSurface.Poor)]
        public void UncontestedDiagonalPassReachesAPracticalReceivingDistance(int distance, PitchSurface surface)
        {
            var actor = Player();
            int tx = actor.X + distance * 4 / 5, ty = actor.Y + distance * 3 / 5;
            var rng = new SimulationRandom(1258);
            int reached = 0, controlled = 0;
            for (int i = 0; i < 250; i++)
            {
                var ball = new MatchBall { X = actor.X, Y = actor.Y };
                Kicking.Kick(ball, actor, MatchAction.Foot, tx, ty, 0, surface, false, Restart.None, rng);
                for (int step = 0; step < distance / 400; step++)
                {
                    BallPhysics.Step(ball, surface);
                    if (MatchMath.Length(ball.X - actor.X, ball.Y - actor.Y) >= distance - 800) reached++;
                    else continue;
                    if (MatchMath.Length(ball.X - tx, ball.Y - ty) <= 1350 && ball.Z == 110)
                        controlled++;
                    break;
                }
            }
            TestContext.Progress.WriteLine($"Freies Zuspiel {distance} mm, {surface}, {reached}/250 in Reichweite, {controlled}/250 kontrollierbar.");
            Assert.That(reached, Is.GreaterThanOrEqualTo(225));
            Assert.That(controlled, Is.GreaterThanOrEqualTo(180));
        }

        [Test]
        public void PlacedPenaltyIsMoreAccurateThanOpenPlayAndRespondsToSkill()
        {
            var player = Player();
            player.FacingX = 1000;
            player.FacingY = 0;
            int open = OnTarget(player, 11000, Restart.None);
            int penalty = OnTarget(player, 11000, Restart.Penalty);
            player.Boost(PlayerAttribute.Penalties, -6);
            int weaker = OnTarget(player, 11000, Restart.Penalty);
            TestContext.Progress.WriteLine($"Torrahmen ohne Torhüter von 500 Versuchen · frei {open}, Strafstoss {penalty}, schwächere Ausführung {weaker}.");
            Assert.That(penalty, Is.GreaterThan(open));
            Assert.That(penalty, Is.GreaterThan(weaker));
        }

        [Test]
        public void LongShotRequiresGreaterPrecisionThanAChanceInsideTheBox()
        {
            var player = Player();
            player.FacingX = 1000;
            player.FacingY = 0;
            int near = OnTarget(player, 11000, Restart.None);
            int far = OnTarget(player, 27000, Restart.None);
            TestContext.Progress.WriteLine($"Torrahmen ohne Torhüter von 500 Versuchen · aus 11 m {near}, aus 27 m {far}.");
            Assert.That(far * 2, Is.LessThan(near));
        }

        private static int OnTarget(MatchPlayer actor, int distance, Restart restart)
        {
            var rng = new SimulationRandom(8312);
            actor.X = 105000 - distance;
            actor.Y = 34000;
            int onTarget = 0;
            for (int i = 0; i < 500; i++)
            {
                var ball = new MatchBall { X = actor.X, Y = actor.Y };
                Kicking.Kick(ball, actor, MatchAction.Shoot, 105000, 36600, 0, PitchSurface.Dry, false, restart, rng);
                for (int tick = 0; tick < 120; tick++)
                {
                    var exit = BallPhysics.Step(ball, PitchSurface.Dry);
                    if (exit == BallExit.None) continue;
                    if (exit == BallExit.RightGoal) onTarget++;
                    break;
                }
            }
            return onTarget;
        }
    }
}
