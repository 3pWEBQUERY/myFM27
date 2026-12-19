using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Aufzeichnung 4BX, Startwert 129, Spieler 326. Beim Kontakt 94134
        // ist die Sichtung einen Schritt alt. Gegner 23 erreicht den Spieler
        // erst nach der Annahme. Er bleibt beim Entscheid ausser Sicht.
        [TestCase(0)]
        [TestCase(1)]
        public void FirstTouchRecognisesTheDiagonalRunFromThePreviousObservation(int side)
        {
            var (game, p, rival) = PressedInterception(side, 1, depth: 4318, pass: MatchAction.Lead);
            int d = p.Direction;
            p.VX = -91 * d;
            p.VY = -178 * d;
            p.Vision.Contacts[rival.Index].See(p.X - d * 554, p.Y - d * 996, 0, -d * 112, -1);
            rival.X = 48000;
            game.Ball.X = p.X + 525 * d;
            game.Ball.Y = p.Y - 742 * d;
            game.Take(p);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(game.Ball.VY * d, Is.Negative);
        }

        [TestCase(0, 1)]
        [TestCase(0, 2)]
        [TestCase(0, 3)]
        [TestCase(0, 4)]
        [TestCase(1, 1)]
        [TestCase(1, 2)]
        [TestCase(1, 3)]
        [TestCase(1, 4)]
        public void FirstTouchSeesClosingOpponentThroughoutTheControlWindow(int side, int enter)
        {
            var (game, p, rival) = PressedInterception(side, pass: MatchAction.Lead);
            int d = p.Direction;
            p.VX = 50 * d;
            p.VY = 110;
            p.Vision.Contacts[rival.Index].See(p.X + d * (1120 + enter * 200), p.Y, -150 * d, 110, 0);
            // Ohne neuen Blick bleiben nur die vorigen Beobachtungen verfügbar.
            rival.X = 52000;
            rival.VX = 0;
            game.Take(p);
            Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Pass && e.Action == MatchAction.Clear), Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void FirstTouchDoesNotInventAChallengePastTheHorizonOrBesideTheRun(int side)
        {
            foreach (var (x, y, vx, vy) in new[] {
                (1921, 0, -200, 0), (1200, 0, 0, 0), (1200, 0, 200, 0),
                (1300, 1121, -340, 0), (1350, 0, -150, 350) })
            {
                var (game, p, rival) = PressedInterception(side);
                int d = p.Direction;
                p.VX = -40 * d;
                p.VY = -50;
                p.Vision.Contacts[rival.Index].See(p.X + d * x, p.Y + y, p.VX + d * vx, p.VY + vy, 0);
                game.Take(p);
                Assert.That(game.Ball.Action, Is.EqualTo(MatchAction.Hold), $"({x}, {y}) / ({vx}, {vy})");
            }
        }

        [TestCase(0, 0, true)]
        [TestCase(1, 0, true)]
        [TestCase(0, 1, false)]
        [TestCase(1, 1, false)]
        public void FirstTouchCountsTimeSinceTheObservationOnlyOnce(int side, int age, bool clear)
        {
            var (game, p, rival) = PressedInterception(side, age);
            int d = p.Direction;
            p.Boost(PlayerAttribute.Anticipation, -20);
            p.VX = p.VY = 0;
            p.Vision.Contacts[rival.Index].See(p.X + d * (1920 + 200 * age), p.Y, -200 * d, 0, -age);
            game.Take(p);
            Assert.That(game.Ball.Action, Is.EqualTo(clear ? MatchAction.Clear : MatchAction.Hold));
        }

        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        public void FirstTouchRequiresAValidObservationOfTheIncomingRunner(int side, bool visible)
        {
            var (game, p, rival) = PressedInterception(side);
            int d = p.Direction;
            p.VX = p.VY = 0;
            p.Vision.Contacts[rival.Index].See(p.X + 1750 * d, p.Y, -225 * d, 0, 0);
            p.Vision.Contacts[rival.Index].Known = visible;
            game.Take(p);
            Assert.That(game.Ball.Action, Is.EqualTo(visible ? MatchAction.Clear : MatchAction.Hold));
        }
    }
}
