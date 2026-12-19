# 4CA · Eckbälle über mehrere Spieltage

**Zwei Mannschaften überschreiten weiter die Grenze.** Die erste Saison zählt bei 132 Partien je Modus 335 Tore. Team 9 kommt auf 4 von 22 Toren mit demselben schnellen Vollspannabschluss. Team 6 erzielt 7 von 40 nach direktem Aufbau und Abschluss mit der Innenseite. [Tore je Mannschaft](Liga.md) und [Aufzeichnungen für den Höchstwert](Beispiele.md) zeigen alle betreffenden Startwerte. Die Diagnosesaison schliesst den Stand aus.

## Erster Eckball einer Mannschaft ab dem zweiten Spieltag

| Beobachtung | 4BZ | 4CA |
| --- | ---: | ---: |
| Erste ausgeführte Ecken | 238 | 239 |
| Davon kurz ausgeführt | 48 | 115 |
| Alle ausgeführten Ecken | 1100 | 1085 |
| Davon als hohe Flanke | 668 | 608 |

Es zählt die Abgabe, auch wenn der vorgesehene Mitspieler den Ball verfehlt. Der Spielbericht erfasst alle zugesprochenen Ecken. Die beiden Zählungen können sich beispielsweise beim Abpfiff unterscheiden. Von 239 ersten Ecken führte in 101 Fällen ein Schütze mit gespeichertem Flankenziel aus. 90 dieser Ecken spielte er kurz. Das ist eine Beobachtung der Serie. Frühere Spielzüge können die aktuelle Situation verändert haben.

Bei der ersten Ecke berücksichtigt der Schütze das eigene letzte Flankenziel aus dem vorherigen Spiel. Er prüft die heutige Aufstellung und die aktuelle Deckung. Die Passanweisung bleibt verbindlich. Der kurze Weg muss offen sein. Die kurzfristige Abstimmung nach einem kurzen Zuspiel wird in der neuen Begegnung nicht fortgesetzt. Das Format der Erinnerung bleibt bei Version 1, solange keine solche Spieler-ID vorliegt. Version 2 ergänzt diese ID je Schütze.

## Kontrolle

- 4BZ und 4CA separat je 132 Mal mit den ursprünglichen Eingaben nachgespielt. Alle 264 Vereinszustände des neuen Stands mit den anvisierten Empfängern zum Zeitpunkt der Abgabe verglichen. Alle sechs Auftaktspiele und 30 Szenenreihen unverändert. Von 132 Spielen ändern sich 122, erstmals mit Startwert 49.
- 271/271 gezielte Tests und 2536/2536 .NET-Tests bestanden. 13/13 Tests der unabhängigen Musterrechnung bestanden. 239 Dateien statisch mit der Unity-CLI geprüft. Keine Fehler oder Warnungen. Der Unity-Editor auf dem Mac steht aus.
- [Erste zwölf Partien](Varianten.md) mit [364 erfolgreichen Seitenwechseln](Aktionen.md) gegenüber 127 in 4BP. Am Ende der Saison 11,0341 Schüsse, 4,3485 Ecken je Team und Spiel sowie 2,5379 Tore je Partie. 51 der 73 Prüfzeilen sind erfüllt. Eine kurze Reihe kann die übrigen Nachweise nicht erbringen.
- 200 Ausschnitte aus 103 Partien mit 32 200 Zuständen technisch bestätigt. Die Offline-Wiedergabe lief in Chromium in vier Fenstergrössen ohne externe Anfragen und ohne JavaScript-Fehler. Keine persönliche Bewertung abgegeben.

## Unabhängige Nachzählung

[4CA](Muster.md) enthält eine Saison. Für den [Vergleich mit 76 Saisons von 4BT](Vergleich-4BT.md) bleiben die Saisontorzahlen und die Häufigkeiten je Verein fest. Würden dessen Treffer ohne Zurücklegen neu auf seine Saisons verteilt, wären im Mittel 127,09388 von 912 Mannschaftssaisons über der Grenze. Beobachtet wurden 126. Dies erklärt, wieso ein einzelner geänderter Angriff keine ausreichende Lösung für die gesamte Serie ist. Die Rechnung verwendet keine anderen Grenzwerte und trifft keine Vorhersage für 4CA.

Im Projektordner lässt sich die [Rohmessung](Erste/run.json) unabhängig vom Editor mit dem [Bericht](Erste/report.json) abgleichen.

```bash
python3 -IB tools/MatchReview/Muster/TestRisiko.py
python3 -IB tools/MatchReview/Muster/Risiko.py docs/Abnahme-E1/Runde-66/Erste
```

Zur Kontrolle im Match-Labor «Spiel-111.flrp» aus diesem Ordner öffnen, Zielschritt 42442 einstellen und «Neu starten» wählen. Spieler 449 trifft bei Schritt 42575. Bei abweichendem Engine-Stand die zugehörige Fassung des Projekts verwenden.
