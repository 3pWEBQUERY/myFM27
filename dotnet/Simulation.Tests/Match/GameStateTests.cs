using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static int ShotChoice(int depth, int minute, int lead, TeamPlan plan, int longShots = 0)
        {
            var game = Data.Value.Create(43);
            var p = game.Players[9];
            foreach (var player in game.Players) player.Active = player == p;
            if (longShots != 0) p.Boost(PlayerAttribute.LongShots, longShots - p.Skill(PlayerAttribute.LongShots));
            p.X = depth;
            p.Y = 34000;
            p.FacingX = 1000;
            p.FacingY = 0;
            game.SetScene(p.Index);
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball,
                p.Index, p.Side, plan, minute * 1200, lead, new SimulationRandom(37));
            return p.Options[(int)MatchAction.Shoot];
        }

        [Test]
        public void ALongShotSpecialistTakesAnOpenRangeOpportunityMoreReadily()
        {
            var plan = new TeamPlan();
            int Rate(int depth, int skill) => ShotChoice(depth, 30, 0, plan, skill);
            Assert.That(Rate(82700, 18), Is.GreaterThan(Rate(82700, 7)));
            Assert.That(Rate(96100, 18), Is.EqualTo(Rate(96100, 7)));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ClearFinishInFrontOfGoalDoesNotDependOnWhichTeamLeads(int margin)
        {
            var plan = new TeamPlan();
            Assert.That(ShotChoice(98800, 88, margin, plan), Is.EqualTo(ShotChoice(98800, 88, 0, plan)));
        }

        [Test]
        public void FirstHalfDeficitDoesNotTriggerAClosingOffensive()
        {
            var plan = new TeamPlan();
            Assert.That(ShotChoice(82200, 35, -1, plan), Is.EqualTo(ShotChoice(82200, 35, 0, plan)));
            Assert.That(ShotChoice(82200, 88, -1, plan), Is.GreaterThan(ShotChoice(82200, 35, -1, plan)));
        }

        [Test]
        public void MaximumAttackingInstructionsDoNotDoubleCountALateDeficit()
        {
            var plan = new TeamPlan { Risk = 100, Mentality = 100 };
            Assert.That(ShotChoice(82500, 87, -1, plan), Is.EqualTo(ShotChoice(82500, 87, 0, plan)));
        }

        [TestCase(-1, 64, 1, "Original")]
        [TestCase(-1, 65, 1, "Attack")]
        [TestCase(-1, 70, -1, "Original")]
        [TestCase(-1, 75, -1, "Attack")]
        [TestCase(-1, 80, 0, "FinalPush")]
        [TestCase(0, 89, 1, "Original")]
        [TestCase(1, 75, -1, "Protect")]
        [TestCase(1, 80, 1, "Original")]
        [TestCase(1, 85, 1, "Protect")]
        public void CoachRespondsToScoreTimeAndStyle(int margin, int minute, int style, string order)
        {
            Assert.That(MatchEngine.ResponseFor(margin, minute, style).ToString(), Is.EqualTo(order));
        }

        [Test]
        public void LateChaseIncreasesTempoAndRaisesTheLineWithoutChangingTheBasePlan()
        {
            var original = new TeamPlan { Tempo = 49, Line = 53, Formation = 0 };
            TeamPlan Plan(MatchEngine.Response mode) => MatchEngine.TacticalPlan(original, mode, Philosophy.Counter);
            var attack = Plan(MatchEngine.Response.Attack);
            var push = Plan(MatchEngine.Response.FinalPush);
            Assert.That(push.Tempo, Is.GreaterThan(attack.Tempo));
            Assert.That(push.Line, Is.GreaterThan(attack.Line));
            Assert.That(push.TimeWasting, Is.LessThan(attack.TimeWasting));
            Assert.That(original.Tempo, Is.EqualTo(49));
            Assert.That(original.Line, Is.EqualTo(53));
            var restored = Plan(MatchEngine.Response.Original);
            Assert.That(restored, Is.Not.SameAs(original));
            Assert.That(restored.Formation, Is.Zero);
            Assert.That(restored.Tempo, Is.EqualTo(49));
            Assert.That(restored.Line, Is.EqualTo(53));
        }

        [TestCase(42UL)]
        [TestCase(47UL)]
        public void TheCoachDoesNotIssueTheSameChaseInstructionsEveryFiveMinutes(ulong seed)
        {
            var game = Game(seed);
            var result = game.Run();
            // Einmal reagieren, danach höchstens eine zusätzliche Schlussoffensive.
            // Bei geändertem Spielstand beginnt eine neue Lage.
            int home = 0, away = 0, orders = 0;
            foreach (var ev in result.Events)
            {
                if (ev.Kind == EventKind.Goal)
                {
                    if (ev.Side == 0) home++; else away++;
                    orders = 0;
                }
                if (ev.Kind == EventKind.Change && ev.TargetId == 0 && ev.Side == 1 && home > away)
                    Assert.That(++orders, Is.LessThanOrEqualTo(2), $"Schritt {ev.Tick}");
            }
        }

        [Test]
        public void AComposedPlayerCopesBetterWithCrowdNoiseAtAnAwayGround()
        {
            var game = Game();
            var p = game.Players[17];
            p.X = 79000;
            p.Y = 32000;
            foreach (var q in game.Players.Where(q => q.Side == 0)) q.X = 23000;
            p.Boost(PlayerAttribute.Composure, -19);
            int loud = game.Pressure(p);
            p.Boost(PlayerAttribute.Composure, 19);
            Assert.That(game.Pressure(p), Is.LessThan(loud));
            Assert.That(game.Pressure(p), Is.GreaterThanOrEqualTo(0));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AQuietNeutralPitchDoesNotGiveEitherSideAnEnvironmentalAdvantage(int side)
        {
            var game = Data.Value.Create(new MatchSetup(42) { Neutral = true });
            var p = game.Players[side * 11 + 6];
            foreach (var q in game.Players.Where(q => q.Side != side)) q.X = 0;
            p.X = 54000;
            p.Boost(PlayerAttribute.Composure, -19);
            Assert.That(game.Pressure(p), Is.Zero);
            p.Boost(PlayerAttribute.Composure, 19);
            Assert.That(game.Pressure(p), Is.Zero);
        }
    }
}
