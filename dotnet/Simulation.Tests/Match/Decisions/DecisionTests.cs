using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class DecisionTests
    {
        private static string Read(string file) =>
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", file + ".txt"));

        private static readonly PlayerRules Profiles = new(Read("Positions"));
        private static readonly string Roles = Read("MatchRoles");
        private readonly DecisionEngine engine = new(Roles);

        private static MatchPlayer Player(int index, int x, int y, Position position = Position.CentralMidfield)
        {
            var profile = PlayerProfile.Generate(new SimulationRandom(341), position, 70, 25, Profiles);
            int dir = index < 11 ? 1 : -1;
            return new MatchPlayer(index, profile)
            {
                Active = true,
                X = x,
                Y = y,
                BaseX = x,
                BaseY = y,
                FacingX = dir * 1000,
                FacingY = 0,
                Direction = dir,
                Sprint = 1000,
                Fatigue = 0,
                Role = position == Position.Goalkeeper ? 0 : 5,
                DefRole = position == Position.Goalkeeper ? 9 : 13
            };
        }

        private static MatchPlayer[] Field(params MatchPlayer[] selected)
        {
            var players = new MatchPlayer[22];
            foreach (var p in selected) players[p.Index] = p;
            return players;
        }

        private static MatchBall At(MatchPlayer player) => new() { X = player.X, Y = player.Y };

        private void Think(MatchPlayer p, MatchPlayer[] players, int owner, int tick = 0, int score = 0,
            TeamPlan? plan = null, ulong seed = 32)
        {
            engine.Think(p, players, At(players[owner]), owner, players[owner].Side, plan ?? new TeamPlan(),
                tick, score, new SimulationRandom(seed));
        }

        [Test]
        public void HiddenPlayerIsUnknownUntilAGlanceAndThenOnlyRemembered()
        {
            var passer = Player(5, 46000, 34000);
            var runner = Player(7, 39000, 34000);
            var field = Field(passer, runner);
            Think(passer, field, 5);
            Assert.That(passer.Options[(int)MatchAction.Foot], Is.EqualTo(-1000));
            int glance = passer.Vision.NextScan;
            Think(passer, field, 5, glance);
            Assert.That(passer.LookX, Is.LessThan(0));
            Assert.That(passer.Options[(int)MatchAction.Foot], Is.GreaterThan(-1000));
            runner.X = 34000;
            Think(passer, field, 5, glance + 1);
            Assert.That(passer.Vision.Contacts[7].X, Is.EqualTo(39000));
            Assert.That(passer.Options[(int)MatchAction.Foot], Is.GreaterThan(-1000));
            Think(passer, field, 5, glance + 250);
            Think(passer, field, 5, glance + 251);
            Assert.That(passer.Vision.Contacts[7].X, Is.EqualTo(34000));
        }

        [Test]
        public void UnseenBallDoesNotTransmitItsLivePosition()
        {
            var a = Player(5, 46000, 34000);
            var b = Player(5, 46000, 34000);
            Think(a, Field(a, Player(18, 22000, 15000)), 18);
            Think(b, Field(b, Player(18, 6000, 39000)), 18);
            Assert.That((a.TargetX, a.TargetY, a.Mark), Is.EqualTo((b.TargetX, b.TargetY, b.Mark)));
            Assert.That(a.Mark, Is.EqualTo(-1));
        }

        [Test]
        public void UnseenPositionsExpireAndVisibleTrajectoriesAreProjected()
        {
            var p = Player(5, 46000, 34000);
            var q = Player(7, 57000, 34000);
            q.VX = 180;
            var players = Field(p, q);
            Think(p, players, 5);
            q.X = 30000;
            Think(p, players, 5, 4);
            Assert.That(p.Vision.Contacts[7].X, Is.EqualTo(57720));
            q.Active = false;
            Think(p, players, 5, 5);
            Assert.That(p.Vision.Contacts[7].Known, Is.False);
        }

        [Test]
        public void PlayerLooksBackToReacquireAMissingBallAndForgetsBeforeSideChange()
        {
            var p = Player(5, 30000, 25000);
            var q = Player(16, 34000, 25000);
            var players = Field(p, q);
            Think(p, players, 16);
            q.X = 26900;
            Think(p, players, 16, 10);
            Assert.That(p.Vision.Ball.X, Is.EqualTo(34000));
            Think(p, players, 16, 20);
            Assert.That(p.Vision.Ball.X, Is.EqualTo(26900));
            p.Direction = -1;
            p.FacingX = -1000;
            q.X = 54000;
            Think(p, players, 16, 21);
            Assert.That(p.Vision.Ball.Known, Is.False);
            Assert.That(p.Vision.Contacts[16].Known, Is.False);
        }

        [Test]
        public void SurpriseAndFatigueDelayTheNextDecision()
        {
            var p = Player(5, 47000, 35000);
            var field = Field(p);
            Think(p, field, 5);
            int normal = p.Reaction;
            p.Fatigue = 90;
            Think(p, field, 5, 20);
            Assert.That(p.NextThink, Is.GreaterThan(20 + normal));
            var opponent = Player(15, 48000, 35000);
            p.Fatigue = 0;
            Think(p, Field(p, opponent), 15, 21);
            Assert.That(p.NextThink, Is.GreaterThan(21 + normal));
            Assert.That(p.NextThink, Is.EqualTo(21 + p.Reaction));
        }

        [Test]
        public void AllNineOptionsHaveAScoreAndBestFeasibleOneWins()
        {
            var p = Player(6, 79000, 8300);
            var winger = Player(10, 87000, 32000);
            winger.VX = 140;
            var players = Field(p, winger, Player(9, 75000, 58000), Player(14, 92000, 37000), Player(11, 104000, 34000));
            Think(p, players, 6);
            Assert.That(p.Options, Has.Length.EqualTo(9));
            Assert.That(p.Options.All(s => s > -1000), Is.True, string.Join(", ", p.Options));
            Assert.That(p.Options[(int)p.Action], Is.EqualTo(p.Options.Max()));
            Assert.That(p.AimX, Is.InRange(0, 105000));
            Assert.That(p.AimY, Is.InRange(0, 68000));
        }

        [Test]
        public void VisibleOpponentOnPassLineMakesThePassLessAttractive()
        {
            var p = Player(6, 40000, 34000);
            var q = Player(9, 61000, 34000);
            Think(p, Field(p, q), 6);
            int open = p.Options[(int)MatchAction.Foot];
            Think(p, Field(p, q, Player(12, 51500, 34000)), 6);
            Assert.That(p.Options[(int)MatchAction.Foot], Is.LessThan(open));
        }

        [Test]
        public void KeeperUsesNoFieldOnlyAttributeAndHasAnOutlet()
        {
            var keeper = Player(0, 6100, 34000, Position.Goalkeeper);
            var field = Field(keeper, Player(3, 20500, 40000));
            Think(keeper, field, 0);
            Assert.That(keeper.Receiver, Is.EqualTo(3));
            Assert.That(keeper.Options[(int)MatchAction.Shoot], Is.LessThan(keeper.Options[(int)MatchAction.Foot]));
        }

        [Test]
        public void ScoringOpportunityBeatsHoldingAndIsMirrorSymmetric()
        {
            var a = Player(9, 97500, 34000);
            var b = Player(20, 7500, 34000);
            Think(a, Field(a), 9);
            Think(b, Field(b), 20);
            Assert.That(a.Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(b.Options, Is.EqualTo(a.Options));
            Assert.That(a.AimX + b.AimX, Is.EqualTo(105000));
        }

        [Test]
        public void LateDeficitAndEarlyLeadGiveDifferentRiskAppetites()
        {
            var p = Player(8, 82000, 35000);
            var field = Field(p);
            Think(p, field, 8, 0, -1);
            int early = p.Options[(int)MatchAction.Shoot];
            Think(p, field, 8, 100000, -1);
            int chasing = p.Options[(int)MatchAction.Shoot];
            Think(p, field, 8, 100001, 1);
            Assert.That(chasing, Is.GreaterThan(early));
            Assert.That(chasing, Is.GreaterThan(p.Options[(int)MatchAction.Shoot]));
        }

        [Test]
        public void FreeBallDrawsTheNearestOutfieldPlayerToTheMovingBall()
        {
            var p = Player(6, 51500, 33000);
            var ball = new MatchBall { X = 56100, Y = 34000, VX = 160 };
            engine.Think(p, Field(p, Player(7, 73000, 35000)), ball, -1, 0, new TeamPlan(), 0, 0, new SimulationRandom(1));
            Assert.That(p.TargetX, Is.GreaterThan(ball.X));
            Assert.That(p.Speed, Is.GreaterThan(150));
        }

        [Test]
        public void OutfieldPlayerStillTracksALooseBallWhenKeeperGuardsHisLine()
        {
            var p = Player(2, 19900, 34000);
            p.FacingX = -1000;
            var keeper = Player(0, 1900, 34000, Position.Goalkeeper);
            var ball = new MatchBall { X = 8000, Y = 34000 };
            engine.Think(p, Field(p, keeper), ball, -1, 1, new TeamPlan(), 0, 0, new SimulationRandom(1));
            Assert.That((p.TargetX, p.TargetY), Is.EqualTo((ball.X, ball.Y)));
            Assert.That(p.Speed, Is.GreaterThan(200));
        }

        [Test]
        public void DefenderFollowsTheRunnerButProtectsTheInside()
        {
            var p = Player(2, 22000, 35000);
            p.DefRole = 11;
            var runner = Player(20, 25500, 37000);
            var ballCarrier = Player(19, 39500, 41000);
            var field = Field(p, runner, ballCarrier);
            Think(p, field, 19);
            Assert.That(p.Mark, Is.EqualTo(20));
            Assert.That(p.TargetX, Is.LessThan(runner.X));
            runner.X -= 1800;
            int previous = p.TargetX;
            Think(p, field, 19, 5);
            Assert.That(p.TargetX, Is.LessThan(previous));
        }

        [Test]
        public void AttackingRolesMoveIntoDifferentChannelsAndRespectTheVisibleLine()
        {
            var winger = Player(8, 60000, 47000);
            var forward = Player(9, 60000, 47000);
            winger.Role = 6;
            forward.Role = 8;
            var field = Field(winger, forward, Player(7, 69500, 50000), Player(14, 83000, 39000), Player(11, 101000, 35000));
            Think(winger, field, 7);
            Think(forward, field, 7);
            Assert.That(winger.TargetY, Is.GreaterThan(forward.TargetY));
            Assert.That(forward.TargetX, Is.LessThanOrEqualTo(83000));
            Assert.That(forward.TargetX, Is.GreaterThan(winger.TargetX));
        }

        [Test]
        public void RolesAreValidatedAsDataAndAffectOptionEvaluation()
        {
            Assert.Throws<FormatException>(() => new DecisionEngine(Roles + "\n" + Roles));
            Assert.Throws<FormatException>(() => new DecisionEngine("0|Keeper"));
            var p = Player(6, 79000, 34000);
            var field = Field(p);
            p.Role = 2;
            Think(p, field, 6);
            int defender = p.Options[(int)MatchAction.Shoot];
            p.Role = 8;
            Think(p, field, 6);
            Assert.That(p.Options[(int)MatchAction.Shoot], Is.GreaterThan(defender));
        }

        [TestCase(PlayerAttribute.Vision)]
        [TestCase(PlayerAttribute.Anticipation)]
        [TestCase(PlayerAttribute.Concentration)]
        [TestCase(PlayerAttribute.Decisions)]
        [TestCase(PlayerAttribute.Flair)]
        [TestCase(PlayerAttribute.Bravery)]
        [TestCase(PlayerAttribute.Determination)]
        [TestCase(PlayerAttribute.Teamwork)]
        [TestCase(PlayerAttribute.OffTheBall)]
        [TestCase(PlayerAttribute.Positioning)]
        [TestCase(PlayerAttribute.Marking)]
        [TestCase(PlayerAttribute.WorkRate)]
        public void PlusFiveChangesTheRelatedDecisionMetric(PlayerAttribute attribute)
        {
            int Measure(int increase)
            {
                var p = Player(6, 42000, 34000);
                int before = p.Skill(attribute);
                if (increase > 0) p.Boost(attribute, increase);
                Assert.That(p.Skill(attribute), Is.EqualTo(before + increase));
                if (attribute == PlayerAttribute.OffTheBall)
                {
                    p.Role = 8;
                    Think(p, Field(p, Player(7, 55000, 34000)), 7);
                    return p.TargetX;
                }
                if (attribute == PlayerAttribute.Marking || attribute == PlayerAttribute.Positioning)
                {
                    p.DefRole = 11;
                    Think(p, Field(p, Player(15, 45000, 37500), Player(16, 61000, 45000)), 16);
                    return attribute == PlayerAttribute.Marking ? p.TargetX : -Math.Abs(p.TargetY - 37500);
                }
                if (attribute == PlayerAttribute.WorkRate)
                {
                    Think(p, Field(p, Player(16, 47000, 34000)), 16);
                    return p.Speed;
                }
                var field = Field(p, Player(7, 54000, 35000));
                Think(p, field, 6, 92000, -1);
                return attribute switch
                {
                    PlayerAttribute.Vision => -p.Vision.NextScan,
                    PlayerAttribute.Concentration or PlayerAttribute.Anticipation => -p.Reaction,
                    PlayerAttribute.Decisions => -DecisionEngine.EvaluationNoise(p),
                    PlayerAttribute.Teamwork => p.Options[(int)MatchAction.Foot],
                    PlayerAttribute.Flair => p.Options[(int)MatchAction.Dribble],
                    PlayerAttribute.Bravery => p.Options[(int)MatchAction.Shoot],
                    PlayerAttribute.Determination => p.Options[(int)MatchAction.Through],
                    _ => throw new ArgumentException()
                };
            }
            Assert.That(Measure(5), Is.GreaterThan(Measure(0)), attribute.ToString());
        }

        [Test]
        public void TeamInstructionsAlterWidthPressureAndPassing()
        {
            var p = Player(5, 49000, 53000);
            var field = Field(p, Player(7, 57000, 54000), Player(17, 61000, 53000));
            Think(p, field, 7, plan: new TeamPlan { Width = 10 });
            int narrow = p.TargetY;
            Think(p, field, 7, plan: new TeamPlan { Width = 90 });
            Assert.That(p.TargetY, Is.GreaterThan(narrow));
            Think(p, field, 17, plan: new TeamPlan { Press = 0 });
            int slow = p.Speed;
            Think(p, field, 17, plan: new TeamPlan { Press = 100 });
            Assert.That(p.Speed, Is.GreaterThan(slow));
            Think(p, field, 5, plan: new TeamPlan { Passing = 5 });
            int shortBall = p.Options[(int)MatchAction.Foot];
            Think(p, field, 5, plan: new TeamPlan { Passing = 95 });
            Assert.That(p.Options[(int)MatchAction.Foot], Is.LessThan(shortBall));
        }

        [Test]
        public void ShortFreeOutletIsPreferredToUnnecessaryLongBall()
        {
            var p = Player(3, 17000, 40000);
            p.Role = 2;
            var field = Field(p, Player(4, 26900, 42300), Player(10, 54500, 36500));
            int shortPasses = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 3, seed: seed);
                if (p.Receiver == 4) shortPasses++;
            }
            Assert.That(shortPasses, Is.GreaterThan(80));
        }

        [Test]
        public void LongShotIsRareWithFreeCombinationPartner()
        {
            var p = Player(9, 81300, 33500);
            p.Role = 8;
            var field = Field(p, Player(6, 82900, 40100));
            int shots = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 9, seed: seed);
                if (p.Action == MatchAction.Shoot) shots++;
            }
            Assert.That(shots, Is.LessThan(20));
        }

        [Test]
        public void RunnerMeetsFastPassBeforeItOvertakesHim()
        {
            var p = Player(8, 88000, 35000);
            p.FacingX = -1000;
            var ball = new MatchBall { X = 80000, Y = 34000, VX = 780, Action = MatchAction.Foot };
            engine.Think(p, Field(p), ball, -1, 0, new TeamPlan(), 0, 0, new SimulationRandom(1));
            Assert.That(p.TargetX, Is.InRange(84000, 88000));
            Assert.That(p.TargetY, Is.EqualTo(34000));
        }

        [Test]
        public void FarLooseBallAndSecondDefenderDoNotTriggerGroupSprints()
        {
            var far = Player(3, 29000, 11000);
            var ball = new MatchBall { X = 65500, Y = 37000 };
            engine.Think(far, Field(far), ball, -1, 1, new TeamPlan(), 0, 0, new SimulationRandom(1));
            Assert.That(far.Speed, Is.LessThan(130));
            var cover = Player(5, 62500, 37000);
            var closer = Player(6, 64200, 37200);
            engine.Think(cover, Field(cover, closer), ball, -1, 1, new TeamPlan(), 0, 0, new SimulationRandom(1));
            Assert.That(cover.Speed, Is.LessThan(180));
        }

        [Test]
        public void RunnerKeepsPaceWhenTheLeadBallIsCloseButTheMeetingPointIsFarAhead()
        {
            var p = Player(9, 46000, 44000);
            p.VX = 310;
            var ball = new MatchBall { X = 45000, Y = 40000, VX = 650, VY = 105, Action = MatchAction.Through };
            engine.Think(p, Field(p), ball, -1, 0, new TeamPlan(), 0, 0, new SimulationRandom(5));
            Assert.That(p.TargetX, Is.GreaterThan(58000));
            Assert.That(p.Speed, Is.GreaterThanOrEqualTo(p.VX));
        }

        [Test]
        public void PassRiskAccountsForDefendersMovingIntoTheLane()
        {
            int Rating(int vy)
            {
                var p = Player(5, 48000, 34000);
                var defender = Player(15, 57000, 38400);
                defender.VY = vy;
                var field = Field(p, Player(8, 60600, 34000), defender);
                Think(p, field, 5);
                return p.Options[(int)MatchAction.Foot];
            }
            Assert.That(Rating(-245), Is.LessThan(Rating(245) - 10));
        }

        [Test]
        public void AttackerAvoidsTinySidewaysPassWhenThereIsOpenSpaceToCarry()
        {
            var p = Player(6, 64000, 32000);
            var field = Field(p, Player(7, 64200, 34300));
            int sideways = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 6, seed: seed);
                if (p.Receiver == 7) sideways++;
            }
            Assert.That(sideways, Is.LessThan(20));
        }

        [Test]
        public void DefenderStandingOnAReceiverForcesAChangeOfPlan()
        {
            var p = Player(5, 48000, 34000);
            var mate = Player(8, 55700, 35000);
            var defender = Player(15, 55400, 35400);
            var field = Field(p, mate, defender);
            int attempts = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 5, seed: seed);
                if (p.Receiver == 8) attempts++;
            }
            Assert.That(attempts, Is.LessThan(5));
        }

        [Test]
        public void DefenderAvoidsPlayingDirectlyTowardsHisOwnGoal()
        {
            var p = Player(3, 8400, 41200);
            p.FacingX = -1000;
            p.Role = 1;
            var keeper = Player(0, 1500, 35400, Position.Goalkeeper);
            var field = Field(p, keeper);
            int onGoal = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 3, seed: seed);
                if (p.Receiver == 0 && Math.Abs(p.AimY - 34000) < 3660) onGoal++;
            }
            Assert.That(onGoal, Is.Zero);
        }

        [Test]
        public void PassIntoTheRunOfAFallingBackKeeperIsNotDirectedAtOwnGoal()
        {
            var p = Player(3, 14900, 34000);
            p.FacingX = -1000; p.Role = 1;
            var keeper = Player(0, 6500, 33800, Position.Goalkeeper);
            keeper.VX = -120;
            var field = Field(p, keeper);
            int risky = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 3, seed: seed);
                if (p.Receiver == 0 && Math.Abs(p.AimY - 34000) < 3660) risky++;
            }
            Assert.That(risky, Is.Zero);
        }

        private MatchPlayer UnderPressure(int side = 0, int wing = 1, int depth = 22000,
            int lane = 0, int gap = 2400, int closing = 180, int role = 11, int help = -1,
            bool loose = false, bool keeper = false, int coverDepth = 13000, int moving = 0)
        {
            int dir = side == 0 ? 1 : -1;
            int X(int d) => side == 0 ? d : 105000 - d;
            int first = 11 * side;
            var cover = Player(first + 3, X(coverDepth), 34000 + wing * 8000, Position.CentreBack);
            cover.Role = 2;
            cover.DefRole = role;
            cover.BaseX = X(27000);
            var owner = Player(first + (keeper ? 0 : 6), X(depth), 34000 + lane,
                keeper ? Position.Goalkeeper : Position.CentralMidfield);
            owner.VX = dir * moving;
            var opponent = Player(11 - first + 9, X(depth + gap), owner.Y, Position.Striker);
            opponent.VX = -dir * closing;
            var group = Field(cover, owner, opponent);
            if (help >= 0)
            {
                int index = first + help;
                group[index] = Player(index, X(17000), 34000,
                    help == 0 ? Position.Goalkeeper : Position.CentreBack);
            }
            engine.Think(cover, group, At(owner), loose ? -1 : owner.Index, side,
                new TeamPlan(), 1, 0, new SimulationRandom(72));
            return cover;
        }

        [TestCase(0, 1, 0)]
        [TestCase(1, 1, 0)]
        [TestCase(0, -1, 0)]
        [TestCase(1, -1, 0)]
        [TestCase(0, 1, -6000)]
        [TestCase(1, -1, 6000)]
        public void CoverShiftsInsideBeforeVisiblePressureReachesTheCarrier(int side, int wing, int lane)
        {
            var p = UnderPressure(side, wing, lane: lane);
            int target = side == 0 ? p.TargetX : 105000 - p.TargetX;
            int offset = p.TargetY - (34000 + lane * target / 22000);
            Assert.That(p.Vision.AttackingSide, Is.EqualTo(side));
            Assert.That(target, Is.InRange(14500, 15700));
            Assert.That(offset * wing, Is.InRange(1, Duels.ChallengeReach));
            Assert.That(p.Speed, Is.GreaterThan(160));
            Assert.That(p.Mark, Is.EqualTo(-1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CoverDistinguishesAPressingRunFromRetreatAndAVisibleScreen(int side)
        {
            var approach = UnderPressure(side);
            var retreat = UnderPressure(side, closing: -180);
            var partner = UnderPressure(side, help: 2);
            var keeper = UnderPressure(side, help: 0);
            Assert.That(partner.Vision.Contacts[side * 11 + 2].SeenAt, Is.EqualTo(1));
            Assert.That(approach.TargetY, Is.LessThan(retreat.TargetY));
            Assert.That(keeper.TargetY, Is.EqualTo(approach.TargetY));
            Assert.That(partner.TargetY, Is.EqualTo(retreat.TargetY));
            Assert.That(UnderPressure(side, gap: 1500, closing: 0).TargetY, Is.EqualTo(approach.TargetY));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void NoEmergencyCoverForAnUnseenOpponentOrAnUncontrolledBall(int side)
        {
            var unknown = UnderPressure(side, gap: -14000, closing: -300);
            Assert.That(unknown.Vision.Contacts[(1 - side) * 11 + 9].Known, Is.False);
            Assert.That(unknown.TargetY, Is.EqualTo(UnderPressure(side, closing: 0).TargetY));
            Assert.That(UnderPressure(side, loose: true).TargetY,
                Is.EqualTo(UnderPressure(side, loose: true, closing: 0).TargetY));
            Assert.That(UnderPressure(side, keeper: true).TargetY, Is.EqualTo(unknown.TargetY));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CoverUsesRelativeMotionAndOnlyAnticipatesTheNextChallenge(int side)
        {
            var unpressed = UnderPressure(side, closing: 0);
            var matching = UnderPressure(side, moving: -180);
            Assert.That(matching.TargetY, Is.EqualTo(unpressed.TargetY));
            int horizon = Math.Min(unpressed.Reaction, 3 + unpressed.Skill(PlayerAttribute.Anticipation));
            int gap = Duels.ChallengeReach + 150 * horizon;
            Assert.That(UnderPressure(side, gap: gap, closing: 150).TargetY, Is.LessThan(unpressed.TargetY));
            Assert.That(UnderPressure(side, gap: gap + 1, closing: 150).TargetY, Is.EqualTo(unpressed.TargetY));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CoverInOwnBoxLeavesSpaceForTheKeeper(int side)
        {
            var p = UnderPressure(side, depth: 9000, coverDepth: 6000);
            Assert.That(side == 0 ? p.TargetX : 105000 - p.TargetX, Is.EqualTo(4200));
            Assert.That(Math.Abs(p.TargetY - 34000), Is.LessThanOrEqualTo(Duels.ChallengeReach));
        }

        [TestCase(10, 22000, 0)]
        [TestCase(11, 32001, 0)]
        [TestCase(11, 22000, 13501)]
        [TestCase(11, 22000, -13501)]
        public void NormalBuildUpOutsideTheCentralCoverAssignment(int role, int depth, int lane)
        {
            var p = UnderPressure(depth: depth, lane: lane, role: role);
            var other = UnderPressure(depth: depth, lane: lane, role: role, closing: 0);
            Assert.That((p.TargetX, p.TargetY, p.Speed), Is.EqualTo((other.TargetX, other.TargetY, other.Speed)));
        }

        [Test]
        public void CoveringCentreBackProvidesDepthDuringOwnSustainedAttack()
        {
            var p = Player(3, 32500, 26000);
            p.BaseX = 27000;
            p.Role = 1;
            p.DefRole = 11;
            Think(p, Field(p, Player(9, 96400, 47000), Player(20, 38600, 31600)), 9);
            Assert.That(p.TargetX, Is.LessThan(38600));
            Assert.That(p.TargetY, Is.InRange(27000, 36000));
        }

        [Test]
        public void CentreBackDropsWithGoalSideRunnerWhilePartnerPressesTheBall()
        {
            var p = Player(3, 20500, 26000);
            p.BaseX = 27000;
            p.DefRole = 11;
            var runner = Player(20, 19800, 32100);
            runner.VX = -200;
            var carrier = Player(16, 50900, 38700);
            Think(p, Field(p, runner, carrier, Player(5, 48000, 39000)), 16);
            Assert.That(p.Mark, Is.EqualTo(20));
            Assert.That(p.TargetX, Is.LessThan(runner.X));
            Assert.That(p.Speed, Is.GreaterThan(180));
        }

        [Test]
        public void PassIntoFeetAccountsForReceptionDelayAndLateralBrakingDistance()
        {
            var p = Player(5, 34100, 34000);
            var receiver = Player(7, 45900, 34000);
            receiver.VY = 180;
            var field = Field(p, receiver);
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 5, seed: seed);
                if (p.Action != MatchAction.Foot) continue;
                // Mindestens vier Reaktionsschritte zuzüglich Bremsweg.
                Assert.That(p.AimY - receiver.Y, Is.InRange(1200, 3000));
                return;
            }
            Assert.Fail("In 100 Entscheidungen wurde kein Pass in den Fuss gewählt.");
        }

        [Test]
        public void NarrowGoalLineAngleFavoursACutbackOverAShot()
        {
            var p = Player(9, 104360, 41600);
            p.Role = 8;
            p.FacingX = -1000;
            var field = Field(p, Player(6, 96400, 35500));
            int cutbacks = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 9, seed: seed);
                if (p.Receiver == 6) cutbacks++;
            }
            Assert.That(cutbacks, Is.GreaterThan(75));
        }

        [Test]
        public void OpenCounterIntoSpaceDoesNotStartWithRepeatedSquarePasses()
        {
            var p = Player(9, 74900, 28800);
            p.Role = 8;
            var field = Field(p, Player(6, 74800, 41000), Player(14, 87500, 37000));
            int carries = 0;
            for (ulong seed = 0; seed < 100; seed++)
            {
                Think(p, field, 9, seed: seed);
                if (p.Action == MatchAction.Dribble) carries++;
            }
            Assert.That(carries, Is.GreaterThan(65));
        }

        [Test]
        public void ReadingALongDiagonalThroughBallIsLessExactThanAShortPass()
        {
            int Target(ulong seed)
            {
                var p = Player(9, 46000, 44000);
                p.VX = 310;
                var ball = new MatchBall { X = 45000, Y = 40000, VX = 650, VY = 105, Action = MatchAction.Through };
                engine.Think(p, Field(p), ball, -1, 0, new TeamPlan(), 0, 0, new SimulationRandom(seed));
                return p.TargetY;
            }
            var observations = Enumerable.Range(10, 32).Select(i => Target((ulong)i)).ToArray();
            Assert.That(Target(10), Is.EqualTo(observations[0]));
            Assert.That(observations.Distinct().Count(), Is.GreaterThan(4));
            Assert.That(observations.Max() - observations.Min(), Is.LessThan(5000));
        }

        [Test]
        public void JudgingAnIncomingHighBallHasBoundedAndReproducibleUncertainty()
        {
            int Target(ulong seed)
            {
                var p = Player(8, 77100, 34000);
                p.FacingX = -1000;
                var ball = new MatchBall { X = 72200, Y = 26000, Z = 3400, VX = 300, VY = 530, VZ = 70 };
                engine.Think(p, Field(p), ball, -1, 0, new TeamPlan(), 0, 0, new SimulationRandom(seed));
                return p.TargetY;
            }
            var observations = Enumerable.Range(10, 32).Select(i => Target((ulong)i)).ToArray();
            Assert.That(Target(10), Is.EqualTo(observations[0]));
            Assert.That(observations.Distinct().Count(), Is.GreaterThan(4));
            Assert.That(observations.Max() - observations.Min(), Is.LessThan(6000));
        }
    }
}
