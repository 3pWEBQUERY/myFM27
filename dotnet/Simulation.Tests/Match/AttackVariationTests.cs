using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der erste Versuch wird ausgespielt. Der anschliessende Vergleich
        // setzt beide Spieler in dieselbe zweite Lage noch vor dem Ausgang.
        private MatchEngine PastRelease(int side, int depth, int targetY, bool shoot)
        {
            var game = Game();
            var p = game.Players[side * 11 + 9];
            var other = game.Players[side * 11 + 7];
            game.SetScene(p.Index);
            foreach (var q in game.Players)
            {
                q.Active = q == p || q == other && !shoot;
                q.NextThink = 120;
                q.VX = q.VY = q.Speed = q.FacingY = q.LookY = 0;
                q.FacingX = q.LookX = p.Direction * 1000;
                q.X = q.TargetX = 52500 + p.Direction * (depth - 52500 + (q == p ? 0 : 8200));
                q.Y = q.TargetY = q == p ? 34000 : targetY;
            }
            game.Ball.X = p.X;
            game.Ball.Y = p.Y;
            p.Action = shoot ? MatchAction.Shoot : MatchAction.Lead;
            p.AimX = shoot ? (side == 0 ? 105000 : 0) : other.X;
            p.Receiver = shoot ? -1 : other.Index;
            p.AimY = targetY;
            for (int i = 0; i < 65 && !game.Events.Any(e =>
                e.Kind == EventKind.Shot || e.Kind == EventKind.Pass); i++) game.Step();
            Assert.That(game.Events.Last().Tick, Is.EqualTo(game.Tick));
            Assert.That(game.Events.Count(e => e.Kind == (shoot ? EventKind.Shot : EventKind.Pass)), Is.EqualTo(1));
            return game;
        }

        private (int Pass, int Lead, int Receiver, int Aim, MatchAction Action, ulong State) NextChoice(
            int side, int previousY, bool shot, int elapsed = 100, bool blocked = false,
            int offset = 0, bool blind = false, int forward = 8200, int velocity = 0, int lateral = 7000)
        {
            int depth = shot ? 94100 : 76500;
            var game = PastRelease(side, depth, previousY, shot);
            var p = game.Players[side * 11 + 9];
            var outlet = game.Players[side * 11 + 7];
            var marker = game.Players[(1 - side) * 11 + 4];
            int d = p.Direction;
            p.Vision.Reset();
            p.X = 52500 + d * (depth - 52500 + offset);
            p.Y = 34000;
            p.Role = shot ? 8 : 5;
            p.FacingX = 1000 * d * (blind ? -1 : 1);
            p.FacingY = p.VY = p.VX = 0;
            outlet.X = p.X + d * forward; outlet.Y = 34000 + lateral;
            outlet.VX = d * velocity; outlet.VY = 0;
            marker.Active = blocked;
            marker.X = p.X + d * (shot ? 5450 : 4100);
            marker.Y = shot ? 35300 : 37500;
            marker.VX = marker.VY = 0;
            var rng = new SimulationRandom(42);
            var ball = new MatchBall { X = p.X, Y = p.Y, LastTouch = p.Index, Action = MatchAction.Hold };
            new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, ball, p.Index, side,
                new TeamPlan(), game.Tick + elapsed, 0, rng);
            return (p.Options[(int)MatchAction.Foot], p.Options[(int)MatchAction.Lead], p.Receiver, p.AimY, p.Action, rng.State);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AttackVariationValuesAnOpenDifferentChannelFromTheSameArea(int side)
        {
            var repeat = NextChoice(side, 41000, false);
            var different = NextChoice(side, 27000, false);
            Assert.That(different.Receiver, Is.EqualTo(11 * side + 7));
            Assert.That(different.State, Is.EqualTo(repeat.State));
            Assert.That(different.Pass, Is.GreaterThan(repeat.Pass));
        }

        [TestCase(0, true, 0, 100)]
        [TestCase(1, true, 0, 100)]
        [TestCase(0, false, -22000, 100)]
        [TestCase(1, false, -22000, 100)]
        [TestCase(0, false, 0, 26000)]
        [TestCase(1, false, 0, 26000)]
        public void AttackVariationNeverRewardsABlockedRouteOrUnrelatedPass(int side, bool blocked, int offset, int age)
        {
            Assert.That(NextChoice(side, 27000, false, age, blocked, offset),
                Is.EqualTo(NextChoice(side, 41000, false, age, blocked, offset)));
        }

        [TestCase(0, 2000, -250, 7000, false, false)]
        [TestCase(1, 2000, -250, 7000, false, false)]
        [TestCase(0, 5000, -200, 13000, true, false)]
        [TestCase(1, 5000, -200, 13000, true, false)]
        [TestCase(0, 5000, 150, 13000, true, true)]
        [TestCase(1, 5000, 150, 13000, true, true)]
        public void AttackVariationChecksEachProjectedReceivingPoint(int side,
            int forward, int speed, int lateral, bool foot, bool lead)
        {
            // Bei 5 m Vorsprung und 13 m seitlichem Abstand bremst der
            // entgegenkommende Spieler für den Fusspass nach 14 Schritten.
            // Das Laufziel liegt nach 20 Schritten nur noch 1 m vor dem Passgeber.
            var repeat = NextChoice(side, 34000 + lateral, false, forward: forward, velocity: speed, lateral: lateral);
            var other = NextChoice(side, 27000, false, forward: forward, velocity: speed, lateral: lateral);
            Assert.That(repeat.Pass, Is.GreaterThan(-1000));
            Assert.That(repeat.Lead, Is.GreaterThan(-1000));
            Assert.That(other.State, Is.EqualTo(repeat.State));
            Assert.Multiple(() =>
            {
                Assert.That(other.Pass > repeat.Pass, Is.EqualTo(foot), "Pass in den Fuss");
                Assert.That(other.Lead > repeat.Lead, Is.EqualTo(lead), "Pass in den Lauf");
            });
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AttackVariationShooterCanUseTheOtherEquallyOpenCorner(int side)
        {
            var first = NextChoice(side, 31400, true);
            var second = NextChoice(side, 36600, true);
            Assert.That(first.Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(second.Action, Is.EqualTo(MatchAction.Shoot));
            Assert.That(first.State, Is.EqualTo(second.State));
            Assert.That(first.Aim, Is.EqualTo(36600));
            Assert.That(second.Aim, Is.EqualTo(31400));
        }

        [TestCase(0, true, false)]
        [TestCase(1, true, false)]
        [TestCase(0, false, true)]
        [TestCase(1, false, true)]
        public void AttackVariationCannotInventAFreeShotOrSeeBehindTheShooter(int side, bool block, bool blind)
        {
            Assert.That(NextChoice(side, 31400, true, blocked: block, blind: blind),
                Is.EqualTo(NextChoice(side, 36600, true, blocked: block, blind: blind)));
        }

        private int TimeToSecondRelease(int side, int priorDepth, bool runner, bool recent)
        {
            var game = PastRelease(side, priorDepth, 27000, false);
            var p = game.Players[side * 11 + 9];
            var mate = game.Players[side * 11 + 7];
            p.X = p.TargetX = 52500 + p.Direction * 6500;
            p.Y = p.TargetY = 34000;
            p.FacingX = p.LookX = 1000 * p.Direction;
            p.FacingY = p.LookY = p.VX = p.VY = 0;
            mate.X = p.X + p.Direction * 10400;
            mate.Y = 40400;
            mate.VX = runner ? 110 * p.Direction : 0;
            mate.VY = 0;
            mate.TargetX = mate.X + (runner ? 8500 * p.Direction : 0);
            mate.TargetY = mate.Y; mate.Speed = runner ? 110 : 0;
            game.Ball.X = p.X; game.Ball.Y = p.Y;
            game.Ball.VX = game.Ball.VY = game.Ball.VZ = 0;
            game.Take(p);
            p.Vision.Reset();
            p.Vision.Observe(p,game.Players,game.Ball,p.Index,side,game.Tick - (recent ? 0 : 32));
            p.NextThink = mate.NextThink = game.Tick + 100;
            p.Action = MatchAction.Lead; p.Receiver = mate.Index;
            p.AimX = mate.X; p.AimY = mate.Y;
            int start = game.Tick;
            while (game.Tick < start + 60 && game.Events.Count(e=>e.Kind==EventKind.Pass)<2) game.Step();
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Pass), Is.EqualTo(2));
            return game.Tick - start;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AttackVariationReleasesAnObservedRunEarlierAfterAPreparedPass(int side)
        {
            int fast = TimeToSecondRelease(side, 61000, true, true);
            int normal = TimeToSecondRelease(side, 79000, true, true);
            Assert.That(fast, Is.InRange(4, normal - 1));
            Assert.That(TimeToSecondRelease(side, 61000, false, true), Is.EqualTo(normal));
            Assert.That(TimeToSecondRelease(side, 61000, true, false), Is.EqualTo(normal));
        }
    }
}
