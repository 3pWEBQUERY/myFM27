using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Regelkern nach ME-52 und V7: Abseits, Vorteil, Karten, Notbremse, Rückpassregel, Zeitspiel, Wechselfenster,
    // Nachspielzeit, Verlängerung und Elfmeterschiessen.
    [Parallelizable(ParallelScope.All)]
    public sealed class MatchRuleTests
    {
        private const int M = Pitch.Metre;
        private const int Dm = M / 10;
        private const int Slots = FormationShape.Slots;
        private const int Away = Slots;
        private const int Minute = 60 * Pitch.TicksPerSecond;

        private static int V(P parameter) => MatchKit.Rules.V[(int)parameter];

        // Passgeber der Heimelf mit Ball, ein stehender Empfänger, Torhüter und ein Verteidiger der Gäste. Orte in Dezimetern.
        private static MatchEngine PassScene(ulong seed, int passerX, int receiverX, int receiverY, int defenderX, int receiverSlot = 9)
        {
            var engine = MatchKit.Scene(seed);
            MatchKit.Statue(engine, 1, 0, 510, 0);
            MatchKit.Statue(engine, 1, 2, defenderX, -200);
            engine.ScenePlayer(0, 6, passerX, 0);
            MatchKit.Statue(engine, 0, receiverSlot, receiverX, receiverY);
            engine.SceneOwner(0, 6);
            MatchKit.Force(engine, MatchKit.Player(engine, 0, 6), PlanKind.Pass, receiverX * Dm, receiverY * Dm);
            return engine;
        }

        // Zählt über mehrere Startwerte Abseitspfiffe und Ballannahmen des Empfängers.
        private static (int Offside, int Received) Passes(Func<ulong, MatchEngine> scene, int receiver = 9, int count = 24)
        {
            int offside = 0, received = 0;
            for (ulong seed = 1; seed <= (ulong)count; seed++)
            {
                var engine = scene(seed);
                engine.SceneRun(5);
                if (engine.Count(MatchEventType.Offside) > 0)
                {
                    offside++;
                    var call = engine.Events.First(e => e.Type == MatchEventType.Offside);
                    Assert.That(call.Side, Is.EqualTo(0));
                    Assert.That(call.Player, Is.EqualTo(receiver));
                    Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.IndirectFreeKick), "Abseits wird mit einem indirekten Freistoss bestraft.");
                    Assert.That(engine.RestartSide, Is.EqualTo(1));
                    Assert.That(Math.Abs(engine.RestartX - call.X * 1000) + Math.Abs(engine.RestartY - call.Y * 1000), Is.LessThan(M),
                        "Der Freistoss erfolgt dort, wo der Spieler eingegriffen hat.");
                    Assert.That(engine.Teams[0].Offsides, Is.EqualTo(1));
                }
                else if (engine.Events.Any(e => e.Type == MatchEventType.Reception && e.Side == 0 && e.Player == receiver)) received++;
            }
            return (offside, received);
        }

        [Test]
        public void APlayerBeyondTheSecondLastOpponentIsOffsideWhenHePlaysTheBall()
        {
            var beyond = Passes(seed => PassScene(seed, 100, 300, 30, 250));
            var level = Passes(seed => PassScene(seed, 100, 248, 30, 250));
            var ownHalf = Passes(seed => PassScene(seed, -250, -50, 30, -150));
            var behindBall = Passes(seed => PassScene(seed, 350, 310, 30, 250));
            TestContext.Progress.WriteLine($"Abseits und Annahmen in 24 Szenen: hinter dem vorletzten Gegner {beyond.Offside}/{beyond.Received}, auf gleicher Höhe {level.Offside}/{level.Received}, "
                + $"eigene Hälfte {ownHalf.Offside}/{ownHalf.Received}, hinter dem Ball {behindBall.Offside}/{behindBall.Received}");
            Assert.That(beyond.Offside, Is.GreaterThanOrEqualTo(18), "Der Spieler im Abseits wird beim Eingreifen zurückgepfiffen.");
            Assert.That(beyond.Received, Is.EqualTo(0));
            Assert.That(level.Offside, Is.EqualTo(0), "Gleiche Höhe ist kein Abseits.");
            Assert.That(level.Received, Is.GreaterThanOrEqualTo(18));
            Assert.That(ownHalf.Offside, Is.EqualTo(0), "In der eigenen Hälfte gibt es kein Abseits.");
            Assert.That(ownHalf.Received, Is.GreaterThanOrEqualTo(18));
            Assert.That(behindBall.Offside, Is.EqualTo(0), "Hinter dem Ball gibt es kein Abseits.");
            Assert.That(behindBall.Received, Is.GreaterThanOrEqualTo(18));
        }

        [Test]
        public void APassivePlayerInAnOffsidePositionIsNotPenalised()
        {
            int received = 0;
            for (ulong seed = 1; seed <= 24; seed++)
            {
                // Der zweite Stürmer steht weit vom Passweg im Abseits und greift nicht ein.
                var engine = PassScene(seed, 100, 220, -40, 250, 10);
                var idle = MatchKit.Statue(engine, 0, 9, 320, 200);
                engine.Step();
                engine.Step();
                engine.SceneRun(5);
                Assert.That(engine.Count(MatchEventType.Offside), Is.EqualTo(0), "Passives Abseits bleibt straffrei.");
                if (engine.Events.Any(e => e.Type == MatchEventType.Reception && e.Player == 10))
                {
                    received++;
                    Assert.That(idle.Offside, Is.False, "Mit der nächsten Ballberührung ist die Abseitsstellung aufgehoben.");
                }
            }
            Assert.That(received, Is.GreaterThanOrEqualTo(18));
        }

        [Test]
        public void OffsideIsJudgedAtTheMomentOfThePass()
        {
            int behindLine = 0, whistled = 0, short25 = 0;
            for (ulong seed = 1; seed <= 24; seed++)
            {
                // Der Stürmer steht beim Abspiel vor dem Verteidiger und erläuft den Ball dahinter.
                var engine = MatchKit.Scene(seed);
                MatchKit.Statue(engine, 1, 0, 510, 0);
                MatchKit.Statue(engine, 1, 2, 250, -200);
                engine.ScenePlayer(0, 6, 100, 0);
                engine.ScenePlayer(0, 9, 240, 90);
                engine.SceneOwner(0, 6);
                MatchKit.Force(engine, MatchKit.Player(engine, 0, 6), PlanKind.Pass, 400 * Dm, 0);
                engine.SceneRun(6);
                Assert.That(engine.Count(MatchEventType.Offside), Is.EqualTo(0), "Wer beim Abspiel nicht im Abseits steht, darf hinter die Abwehr laufen.");
                var touch = engine.Events.FirstOrDefault(e => e.Type == MatchEventType.Reception && e.Player == 9);
                if (touch.Type == MatchEventType.Reception && touch.X * 1000 > 250 * Dm) behindLine++;

                // Umgekehrt: Der Stürmer steht beim Abspiel im Abseits und kommt dem Ball vor die Abwehr entgegen.
                engine = MatchKit.Scene(seed);
                MatchKit.Statue(engine, 1, 0, 510, 0);
                MatchKit.Statue(engine, 1, 2, 250, -200);
                engine.ScenePlayer(0, 6, 100, 0);
                engine.ScenePlayer(0, 9, 265, 20);
                engine.SceneOwner(0, 6);
                MatchKit.Force(engine, MatchKit.Player(engine, 0, 6), PlanKind.Pass, 200 * Dm, 20 * Dm);
                engine.SceneRun(6);
                var call = engine.Events.FirstOrDefault(e => e.Type == MatchEventType.Offside);
                if (call.Type == MatchEventType.Offside)
                {
                    whistled++;
                    if (call.X * 1000 < 250 * Dm) short25++;
                }
            }
            TestContext.Progress.WriteLine($"Pass in den Raum hinter die Abwehr: {behindLine} von 24 Annahmen hinter dem vorletzten Gegner, kein Abseitspfiff. "
                + $"Aus dem Abseits entgegengekommen: {whistled} von 24 abgepfiffen, davon {short25} vor dem vorletzten Gegner");
            Assert.That(behindLine, Is.GreaterThanOrEqualTo(8));
            Assert.That(whistled, Is.GreaterThanOrEqualTo(18), "Wer beim Abspiel im Abseits steht, bleibt es, auch wenn er zurückkommt.");
            Assert.That(short25, Is.GreaterThanOrEqualTo(6));
        }

        [Test]
        public void ThereIsNoOffsideFromAThrowIn()
        {
            int received = 0;
            for (ulong seed = 1; seed <= 16; seed++)
            {
                var engine = MatchKit.Scene(seed);
                MatchKit.Statue(engine, 1, 0, 510, 0);
                MatchKit.Statue(engine, 1, 2, 250, 0);
                engine.ScenePlayer(0, 6, 300, 320);
                engine.ScenePlayer(0, 9, 330, 240);
                engine.SceneRestart(RestartKind.ThrowIn, 0, 300, 340, 2);
                while (engine.RestartNow != RestartKind.None) engine.Step();
                Assert.That(MatchKit.Player(engine, 0, 9).Offside, Is.False);
                engine.SceneRun(4);
                Assert.That(engine.Count(MatchEventType.Offside), Is.EqualTo(0));
                var throwIn = engine.Events.Last(e => e.Type == MatchEventType.ThrowIn);
                Assert.That(throwIn.Other, Is.EqualTo(9), "Der Einwurf geht zum Mitspieler hinter der Abwehr.");
                if (engine.Events.Any(e => e.Side == 0 && e.Player == 9 && (e.Type == MatchEventType.Reception || e.Type == MatchEventType.Pass || e.Type == MatchEventType.Shot))) received++;
            }
            Assert.That(received, Is.GreaterThanOrEqualTo(12), "Der Mitspieler hinter der Abwehr spielt den Ball.");
        }

        // Ballführender der Heimelf mit einem Mitspieler am Ball, dahinter ein Gegner. Orte in Dezimetern.
        private static MatchEngine FoulScene(int x, int y, out Actor victim, out Actor fouler, int crowd = 0, bool homeFouls = false)
        {
            var engine = MatchKit.Engine(11, crowd: crowd);
            engine.SceneClear(20, false);
            int attack = homeFouls ? 1 : 0, sign = homeFouls ? -1 : 1;
            engine.ScenePlayer(attack, 6, sign * x, y);
            engine.ScenePlayer(attack, 9, sign * (x + 12), y + 5);
            victim = MatchKit.Player(engine, attack, 6);
            fouler = MatchKit.Statue(engine, 1 - attack, 6, sign * (x - 10), y);
            MatchKit.Statue(engine, 1 - attack, 0, sign * 515, 0);
            engine.SceneOwner(attack, 6);
            return engine;
        }

        [Test]
        public void AFoulInTheOwnHalfIsWhistledAtOnce()
        {
            var engine = FoulScene(-300, 50, out var victim, out var fouler);
            (int x, int y) = (victim.X, victim.Y);
            engine.Foul(fouler, victim, 100, false, false);
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.DirectFreeKick));
            Assert.That(engine.RestartSide, Is.EqualTo(0));
            Assert.That((engine.RestartX, engine.RestartY), Is.EqualTo((x, y)), "Der Freistoss erfolgt am Ort des Fouls.");
            Assert.That(engine.Teams[1].Fouls, Is.EqualTo(1));
            Assert.That(engine.Count(MatchEventType.Card), Is.EqualTo(0));
            var foul = engine.Events.Last(e => e.Type == MatchEventType.Foul);
            Assert.That((foul.Side, foul.Player, foul.Other), Is.EqualTo((1, 6, 6)));
        }

        [Test]
        public void AdvantageIsPlayedWhileTheFouledTeamKeepsTheBall()
        {
            var engine = FoulScene(150, 50, out var victim, out var fouler);
            engine.Foul(fouler, victim, 300, false, false);
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.None), "Das Spiel läuft weiter.");
            int waited = 0;
            while (engine.Count(MatchEventType.Advantage) == 0 && waited < V(P.AdvantageTicks) + 5 && engine.Phase == MatchPhase.Play) { engine.Step(); waited++; }
            Assert.That(engine.Count(MatchEventType.Advantage, 0), Is.EqualTo(1), "Nach drei Sekunden in Ballbesitz gilt der Vorteil als gespielt.");
            Assert.That(waited, Is.InRange(V(P.AdvantageTicks) - 2, V(P.AdvantageTicks) + 2));
            Assert.That(engine.Count(MatchEventType.FreeKick), Is.EqualTo(0));
            Assert.That(engine.Count(MatchEventType.Card), Is.EqualTo(0), "Die Karte wartet bis zur nächsten Unterbrechung.");
            Assert.That(fouler.Yellow, Is.EqualTo(0));

            // Nächste Unterbrechung: Der Ball geht ins Seitenaus, die Verwarnung wird nachgeholt.
            engine.SceneBall(100, 335, 0, 0, 9000, 0, 0);
            for (int t = 0; t < 10 && engine.RestartNow == RestartKind.None; t++) engine.Step();
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.ThrowIn));
            var card = engine.Events.Last(e => e.Type == MatchEventType.Card);
            Assert.That((card.Side, card.Player, (CardKind)card.Detail), Is.EqualTo((1, 6, CardKind.Yellow)));
            Assert.That(fouler.Yellow, Is.EqualTo(1));
            Assert.That(engine.Teams[1].Yellows, Is.EqualTo(1));
        }

        [Test]
        public void AdvantageIsCalledBackWhenTheBallIsLost()
        {
            var engine = FoulScene(150, 50, out var victim, out var fouler);
            (int x, int y) = (victim.X, victim.Y);
            engine.Foul(fouler, victim, 300, false, false);
            for (int t = 0; t < 8; t++) engine.Step();
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.None));
            engine.SceneOwner(1, 6);
            engine.Step();
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.DirectFreeKick), "Ohne Vorteil wird das Foul nachträglich gepfiffen.");
            Assert.That(engine.RestartSide, Is.EqualTo(0));
            Assert.That((engine.RestartX, engine.RestartY), Is.EqualTo((x, y)), "Der Freistoss erfolgt am Ort des Fouls.");
            Assert.That(engine.Count(MatchEventType.Advantage), Is.EqualTo(0));
            Assert.That(fouler.Yellow, Is.EqualTo(1), "Die Verwarnung erfolgt mit dem Pfiff.");
        }

        [Test]
        public void AFoulInThePenaltyAreaGivesAPenalty()
        {
            var engine = FoulScene(440, 40, out var victim, out var fouler);
            engine.Foul(fouler, victim, 100, false, false);
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.Penalty));
            Assert.That(engine.RestartSide, Is.EqualTo(0));
            Assert.That((engine.RestartX, engine.RestartY), Is.EqualTo((Pitch.HalfLength - Pitch.SpotDistance, 0)));
            Assert.That(engine.Teams[0].Penalties, Is.EqualTo(1));
            var foul = engine.Events.Last(e => e.Type == MatchEventType.Foul);
            Assert.That(foul.Outcome, Is.EqualTo(EventOutcome.Whistled));
            Assert.That(foul.Detail & 4, Is.EqualTo(4));
        }

        private static CardKind? CardFor(int severity, bool tactical = false, bool lastMan = false, int x = -300, int crowd = 0, bool homeFouls = false)
        {
            var engine = FoulScene(x, 50, out var victim, out var fouler, crowd, homeFouls);
            engine.Foul(fouler, victim, severity, tactical, lastMan);
            var card = engine.Events.LastOrDefault(e => e.Type == MatchEventType.Card);
            return card.Type == MatchEventType.Card ? (CardKind)card.Detail : (CardKind?)null;
        }

        [Test]
        public void TheSeverityOfAFoulDecidesTheCard()
        {
            int yellowAt = V(P.YellowAt), redAt = V(P.RedAt);
            Assert.That(CardFor(yellowAt - 1), Is.Null, "Ein gewöhnliches Foul bleibt ohne Karte.");
            Assert.That(CardFor(yellowAt + 1), Is.EqualTo(CardKind.Yellow), "Ein hartes Foul wird verwarnt.");
            Assert.That(CardFor(redAt), Is.EqualTo(CardKind.Yellow));
            Assert.That(CardFor(redAt + 1), Is.EqualTo(CardKind.Red), "Ein grobes Foul führt zum Platzverweis.");
            Assert.That(CardFor(0, tactical: true), Is.EqualTo(CardKind.Yellow), "Ein taktisches Foul wird verwarnt.");
        }

        [Test]
        public void DenyingAClearChanceIsRedOutsideAndYellowWithPenaltyInsideTheArea()
        {
            Assert.That(CardFor(0, lastMan: true, x: 300), Is.EqualTo(CardKind.Red), "Notbremse vor dem Strafraum: Rot.");
            Assert.That(CardFor(0, lastMan: false, x: 300), Is.Null);
            var engine = FoulScene(440, 40, out var victim, out var fouler);
            engine.Foul(fouler, victim, 0, false, true);
            Assert.That(engine.RestartNow, Is.EqualTo(RestartKind.Penalty));
            Assert.That(fouler.Yellow, Is.EqualTo(1), "Notbremse im Strafraum beim Versuch, den Ball zu spielen: Strafstoss und Gelb.");
            Assert.That(engine.Actors[fouler.Index], Is.SameAs(fouler));
        }

        [Test]
        public void TheLastManIsTheDefenderWithNoCoverBetweenTheAttackerAndTheGoal()
        {
            bool Last(int ownerX, int coverX, int coverY)
            {
                var engine = MatchKit.Scene(3);
                engine.ScenePlayer(0, 9, ownerX, 0);
                var foe = MatchKit.Statue(engine, 1, 2, ownerX - 10, 0);
                MatchKit.Statue(engine, 1, 0, 515, 0);
                if (coverX != 0) MatchKit.Statue(engine, 1, 3, coverX, coverY);
                engine.SceneOwner(0, 9);
                return engine.LastMan(foe, MatchKit.Player(engine, 0, 9));
            }
            Assert.That(Last(300, 0, 0), Is.True, "Kein Verteidiger mehr zwischen Angreifer und Tor.");
            Assert.That(Last(300, 400, 50), Is.False, "Ein Verteidiger sichert ab.");
            Assert.That(Last(300, 400, 300), Is.True, "Ein Verteidiger weit aussen sichert nicht ab.");
            Assert.That(Last(300, 250, 20), Is.True, "Ein Verteidiger hinter dem Angreifer sichert nicht ab.");
            Assert.That(Last(100, 0, 0), Is.False, "Über 30 m vor dem Tor ist es keine klare Torchance.");
        }

        [Test]
        public void TheSecondYellowCardSendsThePlayerOff()
        {
            var engine = FoulScene(-300, 50, out var victim, out var fouler);
            engine.Foul(fouler, victim, 300, false, false);
            Assert.That(fouler.Yellow, Is.EqualTo(1));
            Assert.That(engine.Actors[fouler.Index], Is.SameAs(fouler));
            engine.Foul(fouler, victim, 300, false, false);
            var cards = engine.Events.Where(e => e.Type == MatchEventType.Card).Select(e => (CardKind)e.Detail).ToArray();
            Assert.That(cards, Is.EqualTo(new[] { CardKind.Yellow, CardKind.SecondYellow }));
            Assert.That(engine.Actors[fouler.Index], Is.Null, "Der Spieler verlässt das Feld.");
            Assert.That((engine.Teams[1].Yellows, engine.Teams[1].Reds), Is.EqualTo((2, 1)));
            Assert.That(engine.Teams[1].Lines[fouler.SquadIndex].SentOff, Is.True);
            Assert.That(engine.Teams[1].Lines[fouler.SquadIndex].Yellows, Is.EqualTo(2));
        }

        [Test]
        public void ATeamPlaysOnWithTenAfterARedCardAndAnOutfieldPlayerReplacesTheKeeper()
        {
            var engine = MatchKit.Full(9);
            var keeper = engine.Actors[Away];
            var victim = MatchKit.Player(engine, 0, 9);
            engine.Foul(keeper, victim, V(P.RedAt) + 50, false, false);
            Assert.That(engine.Teams[1].Reds, Is.EqualTo(1));
            var stand = engine.Actors[Away];
            Assert.That(stand, Is.Not.Null.And.Not.SameAs(keeper), "Ein Feldspieler geht ins Tor.");
            Assert.That(stand.Keeper, Is.True);
            Assert.That(stand.Profile.PrimaryPosition, Is.Not.EqualTo(Position.Goalkeeper));
            Assert.That(engine.Actors.Skip(Away).Count(a => a != null), Is.EqualTo(10));
            engine.Run();
            Assert.That(engine.Finished, Is.True);
            Assert.That(engine.Actors.Skip(Away).Count(a => a != null), Is.EqualTo(10), "Die Mannschaft beendet die Partie zu zehnt.");
            Assert.That(engine.Teams[1].Lines[0].SentOff, Is.True);
            int after = engine.Events.ToList().FindIndex(e => e.Type == MatchEventType.Card);
            Assert.That(engine.Events.Skip(after + 1).Any(e => e.Side == 1 && e.Player == 0 && e.Type != MatchEventType.Substitution), Is.False,
                "Der des Feldes verwiesene Spieler greift nicht mehr ein.");
        }

        [Test]
        public void TheCrowdMovesTheRefereeTowardsTheHomeTeam()
        {
            int level = V(P.YellowAt), shift = V(P.CrowdReferee);
            Assert.That(shift, Is.GreaterThan(0));
            // Ohne Publikum gilt für beide Mannschaften dieselbe Schwelle.
            Assert.That(CardFor(level + 1), Is.EqualTo(CardKind.Yellow));
            Assert.That(CardFor(level + 1, homeFouls: true), Is.EqualTo(CardKind.Yellow));
            Assert.That(CardFor(level - 1), Is.Null);
            Assert.That(CardFor(level - 1, homeFouls: true), Is.Null);
            // Im vollen Stadion fällt die Karte bei den Gästen früher und bei der Heimelf später.
            Assert.That(CardFor(level - shift + 1, crowd: 1000), Is.EqualTo(CardKind.Yellow));
            Assert.That(CardFor(level - shift + 1, crowd: 1000, homeFouls: true), Is.Null);
            Assert.That(CardFor(level + shift, crowd: 1000, homeFouls: true), Is.Null);
            Assert.That(CardFor(level + shift + 1, crowd: 1000, homeFouls: true), Is.EqualTo(CardKind.Yellow));
            // Ein halb volles Stadion wirkt halb so stark.
            Assert.That(CardFor(level - shift / 2 + 1, crowd: 500), Is.EqualTo(CardKind.Yellow));
            Assert.That(CardFor(level - shift / 2 - 1, crowd: 500), Is.Null);
        }

        // Torhüter der Heimelf im Strafraum. Liefert, ob er den Ball in die Hände nimmt und ob er ihn mit dem Fuss spielt.
        private static (bool Hands, bool Feet) KeeperTakes(ulong seed, int mode)
        {
            var engine = MatchKit.Scene(seed);
            engine.ScenePlayer(0, 0, -490, mode == 2 ? 120 : 0);
            if (mode == 0)
            {
                // Absichtlicher Pass eines Mitspielers mit dem Fuss.
                MatchKit.Statue(engine, 1, 9, -100, 0);
                engine.ScenePlayer(0, 2, -380, 60);
                engine.SceneOwner(0, 2);
                MatchKit.Force(engine, MatchKit.Player(engine, 0, 2), PlanKind.Pass, -490 * Dm, 0);
                MatchKit.Player(engine, 0, 2).PlanReceiver = 0;
            }
            else if (mode == 1)
            {
                // Pass eines Gegners in den Strafraum.
                MatchKit.Statue(engine, 0, 2, -100, 0);
                engine.ScenePlayer(1, 9, -300, 60);
                engine.SceneOwner(1, 9);
                MatchKit.Force(engine, MatchKit.Player(engine, 1, 9), PlanKind.Pass, -460 * Dm, 80 * Dm);
            }
            else if (mode == 2)
            {
                // Einwurf eines Mitspielers.
                MatchKit.Statue(engine, 1, 9, -100, 0);
                engine.ScenePlayer(0, 2, -440, 335);
                engine.SceneOwner(0, 2);
                MatchKit.Force(engine, MatchKit.Player(engine, 0, 2), PlanKind.Pass, -490 * Dm, 120 * Dm, PassKind.Throw);
                MatchKit.Player(engine, 0, 2).PlanReceiver = 0;
            }
            else
            {
                // Kopfball eines Mitspielers: Der Torhüter darf ihn aufnehmen.
                MatchKit.Statue(engine, 1, 9, -100, 0);
                engine.ScenePlayer(0, 2, -380, 60);
                engine.SceneBall(-375, 60, 18, 0, 0, 0, 0);
                MatchKit.Force(engine, MatchKit.Player(engine, 0, 2), PlanKind.Pass, -490 * Dm, 0);
                MatchKit.Player(engine, 0, 2).PlanReceiver = 0;
            }
            bool hands = false;
            int from = engine.Events.Count;
            for (int t = 0; t < 120 && engine.Phase == MatchPhase.Play; t++)
            {
                engine.Step();
                if (engine.Holder == 0) hands = true;
            }
            bool feet = false;
            for (int i = from; i < engine.Events.Count; i++)
            {
                var e = engine.Events[i];
                if (e.Side == 0 && e.Player == 0 && Pitch.InArea(e.X * 1000, e.Y * 1000, -1)
                    && (e.Type == MatchEventType.Reception || e.Type == MatchEventType.Pass || e.Type == MatchEventType.Clearance)) feet = true;
            }
            return (hands, feet);
        }

        [Test]
        public void TheKeeperMayNotHandleABackPassOrAThrowInFromATeammate()
        {
            var counts = new int[4, 2];
            for (int mode = 0; mode < 4; mode++)
                for (ulong seed = 1; seed <= 20; seed++)
                {
                    var (hands, feet) = KeeperTakes(seed, mode);
                    if (hands) counts[mode, 0]++;
                    if (feet) counts[mode, 1]++;
                }
            TestContext.Progress.WriteLine($"Torhüter in 20 Szenen, mit der Hand / mit dem Fuss: Rückpass {counts[0, 0]}/{counts[0, 1]}, Pass des Gegners {counts[1, 0]}/{counts[1, 1]}, "
                + $"Einwurf des Mitspielers {counts[2, 0]}/{counts[2, 1]}, Kopfball des Mitspielers {counts[3, 0]}/{counts[3, 1]}");
            Assert.That(counts[0, 0], Is.EqualTo(0), "Den Rückpass darf der Torhüter nicht aufnehmen.");
            Assert.That(counts[0, 1], Is.GreaterThanOrEqualTo(16), "Er spielt ihn mit dem Fuss.");
            Assert.That(counts[1, 0], Is.GreaterThanOrEqualTo(16), "Den Pass des Gegners nimmt er auf.");
            Assert.That(counts[2, 0], Is.EqualTo(0), "Den Einwurf eines Mitspielers darf der Torhüter nicht aufnehmen.");
            Assert.That(counts[2, 1], Is.GreaterThanOrEqualTo(12), "Er spielt ihn mit dem Fuss.");
            Assert.That(counts[3, 0], Is.GreaterThanOrEqualTo(12), "Den Kopfball eines Mitspielers darf er aufnehmen.");
        }

        // Regel 12: Die Sperre nach dem Rückpass gilt, bis ein anderer Spieler den Ball berührt. Spielt der Torhüter den
        // Rückpass selbst kurz weiter, darf er ihn danach nicht mit der Hand aufnehmen.
        [Test]
        public void TheKeepersOwnKickDoesNotLiftTheBackPassRule()
        {
            int kicks = 0, hands = 0, feet = 0;
            for (ulong seed = 1; seed <= 20; seed++)
            {
                var engine = MatchKit.Scene(seed);
                engine.ScenePlayer(0, 0, -490, 0);
                MatchKit.Statue(engine, 1, 9, -100, 0);
                var back = MatchKit.Statue(engine, 0, 2, -380, 60);
                var keeper = MatchKit.Player(engine, 0, 0);
                engine.SceneOwner(0, 2);
                MatchKit.Force(engine, back, PlanKind.Pass, -490 * Dm, 0);
                back.PlanReceiver = 0;
                bool kicked = false;
                int from = -1;
                for (int t = 0; t < 300 && engine.Phase == MatchPhase.Play; t++)
                {
                    // Sobald der Torhüter den Rückpass am Fuss hat, spielt er ihn drei Meter weit ins Leere und entscheidet danach wieder frei.
                    if (!kicked && engine.Owner == 0)
                    {
                        kicked = true;
                        MatchKit.Force(engine, keeper, PlanKind.Pass, keeper.X + 3 * Pitch.Metre, keeper.Y);
                    }
                    engine.Step();
                    if (kicked && from < 0 && engine.Owner != 0)
                    {
                        (from, keeper.NextDecision) = (engine.Events.Count, engine.Tick);
                        kicks++;
                    }
                    if (from >= 0 && engine.LastTouch != 0) break;
                    if (from >= 0 && engine.Holder == 0) { hands++; break; }
                    if (from >= 0 && engine.Owner == 0) { feet++; break; }
                }
            }
            TestContext.Progress.WriteLine($"Torhüter spielt den Rückpass in {kicks} von 20 Szenen kurz weiter: danach mit der Hand {hands}, mit dem Fuss {feet}");
            Assert.That(kicks, Is.GreaterThanOrEqualTo(16), "Der Torhüter spielt den Rückpass mit dem Fuss weiter.");
            Assert.That(hands + feet, Is.GreaterThanOrEqualTo(1), "Der Torhüter holt sich den eigenen kurzen Ball wieder.");
            Assert.That(hands, Is.EqualTo(0), "Auch nach der eigenen Berührung bleibt der Rückpass für die Hand gesperrt.");
        }

        [Test]
        public void ABackPassToTheKeeperStaysOnTheGround()
        {
            // Ein bedrängter Verteidiger hat nur den Torhüter als Anspielstation: 18 m und 33 m hinter sich.
            var back = new int[2];
            int lofted = 0;
            for (int far = 0; far < 2; far++)
                for (ulong seed = 1; seed <= 120; seed++)
                {
                    var engine = MatchKit.Scene(seed);
                    engine.ScenePlayer(0, 0, far == 1 ? -480 : -330, 0);
                    engine.ScenePlayer(0, 2, -150, 0);
                    MatchKit.Statue(engine, 1, 9, -132, 0);
                    engine.SceneOwner(0, 2);
                    engine.SceneRun(3);
                    foreach (var pass in engine.Events.Where(e => e.Type == MatchEventType.Pass && e.Side == 0 && e.Player == 2 && e.Other == 0))
                    {
                        back[far]++;
                        if ((PassKind)(pass.Detail & 7) == PassKind.High) lofted++;
                    }
                }
            TestContext.Progress.WriteLine($"Rückpässe zum Torhüter in je 120 Szenen: {back[0]} über 18 m, {back[1]} über 33 m, davon hoch {lofted}");
            Assert.That(back[0], Is.GreaterThan(10), "Der bedrängte Verteidiger spielt zum Torhüter zurück.");
            Assert.That(lofted, Is.EqualTo(0), "Den Ball, den der Torhüter nicht aufnehmen darf, spielt niemand hoch auf das eigene Tor.");
        }

        [Test]
        public void ADefenderInFrontOfHisGoalDoesNotClearBehindHisOwnGoalLine()
        {
            // Ein bedrängter Verteidiger mit dem Rücken zum Spiel klärt einen hohen Ball. Orte in Dezimetern.
            (int OwnGoals, int Corners) Clear(int y)
            {
                int own = 0, corners = 0;
                for (ulong seed = 1; seed <= 200; seed++)
                {
                    var engine = MatchKit.Scene(seed);
                    engine.ScenePlayer(0, 0, -515, 0);
                    engine.ScenePlayer(0, 3, -380, y);
                    var defender = MatchKit.Player(engine, 0, 3);
                    defender.Place(defender.X, defender.Y, 32768);
                    MatchKit.Statue(engine, 1, 9, -365, y + 10);
                    engine.SceneBall(-378, y, 22, 0, 0, 0, 1);
                    engine.SceneRun(5);
                    if (engine.AwayGoals > 0) own++;
                    else if (engine.RestartNow == RestartKind.Corner) corners++;
                }
                return (own, corners);
            }
            var centre = Clear(10);
            var wide = Clear(160);
            TestContext.Progress.WriteLine($"Klärung eines hohen Balls 14 m vor dem eigenen Tor in 200 Szenen: zentral {centre.OwnGoals} Eigentore und {centre.Corners} Ecken, "
                + $"seitlich {wide.OwnGoals} Eigentore und {wide.Corners} Ecken");
            Assert.That(centre.OwnGoals, Is.EqualTo(0));
            Assert.That(centre.Corners, Is.LessThan(20), "Vor dem eigenen Tor wird nicht über die Torlinie geklärt.");
            Assert.That(wide.OwnGoals, Is.EqualTo(0));
            Assert.That(wide.Corners, Is.GreaterThan(40), "Seitlich des Tors nimmt der bedrängte Verteidiger die Ecke in Kauf.");
        }

        [Test]
        public void TimeWastingDelaysTheOwnRestartsAndAddsStoppageTime()
        {
            (int Ticks, int Lost) Delay(RestartKind kind, int taker, bool wasting)
            {
                var orders = default(TeamInstructions).With(Instruction.TimeWasting, wasting ? 1 : 0);
                var engine = MatchKit.Full(4, MatchKit.Reference(1, instructions: orders));
                int before = engine.LostTicks, start = engine.Tick;
                if (kind == RestartKind.KickOff) engine.SceneRestart(kind, taker, 0, 0, 10);
                else engine.SceneRestart(kind, taker, taker == 0 ? -100 : 100, 340, 10);
                int lost = engine.LostTicks - before;
                while (engine.RestartNow != RestartKind.None) engine.Step();
                return (engine.Tick - start, lost);
            }
            var normal = Delay(RestartKind.ThrowIn, 0, false);
            var slow = Delay(RestartKind.ThrowIn, 0, true);
            var foe = Delay(RestartKind.ThrowIn, 1, true);
            var kickOff = Delay(RestartKind.KickOff, 0, true);
            TestContext.Progress.WriteLine($"Einwurf nach 10 s Unterbruch: ohne Zeitspiel {normal.Ticks / 20.0:F1} s, mit Zeitspiel {slow.Ticks / 20.0:F1} s "
                + $"(davon {slow.Lost / 20.0:F1} s Nachspielzeit), Einwurf des Gegners {foe.Ticks / 20.0:F1} s");
            Assert.That(normal.Lost, Is.EqualTo(0));
            Assert.That(slow.Lost, Is.EqualTo(200 * V(P.TimeWastingDelay) / 1000), "Die Verzögerung wird nachgespielt.");
            Assert.That(slow.Ticks - normal.Ticks, Is.InRange(slow.Lost - 20, slow.Lost + 20), "Die eigene Spielfortsetzung dauert länger.");
            Assert.That(foe.Lost, Is.EqualTo(0), "Die Spielfortsetzung des Gegners bleibt unberührt.");
            Assert.That(kickOff.Lost, Is.EqualTo(0), "Der Anstoss wird nicht verzögert.");
        }

        [Test]
        public void StoppageTimeEqualsTheTimeLostInThatHalf()
        {
            var teams = MatchKit.TopLeagueTeams();
            var added = new List<int>();
            for (int game = 0; game < 3; game++)
            {
                var engine = new MatchEngine(MatchKit.Rules, new MatchInput(900 + (ulong)game, MatchKit.Side(teams[2 * game]), MatchKit.Side(teams[2 * game + 1]), crowdPermille: 700, travelKm: 150));
                int goals = 0;
                bool announced = false;
                while (true)
                {
                    int period = engine.Period, start = engine.PeriodStart, count = engine.Events.Count;
                    bool more = engine.Step();
                    for (int i = count; i < engine.Events.Count; i++)
                        if (engine.Events[i].Type == MatchEventType.Goal) goals++;
                    if (!announced && engine.Period == period && engine.Added >= 0)
                    {
                        announced = true;
                        Assert.That(engine.Added, Is.EqualTo((engine.LostTicks + Minute / 2) / Minute * Minute), "Die Nachspielzeit ist die verlorene Zeit, auf Minuten gerundet.");
                        Assert.That(engine.LostTicks, Is.GreaterThanOrEqualTo(goals * V(P.GoalDelay) * Pitch.TicksPerSecond), "Jedes Tor kostet Spielzeit.");
                    }
                    if (engine.Period != period || !more)
                    {
                        var end = engine.Events.Last(e => e.Type == MatchEventType.PeriodEnd);
                        Assert.That(end.Detail, Is.EqualTo(period));
                        Assert.That(announced || end.Value == 0, Is.True);
                        int length = end.Tick - start;
                        Assert.That(length, Is.GreaterThanOrEqualTo(engine.PeriodTicks + end.Value), "Die Halbzeit dauert 45 Minuten und die Nachspielzeit.");
                        Assert.That(length, Is.LessThanOrEqualTo(engine.PeriodTicks + end.Value + V(P.WhistleWait) + 1), "Ein laufender Angriff wird höchstens zehn Sekunden abgewartet.");
                        added.Add(end.Value / Minute);
                        (announced, goals) = (false, 0);
                    }
                    if (!more) break;
                }
            }
            TestContext.Progress.WriteLine($"Nachspielzeit in Minuten, drei Partien je erste und zweite Halbzeit: {string.Join(", ", added)}");
            Assert.That(added.Sum(), Is.GreaterThan(6));
        }

        private static readonly (int Off, int On)[] Changes = { (9, 17), (5, 14), (6, 15), (8, 16), (2, 12), (3, 13) };

        // Spielt eine Partie und erteilt die Wechsel der Heimelf zu den genannten Zeiten. minute 45 bedeutet die Pause.
        private static MatchEngine WithChanges(ulong seed, bool needsWinner, params (int Minute, int Change)[] plan)
        {
            var engine = MatchKit.Engine(seed, needsWinner: needsWinner);
            do
            {
                foreach (var (minute, change) in plan)
                {
                    bool now = minute == 45 ? engine.Period == 2 && engine.Tick == engine.PeriodStart + 1
                        : minute > 90 ? engine.Period == 3 && engine.Tick == engine.PeriodStart + (minute - 90) * Minute
                        : engine.Period == (minute < 45 ? 1 : 2) && engine.Tick == engine.PeriodStart + (minute < 45 ? minute : minute - 45) * Minute;
                    if (now) engine.Issue(MatchCommandType.Substitute, 0, Changes[change].Off, Changes[change].On);
                }
            }
            while (engine.Step());
            return engine;
        }

        private static int[] Entered(MatchEngine engine) =>
            engine.Events.Where(e => e.Type == MatchEventType.Substitution && e.Side == 0).Select(e => (int)e.Player).ToArray();

        [Test]
        public void ThreeWindowsAreAllATeamGets()
        {
            var engine = WithChanges(21, false, (10, 0), (20, 1), (30, 2), (60, 3));
            Assert.That(Entered(engine), Is.EqualTo(new[] { 17, 14, 15 }), "Der vierte Wechselhalt wird nicht mehr gewährt.");
            Assert.That((engine.Teams[0].Subs, engine.Teams[0].Windows), Is.EqualTo((3, 3)));
        }

        [Test]
        public void FiveSubstitutionsAreAllATeamGets()
        {
            var engine = WithChanges(22, false, (10, 0), (10, 1), (55, 2), (55, 3), (70, 4), (70, 5));
            Assert.That(Entered(engine), Is.EqualTo(new[] { 17, 14, 15, 16, 12 }), "Der sechste Wechsel wird nicht mehr ausgeführt.");
            Assert.That((engine.Teams[0].Subs, engine.Teams[0].Windows), Is.EqualTo((5, 3)));
            foreach (var change in engine.Events.Where(e => e.Type == MatchEventType.Substitution))
            {
                Assert.That(engine.Teams[0].Lines[change.Other].Played, Is.True, "Der ausgewechselte Spieler behält seine Zählwerte.");
                Assert.That(engine.Teams[0].Lines[change.Other].Started, Is.True);
                Assert.That(engine.Teams[0].Lines[change.Player].Played, Is.True);
                Assert.That(engine.Teams[0].Lines[change.Player].Started, Is.False);
                Assert.That(engine.Teams[0].Lines[change.Other].Ticks + engine.Teams[0].Lines[change.Player].Ticks, Is.GreaterThan(88 * Minute));
            }
        }

        [Test]
        public void ASubstitutionWaitsForTheNextStoppage()
        {
            var engine = MatchKit.Engine(23);
            int ordered = -1, done = -1;
            bool stopped = false;
            do
            {
                if (engine.Tick == 15 * Minute && engine.Phase == MatchPhase.Play)
                {
                    engine.Issue(MatchCommandType.Substitute, 0, 9, 17);
                    ordered = engine.Tick;
                }
                int count = engine.Events.Count;
                bool more = engine.Step();
                if (done < 0 && engine.Events.Skip(count).Any(e => e.Type == MatchEventType.Substitution))
                {
                    done = engine.Tick;
                    stopped = engine.RestartNow != RestartKind.None;
                }
                if (!more) break;
            }
            while (true);
            Assert.That(ordered, Is.GreaterThan(0), "Der Wechsel wurde im laufenden Spiel bestellt.");
            Assert.That(done, Is.GreaterThan(ordered));
            Assert.That(stopped, Is.True, "Gewechselt wird bei einer Unterbrechung.");
            Assert.That(engine.Issued.Count, Is.EqualTo(1), "Der Eingriff steht in der Aufzeichnung.");
        }

        [Test]
        public void HalfTimeIsNotASubstitutionWindow()
        {
            var engine = WithChanges(24, false, (10, 0), (20, 1), (30, 2), (45, 3), (45, 4));
            Assert.That(Entered(engine), Is.EqualTo(new[] { 17, 14, 15, 16, 12 }), "Wechsel in der Pause brauchen kein Fenster.");
            Assert.That((engine.Teams[0].Subs, engine.Teams[0].Windows), Is.EqualTo((5, 3)));
            var breaks = engine.Events.Where(e => e.Type == MatchEventType.Substitution && (e.Player == 16 || e.Player == 12)).ToArray();
            Assert.That(breaks.Length, Is.EqualTo(2));
            int second = engine.Events.First(e => e.Type == MatchEventType.PeriodStart && e.Detail == 2).Tick;
            int kickOff = engine.Events.First(e => e.Type == MatchEventType.KickOff && e.Tick >= second).Tick;
            foreach (var change in breaks) Assert.That(change.Tick, Is.InRange(second, kickOff), "Die Wechsel erfolgen vor dem Anstoss zur zweiten Halbzeit.");
        }

        [Test]
        public void ExtraTimeBringsOneMoreSubstitutionAndOneMoreWindow()
        {
            MatchEngine? found = null;
            for (ulong seed = 30; seed < 70 && found == null; seed++)
            {
                var engine = WithChanges(seed, true, (10, 0), (20, 1), (20, 2), (30, 3), (30, 4), (95, 5));
                if (engine.Events.Any(e => e.Type == MatchEventType.PeriodStart && e.Detail == 3)) found = engine;
                else Assert.That((engine.Teams[0].Subs, engine.Teams[0].Windows), Is.EqualTo((5, 3)));
            }
            Assert.That(found, Is.Not.Null, "Keine Partie ging in die Verlängerung.");
            Assert.That(Entered(found!), Is.EqualTo(new[] { 17, 14, 15, 16, 12, 13 }));
            Assert.That((found!.Teams[0].Subs, found.Teams[0].Windows), Is.EqualTo((6, 4)));
            int third = found.Events.First(e => e.Type == MatchEventType.PeriodStart && e.Detail == 3).Tick;
            Assert.That(found.Events.Last(e => e.Type == MatchEventType.Substitution).Tick, Is.GreaterThan(third));
        }

        [Test]
        public void InvalidSubstitutionsAreIgnored()
        {
            var engine = MatchKit.Engine(25);
            do
            {
                if (engine.Tick == 10 * Minute)
                {
                    engine.Issue(MatchCommandType.Substitute, 0, 15, 16);   // Der Spieler steht nicht auf dem Feld.
                    engine.Issue(MatchCommandType.Substitute, 0, 9, 3);     // Der Ersatz steht bereits auf dem Feld.
                    engine.Issue(MatchCommandType.Substitute, 0, 99, 17);
                    engine.Issue(MatchCommandType.Substitute, 0, 9, 99);
                    engine.Issue(MatchCommandType.Substitute, 0, -1, -1);
                }
                if (engine.Tick == 20 * Minute) engine.Issue(MatchCommandType.Substitute, 0, 9, 17);
                if (engine.Tick == 40 * Minute) engine.Issue(MatchCommandType.Substitute, 0, 17, 9);   // Wer ausgewechselt ist, kehrt nicht zurück.
                if (engine.Tick == 50 * Minute) engine.Issue(MatchCommandType.Substitute, 0, 0, 11);   // Torhüterwechsel
            }
            while (engine.Step());
            Assert.That(Entered(engine), Is.EqualTo(new[] { 17, 11 }));
            Assert.That(engine.Actors[0].SquadIndex, Is.EqualTo(11));
            Assert.That(engine.Actors[0].Keeper, Is.True);
            Assert.That(engine.Issued.Count, Is.EqualTo(8), "Auch wirkungslose Eingriffe stehen in der Aufzeichnung.");
        }

        [Test]
        public void ALevelCupTieGoesToExtraTimeAndPenalties()
        {
            var games = MatchKit.Cup;
            int extra = 0, shootouts = 0;
            foreach (var game in games)
            {
                var starts = game.Events.Where(e => e.Type == MatchEventType.PeriodStart).ToArray();
                var ends = game.Events.Where(e => e.Type == MatchEventType.PeriodEnd).ToArray();
                bool level90 = game.RegularGoalsHome == game.RegularGoalsAway;
                Assert.That(starts.Length > 2, Is.EqualTo(level90), "Verlängerung gibt es genau dann, wenn es nach 90 Minuten unentschieden steht.");
                if (!level90)
                {
                    Assert.That(game.HomeGoals, Is.Not.EqualTo(game.AwayGoals));
                    continue;
                }
                extra++;
                Assert.That(starts.Take(4).Select(e => (int)e.Detail), Is.EqualTo(new[] { 1, 2, 3, 4 }));
                Assert.That(starts[3].Side, Is.EqualTo(1 - starts[2].Side), "Zur zweiten Hälfte der Verlängerung stösst die andere Mannschaft an.");
                for (int period = 3; period <= 4; period++)
                {
                    int length = ends[period - 1].Tick - starts[period - 1].Tick;
                    Assert.That(length, Is.InRange(15 * Minute, 15 * Minute + ends[period - 1].Value + V(P.WhistleWait) + 1), "Jede Hälfte der Verlängerung dauert 15 Minuten.");
                }
                bool level120 = game.HomeGoals == game.AwayGoals;
                Assert.That(starts.Length == 5, Is.EqualTo(level120), "Elfmeterschiessen gibt es genau dann, wenn es nach 120 Minuten unentschieden steht.");
                if (level120)
                {
                    shootouts++;
                    Assert.That(game.ShootoutHome, Is.Not.EqualTo(game.ShootoutAway), "Das Elfmeterschiessen bringt einen Sieger.");
                    Assert.That(game.Count(MatchEventType.ShootoutKick), Is.GreaterThanOrEqualTo(6));
                }
                else Assert.That((game.ShootoutHome, game.ShootoutAway), Is.EqualTo((0, 0)));
                Assert.That(game.Finished, Is.True);
            }
            TestContext.Progress.WriteLine($"24 Pokalpartien: {extra} mit Verlängerung, {shootouts} mit Elfmeterschiessen");
            Assert.That(extra, Is.GreaterThan(0));

            // Ohne Zwang zum Sieger endet dieselbe Partie nach 90 Minuten unentschieden.
            ulong drawn = 100 + (ulong)Array.FindIndex(games, g => g.RegularGoalsHome == g.RegularGoalsAway);
            var league = MatchKit.Engine(drawn);
            league.Run();
            Assert.That(league.HomeGoals, Is.EqualTo(league.AwayGoals));
            Assert.That(league.Events.Count(e => e.Type == MatchEventType.PeriodStart), Is.EqualTo(2));
        }

        [Test]
        public void TheShootoutAlternatesAndEndsAsSoonAsItIsDecided()
        {
            const int Count = 300;
            int kicks = 0, scored = 0, held = 0, homeWins = 0, longest = 0, suddenDeath = 0;
            for (ulong seed = 1; seed <= Count; seed++)
            {
                var engine = MatchKit.Full(seed);
                int shots = engine.Teams[0].Shots + engine.Teams[1].Shots;
                engine.SceneShootout();
                engine.Run();
                Assert.That(engine.Finished, Is.True);
                var start = engine.Events.Last(e => e.Type == MatchEventType.PeriodStart);
                Assert.That(start.Detail, Is.EqualTo(5));
                var taken = engine.Events.Where(e => e.Type == MatchEventType.ShootoutKick).ToArray();
                var goals = new int[2];
                var done = new int[2];
                var takers = new[] { new List<int>(), new List<int>() };
                for (int k = 0; k < taken.Length; k++)
                {
                    var kick = taken[k];
                    Assert.That(Decided(goals, done), Is.False, "Nach der Entscheidung wird nicht weiter geschossen.");
                    Assert.That(kick.Side, Is.EqualTo(k % 2 == 0 ? start.Side : 1 - start.Side), "Die Mannschaften schiessen abwechselnd.");
                    Assert.That(kick.Outcome, Is.AnyOf(EventOutcome.Scored, EventOutcome.Held, EventOutcome.Missed));
                    if (done[kick.Side] < Slots) Assert.That(takers[kick.Side], Does.Not.Contain((int)kick.Player), "Jeder Spieler schiesst einmal, bevor einer zum zweiten Mal antritt.");
                    takers[kick.Side].Add(kick.Player);
                    done[kick.Side]++;
                    if (kick.Outcome == EventOutcome.Scored) { goals[kick.Side]++; scored++; }
                    else if (kick.Outcome == EventOutcome.Held) held++;
                }
                Assert.That(Decided(goals, done), Is.True, "Das Elfmeterschiessen endet erst mit der Entscheidung.");
                Assert.That((engine.ShootoutHome, engine.ShootoutAway), Is.EqualTo((goals[0], goals[1])));
                Assert.That((engine.HomeGoals, engine.AwayGoals), Is.EqualTo((0, 0)), "Die Treffer zählen nicht zum Spielstand.");
                Assert.That(engine.Teams[0].Shots + engine.Teams[1].Shots, Is.EqualTo(shots), "Sie zählen auch nicht zu den Schüssen der Partie.");
                // Der beste Schütze tritt zuerst an.
                var first = engine.Actors[takers[0][0] == engine.Actors[0].SquadIndex ? 0 : Array.FindIndex(engine.Actors, a => a != null && a.Team == 0 && a.SquadIndex == takers[0][0])];
                Assert.That(first.Skill(PlayerAttribute.Penalties), Is.EqualTo(engine.Actors.Take(Slots).Where(a => !a.Keeper).Max(a => a.Skill(PlayerAttribute.Penalties))));
                kicks += taken.Length;
                longest = Math.Max(longest, taken.Length);
                if (taken.Length > 10) suddenDeath++;
                if (goals[0] > goals[1]) homeWins++;
            }
            TestContext.Progress.WriteLine($"{Count} Elfmeterschiessen: im Mittel {kicks / (double)Count:F1} Schüsse, längstes {longest}, {suddenDeath} mit Verlängerung nach je fünf Schüssen, "
                + $"{scored * 100.0 / kicks:F0} % verwandelt, {held * 100.0 / kicks:F0} % gehalten, Heimelf gewinnt {homeWins}");
            // Derselbe Schuss wie der Strafstoss im Spiel: Referenzspieler verwandeln rund drei von vier.
            Assert.That(scored * 100.0 / kicks, Is.InRange(68.0, 82.0));
            Assert.That(held * 100.0 / kicks, Is.InRange(13.0, 25.0), "Eine Abwehr des Torhüters zählt nicht als Tor.");
            Assert.That(homeWins, Is.InRange(Count * 38 / 100, Count * 62 / 100), "Keine Mannschaft ist im Elfmeterschiessen bevorzugt.");
            Assert.That(suddenDeath, Is.GreaterThan(0));
        }

        // Unabhängige Fassung der Regel: je fünf Schüsse, vorzeitiges Ende bei uneinholbarem Vorsprung, danach paarweise.
        private static bool Decided(int[] goals, int[] done)
        {
            if (done[0] >= 5 && done[1] >= 5) return done[0] == done[1] && goals[0] != goals[1];
            return goals[0] > goals[1] + (5 - done[1]) || goals[1] > goals[0] + (5 - done[0]);
        }
    }
}
