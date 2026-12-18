using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Startwert 127, Blick 4346 und Folgeentscheid 4361.
        // Der Stand nach der Bewegung ist von der letzten Blickrichtung unabhängig.
        private MatchPlayer KeeperAfterShoulderCheck(int side, bool hidden = false, int vx = 0, int vy = 0,
            bool ownTeam = false, bool scan = false, bool expired = false, bool reset = false, bool turned = false)
        {
            var game = Game(127);
            var k = game.Players[side * 11];
            var runner = game.Players[(ownTeam ? side : 1 - side) * 11 + 10];
            int d = k.Direction;
            int X(int x) => d < 0 ? x : 105000 - x;
            k.Boost(PlayerAttribute.Anticipation, 9 - k.Skill(PlayerAttribute.Anticipation));
            k.Boost(PlayerAttribute.Vision, 10 - k.Skill(PlayerAttribute.Vision));
            k.X = X(102135); k.Y = 34497;
            var b = game.Ball;
            b.X = runner.X = X(88907); b.Y = runner.Y = 36651;
            b.VX = 49 * d; b.VY = -33; b.Action = MatchAction.Hold;
            var view = k.Vision;
            view.Observe(k, game.Players, b, runner.Index, runner.Side, 0);
            view.NextScan = 1;
            k.FacingX = -948 * d; k.FacingY = 318;
            view.Observe(k, game.Players, b, runner.Index, runner.Side, 1);
            Assert.That((k.LookX, k.LookY, view.Ball.SeenAt), Is.EqualTo((948 * d, -318, 1)));
            k.X = X(102039); k.Y = 34452;
            k.FacingX = turned ? 1000 * d : -333 * d; k.FacingY = turned ? 0 : -943;
            k.VX = vx; k.VY = vy;
            b.X = runner.X = X(hidden ? 103000 : 89832); b.Y = runner.Y = hidden ? 33700 : 36309;
            if (scan) view.NextScan = 16;
            if (expired) view.NextScan = 80;
            if (reset) view.Reset();
            view.Observe(k, game.Players, b, runner.Index, runner.Side, expired ? 51 : 16);
            return k;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperStandingLookKeepsTheObservedCarrierInSight(int side)
        {
            var k = KeeperAfterShoulderCheck(side);
            TestContext.Progress.WriteLine($"Seite {side} · Stand · Blick {k.LookX}/{k.LookY} · Körper {k.FacingX}/{k.FacingY} · Ball gesehen bei {k.Vision.Ball.SeenAt}");
            Assert.That(k.Vision.Ball.SeenAt, Is.EqualTo(16));
            Assert.That((k.LookX, k.LookY), Is.EqualTo((948 * k.Direction, -318)));
            Assert.That((k.FacingX, k.FacingY), Is.EqualTo((-333 * k.Direction, -943)));
            Assert.That(k.Vision.NextScan, Is.EqualTo(42));
            Assert.That(k.NextThink, Is.EqualTo(16 + k.Reaction));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperStandingLookCannotFollowAnUnseenTurn(int side)
        {
            var observed = KeeperAfterShoulderCheck(side);
            var changed = KeeperAfterShoulderCheck(side, hidden: true);
            Assert.That((changed.LookX, changed.LookY), Is.EqualTo((observed.LookX, observed.LookY)));
            Assert.That(changed.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(changed.Vision.Contacts[(1 - side) * 11 + 10].SeenAt, Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperStandingLookEndsOnMotionRestartExpiryOrAUsefulBodyDirection(int side)
        {
            foreach (var k in new[] {
                KeeperAfterShoulderCheck(side, vx: 1), KeeperAfterShoulderCheck(side, vy: -1),
                KeeperAfterShoulderCheck(side, ownTeam: true), KeeperAfterShoulderCheck(side, expired: true),
                KeeperAfterShoulderCheck(side, reset: true), KeeperAfterShoulderCheck(side, turned: true)
            })
                Assert.That((k.LookX, k.LookY), Is.EqualTo((k.FacingX, k.FacingY)));
            var scan = KeeperAfterShoulderCheck(side, scan: true);
            Assert.That((scan.LookX, scan.LookY), Is.EqualTo((-scan.FacingX, -scan.FacingY)));
            Assert.That(scan.Vision.NextScan, Is.GreaterThan(16));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void KeeperStandingLookAlsoRetainsARecentlyObservedCross(int side)
        {
            // Startwert 59, über die Schulter erkannte Flanke 104640.
            var game = Game(59);
            var k = game.Players[side * 11];
            int d = k.Direction;
            int X(int x) => d > 0 ? x : 105000 - x;
            k.Boost(PlayerAttribute.Anticipation, 10 - k.Skill(PlayerAttribute.Anticipation));
            k.X = X(1022); k.Y = 37100;
            var b = game.Ball;
            b.X = X(2164); b.Y = 57920;
            b.Action = MatchAction.Cross; b.VX = 299 * d; b.VY = -735;
            var view = k.Vision;
            view.Observe(k, game.Players, b, -1, 1 - side, 0);
            view.NextScan = 1;
            k.FacingX = -24 * d; k.FacingY = -1000;
            view.Observe(k, game.Players, b, -1, 1 - side, 1);
            Assert.That(view.Ball.SeenAt, Is.EqualTo(1));
            k.X = X(1220); k.FacingX = 220 * d; k.FacingY = -976;
            b.X = X(6546); b.Y = 47059;
            view.Observe(k, game.Players, b, -1, 1 - side, 17);
            Assert.That(view.Ball.SeenAt, Is.EqualTo(17));
            Assert.That(PitchVision.Visible(k, X(7999), 43407), Is.True);
        }
    }
}
