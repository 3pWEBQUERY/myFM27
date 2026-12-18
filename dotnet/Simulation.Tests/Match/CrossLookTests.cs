using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0)]
        [TestCase(1)]
        public void SearchTheOtherSideAfterTheExpectedCrossDoesNotReappear(int side)
        {
            var (game, p, _, _) = IncomingCorner(side, 0);
            p.Boost(PlayerAttribute.Vision, 20);
            var ball = game.Ball;
            ball.X = p.X; ball.Y = p.Y - 16000;
            ball.VX = 0; ball.VY = 500;
            ball.Action = MatchAction.Cross;
            void Observe(int tick) => p.Vision.Observe(p, game.Players, ball, -1, 1 - side, tick);

            p.FacingX = 0; p.FacingY = -1000;
            Observe(1);
            p.FacingY = 1000;
            ball.Y += 4000;
            Observe(9);
            // Der abgefälschte Ball bleibt beim Blick nach vorn unsichtbar.
            p.FacingY = -1000;
            ball.Y = p.Y + 5000;
            ball.Action = MatchAction.Clear;
            Observe(17);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(p.Vision.BallAction, Is.EqualTo(MatchAction.Cross));
            Observe(25);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(25));
            Assert.That(p.Vision.BallAction, Is.EqualTo(MatchAction.Clear));
        }

        // Nach dem Start zum Kopfball dreht sich der Spieler zurück zur
        // Hereingabe. Beim nächsten Blick hat er den Ball wieder vor sich.
        [TestCase(0, 0, true, false)]
        [TestCase(0, 68000, true, false)]
        [TestCase(1, 0, true, false)]
        [TestCase(1, 68000, true, false)]
        [TestCase(0, 0, false, false)]
        [TestCase(1, 68000, false, false)]
        [TestCase(0, 0, true, true)]
        [TestCase(1, 68000, true, true)]
        public void TurningBackTowardsALostCrossDoesNotForceALookAway(
            int side, int edge, bool turned, bool deflected)
        {
            var (game, p, _, _) = IncomingCorner(side, edge);
            int wing = edge == 0 ? -1 : 1;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y + wing * 16000;
            b.VX = 0; b.VY = -wing * 500; b.Z = 3850; b.VZ = 100;
            p.FacingX = 0; p.FacingY = wing * 1000;
            p.Vision.Observe(p, game.Players, b, -1, 1 - side, 1);
            p.FacingY = -wing * 1000;
            for (int i = 0; i < 8; i++) BallPhysics.Step(b, PitchSurface.Dry);
            p.Vision.Observe(p, game.Players, b, -1, 1 - side, 9);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
            if (turned) p.FacingY = wing * 1000;
            for (int i = 0; i < 8; i++) BallPhysics.Step(b, PitchSurface.Dry);
            // Eine ungesehene Ablenkung hinter den Spieler darf die
            // Blickrichtung vor der Beobachtung nicht verraten.
            if (deflected)
            {
                b.Y = p.Y - wing * 5000;
                b.Action = MatchAction.Clear;
            }
            p.Vision.Observe(p, game.Players, b, -1, 1 - side, 17);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(deflected ? 1 : 17));
        }
    }
}
