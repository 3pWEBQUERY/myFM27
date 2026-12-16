using System;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private (MatchEngine Game, MatchPlayer Marker, MatchPlayer Runner, MatchPlayer Kicker)
            IncomingCorner(int side, int edge, bool screened = false, bool wideCover = true)
        {
            // Relative Positionen bei der Ecke in 4F, Startwert 104. In der
            // Spiegelung wechseln sowohl Torseite als auch Flügel.
            var game = Game(104);
            game.SetScene(-1);
            foreach (var p in game.Players) p.Active = false;
            int sign = side == 0 ? 1 : -1;
            int X(int d) => side == 0 ? d : 105000 - d;
            int Y(int y) => edge == 0 ? 68000 - y : y;
            MatchPlayer Place(int index, int x, int y)
            {
                var p = game.Players[index];
                p.Active = true;
                p.X = p.TargetX = X(x);
                p.Y = p.TargetY = Y(y);
                p.NextThink = 30;
                return p;
            }
            var marker = Place(side * 11 + 4, 6850, 28500);
            marker.BaseX = X(27000); marker.BaseY = Y(60000);
            marker.DefRole = 12;
            var runner = Place((1 - side) * 11 + 8, 8000, 28500);
            var kicker = Place((1 - side) * 11 + 6, 0, 68000);
            if (wideCover) Place(side * 11 + 1, 6850, 45000);
            if (screened) Place(side * 11 + 2, 7500, 28900);
            var ball = game.Ball;
            ball.X = kicker.X;
            ball.Y = kicker.Y;
            ball.LastTouch = kicker.Index;
            ball.VX = sign * 100;
            ball.VY = edge == 0 ? 1000 : -1000;
            ball.VZ = 420;
            ball.Action = MatchAction.Cross;
            for (int i = 0; i < 16; i++) Motion.Face(marker, ball.X, ball.Y);
            return (game, marker, runner, kicker);
        }

        private static void AssessCross(MatchEngine game, MatchPlayer p, int tick = 1)
        {
            var engine = new DecisionEngine(Data.Value.RoleText);
            engine.Think(p, game.Players, game.Ball, -1, 1 - p.Side, new TeamPlan(), tick,
                0, new SimulationRandom(104));
        }

        [TestCase(0, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 0, true)]
        [TestCase(1, 68000, true)]
        [TestCase(0, 0, false)]
        [TestCase(1, 68000, false)]
        public void CrossCoverStaysGoalSideOfTheNearbyRunner(int side, int edge, bool wideCover)
        {
            var (game, p, runner, kicker) = IncomingCorner(side, edge, wideCover: wideCover);
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[kicker.Index].Known, Is.True);
            Assert.That(p.Vision.Contacts[runner.Index].Known, Is.True);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            Assert.That((runner.X - p.TargetX) * p.Direction, Is.Positive);
            Assert.That(Math.Abs(p.TargetY - runner.Y), Is.LessThan(2000));
        }

        [TestCase(0, 0)]
        [TestCase(0, 68000)]
        [TestCase(1, 0)]
        [TestCase(1, 68000)]
        public void CrossCoverContestsTheNearPostFromTheDeliverySide(int side, int edge)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge);
            runner.Y = p.Y = edge == 0 ? 28500 : 39500;
            for (int i = 0; i < 16; i++) Motion.Face(p, game.Ball.X, game.Ball.Y);
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            Assert.That(Math.Sign(p.TargetY - runner.Y), Is.EqualTo(Math.Sign(edge - runner.Y)));
            Assert.That((runner.X - p.TargetX) * p.Direction, Is.Positive);
            Assert.That(MatchMath.Distance(p.TargetX, p.TargetY, runner), Is.LessThan(1800));
        }

        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        public void CrossCoverOnlyHandsOverToACloserTeammateOnTheGoalSide(int side, bool goalSide)
        {
            var (game, p, runner, _) = IncomingCorner(side, 68000, screened: true);
            var cover = game.Players[side * 11 + 2];
            cover.X = runner.X + p.Direction * (goalSide ? -500 : 500);
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[cover.Index].Known, Is.True);
            Assert.That(p.Mark == runner.Index, Is.EqualTo(!goalSide));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossCoverDoesNotHandOverToAStaleSighting(int side)
        {
            var (game, p, runner, _) = IncomingCorner(side, 68000, screened: true);
            var mate = game.Players[side * 11 + 2];
            p.Vision.Contacts[mate.Index].See(mate.X, mate.Y, 0, 0, 0);
            mate.Y -= 10000;
            AssessCross(game, p, 20);
            Assert.That(p.Vision.Contacts[mate.Index].Known, Is.True);
            Assert.That(p.Vision.Contacts[mate.Index].SeenAt, Is.Zero);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
        }

        [TestCase(0, 380, false)]
        [TestCase(1, 380, false)]
        [TestCase(0, 0, true)]
        [TestCase(1, 0, true)]
        public void CrossCoverChecksThatTheTeammateCanStayWithTheRunner(int side, int lateralSpeed, bool handOver)
        {
            var (game, p, runner, _) = IncomingCorner(side, 68000, screened: true);
            game.Players[side * 11 + 2].VY = lateralSpeed;
            runner.VY = -240;
            AssessCross(game, p);
            Assert.That(p.Mark == runner.Index, Is.EqualTo(!handOver));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossCoverDoesNotDoubleMarkOrChaseADistantKicker(int side)
        {
            var (game, p, runner, kicker) = IncomingCorner(side, 68000, screened: true);
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[side * 11 + 2].Known, Is.True);
            Assert.That(p.Mark, Is.Not.EqualTo(runner.Index));
            Assert.That(p.Mark, Is.Not.EqualTo(kicker.Index));
            Assert.That(Math.Abs(p.TargetY - 34000), Is.LessThanOrEqualTo(20160));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossCoverCannotSeeAnUnobservedRunnerBehindTheDefender(int side)
        {
            var (game, p, runner, kicker) = IncomingCorner(side, 68000);
            runner.Y = 22500;
            AssessCross(game, p);
            Assert.That(p.Vision.Contacts[runner.Index].Known, Is.False);
            Assert.That(p.Mark, Is.Not.EqualTo(runner.Index));
            Assert.That(p.Mark, Is.Not.EqualTo(kicker.Index));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossCoverYieldsToAnImmediateInterception(int side)
        {
            var (game, p, runner, _) = IncomingCorner(side, 68000);
            p.Mark = runner.Index;
            var b = game.Ball;
            b.X = p.X;
            b.Y = p.Y + 750;
            b.Z = 1520;
            b.VZ = -140;
            b.VY = -240;
            b.Age = 40;
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(-1));
            Assert.That(MatchMath.Distance(p.TargetX, p.TargetY, p), Is.LessThan(1500));
        }

        [TestCase(0, 0, 10, 0, 1)]
        [TestCase(1, 68000, 10, 0, 1)]
        [TestCase(0, 68000, 11, 180, 12)]
        [TestCase(1, 0, 11, 180, 12)]
        [TestCase(0, 0, 10, 180, 20)]
        [TestCase(1, 68000, 10, 180, 20)]
        [TestCase(0, 68000, 12, 0, 10)]
        [TestCase(1, 0, 12, 0, 10)]
        public void ACornerMarkerAimsWithinHeadingRangeOfThePredictedShoulder(
            int side, int edge, int role, int closing, int skill)
        {
            var (game, p, runner, _) = IncomingCorner(side, edge, wideCover: false);
            p.DefRole = role;
            foreach (var attribute in new[] { PlayerAttribute.Marking, PlayerAttribute.Positioning })
                p.Boost(attribute, skill - p.Skill(attribute));
            runner.VX = -closing * p.Direction;
            runner.VY = edge == 0 ? -55 : 55;
            AssessCross(game, p);
            Assert.That(p.Mark, Is.EqualTo(runner.Index));
            int dx = runner.X + 4 * runner.VX - p.TargetX;
            int dy = p.TargetY - (runner.Y + 4 * runner.VY);
            int separation = MatchMath.Length(dx, dy);
            TestContext.Progress.WriteLine($"Eckendeckung {side}/{edge} · Rolle {role}, Anlauf {closing}, Abstand {separation} mm");
            Assert.That(dx * p.Direction, Is.Positive);
            Assert.That(Math.Sign(dy), Is.EqualTo(Math.Sign(edge - runner.Y)));
            Assert.That(separation, Is.InRange(600, Duels.FirstHeaderRange));
        }
    }
}
