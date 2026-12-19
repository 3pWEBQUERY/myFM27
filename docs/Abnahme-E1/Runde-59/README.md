# 4BT · Was der Torhüter in der Hand hält

**Paket 4 bleibt gesperrt. 69 von 73 Prüfzeilen sind erfüllt.** Drei Grenzwerte sind verfehlt, die persönliche Sichtprüfung ist offen. Die automatische Nachzählung ergibt in 10 032 Ligaspielen pro Modus je 26 413 Tore ohne eine Abweichung zwischen den Verläufen. Die Messung gilt für die Fassung mit Code-Commit `a218224`.

| Offene Prüfung | Soll | 4BS | 4BT |
| --- | ---: | ---: | ---: |
| Schüsse je Mannschaft und Spiel | 11–14 | 10,848 | 10,840 |
| Ecken je Mannschaft und Spiel | 4,5–5,5 | 4,383 | 4,397 |
| Höchster Anteil eines Angriffsmusters | höchstens 15 % | 33,33 % | 27,78 % |
| Persönlich bewertete Szenen | 200, davon höchstens 4 unplausibel | 0 | 0 |

## Was sich auf dem Feld geändert hat

In der [Nachstellung von Partie 56 aus 4BS](../Runde-58/Klaerung.md) lief die Spitze auf den Torhüter zu, obwohl sie den gefangenen Ball sehen konnte. Erkennt sie den Handbesitz, kehrt sie jetzt in die Deckung zurück. Dabei gelten die bisherigen Bremswege. Bei einem freien Ball oder einer Ballführung am Fuss bleibt Pressing möglich. Im isolierten Vergleich derselben Ausgangslage steigt der kleinste Abstand von 0,600 auf 2,541 m. Der tatsächliche Kontaktabstand wird weiterhin durch die Bewegung bestimmt.

Ein zweiter Fehler betraf den anschliessenden Abpraller. Auf der Flugbahn konnte ein Ball in 448 mm Höhe bereits auf die Breite des Oberkörpers treffen. Bei der Berechnung des ersten Kontakts müssen jetzt Höhe und Abstand gleichzeitig zur Körperzone passen. Im Nachspiel liegt dieser Punkt bei 490 mm. 14 Fälle prüfen den Handbesitz, weitere 14 die Kontakthöhe.

Die Ligaserien von 4BS und 4BT verwenden dieselben 10 032 Paarungen, Startwerte und Spieldaten. 9915 Vollverläufe haben sich zwischen den beiden Fassungen geändert. Ein unveränderter Startwert reproduziert eine bestimmte Szene nur mit dem zugehörigen Build. Innerhalb von 4BT stimmen alle 132 Partien des ersten Laufs mit drei Threads und des vollständigen Laufs mit vier Threads überein.

## Warum die Musterprüfung scheitert

In 126 von 912 Mannschaftssaisons ist mindestens ein Muster zu häufig. Den höchsten Anteil hat Team 4 in Saison 74 mit 5 von 18 Toren aus schnellem, direktem Aufbau über das mittlere Drittel der Platzbreite und Abschluss mit der Innenseite. Die [Einstiegspunkte der Nachspiele](Beispiele.md) führen im Match-Labor direkt zu den Abschlüssen.

- Team 2 erzielt in Saison 2 und 28 je [sechs Tore mit sechs verschiedenen Mustern](Einzeltore.md). Für jedes einzelne Tor gilt 1/6 = 16,67 %. Diese zwei Saisons verfehlen die vorab vereinbarte Grenze auch ohne eine Wiederholung. Die 124 anderen Überschreitungen enthalten echte Mehrfachzählungen desselben Musters.
- In [91 der 124 Fälle mit Wiederholungen](Spielgrenzen.md) liegen die Treffer der auffälligen Muster ausschliesslich in verschiedenen Partien. In den übrigen 33 kommt mindestens ein solches Muster im selben Spiel mehrfach vor. Eine Erinnerung innerhalb einer einzelnen Begegnung erfasst diese Wiederholungen nicht. Die unabhängigen Startbedingungen des Labors bleiben unverändert.
- Bei [unveränderter Torfolge](Technik.md) würden selbst bei beliebiger Auswahl der vier Schussarten, davon drei beim Strafstoss, mindestens vier Fälle über 15 % bleiben. Bei festgelegter Kontakthöhe sind es mindestens 23. Diese Untergrenzen gelten für die gemessenen Tore. Sie treffen keine Vorhersage über einen anderen Build.

## Was bestanden ist

Die Anteile der Heimsiege, Unentschieden, Auswärtssiege und torlosen Spiele liegen mit 42,77 %, 24,47 %, 32,76 % und 7,57 % in den Korridoren. Bei den ersten zwölf Ligapartien gelangen 316 Seitenwechsel gegenüber 127 in 4BP. Die mittlere Dauer bis zum Aufbaupass bei Überzahl stieg von 1,156 auf 1,303 Sekunden. Die Veränderungen der Spielsituationen sind im [Vergleich der Pässe](Aktionen.md) aufgeschlüsselt.

Alle 30 Szenen mit je 100 Versuchen bestanden. Dazu kamen 500 gesonderte Stärkespiele, 51 Attributreihen, neun Anweisungen, 100 Pressingpaare und 27 Taktiken mit je 100 Spielen. Die höchste Siegquote der Taktiksuche beträgt 54 %. Die Rechnergebnisse aus den verschiedenen Builds werden getrennt beurteilt.

## Prüfung auf dem Mac

Die [Anleitung zum Match-Labor](../../../README.md) enthält den Terminalbefehl und die acht Tore der Referenzpartie mit Startwert 42, Heim-ID 1 und Gast-ID 2. Das Ergebnis ist 6:2 bei 113 840 Schritten und 32 493 Ereignissen. Das ist eine andere Paarung als beim Startwert 42 in der Ligaserie.

Auf Linux bestanden die 2417 .NET-Tests im Projekt, beim Commit und im entpackten Quellarchiv. Die statische Unity-Prüfung erfasste 237 Dateien ohne Befund. Die Unity-EditMode-Tests und der Gerätevergleich auf Apple Silicon sind für 4BT noch offen. [Sichtung.html im Prüfarchiv](../../../tools/MatchReview/README.md) zeigt 200 technisch überprüfte Szenen aus 196 Partien. 32 200 Zustände und 708 400 Spielerpositionen wurden abgeglichen. Die technischen Tests mit künstlichen Eingaben liefern keine persönlichen Bewertungen.

### Berichte

- [Laborbericht mit allen 73 Prüfzeilen](Labor.md)
- [Direkter Vergleich von 4BP, 4BS und 4BT](Vergleich.md)
- [Unabhängige Nachzählung](Kontrolle.md)
- [Wiederholte Angriffe in derselben Partie und in verschiedenen Partien](Paare.md)
