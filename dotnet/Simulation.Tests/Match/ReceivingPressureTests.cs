using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        // Der Ball erreicht Spieler 218 bei Schritt 2390 in Spiel 117 von
        // 4CB. Sein Gegenüber läuft beim nächsten Blick noch aus 4,3 m an.
        private MatchPlayer BoxReception(int side, int speed, int wait = 11, int depth = 15897,
            bool visible = true, int lateral = -630, int anticipation = 16, PitchSurface surface = PitchSurface.Dry,
            MatchAction action = MatchAction.Hold, bool previous = false)
        {
            var g = Game(117);
            var p = g.Players[11 * side + 3];
            var rival = g.Players[11 * (1 - side) + 9];
            foreach (var player in g.Players) player.Active = player == p || player == rival;
            int d = p.Direction;
            p.Boost(PlayerAttribute.Anticipation, anticipation - p.Skill(PlayerAttribute.Anticipation));
            p.X = side == 0 ? depth : 105000 - depth;
            p.Y = 34000 - d * 2424;
            p.FacingX = d * (visible ? 1000 : -1000);
            p.FacingY = 0;
            p.VX = -115 * d;
            p.VY = -224 * d;
            rival.X = p.X + d * 4297;
            rival.Y = p.Y + d * lateral;
            rival.VX = d * speed;
            rival.VY = d * -32;
            g.SetScene(p.Index);
            g.Ball.X = p.X - d * 170;
            g.Ball.Y = p.Y - d * 1262;
            g.Ball.VX = d * -111;
            g.Ball.VY = d * -128;
            g.Ball.Action = action;
            if (previous)
                p.Vision.Contacts[rival.Index].See(rival.X - rival.VX, rival.Y - rival.VY, rival.VX, rival.VY, 2390);
            new DecisionEngine(Data.Value.RoleText, surface).Think(p, g.Players, g.Ball, p.Index, side,
                new TeamPlan(), 2391, 0, new SimulationRandom(117), preparation: wait);
            Assert.That(p.Vision.Contacts[rival.Index].Known, Is.EqualTo(visible || previous));
            return p;
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingPressureAccountsForTheRunUntilControl(int side)
        {
            var closing = BoxReception(side, -363);
            var away = BoxReception(side, 363);
            int Option(MatchPlayer p, MatchAction a) => p.Options[(int)a];
            TestContext.Progress.WriteLine($"Annahme {side} · bei Annäherung Klären {Option(closing, MatchAction.Clear)}, Dribbling {Option(closing, MatchAction.Dribble)} · bei Rückzug Klären {Option(away, MatchAction.Clear)}, Dribbling {Option(away, MatchAction.Dribble)}");
            Assert.That(Option(closing, MatchAction.Clear), Is.GreaterThan(Option(away, MatchAction.Clear)));
            Assert.That(Option(closing, MatchAction.Dribble), Is.LessThan(Option(away, MatchAction.Dribble)));
            Assert.That(Option(closing, MatchAction.Shoot), Is.EqualTo(Option(away, MatchAction.Shoot)));
            Assert.That(Option(closing, MatchAction.Clear), Is.GreaterThan(Option(closing, MatchAction.Dribble)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingPressureOnlyLooksAheadDuringTheRemainingPreparation(int side)
        {
            int Clear(int wait) => BoxReception(side, -363, wait).Options[(int)MatchAction.Clear];
            Assert.That(Clear(11), Is.GreaterThan(Clear(3)));
            Assert.That(Clear(0), Is.EqualTo(Clear(3)));
        }

        [TestCase(0, 20000, true)]
        [TestCase(1, 20000, true)]
        [TestCase(0, 15897, false)]
        [TestCase(1, 15897, false)]
        public void ReceivingPressureIsLimitedToTheBoxAndKnownOpponents(int side, int depth, bool visible)
        {
            var early = BoxReception(side, -363, 11, depth, visible);
            var now = BoxReception(side, -363, 0, depth, visible);
            Assert.That(early.Options, Is.EqualTo(now.Options));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingPressureRespectsAnticipationAndLateralSeparation(int side)
        {
            int Clear(int anticipation, int offset) =>
                BoxReception(side, -363, lateral: offset, anticipation: anticipation).Options[(int)MatchAction.Clear];
            Assert.That(Clear(16, -630), Is.GreaterThan(Clear(1, -630)));
            Assert.That(Clear(16, 5500), Is.EqualTo(Clear(1, 5500)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingPressureUsesTheSurfaceWhenForecastingTheRollingBall(int side)
        {
            int Clear(PitchSurface surface) => BoxReception(side, -363, surface: surface).Options[(int)MatchAction.Clear];
            Assert.That(Clear(PitchSurface.Poor), Is.GreaterThan(Clear(PitchSurface.Wet)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingPressureDoesNotTreatTheLastDribbleAsAFirstTouch(int side)
        {
            int Clear(int wait) => BoxReception(side, -363, wait, action: MatchAction.Dribble).Options[(int)MatchAction.Clear];
            Assert.That(Clear(11), Is.EqualTo(Clear(0)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReceivingPressureDoesNotReprojectAnOlderSighting(int side)
        {
            int Clear(int wait) => BoxReception(side, -363, wait, visible: false, previous: true).Options[(int)MatchAction.Clear];
            Assert.That(Clear(11), Is.EqualTo(Clear(0)));
        }
    }
}
