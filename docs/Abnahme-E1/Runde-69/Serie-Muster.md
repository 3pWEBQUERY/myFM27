# F3 · Häufungen bei kleinen Torzahlen

## Nachzählung der beobachteten Spiele

- Lauf `FFCD5EA54E679459195D7B0AEC6FAFEB56D7F1ABAF53BDCC5AE5B30656ABE6C6`
- Simulation `C6E0586DFB4545A62D397ABE25723F31E75B0686001C31ACB206029C08877617`
- Spieldaten `DB64ABA58725C4482A3F7083D42F3C84ED9C8553B8123B80F7B22B81A70C5A16`

Startwert 42 · 396 Partien · 3 vollständige Saisons

| Beobachtung | Anzahl oder Anteil |
| --- | ---: |
| Mannschaftssaisons | 36 |
| Tore | 1045 |
| Ohne Tore und damit undefiniert | 0 |
| Mit 1–6 Toren | 0 |
| Über 15 % bei bestimmbarer Quote | 6 von 36 |
| Höchster beobachteter Anteil | 20,00 % |

F3 wertet jede Mannschaft pro Saison aus. Genau 15 % sind zulässig. Bei 1–6 Toren überschreitet schon ein einziges Tor je Muster die Grenze. Bei null Toren bleibt der Anteil undefiniert. Diese Fälle stehen separat und zählen nicht als bestanden.

## Bedingter Vergleich

Für jeden Verein bleiben alle beobachteten Musterhäufigkeiten und jede Saisontorzahl fest. Das Modell verteilt die Tore desselben Vereins ohne Zurücklegen auf seine Saisons. Die letzte Spalte zeigt die erwartete Anzahl der Mannschaftssaisons über 15 %.

| Saisontore | Höchstens je Muster | Fälle | Beobachtet über 15 % | Erwartet im Modell |
| ---: | ---: | ---: | ---: | ---: |
| 7–13 | 1 | 3 | 1 | 1,72051 |
| 14–19 | 2 | 1 | 1 | 0,23374 |
| 20–26 | 3 | 13 | 4 | 2,20375 |
| 27–33 | 4 | 8 | 0 | 0,75154 |
| 34–39 | 5 | 5 | 0 | 0,05706 |
| 40–46 | 6 | 3 | 0 | 0,09285 |
| 47–53 | 7 | 2 | 0 | 0,03973 |
| 54–59 | 8 | 1 | 0 | 0,04070 |
| Gesamt | | 36 | 6 | 5,13988 |

## Aussagegrenzen

Für n Tore zählt die Rechnung alle Auswahlen, bei denen kein Muster häufiger als ⌊3n/20⌋ vorkommt. Für ein Muster mit m Toren gibt es für j gezogene Tore genau C(m,j) Möglichkeiten. Die Summe der Produkte für insgesamt n gezogene Tore geteilt durch C(N,n) ergibt die Wahrscheinlichkeit, die Grenze einzuhalten. N ist die Gesamtzahl der Tore dieses Vereins. Die Gegenwahrscheinlichkeiten werden exakt addiert. Nur die Anzeige ist gerundet.

Die angenommene Austauschbarkeit lässt Gegner, Heimrecht, zeitliche Reihenfolge, gemeinsame Aktionen und taktische Erinnerung ausser Betracht. Der Abstand zum Erwartungswert liefert weder einen Signifikanztest noch eine Prognose für andere Builds. Die Diagnose prüft die F3-Eingaben und ihre Übereinstimmung mit dem Bericht. Sie wiederholt keine Simulation, bestätigt keine weiteren Kriterien und erteilt keine Freigabe.
