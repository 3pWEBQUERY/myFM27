# Erste abweichende Wahl bei einer Flankenoption

Die ersten 24 Paarungen ab 42 sind eine feste Stichprobe für den 2D-Debugger. Für jeden vollständigen Spielverlauf wird die Prüfsumme des Labors abgeglichen. Pro Partie zeigt die Tabelle die erste erfasste Entscheidung mit unterschiedlicher Aktion, Zielperson oder Zielkoordinate bei einer bewerteten Flanke. Die Werte der übrigen acht Optionen und die zuletzt gesehene Ballposition stimmen bis einschliesslich dieses Entscheids überein.

| Startwert | Heim | Gast | Schritt | Spieler | 4AO | 4AP | Wert Flanke 4AO → 4AP |
| ---: | ---: | ---: | ---: | --- | --- | --- | ---: |
| 42 | 12 | 1 | 5611 | Heim Nr. 9 | Flanke Nr. 11 | Flanke Nr. 10 | 96 → 84 |
| 43 | 2 | 11 | 1386 | Gast Nr. 6 | Flanke Nr. 11 | Fusspass Nr. 10 | 100 → 81 |
| 44 | 3 | 10 | 7210 | Heim Nr. 9 | Flanke Nr. 10 | Laufpass Nr. 7 | 70 → 56 |
| 45 | 4 | 9 | 12333 | Heim Nr. 6 | Flanke Nr. 10 | Flanke Nr. 11 | 110 → 94 |
| 46 | 5 | 8 | 11365 | Gast Nr. 7 | Flanke Nr. 9 | Laufpass Nr. 9 | 79 → 59 |
| 47 | 6 | 7 | 56133 | Gast Nr. 6 | Flanke Nr. 10 | Flanke Nr. 11 | 83 → 77 |
| 48 | 2 | 12 | 10670 | Heim Nr. 7 | Flanke Nr. 11 | Flanke Nr. 10 | 94 → 83 |
| 49 | 1 | 3 | 13686 | Heim Nr. 11 | Flanke Nr. 10 | Laufpass Nr. 9 | 50 → 30 |
| 50 | 11 | 4 | 89129 | Heim Nr. 20 | Flanke Nr. 9 | Flanke Nr. 11 | 85 → 77 |
| 51 | 10 | 5 | 26249 | Heim Nr. 9 | Flanke Nr. 11 | Flanke Nr. 10 | 88 → 68 |
| 52 | 9 | 6 | 42369 | Gast Nr. 8 | Flanke Nr. 11 | Halten | 59 → 34 |
| 53 | 8 | 7 | 67491 | Heim Nr. 6 | Flanke Nr. 11 | Fusspass Nr. 7 | 79 → 71 |
| 54 | 12 | 3 | 106327 | Gast Nr. 8 | Flanke Nr. 21 | Dribbling | 87 → 71 |
| 55 | 4 | 2 | 6947 | Heim Nr. 9 | Flanke Nr. 11 | Flanke Nr. 10 | 88 → 87 |
| 56 | 5 | 1 | 29421 | Gast Nr. 7 | Flanke Nr. 11 | Fusspass Nr. 9 | 80 → 70 |
| 57 | 6 | 11 | 15613 | Gast Nr. 6 | Flanke Nr. 8 | Flanke Nr. 7 | 92 → 86 |
| 58 | 7 | 10 | 609 | Gast Nr. 7 | Flanke Nr. 10 | Flanke Nr. 11 | 83 → 77 |
| 59 | 8 | 9 | 19307 | Heim Nr. 7 | Flanke Nr. 10 | Flanke Nr. 11 | 94 → 86 |
| 60 | 4 | 12 | 13585 | Gast Nr. 10 | Flanke Nr. 11 | Halten | 68 → 41 |
| 61 | 3 | 5 | 7436 | Gast Nr. 9 | Flanke Nr. 11 | Fusspass Nr. 11 | 89 → 84 |
| 62 | 2 | 6 | 34092 | Heim Nr. 7 | Flanke Nr. 11 | Flanke Nr. 10 | 88 → 87 |
| 63 | 1 | 7 | 2873 | Gast Nr. 10 | Flanke Nr. 11 | Dribbling | 36 → 19 |
| 64 | 11 | 8 | 3512 | Heim Nr. 7 | Flanke Nr. 10 | Fusspass Nr. 6 | 82 → 72 |
| 65 | 10 | 9 | 2121 | Gast Nr. 7 | Flanke Nr. 10 | Flanke Nr. 11 | 96 → 90 |

In 12 Fällen bleibt es bei einer Flanke mit geändertem Ziel. In den übrigen 12 Fällen gewinnt eine andere Aktion. Der Entschluss kann sich bis zum tatsächlichen Abspiel noch ändern. Alle späteren Aktionen derselben Partie sind vom bisherigen Verlauf abhängig.

## Zwei Szenen im Match-Labor

Im Unity-Editor «Football Legacy → ME-82» öffnen. Als Ausgangslage die ganze Partie wählen, Startwert, Heim-ID, Gast-ID und Zielschritt eingeben. «Neu starten» und im pausierten Bild den genannten Spieler wählen.

- **Startwert 43, Heim 2, Gast 11, Schritt 1386.** Gast Nr. 6 spielt in 4AP einen Fusspass zu Nr. 10. Mit 82 Punkten liegt dieser knapp vor der Flanke mit 81. In 4AO führte die Flanke mit 100 Punkten. Sie war für Nr. 11 gedacht und erreichte ebenfalls Nr. 10. Beide Abgaben erfolgen in Schritt 1397.
- **Startwert 44, Heim 3, Gast 10, Schritt 7210.** Heim Nr. 9 bewertet den Laufpass zu Nr. 7 in beiden Fällen mit 69 Punkten. Der Flankenwert sinkt von 70 auf 56. Beide Abgaben erfolgen in Schritt 7222. Nr. 7 nimmt den Laufpass in Schritt 7226 an. 13 Schritte später gewinnt Gast Nr. 5 den Zweikampf. Die frühere Flanke erreicht Gast Nr. 3 in Schritt 7250.

Die Beispiele dienen der technischen Wiedergabe. Die persönliche Beurteilung der 200 Spielszenen bleibt offen.
