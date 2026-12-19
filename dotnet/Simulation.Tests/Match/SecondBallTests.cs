using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, false)]
        [TestCase(1, 0, false)]
        [TestCase(0, 18, true)]
        [TestCase(1, 18, true)]
        public void AnUnmarkedHeaderRequiresEnoughTimeToJump(int side, int age, bool reachable)
        {
            var match = Game(71);
            match.SetScene(-1);
            var player = match.Players[side * 11 + 2];
            foreach (var p in match.Players) p.Active = p == player;
            player.NextThink = 30;
            player.X = player.TargetX = 48000;
            player.Y = player.TargetY = 34000;
            player.Boost(PlayerAttribute.Jumping, 20);
            player.Boost(PlayerAttribute.Anticipation, 20);
            var ball = match.Ball;
            ball.LastTouch = (1 - side) * 11 + 6;
            ball.Action = MatchAction.Cross;
            ball.X = player.X - 160; ball.VX = 160;
            ball.Y = player.Y; ball.VZ = 12;
            ball.Z = 10 * player.Profile.JumpReachCm + 100;
            ball.Age = age;
            match.Step();
            Assert.That(ball.LastTouch == player.Index, Is.EqualTo(reachable));
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Pass), Is.EqualTo(reachable));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void AChallengeDoesNotDisableAnotherPlayerWhoCanWinTheLooseBall(int side, bool fresh)
        {
            // Die beiden Teilnehmer eines Zweikampfs müssen sich erst
            // fangen. Ein weiterer Spieler kann nachsetzen.
            for (ulong seed = 1; seed <= 20; seed++)
            {
                var match = Game(seed);
                var carrier = match.Players[side * 11 + 7];
                var marker = match.Players[(1 - side) * 11 + 2];
                var cover = match.Players[side * 11 + 9];
                foreach (var p in match.Players) p.Active = p == carrier || p == marker;
                int sign = carrier.Direction;
                carrier.X = carrier.TargetX = 48000;
                carrier.Y = carrier.TargetY = 34000;
                marker.X = marker.TargetX = carrier.X + 800 * sign;
                marker.Y = marker.TargetY = carrier.Y;
                match.SetScene(carrier.Index);
                carrier.NextThink = marker.NextThink = 30;
                match.Ball.X += 350 * sign;
                marker.Vision.Ball.See(match.Ball.X, match.Ball.Y, 0, 0, 0);
                match.Step();
                if (match.Query().Owner != marker.Index) continue;
                carrier.Active = !fresh;
                cover.Active = fresh;
                var next = fresh ? cover : carrier;
                next.X = next.TargetX = marker.X - sign * 800;
                next.Y = next.TargetY = marker.Y;
                next.NextThink = marker.NextThink = 30;
                next.Vision.Ball.See(match.Ball.X, match.Ball.Y, 0, 0, match.Tick);
                for (int i = 0; i < 4; i++) match.Step();
                Assert.That(match.Events.Any(e => e.Kind == EventKind.Duel &&
                    e.PlayerId == next.PersonId), Is.EqualTo(fresh));
                return;
            }
            Assert.Fail("Ausgangslage ohne gewonnenen Zweikampf.");
        }
    }
}
