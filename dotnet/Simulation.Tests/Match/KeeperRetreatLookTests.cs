using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private MatchPlayer KeeperOnRetreat(int side, int retreat = 29, bool change = false,
            bool scan = false, int anticipation = 12, bool ownTeam = false, bool retreatingBall = false)
        {
            // 4BF, Startwert 42, beobachteter Dribbler 33158 und neuer Blick 33168.
            // Der Ball eilt dem Dribbler voraus. Beide Positionen bleiben getrennt.
            var game = Game(42);
            var keeper = game.Players[11 * side];
            var runner = game.Players[11 * (ownTeam ? side : 1 - side) + 10];
            foreach (var p in game.Players) p.Active = p == keeper || p == runner;
            int sign = keeper.Direction;
            int X(int x) => sign > 0 ? x : 105000 - x;
            keeper.Boost(PlayerAttribute.Anticipation, anticipation - keeper.Skill(PlayerAttribute.Anticipation));
            keeper.X = X(3870); keeper.Y = 33833;
            keeper.FacingX = sign * 905; keeper.FacingY = 423;
            runner.X = X(20272); runner.Y = 33591;
            runner.VX = -sign * 192; runner.VY = -17;
            var ball = game.Ball;
            ball.X = X(19370); ball.Y = 33329;
            ball.VX = sign * (retreatingBall ? 271 : -271); ball.VY = -44;
            ball.Action = MatchAction.Dribble;
            var sight = keeper.Vision;
            sight.Observe(keeper, game.Players, ball, runner.Index, runner.Side, 0);
            Assert.That(sight.Owner, Is.EqualTo(runner.Index));
            sight.NextScan = scan ? 10 : 40;
            keeper.X = X(3340); keeper.Y = 33893;
            keeper.VX = -sign * retreat; keeper.VY = 4;
            keeper.FacingX = -sign * 913; keeper.FacingY = 408;
            runner.X = X(18000); runner.Y = change ? 15000 : 33829;
            ball.X = X(17210); ball.Y = runner.Y;
            sight.Observe(keeper, game.Players, ball, runner.Index, runner.Side, 10);
            return keeper;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperRetreatLookKeepsAnObservedBreakInSightWhenRunningBackToGoal(int side)
        {
            var k = KeeperOnRetreat(side);
            int release = side == 0 ? 16763 : 105000 - 16763;
            TestContext.Progress.WriteLine($"Seite {side} · Körper {k.FacingX}/{k.FacingY} · Blick {k.LookX}/{k.LookY} · Ball gesehen bei {k.Vision.Ball.SeenAt} · Abschluss im Blick {PitchVision.Visible(k, release, 33997)}");
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(10));
            Assert.That(k.Vision.Contacts[(1 - side) * 11 + 10].SeenAt, Is.EqualTo(10));
            Assert.That(PitchVision.Visible(k, release, 33997), Is.True);
            Assert.That((k.FacingX, k.FacingY), Is.EqualTo((-913 * k.Direction, 408)));
            Assert.That(k.Vision.NextScan, Is.EqualTo(40));
            Assert.That(k.NextThink, Is.EqualTo(10 + k.Reaction));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperRetreatLookCannotFollowAnUnseenTurn(int side)
        {
            var normal = KeeperOnRetreat(side);
            var changed = KeeperOnRetreat(side, change: true);
            Assert.That((changed.LookX, changed.LookY), Is.EqualTo((normal.LookX, normal.LookY)));
            Assert.That(changed.Vision.Ball.SeenAt, Is.Zero);
            Assert.That(changed.Vision.Contacts[(1 - side) * 11 + 10].SeenAt, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperRetreatLookRespectsTheScanAndNeedsARecentOpposingApproach(int side)
        {
            foreach (var k in new[] {
                KeeperOnRetreat(side, retreat: 0),
                KeeperOnRetreat(side, retreat: -29),
                KeeperOnRetreat(side, anticipation: 6),
                KeeperOnRetreat(side, ownTeam: true),
                KeeperOnRetreat(side, retreatingBall: true)
            })
            {
                Assert.That((k.LookX, k.LookY), Is.EqualTo((k.FacingX, k.FacingY)));
                Assert.That(k.Vision.Ball.SeenAt, Is.Zero);
            }
            var scan = KeeperOnRetreat(side, scan: true);
            Assert.That((scan.LookX, scan.LookY), Is.EqualTo((-scan.FacingX, -scan.FacingY)));
            Assert.That(scan.Vision.NextScan, Is.GreaterThan(10));
        }
    }
}
