using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [Test]
        public void ATwoStepPassLeavesTooLittleTimeToLungeSideways()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[13];
            p.X = p.TargetX = 62000; p.Y = p.TargetY = 31500;
            p.NextThink = 7; p.Reaction = 9;
            var b = game.Ball;
            b.X = p.X - 780; b.Y = p.Y - 460; b.VY = 460;
            b.LastTouch = 3; b.Action = MatchAction.Foot; b.Age = 1;
            game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
        }

        [TestCase(3, 1)]
        [TestCase(14, -1)]
        public void RetreatingDefenderCanHeadACrossPastHisOwnPost(int index, int direction)
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[index];
            p.X = direction == 1 ? 6500 : 98500;
            p.VX = -200 * direction; p.FacingX = -1000 * direction; p.Y = 26800;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y; b.Z = 1770; b.VY = -640; b.Action = MatchAction.Cross;
            game.Take(p, false, true);
            Assert.That(b.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That(b.VX * direction, Is.Negative);
            Assert.That(b.VY, Is.Negative);
            BallExit exit = BallExit.None;
            for (int i = 0; i < 200 && exit == BallExit.None; i++) exit = BallPhysics.Step(b, PitchSurface.Dry);
            Assert.That(exit, Is.EqualTo(direction == 1 ? BallExit.LeftEnd : BallExit.RightEnd));
        }

        [Test]
        public void ACloseDrivenCrossDeflectsOffTheDefendersShinBeforeHeCanControlIt()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[13];
            p.X = p.TargetX = 97000; p.Y = p.TargetY = 21500; p.NextThink = 12;
            var b = game.Ball;
            b.X = p.X + 110; b.Y = p.Y - 620; b.Z = 320; b.VY = 825;
            b.LastTouch = 5; b.Age = 1; b.Action = MatchAction.Cross;
            game.Step();
            Assert.That(b.LastTouch, Is.EqualTo(13));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            Assert.That(b.VX, Is.Positive);
        }

        [Test]
        public void HighDefensiveHeaderUnderPressureCanProtectTheNearPost()
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[13]; var striker = game.Players[9];
            p.X = 96900; p.Y = 28500; p.FacingX = 0; p.FacingY = 1000;
            striker.X = 96200; striker.Y = 29200;
            p.Vision.Contacts[striker.Index].See(striker.X, striker.Y, 0, 0, 0);
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y; b.Z = 2110; b.Action = MatchAction.Cross;
            game.Take(p, false, true);
            Assert.That(b.VY, Is.Negative);
            Assert.That(b.VX, Is.Positive);
        }
    }
}
