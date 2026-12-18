using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static (MatchEngine game, MatchPlayer passer, MatchPlayer defender) ReturnPass(
            int side, int distance, PitchSurface surface = PitchSurface.Dry)
        {
            var game = Data.Value.Create(new MatchSetup(52) { Surface = surface });
            var p = game.Players[side * 11 + 7];
            var mate = game.Players[side * 11 + 5];
            var q = game.Players[(1 - side) * 11 + 3];
            foreach (var player in game.Players) player.Active = player == p || player == mate || player == q;
            p.X = side == 0 ? 98000 : 7000;
            p.Y = side == 0 ? 10000 : 58000;
            p.FacingX = p.LookX = -1000 * p.Direction;
            p.FacingY = p.LookY = 0;
            p.ViewCos = -350;
            p.AimX = mate.X = p.X - distance * p.Direction;
            p.AimY = mate.Y = p.Y;
            p.Receiver = mate.Index;
            p.Action = MatchAction.Foot;
            game.SetScene(p.Index);
            mate.NextThink = q.NextThink = 30;
            return (game, p, q);
        }

        [TestCase(0, MatchAction.Foot)]
        [TestCase(1, MatchAction.Foot)]
        [TestCase(0, MatchAction.Lead)]
        [TestCase(1, MatchAction.Lead)]
        public void ReturnPassSeesADefenderClosingFromBeyondTheReceiver(int side, MatchAction action)
        {
            var (game, p, q) = ReturnPass(side, 10000);
            p.Action = action;
            q.X = p.AimX - 2500 * p.Direction; q.Y = p.AimY;
            q.VX = 250 * p.Direction;
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.True);
            Assert.That(game.BlockedPass(p), Is.True);
        }

        [TestCase(0, 0, true)]
        [TestCase(1, -250, true)]
        [TestCase(0, 250, false)]
        [TestCase(1, 250, false)]
        public void ReturnPassIgnoresDistantOrUnseenDefenders(int side, int speed, bool visible)
        {
            var (game, p, q) = ReturnPass(side, 10000);
            q.X = p.AimX - 2500 * p.Direction; q.Y = p.AimY;
            q.VX = speed * p.Direction;
            if (!visible) p.LookX *= -1;
            Assert.That(PitchVision.Visible(p, q.X, q.Y), Is.EqualTo(visible));
            Assert.That(game.BlockedPass(p), Is.False);
        }

        [TestCase(0, PitchSurface.Dry)]
        [TestCase(1, PitchSurface.Dry)]
        [TestCase(0, PitchSurface.Wet)]
        [TestCase(1, PitchSurface.Poor)]
        public void ReturnPassUsesBallSpeedWhenADefenderCrossesTheLane(int side, PitchSurface surface)
        {
            var (game, p, q) = ReturnPass(side, 6000, surface);
            q.X = p.X - 3000 * p.Direction;
            q.Y = p.Y + 3400 * p.Direction;
            q.VY = -200 * p.Direction;
            // Bis zur Mitte benötigt der Fusspass sieben ganze Schritte,
            // der schnellere Laufpass nur sechs.
            p.Action = MatchAction.Foot;
            Assert.That(game.BlockedPass(p), Is.True);
            p.Action = MatchAction.Lead;
            Assert.That(game.BlockedPass(p), Is.False);
        }

        [TestCase(PitchSurface.Poor, 3300, false)]
        [TestCase(PitchSurface.Dry, 3300, true)]
        [TestCase(PitchSurface.Wet, 3300, true)]
        [TestCase(PitchSurface.Poor, 3500, false)]
        [TestCase(PitchSurface.Dry, 3500, false)]
        [TestCase(PitchSurface.Wet, 3500, true)]
        public void ReturnPassChecksTheCrossingTimeOnTheActualSurface(PitchSurface surface, int gap, bool blocked)
        {
            var (game, p, q) = ReturnPass(0, 10000, surface);
            // Bei 3,5 m liegt der Gegner je nach Passschärfe fünf, sechs
            // oder sieben Laufschritte vom Eintreffen des Balls entfernt.
            q.X = p.X - 3500;
            q.Y = p.Y + gap;
            q.VY = -200;
            Assert.That(game.BlockedPass(p), Is.EqualTo(blocked));
        }

        [TestCase(0, 5100, false)]
        [TestCase(1, 5100, false)]
        [TestCase(0, 4900, true)]
        [TestCase(1, 4900, true)]
        public void KeeperLeadUsesTheSameSpeedForTheLaneAndTheDelivery(int side, int gap, bool blocked)
        {
            var game = Game(52);
            var keeper = game.Players[side * 11];
            var q = game.Players[(1 - side) * 11 + 9];
            foreach (var p in game.Players) p.Active = p == keeper || p == q;
            keeper.X = side == 0 ? 7000 : 98000;
            keeper.Y = keeper.AimY = 34000;
            keeper.AimX = keeper.X + 6000 * keeper.Direction;
            keeper.LookX = 1000 * keeper.Direction;
            keeper.LookY = 0;
            keeper.Action = MatchAction.Lead;
            game.SetScene(keeper.Index);
            q.X = keeper.X + 5600 * keeper.Direction;
            q.Y = keeper.Y + gap;
            q.VY = -200;
            // Der Torwart spielt mit 520 mm pro Schritt. Bis zur Kreuzung
            // bleiben elf volle Schritte und damit 2,2 m Gegnerbewegung.
            Assert.That(game.BlockedPass(keeper), Is.EqualTo(blocked));
        }

        private static int ReturnScore(int side, int lateralSpeed, int offset, bool control, int preparation = 0)
        {
            var (game, p, q) = ReturnPass(side, 10000);
            q.X = p.X - 3400 * p.Direction;
            q.Y = p.Y + 2900 * p.Direction;
            q.VY = lateralSpeed * p.Direction;
            game.Ball.Y += offset * p.Direction;
            if (control) game.Step();
            else new DecisionEngine(Data.Value.RoleText).Think(p, game.Players, game.Ball,
                p.Index, side, new TeamPlan(), 1, 0, new SimulationRandom(52), preparation: preparation);
            Assert.That(p.Vision.Contacts[q.Index].SeenAt, Is.EqualTo(1));
            Assert.That(p.Options[(int)MatchAction.Foot], Is.GreaterThan(-1000));
            return p.Options[(int)MatchAction.Foot];
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReturnPassSharesOnePredictionHorizonAcrossPreparationAndFlight(int side)
        {
            int Score(int ticks) => ReturnScore(side, -150, 0, false, ticks);
            // Sechs Schritte bis zur Kreuzung und acht bis zur Abgabe.
            // Eine noch längere Vorbereitung verlängert die Prognose nicht.
            Assert.That(Score(8), Is.LessThan(Score(0)));
            Assert.That(Score(8), Is.EqualTo(Score(14)));
            Assert.That(Score(22), Is.EqualTo(Score(14)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReturnPassRiskStartsAtTheObservedBall(int side)
        {
            int nearer = ReturnScore(side, 0, 900, false);
            int farther = ReturnScore(side, 0, -900, false);
            TestContext.Progress.WriteLine($"Rückpass {side} · ballnah {nearer} · ballfern {farther}");
            Assert.That(nearer, Is.LessThan(farther));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ReturnPassAccountsForTheRemainingControlTime(int side)
        {
            // Nach SetScene kann der erste Pass in Schritt vier erfolgen.
            // Beim Entscheid in Schritt eins verbleiben drei Schritte.
            int Score(int vy, bool wait) => ReturnScore(side, vy, 0, wait);
            int closed = Score(-200, true), opening = Score(200, true);
            int closingNow = Score(-200, false), openingNow = Score(200, false);
            TestContext.Progress.WriteLine($"Rückpass {side} · sofort {closingNow}/{openingNow} · nach Annahme {closed}/{opening}");
            Assert.That(Score(0, true), Is.EqualTo(Score(0, false)));
            Assert.That(closed, Is.LessThan(closingNow));
            Assert.That(opening, Is.GreaterThan(openingNow));
        }
    }
}
