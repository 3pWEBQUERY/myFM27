# Blick beim Zurücklaufen · 4BH

`Blick.patch` bezieht sich auf den Kandidaten 4BF. Er ändert ausschliesslich `PitchVision.cs` und fügt `KeeperRetreatLookTests.cs` hinzu. Die Anwendung auf einer separaten Kopie des Ausgangsstands wurde mit `git apply --check --whitespace=error-all` und einem byteweisen Vergleich geprüft.

**Beobachtung.** Bei Startwert 42, Heim 12, Gast 1, erkennt Torhüter 584 in Schritt 33158 den zentralen Dribbler. Zehn Schritte später läuft der Torhüter mit −29/+4 mm pro Schritt zum eigenen Tor. Er erwartet den Ball 13 320 mm vor sich und 1004 mm seitlich versetzt. Der Ball liegt real 13 870 mm vor ihm. 4BF übernimmt die Körperrichtung −913/+408 als Blickrichtung. Der bekannte Angreifer verschwindet aus dem Blick, der folgende Schuss bleibt acht Schritte ungesehen.

**Korrektur.** Beim Lauf zum eigenen Tor berücksichtigt der Torhüter einen kürzlich gesehenen gegnerischen Dribbler. Für die bestehende Prüfung der zentralen Gefahr zählt beim Torhüter die aus der letzten Sicht geschätzte Ballbahn. Die vorhandene seitliche Blickbewegung hält den Ball im Sichtfeld. Ein fälliger Rundblick bleibt erhalten. Feldspieler, Körperdrehung, Reaktionszeit, Reichweiten und sämtliche Schwellenwerte bleiben unverändert.

**Nachlauf.** Der ursprüngliche Verlauf stimmt mit der gespeicherten Prüfsumme von 4BF überein. In der Wiederholung bis Schritt 33185 unterscheiden sich die aufgezeichneten Torwartdaten erstmals in Schritt 33168. Der Körper zeigt unverändert in Richtung −913/+408. Der Blick +75/+997 erfasst den Ball. Der Schuss erfolgt in beiden Läufen in Schritt 33170 ab 16763/33997 mm. 4BF verzeichnet das Tor in Schritt 33185. Mit dem Patch greift Torhüter 584 in Schritt 33181 bei 3211/33992 mm ein.

**Prüfungen.** Auf 4BF schlagen zwei der sechs neuen Tests fehl. Mit der Korrektur bestehen alle sechs und 422 bestehende Prüfungen. Die beiden Spielfeldrichtungen, eine ungesehene Richtungsänderung, veraltete Erinnerung, eigener Ballbesitz, Stillstand, Vorwärtslauf und fälliger Rundblick sind abgedeckt. Eine einzelne Szene erlaubt keine Hochrechnung auf eine Saison. Es wurde keine Massenmessung ausgeführt.

Die Sichtwerte stehen in `Angriff.csv`. Die Spalte «Nächster Entscheid vor Schritt» zeigt den beim Eintritt in den jeweiligen Schritt geplanten Denkzeitpunkt. Die Protokolle sind `Rot.log`, `Gruen.log`, `Regression.log` und `Vergleich.log`. Der Auswahlfilter für die bestehende Regression steht in `Regression.filter`.
