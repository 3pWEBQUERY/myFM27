using System;
using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // In beiden Lagen aus 4AW ist die einzige Spitze beim Zuspiel
        // um rund 22 cm im Abseits. Es fehlt eine kurze Anspielstation.
        [TestCase(49, 1, 3, 130, 29575, 31823, 13048)]
        [TestCase(76, 2, 10, 501, 28757, 45666, 31673)]
        public void LongFreeKickOffersAnOnsideOptionAgainstTheWall(int seed, int home, int away,
            int person, int x, int y, int originalTick)
        {
            var match = Data.Value.Create((ulong)seed, home, away);
            var taker = match.Players.Single(p => p.PersonId == person);
            taker.X = x; taker.Y = y;
            match.Stop(1, Restart.DirectFreeKick, x, y, taker.Index);
            for (int step = 0; step < 341; step++) match.Step();
            var kick = match.Events.Single(e => e.Kind is EventKind.Pass or EventKind.Shot);
            Assert.That(kick.Kind, Is.EqualTo(EventKind.Pass));
            var target = match.Players.Single(p => p.PersonId == kick.TargetId);
            int gap = target.X - match.OffsideLine(1);
            TestContext.Progress.WriteLine($"Startwert {seed} · Quelle {originalTick} · Spieler {target.PersonId} · Abstand zur Abseitslinie {gap} mm");
            Assert.That(gap, Is.GreaterThanOrEqualTo(0));
            Assert.That(target.Side, Is.EqualTo(1));
            Assert.That(taker.Vision.Contacts[target.Index].SeenAt, Is.EqualTo(kick.Tick));
            Assert.That(kick.X, Is.GreaterThan(target.X));
            Assert.That((kick.EndX, kick.EndY), Is.EqualTo((target.X, target.Y)));
        }

        [TestCase(0, 1, "Abseits")]
        [TestCase(1, -1, "Abseits")]
        [TestCase(0, -1, "Rücken")]
        [TestCase(1, 1, "Rücken")]
        [TestCase(0, 1, "Gedeckt")]
        [TestCase(1, -1, "Gedeckt")]
        [TestCase(0, -1, "Gleiche Höhe")]
        [TestCase(1, 1, "Gleiche Höhe")]
        public void LongFreeKickUsesOnlyAnObservedLegalReceiver(int side, int mirror, string condition)
        {
            var match = Game(220);
            var taker = match.Players[11 * side + 4];
            var option = match.Players[11 * side + 5];
            var support = match.Players[11 * side + 7];
            var keeper = match.Players[11 * (1 - side)];
            var defender = match.Players[11 * (1 - side) + 1];
            var marker = match.Players[11 * (1 - side) + 3];
            foreach (var p in match.Players) p.Active = false;
            void Place(MatchPlayer p, int dx, int dy)
            {
                p.Active = true;
                p.X = p.TargetX = side == 0 ? 74000 + dx : 31000 - dx;
                p.Y = p.TargetY = 34000 + mirror * dy;
                p.VX = p.VY = p.Speed = 0;
            }
            Place(taker, 0, 0);
            Place(keeper, 29300, 0);
            Place(defender, 11000, 18000);
            Place(option, condition == "Rücken" ? -11000 : condition == "Abseits" ? 11001 : 11000, 0);
            Place(support, 5200, -13200);
            if (condition == "Gedeckt") Place(marker, 9250, 0);
            match.SetScene(taker.Index, Restart.DirectFreeKick);
            match.Step();
            var kick = match.Events.Single(e => e.Kind == EventKind.Pass);
            var expected = condition == "Gleiche Höhe" ? option : support;
            Assert.That(kick.TargetId, Is.EqualTo(expected.PersonId));
            Assert.That(taker.Vision.Contacts[expected.Index].SeenAt, Is.EqualTo(kick.Tick));
            Assert.That(taker.Vision.Contacts[option.Index].Known, Is.EqualTo(condition != "Rücken"));
        }
    }
}
