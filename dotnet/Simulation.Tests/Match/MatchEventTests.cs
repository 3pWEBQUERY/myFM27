using System;
using System.Collections.Generic;
using System.Linq;
using FootballLegacy.Simulation.Match;
using NUnit.Framework;

namespace FootballLegacy.Simulation.Tests
{
    // Ereignisdaten nach DAT-01: Jeder Pass, Schuss, Zweikampf, Ballgewinn und Lauf hat Ort, Zeit, Spieler
    // und Ergebnis. Geprüft an acht ganzen Partien der obersten Liga.
    public sealed class MatchEventTests
    {
        // Orte der Ereignisse stehen in Schritten von 5 cm.
        private const int PerMetre = 20;

        private static bool OfType(MatchEvent e, params MatchEventType[] types) => Array.IndexOf(types, e.Type) >= 0;

        [Test]
        public void EventsAreOrderedByTimeAndNameAPlayerOnThePitch()
        {
            int total = 0;
            foreach (var engine in MatchKit.Sample)
            {
                var onPitch = new[] { new HashSet<int>(Enumerable.Range(0, 11)), new HashSet<int>(Enumerable.Range(0, 11)) };
                int last = 0;
                foreach (var e in engine.Events)
                {
                    total++;
                    Assert.That(e.Tick, Is.GreaterThanOrEqualTo(last), "Die Ereignisse stehen in der Reihenfolge der Zeit.");
                    last = e.Tick;
                    Assert.That(e.Side, Is.LessThanOrEqualTo(1));
                    Assert.That(Math.Abs(e.X), Is.LessThanOrEqualTo((52.5 + 3) * PerMetre), $"{e.Type} liegt in der Länge auf dem Feld.");
                    Assert.That(Math.Abs(e.Y), Is.LessThanOrEqualTo((34 + 3) * PerMetre), $"{e.Type} liegt in der Breite auf dem Feld.");
                    if (e.Type == MatchEventType.Substitution)
                    {
                        Assert.That(onPitch[e.Side].Remove(e.Other), "Ausgewechselt wird, wer auf dem Feld steht.");
                        Assert.That(onPitch[e.Side].Add(e.Player), "Eingewechselt wird, wer nicht auf dem Feld steht.");
                        continue;
                    }
                    if (e.Player == 255) continue;
                    Assert.That(onPitch[e.Side].Contains(e.Player), $"{e.Type} in Schritt {e.Tick} nennt einen Spieler auf dem Feld.");
                    if (e.Type == MatchEventType.Card && e.Detail != (int)CardKind.Yellow) onPitch[e.Side].Remove(e.Player);
                }
            }
            TestContext.Progress.WriteLine($"Ereignisse in acht Partien: {total}, im Mittel {total / 8} je Partie");
        }

        [Test]
        public void EveryPassHasAPasserAPlaceALengthAndAnOutcome()
        {
            int passes = 0, completed = 0;
            foreach (var engine in MatchKit.Sample)
                foreach (var e in engine.Events.Where(e => OfType(e, MatchEventType.Pass, MatchEventType.ThrowIn)))
                {
                    passes++;
                    Assert.That(e.Player, Is.Not.EqualTo(255));
                    Assert.That(e.Value, Is.GreaterThan(0), "Jeder Pass hat eine Länge.");
                    Assert.That((PassKind)(e.Detail & 7), Is.LessThanOrEqualTo(PassKind.Throw));
                    if (e.Type == MatchEventType.ThrowIn) continue;
                    Assert.That(e.Outcome, Is.EqualTo(EventOutcome.Completed).Or.EqualTo(EventOutcome.Failed), "Jeder Pass hat ein Ergebnis.");
                    if (e.Outcome != EventOutcome.Completed) continue;
                    completed++;
                    Assert.That(e.Other, Is.Not.EqualTo(255).And.Not.EqualTo(e.Player), "Ein angekommener Pass nennt den Empfänger.");
                }
            Assert.That(passes, Is.GreaterThan(4000));
            Assert.That(completed, Is.GreaterThan(passes / 2));
            TestContext.Progress.WriteLine($"Pässe und Einwürfe in acht Partien: {passes}, angekommen {completed}");
        }

