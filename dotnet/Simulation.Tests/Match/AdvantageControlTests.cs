using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static int AtDepth(int side, int depth) => side == 0 ? depth : MatchMath.LengthMm - depth;
        private const int FoulDepth = 75000;

        private MatchEngine WithAdvantage(int side, int depth = FoulDepth)
        {
            var game = Game();
            var attacker = game.Players[side * 11 + 8];
            var offender = game.Players[(1 - side) * 11 + 3];
            foreach (var p in game.Players)
            {
                p.X = p.TargetX = AtDepth(side, p.Side == side ? 50000 : 95000);
                p.Y = p.TargetY = 34000;
                p.Speed = 0;
            }
            attacker.X = attacker.TargetX = AtDepth(side, depth);
            attacker.Y = attacker.TargetY = 24000;
            attacker.VX = attacker.Direction * 140;
            offender.X = attacker.X; offender.Y = 24700;
            game.SetScene(attacker.Index);
            game.Foul(offender, attacker, DuelResult.Foul, false);
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Foul), Is.EqualTo(1));
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            return game;
        }

        private MatchEngine PassAfterFoul(int side, bool offside = false)
        {
            var game = WithAdvantage(side);
            var sender = game.Players[side * 11 + 8];
            var runner = game.Players[side * 11 + 10];
            var offender = game.Players[(1 - side) * 11 + 3];
            offender.TargetY = offender.Y = 36000;
            runner.X = runner.TargetX = AtDepth(side, offside ? 97000 : 91000);
            runner.Y = runner.TargetY = sender.Y;
            foreach (var p in game.Players) p.NextThink = 90;
            sender.AimX = runner.X; sender.AimY = runner.Y;
            sender.Action = MatchAction.Foot; sender.Receiver = runner.Index;
            for (int i = 0; i < 4; i++) game.Step();
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).PlayerId, Is.EqualTo(sender.PersonId));
            // Ohne eine Ballannahme fliegt das Zuspiel über fünf Meter hinaus.
            while (game.Tick < 21 && (game.Ball.X - sender.X) * sender.Direction < 6500) game.Step();
            game.Step();
            Assert.That((game.Ball.X - sender.X) * sender.Direction, Is.GreaterThan(5000));
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            return game;
        }

        private static void ExpectOriginalKick(MatchEngine game, int side)
        {
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Restart), Is.EqualTo(1));
            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That((kick.Restart, kick.Side, kick.EndX, kick.EndY),
                Is.EqualTo((Restart.DirectFreeKick, side, AtDepth(side, FoulDepth), 24700)));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void AdvantageControlAnInterceptionIsNotGroundGained(int side, bool keeper)
        {
            var game = PassAfterFoul(side);
            var rival = game.Players[(1 - side) * 11 + (keeper ? 0 : 4)];
            rival.X = game.Ball.X; rival.Y = game.Ball.Y;
            game.Take(rival, keeper);
            ExpectOriginalKick(game, side);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Recovery), Is.False);
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).Success, Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AdvantageControlOffsideOnTheFirstPassReturnsToTheFoul(int side)
        {
            var game = PassAfterFoul(side, true);
            var receiver = game.Players[side * 11 + 10];
            receiver.X = game.Ball.X; receiver.Y = game.Ball.Y;
            game.Take(receiver);
            ExpectOriginalKick(game, side);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Offside), Is.False);
        }

        [TestCase(0, true)]
        [TestCase(1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        public void AdvantageControlLastTouchDecidesTheRestartOfAnUnreceivedPass(int side, bool tipped)
        {
            var game = PassAfterFoul(side);
            game.Ball.Y = 90; game.Ball.VY = -420;
            if (tipped) game.Ball.LastTouch = (1 - side) * 11 + 4;
            game.Step();
            if (!tipped) ExpectOriginalKick(game, side);
            else
            {
                var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
                Assert.That((kick.Restart, kick.Side), Is.EqualTo((Restart.ThrowIn, side)));
            }
        }

        [TestCase(0, 5000)]
        [TestCase(1, 5000)]
        [TestCase(0, 5001)]
        [TestCase(1, 5001)]
        public void AdvantageControlDribbleUsesTheDistanceAtTheLastTouch(int side, int gain)
        {
            var game = WithAdvantage(side);
            game.Ball.X = AtDepth(side, FoulDepth + gain);
            game.Take(game.Players[(1 - side) * 11 + 4]);
            if (gain <= 5000) ExpectOriginalKick(game, side);
            else Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
        }

        [TestCase(0, 5000)]
        [TestCase(1, 5000)]
        [TestCase(0, 5001)]
        [TestCase(1, 5001)]
        public void AdvantageControlIsMeasuredOnLegalReceptionEvenBeforeTurningBack(int side, int gain)
        {
            var game = PassAfterFoul(side);
            var receiver = game.Players[side * 11 + 10];
            receiver.X = game.Ball.X = AtDepth(side, FoulDepth + gain);
            receiver.Y = game.Ball.Y;
            game.Take(receiver);
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Pass).Success, Is.True);
            game.Ball.X -= receiver.Direction * 100;
            game.Take(game.Players[(1 - side) * 11 + 4]);
            if (gain <= 5000) ExpectOriginalKick(game, side);
            else Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AdvantageControlShotAndSaveInOneTickFinishTheAdvantage(int side)
        {
            var game = WithAdvantage(side, 86500);
            var striker = game.Players[side * 11 + 10];
            foreach (var rival in game.Players.Where(p => p.Side != side)) rival.Y = 41000;
            striker.X = game.Ball.X = AtDepth(side, 90000);
            striker.Y = game.Ball.Y = 24000;
            striker.Boost(PlayerAttribute.Heading, 20 - striker.Skill(PlayerAttribute.Heading));
            game.Ball.Z = 1700;
            game.Take(striker, airborne: true);
            var shot = game.Events.Single(e => e.Kind == EventKind.Shot);
            Assert.That(shot.Shot, Is.EqualTo(ShotKind.Header));
            game.Take(game.Players[(1 - side) * 11], true);
            Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Recovery).Tick, Is.EqualTo(shot.Tick));
        }

        [TestCase(0, -1000)]
        [TestCase(1, -1000)]
        [TestCase(0, 1800)]
        [TestCase(1, 1800)]
        public void AdvantageControlSecondFoulDoesNotMoveTheKickBackwards(int side, int distance)
        {
            var game = WithAdvantage(side);
            var victim = game.Players[side * 11 + 8];
            var next = game.Players[(1 - side) * 11 + 4];
            next.X = victim.X = game.Ball.X = AtDepth(side, FoulDepth + distance);
            next.Y = victim.Y - 700;
            victim.VX = 0;
            game.Foul(next, victim, DuelResult.Reckless, false);
            Assert.That(game.Events.Count(e => e.Kind == EventKind.Foul), Is.EqualTo(2));
            Assert.That(game.Events.Single(e => e.Kind == EventKind.Yellow).PlayerId, Is.EqualTo(next.PersonId));
            if (distance < 0) ExpectOriginalKick(game, side);
            else Assert.That(game.Events.Single(e => e.Kind == EventKind.Restart).EndX, Is.EqualTo(next.X));
        }

        [TestCase(0, 49)]
        [TestCase(1, 49)]
        [TestCase(0, 50)]
        [TestCase(1, 50)]
        public void AdvantageControlTimeLimitAlsoAppliesWhileAPassIsInFlight(int side, int tick)
        {
            var game = PassAfterFoul(side);
            // Den Pass ohne Ballkontakt bis zur jeweils geprüften Frist laufen lassen.
            foreach (var p in game.Players) p.Y = p.TargetY = 55000;
            game.Ball.VX = 100 * game.Players[side * 11 + 8].Direction;
            game.Ball.VY = 0;
            while (game.Tick < tick) game.Step();
            Assert.That(game.Query().Owner, Is.EqualTo(-1));
            game.Take(game.Players[(1 - side) * 11 + 4]);
            if (tick < 50) ExpectOriginalKick(game, side);
            else Assert.That(game.Events.Any(e => e.Kind == EventKind.Restart), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void AdvantageControlASecondFoulInTheAreaGivesAPenalty(int side)
        {
            var game = WithAdvantage(side, 87000);
            var victim = game.Players[side * 11 + 8];
            var defender = game.Players[(1 - side) * 11 + 4];
            defender.X = victim.X = game.Ball.X = AtDepth(side, 89000);
            defender.Y = victim.Y - 700;
            game.Foul(defender, victim, DuelResult.Foul, false);
            var kick = game.Events.Single(e => e.Kind == EventKind.Restart);
            Assert.That((kick.Restart, kick.Side), Is.EqualTo((Restart.Penalty, side)));
        }
    }
}
