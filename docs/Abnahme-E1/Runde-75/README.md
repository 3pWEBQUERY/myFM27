# 4CJ · Tiefe Flanken verfolgen und abfangen

**Keine Freigabe nach ME-07 und ME-83.** Die [drei Saisons](Verlauf.md) umfassen je 396 Begegnungen im Voll- und Schnelllauf. Alle Verläufe sind zwischen den Modi identisch. Schon die [erste Saison](Liga.md) schliesst diesen Stand aus. Das Labor zählt über drei Saisons 55 von 73 Kriterien als erfüllt, sechs als verfehlt und zwölf als offen. [Vollständiger Diagnosebericht](Bericht.md).

| Prüfung | Ergebnis | Vorgabe |
| --- | ---: | ---: |
| Tore pro Spiel | 2,6288 | 2,6–3 |
| Schüsse pro Team und Spiel | 11,1465 | 11–14 |
| Ecken pro Team und Spiel | 4,4937 | 4,5–5,5 |
| Heimsiege | 41,67 % | 42–46 % |
| Auswärtssiege | 33,08 % | 28–33 % |
| Tore nach der Pause | 57,54 % | 53–57 % |
| Höchster Musteranteil | 5/17 = 29,41 % | höchstens 15 % in jeder Mannschaftssaison |
| Ligapartien je Modus | 396 | mindestens 10 000 |

Der erste Durchgang ist Teil der 396 Begegnungen. Der zusätzliche separate Lauf reproduziert seine 132 Spielverläufe, Aufstellungen und Vereinszustände sowie die 30 Szenenreihen. 3559 Ecken liegen fünf unter der Untergrenze dieser Stichprobe. Der Mittelwert wird vor der Auswertung nicht gerundet. Die Stichprobe erlaubt keinen Schluss auf den Ausgang einer vollständigen Messung bei den Mittelwerten. Bereits abgeschlossene Mannschaftssaisons über 15 % bleiben jedoch disqualifizierend.

## ME-10, ME-40 und ME-41

Die [Torwartprüfung](Torwart.md) verfolgt zwei direkte Flankentore von 4CF. Bei einer flachen Flanke zählt für das Laufziel die Flugzeit bis zur Position des Torwarts. Sein Blick folgt auch beim Rückwärtslaufen einem bekannten, auf das Tor zulaufenden Ball. Ein ungesehener Richtungswechsel, eine abgelaufene Beobachtung oder ein vorbeilaufender Ball liefern keinen neuen Hinweis. Die Höhe der ersten Berührung und der Platz zum Fangen stammen aus [4CG](../Runde-72/README.md).

Nach [Einwürfen](Einwuerfe.md) sinkt die Zahl der Tore ohne zugeordneten Schuss von 10 in 4CF auf 4 in 4CJ, insgesamt von 42 auf 27. Seit 4CF haben sich auch andere Entscheidungen geändert. Diese Beobachtung isoliert keinen Einzeleffekt. In den ersten 132 Spielen von 4CJ ergeben die wiederholten Torwartkontakte bei Schüssen 228 Fänge und 611 Abpraller. Auf 441 davon folgt eine Ecke, auf 31 ein Tor und auf 139 ein anderes Ereignis. Dieselbe Zählweise wie in 4CG.

## ME-19 und F3

[21 nachgespielte Partien](Alle.md) belegen sieben Häufungen in sechs von 36 Mannschaftssaisons. In Saison 2 liegen zwei verschiedene Muster desselben Vereins über der Grenze. Die erste Saison enthält folgende Fälle.

- Team 9 schliesst fünf schnelle direkte Angriffe aus der Mitte mit der Innenseite ab. Die Spieler 448 und 449 sind beim Abschluss seit 14 bis 19 Schritten am Ball. Anteil 5/17.
- Team 10 erzielt [vier Kopfballtore nach Ecken](Ecken.md). Zwei Eckballschützen und zwei Empfänger sind beteiligt. Anteil 4/18.
- Team 4 trifft viermal nach kurzem Aufbau durch die Mitte mit der Innenseite. Anteil 4/25.

Die [Grenzen der Schusswahl](Serie-Muster.md) zeigen bei festem Aufbau und gleicher Anzahl Tore mindestens eine unvermeidbare Überschreitung durch die Kopfballtore. Die Zählung entspricht dem vereinbarten Verfahren. Eigene Standardvarianten mit unterschiedlichen Laufwegen und Deckungsarten nach ME-51 und der Editor nach TAK-09 gehören zu E2. Beide sind im vorliegenden Stand nicht umgesetzt.

## Tests und Reproduktion

- Für die niedrige Hereingabe scheiterten zunächst zehn Tests. Nach Korrektur des Laufwegs bestanden 30/30 Tests einschliesslich der bisherigen Torraumfälle. Für die Blickführung scheiterten zunächst sechs Tests. Danach bestanden 499/499 gezielte Tests.
- Release kompiliert ohne Fehler oder Warnungen. 2684/2684 .NET-Tests in 1,9102 Minuten. 27/27 Python-Tests für die Musterauswertung. Unity-CLI mit 243 Dateien ohne Befund. Hier stehen weder der Mac noch der Unity-Editor zur Verfügung.
- Referenzspiel mit Startwert 42 und Heim 1 gegen Gast 2 endet 5:0. Beide Modi haben 112 200 Schritte und 33 849 identische Ereignisse. Der veränderte Ablauf wurde zweimal unabhängig berechnet. Alle 30 Szenenreihen mit je 100 Versuchen bestehen. Die technische Sichtung umfasst 200 Ausschnitte mit 32 200 Schritten und 708 400 Spielerpositionen. Vier Fenstergrössen, keine externen Anfragen oder JavaScript-Fehler. Persönliche Bewertungen 0/200.
- [Erster Lauf](Erste/report.json), [Serienbericht](Serie/report.json), [Aktionsvergleich](Aktionen.md), [zwei Spieltage](Varianten.md) und [Start des Match-Labors](../../../README.md). Die direkten Vorversionen [4CE](../Runde-70/README.md), [4CF](../Runde-71/README.md), [4CG](../Runde-72/README.md), [4CH](../Runde-73/README.md) und [4CI](../Runde-74/README.md) sind getrennt dokumentiert.

Die Serie ersetzt den geforderten Lauf über 10 032 Spiele je Modus mit den Zusatzprüfungen und der persönlichen Sichtung nicht. Die letzte vollständige Messung stammt aus [4BT](../Runde-59/README.md). Die Karriere bleibt gesperrt.
