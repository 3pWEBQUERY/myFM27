using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Erste Abgabe quer zum Mitspieler. Zwei weit zurückstehende
        // Verteidiger geben die Linie vor. Die Rückgabe wird neu bewertet.
        private (MatchEngine g, MatchPlayer runner, MatchPlayer wall) CombinationScene(
            int side, byte experience, bool deflected = false, bool intercepted = false,
            bool stopped = false, bool observed = true, int role = 6, bool released = false, bool sawSource = true)
        {
            var g = Game(127);
            int first = side * 11, opposition = 11 - first, d = 1 - 2 * side;
            foreach (var player in g.Players) player.Active = false;
            MatchPlayer At(int i, int x, int y)
            {
                var p = g.Players[i];
                p.Active = true;
                p.X = p.TargetX = side == 0 ? x : 105000 - x;
                p.Y = p.TargetY = 34000 + d * y;
                p.FacingX = p.LookX = d * 1000;
                p.FacingY = p.LookY = p.Speed = p.VX = p.VY = 0;
                return p;
            }
            var runner = At(first + 6, 74000, -9500);
            var wall = At(first + 7, 75500, -1000);
            At(opposition + 2, 99000, -15000);
            At(opposition + 3, 95000, 11000);
            runner.Role = role; runner.DefRole = 14;
            wall.Role = 7;
            runner.Partnership[7] = wall.Partnership[6] = experience;
            g.SetScene(runner.Index);
            foreach (var player in g.Players) player.NextThink = 100;
            runner.FacingX = runner.LookX = d * 174;
            runner.FacingY = runner.LookY = d * 985;
            runner.Action = MatchAction.Foot;
            runner.AimX = wall.X; runner.AimY = wall.Y;
            runner.Receiver = wall.Index;
            if (observed)
                runner.Vision.Contacts[wall.Index].See(wall.X, wall.Y, 0, 0, 0);
            if (sawSource && !released)
            {
                wall.Vision.Contacts[runner.Index].See(runner.X, runner.Y, 0, 0, 3);
                wall.Vision.Ball.See(runner.X, runner.Y, 0, 0, 3);
                wall.Vision.Owner = runner.Index;
                wall.Vision.AttackingSide = side;
            }
            for (int i = 0; i < 4; i++) g.Step();
            Assert.That(g.Events.Count(e => e.Kind == EventKind.Pass), Is.EqualTo(1));
            if (released) return (g, runner, wall);
            if (deflected) g.Ball.LastTouch = opposition + 2;
            if (intercepted) g.Take(g.Players[opposition + 2]);
            g.Ball.X = wall.X; g.Ball.Y = wall.Y;
            g.Ball.VX = g.Ball.VY = g.Ball.VZ = 0;
            g.Take(wall);
            if (stopped) g.Stop(side, Restart.ThrowIn, wall.X, 0);
            runner.Vision.Reset();
            return (g, runner, wall);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CombinationRunnerMovesBeyondTheWallAfterACompletedPass(int side)
        {
            int Target(byte experience, int role = 6, bool observed = true)
            {
                var (g, p, q) = CombinationScene(side, experience, role: role, observed: observed);
                new DecisionEngine(Data.Value.RoleText).Think(p, g.Players, g.Ball,
                    q.Index, side, new TeamPlan(), 6, 0, new SimulationRandom(101));
                Assert.That(p.Vision.Owner, Is.EqualTo(q.Index));
                return (p.TargetX - q.X) * p.Direction;
            }
            Assert.That(Target(20), Is.GreaterThan(2000));
            Assert.That(Target(20), Is.GreaterThan(Target(0)));
            Assert.That(Target(20, 1), Is.EqualTo(Target(0, 1)));
            Assert.That(Target(20, observed: false), Is.EqualTo(Target(0)));
        }

        private (int lead, int shot, ulong state) CombinationReturn(int side, byte experience,
            bool deflected = false, bool intercepted = false, bool stopped = false, bool blocked = false,
            bool visible = true, bool offside = false, int age = 20, int speed = 150, bool waste = false, bool sawSource = true)
        {
            var (g, p, q) = CombinationScene(side, experience, deflected, intercepted, stopped, sawSource: sawSource);
            int d = p.Direction;
            p.X = q.X + d * 4500;
            p.VX = speed * d;
            q.LookX = q.FacingX = d * (visible ? 1000 : -1000);
            q.LookY = q.FacingY = 0;
            int opposition = (1 - side) * 11;
            var marker = g.Players[opposition + 3];
            if (blocked)
            {
                marker.X = p.X; marker.Y = p.Y;
            }
            if (offside)
            {
                marker.X = p.X - 1000 * d; marker.Y = q.Y + 17000 * d;
            }
            var plan = new TeamPlan { TimeWasting = waste ? 90 : 50 };
            var rng = new SimulationRandom(150);
            new DecisionEngine(Data.Value.RoleText).Think(q, g.Players, g.Ball,
                q.Index, side, plan, g.Tick + age, 0, rng);
            Assert.That(q.Vision.Contacts[p.Index].Known &&
                q.Vision.Contacts[p.Index].SeenAt == g.Tick + age, Is.EqualTo(visible));
            return (q.Options[(int)MatchAction.Lead], q.Options[(int)MatchAction.Shoot], rng.State);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CombinationReturnRewardsOnlyTheOpenMovingRunner(int side)
        {
            var newPair = CombinationReturn(side, 0);
            var familiar = CombinationReturn(side, 20);
            Assert.That(familiar.lead, Is.GreaterThan(CombinationReturn(side, 8).lead));
            Assert.That(CombinationReturn(side, 8).lead, Is.GreaterThan(newPair.lead));
            Assert.That(familiar.shot, Is.EqualTo(newPair.shot));
            Assert.That(familiar.state, Is.EqualTo(newPair.state));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CombinationReturnRequiresContinuityOfPossession(int side)
        {
            Assert.That(CombinationReturn(side, 20, deflected: true), Is.EqualTo(CombinationReturn(side, 0, deflected: true)));
            Assert.That(CombinationReturn(side, 20, intercepted: true), Is.EqualTo(CombinationReturn(side, 0, intercepted: true)));
            Assert.That(CombinationReturn(side, 20, stopped: true), Is.EqualTo(CombinationReturn(side, 0, stopped: true)));
            Assert.That(CombinationReturn(side, 20, age: 61), Is.EqualTo(CombinationReturn(side, 0, age: 61)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void CombinationReturnRespectsSightCoverOffsideAndTimeManagement(int side)
        {
            Assert.That(CombinationReturn(side, 20, blocked: true), Is.EqualTo(CombinationReturn(side, 0, blocked: true)));
            Assert.That(CombinationReturn(side, 20, visible: false), Is.EqualTo(CombinationReturn(side, 0, visible: false)));
            Assert.That(CombinationReturn(side, 20, offside: true), Is.EqualTo(CombinationReturn(side, 0, offside: true)));
            Assert.That(CombinationReturn(side, 20, speed: -150), Is.EqualTo(CombinationReturn(side, 0, speed: -150)));
            Assert.That(CombinationReturn(side, 20, waste: true), Is.EqualTo(CombinationReturn(side, 0, waste: true)));
        }

        // Keine gesetzte Annahme, beide Zuspiele laufen durch die Physik.
        // Die erste Abgabe ist vorgegeben. Danach entscheiden beide Spieler.
        [TestCase(0)]
        [TestCase(1)]
        public void CombinationRunnerCollectsARealReturnPassWithinFourSeconds(int side)
        {
            var (g, p, q) = CombinationScene(side, 20, released: true);
            p.NextThink = q.NextThink = 9;
            q.FacingX = q.LookX = -174 * p.Direction;
            q.FacingY = q.LookY = -985 * p.Direction;
            int release = g.Tick, origin = p.X;
            while (g.Tick - release < 4 * MatchMath.Hertz && g.Query().Owner != p.Index) g.Step();

            var passes = g.Events.Where(e => e.Kind == EventKind.Pass).ToArray();
            Assert.That(passes.Length, Is.EqualTo(2));
            Assert.That(passes[0].Success && passes[1].Success, Is.True);
            Assert.That((passes[0].PlayerId, passes[0].TargetId), Is.EqualTo((p.PersonId, q.PersonId)));
            Assert.That((passes[1].PlayerId, passes[1].TargetId), Is.EqualTo((q.PersonId, p.PersonId)));
            Assert.That(passes[1].Action, Is.EqualTo(MatchAction.Lead));
            Assert.That(g.Query().Owner, Is.EqualTo(p.Index));
            int gain = (p.X - origin) * p.Direction;
            Assert.That(gain, Is.GreaterThanOrEqualTo(3000));
            TestContext.Progress.WriteLine($"Doppelpass {side} · {release} → {passes[1].Tick} → {g.Tick} · {gain} mm Raumgewinn");
        }

        // Eine frische Sicht auf den Läufer nach der eigenen Ballannahme
        // verrät noch nicht, von wem der Ball gekommen ist.
        [TestCase(0)]
        [TestCase(1)]
        public void CombinationNeedsEvidenceOfThePasserBeforeReceiving(int side)
        {
            var unknown = CombinationReturn(side, 20, sawSource: false);
            var seen = CombinationReturn(side, 20);
            Assert.That(unknown, Is.EqualTo(CombinationReturn(side, 0, sawSource: false)));
            Assert.That(seen.lead, Is.GreaterThan(unknown.lead));
        }

        [TestCase(0, true, false, false, true)]
        [TestCase(1, true, false, false, true)]
        [TestCase(0, false, false, false, false)]
        [TestCase(1, false, false, false, false)]
        [TestCase(0, true, true, false, false)]
        [TestCase(1, true, true, false, false)]
        [TestCase(0, true, false, true, false)]
        [TestCase(1, true, false, true, false)]
        public void CombinationRequiresAnUnambiguousObservedFlight(int side, bool seenBall,
            bool stray, bool secondSource, bool expected)
        {
            var (g, p, q) = CombinationScene(side, 20, released: true, sawSource: false);
            for (int i = 0; i < 4; i++) g.Step();
            int d = p.Direction;
            q.Boost(PlayerAttribute.Anticipation, 20);
            q.Reaction = 12;
            var v = q.Vision;
            v.AttackingSide = side;
            v.BallAction = MatchAction.Foot;
            v.BallAge = 4;
            v.Contacts[p.Index].See(p.X, p.Y, 0, 0, g.Tick);
            if (seenBall) v.Ball.See(p.X + (stray ? 8000 : 0), p.Y + 1800*d, 0, 450*d, g.Tick);
            if (secondSource) v.Contacts[11 * side + 4].See(p.X + 600, p.Y, 0, 0, g.Tick);
            g.Ball.X = q.X; g.Ball.Y = q.Y;
            g.Take(q);
            Assert.That(q.Layoff.HasValue, Is.EqualTo(expected));
        }
    }
}
