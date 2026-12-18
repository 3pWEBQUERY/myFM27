using System;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class MovementTests
    {
        [TestCase(Acceleration)]
        [TestCase(Pace)]
        [TestCase(Agility)]
        [TestCase(FirstTouch)]
        [TestCase(Footwork)]
        [TestCase(Strength)]
        [TestCase(Balance)]
        [TestCase(Stamina)]
        [TestCase(NaturalFitness)]
        [TestCase(Resilience)]
        [TestCase(SprintRecovery)]
        [TestCase(Tackling)]
        [TestCase(Anticipation)]
        [TestCase(Aggression)]
        [TestCase(Dribbling)]
        [TestCase(Bravery)]
        [TestCase(Jumping)]
        [TestCase(GoalPositioning)]
        [TestCase(CommandOfArea)]
        [TestCase(ClaimingCrosses)]
        [TestCase(RushingOut)]
        [TestCase(Handling)]
        [TestCase(Reflexes)]
        [TestCase(OneOnOnes)]
        [TestCase(SavingPenalties)]
        [TestCase(Punching)]
        public void FivePointEffect(PlayerAttribute attribute)
        {
            var a = attribute >= Handling ? Keeper() : Player();
            var b = attribute >= Handling ? Keeper() : Player();
            b.Boost(attribute, 5);
            Assert.That(b.Skill(attribute) - a.Skill(attribute), Is.EqualTo(5));
            int before = Metric(a, attribute);
            int after = Metric(b, attribute);
            TestContext.Progress.WriteLine($"Bewegung {attribute} +5: {before} -> {after}");
            if (attribute is Stamina or NaturalFitness or Resilience or Balance or Strength or GoalPositioning)
                Assert.That(after, Is.LessThan(before));
            else
                Assert.That(after, Is.GreaterThan(before));
        }

        private int Metric(MatchPlayer player, PlayerAttribute attribute)
        {
            switch (attribute)
            {
                case Acceleration:
                    Run(player, 8);
                    return (int)player.Distance;
                case Pace:
                    Run(player, 45);
                    return player.VX;
                case Agility:
                    player.TargetX = player.X;
                    player.TargetY += 9000;
                    Motion.Step(player);
                    return player.FacingY;
                case FirstTouch:
                case Footwork:
                    player.FacingX = 0;
                    player.FacingY = 1000;
                    Motion.Receive(player, new MatchBall { X = player.X, Y = player.Y, VX = 420 });
                    return player.FacingX;
                case Strength:
                case Balance:
                    var other = Player(17);
                    other.X += 200;
                    Motion.Separate(player, other);
                    return 20000 - player.X;
                case Stamina:
                case NaturalFitness:
                case Resilience:
                    return FatigueAfterMatch(player);
                case SprintRecovery:
                    player.Sprint = 0;
                    player.Speed = 50;
                    Run(player, 80);
                    return player.Sprint;
                case Tackling:
                case Anticipation:
                case Dribbling:
                case Aggression:
                    return GroundOutcome(player, attribute);
                case Jumping:
                case Bravery:
                    var rival = Player(17);
                    var ball = new MatchBall { X = player.X, Y = player.Y, Z = 1970, Age = 14, VZ = -74 };
                    int wins = 0;
                    var rng = new SimulationRandom(845);
                    for (int i = 0; i < 1000; i++)
                        if (Duels.Air(player, rival, ball, rng) == player) wins++;
                    return wins;
                case GoalPositioning:
                    Keeping.Position(player, new MatchBall { X = 22000, Y = 46500 });
                    return Math.Abs(12500 * player.TargetX / 22000 - (player.TargetY - 34000));
                case RushingOut:
                    Keeping.Position(player, new MatchBall { X = 9200, Y = 34000, Action = MatchAction.Dribble });
                    return player.TargetX;
                case CommandOfArea:
                    Keeping.Position(player, new MatchBall
                    {
                        X = 8000,
                        Y = 26900,
                        Z = 2500,
                        VY = 470,
                        Action = MatchAction.Cross
                    });
                    return player.Speed;
                default:
                    return Saves(player, attribute);
            }
        }

        private int GroundOutcome(MatchPlayer player, PlayerAttribute attribute)
        {
            var rival = Player(17);
            rival.FacingX = -1000;
            rival.X += 850;
            var rng = new SimulationRandom(1245);
            int result = 0;
            for (int i = 0; i < 3000; i++)
            {
                var outcome = attribute == Dribbling
                    ? Duels.Challenge(rival, player, 65, rng)
                    : Duels.Challenge(player, rival, 65, rng);
                if (attribute == Aggression ? outcome >= DuelResult.Foul :
                    attribute == Dribbling ? outcome == DuelResult.Miss : outcome == DuelResult.Won)
                    result++;
            }
            return result;
        }

        private static int Saves(MatchPlayer player, PlayerAttribute attribute)
        {
            int metric = 0;
            var rng = new SimulationRandom(621);
            for (int offset = 0; offset < 3000; offset += 5)
            {
                var ball = Shot(34000 + offset, 8);
                if (attribute is ClaimingCrosses or Punching)
                {
                    ball.Action = MatchAction.Cross;
                    ball.Z = 2130;
                    ball.Age = 22;
                }
                if (attribute == OneOnOnes) ball.Action = MatchAction.Dribble;
                var outcome = Keeping.TrySave(player, ball, attribute == SavingPenalties, rng);
                if (attribute == Handling || attribute == ClaimingCrosses)
                    metric += outcome == SaveResult.Caught ? 1 : 0;
                else if (attribute == Punching)
                    metric += outcome == SaveResult.Punched ? ball.VX : 0;
                else if (outcome != SaveResult.Miss)
                    metric++;
            }
            return metric;
        }
    }
}
