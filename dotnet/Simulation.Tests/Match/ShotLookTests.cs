using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, 100000, 0)]
        [TestCase(1, 100000, 0)]
        [TestCase(-1, 88199, 0)]
        [TestCase(-1, 88200, 1)]
        [TestCase(-1, 108000, 5)]
        public void ShotLookAndChoiceShareTheSameLateUrgency(int margin, int tick, int value)
        {
            Assert.That(DecisionEngine.Urgency(margin, tick), Is.EqualTo(value));
        }

        private MatchEngine ShotAtGlance(int side, out MatchPlayer p, int distance = 18000,
            bool backwards = true, bool firstTime = false, int rivalX = 0, int rivalSpeed = 0)
        {
            var game = GroundShot(side, 430, 0, out p);
            int d = p.Direction;
            p.X = p.AimX - d * distance;
            game.Ball.X = p.X + d * 430;
            p.TargetX = p.AimX;
            p.Speed = 100;
            p.VX = game.Ball.VX = 100 * d;
            game.Ball.Action = firstTime ? MatchAction.Hold : MatchAction.Dribble;
            game.Ball.LastTouch = p.Index;
            var q = game.Players[(1 - side) * 11 + 4];
            q.Active = rivalX != 0;
            q.X = p.X + rivalX * d;
            q.TargetX = p.AimX;
            q.Y = q.TargetY = p.Y;
            q.Speed = rivalSpeed;
            q.VX = rivalSpeed * d;
            q.NextThink = 120;
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 0);
            p.Vision.NextScan = backwards ? 1 : 80;
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 1);
            p.NextThink = 10;
            Assert.That(PitchVision.Visible(p, p.AimX, p.AimY), Is.EqualTo(!backwards));
            return game;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ShotLookUsesARealTouchAndWaitsForTheNextDecision(int side)
        {
            var game = ShotAtGlance(side, out var p);
            int old = game.Ball.X;
            while (game.Tick < 9) game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Shot), Is.False);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Touch && e.Tick == 4 &&
                e.Action == MatchAction.Dribble), Is.True);
            Assert.That((game.Ball.X - old) * p.Direction, Is.Positive);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            game.Step();
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(10));
            Assert.That(PitchVision.Visible(p, side == 0 ? 105000 : 0, 34000), Is.True);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ShotLookStillAllowsCloseVisibleOrFirstTimeShots(int side)
        {
            foreach (var game in new[] { ShotAtGlance(side, out _, 11000),
                ShotAtGlance(side, out _, backwards: false), ShotAtGlance(side, out _, firstTime: true) })
            {
                for (int i = 0; i < 4; i++) game.Step();
                Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Tick, Is.EqualTo(4));
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ShotLookDoesNotWaitWhenAnObservedPursuerWillCatchUp(int side)
        {
            var game = ShotAtGlance(side, out _, rivalX: -3300, rivalSpeed: 310);
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Shot).Tick, Is.EqualTo(4));
        }
    }
}
