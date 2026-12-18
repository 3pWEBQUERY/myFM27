# Eckballflug in 4G

[Zur Auswertung von 4H](README.md) · [Die sieben Tore aus Serie 1 von Team 12](../Runde-5/Tore-4G.md)

**Alle sieben Bälle sprangen vor der Annahme einmal auf.** Sechsmal lag der Ball unmittelbar vor dem Kontakt unter 1,10 m, einmal bei 1,352 m. Die zuvor in allen Fällen beobachteten 110 mm sind der Zustand nach der Ballannahme. Die sieben vollständigen Spielverläufe und die X/Y-Koordinaten vor der Annahme stimmen mit den Referenzen überein.

## Was die Verteidiger entscheiden

Bei allen sieben Ecken steht der hier verfolgte Feldspieler zum Start 1,15 m neben dem späteren Torschützen. Er sieht ihn und den Ball beim ersten Blick und weist sich ihm zu. In sechs Fällen beginnt der Schütze seinen Abfanglauf früher, in einem Fall gleichzeitig. «Abfangen» bezeichnet die Wahl des Abfangziels, auch wenn der Spieler es bis zur Annahme nicht erreicht. Die Zahlen nach + zählen Schritte von je 50 ms ab Ausführung.

| Startwert | Schütze / Bewacher | Erster Abfanglauf Schütze / Bewacher | Aufprall / Annahme | Höhe vor Kontakt | Bewacher zum Ball bei Annahme |
| ---: | --- | --- | --- | ---: | ---: |
| 42 | 602 / 7 | +25 / keiner | +37 / +39 | 627 mm | 2969 mm |
| 48 | 608 / 71 | +34 / +49 | +38 / +51 | 991 mm | 2906 mm |
| 54 | 606 / 117 | +23 / +29 | +40 / +43 | 979 mm | 2436 mm |
| 114 | 604 / 74 | +37 / +46 | +39 / +50 | 1352 mm | 2121 mm |
| 126 | 602 / 168 | +25 / +34 | +38 / +39 | 570 mm | 1655 mm |
| 138 | 607 / 275 | +21 / +21 | +38 / +39 | 439 mm | 3809 mm |
| 150 | 607 / 382 | +21 / +23 | +38 / +42 | 1077 mm | 2695 mm |

In 48 und 114 war jeweils Spieler 602 als ursprünglicher Empfänger vorgesehen. Den Ball nahm 608 bzw. 604 an. Bei 138 ist der ursprünglich nächste Verteidiger 275 im Annahmeschritt weiter weg als 271 mit 2680 mm Abstand. In den übrigen Fällen ist der anfänglich nächste Bewacher bei Annahme auch der dem Ball nächste verteidigende Feldspieler.

## Entscheidende Beobachtungen

- **42, +34.** Der Ball ist 4,743 m entfernt. Die Abfangsuche findet bis zum letzten untersuchten Schritt 46 keinen erreichbaren Punkt. Sie liefert dennoch den Endpunkt (8723, 12685) zurück, 23,434 m vom späteren Kontakt entfernt. Spieler 25 gilt am gestreuten Punkt nach einer 22 Schritte alten Sichtung als näher. Spieler 7 deckt weiter Spieler 602 anhand einer ebenfalls 22 Schritte alten Sichtung. Sein Zieltempo sinkt auf 18 mm je Schritt. Die Suche in `DecisionEngine.Intercept` (4G, Zeilen 102–124) prüft die obere Höhengrenze, bildet den Aufprall am Boden nicht ab und unterscheidet beim Rückgabewert keinen erfolglosen Suchlauf.
- **48 und 114, jeweils +37.** Der geschätzte Abfangpunkt liegt nach Streuung 433 bzw. 249 mm vom späteren Kontakt entfernt. In beiden Fällen sieht der Bewacher Spieler 64 näher an diesem Punkt. `ClosestTo` (Zeilen 139–152) berücksichtigt die wahrgenommenen Positionen. Spieler 64 deckt bei 48 einen anderen Gegner und verfolgt bei 114 eine eigene Flugprognose. Seine tatsächlichen Laufziele liegen in diesem Schritt 5486 bzw. 4857 mm vom Kontakt entfernt. Die Bewacher 71 und 74 bleiben zunächst in Deckung.
- **54, +29.** Der berechnete Punkt (3024, 34372) liegt 238 mm vom späteren Kontakt entfernt. Bei einer wahrgenommenen Höhe von 3938 mm beträgt die mögliche Streuung je Achse 2950 mm. Das Ziel nach dem gezogenen Versatz ist (488, 33436), 2608 mm vom Kontakt entfernt. Die nächste Entscheidung folgt erst bei +43 im Annahmeschritt.
- **126, +34.** Der anvisierte Punkt liegt nur 169 mm vom späteren Kontakt entfernt. Der Bewacher ist am Ende dieses Schritts noch 2153 mm von der Kontaktstelle entfernt. Bis +39 verkürzt sich sein Abstand auf 1655 mm. An der Zielgenauigkeit scheitert dieser Lauf nicht.
- **138, +21.** Beide starten ihren Abfanglauf gleichzeitig. Spieler 275 hat den Ball zuletzt bei +11 gesehen. Seine gespeicherte Höhe ist 3729 mm, tatsächlich sind es beim Blick 4535 mm. Sein Ziel (102741, 27359) liegt entgegen der Laufrichtung zum späteren Kontakt auf der Y-Achse. Bei +31 korrigiert er mit frischer Ballsichtung das Ziel auf (103234, 31305).
- **150, +34.** Spieler 382 kehrt den Blick um. Der letzte Ballkontakt im Sichtfeld liegt 22 Schritte zurück. Die geschätzte Balldistanz beträgt 15,985 m, die tatsächliche 9,011 m. Die gespeicherte Höhe ist 3843 statt 1732 mm. Spieler 389 gilt als näher am geschätzten Ziel. Spieler 382 wechselt vom Abfangen zurück zur Deckung mit Ziel (102490, 30589), 3240 mm vom späteren Kontakt entfernt.

Der tatsächliche Kontaktpunkt dient nur der nachträglichen Einordnung. Er ist dem Spieler bei der Entscheidung unbekannt. Die sieben Torfolgen erklären einzelne Entscheidungen. Sie messen keine allgemeine Torwahrscheinlichkeit.

## Messverfahren

Die Kontrollrechnung verwendet eine getrennte Kopie des Balls einschliesslich Drall und Flugzeit. In jedem Rechenschritt bewegt `BallPhysics.Step` die Kopie auf demselben Platzbelag. Der Vorzeichenwechsel der senkrechten Geschwindigkeit von negativ zu positiv markiert den Aufprall. Die Höhe nach diesem Rechenschritt und vor `Take` ist die Kontakthöhe. Anschliessend setzt `Take` die Höhe bei der Annahme auf 110 mm.

Die nachträgliche Auswertung benutzt die damalige Engine aus 4G. Die Entscheidungen werden mit den damaligen Sichtungen auf einem getrennten Zustand nachgerechnet. Die Ereignisse, Koordinaten, Sichtungen und Entscheidungszeitpunkte liegen im Ordner «Flug» der Prüfberichte.
