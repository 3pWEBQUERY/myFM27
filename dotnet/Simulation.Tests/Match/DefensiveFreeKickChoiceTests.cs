using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        [TestCase(0, -1, Restart.IndirectFreeKick)]
        [TestCase(0, 1, Restart.DirectFreeKick)]
        [TestCase(1, -1, Restart.DirectFreeKick)]
        [TestCase(1, 1, Restart.IndirectFreeKick)]
        public void DefensiveFreeKickObservesTheLaneBeforeChoosingTheOutlet(int side, int mirror, Restart kind)
        {
            var match = Game(220);
            int X(int depth) => side == 0 ? depth : 105000 - depth;
            var taker = match.Players[11 * side + 4];
            var outlet = match.Players[11 * side + 5];
            var covered = match.Players[11 * side + 6];
            var hidden = match.Players[11 * side + 2];
            var rival = match.Players[11 * (1 - side) + 9];
            foreach (var p in match.Players) p.Active = false;
            void Place(MatchPlayer p, int dx, int dy)
            {
                p.Active = true;
                p.X = p.TargetX = X(14000 + dx);
                p.Y = p.TargetY = 34000 + mirror * dy;
                p.VX = p.VY = p.Speed = 0;
            }
            Place(taker, 0, 0);
            Place(covered, 14500, -7000);
            Place(hidden, -11000, 0);
            Place(outlet, 4800, 15600);
            Place(rival, 9250, -4400);
            match.SetScene(taker.Index, kind);
            match.Step();
            var kick = match.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Foot));
            Assert.That(kick.TargetId, Is.EqualTo(outlet.PersonId));
            Assert.That(taker.Vision.Contacts[outlet.Index].SeenAt, Is.EqualTo(kick.Tick));
            Assert.That(taker.Vision.Contacts[rival.Index].SeenAt, Is.EqualTo(kick.Tick));
            Assert.That(taker.Vision.Contacts[hidden.Index].Known, Is.False);
            Assert.That((kick.EndX, kick.EndY), Is.EqualTo((outlet.X, outlet.Y)));
        }

        [TestCase(0, 7221, 35343)]
        [TestCase(1, 7221, 35343)]
        [TestCase(0, 15233, 38747)]
        [TestCase(1, 15233, 38747)]
        public void DefensiveFreeKickAvoidsImmediateInterceptionInTheRecordedBox(int side, int depth, int y)
        {
            // Die beiden Abseitsorte aus 4AW, Startwert 220, mit
            // derselben Aufstellung und ohne vorheriges Laufgeschehen.
            var match = Data.Value.Create(220, side == 0 ? 4 : 1, side == 0 ? 1 : 4);
            var taker = match.Players[11 * side + (depth == 7221 ? 2 : 3)];
            taker.X = side == 0 ? depth : 105000 - depth;
            taker.Y = side == 0 ? y : 68000 - y;
            match.Stop(side, Restart.IndirectFreeKick, taker.X, taker.Y, taker.Index);
            for (int step = 0; step < 341; step++) match.Step();
            var kick = match.Events.Single(e => e.Kind == EventKind.Pass);
            var target = match.Players.Single(p => p.PersonId == kick.TargetId);
            TestContext.Progress.WriteLine($"Schütze {taker.PersonId} · {depth}/{y} · {kick.Action} an {target.PersonId} · {kick.EndX}/{kick.EndY}");
            Assert.That(target.Side, Is.EqualTo(side));
            Assert.That(taker.Vision.Contacts[target.Index].SeenAt, Is.EqualTo(kick.Tick));
            while (match.Tick < kick.Tick + 40) match.Step();
            Assert.That(match.Events.Any(e => e.Kind == EventKind.Recovery && e.Side != side &&
                (side == 0 ? e.X : 105000 - e.X) <= 16500 && Math.Abs(e.Y - 34000) <= 20160), Is.False);
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void DefensiveFreeKickCanGoLongWithoutInventingAnUnseenTarget(int side, bool far)
        {
            var match = Game(220);
            var kicker = match.Players[11 * side + 3];
            var hidden = match.Players[11 * side + 4];
            var striker = match.Players[11 * side + 9];
            foreach (var player in match.Players) player.Active = false;
            void Place(MatchPlayer p, int depth)
            {
                p.Active = true;
                p.X = p.TargetX = side == 0 ? depth : 105000 - depth;
                p.Y = p.TargetY = 34000;
                p.VX = p.VY = p.Speed = 0;
            }
            Place(kicker, 13000);
            Place(hidden, 2000);
            if (far) Place(striker, 48000);
            match.SetScene(kicker.Index, Restart.IndirectFreeKick);
            match.Step();
            var kick = match.Events.Single(e => e.Kind == EventKind.Pass);
            Assert.That(kick.TargetId, Is.EqualTo(far ? striker.PersonId : 0));
            Assert.That(kick.Action, Is.EqualTo(far ? MatchAction.Switch : MatchAction.Clear));
            Assert.That(match.Ball.VZ, Is.Positive);
            Assert.That(match.Ball.VX * kicker.Direction, Is.Positive);
        }
    }
}
