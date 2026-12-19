# F3 · Häufungen bei kleinen Torzahlen

## Nachzählung der beobachteten Spiele

- Lauf `D7B2440AC0431A92E5ABB7213623136D0F65DB1CBAA24106F823486D8757F665`
- Simulation `BEE3417061382FB1BD26FBF69178956A08FCD041DD580460201977E4E636E2D9`
- Spieldaten `DB64ABA58725C4482A3F7083D42F3C84ED9C8553B8123B80F7B22B81A70C5A16`

Startwert 42 · 132 Partien · 1 vollständige Saison

| Beobachtung | Anzahl oder Anteil |
| --- | ---: |
| Mannschaftssaisons | 12 |
| Tore | 335 |
| Ohne Tore und damit undefiniert | 0 |
| Mit 1–6 Toren | 0 |
| Über 15 % bei bestimmbarer Quote | 2 von 12 |
| Höchster beobachteter Anteil | 18,18 % |

F3 wertet jede Mannschaft pro Saison aus. Genau 15 % sind zulässig. Bei 1–6 Toren überschreitet schon ein einziges Tor je Muster die Grenze. Bei null Toren bleibt der Anteil undefiniert. Diese Fälle stehen separat und zählen nicht als bestanden.

## Bedingter Vergleich

Für jeden Verein bleiben alle beobachteten Musterhäufigkeiten und jede Saisontorzahl fest. Das Modell verteilt die Tore desselben Vereins ohne Zurücklegen auf seine Saisons. Die letzte Spalte zeigt die erwartete Anzahl der Mannschaftssaisons über 15 %.

| Saisontore | Höchstens je Muster | Fälle | Beobachtet über 15 % | Erwartet im Modell |
| ---: | ---: | ---: | ---: | ---: |
| 14–19 | 2 | 2 | 0 | 0,00000 |
| 20–26 | 3 | 5 | 1 | 1,00000 |
| 27–33 | 4 | 2 | 0 | 0,00000 |
| 40–46 | 6 | 2 | 1 | 1,00000 |
| 47–53 | 7 | 1 | 0 | 0,00000 |
| Gesamt | | 12 | 2 | 2,00000 |

Bei nur einer Saison je Verein ist die Verteilung fest. Der Modellvergleich erlaubt hier keine zusätzliche Aussage.

## Aussagegrenzen

Für n Tore zählt die Rechnung alle Auswahlen, bei denen kein Muster häufiger als ⌊3n/20⌋ vorkommt. Für ein Muster mit m Toren gibt es für j gezogene Tore genau C(m,j) Möglichkeiten. Die Summe der Produkte für insgesamt n gezogene Tore geteilt durch C(N,n) ergibt die Wahrscheinlichkeit, die Grenze einzuhalten. N ist die Gesamtzahl der Tore dieses Vereins. Die Gegenwahrscheinlichkeiten werden exakt addiert. Nur die Anzeige ist gerundet.

Die angenommene Austauschbarkeit lässt Gegner, Heimrecht, zeitliche Reihenfolge, gemeinsame Aktionen und taktische Erinnerung ausser Betracht. Der Abstand zum Erwartungswert liefert weder einen Signifikanztest noch eine Prognose für andere Builds. Die Diagnose prüft die F3-Eingaben und ihre Übereinstimmung mit dem Bericht. Sie wiederholt keine Simulation, bestätigt keine weiteren Kriterien und erteilt keine Freigabe.
