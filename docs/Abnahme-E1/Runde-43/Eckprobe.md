# Eckprobe bei gleicher Ausgangslage

Die Probe umfasst 2 376 Versuchspaare. In allen Paaren stimmen die Prüfsummen der 490 Vorbereitungsschritte bis unmittelbar vor dem Eckball überein. 4AU ändert in 792 Fällen das seitliche Ziel. Bei den übrigen 1 584 Ecken bleibt es gleich. Die Tiefe des Ziels ist in jeder Paarung unverändert.

## Wenn der Schütze im Strafraum fehlt

Bei einer unbesetzten Spur spiegelt 4AU den seitlichen Vorhalt an der Grenze zur nächsten besetzten Spur. Die Grenze liegt 2,75 m vom Mitspieler entfernt. Der Eckball wird höchstens bis auf dessen Breite verlegt. In der folgenden Tabelle zählen nur die 792 Hereingaben mit verändertem Ziel.

| Messwert | 4AT | 4AU |
| --- | ---: | ---: |
| Mittlerer Querabstand zum nächsten Mitspieler | 4,239 m | 1,261 m |
| Flanke erreicht einen Mitspieler | 200 | 194 |
| Davon beim vorgesehenen Mitspieler | 102 | 100 |
| Eigener Abschluss | 130 | 122 |
| Eigener Kopfballabschluss | 125 | 114 |
| Eigenes Tor | 17 | 19 |

Ein kürzerer Weg in der Breite garantiert weder einen Ballkontakt noch einen Abschluss. Die Werte messen die beabsichtigte Breite vor der Ausführungsstreuung. Auch ein Verteidiger in der besetzten Spur kann die Hereingabe erreichen.

## Alle Versuche

| Gruppe | Versuche je Build | Flanke zum Mitspieler | Eigener Abschluss | Kopfballabschluss | Tor |
| --- | ---: | ---: | ---: | ---: | ---: |
| Schütze auf Platz 7 | 792 | 182 → 177 | 124 → 126 | 116 → 115 | 27 → 28 |
| Schütze auf Platz 8 | 792 | 193 → 209 | 134 → 141 | 124 → 133 | 16 → 19 |
| Schütze auf Platz 9 | 792 | 188 → 171 | 130 → 113 | 127 → 108 | 21 → 19 |
| Ziel geändert | 792 | 200 → 194 | 130 → 122 | 125 → 114 | 17 → 19 |
| Ziel gleich | 1 584 | 363 → 363 | 258 → 258 | 242 → 242 | 47 → 47 |
| Gesamt | 2 376 | 563 → 557 | 388 → 380 | 367 → 356 | 64 → 66 |

Die Pfeile zeigen den Wechsel von 4AT auf 4AU. Bei gleicher Zielbreite stimmen alle 1 584 Prüfsummen bis zum Ende des beobachteten Angriffs überein.

### Was nach dem Ballgewinn des Gegners passiert

Die längere Kontrolle bis zum nächsten Unterbruch oder bis zehn Sekunden nach dem Eckball liefert bei unveränderter Zielbreite 1 583 von 1 584 identische Verläufe. Der einzelne Unterschied betrifft den Startwert 286, Heim 1 gegen Gast 4. Der Heimspieler auf Platz 9 führt die Ecke in Schritt 491 aus. Der Gegner gewinnt den Ball in Schritt 529. Beim nächsten Schuss in Schritt 644 kommt in 4AT die Innenseite zum Einsatz, in 4AU der Vollspann. Dieser Abschluss zählt in keiner der beiden Fassungen zur Ecke. Beide Versuche verwenden den vollständigen jeweiligen Build.

## Versuchsplan und Grenzen

- Die 396 Ligapaarungen der Hauptreihe ab Startwert 42 liefern die Kader und Startwerte. Je Paarung führt jedes Team in einem frischen Match je eine Ecke mit den drei Feldspielern auf den Plätzen 7, 8 und 9 aus. Die Platznummern beginnen bei 0 für den Torwart. Die gewählten drei Plätze besetzen normalerweise drei benachbarte Spuren vor dem Tor.
- Die Heimseite führt bei geradem Startwert von der Seitenlinie bei 0 m aus, sonst von der gegenüberliegenden Seite bei 68 m. Für Gäste gilt die umgekehrte Zuordnung. Die drei Schützen verwenden je Seite dieselbe Folge von Zufallszahlen bis zur Zielwahl. Die Versuche sind daher voneinander abhängig. Die Ergebnisse gehören ausschliesslich zur Eckprobe und gehen in keine Ligawertung ein.
- Die Simulation beginnt mit dem Schützen an der Eckfahne. Sie berechnet die Aufstellung und die anschliessende Flugbahn. Beim Abspiel in Schritt 491 erfasst die Probe das geplante Ziel, die Kennnummer des vorgesehenen Mitspielers und den Abstand in der Breite zum nächsten eigenen Feldspieler im Strafraum.
- Bis zum nächsten Unterbruch, dem ersten protokollierten gegnerischen Ballgewinn oder dem Ablauf von zehn Sekunden zählt jede Spalte höchstens einmal je Versuch. Als angekommene Flanke gilt der im Matchbericht bestätigte Kontakt eines Mitspielers. Eine spätere Ablage oder ein Nachschuss kann ebenfalls zum Tor führen.
- Die beiden CSV-Dateien enthalten alle Messungen. Längen sind in Millimetern angegeben. «Vorbereitung», «Angriff» und «Verlauf» prüfen die Bewegung, Entscheidungen, Ballzustände, Zufallszustände und Ereignisse vor der Ausführung, am Ende des Angriffs und am Ende der längeren Kontrolle. «Build» bezeichnet die SHA-256-Prüfsumme der Simulationsdatei.
