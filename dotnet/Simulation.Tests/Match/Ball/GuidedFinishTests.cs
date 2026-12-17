using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class GuidedFinishTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));

        // Die Werte für Technik, Abschluss und Kraft entsprechen dem
        // häufigsten Schützen der zweiten Serie von Team 8 in 4Z.
        private MatchPlayer Forward(int direction, int approach, int finish = 11, int technique = 8)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(18), Position.Striker, 110, 26, rules);
            var p = new MatchPlayer(direction > 0 ? 9 : 20, profile)
            {
                X = 52500, Y = 34000, FacingX = 1000 * direction, FacingY = 0,
                VX = direction * approach, VY = 0, Fatigue = 0
            };
            p.Boost(Technique, technique - p.Skill(Technique));
            p.Boost(Strength, 13 - p.Skill(Strength));
            p.Boost(Finishing, finish - p.Skill(Finishing));
            return p;
        }

        private static (ShotKind Kind, int Speed) Strike(MatchPlayer p, int distance,
            int pressure = 0, int side = 0, int height = 110, Restart restart = Restart.None, ulong seed = 660802)
        {
            var ball = new MatchBall { X = p.X, Y = p.Y, Z = height };
            var rng = new SimulationRandom(seed);
            var expected = new SimulationRandom(seed);
            for (int i = 0; i < 3; i++) expected.NextInt(-1000, 1001);
            var kind = Kicking.Kick(ball, p, MatchAction.Shoot, ball.X + distance * p.Direction,
                ball.Y + side * p.Direction, pressure, PitchSurface.Dry, false, restart, rng);
            Assert.That(rng.State, Is.EqualTo(expected.State));
            return (kind, MatchMath.Length(ball.VX, ball.VY));
        }

        private static void ObserveKeeper(MatchPlayer p, int depth, int offset, int lateral = 0, int tick = 3)
        {
            p.Vision.Ball.See(p.X, p.Y, 0, 0, 3);
            p.Vision.Contacts[11 * (1 - p.Side)].See(p.X + p.Direction * depth,
                p.Y + p.Direction * offset, 0, p.Direction * lateral, tick);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheKeeperMustCoverTheLineOfTheChosenShot(int direction)
        {
            var p = Forward(direction, 90);
            ObserveKeeper(p, 9500, 100);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(p, 13500).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(p, 13501).Kind, Is.EqualTo(ShotKind.Power));
            ObserveKeeper(p, 9500, 3500);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 16000, side: 3500).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ANewerBallSightingInvalidatesTheKeeperEstimate(int direction)
        {
            var p = Forward(direction, 90);
            ObserveKeeper(p, 9500, 0, tick: 2);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
            ObserveKeeper(p, 9500, 0);
            p.Vision.Contacts[11 * (1 - p.Side)].Known = false;
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
            ObserveKeeper(p, 9500, 0);
            p.Vision.Ball.Known = false;
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void OnlyAnInterveningKeeperWithTimeToDiveChangesTheContact(int direction)
        {
            var p = Forward(direction, 90);
            foreach (int depth in new[] { -1000, 3500, 17000 })
            {
                ObserveKeeper(p, depth, 0);
                Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
            }
            ObserveKeeper(p, 7000, 2100);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
            ObserveKeeper(p, 13000, 2100);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ObservedKeeperMovementCanOpenOrCloseTheLane(int direction)
        {
            var p = Forward(direction, 90);
            ObserveKeeper(p, 9500, 2200, 170);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Placed));
            ObserveKeeper(p, 9500, 2200, -170);
            Assert.That(Strike(p, 16000).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void KeeperCoverageCannotSupplyRunUpOrOverrideSpecialContacts(int direction)
        {
            var p = Forward(direction, 0);
            ObserveKeeper(p, 9500, 0);
            Assert.That(Strike(p, 12500).Kind, Is.EqualTo(ShotKind.Placed));
            p.VX = direction * 90;
            Assert.That(Strike(p, 12500, restart: Restart.DirectFreeKick).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 16000, height: 1200).Kind, Is.EqualTo(ShotKind.Header));
            p.FacingX = 0;
            p.FacingY = 1000 * direction;
            Assert.That(Strike(p, 12500).Kind, Is.EqualTo(ShotKind.Placed));
        }

        [TestCase(1, 8)]
        [TestCase(-1, 8)]
        [TestCase(1, 12)]
        [TestCase(-1, 12)]
        public void OneMillimetreDoesNotForceAnInstepDrive(int direction, int technique)
        {
            var p = Forward(direction, 90, technique: technique);
            var near = Strike(p, 13500);
            var far = Strike(p, 13501);
            TestContext.Progress.WriteLine($"13 500 / 13 501 mm · {direction}, Technik {technique} · {near} / {far}");
            Assert.That(near.Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(far, Is.EqualTo(near));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheSamePlayerCanGuideOrDriveAtSixteenMetres(int direction)
        {
            var p = Forward(direction, 90);
            var guided = Strike(p, 16000, 25);
            var hurried = Strike(p, 16000, 90);
            Assert.That(guided.Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(hurried.Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(guided.Speed, Is.LessThan(hurried.Speed));
            Assert.That(Strike(Forward(direction, 210), 16000).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(Forward(direction, 0), 16000).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheForwardStepMustSupplyEnoughPaceForTheChosenTarget(int direction)
        {
            var p = Forward(direction, 60);
            Assert.That(Strike(p, 16500).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(p, 17500).Kind, Is.EqualTo(ShotKind.Power));
            p.VY = p.VX;
            p.VX = 0;
            Assert.That(Strike(p, 16500).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void PlacementAtPaceRequiresControlAndBodyAlignment(int direction)
        {
            var p = Forward(direction, 145, 16);
            Assert.That(Strike(p, 17000, 40).Kind, Is.EqualTo(ShotKind.Placed));
            Assert.That(Strike(Forward(direction, 145), 17000, 40).Kind, Is.EqualTo(ShotKind.Power));
            p.FacingX = 0;
            p.FacingY = 1000 * direction;
            Assert.That(Strike(p, 17000, 40).Kind, Is.EqualTo(ShotKind.Power));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void HeadersFreeKicksAndLongCurlsKeepTheirOwnContacts(int direction)
        {
            var p = Forward(direction, 90);
            Assert.That(Strike(p, 16000, height: 1200).Kind, Is.EqualTo(ShotKind.Header));
            Assert.That(Strike(p, 16000, restart: Restart.DirectFreeKick).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(p, 24000).Kind, Is.EqualTo(ShotKind.Power));
            Assert.That(Strike(Forward(direction, 90, technique: 14), 16000, side: 3500).Kind,
                Is.EqualTo(ShotKind.Curled));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheExecutionDrawsDoNotChooseTheFinish(int direction)
        {
            var p = Forward(direction, 100);
            for (ulong seed = 1; seed <= 32; seed++)
                Assert.That(Strike(p, 15500, 35, seed: seed).Kind, Is.EqualTo(ShotKind.Placed));
        }
    }
}
