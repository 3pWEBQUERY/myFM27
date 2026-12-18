## Wie viel erklärt die Wahl der Schussart?

In jedem Lauf bleiben die zwölf Torzahlen je Saison und sämtliche beobachteten Muster der Liga erhalten. Zwei rechnerische Vergleiche ordnen die Tore innerhalb derselben Saison ohne Zurücklegen zu. Sie ändern keine Partie und keine Abnahmebedingung.

1. **Ganze Muster.** Alle Tore der Saison sind austauschbar. Nur die Zahl der Treffer je Mannschaft ist fest.
2. **Nur Schussart.** Zusätzlich bleibt pro Team die Zahl der Tore jeder Kombination aus Spielfortsetzung, Passzahlgruppe, Ausgangsdrittel und Dauergruppe fest. Nur das letzte Merkmal wird innerhalb derselben Kombination zugeordnet. Dazu zählt auch der Eintrag für einen Treffer ohne zugehörigen Schuss.

Die Tabelle zeigt je 36 Teamsaisons. Für jede Mannschaft wird die Wahrscheinlichkeit berechnet, dass mindestens ein Muster mehr als 15 % ausmacht. Die Summe dieser Wahrscheinlichkeiten ergibt den erwarteten Umfang der Überschreitungen.

| Messung | Tatsächlich über 15 % | Erwartet bei Austausch ganzer Muster | Erwartet bei Austausch nur der Schussart |
| --- | ---: | ---: | ---: |
| 4AN ab 42 | 5 | 3,84 | 4,62 |
| 4AO ab 42 | 8 | 5,04 | 6,00 |
| 4AN ab 1042 | 3 | 4,39 | 4,25 |
| 4AO ab 1042 | 7 | 4,12 | 4,27 |

## Wiederkehrende Muster

| Messung | Team-Saisons mit mindestens einer Überschreitung · nach Art des Treffers |
| --- | --- |
| 4AN ab 42 | Placed 3, Power 2 |
| 4AO ab 42 | Placed 4, Header 3, Curled 1 |
| 4AN ab 1042 | Placed 2, Power 1 |
| 4AO ab 1042 | Placed 5, Header 1, Power 1 |

Bei mehreren auffälligen Schussarten kann eine Teamsaison mehrfach vorkommen. Bei gleich häufigen Gruppen ist die Reihenfolge ohne Bedeutung.

| Messung | Serie | Team | Treffer | Maximal zulässig je Muster | Muster | Beobachtet | Tore mit gleichem Aufbau, Ursprung und Tempo |
| --- | ---: | ---: | ---: | ---: | --- | ---: | ---: |
| 4AN ab 42 | 1 | 4 | 25 | 3 | `None/direkt/1/schnell/Power` | 4 | 8 |
| 4AN ab 42 | 1 | 6 | 36 | 5 | `None/kurz/1/mittel/Placed` | 7 | 8 |
| 4AN ab 42 | 2 | 9 | 16 | 2 | `None/kurz/1/mittel/Placed` | 3 | 4 |
| 4AN ab 42 | 2 | 10 | 30 | 4 | `None/direkt/1/schnell/Placed` | 6 | 8 |
| 4AN ab 42 | 3 | 3 | 19 | 2 | `None/direkt/1/schnell/Power` | 4 | 6 |
| 4AO ab 42 | 1 | 3 | 17 | 2 | `None/direkt/1/schnell/Curled` | 3 | 5 |
| 4AO ab 42 | 1 | 9 | 30 | 4 | `Corner/direkt/2/schnell/Header` | 6 | 6 |
| 4AO ab 42 | 2 | 2 | 13 | 1 | `Corner/direkt/0/schnell/Header` | 2 | 2 |
| 4AO ab 42 | 2 | 3 | 24 | 3 | `Corner/direkt/2/schnell/Header` | 4 | 4 |
| 4AO ab 42 | 3 | 2 | 15 | 2 | `None/direkt/1/schnell/Placed` | 3 | 3 |
| 4AO ab 42 | 3 | 4 | 26 | 3 | `None/direkt/1/schnell/Placed` | 4 | 6 |
| 4AO ab 42 | 3 | 5 | 24 | 3 | `Penalty/direkt/1/schnell/Placed` | 4 | 5 |
| 4AO ab 42 | 3 | 10 | 26 | 3 | `None/kurz/1/mittel/Placed` | 4 | 5 |
| 4AN ab 1042 | 1 | 3 | 20 | 3 | `Penalty/direkt/1/schnell/Placed` | 4 | 6 |
| 4AN ab 1042 | 3 | 2 | 15 | 2 | `None/kurz/1/mittel/Placed` | 4 | 4 |
| 4AN ab 1042 | 3 | 4 | 31 | 4 | `None/direkt/1/schnell/Power` | 5 | 8 |
| 4AO ab 1042 | 1 | 4 | 24 | 3 | `Penalty/direkt/1/schnell/Placed` | 4 | 4 |
| 4AO ab 1042 | 1 | 6 | 27 | 4 | `None/kurz/1/mittel/Placed` | 6 | 7 |
| 4AO ab 1042 | 2 | 2 | 14 | 2 | `None/direkt/1/schnell/Placed` | 3 | 5 |
| 4AO ab 1042 | 2 | 11 | 27 | 4 | `None/direkt/1/schnell/Placed` | 5 | 6 |
| 4AO ab 1042 | 2 | 12 | 27 | 4 | `Corner/direkt/2/schnell/Header` | 5 | 5 |
| 4AO ab 1042 | 3 | 3 | 16 | 2 | `None/direkt/1/schnell/Power` | 3 | 4 |
| 4AO ab 1042 | 3 | 11 | 25 | 3 | `None/kurz/0/mittel/Placed` | 4 | 5 |

## Berechnung und Grenzen

Für ein Team mit N Toren liegt die erlaubte Anzahl je Muster bei der auf ganze Tore abgerundeten Zahl 0,15 × N. Für jede Art mit m Treffern im Vorrat gibt es für j ausgewählte Treffer genau binom(m, j) Möglichkeiten. Das Programm zählt über alle Arten die Kombinationen mit höchstens der erlaubten Anzahl und teilt durch sämtliche möglichen Ziehungen derselben Grösse. Beim zweiten Vergleich werden die Wahrscheinlichkeiten für die Einhaltung innerhalb der getrennten Gruppen multipliziert. Der Gegenwert ist die Wahrscheinlichkeit für mindestens eine Überschreitung. Die Berechnung verwendet exakte Brüche bis zur Anzeige. Kleine Fälle prüft das Skript durch vollständiges Aufzählen.

Die Annahme gleicher Chancen bei der Zuordnung lässt Unterschiede der Kader, Taktiken und Gegner ausser Acht. Der Vergleich zeigt weder eine notwendige Mindestzahl noch eine Prognose für die Abnahme. Die tatsächlich beobachteten Gruppen bleiben allein massgeblich.
