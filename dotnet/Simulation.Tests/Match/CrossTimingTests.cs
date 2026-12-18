using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 68000)]
        public void SameUncontestedCrossHasTheSameReachForBothPlayers(int side, int edge)
        {
            (int x, int y) Meet(bool attack)
            {
                var (game, p, runner, kicker) = IncomingCorner(side, edge, wideCover: false);
                runner.Active = kicker.Active = false;
                var ball = game.Ball;
                ball.X = p.X; ball.Y = p.Y + (edge == 0 ? -9200 : 9200);
                ball.VX = 0; ball.VY = edge == 0 ? 600 : -600;
                ball.Z = 960; ball.VZ = -320; ball.Age = 30;
                var engine = new DecisionEngine(Data.Value.RoleText);
                engine.Think(p, game.Players, ball, -1, attack ? side : 1 - side,
                    new TeamPlan(), 100, 0, new SimulationRandom(104));
                Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(100));
                return (p.TargetX, p.TargetY);
            }
            Assert.That(Meet(true), Is.EqualTo(Meet(false)));
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void AStretchedHeaderIsHarderToDirectAtGoal(int side, int wing)
        {
            int Attempts(int offset)
            {
                int count = 0;
                for (ulong seed = 20; seed < 84; seed++)
                {
                    var game = Game(seed);
                    var p = game.Players[side * 11 + 9];
                    game.SetScene(-1);
                    foreach (var q in game.Players) q.Active = q == p;
                    p.X = side == 0 ? 97500 : 7500;
                    p.Y = 34000;
                    p.FacingX = p.Direction * 1000;
                    p.FacingY = 0;
                    var ball = game.Ball;
                    ball.X = p.X; ball.Y = p.Y + wing * offset;
                    ball.VY = wing * 550; ball.VZ = -270;
                    ball.Z = 1850; ball.Age = 30;
                    ball.Action = MatchAction.Cross;
                    Assert.That(Duels.CanReachHeader(p, ball), Is.True);
                    game.Take(p, airborne: true);
                    if (ball.Action == MatchAction.Shoot) count++;
                }
                return count;
            }
            int clean = Attempts(180);
            int reaching = Attempts(920);
            Assert.That(reaching, Is.LessThan(clean));
            Assert.That(reaching, Is.Positive);
        }
    }
}