        [Test]
        public void EveryShotHasAnOutcomeAndEveryGoalAScoredShot()
        {
            var open = new[] { EventOutcome.Scored, EventOutcome.Held, EventOutcome.Parried, EventOutcome.OnTarget, EventOutcome.OffTarget,
                EventOutcome.Blocked, EventOutcome.Woodwork };
            int shots = 0, goals = 0, own = 0;
            foreach (var engine in MatchKit.Sample)
            {
                var events = engine.Events;
                for (int i = 0; i < events.Count; i++)
                {
                    var e = events[i];
                    if (e.Type == MatchEventType.Shot)
                    {
                        shots++;
                        Assert.That(open, Does.Contain(e.Outcome), "Jeder Schuss hat ein Ergebnis.");
                        Assert.That(e.Value, Is.InRange(1, 1000), "Jeder Schuss hat einen Wert der erwarteten Tore.");
                        Assert.That(e.Player, Is.Not.EqualTo(255));
                    }
                    if (e.Type != MatchEventType.Goal) continue;
                    goals++;
                    if ((e.Detail & 8) != 0) { own++; Assert.That(e.Player, Is.EqualTo(255)); continue; }
                    bool credited = false;
                    for (int k = i - 1; k >= 0 && events[k].Tick >= e.Tick - 20 * Pitch.TicksPerSecond && !credited; k--)
                        credited = events[k].Type == MatchEventType.Shot && events[k].Side == e.Side && events[k].Player == e.Player
                            && events[k].Outcome == EventOutcome.Scored;
                    Assert.That(credited, $"Das Tor in Schritt {e.Tick} gehört zu einem Schuss des Schützen.");
                }
            }
            Assert.That(shots, Is.GreaterThan(100));
            TestContext.Progress.WriteLine($"Schüsse in acht Partien: {shots}, Tore {goals}, davon Eigentore {own}");
        }

        [Test]
        public void EveryDuelNamesBothPlayersAndItsOutcome()
        {
            var tackle = new[] { EventOutcome.Clean, EventOutcome.Deflected, EventOutcome.Failed, EventOutcome.Missed };
            int tackles = 0, aerial = 0, shoulder = 0;
            foreach (var engine in MatchKit.Sample)
                foreach (var e in engine.Events)
                {
                    if (!OfType(e, MatchEventType.Tackle, MatchEventType.AerialDuel, MatchEventType.ShoulderDuel, MatchEventType.TakeOn, MatchEventType.Foul)) continue;
                    Assert.That(e.Player, Is.Not.EqualTo(255));
                    Assert.That(e.Other, Is.Not.EqualTo(255), $"{e.Type} nennt den Gegenspieler.");
                    if (e.Type == MatchEventType.Tackle) { tackles++; Assert.That(tackle, Does.Contain(e.Outcome)); }
                    else if (e.Type == MatchEventType.AerialDuel) { aerial++; Assert.That(e.Outcome, Is.EqualTo(EventOutcome.Won)); }
                    else if (e.Type == MatchEventType.ShoulderDuel) { shoulder++; Assert.That(e.Outcome, Is.EqualTo(EventOutcome.Won).Or.EqualTo(EventOutcome.Lost)); }
                }
            Assert.That(tackles, Is.GreaterThan(400));
            Assert.That(aerial, Is.GreaterThan(40));
            TestContext.Progress.WriteLine($"Zweikämpfe in acht Partien: Tacklings {tackles}, Luftduelle {aerial}, Rempler {shoulder}");
        }

