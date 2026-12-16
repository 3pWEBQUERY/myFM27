using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, false, 425, true)]
        [TestCase(0, true, 425, true)]
        [TestCase(1, false, 425, true)]
        [TestCase(1, true, 425, true)]
        [TestCase(0, false, 650, false)]
        [TestCase(1, true, 650, false)]
        public void PressingChallengeUsesTheSameReachRegardlessOfSlotOrder(
            int side, bool swapSlots, int ballOffset, bool flankChallenges)
        {
            var game = Game(59);
            var carrier = game.Players[11 * side + 3];
            var front = game.Players[11 * (1 - side) + (swapSlots ? 9 : 8)];
            var flank = game.Players[11 * (1 - side) + (swapSlots ? 8 : 9)];
            int sign = carrier.Direction;
            carrier.X = side == 0 ? 12000 : 93000;
            carrier.Y = 34000;
            game.SetScene(carrier.Index);
            game.Ball.X += sign * ballOffset;
            front.X = carrier.X + sign * 1000; front.Y = carrier.Y;
            front.FacingX = -sign * 1000; front.FacingY = 0;
            flank.X = carrier.X; flank.Y = carrier.Y + sign * 950;
            flank.FacingX = 0; flank.FacingY = -sign * 1000;
            foreach (var p in game.Players)
            {
                p.Active = p == carrier || p == front || p == flank;
                p.TargetX = p.X; p.TargetY = p.Y;
                p.NextThink = 10;
                p.LookX = p.FacingX; p.LookY = p.FacingY;
                p.Vision.Ball.See(game.Ball.X, game.Ball.Y, 0, 0, 0);
            }
            // Der seitliche Spieler steht näher am Ballführenden. Bei
            // 425 mm Vorlage erreicht er den Ball, bei 650 mm nicht mehr.
            game.Step();
            var duel = game.Events.Single(e => e.Kind == EventKind.Duel);
            Assert.That(duel.PlayerId, Is.EqualTo((flankChallenges ? flank : front).PersonId));
        }

        [TestCase(0, 12, 0, false)]
        [TestCase(1, 12, 0, false)]
        [TestCase(0, 4, 300, true)]
        [TestCase(1, 4, 300, true)]
        [TestCase(0, 4, 550, false)]
        [TestCase(1, 4, 550, false)]
        [TestCase(0, 4, -300, false)]
        [TestCase(1, 4, -300, false)]
        public void PressingChallengeDuringGlanceNeedsAReachableObservedTrajectory(
            int side, int elapsed, int velocity, bool expected)
        {
            var game = Game(59);
            var carrier = game.Players[11 * side + 3];
            var defender = game.Players[11 * (1 - side) + 9];
            foreach (var q in game.Players) q.Active = q == carrier || q == defender;
            int sign = carrier.Direction;
            carrier.X = carrier.TargetX = side == 0 ? 12000 : 93000;
            carrier.Y = carrier.TargetY = 34000;
            defender.X = defender.TargetX = carrier.X + 810 * sign;
            defender.Y = defender.TargetY = carrier.Y;
            game.SetScene(carrier.Index);
            game.Ball.X += 310 * sign;
            defender.FacingX = -1000 * sign; defender.FacingY = 0;
            defender.LookX = 1000 * sign; defender.LookY = 0; defender.ViewCos = -350;
            carrier.NextThink = defender.NextThink = 20;
            // Alle Fälle haben beim nächsten Schritt dieselbe echte
            // Ballposition. Nur die zuvor beobachtete Bewegung ist bekannt.
            int seenX = game.Ball.X - 300 * sign * elapsed;
            defender.Vision.Ball.See(seenX, game.Ball.Y, sign * velocity, 0, 1 - elapsed);
            Assert.That(PitchVision.Visible(defender, game.Ball.X, game.Ball.Y), Is.False);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Duel), Is.EqualTo(expected));
        }
    }
}
