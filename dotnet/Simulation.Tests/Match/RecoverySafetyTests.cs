using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Ein Verteidiger hat den anlaufenden Gegner und den Ball vor der
        // Eroberung im Blick. Er kann schon den zweiten Kontakt zum Klären nutzen.
        private int ClearanceTick(bool observed, bool nearOwnGoal, bool recent,
            int side = 0, int distance = 1850, int approach = 100, int age = 0)
        {
            var game = Game(84);
            game.SetScene(-1);
            var p = game.Players[11 * side + 3];
            var opponent = game.Players[11 * (1 - side) + 9];
            foreach (var player in game.Players)
                player.Active = player == p || player == opponent;
            int depth = nearOwnGoal ? 9600 : 46000;
            p.X = p.TargetX = side == 0 ? depth : 105000 - depth;
            p.Y = p.TargetY = 35000;
            opponent.X = opponent.TargetX = p.X + distance * p.Direction;
            opponent.Y = opponent.TargetY = p.Y;
            p.FacingX = p.Direction * 1000; p.FacingY = 0;
            opponent.FacingX = -p.FacingX; opponent.FacingY = 0;
            opponent.NextThink = 30;
            var b = game.Ball;
            b.X = p.X; b.Y = p.Y; b.VX = -230 * p.Direction; b.VY = 0; b.LastTouch = opponent.Index;
            int seenAt = recent ? -age : -30;
            if (observed)
            {
                p.Vision.Ball.See(b.X, b.Y, b.VX, b.VY, seenAt);
                int earlierX = opponent.X + age * approach * p.Direction;
                p.Vision.Contacts[opponent.Index].See(earlierX, opponent.Y, -approach * p.Direction, 0, seenAt);
            }
            game.Take(p);
            p.Action = MatchAction.Clear; p.NextThink = 30;
            p.AimX = p.X + 23000 * p.Direction; p.AimY = 8000;
            for (int i = 0; i < 20; i++)
            {
                game.Step();
                if (game.Events.Any(e => e.Kind == EventKind.Pass && e.PlayerId == p.PersonId)) return game.Tick;
            }
            Assert.Fail("Der Verteidiger klärt den Ball nicht.");
            return 0;
        }

        [Test]
        public void DefenderCanPrepareAnUrgentClearanceWhenHeSeesTheThreatAndTheIncomingBall()
        {
            int prepared = ClearanceTick(true, true, true);
            Assert.That(prepared, Is.InRange(4, 8));
            Assert.That(prepared, Is.LessThan(ClearanceTick(false, true, true)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void LastSeenApproachIsAdvancedToTheMomentOfTheClearance(int side)
        {
            int fresh = ClearanceTick(true, true, true, side, 1850, 250);
            Assert.That(ClearanceTick(true, true, true, side, 1850, 250, 7), Is.EqualTo(fresh));
            Assert.That(ClearanceTick(true, true, true, side, 1850, 250, 13), Is.GreaterThan(fresh));
        }

        [Test]
        public void AStalePositionOrALowRiskAreaDoesNotCauseAnUrgentClearance()
        {
            int unprepared = ClearanceTick(false, true, true);
            Assert.That(ClearanceTick(true, true, false), Is.EqualTo(unprepared));
            Assert.That(ClearanceTick(true, false, true), Is.EqualTo(unprepared));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AVisibleOpponentInTacklingRangeIsUrgentEvenAtRest(int side)
        {
            int ordinary = ClearanceTick(false, true, true, side, 900, 0);
            Assert.That(ClearanceTick(true, true, false, side, 900, 0), Is.EqualTo(ordinary));
            Assert.That(ClearanceTick(true, true, true, side, 1850, 0), Is.EqualTo(ordinary));
            int urgent = ClearanceTick(true, true, true, side, 900, 0);
            Assert.That(urgent, Is.LessThan(ordinary));
            Assert.That(urgent, Is.LessThanOrEqualTo(ClearanceTick(true, true, true, side)));
        }

        [TestCase(0, -1)]
        [TestCase(1, 1)]
        public void ShortSupportDoesNotShiftAnOpenTargetBackTowardsTheMarker(int side, int wing)
        {
            int Target(bool visible)
            {
                var game = Game();
                var sender = game.Players[11 * side + 3];
                var runner = game.Players[11 * side + 5];
                var marker = game.Players[11 * (1 - side) + 9];
                foreach (var p in game.Players) p.Active = p == sender || p == runner || p == marker;
                sender.X = side == 0 ? 12000 : 93000;
                sender.Y = runner.Y = 34000;
                runner.X = sender.X + 8000 * runner.Direction;
                runner.Role = 5;
                runner.BaseY = 34000 + wing * 18000;
                runner.FacingX = -runner.Direction * (visible ? 1000 : 600);
                runner.FacingY = visible ? 0 : -wing * 800;
                marker.X = runner.X;
                marker.Y = 34000 + wing * 1000;
                game.SetScene(sender.Index);
                new DecisionEngine(Data.Value.RoleText).Think(runner, game.Players, game.Ball,
                    sender.Index, side, new TeamPlan(), 0, 0, new SimulationRandom(5));
                Assert.That(runner.Vision.Contacts[marker.Index].Known, Is.EqualTo(visible));
                return (runner.TargetY - marker.Y) * wing;
            }

            int open = Target(false);
            Assert.That(open, Is.GreaterThan(5500));
            Assert.That(Target(true), Is.GreaterThanOrEqualTo(open));
        }

        [TestCase(0, -1, true)]
        [TestCase(1, 1, true)]
        [TestCase(0, -1, false)]
        [TestCase(1, 1, false)]
        public void AForwardClearanceAvoidsOnlyAnObservedBlockerAtTheKick(int side, int wing, bool visible)
        {
            var game = Game();
            var p = game.Players[11 * side + 3];
            var blocker = game.Players[11 * (1 - side) + 9];
            var press = game.Players[11 * (1 - side) + 10];
            foreach (var q in game.Players) q.Active = q == p || q == blocker || q == press;
            p.X = side == 0 ? 10000 : 95000;
            p.Y = 34000 + wing * 1000;
            p.FacingX = visible ? p.Direction * 1000 : 0;
            p.FacingY = visible ? 0 : -wing * 1000;
            blocker.X = p.X + p.Direction * 850;
            blocker.Y = p.Y + wing * 520;
            // Zweiter Gegner erzeugt Druck, ohne einen der Wege zu versperren.
            press.X = p.X - p.Direction * 650;
            press.Y = p.Y - wing * 700;
            game.SetScene(p.Index);
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball,
                p.Index, side, new TeamPlan(), 0, 0, new SimulationRandom(42));
            Assert.That(p.Vision.Contacts[blocker.Index].Known, Is.EqualTo(visible));
            Assert.That(p.Action, Is.EqualTo(MatchAction.Clear));
            Assert.That((p.AimX - p.X) * p.Direction, Is.Positive);
            Assert.That((p.AimY - p.Y) * wing < 0, Is.EqualTo(visible));
        }

        [TestCase(0, 5200, true, true)]
        [TestCase(1, -5200, true, true)]
        [TestCase(1, 5200, false, false)]
        [TestCase(0, 600, true, false)]
        public void ARetreatingDefenderCanRedirectAnAnticipatedLowCrossPastTheNearPost(
            int side, int lateral, bool observed, bool clears)
        {
            var game = Game(84);
            game.SetScene(-1);
            var defender = game.Players[11 * side + 3];
            var opponent = game.Players[11 * (1 - side) + 9];
            foreach (var q in game.Players) q.Active = q == defender || q == opponent;
            defender.X = side == 0 ? 6200 : 98800;
            defender.Y = 34000 + lateral;
            defender.VX = -170 * defender.Direction;
            opponent.X = defender.X + 1900 * defender.Direction; opponent.Y = defender.Y;
            var b = game.Ball;
            b.LastTouch = opponent.Index; b.X = defender.X; b.Y = defender.Y;
            b.Action = MatchAction.Cross; b.VX = -280 * defender.Direction;
            if (observed)
            {
                defender.Vision.Ball.See(b.X, b.Y, b.VX, 0, 0);
                defender.Vision.Contacts[opponent.Index].See(opponent.X, opponent.Y, -250 * defender.Direction, 0, 0);
            }
            game.Take(defender);
            Assert.That(b.Action == MatchAction.Clear, Is.EqualTo(clears));
            if (!clears) return;
            Assert.That(b.LastTouch, Is.EqualTo(defender.Index));
            Assert.That(b.VX * defender.Direction, Is.Negative);
            Assert.That(b.VY * lateral, Is.Positive);
            Assert.That(game.Events.Any(e => e.Restart == Restart.Corner), Is.False);
            for (int i = 0; i < 60 && !game.Events.Any(e => e.Restart == Restart.Corner); i++)
                game.Step();
            Assert.That(game.Events.Any(e => e.Restart == Restart.Corner && e.Side != side), Is.True);
        }

        [TestCase(0, 800, true)]
        [TestCase(1, 800, true)]
        [TestCase(0, 9600, false)]
        [TestCase(1, 9600, false)]
        public void KeeperProtectsTheGoalUntilTheDefenderCanBuildUpSafely(int side, int range, bool inGoal)
        {
            var game = Game(84);
            var keeper = game.Players[11 * side];
            var defender = game.Players[11 * side + 2];
            var rival = game.Players[11 * (1 - side) + 10];
            foreach (var p in game.Players) p.Active = p == keeper || p == defender || p == rival;
            keeper.X = side == 0 ? 1500 : 103500;
            keeper.Y = 34000;
            keeper.FacingX = keeper.Direction * 1000; keeper.FacingY = 0;
            defender.X = keeper.X + 5500 * keeper.Direction;
            defender.Y = 34400;
            rival.X = defender.X + range * keeper.Direction; rival.Y = defender.Y;
            game.SetScene(defender.Index);
            defender.NextThink = rival.NextThink = 10;
            game.Step();
            Assert.That(keeper.Vision.Contacts[rival.Index].Known, Is.True);
            Assert.That(System.Math.Abs(keeper.TargetY - 34000) <= 3660, Is.EqualTo(inGoal));
        }

        [TestCase(0, 0)]
        [TestCase(22666, 0)]
        [TestCase(22667, 1)]
        [TestCase(45333, 1)]
        [TestCase(45334, 2)]
        [TestCase(68000, 2)]
        public void AttackOriginsUseThreeEqualStripsAcrossTheWidth(int y, int expected)
        {
            Assert.That(MatchEngine.AttackZone(y), Is.EqualTo(expected));
            Assert.That(MatchEngine.AttackZone(MatchMath.WidthMm - y), Is.EqualTo(2 - expected));
        }

        [TestCase(false, 0, true)]
        [TestCase(true, 0, false)]
        [TestCase(false, 28, false)]
        public void AChallengeRequiresTimeToRecoverAndAnUpToDateBallLocation(bool missed, int age, bool tackles)
        {
            var game = Game(59);
            var carrier = game.Players[3];
            var rival = game.Players[20];
            foreach (var p in game.Players) p.Active = p == carrier || p == rival;
            carrier.X = carrier.TargetX = 12000; carrier.Y = carrier.TargetY = 37000;
            rival.X = rival.TargetX = carrier.X + 810;
            rival.Y = rival.TargetY = carrier.Y;
            game.SetScene(carrier.Index);
            game.Ball.X = carrier.X + 310;
            rival.FacingX = -1000; rival.FacingY = 0;
            carrier.NextThink = rival.NextThink = 10;
            rival.Vision.Ball.See(game.Ball.X - age * 300, game.Ball.Y, 0, 0, -age);
            if (missed) game.MissedControl(rival);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Duel), Is.EqualTo(tackles));
        }

        [TestCase(50)]
        [TestCase(85)]
        public void ATackleCannotReachStraightThroughTheCarriersBody(int aggression)
        {
            var setup = new MatchSetup(59);
            setup.Away.Tackling = aggression;
            var game = Data.Value.Create(setup);
            var carrier = game.Players[3];
            var rival = game.Players[20];
            foreach (var other in game.Players) other.Active = other == carrier || other == rival;
            carrier.X = carrier.TargetX = 12000; carrier.Y = carrier.TargetY = 37000;
            rival.X = rival.TargetX = carrier.X + 730;
            rival.Y = rival.TargetY = carrier.Y;
            game.SetScene(carrier.Index);
            game.Ball.X = carrier.X - 260;
            rival.FacingX = -1000; rival.FacingY = 0;
            carrier.NextThink = rival.NextThink = 10;
            rival.Vision.Ball.See(game.Ball.X, game.Ball.Y, 0, 0, 0);
            game.Step();
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Duel), Is.False);
        }
    }
}
