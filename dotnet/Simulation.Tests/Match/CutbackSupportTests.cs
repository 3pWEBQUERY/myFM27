using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Angriff über die Grundlinie. Die Spitze am kurzen Pfosten
        // bindet den Verteidiger. Der Spielmacher kann nachrücken.
        private MatchPlayer CutbackRun(int side, int wing, string variation)
        {
            var g = Game();
            foreach (var player in g.Players) player.Active = false;
            int first = side * 11, other = 11 - first, d = 1 - 2 * side;
            MatchPlayer Place(int index, int x, int y)
            {
                var q = g.Players[index];
                q.Active = true;
                q.X = q.TargetX = d > 0 ? x : 105000 - x;
                q.Y = q.TargetY = 34000 + wing * y;
                q.FacingX = d * 1000;
                q.FacingY = 0;
                return q;
            }

            var p = Place(first + 7, variation == "ready" ? 90000 : 85500, 4500);
            p.BaseX = d > 0 ? 50000 : 55000;
            p.BaseY = 34000 - wing * 8000;
            p.Role = variation == "screen" ? 4 : variation == "ten" ? 7 : 5;
            Place(first + 9, 97000, 5100);
            if (variation != "unmarked")
                Place(other + 3, 98500, 5600);
            if (variation == "teammate") Place(first + 8, 89000, 4900);
            if (variation == "defender") Place(other + 4, 88400, 4800);
            if (variation == "hidden") Place(other + 4, 84300, 4500);
            if (variation == "blocked") Place(other + 4, 94500, 14000);
            var ball = Place(first + 5, 100500, variation == "central" ? 6000 : 24000);
            g.SetScene(ball.Index);
            new DecisionEngine(Data.Value.RoleText).Think(p, g.Players, g.Ball, ball.Index,
                side, new TeamPlan(), 0, 0, new SimulationRandom(42));
            return p;
        }

        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void CutbackSupportOffersTheOpenEdgeBehindAMarkedStriker(int side, int wing)
        {
            var p = CutbackRun(side, wing, "open");
            var hidden = CutbackRun(side, wing, "hidden");
            var ten = CutbackRun(side, wing, "ten");
            Assert.Multiple(() =>
            {
                Assert.That(p.Direction > 0 ? p.TargetX : 105000 - p.TargetX, Is.InRange(87000, 90000));
                Assert.That((p.TargetY - 34000) * wing, Is.InRange(2500, 6500));
                Assert.That((ten.TargetX, ten.TargetY), Is.EqualTo((p.TargetX, p.TargetY)));
                Assert.That(hidden.Vision.Contacts[(1 - side) * 11 + 4].Known, Is.False);
                Assert.That((hidden.TargetX, hidden.TargetY), Is.EqualTo((p.TargetX, p.TargetY)));
            });
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CutbackSupportDoesNotLeaveAnOpenPosition(int side)
        {
            var p = CutbackRun(side, 1, "ready");
            Assert.That(MatchMath.Distance(p.TargetX, p.TargetY, p), Is.LessThan(1000));
        }

        [TestCase("blocked")]
        [TestCase("teammate")]
        [TestCase("defender")]
        [TestCase("unmarked")]
        [TestCase("screen")]
        [TestCase("central")]
        public void CutbackSupportKeepsTheOtherRunWhenThereIsNoOpenLayoff(string variation)
        {
            var p = CutbackRun(0, 1, variation);
            Assert.That(p.TargetX < 87000 || p.TargetY < 36500, Is.True);
        }
    }
}
