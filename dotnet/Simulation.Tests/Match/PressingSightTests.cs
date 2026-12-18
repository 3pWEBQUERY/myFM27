using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der Pass geht geradeaus. Der Verfolger befindet sich im Rücken
        // und erreicht den Ball vor der Abgabe auch körperlich nicht.
        private bool PressingSightRelease(int side, int realGap, int rememberedGap, int age, int lateral = 0)
        {
            var game = Data.Value.Create(new MatchSetup(42) { Neutral = true });
            int first = 11 * side;
            var p = game.Players[first + 3];
            var target = game.Players[first + 7];
            var chaser = game.Players[11 - first + 9];
            int d = p.Direction;
            foreach (var q in game.Players)
            {
                q.Active = q == p || q == target || q == chaser;
                q.X = q.TargetX = 52500 + d * (q == target ? 10500 : q == chaser ? -realGap : 0);
                q.Y = q.TargetY = 34000;
                q.FacingX = q.LookX = d * 1000;
                q.FacingY = q.LookY = q.Speed = q.VX = q.VY = 0;
            }
            game.SetScene(p.Index);
            p.Boost(PlayerAttribute.Vision, 10 - p.Skill(PlayerAttribute.Vision));
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 0);
            Assert.That(p.ViewCos, Is.EqualTo(-350));
            Assert.That(p.Vision.Contacts[chaser.Index].Known, Is.False);
            if (rememberedGap > 0)
                p.Vision.Contacts[chaser.Index].See(p.X - d * rememberedGap, p.Y + d * lateral, 0, 0, 4 - age);
            foreach (var q in game.Players) q.NextThink = 20;
            p.Action = MatchAction.Foot;
            p.Receiver = target.Index; p.AimX = target.X; p.AimY = target.Y;
            for (int i = 0; i < 4; i++) game.Step();
            return game.Events.Any(e => e.Kind == EventKind.Pass);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PressingSightDoesNotRevealAnUnknownChaser(int side)
        {
            Assert.That(PressingSightRelease(side, 9000, 0, 0), Is.False);
            Assert.That(PressingSightRelease(side, 3400, 0, 0), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PressingSightRespectsTheLastLookAndItsExpiry(int side)
        {
            Assert.That(PressingSightRelease(side, 3400, 3400, 6), Is.True);
            Assert.That(PressingSightRelease(side, 5100, 3400, 6), Is.True);
            Assert.That(PressingSightRelease(side, 3400, 3400, 15), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void PressingSightDistinguishesTheEdgeFromAnEntirelyVisibleEmptySpace(int side)
        {
            // Bei 3,3 m seitlichem Abstand liegt der Rand des Blickfelds
            // knapp 1,24 m hinter der Schulter. Bei 1 m Rückstand liegt
            // nur die Mitte der erwarteten Körperposition im Blickfeld.
            Assert.That(PressingSightRelease(side, 5100, 1000, 8, 3300), Is.True);
            Assert.That(PressingSightRelease(side, 5100, 500, 8, 3300), Is.False);
        }

        [TestCase(0, 150, true)]
        [TestCase(1, 150, true)]
        [TestCase(0, 4300, false)]
        [TestCase(1, 4300, false)]
        public void PressingSightChecksTheWholeApproachBetweenLooks(int side, int spacing, bool early)
        {
            var game = Data.Value.Create(new MatchSetup(42) { Neutral = true });
            int first = 11 * side;
            var p = game.Players[first + 3];
            var target = game.Players[first + 7];
            var chaser = game.Players[11 - first + 9];
            int d = p.Direction;
            foreach (var q in game.Players)
            {
                q.Active = q == p || q == target || q == chaser;
                q.X = q.TargetX = 52500 + d * (-30000 + (q == target ? 10000 : q == chaser ? -spacing : 0));
                q.Y = 34000 + d * (q == chaser ? 7600 : 0);
                q.VX = q.FacingX = 0;
                q.VY = d * (q == chaser ? -430 : q == p ? 280 : 0);
                q.TargetY = q.Y + q.VY * 40;
                q.FacingY = q.LookY = q == chaser ? -d * 1000 : d * 1000;
                q.Speed = System.Math.Abs(q.VY);
            }
            chaser.Boost(PlayerAttribute.Pace, 20 - chaser.Skill(PlayerAttribute.Pace));
            game.SetScene(p.Index);
            game.Ball.Action = MatchAction.Foot;
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 0);
            Assert.That(p.Vision.Contacts[chaser.Index].Known, Is.True);
            foreach (var q in game.Players) q.NextThink = 18;
            p.Action = MatchAction.Foot;
            p.Receiver = target.Index; p.AimX = target.X; p.AimY = target.Y;
            for (int i = 0; i < 4; i++) game.Step();
            int gap = (chaser.Y - p.Y) * d;
            Assert.That(gap, Is.GreaterThan(4200));
            Assert.That(gap + 14 * (chaser.VY - p.VY) * d, Is.LessThan(-4200));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Pass), Is.EqualTo(early));
        }
    }
}
