using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Relative Lagen aus 4K, Partie 335, vor den Entscheidungen
        // 88 863 und 88 874. Die Flanke und der Läufer wechseln die Seiten.
        private (MatchEngine Game, MatchPlayer Defender, MatchPlayer Forward)
            RunningToCross(int side, int edge, bool assigned, bool attacking = false)
        {
            var (game, p, r, _) = IncomingCorner(side, edge, wideCover: false);
            int d = p.Direction, wing = edge == 0 ? -1 : 1;
            p.Y = r.Y = 34000 + wing * 11000;
            p.FacingX = -d * 285; p.FacingY = wing * 958;
            var b = game.Ball;
            b.VX = d * 161; b.VY = -wing * 1035;
            p.Vision.Observe(p, game.Players, b, -1, attacking ? side : 1 - side, 1);
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(1));
            p.Mark = assigned ? r.Index : -1;
            p.X -= d * 528; p.Y -= wing * 858;
            p.VX = -d * 88; p.VY = -wing * 143;
            p.FacingX = -d * 536; p.FacingY = -wing * 843;
            r.X -= d * 792; r.Y -= wing * 858;
            b.X += d * 1621; b.Y -= wing * 10588;
            b.Z = 4047; b.Age = 11;
            return (game, p, r);
        }

        [TestCase(0, 0, false)]
        [TestCase(0, 68000, false)]
        [TestCase(1, 0, false)]
        [TestCase(1, 68000, false)]
        [TestCase(0, 0, true)]
        [TestCase(0, 68000, true)]
        [TestCase(1, 0, true)]
        [TestCase(1, 68000, true)]
        public void WatchCrossAndNearbyRunnerInOneView(int side, int edge, bool assigned)
        {
            var (game, p, r) = RunningToCross(side, edge, assigned);
            int next = p.Vision.NextScan;
            p.Vision.Observe(p, game.Players, game.Ball, -1, 1 - side, 12);
            Assert.That(p.Vision.NextScan, Is.EqualTo(next));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(12));
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(12));
            Assert.That(PitchVision.Visible(p, r.X, r.Y), Is.True);
            Assert.That(PitchVision.Visible(p, game.Ball.X, game.Ball.Y), Is.True);
            Assert.That(MatchMath.Length(p.LookX, p.LookY), Is.InRange(998, 1002));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CrossAttentionCannotUseAnUnseenChangeOfRunOrDeflection(int side)
        {
            var (a, p, r) = RunningToCross(side, 68000, true);
            var (b, q, s) = RunningToCross(side, 68000, true);
            s.X = q.X - 3500 * q.Direction; s.Y = q.Y - 4800;
            b.Ball.X = s.X; b.Ball.Y = s.Y;
            b.Ball.Action = MatchAction.Clear;
            p.Vision.Observe(p, a.Players, a.Ball, -1, 1 - side, 12);
            q.Vision.Observe(q, b.Players, b.Ball, -1, side, 12);
            Assert.That((p.LookX, p.LookY), Is.EqualTo((q.LookX, q.LookY)));
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(12));
            Assert.That(q.Vision.Contacts[s.Index].SeenAt, Is.EqualTo(1));
            Assert.That(q.Vision.Ball.SeenAt, Is.EqualTo(1));
            Assert.That(q.Vision.BallAction, Is.EqualTo(MatchAction.Cross));
        }

        [TestCase(0, 10000)]
        [TestCase(1, 10000)]
        [TestCase(0, 10025)]
        [TestCase(1, 10025)]
        public void CrossAttentionKeepsItsOpeningAngleBetweenOpposingTargets(int side, int dy)
        {
            var (game, p, r) = RunningToCross(side, 68000, true);
            r.X = p.X + p.Direction * 1000; r.Y = p.Y + 1000;
            var b = game.Ball;
            b.X = p.X - p.Direction * 10000; b.Y = p.Y - dy;
            p.Vision.Contacts[r.Index].See(r.X, r.Y, 0, 0, 1);
            p.Vision.Ball.See(b.X, b.Y, 0, 0, 1);
            p.Vision.Observe(p, game.Players, b, -1, 1 - side, 12);
            Assert.That(MatchMath.Length(p.LookX, p.LookY), Is.InRange(998, 1002));
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(12));
            Assert.That(p.Vision.Contacts[r.Index].SeenAt, Is.EqualTo(12));
        }

        [TestCase("ownCross")]
        [TestCase("expiredRunner")]
        [TestCase("unknownRunner")]
        [TestCase("stopped")]
        [TestCase("anotherAction")]
        [TestCase("outsideBox")]
        [TestCase("reset")]
        [TestCase("imminent")]
        public void CrossAttentionRespectsTheNormalFieldOfView(string situation)
        {
            var (game, p, r) = RunningToCross(0, 68000, false, situation == "ownCross");
            switch (situation)
            {
                case "expiredRunner": p.Vision.Contacts[r.Index].SeenAt = -100; break;
                case "unknownRunner": p.Vision.Contacts[r.Index] = default; break;
                case "stopped": p.VX = p.VY = 0; break;
                case "anotherAction": p.Vision.BallAction = MatchAction.Switch; break;
                case "outsideBox": p.X = 17000; break;
                case "reset": p.Vision.Reset(); break;
                case "imminent": p.Vision.Ball.See(p.X, p.Y + 1000, 0, -50, 1); break;
            }
            p.Vision.Observe(p, game.Players, game.Ball, -1, 1, 12);
            Assert.That((p.LookX, p.LookY), Is.EqualTo((p.FacingX, p.FacingY)));
        }
    }
}
