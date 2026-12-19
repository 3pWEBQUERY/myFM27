# 4CE · Eingespieltheit und Teamwork

**Keine Freigabe.** Die ersten zwei Saisons erfüllen F3 mit höchstens 3/21 und 3/20. In der dritten Saison wiederholt Team 10 einen schnellen Angriff aus der Mitte mit platziertem Abschluss siebenmal bei 32 Toren. Team 2 trifft zweimal bei zwölf Toren nach demselben Muster. Die [neun Tore](Beispiele.md) lassen sich über «Aufzeichnung öffnen …» im Match-Labor prüfen.

## ME-17

- Die Einsatzuhr berücksichtigt nur gemeinsame Zeit auf dem Platz bis zum Wechsel, Platzverweis oder Ende des Feldspiels. Sie führt Minuten pro Formation und Spielerpaar nach Personen-ID bis zu 540 Minuten. Die Vertrautheit mit der Formation zählt bis 270 Minuten. Saisonbeginn, fehlende gemeinsame Minuten oder unbekannte Partner ergeben keinen Bonus. Die beiden Teamwork-Werte begrenzen die Abstimmung.
- Bei einem kurzen seitlichen Zuspiel kann der Passgeber nachrücken. Die Rückgabe in den Lauf konkurriert nach einer kontrollierten Annahme höchstens drei Sekunden lang mit den übrigen Optionen. Ein Blick auf den freien Lauf ist nötig. Im Beispiel [48](Spiel-48.flrp) spielen 601 und 600 ab Schritt 15732 einen Doppelpass mit 4,954 m Raumgewinn.
- Ein Verteidiger darf die Deckung übergeben, wenn ein sichtbarer Mitspieler näher und auf der Torseite steht und den Läufer jetzt und in vier Schritten innerhalb von 1,75 m deckt. Eine weitere freie Zuordnung muss zur Rolle passen.
- Die taktische Erinnerung in Version 3 speichert bis zu 25 nach ID sortierte Spieler mit je drei Minutenzählern und einer gemeinsamen Zeit pro Paar. Alte Versionen 1 und 2 beginnen ohne Minuten. Das Aufnahmeformat FLRP bleibt bei Version 2. Die unabhängige Nachzählung prüft auch die neuen Grenzen und Querverweise.

## Messung

- 2630/2630 .NET-Tests in 1,8282 Minuten, 20/20 Python-Tests. Die statische Unity-Prüfung und alle 30 Szenenreihen mit je 100 Versuchen bestanden. Der Unity-Editor und der Mac-Build sind hier nicht geprüft.
- Die [Kontrollspiele](Minuten.md) ohne Vorgeschichte bleiben in 132/132 Fällen identisch zu 4CD. In der Liga bleiben die ersten sechs Begegnungen gleich. Alle übrigen 126 ändern sich. [4CD](Kombinationen-4CD.md) und [4CE](Kombinationen-4CE.md) zeigen 6124 bzw. 7352 kurze Rückspiele mit mindestens drei Metern Raumgewinn. Weiter gedeckte Gegenspieler nach sichtbarem Wechsel nehmen von 49 098 auf 50 510 zu. Die Zählung isoliert die Wirkung einzelner Regeln nicht.
- [Drei Saisons](Verlauf.md) mit 396 Partien pro Modus ergeben 1107 Tore und 53/73 erfüllte Kriterien. Alle Verläufe beider Modi und die getrennt gestarteten Saisonläufe stimmen überein. Schüsse je Team liegen bei 11,1629, Ecken bei 4,4217. [F3](Serie-Muster.md) scheitert in 2/36 Mannschaftssaisons, zuvor in 6/36. Der [Ligavergleich](Liga.md) ist eine Diagnose. Ein erneuter Gesamtlauf über 10 032 Partien je Modus ist nach dem ersten definitiven Verstoss ausgeschlossen.
- [Auftakt](Auftakt.md), [Aktionen](Aktionen.md), [Varianten](Varianten.md), [erster Lauf](Erste/report.json) und [Serienbericht](Serie/report.json) dokumentieren die Stichproben. 200 Szenen wurden technisch abgespielt. Persönliche Urteile liegen für 0/200 vor.

## Offener Befund

Bei [63](Spiel-63.flrp) nimmt Spieler 337 das Zuspiel von 343 bei Schritt 6867 an. In Schritt 6880 wählt er die Rückgabe in den Lauf. Die Vorbereitung verzögert das Abspiel trotz freier Bahn ab 6882. Er dribbelt später und spielt einen anderen Mitspieler an. Zudem muss der Empfänger den ursprünglichen Passgeber aus seiner eigenen Sicht erkennen können. Beides wird in 4CF separat geprüft.
