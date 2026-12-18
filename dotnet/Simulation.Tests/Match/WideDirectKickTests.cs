using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Aus der Flügelprobe 4AW. Auf der einen Seite verstellt der Gegner
        // den Rückpass. Auf der anderen Seite steht die nahe Spitze frei.
        [TestCase(16000)]
        [TestCase(25000)]
        public void WideDirectKickSeesTheFreeStrikerInsteadOfPlayingBackThroughAnOpponent(int depth)
        {
            MatchEvent Kick(int y)
            {
                var game = Data.Value.Create(42, 12, 1);
                game.Stop(0, Restart.DirectFreeKick, 105000 - depth, y);
                for (int i = 0; i < 341; i++) game.Step();
                var kick = game.Events.Single(e => e.Kind is EventKind.Pass or EventKind.Shot);
                var taker = game.Players.Single(q => q.PersonId == kick.PlayerId);
                var runner = game.Players[10];
                var back = game.Players[5];
                TestContext.Progress.WriteLine($"Tiefe {depth}, Y {y}, Aktion {kick.Action}, Ziel {kick.TargetId}");
                Assert.That(kick.TargetId, Is.EqualTo(runner.PersonId));
                Assert.That(taker.Vision.Contacts[runner.Index].SeenAt, Is.EqualTo(kick.Tick));
                Assert.That(taker.Vision.Contacts[back.Index].Known, Is.False);
                Assert.That(runner.X, Is.LessThanOrEqualTo(game.OffsideLine(0)));
                Assert.That(game.Ball.VZ > 0, Is.EqualTo(kick.Action == MatchAction.Cross));
                return kick;
            }
            Assert.That(Kick(11000).Action, Is.EqualTo(MatchAction.Cross));
            Assert.That(Kick(57000).Action, Is.EqualTo(MatchAction.Foot));
        }

        private MatchEvent WideDirectKick(int side, int wing, string situation)
        {
            var game = Game(271);
            foreach (var p in game.Players) p.Active = false;
            int start = side * 11;
            int other = 11 - start;
            int X(int depth) => side == 0 ? 105000 - depth : depth;
            MatchPlayer At(int index, int depth, int wide)
            {
                var p = game.Players[index];
                p.Active = true;
                p.X = p.TargetX = X(depth);
                p.Y = p.TargetY = 34000 + wing * wide;
                p.VX = p.VY = p.Speed = 0;
                return p;
            }
            var taker = At(start + 7, 25000, 23000);
            var striker = At(start + 9, 17300, 0);
            var support = At(start + 5, 25000, 17000);
            At(other, 2000, 0);
            At(other + 1, situation == "Abseits" ? 17301 : 17300, -12000);
            if (situation == "Linie unbekannt") At(other + 1, 36000, 23000);
            if (situation == "Gedeckt") At(other + 2, 15600, 0);
            if (situation == "Unsichtbar") At(start + 9, 36000, 23000);
            if (situation == "Inaktiv") striker.Active = false;
            if (situation == "Dreht ab") striker.VX = -striker.Direction * 330;
            game.SetScene(taker.Index, Restart.DirectFreeKick);
            game.Step();
            var kick = game.Events.Single(e => e.Kind is EventKind.Pass or EventKind.Shot);
            bool open = situation == "Gleiche Höhe";
            Assert.That(kick.Action, Is.EqualTo(open ? MatchAction.Cross : MatchAction.Foot));
            Assert.That(kick.TargetId, Is.EqualTo(open ? striker.PersonId : support.PersonId));
            Assert.That(kick.Restart, Is.EqualTo(Restart.DirectFreeKick));
            Assert.That(kick.EndX, Is.EqualTo(open ? X(15600) : support.X));
            Assert.That(kick.EndY, Is.EqualTo(open ? striker.Y : support.Y));
            Assert.That(taker.Vision.Contacts[open ? striker.Index : support.Index].Known, Is.True);
            return kick;
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void WideDirectKickChecksTheRunnerAtReleaseAndCanLeadHimAcrossTheLine(int side, int wing)
        {
            WideDirectKick(side, wing, "Gleiche Höhe");
            WideDirectKick(side, wing, "Abseits");
        }

        [TestCase("Linie unbekannt")]
        [TestCase("Gedeckt")]
        [TestCase("Unsichtbar")]
        [TestCase("Inaktiv")]
        [TestCase("Dreht ab")]
        public void WideDirectKickKeepsASafeShortPassWhenTheCrossIsNotOn(string situation)
        {
            for (int side = 0; side < 2; side++)
            foreach (int wing in new[] { -1, 1 })
                WideDirectKick(side, wing, situation);
        }

        [TestCase(0, -1)]
        [TestCase(0, 1)]
        [TestCase(1, -1)]
        [TestCase(1, 1)]
        public void WideDirectKickCanShootWhenOnlyAHiddenTeammateRemains(int side, int wing)
        {
            var game = Game(105);
            var taker = game.Players[11 * side + 7];
            var mate = game.Players[11 * side + 6];
            foreach (var p in game.Players) p.Active = p == taker || p == mate || p.Keeper;
            taker.X = side == 0 ? 89000 : 16000;
            taker.Y = 34000 + wing * 23000;
            mate.X = taker.X - taker.Direction * 11000;
            mate.Y = taker.Y;
            game.SetScene(taker.Index, Restart.DirectFreeKick);
            game.Step();
            var kick = game.Events.Single(e => e.Kind is EventKind.Pass or EventKind.Shot);
            Assert.That(kick.Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(kick.TargetId, Is.Zero);
            Assert.That(kick.Restart, Is.EqualTo(Restart.DirectFreeKick));
            Assert.That(taker.Vision.Contacts[mate.Index].Known, Is.False);
            Assert.That(game.Ball.VX * taker.Direction, Is.Positive);
            Assert.That(game.Ball.VY * wing, Is.Negative);
        }
    }
}