        // Kontrolle über den Ball hat, wer ihn annimmt, erobert, fängt oder eine Spielfortsetzung ausführt.
        // Wechselt die Kontrolle im laufenden Spiel die Seite, steht genau ein Ballgewinn in den Daten.
        [Test]
        public void ABallWinIsRecordedExactlyWhenControlChangesSides()
        {
            int wins = 0, missing = 0, surplus = 0, tackles = 0, tackleWins = 0;
            var zones = new int[3];
            foreach (var engine in MatchKit.Sample)
            {
                var events = engine.Events;
                int control = -1, period = 1;
                for (int i = 0; i < events.Count; i++)
                {
                    var e = events[i];
                    switch (e.Type)
                    {
                        case MatchEventType.PeriodStart: period = e.Detail; control = -1; break;
                        case MatchEventType.DropBall: control = -1; break;
                        case MatchEventType.KickOff: case MatchEventType.GoalKick: case MatchEventType.Corner: case MatchEventType.FreeKick:
                        case MatchEventType.Penalty: case MatchEventType.ThrowIn:
                            control = e.Side; break;
                        case MatchEventType.Recovery:
                            wins++;
                            if (control == e.Side) surplus++;
                            control = e.Side;
                            int dir = (e.Side == 0) == (period % 2 == 1) ? 1 : -1;
                            zones[e.X * dir < -17.5 * PerMetre ? 0 : e.X * dir <= 17.5 * PerMetre ? 1 : 2]++;
                            break;
                        case MatchEventType.Reception:
                            if (control >= 0 && control != e.Side) missing++;
                            control = e.Side;
                            break;
                        case MatchEventType.Tackle when e.Outcome == EventOutcome.Clean && e.Detail == 0:
                            tackles++;
                            if (i + 1 < events.Count && events[i + 1].Type == MatchEventType.Recovery && events[i + 1].Player == e.Player
                                && events[i + 1].Side == e.Side && events[i + 1].Tick == e.Tick) tackleWins++;
                            break;
                    }
                }
            }
            TestContext.Progress.WriteLine($"Ballgewinne in acht Partien: {wins}, eigenes Drittel {zones[0]}, Mitte {zones[1]}, Angriffsdrittel {zones[2]}; " +
                $"Wechsel der Kontrolle ohne Ballgewinn {missing}, Ballgewinn ohne Wechsel {surplus}; saubere Tacklings im Stand {tackles}, davon mit Ballgewinn {tackleWins}");
            Assert.That(missing, Is.Zero, "Kein Wechsel der Ballkontrolle ohne Ballgewinn.");
            Assert.That(surplus, Is.Zero, "Kein Ballgewinn ohne Wechsel der Ballkontrolle.");
            Assert.That(tackleWins, Is.EqualTo(tackles), "Ein sauberes Tackling im Stand ist ein Ballgewinn.");
            Assert.That(wins, Is.GreaterThan(8 * 100));
            Assert.That(zones[0], Is.GreaterThan(zones[2]), "Die meisten Bälle werden in der eigenen Hälfte gewonnen.");
        }

        // Fehler aus Schritt 3.5: Wer den Ball führte und ihn nach einem weiten Kontakt wieder aufnahm, erhielt
        // jedes Mal eine neue Annahme.
        [Test]
        public void AReceptionIsRecordedOncePerSpellOnTheBall()
        {
            var ball = new[] { MatchEventType.Pass, MatchEventType.ThrowIn, MatchEventType.Shot, MatchEventType.Clearance, MatchEventType.Touch,
                MatchEventType.Interception, MatchEventType.Recovery, MatchEventType.Save, MatchEventType.KeeperClaim, MatchEventType.KeeperPunch,
                MatchEventType.KeeperRelease, MatchEventType.Block, MatchEventType.AerialDuel, MatchEventType.KickOff, MatchEventType.GoalKick,
                MatchEventType.Corner, MatchEventType.FreeKick, MatchEventType.Penalty, MatchEventType.DropBall, MatchEventType.OutOfPlay,
                MatchEventType.Offside, MatchEventType.PeriodStart, MatchEventType.PeriodEnd };
            int receptions = 0, repeated = 0;
            foreach (var engine in MatchKit.Sample)
            {
                int side = -1, player = -1;
                foreach (var e in engine.Events)
                {
                    if (e.Type == MatchEventType.Reception)
                    {
                        receptions++;
                        if (e.Side == side && e.Player == player) repeated++;
                        (side, player) = (e.Side, e.Player);
                    }
                    // Auch ein verlorener Rempler am Ball beendet die Ballführung: Wer sich den Ball zurückholt, nimmt ihn neu an.
                    else if (OfType(e, ball) || e.Type == MatchEventType.Tackle && (e.Outcome == EventOutcome.Clean || e.Outcome == EventOutcome.Deflected)
                             || e.Type == MatchEventType.ShoulderDuel && e.Detail == 1 && e.Outcome == EventOutcome.Won)
                        (side, player) = (-1, -1);
                }
            }
            TestContext.Progress.WriteLine($"Annahmen in acht Partien: {receptions}, davon wiederholt ohne Ballkontakt eines anderen {repeated}");
            Assert.That(repeated, Is.Zero);
            Assert.That(receptions, Is.GreaterThan(3000));
        }

