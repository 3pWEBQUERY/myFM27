using System.Linq;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Lage der Spieler beim blinden Laufpass in Partie 53, Schritt 197.
        // Der letzte Blick lag 13 Schritte zurück. Der Spieler blickt zur Seitenlinie.
        private (MatchEngine game, MatchPlayer p, MatchPlayer q) BlindLane(int side, int age)
        {
            var game = Game(53);
            var p = game.Players[side * 11 + 7];
            var q = game.Players[(1 - side) * 11 + 9];
            foreach (var player in game.Players) player.Active = player == p || player == q;
            int sign = p.Direction;
            p.X = p.TargetX = 52500; p.Y = p.TargetY = 34000;
            p.FacingX = p.LookX = 5 * sign; p.FacingY = p.LookY = sign * 1000;
            p.ViewCos = -359;
            p.Boost(PlayerAttribute.Anticipation, 9 - p.Skill(PlayerAttribute.Anticipation));
            game.SetScene(p.Index);
            game.Ball.X -= 238 * sign;
            game.Ball.Y += 255 * sign;
            p.AimX = game.Ball.X - 4356 * sign;
            p.AimY = game.Ball.Y - 21091 * sign;
            p.Action = MatchAction.Lead;
            q.X = p.X - 128 * sign; q.Y = p.Y - 587 * sign;
            p.Vision.Contacts[q.Index].See(p.X + 40 * sign, p.Y - 2801 * sign, -84 * sign, 198 * sign, -age);
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.False);
            return (game, p, q);
        }

        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        public void BlindPassRespectsARecentClosingOpponentEvenAfterPrediction(int side, MatchAction action)
        {
            var (game, p, q) = BlindLane(side, 13);
            p.Action = action;
            Assert.That(game.BlockedPass(p), Is.True);
            p.Vision.Contacts[q.Index].Predict(0, 35, 12);
            q.X = p.X; q.Y = p.Y - 16000 * p.Direction;
            q.VY = 350 * p.Direction;
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.False);
            Assert.That(game.BlockedPass(p), Is.True, "Die Bewegung ausser Sicht ist unbekannt.");
        }

        [TestCase(0, 14, true)]
        [TestCase(1, 14, true)]
        [TestCase(0, 15, false)]
        [TestCase(1, 15, false)]
        [TestCase(0, -1, false)]
        [TestCase(1, -1, false)]
        public void MemoryAtReleaseExpiresEvenWhenTheRealDefenderIsClose(int side, int age, bool blocked)
        {
            var (game, p, _) = BlindLane(side, age);
            Assert.That(game.BlockedPass(p), Is.EqualTo(blocked));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void BlindPassCannotUseUnobservedPositionsOrDistantMemories(int side)
        {
            var (game, p, q) = BlindLane(side, 1);
            ref var seen = ref p.Vision.Contacts[q.Index];
            seen.Known = false;
            Assert.That(game.BlockedPass(p), Is.False);
            seen.See(p.X, p.Y - 5500 * p.Direction, 0, 0, 0);
            Assert.That(game.BlockedPass(p), Is.False);
            seen.See(p.X + 1800 * p.Direction, p.Y - 1400 * p.Direction, 0, 0, 0);
            Assert.That(game.BlockedPass(p), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TheVisibleEmptyLaneOverridesAnOldThreat(int side)
        {
            var (game, p, q) = BlindLane(side, 13);
            q.X = p.X; q.Y = p.Y + 8000 * p.Direction;
            p.LookY = -p.LookY;
            Assert.That(PitchVision.Visible(p, p.AimX, p.AimY), Is.True);
            Assert.That(game.BlockedPass(p), Is.False);
        }

        [Test]
        public void MidfielderChecksBehindBeforeReleasingTheBlindPass()
        {
            var game = Data.Value.Create(53, 8, 7);
            while (game.Tick < 196) game.Step();
            var p = game.Players.Single(x => x.Side == 0 && x.Number == 8);
            var q = game.Players.Single(x => x.Side == 1 && x.Number == 10);
            Assert.That(game.Query().Owner, Is.EqualTo(p.Index));
            Assert.That(p.Vision.Contacts[q.Index].SeenAt, Is.EqualTo(184));
            int nextLook = p.NextThink;
            Assert.That(nextLook, Is.EqualTo(199));
            game.Step();
            Assert.That(game.Events.Any(e => e.Tick == 197 && e.Kind == EventKind.Pass), Is.False);
            Assert.That(p.NextThink, Is.EqualTo(nextLook));
            Assert.That(p.Vision.NextScan, Is.LessThanOrEqualTo(nextLook));
            while (game.Tick < nextLook) game.Step();
            Assert.That(p.Vision.Contacts[q.Index].SeenAt, Is.EqualTo(nextLook));
            while (game.Tick < 265) game.Step();
            Assert.That(game.Events.Any(e => e.Tick >= nextLook &&
                e.Kind is EventKind.Pass or EventKind.Shot or EventKind.Recovery or EventKind.Restart), Is.True);
        }

        [TestCase(0, 0, 1)]
        [TestCase(1, 0, 1)]
        [TestCase(0, 0, -1)]
        [TestCase(1, 0, -1)]
        [TestCase(0, 1, -1)]
        [TestCase(1, 1, -1)]
        [TestCase(0, 2, 1)]
        [TestCase(1, 2, 1)]
        public void ScheduledLookTracksTheLaneOnlyDuringTheSamePossession(int side, int interruption, int turn)
        {
            var (game, p, q) = BlindLane(side, 1);
            p.Vision.Observe(p, game.Players, game.Ball, p.Index, side, 0);
            p.AimX = p.X - p.Direction * 8500;
            p.AimY = p.Y;
            int due = p.NextThink;
            p.Vision.CheckLaneAtNextLook(p);
            Assert.That(p.NextThink, Is.EqualTo(due));
            int owner = interruption == 1 ? -1 : p.Index;
            if (interruption == 2) p.Vision.Reset();
            p.FacingX = turn * p.Direction * 1000;
            p.FacingY = 0;
            q.X = p.AimX; q.Y = p.AimY;
            p.Vision.Observe(p, game.Players, game.Ball, owner, side, due);
            Assert.That(p.Vision.Contacts[q.Index].SeenAt == due, Is.EqualTo(interruption == 0));
            Assert.That(p.FacingX, Is.EqualTo(turn * p.Direction * 1000));
        }

        [TestCase(0, 2, false)]
        [TestCase(1, 2, false)]
        [TestCase(0, 12, true)]
        [TestCase(1, 12, true)]
        public void AnticipationLimitsHowFarTheRememberedOpponentIsAdvanced(int side, int skill, bool danger)
        {
            var (game, p, q) = BlindLane(side, 12);
            p.Boost(PlayerAttribute.Anticipation, skill - p.Skill(PlayerAttribute.Anticipation));
            p.Vision.Contacts[q.Index].See(p.X, p.Y - 3700 * p.Direction, 0, 180 * p.Direction, -12);
            Assert.That(game.BlockedPass(p), Is.EqualTo(danger));
        }

        [TestCase(0, 8)]
        [TestCase(1, 8)]
        [TestCase(0, 10)]
        [TestCase(1, 10)]
        public void TwoBlockersPromptTheSameLookInEitherPlayerOrder(int side, int visibleIndex)
        {
            var (game, p, q) = BlindLane(side, 13);
            var rival = game.Players[(1 - side) * 11 + visibleIndex];
            rival.Active = true;
            rival.X = p.X - 1000 * p.Direction; rival.Y = p.Y;
            rival.VX = rival.VY = 0;
            Assert.That(PitchVision.Visible(p, rival.X, rival.Y), Is.True);
            Assert.That(game.BlockedPass(p, out bool checkBehind), Is.True);
            Assert.That(checkBehind, Is.True);
        }

        private int FirstTouchAway(int side, int offset, int incoming, bool pressure, int runner = 0)
        {
            var game = Game();
            game.SetScene(-1);
            var p = game.Players[side * 11 + 7];
            var q = game.Players[(1 - side) * 11 + 9];
            p.Boost(PlayerAttribute.FirstTouch, 14 - p.Skill(PlayerAttribute.FirstTouch));
            p.X = 52500; p.Y = 34000;
            p.VX = runner * p.Direction; p.VY = 0;
            if (pressure)
                p.Vision.Contacts[q.Index].See(p.X - 700 * p.Direction, p.Y, p.VX, 0, 0);
            game.Ball.X = p.X + offset * p.Direction; game.Ball.Y = p.Y;
            game.Ball.VX = p.VX + incoming * p.Direction; game.Ball.VY = 0;
            game.Take(p);
            return (game.Ball.VX - p.VX) * p.Direction;
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, 130)]
        [TestCase(1, -130)]
        public void FirstTouchProtectsTheBallWhenItRollsBackTowardsTheOpponent(int side, int runner)
        {
            int free = FirstTouchAway(side, 460, -550, false, runner);
            int guarded = FirstTouchAway(side, 460, -550, true, runner);
            Assert.That(free, Is.Negative);
            Assert.That(guarded, Is.GreaterThan(free));
        }

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(0, -130)]
        [TestCase(1, 130)]
        public void FirstTouchDoesNotPushABallAlreadyMovingToSafety(int side, int runner)
        {
            int free = FirstTouchAway(side, 380, 880, false, runner);
            Assert.That(free, Is.Positive);
            Assert.That(FirstTouchAway(side, 380, 880, true, runner), Is.EqualTo(free));
        }
    }
}
