using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        public void HighSwitchTracksOnlyARunnerStillInViewAtRelease(int side, bool visible)
        {
            var match = Game();
            var passer = match.Players[11 * side + 8];
            var runner = match.Players[11 * side + 5];
            var marker = match.Players[11 * (1 - side) + 6];
            foreach (var p in match.Players) p.Active = p == passer || p == runner || p == marker;

            int x = side == 0 ? 78000 : 27000;
            passer.X = passer.TargetX = runner.X = marker.X = marker.TargetX = x;
            passer.Y = passer.TargetY = 52000;
            runner.Y = runner.TargetY = 16000;
            marker.Y = marker.TargetY = 34000;
            runner.TargetX = x + runner.Direction * 7000;
            runner.VX = runner.Direction * 120;
            runner.Speed = 120;
            match.SetScene(passer.Index);
            foreach (var p in match.Players) p.NextThink = 12;
            passer.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 0, 0, 0);
            passer.LookX = passer.FacingX = 0;
            passer.FacingY = -1000;
            passer.LookY = visible ? -1000 : 1000;
            passer.ViewCos = -350;
            passer.Action = MatchAction.Switch;
            passer.Receiver = runner.Index;
            passer.AimX = x;
            passer.AimY = runner.Y;

            // Ein Gegner in der Mitte sperrt den flachen Pass, die hohe
            // Verlagerung kann ihn trotzdem im vorgesehenen Moment überspielen.
            for (int tick = 0; tick < 4; tick++) match.Step();
            var pass = match.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(pass.Action, Is.EqualTo(MatchAction.Switch));
            Assert.That(pass.TargetId, Is.EqualTo(runner.PersonId));
            Assert.That(match.Ball.VZ, Is.Positive);
            if (visible)
                Assert.That((pass.EndX - runner.X) * runner.Direction, Is.InRange(1, 4200));
            else
                Assert.That(pass.EndX, Is.EqualTo(x));
        }
    }
}