        [Test]
        public void ARunWithoutTheBallRecordsWhetherTheRunnerWasServed()
        {
            var counts = new int[8, 2];
            foreach (var engine in MatchKit.Sample)
            {
                var events = engine.Events;
                for (int i = 0; i < events.Count; i++)
                {
                    var e = events[i];
                    if (e.Type != MatchEventType.Run) continue;
                    Assert.That(e.Outcome, Is.EqualTo(EventOutcome.Completed).Or.EqualTo(EventOutcome.Failed), "Jeder Lauf hat ein Ergebnis.");
                    Assert.That(e.EndX != 0 || e.EndY != 0, "Jeder Lauf hat ein Ziel.");
                    counts[e.Detail, e.Outcome == EventOutcome.Completed ? 1 : 0]++;
                    if (e.Outcome != EventOutcome.Completed) continue;
                    bool served = false;
                    for (int k = Math.Max(0, i - 400); k < events.Count && events[k].Tick <= e.Tick + 10 * Pitch.TicksPerSecond && !served; k++)
                        served = events[k].Type == MatchEventType.Pass && events[k].Outcome == EventOutcome.Completed && events[k].Side == e.Side
                            && events[k].Other == e.Player && events[k].Tick >= e.Tick - 5 * Pitch.TicksPerSecond;
                    Assert.That(served, $"Der Lauf in Schritt {e.Tick} endete mit einem Zuspiel.");
                }
            }
            string line = string.Join(", ", Enumerable.Range(0, 8).Where(k => counts[k, 0] + counts[k, 1] > 0)
                .Select(k => $"{(RunKind)k} {counts[k, 0] + counts[k, 1]} / {counts[k, 1]}"));
            TestContext.Progress.WriteLine($"Läufe ohne Ball in acht Partien, alle / angespielt: {line}");
            int all = 0, hit = 0;
            for (int k = 0; k < 8; k++) { all += counts[k, 0] + counts[k, 1]; hit += counts[k, 1]; }
            Assert.That(hit, Is.InRange(all / 50, all * 3 / 4), "Ein Teil der Läufe wird angespielt, ein Teil nicht.");
        }

        [Test]
        public void ARunWithTheBallRecordsStartEndDurationAndOutcome()
        {
            int runs = 0, completed = 0, lost = 0, won = 0;
            double metres = 0;
            foreach (var engine in MatchKit.Sample)
            {
                var events = engine.Events;
                for (int i = 0; i < events.Count; i++)
                {
                    var e = events[i];
                    if (e.Type != MatchEventType.Carry) continue;
                    runs++;
                    double length = Math.Sqrt(Math.Pow(e.EndX - e.X, 2) + Math.Pow(e.EndY - e.Y, 2)) / PerMetre;
                    metres += length;
                    Assert.That(length, Is.GreaterThanOrEqualTo(2.9), "Ein Lauf mit Ball ist mindestens drei Meter lang.");
                    Assert.That(e.Value, Is.GreaterThan(0), "Ein Lauf mit Ball hat eine Dauer.");
                    Assert.That(length / (e.Value / (double)Pitch.TicksPerSecond), Is.LessThan(10.5), "Niemand läuft schneller als 10,5 m/s.");
                    Assert.That(e.Player, Is.Not.EqualTo(255));
                    bool struck = false;
                    for (int k = i - 1; k >= 0 && events[k].Tick == e.Tick && !struck; k--)
                        struck = events[k].Side == e.Side && events[k].Player == e.Player
                            && OfType(events[k], MatchEventType.Pass, MatchEventType.Shot, MatchEventType.Clearance);
                    switch (e.Outcome)
                    {
                        case EventOutcome.Completed: completed++; Assert.That(struck, $"Der Lauf in Schritt {e.Tick} endet mit einem Abspiel oder Schuss."); break;
                        case EventOutcome.Lost: lost++; Assert.That(struck, Is.False); break;
                        case EventOutcome.Won: won++; break;
                        default: Assert.That(e.Outcome, Is.EqualTo(EventOutcome.Whistled)); break;
                    }
                }
            }
            TestContext.Progress.WriteLine($"Läufe mit Ball ab 3 m in acht Partien: {runs}, im Mittel {metres / Math.Max(1, runs):0.0} m; " +
                $"mit Abspiel oder Schuss {completed}, Ball verloren {lost}, gefoult {won}");
            Assert.That(runs, Is.GreaterThan(8 * 40));
            Assert.That(completed, Is.GreaterThan(lost));
            Assert.That(lost, Is.GreaterThan(0));
        }
    }
}
