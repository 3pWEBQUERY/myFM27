using System;
using NUnit.Framework;
using static FootballLegacy.Simulation.PlayerAttribute;

namespace FootballLegacy.Simulation.Tests
{
    public sealed partial class FullMatchTests
    {
        private static int ChallengesAt(MatchPlayer defender, MatchPlayer carrier, int depth,
            int lateral, bool booked, int closing)
        {
            int d = defender.Direction;
            defender.X = d > 0 ? depth : 105000 - depth;
            carrier.X = defender.X + 800 * d;
            defender.Y = carrier.Y = 34000 + lateral;
            defender.VX = d * (closing / 2);
            carrier.VX = -d * (closing - closing / 2);
            defender.VY = carrier.VY = 0;
            defender.FacingX = d * 1000; carrier.FacingX = -d * 1000;
            defender.FacingY = carrier.FacingY = 0;
            defender.Fatigue = carrier.Fatigue = 0;
            foreach (var key in new[] { Anticipation, Tackling, Aggression })
                defender.Boost(key, 10 - defender.Skill(key));

            var rng = new SimulationRandom(55);
            int fouls = 0;
            for (int i = 0; i < 10000; i++)
                if (Duels.Challenge(defender, carrier, 50, rng, booked) >= DuelResult.Foul) fouls++;
            return fouls;
        }

        [TestCase(0, 0)]
        [TestCase(0, 1)]
        [TestCase(0, -1)]
        [TestCase(1, 0)]
        [TestCase(1, 1)]
        [TestCase(1, -1)]
        public void TheLineChangesTheRestartButDoesNotInstantlyDoubleTheFoulRisk(int side, int wing)
        {
            var game = Game(215);
            var defender = game.Players[side * 11 + 3];
            var carrier = game.Players[(1 - side) * 11 + 9];
            int Fouls(int delta) => ChallengesAt(defender, carrier, wing == 0 ? 16500 + delta : 10600,
                wing * (20160 + delta), false, 280);
            int onLine = Fouls(0);
            int beyond = Fouls(1);
            int away = Fouls(1800);
            TestContext.Progress.WriteLine($"Strafraum {side}/{wing} · Linie {onLine}, 1 mm ausserhalb {beyond}, 1,80 m ausserhalb {away}");
            Assert.That(beyond, Is.InRange(onLine, onLine + 20));
            Assert.That(away, Is.GreaterThan(beyond));
        }

        [TestCase(0, 100)]
        [TestCase(1, 100)]
        [TestCase(0, 400)]
        [TestCase(1, 400)]
        public void ABookingAlsoChangesTheChallengeInsideThePenaltyArea(int side, int closing)
        {
            var game = Game(215);
            var defender = game.Players[side * 11 + 3];
            var carrier = game.Players[(1 - side) * 11 + 9];
            int risk = ChallengesAt(defender, carrier, 11000, 0, false, closing);
            int careful = ChallengesAt(defender, carrier, 11000, 0, true, closing);
            TestContext.Progress.WriteLine($"Verwarnung {side}/{closing} · vorher {risk}, nachher {careful}");
            Assert.That(careful, Is.InRange(1, risk - 1));
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(0, true)]
        [TestCase(1, true)]
        public void FastClosingRetainsACollisionRiskDespiteCaution(int side, bool booked)
        {
            var game = Game(215);
            var defender = game.Players[side * 11 + 3];
            var carrier = game.Players[(1 - side) * 11 + 9];
            int Fouls(int depth, int closing) => ChallengesAt(defender, carrier, depth, 0, booked, closing);
            int slow = Fouls(11000, 180), fast = Fouls(11000, 620);
            int outside = Fouls(31000, 620);
            TestContext.Progress.WriteLine($"Schliessen {side}/{booked} · langsam {slow}, schnell {fast}, ausserhalb {outside}");
            Assert.That(fast, Is.GreaterThan(slow));
            Assert.That(fast, Is.LessThan(outside));
            // Bei nur noch 65 ms bis zum Zusammenprall kann selbst ein
            // vorsichtiger Spieler nicht jedes zweite Risiko vermeiden.
            Assert.That(2 * fast, Is.GreaterThan(outside));
        }
    }
}
