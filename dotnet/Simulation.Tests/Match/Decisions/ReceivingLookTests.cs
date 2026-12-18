using System;
using System.IO;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed class ReceivingLookTests
    {
        private static readonly Lazy<MatchFactory> Factory = new(() =>
            MatchFactory.LoadDirectory(Path.Combine(AppContext.BaseDirectory, "Data")));

        private static (MatchPlayer Player, MatchPlayer Runner, MatchPlayer Hidden, MatchEngine Game)
            Receive(int direction, int wing, int depth = 70000, int age = 16,
                bool keeper = false, bool forward = false, bool controlled = true, bool scan = false,
                bool previouslyOwned = false, int hiddenShift = 0, int seenAge = -1, int seenAhead = 8000)
        {
            var m = Factory.Value.Create(48, 2, 12);
            int first = direction > 0 ? 0 : 11;
            var p = m.Players[first + (keeper ? 0 : 6)];
            var runner = m.Players[first + 9];
            var hidden = m.Players[11 - first + 2];
            foreach (var q in m.Players) q.Active = q == p;
            p.X = direction > 0 ? depth : 105000 - depth;
            p.Y = 34000 + wing * 10000;
            p.FacingX = (forward ? 1 : -1) * direction * 1000;
            p.FacingY = 0;
            m.Ball.X = p.X - (forward ? -1 : 1) * direction * 4000;
            m.Ball.Y = p.Y;
            m.Ball.VX = (forward ? -1 : 1) * direction * 500;
            if (age > 0)
                p.Vision.Observe(p, m.Players, m.Ball, previouslyOwned ? p.Index : -1, p.Side, 40 - age);
            p.Vision.NextScan = scan ? 40 : 41;
            runner.X = p.X + 8000 * direction;
            runner.Y = p.Y - 3000 * wing;
            hidden.X = p.X + direction * hiddenShift;
            hidden.Y = p.Y + wing * 6000;
            runner.Active = hidden.Active = true;
            if (seenAge >= 0)
                p.Vision.Contacts[runner.Index].See(p.X + direction * seenAhead, p.Y, 0, 0,
                    40 - seenAge - p.Skill(PlayerAttribute.Anticipation));
            m.Ball.X = p.X;
            m.Ball.VX = 0;
            m.Ball.Action = MatchAction.Hold;
            var brain = new DecisionEngine(Factory.Value.RoleText);
            brain.Think(p, m.Players, m.Ball, controlled ? p.Index : -1, p.Side,
                new TeamPlan(), 40, 0, new SimulationRandom(7));
            return (p, runner, hidden, m);
        }

        [TestCase(1, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, -1)]
        public void FirstLookAfterControlOpensTheInsideLaneWithoutTurningTheBody(int direction, int wing)
        {
            var (p, runner, hidden, m) = Receive(direction, wing);
            Assert.That(p.Vision.Contacts[runner.Index].SeenAt, Is.EqualTo(40));
            Assert.That(p.Options[(int)MatchAction.Foot], Is.GreaterThan(-1000));
            Assert.That(p.LookY * wing, Is.Negative);
            Assert.That(p.FacingX, Is.EqualTo(-direction * 1000));
            Assert.That(p.FacingY, Is.Zero);
            Assert.That(p.Vision.Ball.SeenAt, Is.EqualTo(40));
            Assert.That(p.Vision.Contacts[hidden.Index].Known, Is.False);
            Assert.That(p.Vision.NextScan, Is.EqualTo(66 - (p.Skill(PlayerAttribute.Vision) + 2) / 4));
            p.Vision.Observe(p, m.Players, m.Ball, p.Index, p.Side, 41);
            Assert.That(p.LookX, Is.EqualTo(p.FacingX));
            Assert.That(p.Vision.Contacts[runner.Index].SeenAt, Is.EqualTo(40));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void AJustSeenShortForwardOptionKeepsTheCurrentLookForTheReturnPass(int direction)
        {
            foreach (int ahead in new[] { 1800, 8000, 18000 })
            {
                var p = Receive(direction, 1, seenAge: 3, seenAhead: ahead).Player;
                Assert.That((p.LookX, p.LookY), Is.EqualTo((p.FacingX, p.FacingY)));
                Assert.That(p.Vision.NextScan, Is.EqualTo(41));
            }
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void OldDistantOrBackwardContactsCannotSuppressTheInsideLook(int direction)
        {
            foreach (var p in new[] { Receive(direction, 1, seenAge: 4).Player,
                Receive(direction, 1, seenAge: 3, seenAhead: 18001).Player,
                Receive(direction, 1, seenAge: 3, seenAhead: 1799).Player,
                Receive(direction, 1, seenAge: 3, seenAhead: -8000).Player })
                Assert.That(p.LookY, Is.Negative);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void OnTheCentreLineTheGlanceKeepsTheTargetAndTheBackPassInView(int direction)
        {
            var p = Receive(direction, 0).Player;
            Assert.That(PitchVision.Visible(p, p.X + 8000 * direction, p.Y), Is.True);
            Assert.That(PitchVision.Visible(p, p.X - 8000 * direction, p.Y), Is.True);
            Assert.That(Math.Abs(p.LookY), Is.EqualTo(1000));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void UnseenMovementCannotInfluenceTheLookOrThePassScores(int direction)
        {
            var a = Receive(direction, -1, hiddenShift: -450).Player;
            var b = Receive(direction, -1, hiddenShift: 450).Player;
            Assert.That((a.LookX, a.LookY), Is.EqualTo((b.LookX, b.LookY)));
            Assert.That(b.Options, Is.EqualTo(a.Options));
            Assert.That((b.Action, b.Receiver, b.AimX, b.AimY), Is.EqualTo((a.Action, a.Receiver, a.AimX, a.AimY)));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void TheExtraLookNeedsRecentFreeBallMemoryAndNewOutfieldPossessionInTheFinalThird(int direction)
        {
            foreach (var p in new[] {
                Receive(direction, 1, depth: 69999).Player, Receive(direction, 1, age: 17).Player,
                Receive(direction, 1, age: 0).Player, Receive(direction, 1, keeper: true).Player,
                Receive(direction, 1, controlled: false).Player, Receive(direction, 1, previouslyOwned: true).Player,
                Receive(direction, 1, forward: true).Player })
                Assert.That((p.LookX, p.LookY), Is.EqualTo((p.FacingX, p.FacingY)));
            var normal = Receive(direction, 1, scan: true).Player;
            Assert.That((normal.LookX, normal.LookY), Is.EqualTo((-normal.FacingX, -normal.FacingY)));
        }
    }
}
