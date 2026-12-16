using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class HeaderContactTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        private (int forward, int side, int rise) Strike(int dir, int offset, int across,
            int skill = 20, int drop = 0, int runner = 0, int z = 1860, ulong seed = 660802)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules);
            var player = new MatchPlayer(dir > 0 ? 9 : 20, profile)
            {
                X = 52500, Y = 34000, FacingX = dir * 1000, FacingY = 0, VY = runner, Fatigue = 0
            };
            player.Boost(PlayerAttribute.Heading, skill - player.Skill(PlayerAttribute.Heading));
            var ball = new MatchBall { X = player.X, Y = player.Y + offset, Z = z, VY = across, VZ = drop };
            var rng = new SimulationRandom(seed);
            var control = new SimulationRandom(seed);
            for (int n = 0; n < 3; n++) control.NextInt(-1000, 1001);
            var shot = Kicking.Kick(ball, player, MatchAction.Shoot, ball.X + dir * 7500, ball.Y,
                0, PitchSurface.Dry, false, Restart.None, rng);
            Assert.That(shot, Is.EqualTo(z >= 1100 ? ShotKind.Header : ShotKind.Placed));
            Assert.That(rng.State, Is.EqualTo(control.State));
            return (dir * ball.VX, ball.VY, ball.VZ);
        }

        [TestCase(1, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, -1)]
        public void ReachingForACrossLeavesSomeSidewaysMomentumAndLessPower(int dir, int side)
        {
            var centred = Strike(dir, 0, side * 620);
            var edge = Strike(dir, side * 980, side * 620);
            TestContext.Progress.WriteLine($"Kopfball {dir}/{side} · zentral {centred} · gestreckt {edge}");
            Assert.That(centred.side, Is.Zero);
            Assert.That(edge.side * side, Is.InRange(1, 619));
            Assert.That(edge.forward, Is.InRange(1, centred.forward - 1));
            Assert.That(MatchMath.Length(edge.forward, edge.side), Is.LessThan(centred.forward));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void RunningWithTheDeliveryReducesTheLateralDeflection(int dir)
        {
            var with = Strike(dir, 820, 610, runner: 200);
            var against = Strike(dir, 820, 610, runner: -200);
            Assert.That(with.side, Is.Positive);
            Assert.That(with.side, Is.LessThan(against.side));
            Assert.That(Strike(dir, 820, -610).side, Is.Negative);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ASteeplyDescendingBallKeepsADownwardComponentOnlyAtFullStretch(int dir)
        {
            Assert.That(Strike(dir, 900, 0, drop: -470).rise, Is.LessThan(Strike(dir, 900, 0).rise));
            Assert.That(Strike(dir, 900, 0, drop: 470).rise, Is.GreaterThan(Strike(dir, 900, 0).rise));
            Assert.That(Strike(dir, 450, 0, drop: -470), Is.EqualTo(Strike(dir, 450, 0)));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void BetterHeadingAndCloserContactHelpRedirectTheSameCross(int dir)
        {
            var weak = Strike(dir, 960, 620, skill: 4);
            var strong = Strike(dir, 960, 620, skill: 19);
            var near = Strike(dir, 570, 620, skill: 19);
            Assert.That(strong.forward, Is.GreaterThan(weak.forward));
            Assert.That(Math.Abs(strong.side), Is.LessThan(Math.Abs(weak.side)));
            Assert.That(near.forward, Is.GreaterThan(strong.forward));
            Assert.That(near.side, Is.LessThan(strong.side));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ACloseHeaderAndAPlacedShotDoNotInheritGlancingHeaderDrift(int dir)
        {
            Assert.That(Strike(dir, 390, 690), Is.EqualTo(Strike(dir, 390, 0)));
            Assert.That(Strike(dir, 920, 690, z: 110), Is.EqualTo(Strike(dir, 920, 0, z: 110)));
        }
    }
}
