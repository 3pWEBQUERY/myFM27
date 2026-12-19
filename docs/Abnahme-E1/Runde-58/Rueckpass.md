# Spiel 160 · Wie der Laufpass abgefangen wurde

Die Partie mit Heim 5 und Gast 2 endet 3:1. Die gespeicherte Prüfkennung des Laborlaufs stimmt mit der Nachstellung überein. Dieses Beispiel dokumentiert einen misslungenen Rückpass unter Druck.

| Schritt | Beobachtung |
| ---: | --- |
| 21499 | Spieler 70 gewinnt den Ball im Zweikampf. |
| 21500 | Er plant einen flachen Pass nach vorne zu Spieler 77. |
| 21512 | Der Passweg ist zugestellt. |
| 21514 | Spieler 70 wählt unter Druck den Laufpass zu Spieler 69. Das Ziel liegt im eigenen Strafraum. Spieler 236 ist zu diesem Zeitpunkt sichtbar. |
| 21522 | Bei der Abgabe korrigiert der Passgeber das Ziel auf X 90,818 m und Y 34,076 m. Spieler 69 hat seine letzte Entscheidung bei Schritt 21519 getroffen. |
| 21535 | Der nächste Blick von Spieler 69 fällt auf den ankommenden Ball. Der Abstand zum Ball beträgt nach dem Schritt 1,752 m. |
| 21536 | Der Abstand sinkt auf 1,617 m, anschliessend entfernt sich der Ball wieder. |
| 21550 | Spieler 236 kontrolliert den Pass und schiesst zwölf Schritte später. |

Der Passgeber hatte den Gegner gesehen. Das Zuspiel erreicht den Empfänger nach dessen Richtungswechsel nicht. Aus diesem einzelnen Fehlpass ergibt sich kein Nachweis für eine Regelverletzung. Der Fall bleibt in der Musterzählung enthalten.

Der Quelltext des Nachspiels steht in «Pass/Program.cs» im Prüfarchiv. Die Positionen im Protokoll sind Millimeter, die Geschwindigkeiten Millimeter pro 50 ms. Die Spalten zum Passziel sind Einschätzungen während der Vorbereitung. Der tatsächlich überquerte Torpunkt ist im Nachspiel der vier Treffer dokumentiert.
