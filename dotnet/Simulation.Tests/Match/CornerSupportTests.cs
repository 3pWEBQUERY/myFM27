using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CornerTakerDropsDownHisWingWhileHisOwnCrossIsInFlight(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            var kick = DeliverCorner(game);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            int inside = edge == 0 ? 1 : -1;
            int x = p.X, y = p.Y;
            for (int step = 1; step <= 20; step++)
            {
                int vx = p.VX, vy = p.VY;
                game.Step();
                Assert.That(game.Ball.LastTouch, Is.EqualTo(p.Index));
                Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Cross));
                Assert.That((kick.X - p.TargetX) * p.Direction, Is.EqualTo(11000));
                Assert.That((p.TargetY - edge) * inside, Is.EqualTo(5500));
                Assert.That(MatchMath.Length(p.VX - vx, p.VY - vy),
                    Is.LessThanOrEqualTo(Motion.AccelerationLimit(p)));
                Assert.That(MatchMath.Length(p.VX, p.VY), Is.LessThanOrEqualTo(Motion.SpeedLimit(p)));
            }
            Assert.That((x - p.X) * p.Direction, Is.GreaterThan((p.Y - y) * inside));
            Assert.That((p.Y - y) * inside, Is.Positive);
        }

        [TestCase(59, 8, 9)]
        [TestCase(85, 7, 9)]
        [TestCase(1105, 3, 8)]
        public void CornerTakerGetsBackOnsideBeforeTheFirstHeadedReturn(int seed, int home, int away)
        {
            var game = Data.Value.Create((ulong)seed, home, away);
            while (!game.Finished)
            {
                game.Step();
                var last = game.Events.Last();
                if (last.Kind == EventKind.Pass && last.Restart == Restart.Corner) break;
            }
            var kick = game.Events.Single(e => e.Kind == EventKind.Pass && e.Restart == Restart.Corner);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            while (game.Tick - kick.Tick < 60 && game.Ball.LastTouch == p.Index)
                game.Step();
            var returned = game.Events.Single(e => e.Tick == game.Tick && e.Kind == EventKind.Pass);
            Assert.That(returned.Side, Is.EqualTo(p.Side));
            Assert.That(returned.PlayerId, Is.Not.EqualTo(p.PersonId));
            Assert.That(returned.Action, Is.EqualTo(MatchAction.Clear));
            int second = game.Players.Where(q => q.Side != p.Side && q.Active)
                .Select(q => q.X * p.Direction).OrderByDescending(x => x).Skip(1).First();
            int line = Math.Max(second, returned.X * p.Direction);
            Assert.That(p.X * p.Direction - line, Is.LessThanOrEqualTo(0),
                $"Startwert {seed}, Schritt {game.Tick}, Vorsprung in mm");
        }

        [TestCase(60, true)]
        [TestCase(61, false)]
        public void CornerRunExpiresEvenWhenTheLastCrossIsStillVisible(int elapsed, bool supporting)
        {
            var game = PrepareCorner(1, 68000);
            var kick = DeliverCorner(game);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            game.Step();
            int now = kick.Tick + elapsed;
            p.FacingX = 0; p.FacingY = -1000;
            p.Vision.NextScan = now + 1;
            var ball = game.Ball;
            ball.X = 8900; ball.Y = 27000; ball.Age = elapsed - 1;
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, ball, -1, 1,
                new TeamPlan(), now, 0, new SimulationRandom(33));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(now));
            Assert.That((p.TargetX, p.TargetY) == (11000, 62500), Is.EqualTo(supporting));
        }

        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        public void CornerTakerCannotCollectHisOwnDelivery(int side, int edge)
        {
            var game = PrepareCorner(side, edge);
            var kick = DeliverCorner(game);
            game.Step();
            game.Take(game.Players.Single(q => q.PersonId == kick.PlayerId));
            var restart = game.Events.Last();
            Assert.That(restart.Restart, Is.EqualTo(Restart.IndirectFreeKick));
            Assert.That(restart.Side, Is.EqualTo(1 - side));
        }

        [TestCase("neue Flanke", false)]
        [TestCase("neue Flanke", true)]
        [TestCase("Klärung", false)]
        [TestCase("Klärung", true)]
        [TestCase("Kontrolle", false)]
        [TestCase("Kontrolle", true)]
        [TestCase("Ballverlust", false)]
        [TestCase("Ballverlust", true)]
        public void CornerSupportReactsOnlyToAnObservedChange(string change, bool visible)
        {
            var game = PrepareCorner(0, 0);
            var kick = DeliverCorner(game);
            var p = game.Players.Single(q => q.PersonId == kick.PlayerId);
            game.Step();
            int now = p.NextThink;
            p.FacingX = 0; p.FacingY = visible ? 1000 : -1000;
            p.Vision.NextScan = now + 20;
            var ball = game.Ball;
            ball.X = p.X; ball.Y = 8000; ball.Age = now - kick.Tick - 1;
            int owner = -1, team = 0;
            switch (change)
            {
                case "neue Flanke": ball.Age = 0; break;
                case "Klärung": ball.Action = MatchAction.Clear; break;
                case "Kontrolle":
                    owner = 8;
                    game.Players[owner].X = ball.X; game.Players[owner].Y = ball.Y;
                    break;
                case "Ballverlust": team = 1; break;
            }
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, ball, owner, team,
                new TeamPlan(), now, 0, new SimulationRandom(66));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(visible ? now : kick.Tick + 1));
            Assert.That((p.TargetX, p.TargetY) == (94000, 5500), Is.EqualTo(!visible));
        }
    }
}
