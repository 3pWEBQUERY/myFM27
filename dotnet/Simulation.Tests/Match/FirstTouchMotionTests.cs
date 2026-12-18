using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class FirstTouchMotionTests
    {
        private static readonly Lazy<MatchFactory> Factory = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        private static MatchEngine Isolate(int side, out MatchPlayer player, out MatchPlayer rival)
        {
            var match = Factory.Value.Create(424, 5, 2);
            player = match.Players[side * 11 + 2];
            rival = match.Players[(1 - side) * 11 + 9];
            match.SetScene(-1);
            foreach (var q in match.Players) q.Active = q == player;
            player.Boost(PlayerAttribute.FirstTouch, 14 - player.Skill(PlayerAttribute.FirstTouch));
            player.X = 52000;
            player.Y = 34000;
            player.FacingX = player.Direction * 1000;
            player.FacingY = 0;
            var ball = match.Ball;
            ball.X = player.X;
            ball.Y = player.Y;
            ball.LastTouch = rival.Index;
            return match;
        }

        // Relative Lage nach Annahme der Flanke bei Schritt 51866 der
        // Partie 424. Gleiche Eingaben auch in umgekehrter Spielrichtung.
        [TestCase(0)]
        [TestCase(1)]
        public void ReceiverDoesNotSprintAwayFromAControllableFirstTouch(int side)
        {
            var match = Isolate(side, out var p, out _);
            int sign = p.Direction;
            var ball = match.Ball;
            match.Take(p);
            p.NextThink = 20;
            p.Action = MatchAction.Dribble;
            p.AimX = p.TargetX = p.X + 6400 * sign;
            p.AimY = p.TargetY = p.Y + 1900 * sign;
            p.Speed = 200;
            p.VX = sign * 97; p.VY = sign * 156;
            p.FacingX = sign * 380; p.FacingY = sign * 924;
            ball.X = p.X - 985 * sign; ball.Y = p.Y + 812 * sign;
            ball.VX = sign * 132; ball.VY = sign * 92;
            var expected = new MatchBall { X = ball.X, Y = ball.Y, VX = ball.VX, VY = ball.VY, Z = ball.Z };
            for (int i = 0; i < 10; i++)
            {
                int vx = p.VX, vy = p.VY;
                BallPhysics.Step(expected, PitchSurface.Dry);
                match.Step();
                Assert.That((ball.X, ball.Y), Is.EqualTo((expected.X, expected.Y)));
                Assert.That(MatchMath.Length(vx - p.VX, vy - p.VY), Is.LessThanOrEqualTo(40));
                Assert.That(match.Query().Owner, Is.EqualTo(p.Index));
            }
            Assert.That(MatchMath.Distance(ball.X, ball.Y, p), Is.LessThan(1000));
            Assert.That(p.TargetX, Is.EqualTo(p.AimX));
            Assert.That(p.TargetY, Is.EqualTo(p.AimY));
        }

        // Situation aus Schritt 63870. Der geplante Pass weist fast in
        // Gegenrichtung zum Lauf. Der Ball rollt während der Drehung weiter.
        [TestCase(0)]
        [TestCase(1)]
        public void PlayerStaysWithinReachDuringAContestedTurn(int side)
        {
            var match = Isolate(side, out var p, out var rival);
            int sign = p.Direction;
            rival.Active = true;
            rival.X = rival.TargetX = p.X + sign * 1560;
            rival.Y = rival.TargetY = p.Y - 700;
            rival.NextThink = 30;
            p.Vision.Ball.See(p.X, p.Y, 0, 0, 0);
            p.Vision.Contacts[rival.Index].See(rival.X, rival.Y, -180 * sign, 0, 0);
            match.Take(p);
            var ball = match.Ball;
            p.NextThink = 15;
            p.Receiver = side * 11 + 6;
            var outlet = match.Players[p.Receiver];
            outlet.Active = true;
            outlet.X = outlet.TargetX = p.X + 9248 * sign;
            outlet.Y = outlet.TargetY = p.Y + 3449 * sign;
            outlet.NextThink = 30;
            p.Action = MatchAction.Lead;
            p.AimX = p.TargetX = p.X + 9248 * sign; p.AimY = p.TargetY = p.Y + 3449 * sign;
            p.Speed = 75;
            p.VX = -75 * sign; p.VY = -188 * sign;
            p.FacingX = 397 * sign; p.FacingY = -918 * sign;
            ball.X = p.X - 339 * sign; ball.Y = p.Y - 849 * sign;
            ball.VX = -60 * sign; ball.VY = -136 * sign;
            Assert.That(match.BlockedPass(p), Is.True);
            for (int i = 0; i < 14; i++)
            {
                match.Step();
                Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.False);
                Assert.That(match.Query().Owner, Is.EqualTo(p.Index));
            }
            Assert.That(MatchMath.Distance(ball.X, ball.Y, p), Is.LessThan(1250));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ContactCannotBindABallThatIsAlreadyOutOfReach(int side)
        {
            var match = Isolate(side, out var p, out _);
            match.Take(p);
            p.NextThink = 20;
            var b = match.Ball;
            b.VX = 720 * p.Direction;
            b.X += 900 * p.Direction;
            p.TargetX = p.X + 6600 * p.Direction; p.TargetY = p.Y;
            p.Speed = 220;
            match.Step();
            Assert.That(match.Query().Owner, Is.EqualTo(-1));
            Assert.That(Math.Abs(b.X - p.X), Is.GreaterThan(1450));
            Assert.That(match.Events.Count(e => e.Kind == EventKind.Touch), Is.EqualTo(1));
        }

        [TestCase(0, 6, false)]
        [TestCase(1, 6, false)]
        [TestCase(0, 6, true)]
        [TestCase(1, 6, true)]
        public void OpponentIsProjectedFromLastSightingExactlyOnce(int side, int age, bool predicted)
        {
            int Cushion(int elapsed)
            {
                var match = Isolate(side, out var p, out var q);
                q.Active = true;
                int direction = p.Direction;
                ref var seen = ref p.Vision.Contacts[q.Index];
                seen.See(p.X + (1400 + 250 * elapsed) * direction, p.Y, -250 * direction, 0, -elapsed);
                if (predicted) seen.Predict(0, 30, 4);
                match.Ball.VX = -200 * direction;
                match.Take(p);
                return match.Ball.VX * direction;
            }
            Assert.That(Cushion(age), Is.EqualTo(Cushion(0)));
        }

        [Test]
        public void ExpiredOpponentPositionDoesNotSteerTheFirstTouch()
        {
            int Take(bool shown)
            {
                var match = Isolate(0, out var p, out var q);
                q.Active = true;
                if (shown) p.Vision.Contacts[q.Index].See(p.X + 2400, p.Y, -90, 0, -25);
                match.Take(p);
                return match.Ball.VX;
            }
            Assert.That(Take(true), Is.EqualTo(Take(false)));
        }
    }
}
