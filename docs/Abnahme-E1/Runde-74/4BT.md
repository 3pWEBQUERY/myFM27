# F3 · Häufungen bei kleinen Torzahlen

## Nachzählung der beobachteten Spiele

- Lauf `7DE4B54BDDDD50684593CB248B5254E9721E2A9EB8FF13720079577113CEA049`
- Simulation `03E2B3A51CF269C1FC284AD2EB8D95B8D5212BC760977C833AD6D292696A9A81`
- Spieldaten `DB64ABA58725C4482A3F7083D42F3C84ED9C8553B8123B80F7B22B81A70C5A16`

Startwert 42 · 10032 Partien · 76 vollständige Saisons

| Beobachtung | Anzahl oder Anteil |
| --- | ---: |
| Mannschaftssaisons | 912 |
| Tore | 26413 |
| Ohne Tore und damit undefiniert | 0 |
| Mit 1–6 Toren | 2 |
| Über 15 % bei bestimmbarer Quote | 126 von 912 |
| Höchster beobachteter Anteil | 27,78 % |

F3 wertet jede Mannschaft pro Saison aus. Genau 15 % sind zulässig. Bei 1–6 Toren überschreitet schon ein einziges Tor je Muster die Grenze. Bei null Toren bleibt der Anteil undefiniert. Diese Fälle stehen separat und zählen nicht als bestanden.

## Grenzen der Schusswahl

| Bei gleicher Torzahl und gleichem Aufbau | Anzahl |
| --- | ---: |
| Unvermeidbare Überschreitungen bei festem Aufbau | 23 von 912 |
| Mindestens verbleibende Tore über dem Limit | 37 |
| Davon Fussabschlüsse | 11 |
| Davon Kopfbälle | 24 |
| Davon Tore ohne zugeordneten Schuss | 2 |

Diese Rechnung hält Standardart, Passgruppe, Startzone, Tempo und Torzahl fest. Für jedes so bestimmte Muster bleiben bei einer Grenze von k Toren je Schussart höchstens 3k Plätze für Vollspann, Innenseite und Schlenzer zusammen. Kopfbälle und Tore ohne zugeordneten Schuss behalten ihre Zuordnung und jeweils ein eigenes Limit von k. Gezählt wird pro Mannschaft und Saison. Eine Mannschaftssaison mit mehreren Ursachen zählt einmal, die überzähligen Tore werden getrennt addiert.

Das ist eine rechnerische Untergrenze für die vorliegenden Verläufe. Die tatsächliche Wahl ist durch Technik, Raum und Stellung beschränkt. Andere Entscheidungen können auch die Torzahl und die späteren Angriffe ändern. Die Auswertung ändert weder die Simulation noch die Wertung.

## Bedingter Vergleich

Für jeden Verein bleiben alle beobachteten Musterhäufigkeiten und jede Saisontorzahl fest. Das Modell verteilt die Tore desselben Vereins ohne Zurücklegen auf seine Saisons. Die letzte Spalte zeigt die erwartete Anzahl der Mannschaftssaisons über 15 %.

| Saisontore | Höchstens je Muster | Fälle | Beobachtet über 15 % | Erwartet im Modell |
| ---: | ---: | ---: | ---: | ---: |
| 1–6 | 0 | 2 | 2 | 2,00000 |
| 7–13 | 1 | 38 | 22 | 24,47962 |
| 14–19 | 2 | 118 | 31 | 32,81907 |
| 20–26 | 3 | 260 | 43 | 39,94874 |
| 27–33 | 4 | 255 | 19 | 20,80272 |
| 34–39 | 5 | 118 | 6 | 5,29176 |
| 40–46 | 6 | 44 | 2 | 1,25706 |
| 47–53 | 7 | 28 | 1 | 0,32503 |
| 54–59 | 8 | 23 | 0 | 0,11118 |
| 60–66 | 9 | 23 | 0 | 0,05471 |
| 67–73 | 10 | 3 | 0 | 0,00400 |
| Gesamt | | 912 | 126 | 127,09388 |

## Aussagegrenzen

Für n Tore zählt die Rechnung alle Auswahlen, bei denen kein Muster häufiger als ⌊3n/20⌋ vorkommt. Für ein Muster mit m Toren gibt es für j gezogene Tore genau C(m,j) Möglichkeiten. Die Summe der Produkte für insgesamt n gezogene Tore geteilt durch C(N,n) ergibt die Wahrscheinlichkeit, die Grenze einzuhalten. N ist die Gesamtzahl der Tore dieses Vereins. Die Gegenwahrscheinlichkeiten werden exakt addiert. Nur die Anzeige ist gerundet.

Die angenommene Austauschbarkeit lässt Gegner, Heimrecht, zeitliche Reihenfolge, gemeinsame Aktionen und taktische Erinnerung ausser Betracht. Der Abstand zum Erwartungswert liefert weder einen Signifikanztest noch eine Prognose für andere Builds. Die Diagnose prüft die F3-Eingaben und ihre Übereinstimmung mit dem Bericht. Sie wiederholt keine Simulation, bestätigt keine weiteren Kriterien und erteilt keine Freigabe.
