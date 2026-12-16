using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 0, 0, false, true)]
        [TestCase(1, 0, 0, false, true)]
        [TestCase(0, 1, 0, false, false)]
        [TestCase(1, 1, 0, false, false)]
        [TestCase(0, -2, 320, false, true)]
        [TestCase(1, -2, 320, false, true)]
        [TestCase(0, -2, 321, false, false)]
        [TestCase(1, -2, 321, false, false)]
        [TestCase(0, -2, -410, false, false)]
        [TestCase(1, -2, -410, false, false)]
        [TestCase(0, -2, 410, true, true)]
        [TestCase(1, -2, 410, true, true)]
        public void UnseenTackleCannotFollowTheTrueBallBeyondThePredictedContact(
            int side, int extraTicks, int lateralError, bool inSight, bool expected)
        {
            var match = Game(226);
            var carrier = match.Players[side * 11 + 3];
            var rival = match.Players[(1 - side) * 11 + 9];
            foreach (var p in match.Players) p.Active = p == carrier || p == rival;
            int sign = carrier.Direction;
            carrier.X = carrier.TargetX = side == 0 ? 13000 : 92000;
            carrier.Y = carrier.TargetY = 34000;
            rival.X = rival.TargetX = carrier.X + sign * 1020;
            rival.Y = rival.TargetY = carrier.Y;
            rival.FacingX = -sign * 1000;
            rival.LookX = (inSight ? -sign : sign) * 1000;
            rival.LookY = rival.FacingY = 0;
            rival.ViewCos = -350;
            match.SetScene(carrier.Index);
            carrier.NextThink = rival.NextThink = 30;
            match.Ball.X = carrier.X + 310 * sign;
            // Beide Orte liegen vor dem Spieler in Reichweite. Ein Blick
            // zurück lässt nur den zuvor erwarteten Kontakt zu.
            int horizon = 3 + rival.Skill(PlayerAttribute.Anticipation);
            int age = horizon + extraTicks;
            int steps = System.Math.Min(age, horizon);
            rival.Vision.Ball.See(match.Ball.X - 50 * steps * sign, match.Ball.Y + lateralError,
                sign * 50, 0, 1 - age);
            Assert.That(PitchVision.Visible(rival, match.Ball.X, match.Ball.Y), Is.EqualTo(inSight));
            match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Duel), Is.EqualTo(expected));
        }
    }
}
