using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Alle Lagen werden um den Mittelpunkt gespiegelt. Der zweite
        // Verteidiger verändert weder den nächsten Abstand noch den Passweg.
        private (MatchEngine Game, MatchPlayer Carrier, MatchPlayer Receiver, ulong State) TeamPlayScene(
            int side, int rivals, int forward = 9000, int across = 8000, bool cover = false,
            bool unseen = false, bool crowded = false, int velocity = 0)
        {
            var game = Game();
            int d = 1 - 2 * side;
            int first = side * 11, opposition = 11 - first;
            var p = game.Players[first + 6];
            foreach (var q in game.Players) q.Active = false;
            MatchPlayer Place(int index, int x, int y)
            {
                var q = game.Players[index];
                q.Active = true;
                q.X = q.TargetX = 52500 + d * (x - 13500);
                q.Y = q.TargetY = 34000 + d * (y - (across > 21000 ? 16000 : 0));
                q.FacingX = q.LookX = d * 1000;
                q.FacingY = q.LookY = q.VX = q.VY = q.Speed = 0;
                return q;
            }

            Place(p.Index, 0, 0);
            var mate = Place(first + 7, forward, across);
            mate.VX = d * velocity;
            if (rivals > 0) Place(opposition + 3, 5600, -5300);
            if (rivals > 1) Place(opposition + 4, unseen ? -9800 : 9800, -7200);
            if (rivals > 2) Place(opposition + 5, 11400, -3300);
            if (cover) Place(opposition + 8, forward + 400, across);
            if (crowded) Place(opposition + 2, 2000, -1300);
            game.SetScene(p.Index);
            foreach (var q in game.Players) q.NextThink = 110;
            var random = new SimulationRandom(42);
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball,
                p.Index, side, new TeamPlan(), 0, 0, random);
            return (game, p, mate, random.State);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TeamPlayUsesAVisibleTwoOnOneOnlyForAFreeOutlet(int side)
        {
            var two = TeamPlayScene(side, 1);
            var equal = TeamPlayScene(side, 2);
            var hidden = TeamPlayScene(side, 2, unseen: true);
            int Foot(MatchPlayer q) => q.Options[(int)MatchAction.Foot];
            Assert.Multiple(() =>
            {
                Assert.That(Foot(two.Carrier), Is.GreaterThan(Foot(equal.Carrier)));
                Assert.That(Foot(two.Carrier), Is.EqualTo(Foot(hidden.Carrier)));
                Assert.That(Foot(two.Carrier), Is.GreaterThan(Foot(TeamPlayScene(side, 0).Carrier)));
                Assert.That(Foot(TeamPlayScene(side, 1, cover: true).Carrier), Is.LessThan(Foot(equal.Carrier)));
                Assert.That(two.State, Is.EqualTo(equal.State));
                Assert.That(two.Carrier.Receiver, Is.EqualTo(two.Receiver.Index));
            });
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TeamPlaySwitchesOutOfACrowdedWingOnlyToAnOpenWing(int side)
        {
            var free = TeamPlayScene(side, 2, across: 32000);
            var quiet = TeamPlayScene(side, 1, across: 32000);
            var marked = TeamPlayScene(side, 2, across: 32000, cover: true);
            int Switch(MatchPlayer q) => q.Options[(int)MatchAction.Switch];
            Assert.Multiple(() =>
            {
                Assert.That(Switch(free.Carrier), Is.GreaterThan(Switch(quiet.Carrier)));
                Assert.That(free.Carrier.Action, Is.EqualTo(MatchAction.Switch));
                Assert.That(free.Carrier.Receiver, Is.EqualTo(free.Receiver.Index));
                Assert.That(marked.Carrier.Action, Is.Not.EqualTo(MatchAction.Switch));
                Assert.That(quiet.State, Is.EqualTo(free.State));
            });
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TeamPlayJudgesTheArrivalPointAndKeepsTheCoachInstruction(int side)
        {
            int Lead(int rivals, int speed) => TeamPlayScene(side, rivals, 5000,
                11000, velocity: speed).Carrier.Options[(int)MatchAction.Lead];
            Assert.That(Lead(1, 125), Is.GreaterThan(Lead(2, 125)));
            Assert.That(Lead(1, -200), Is.EqualTo(Lead(2, -200)));
            var (_, p, mate, _) = TeamPlayScene(side, 1);
            p.Receiver = mate.Index; p.Action = MatchAction.Foot;
            p.AimX = mate.X; p.AimY = mate.Y;
            Assert.That(DecisionEngine.TempoAdjustment(p, 1, new TeamPlan()), Is.Negative);
            Assert.That(DecisionEngine.TempoAdjustment(p, 1, new TeamPlan { TimeWasting = 80 }), Is.Zero);
            mate.Active = false;
            p.Vision.Contacts[mate.Index].Known = false;
            Assert.That(DecisionEngine.TempoAdjustment(p, 1, new TeamPlan()), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TeamPlayDoesNotSpeedUpThroughAnObservedOffsideLine(int side)
        {
            var (game, p, mate, _) = TeamPlayScene(side, 1);
            int first = 11 * (1 - side);
            p.X += p.Direction * 20000;
            mate.X += p.Direction * 20000;
            var defender = game.Players[first + 3];
            defender.X += p.Direction * 20000;
            var keeper = game.Players[first];
            keeper.Active = true;
            keeper.X = p.X + p.Direction * 42000;
            keeper.Y = 34000;
            game.Ball.X = p.X;
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 1);
            p.Receiver = mate.Index; p.Action = MatchAction.Foot;
            p.AimX = mate.X; p.AimY = mate.Y;
            Assert.That(p.Vision.Contacts[keeper.Index].Known, Is.True);
            Assert.That(DecisionEngine.TempoAdjustment(p, 2, new TeamPlan()), Is.Zero);
            defender.X = mate.X + p.Direction * 600;
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 2);
            Assert.That(DecisionEngine.TempoAdjustment(p, 3, new TeamPlan()), Is.Negative);
        }

        // Den Pass festhalten und nur das Tempo vergleichen. Vor jedem
        // Kontakt bleiben die aktuellen Sichtungen und der Druck wirksam.
        private int TeamPlayRelease(int side, int rivals, int forward, bool crowded = false, bool stale = false)
        {
            var (game, p, mate, _) = TeamPlayScene(side, rivals, forward, crowded: crowded);
            p.Action = MatchAction.Foot;
            p.Receiver = mate.Index;
            p.AimX = mate.X; p.AimY = mate.Y;
            p.TargetX = p.X; p.TargetY = p.Y; p.Speed = 0;
            p.NextThink = 110;
            while (game.Tick < 75 && !game.Events.Any(e => e.Kind == EventKind.Pass))
            {
                if (!stale)
                {
                    p.Vision.NextScan = 100;
                    p.FacingX = p.Direction * 1000; p.FacingY = 0;
                    p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, game.Tick);
                }
                game.Step();
            }
            return game.Events.Single(e => e.Kind == EventKind.Pass).Tick;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TeamPlayChangesReleaseTimeWithoutHoldingUnderPressure(int side)
        {
            int normal = TeamPlayRelease(side, 2, 9000);
            int lateral = TeamPlayRelease(side, 2, 500);
            Assert.Multiple(() =>
            {
                int fast = TeamPlayRelease(side, 1, 9000);
                int slow = TeamPlayRelease(side, 3, 500);
                TestContext.Progress.WriteLine($"Seite {side} · Vorwärts {normal} / Überzahl {fast} · Quer {lateral} / Unterzahl {slow} Schritte");
                Assert.That(fast, Is.InRange(4, normal - 1));
                Assert.That(TeamPlayRelease(side, 1, 9000, stale: true), Is.EqualTo(normal));
                Assert.That(slow, Is.GreaterThan(lateral));
                Assert.That(TeamPlayRelease(side, 3, 500, crowded: true), Is.LessThan(lateral));
            });
        }
    }
}
