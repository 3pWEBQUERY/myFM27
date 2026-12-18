using System;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Heimvorteil nach ME-63: Er entsteht aus Publikum, Anreise, Platzgewöhnung und dem Einfluss auf den Schiedsrichter.
    // Einen festen Bonus gibt es nicht. Der Einfluss auf den Schiedsrichter ist in MatchRuleTests geprüft.
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchHomeTests
    {
        private const int Slots = FormationShape.Slots;

        private static int V(P parameter) => MatchKit.Rules.V[(int)parameter];

        // Mittlere Reaktionszeit eines Mittelfeldspielers in Rechenschritten.
        private static double Reaction(int side, int crowd)
        {
            var engine = MatchKit.Full(7, crowd: crowd);
            var actor = MatchKit.Player(engine, side, 6);
            long sum = 0;
            for (int i = 0; i < 4000; i++) sum += engine.Reaction(actor, 1);
            return sum / 4000.0;
        }

        [Test]
        public void TheCrowdShortensTheReactionTimeOfTheHomeTeam()
        {
            double homeEmpty = Reaction(0, 0), homeHalf = Reaction(0, 500), homeFull = Reaction(0, 1000);
            double awayEmpty = Reaction(1, 0), awayFull = Reaction(1, 1000);
            TestContext.Progress.WriteLine($"Reaktionszeit in ms. Heimelf: leeres Stadion {homeEmpty * 50:F0}, halb voll {homeHalf * 50:F0}, voll {homeFull * 50:F0}. "
                + $"Gäste: leer {awayEmpty * 50:F0}, voll {awayFull * 50:F0}");
            Assert.That(awayEmpty, Is.EqualTo(homeEmpty), "Ohne Publikum reagieren beide Mannschaften gleich schnell.");
            Assert.That(awayFull, Is.EqualTo(awayEmpty), "Das Publikum ändert nichts an den Gästen.");
            Assert.That(homeEmpty - homeFull, Is.EqualTo(V(P.CrowdReact) / 10.0).Within(0.1), "Im vollen Stadion reagiert die Heimelf um den Datenwert schneller.");
            Assert.That(homeHalf, Is.GreaterThan(homeFull).And.LessThan(homeEmpty));
        }

        [Test]
        public void TravelCostsTheAwayTeamEnergyUpToACap()
        {
            int capacity = MatchKit.Rules.EnergyCapacity;
            int Missing(int km, int side)
            {
                var engine = MatchKit.Engine(3, travel: km);
                var energies = engine.Actors.Skip(side * Slots).Take(Slots).Select(a => a.Energy).Distinct().ToArray();
                Assert.That(energies.Length, Is.EqualTo(1), "Alle Spieler einer Mannschaft beginnen gleich frisch.");
                return capacity - energies[0];
            }
            int cap = V(P.TravelCap), cost = V(P.TravelCost);
            TestContext.Progress.WriteLine($"Fehlende Ausdauer der Gäste in Promille: 0 km {Missing(0, 1) * 1000L / capacity}, 200 km {Missing(200, 1) * 1000L / capacity}, "
                + $"{cap} km {Missing(cap, 1) * 1000L / capacity}, {cap * 3} km {Missing(cap * 3, 1) * 1000L / capacity}");
            Assert.That(Missing(0, 1), Is.EqualTo(0), "Ohne Anreise fehlt nichts.");
            Assert.That(Missing(200, 1), Is.EqualTo((int)((long)capacity * (200 * cost / 100) / 1_000_000)));
            Assert.That(Missing(400, 1), Is.EqualTo(2 * Missing(200, 1)).Within(2), "Die Kosten wachsen mit der Strecke.");
            Assert.That(Missing(cap * 3, 1), Is.EqualTo(Missing(cap, 1)), "Über der Obergrenze kostet die Anreise nicht mehr.");
            Assert.That(Missing(cap, 1), Is.GreaterThan(Missing(400, 1)));
            foreach (int km in new[] { 0, 200, cap * 3 }) Assert.That(Missing(km, 0), Is.EqualTo(0), "Die Heimelf reist nicht.");
        }

        // Mittlere Abweichung des Balls nach der Annahme in Metern je Sekunde: Ein Ball rollt auf einen stehenden Spieler zu.
        private static double Touch(int side, PitchState pitch)
        {
            long sum = 0;
            int count = 0;
            for (ulong seed = 1; seed <= 600; seed++)
            {
                var engine = MatchKit.Scene(seed, pitch: pitch);
                int dir = side == 0 ? 1 : -1;
                MatchKit.Statue(engine, side, 6, 0, 0);
                engine.SceneBall(-dir * 120, 0, 0, dir * 9000, 0, 0, side);
                engine.SceneRun(4);
                var touch = engine.Events.FirstOrDefault(e => e.Type == MatchEventType.Reception);
                if (touch.Type != MatchEventType.Reception) continue;
                sum += touch.Value;
                count++;
            }
            Assert.That(count, Is.GreaterThan(550));
            return sum / (double)count / 1000;
        }

        [Test]
        public void TheAwayTeamControlsTheBallWorseOnAnUnfamiliarPitch()
        {
            double homeDry = Touch(0, PitchState.Dry), awayDry = Touch(1, PitchState.Dry);
            double homeWet = Touch(0, PitchState.Wet), awayWet = Touch(1, PitchState.Wet);
            TestContext.Progress.WriteLine($"Mittlere Abweichung des Balls nach der Annahme in m/s. Trocken: Heimelf {homeDry:F2}, Gäste {awayDry:F2}. Nass: Heimelf {homeWet:F2}, Gäste {awayWet:F2}");
            Assert.That(awayDry, Is.GreaterThan(homeDry * 1.04), "Die Gäste kennen den Rasen weniger gut.");
            Assert.That(homeWet, Is.GreaterThan(homeDry), "Nasser Rasen erschwert die Annahme für alle.");
            Assert.That(awayWet - homeWet, Is.GreaterThan((awayDry - homeDry) * 1.4), "Auf schwierigem Platz wiegt die fehlende Gewöhnung schwerer.");
        }

        [Test]
        public void TheAwayTeamStrikesTheBallLessCleanlyOnADifficultPitch()
        {
            int Scatter(int side, PitchState pitch)
            {
                var engine = MatchKit.Scene(5, pitch: pitch);
                engine.ScenePlayer(side, 6, 0, 0);
                engine.SceneOwner(side, 6);
                var actor = MatchKit.Player(engine, side, 6);
                return engine.Scatter(actor, actor.Facing, false, false, false);
            }
            Assert.That(Scatter(1, PitchState.Dry), Is.EqualTo(Scatter(0, PitchState.Dry)), "Auf trockenem Rasen treffen beide den Ball gleich sauber.");
            foreach (var pitch in new[] { PitchState.Wet, PitchState.Poor })
            {
                Assert.That(Scatter(0, pitch), Is.GreaterThan(Scatter(0, PitchState.Dry)));
                Assert.That(Scatter(1, pitch) - Scatter(0, pitch), Is.EqualTo(V(P.AwayPitchScatter)), $"Platz {pitch}: Die Gäste streuen um den Datenwert mehr.");
            }
        }

        [Test]
        public void WithoutCrowdAndTravelOnlyThePitchSeparatesTheTeams()
        {
            // Kein fester Bonus: Ohne Publikum und Anreise beginnen beide Mannschaften mit denselben Werten.
            var engine = MatchKit.Engine(11);
            for (int slot = 0; slot < Slots; slot++)
            {
                var home = engine.Actors[slot];
                var away = engine.Actors[Slots + slot];
                Assert.That(away.Energy, Is.EqualTo(home.Energy));
                Assert.That(away.Suitability, Is.EqualTo(home.Suitability));
                foreach (PlayerAttribute attribute in Enum.GetValues(typeof(PlayerAttribute)))
                    if (home.Profile.HasAttribute(attribute)) Assert.That(away.Skill(attribute), Is.EqualTo(home.Skill(attribute)), $"{attribute}");
            }
            // Die Quellen des Heimvorteils sind Datenwerte: Auf null gestellt, verschwindet er.
            foreach (var source in new[] { P.CrowdReact, P.CrowdReferee, P.TravelCost, P.AwayPitchScatter })
                Assert.That(V(source), Is.GreaterThan(0), $"{source} wirkt.");
        }
    }
}
