# F3 · Häufungen bei kleinen Torzahlen

## Nachzählung der beobachteten Spiele

- Lauf `DB1EAF4979DE2D00A78AAC7732A15C4CBA8493ED98522A2E2851CEF69DF4D77F`
- Simulation `EEC37256ADC9E1E56E4D7CB89290B3985AC0C8FF1FD74D5C4F21B14B246CEC2B`
- Spieldaten `DB64ABA58725C4482A3F7083D42F3C84ED9C8553B8123B80F7B22B81A70C5A16`

Startwert 42 · 132 Partien · 1 vollständige Saison

| Beobachtung | Anzahl oder Anteil |
| --- | ---: |
| Mannschaftssaisons | 12 |
| Tore | 341 |
| Ohne Tore und damit undefiniert | 0 |
| Mit 1–6 Toren | 0 |
| Über 15 % bei bestimmbarer Quote | 4 von 12 |
| Höchster beobachteter Anteil | 18,18 % |

F3 wertet jede Mannschaft pro Saison aus. Genau 15 % sind zulässig. Bei 1–6 Toren überschreitet schon ein einziges Tor je Muster die Grenze. Bei null Toren bleibt der Anteil undefiniert. Diese Fälle stehen separat und zählen nicht als bestanden.

## Grenzen der Schusswahl

| Bei gleicher Torzahl und gleichem Aufbau | Anzahl |
| --- | ---: |
| Unvermeidbare Überschreitungen bei festem Aufbau | 0 von 12 |
| Mindestens verbleibende Tore über dem Limit | 0 |
| Davon Fussabschlüsse | 0 |
| Davon Kopfbälle | 0 |
| Davon Tore ohne zugeordneten Schuss | 0 |

Diese Rechnung hält Standardart, Passgruppe, Startzone, Tempo und Torzahl fest. Für jedes so bestimmte Muster bleiben bei einer Grenze von k Toren je Schussart höchstens 3k Plätze für Vollspann, Innenseite und Schlenzer zusammen. Kopfbälle und Tore ohne zugeordneten Schuss behalten ihre Zuordnung und jeweils ein eigenes Limit von k. Gezählt wird pro Mannschaft und Saison. Eine Mannschaftssaison mit mehreren Ursachen zählt einmal, die überzähligen Tore werden getrennt addiert.

Das ist eine rechnerische Untergrenze für die vorliegenden Verläufe. Die tatsächliche Wahl ist durch Technik, Raum und Stellung beschränkt. Andere Entscheidungen können auch die Torzahl und die späteren Angriffe ändern. Die Auswertung ändert weder die Simulation noch die Wertung.

## Bedingter Vergleich

Für jeden Verein bleiben alle beobachteten Musterhäufigkeiten und jede Saisontorzahl fest. Das Modell verteilt die Tore desselben Vereins ohne Zurücklegen auf seine Saisons. Die letzte Spalte zeigt die erwartete Anzahl der Mannschaftssaisons über 15 %.

| Saisontore | Höchstens je Muster | Fälle | Beobachtet über 15 % | Erwartet im Modell |
| ---: | ---: | ---: | ---: | ---: |
| 7–13 | 1 | 1 | 1 | 1,00000 |
| 14–19 | 2 | 2 | 2 | 2,00000 |
| 20–26 | 3 | 4 | 0 | 0,00000 |
| 27–33 | 4 | 1 | 1 | 1,00000 |
| 34–39 | 5 | 1 | 0 | 0,00000 |
| 40–46 | 6 | 2 | 0 | 0,00000 |
| 60–66 | 9 | 1 | 0 | 0,00000 |
| Gesamt | | 12 | 4 | 4,00000 |

Bei nur einer Saison je Verein ist die Verteilung fest. Der Modellvergleich erlaubt hier keine zusätzliche Aussage.

## Aussagegrenzen

Für n Tore zählt die Rechnung alle Auswahlen, bei denen kein Muster häufiger als ⌊3n/20⌋ vorkommt. Für ein Muster mit m Toren gibt es für j gezogene Tore genau C(m,j) Möglichkeiten. Die Summe der Produkte für insgesamt n gezogene Tore geteilt durch C(N,n) ergibt die Wahrscheinlichkeit, die Grenze einzuhalten. N ist die Gesamtzahl der Tore dieses Vereins. Die Gegenwahrscheinlichkeiten werden exakt addiert. Nur die Anzeige ist gerundet.

Die angenommene Austauschbarkeit lässt Gegner, Heimrecht, zeitliche Reihenfolge, gemeinsame Aktionen und taktische Erinnerung ausser Betracht. Der Abstand zum Erwartungswert liefert weder einen Signifikanztest noch eine Prognose für andere Builds. Die Diagnose prüft die F3-Eingaben und ihre Übereinstimmung mit dem Bericht. Sie wiederholt keine Simulation, bestätigt keine weiteren Kriterien und erteilt keine Freigabe.
