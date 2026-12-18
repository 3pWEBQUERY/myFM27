# Schnelle Angriffe durch die Mitte mit Abschluss per Innenseite

Untersucht sind genau die Mannschaftssaisons von 4AW, in denen das Muster `None/direkt/1/schnell/Placed` über 15 % der Saisontore ausmacht. Der Start erfolgt im mittleren Drittel der Platzbreite. Die Einteilung sagt nichts über die Richtung jedes einzelnen Laufwegs aus. Das Muster umfasst null oder einen Pass und dauert weniger als sieben Sekunden.

Die 214 Tore verteilen sich auf 192 Spiele und 50 Mannschaftssaisons. Alle Partien wurden erneut vollständig simuliert. Die Verlaufsprüfsummen stimmen für jede Partie mit den beiden gespeicherten Modi überein. Die Tore stimmen einzeln mit den Startwerten in «Muster.csv» überein.

| Beobachtung | Tore |
| --- | ---: |
| Eigener Ballgewinn ohne anschliessende Unterbrechung bis zum Schuss | 214 von 214 |
| Eigener Ballgewinn höchstens 20 m vor der gegnerischen Torlinie | 151 von 214 |
| Kein eigener Pass seit dem Ballgewinn | 140 von 214 |
| Schuss binnen einer Sekunde ohne eigenen Pass seit dem Ballgewinn | 87 von 214 |
| Mindestens ein früherer eigener Schuss nach der letzten Eroberung oder Spielfortsetzung | 5 von 214 |

Der Median des Abstands zur gegnerischen Torlinie beim erfassten eigenen Ballgewinn beträgt 13,19 m. Für die Abschlüsse ohne Pass vergehen im Median 0,70 Sekunden seit diesem Ballgewinn.

Die Zeilen können sich überschneiden. Die Zeit wird in festen Schritten von 50 ms gemessen. Für die Ballgewinnposition gilt die aufgezeichnete Spielerposition. Gezählt werden Pässe ab der letzten Rückeroberung, unabhängig davon, ob sie den Adressaten erreichen. Die Übersicht erfasst nur Treffer aus dem auffälligen Muster. Sie misst weder die Erfolgsquote aller Angriffe noch die Qualität der jeweils verfügbaren Alternativen.

## Einstieg in die ersten fünf Treffer

Im 4AW-Match-Labor «Ganze Partie» wählen. Der Einstieg liegt vier Sekunden vor dem Abschluss. Die Reihenfolge entspricht Saison, Vereins-ID und Spielplan.

| Startwert | Heim | Gast | Zielschritt | Ballgewinn | Schuss | Tor | Pässe |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 181 | 1 | 3 | 89635 | 89662 | 89715 | 89726 | 1 |
| 202 | 9 | 1 | 93564 | 93626 | 93644 | 93657 | 0 |
| 215 | 1 | 2 | 96501 | 96569 | 96581 | 96597 | 0 |
| 220 | 4 | 1 | 8101 | 8170 | 8181 | 8194 | 0 |
| 220 | 4 | 1 | 64281 | 64350 | 64361 | 64370 | 0 |
