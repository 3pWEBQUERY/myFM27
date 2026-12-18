# Erste Abweichung bei Ballbesitz

Bei 16 der ersten 24 Ligaspiele ändert sich die gewählte Aktion. Bei 7 bleibt die Passart gleich und der Spieler wählt einen anderen Mitspieler. In einem Fall verschiebt sich die Abgabe.

Die Tabelle zeigt pro Partie den ersten erfassten Schritt mit unterschiedlichem Verlauf. Erfasst werden in den ersten 10 000 Schritten Entscheide am Ball und Schritte mit möglicher Abgabe. Vor der Abweichung müssen die laufende Prüfsumme der Spielzustände, Ballbesitzer, Positionen und Wartezeit übereinstimmen. Bewertungen allein ändern diese Prüfsumme nicht. Die vollständigen Verläufe einschliesslich aller Ereignisse stimmen für jede Version mit beiden Ausführungen im Labor überein.

Fuss und Lauf sind die besten Werte je Passart. Die Aktion ist die Wahl im angegebenen Schritt. Sie kann sich vor der Abgabe noch ändern.

| Startwert | Heim | Gast | Schritt | Spieler | 4AP | 4AQ | Fuss | Lauf |
| ---: | ---: | ---: | ---: | --- | --- | --- | ---: | ---: |
| 42 | 12 | 1 | 375 | Heim Nr. 9 | Laufpass Nr. 8 | Dribbling | 42 → 26 | 45 → 29 |
| 43 | 2 | 11 | 964 | Gast Nr. 11 | Dribbling | Laufpass Nr. 8 | 30 → 31 | 33 → 41 |
| 44 | 3 | 10 | 237 | Heim Nr. 7 | Fusspass Nr. 4 | Fusspass Nr. 5 | 27 → 44 | 22 → 7 |
| 45 | 4 | 9 | 175 | Gast Nr. 6 | Fusspass Nr. 2 | Fusspass Nr. 10 | 40 → 13 | 39 → 6 |
| 46 | 5 | 8 | 313 | Gast Nr. 10 | Laufpass Nr. 8 | Fusspass Nr. 11 | 61 → 32 | 65 → 25 |
| 47 | 6 | 7 | 350 | Heim Nr. 10 | Laufpass Nr. 11 | Halten | 22 → 20 | 38 → 27 |
| 48 | 2 | 12 | 1358 | Gast Nr. 9 | Dribbling | Laufpass Nr. 8 | 19 → 29 | 27 → 39 |
| 49 | 1 | 3 | 423 | Gast Nr. 6 | Fusspass Nr. 7 | Fusspass Nr. 2 | 76 → 74 | 73 → 60 |
| 50 | 11 | 4 | 1645 | Gast Nr. 5 | Fusspass Nr. 2 | Dribbling | 53 → 16 | 42 → 26 |
| 51 | 10 | 5 | 225 | Heim Nr. 10 | Schuss | Laufpass Nr. 11 | -5 → 46 | 1 → 55 |
| 52 | 9 | 6 | 303 | Heim Nr. 8 | Laufpass Nr. 11 | Fusspass Nr. 7 | 44 → 53 | 46 → 48 |
| 53 | 8 | 7 | 185 | Heim Nr. 8 | Laufpass Nr. 5 | Laufpass Nr. 7 | 69 → 35 | 71 → 42 |
| 54 | 12 | 3 | 748 | Gast Nr. 10 | Fusspass Nr. 11 | Fusspass Nr. 11 | 59 → 58 | -34 → -25 |
| 55 | 4 | 2 | 1213 | Heim Nr. 7 | Dribbling | Laufpass Nr. 2 | 28 → 31 | 30 → 37 |
| 56 | 5 | 1 | 456 | Gast Nr. 10 | Dribbling | Laufpass Nr. 11 | 29 → 38 | 38 → 44 |
| 57 | 6 | 11 | 260 | Heim Nr. 9 | Dribbling | Laufpass Nr. 8 | -11 → 38 | -5 → 42 |
| 58 | 7 | 10 | 1078 | Heim Nr. 7 | Fusspass Nr. 8 | Fusspass Nr. 6 | 46 → 40 | 38 → 38 |
| 59 | 8 | 9 | 628 | Gast Nr. 8 | Fusspass Nr. 10 | Laufpass Nr. 7 | 61 → 61 | 54 → 67 |
| 60 | 4 | 12 | 743 | Gast Nr. 7 | Laufpass Nr. 2 | Dribbling | 43 → 2 | 71 → 18 |
| 61 | 3 | 5 | 674 | Heim Nr. 7 | Laufpass Nr. 6 | Fusspass Nr. 9 | 53 → 53 | 68 → 47 |
| 62 | 2 | 6 | 87 | Heim Nr. 8 | Fusspass Nr. 7 | Dribbling | 51 → 45 | 44 → 44 |
| 63 | 1 | 7 | 864 | Heim Nr. 9 | Laufpass Nr. 8 | Laufpass Nr. 5 | 58 → 56 | 61 → 60 |
| 64 | 11 | 8 | 220 | Heim Nr. 11 | Fusspass Nr. 8 | Dribbling | 24 → 20 | 20 → 18 |
| 65 | 10 | 9 | 138 | Heim Nr. 8 | Laufpass Nr. 9 | Laufpass Nr. 7 | 29 → 57 | 31 → 59 |

## Drei Stellen im Match-Labor

Im Unity-Editor «Football Legacy → ME-82» öffnen und als Ausgangslage die ganze Partie wählen. Startwert, Heim-ID, Gast-ID und Zielschritt eingeben. Mit «Neu starten» springen und den Spieler wählen.

- **61 · Heim 3 · Gast 5 · Schritt 674.** Heim Nr. 7 bewertet den Laufpass mit 47 statt 68 Punkten. Der Fusspass bleibt bei 53. In Schritt 686 geht der Ball zu Nr. 9, die ihn in Schritt 716 annimmt. In 4AP rollte der Laufpass ins Aus.
- **53 · Heim 8 · Gast 7 · Schritt 185.** Heim Nr. 8 bevorzugt weiter einen Laufpass, wechselt aber von Nr. 5 zu Nr. 7. Gast Nr. 10 fängt den Ball gleich bei der Abgabe in Schritt 197 ab. Der frühere Pass kam bei Nr. 5 an.
- **54 · Heim 12 · Gast 3 · Schritt 748.** Gast Nr. 10 hat zunächst in beiden Versionen Nr. 11 als Ziel für einen Fusspass. Nur in 4AP spielt er sofort ab. In 4AQ folgt in Schritt 751 ein Laufpass.

Die beiden gezeichneten Beispiele wurden gezielt wegen der gegenläufigen Ergebnisse ausgewählt. Aus ihnen lässt sich keine Erfolgsquote ableiten. Die persönliche Sichtung der 200 Spielszenen bleibt offen.
