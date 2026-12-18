using System;
using System.IO;
using NUnit.Framework;
using static FootballLegacy.Simulation.MatchAction;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class KickingTests
    {
        private readonly PlayerRules rules = new PlayerRules(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Positions.txt")));
        private readonly WorldRules world = WorldRules.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data"));

        private MatchPlayer Actor(bool keeper = false, ulong seed = 7)
        {
            var position = keeper ? Position.Goalkeeper : Position.CentralMidfield;
            var player = PlayerProfile.Generate(new SimulationRandom(seed), position, 65, 23, rules);
            return new MatchPlayer(keeper ? 0 : 8, player) { X = 52500, Y = 34000, Fatigue = 0 };
        }

        private static ShotKind Kick(MatchBall ball, MatchPlayer actor, MatchAction action,
            int distance = 11000, int side = 0, Restart restart = Restart.None,
            SimulationRandom? rng = null, int pressure = 0, PitchSurface surface = PitchSurface.Dry, bool rain = false)
            => FootballLegacy.Simulation.Kicking.Kick(ball, actor, action, ball.X + distance, ball.Y + side, pressure,
                surface, rain, restart, rng ?? new SimulationRandom(17));

        [Test]
        public void HeightRangeAndTechniqueDetermineTheShot()
        {
            var player = Actor();
            var power = new MatchBall();
            var placed = new MatchBall();
            var header = new MatchBall { Z = 1720 };
            Assert.That(Kick(header, player, Shoot), Is.EqualTo(ShotKind.Header));
            Assert.That(Kick(power, player, Shoot, 23000), Is.EqualTo(ShotKind.Power));
            Assert.That(Kick(placed, player, Shoot, 8000), Is.EqualTo(ShotKind.Placed));
            Assert.That(power.VX, Is.GreaterThan(placed.VX));
            Assert.That(placed.VX, Is.GreaterThan(header.VX));
            player.Boost(Technique, 12 - player.Skill(Technique));
            Assert.That(Kick(new MatchBall(), player, Shoot, 19500, 8000), Is.EqualTo(ShotKind.Power));
            player.Boost(Technique, 5);
            var bend = new MatchBall();
            Assert.That(Kick(bend, player, Shoot, 19500, 8000), Is.EqualTo(ShotKind.Curled));
            Assert.That(bend.Spin, Is.Not.Zero);
        }

        [Test]
        public void DifferentPassesProduceDistinctFlatAndLoftedTrajectories()
        {
            var actor = Actor();
            MatchBall Hit(MatchAction action, int length = 16500)
            {
                var ball = new MatchBall();
                Assert.That(Kick(ball, actor, action, length), Is.EqualTo(ShotKind.None));
                return ball;
            }
            var foot = Hit(MatchAction.Foot);
            var lead = Hit(Lead);
            var through = Hit(Through);
            Assert.That((foot.VZ, lead.VZ, through.VZ), Is.EqualTo((0, 0, 0)));
            Assert.That(lead.VX, Is.GreaterThan(foot.VX));
            Assert.That(through.VX, Is.GreaterThan(lead.VX));
            Assert.That(Hit(MatchAction.Foot, -9500).VX, Is.LessThan(0));
            Assert.That(Hit(Switch, 36000).VZ, Is.GreaterThan(250));
            Assert.That(Hit(Cross).VZ, Is.GreaterThan(100));
            Assert.That(Hit(Clear, 36000).VZ, Is.GreaterThan(300));
        }

        [Test]
        public void ReleaseFromHandsAndGoalKickHaveDifferentTrajectories()
        {
            var keeper = Actor(keeper: true);
            var thrown = new MatchBall { Z = 1700 };
            var kicked = new MatchBall();
            Kick(thrown, keeper, Lead, distance: 24000);
            Kick(kicked, keeper, MatchAction.Foot, distance: 44000, restart: Restart.GoalKick);
            Assert.That(thrown.VZ, Is.GreaterThan(0));
            Assert.That(kicked.VZ, Is.GreaterThan(thrown.VZ));
            var sideline = new MatchBall { Z = 1850 };
            Kick(sideline, Actor(), MatchAction.Foot, restart: Restart.ThrowIn);
            Assert.That(sideline.VZ, Is.GreaterThan(0));
        }

        [Test]
        public void TouchReleasesBallInsteadOfCarryingItAtAFixedOffset()
        {
            var player = Actor();
            int Touch(MatchAction action)
            {
                var ball = new MatchBall();
                Assert.That(Kick(ball, player, action), Is.EqualTo(ShotKind.None));
                Assert.That(ball.X, Is.EqualTo(player.X));
                BallPhysics.Step(ball, PitchSurface.Dry);
                return ball.X - player.X;
            }
            int held = Touch(Hold);
            int walking = Touch(Dribble);
            Assert.That(held, Is.GreaterThan(0));
            Assert.That(walking, Is.GreaterThan(held));
            player.VX = 300;
            player.Speed = 300;
            int sprinting = Touch(Dribble);
            Assert.That(sprinting, Is.GreaterThan(walking));
            player.Boost(Dribbling, 5);
            int precise = Touch(Dribble);
            Assert.That(precise, Is.LessThan(sprinting));
            player.Boost(FirstTouch, 5);
            Assert.That(Touch(Dribble), Is.LessThan(precise));
        }

        // Gleiche 256 Impulse pro Paar. Der Querfehler misst die Abweichung von der
        // x-Achse unabhängig von der Schärfe. Längs wird die Spannweite gemessen.
        private static (long transverse, int range) Spread(MatchPlayer actor, MatchAction action,
            int distance = 11000, int height = 110, Restart restart = Restart.None, int pressure = 0,
            PitchSurface surface = PitchSurface.Dry, bool rain = false, int offset = 0)
        {
            var rng = new SimulationRandom(197309);
            long transverse = 0;
            int min = int.MaxValue, max = int.MinValue;
            for (int i = 0; i < 256; i++)
            {
                var ball = new MatchBall { Z = height, Y = actor.Y + offset };
                Kick(ball, actor, action, distance, 0, restart, rng, pressure, surface, rain);
                Assert.That(ball.VX, Is.Positive);
                transverse += Math.Abs(10000L * ball.VY / ball.VX);
                min = Math.Min(min, ball.VX);
                max = Math.Max(max, ball.VX);
            }
            return (transverse, max - min);
        }

        [TestCase(FirstTouch, Dribble)]
        [TestCase(Dribbling, Dribble)]
        [TestCase(Passing, MatchAction.Foot)]
        [TestCase(Crossing, Cross)]
        [TestCase(Finishing, Shoot)]
        [TestCase(LongShots, Shoot, 23000)]
        [TestCase(Heading, Shoot, 11000, 1750)]
        [TestCase(Technique, Through)]
        [TestCase(FreeKicks, Shoot, 22000, 110, Restart.DirectFreeKick)]
        [TestCase(Corners, Cross, 28000, 110, Restart.Corner)]
        [TestCase(Penalties, Shoot, 11000, 110, Restart.Penalty)]
        [TestCase(LongThrows, MatchAction.Foot, 15000, 1800, Restart.ThrowIn)]
        [TestCase(PlayerAttribute.Kicking, Clear, 44000, 110, Restart.GoalKick, true)]
        [TestCase(Footwork, MatchAction.Foot, 11000, 110, Restart.None, true)]
        [TestCase(Throwing, Lead, 22000, 1750, Restart.None, true)]
        public void FiveExtraPointsReduceExecutionError(PlayerAttribute attribute, MatchAction action,
            int distance = 11000, int height = 110, Restart restart = Restart.None, bool keeper = false)
        {
            var player = Actor(keeper);
            int original = player.Skill(attribute);
            var before = Spread(player, action, distance, height, restart);
            // Kontrollaktion ohne das geprüfte Attribut. Beim Torhüter wechseln
            // wir zwischen Kurzpass und Abwurf, beim Feldspieler zum Einwurf.
            (long, int) Control()
            {
                if (keeper)
                    return attribute == Footwork ? Spread(player, Lead, height: 1700) : Spread(player, MatchAction.Foot);
                return attribute == LongThrows ? Spread(player, MatchAction.Foot) :
                    Spread(player, MatchAction.Foot, height: 1800, restart: Restart.ThrowIn);
            }
            var control = Control();
            player.Boost(attribute, 5);
            Assert.That(player.Skill(attribute), Is.EqualTo(original + 5));
            var after = Spread(player, action, distance, height, restart);
            TestContext.Progress.WriteLine($"{attribute} | {before.transverse} → {after.transverse} | {before.range} → {after.range}");
            Assert.That(after.transverse, Is.LessThan(before.transverse));
            Assert.That(after.range, Is.LessThan(before.range));
            Assert.That(Control(), Is.EqualTo(control));
            Assert.That(BallProbes.Supports(attribute), Is.True);
            var measure = BallProbes.Measure(world, attribute.ToString(), 256);
            Assert.That(measure.Change, Is.EqualTo((before.transverse - after.transverse) / 256m));
            Assert.That(measure.UnrelatedChange, Is.Zero);
        }

        [Test]
        public void LabProbeUsesTheRequestedSampleAndRejectsInvalidExperiments()
        {
            int supported = 0;
            foreach (var attribute in Enum.GetValues<PlayerAttribute>())
                if (BallProbes.Supports(attribute)) supported++;
            Assert.That(supported, Is.EqualTo(15));
            Assert.Throws<ArgumentNullException>(() => BallProbes.Measure(null!, "Passing", 100));
            Assert.Throws<ArgumentOutOfRangeException>(() => BallProbes.Measure(world, "Passing", 99));
            Assert.Throws<ArgumentException>(() => BallProbes.Measure(world, "Marking", 100));
            Assert.Throws<ArgumentException>(() => BallProbes.Measure(world, "2", 100));
            var pass = BallProbes.Measure(world, "Passing", 100);
            Assert.That(pass.Change, Is.GreaterThan(0));
            Assert.That(pass.UnrelatedChange, Is.Zero);
            Assert.That(BallProbes.Measure(world, "Passing", 100), Is.EqualTo(pass));
            Assert.That(BallProbes.Measure(world, "Passing", 101), Is.Not.EqualTo(pass));
        }

        [Test]
        public void PressurePosturePaceWeakFootSurfaceRainAndFatigueWidenBothErrors()
        {
            var player = Actor();
            var reference = Spread(player, MatchAction.Foot);
            void Wider((long transverse, int range) sample, string context)
            {
                Assert.That(sample.transverse, Is.GreaterThan(reference.transverse), context);
                Assert.That(sample.range, Is.GreaterThan(reference.range), context);
            }

            Wider(Spread(player, MatchAction.Foot, pressure: 90), "Gegnerdruck");
            Wider(Spread(player, MatchAction.Foot, surface: PitchSurface.Poor), "Platz");
            Wider(Spread(player, MatchAction.Foot, rain: true), "Regen");
            Assert.That(player.Profile.WeakFootSkill, Is.LessThan(20));
            int weakSide = player.Profile.StrongFoot == FootballLegacy.Simulation.Foot.Left ? 300 : -300;
            Wider(Spread(player, MatchAction.Foot, offset: weakSide), "Schwacher Fuss");
            player.FacingX = -1000;
            Wider(Spread(player, MatchAction.Foot), "Körperstellung");
            player.FacingX = 1000;
            player.Speed = player.VX = 375;
            Wider(Spread(player, MatchAction.Foot), "Lauftempo");
            player.Speed = player.VX = 0;
            player.Fatigue = 90;
            Wider(Spread(player, MatchAction.Foot), "Müdigkeit");
        }
    }
}
