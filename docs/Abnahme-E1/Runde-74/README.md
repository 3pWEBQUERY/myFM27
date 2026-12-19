# 4CI · Freier Pass trotz drohendem Zweikampf

**Keine Freigabe.** 341 Tore in 132 Partien je Modus, 11,5189 Schüsse und 4,5152 Ecken je Mannschaft, 51/73 Kriterien erfüllt. Die [vier Überschreitungen](Liga.md) bleiben bei 2/11, 5/28 und zweimal 3/17. [Elf Wiederholungen](Alle.md) enthalten die 13 Treffer.

## Wirkung der Laufprüfung

Die Gefahr durch einen späteren Zweikampf senkt die Bewertung des Dribblings. Die Gefahr bei der Ballannahme geht weiterhin in den Klärungsentscheid ein. Wenn ein sofortiges Abspiel schon die beste Option ist, erhöht die spätere Gefahr auf dem geplanten Dribbelweg den Wert der Klärung nicht. Eine zusätzliche Zufallsziehung entfällt.

Der neue Test scheiterte vor der Korrektur in einer der beiden Richtungen. Jetzt wählt der Verteidiger in beiden Richtungen den freien Mitspieler. Ohne Ausweg und bei sichtbarem Anlaufen bleibt die Klärung bevorzugt. 236/236 gezielte, 2666/2666 .NET-Tests im vollständigen Lauf in 1,0385 Minuten und alle 30 Szenenreihen mit je 100 Versuchen bestanden. Die statische Unity-Prüfung meldet bei 243 Dateien keine Fehler. 200 Szenen technisch abgespielt, persönliche Beurteilung 0/200.

Die [Aufzeichnung 158](Spiel-158.flrp) bei Schritt 65740 öffnen. Spieler 541 bewertet in Schritt 65807 das Dribbling mit 11 statt 19 in 4CG. Die Bewertung für Klären liegt bei 30 statt 46 in 4CH. Der Laufpass zu 549 gelingt. Der Verlauf ist einschliesslich der Prüfsumme wieder derselbe wie in 4CG. Alle 132 Ligaverläufe, Vereinszustände und 30 Szenenreihen entsprechen 4CG. Die isolierten Tests belegen die Wirkung ohne Ausweg. Die erste Ligasaison belegt keine zusätzliche Veränderung gegenüber 4CG.

## Grenzen einer anderen Schusswahl

Das [Werkzeug](../../../tools/MatchReview/Muster/README.md) prüft die Eingaben und bestimmt zusätzlich, welche Überschreitungen rechnerisch verbleiben, wenn man bei festem Aufbau und gleicher Torzahl die drei Fussabschlüsse frei verteilen könnte. Feste Kopfbälle und Tore ohne Schuss bleiben unverändert. Die Auswertung hat keine Verbindung zur Entscheidungslogik und ändert kein Testergebnis. 27/27 Python-Tests einschliesslich vollständiger Aufteilung kleiner Fälle bis 40 Tore bestanden.

| Lauf | Beobachtet | Davon auch bei freier Wahl der Fussabschlüsse über 15 % |
| --- | ---: | ---: |
| [4BT](4BT.md) | 126/912 | 23 |
| [4CE](4CE.md) | 2/36 | 0 |
| [4CF](4CF.md) | 7/36 | 1 |
| [4CG](4CG.md) | 4/12 | 0 |
| [4CH](4CH.md) | 4/12 | 0 |
| [4CI](Muster.md) | 4/12 | 0 |

Bei 4BT bleiben mindestens 37 Tore über dem jeweiligen Limit. 24 sind Kopfbälle. Zwei Mannschaften erzielten insgesamt je sechs Tore. Bei 4CF fallen in [Spiel 175](../Runde-71/Spiel-175.flrp) und [Spiel 287](../Runde-71/Spiel-287.flrp) nach Einwürfen zwei Flanken direkt ins Tor. Diese Tore haben keine zugeordnete Schussart. Torwartlauf und Sicht werden in 4CJ untersucht. Die Grenzen gelten für die ausgewerteten Verläufe. Andere Spielentscheidungen können neue Verläufe erzeugen.
