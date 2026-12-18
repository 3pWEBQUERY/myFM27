# Paket 4 · Runde 39 · Rückpässe unter Gegnerdruck

[4AP](Basis.md) · [4AQ](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**4AQ erreicht wie 4AP 64 von 73 Kriterien. Die Karriere bleibt gesperrt.** Im Angriffsdrittel erreichen anteilig mehr Rückpässe den vorgesehenen Mitspieler. Bei weniger als 2,5 m Gegnerabstand am Ziel sinkt die Quote in beiden Messreihen. Auch nach gelungener Annahme gewinnt der Gegner etwas häufiger den Ball, bevor ein weiterer Pass oder Schuss folgt.

## Zwei Entscheidungen im direkten Vergleich

![Aufgezeichnete Ballwege in Partie 61 und Partie 53](Rueckpass.svg)

Im Unity-Editor «Football Legacy → ME-82» öffnen, die ganze Partie wählen und mit «Neu starten» zum Zielschritt springen. Das separate Prüfarchiv enthält unter `Rueckpaesse-4AQ.html` eine synchron abspielbare Aufzeichnung von 4AP und 4AQ.

- **Startwert 61 · Heim 3 · Gast 5 · Schritt 674.** Heim Nr. 7 bewertet den besten Laufpass mit 47 statt 68 Punkten. Der Fusspass zu Nr. 9 bleibt bei 53 Punkten. Er kommt in Schritt 716 an. Beim früheren Laufpass folgt in Schritt 740 ein Einwurf.
- **Startwert 53 · Heim 8 · Gast 7 · Schritt 185.** Heim Nr. 8 wählt für den Laufpass Nr. 7 statt Nr. 5. Der Spieler hat Gast Nr. 10 zuletzt in Schritt 184 gesehen. In Schritt 197 steht dieser beim Abspiel ausserhalb des Sichtfelds und gewinnt den Ball. Die nächste Beobachtung war für Schritt 199 vorgesehen.

In den [ersten 24 Partien](Sicht.md) unterscheiden sich bei der ersten Abweichung 16 Aktionen, sieben Empfänger bei gleicher Passart und eine Abgabezeit. Für beide Versionen wurde der gesamte Verlauf jeder Partie mit dem Laborbericht abgeglichen.

## Was sich in der Simulation ändert

- **ME-10 bis ME-12.** Der Ballführende schätzt die Gefahr eines Rückpasses vom beobachteten Ball bis zum geplanten Ziel. Er berücksichtigt die Wartezeit bis zur Abgabe, die Bewegung der gesehenen Gegner und das zum Rasen und zur Passart passende Tempo. Für die Fortschreibung der Gegnerbewegung stehen vor und nach der Abgabe zusammen höchstens 14 Schritte zur Verfügung. Der Torwartabwurf behält seine eigene Bewertung.
- Bei der letzten Prüfung vor Fuss- und Laufpässen berücksichtigt der Spieler in beiden Spielrichtungen das Tempo der Abgabe. Auch ein Gegner hinter dem Empfänger kann der Abgabe entgegenlaufen. Die Prüfung rechnet seine sichtbare Bewegung höchstens zwölf Schritte und nur bis zur erwarteten Ballankunft weiter. Die Geschwindigkeitsformel ist mit der Abgabe geteilt, einschliesslich des Torhüterzuspiels.
- Die Prüfung verwendet keine künftigen Spielzustände. Sie verändert weder die Flugphysik noch die Abnahmegrenzen. Eine freie Bahn bei der Einschätzung garantiert keine sichere Annahme.

### Acht Möglichkeiten nach Ecken

Von 24 zweiten Flanken in 4AO zeigten acht eine freie Rückpassoption. Beim erneuten Bewerten derselben Situationen verändern sich [zwölf von 16 Werten für Bodenpässe](Rueckpass.md). Die Wahl bleibt siebenmal eine Flanke und einmal ein Dribbling. Bei der damaligen Abgabe sind acht der 16 untersuchten Wege blockiert. Diese isolierten Alternativen wurden im ursprünglichen Spiel nicht ausgeführt.

Bei Startwert 1163 öffnet sich die Bahn für den Laufpass. Seine Bewertung steigt von −13 auf 56 Punkte und bleibt unter den 67 Punkten der Flanke. Bei 126 schliesst sich die Bahn. Der Laufpass fällt von 43 auf −14 Punkte. Für die Werte und die Bewegung wurden beide DLLs im selben Ausgangszustand verglichen.

## Rückpässe im Angriffsdrittel

| Beobachtung | 4AP ab 42 | 4AQ ab 42 | 4AP ab 1042 | 4AQ ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Rückpässe in den Fuss oder Lauf | 17 969 | 17 482 | 17 715 | 17 795 |
| Beim vorgesehenen Spieler | 80,30 % | 81,27 % | 80,86 % | 81,76 % |
| Mindestens 2,5 m Gegnerabstand am Zielpunkt | 81,52 % | 82,46 % | 82,10 % | 83,04 % |
| Weniger als 2,5 m Gegnerabstand am Zielpunkt | 54,50 % | 52,04 % | 54,21 % | 49,85 % |
| Gegner gewinnt nach erfolgreicher Annahme den Ball | 13,90 % | 14,00 % | 13,38 % | 13,95 % |

Der Abstand gilt bei der Abgabe. Unter 2,5 m sinkt auch die Anzahl der Versuche von 811 und 784 auf je 686. Das Beobachtungsfenster für die nächste Aktion endet zehn Sekunden nach Abgabe. Die letzte Zeile bezieht sich auf alle Rückpässe, die ein Mitspieler angenommen hat. Die [vollständige Auswertung](LigaPass.md) enthält Zähler, Nenner und die Folgen von Fehlpässen. Nach einer Rückgabe an den Eckschützen erreichen 23 von 77 und 24 von 85 erneuten Flanken den vorgesehenen Spieler. Alle flachen Rückpässe dieser Eckschützen gelangen zum eigenen Team, sieben in der Hauptreihe und sechs in der Gegenprobe.

Alle 1 584 Verläufe der beiden Versionen wurden für die Passanalyse erneut simuliert und mit den Laborprüfsummen abgeglichen. Die Eingaben sind je Paarung identisch. In allen 792 Paarungen weicht der Verlauf zwischen 4AP und 4AQ irgendwann ab. Unterschiede in den Häufigkeiten belegen daher keine einzelne Ursache.

## Ligavergleich · Kapitel 11.9 und 27

| Messgrösse | 4AP ab 42 | 4AQ ab 42 | 4AP ab 1042 | 4AQ ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 165 / 90 / 141 | 173 / 89 / 134 | 165 / 92 / 139 | 160 / 103 / 133 |
| Tore | 1122 | 1080 | 1134 | 1138 |
| Tore je Spiel | 2,833 | 2,727 | 2,864 | 2,874 |
| Torlose Spiele | 23 | 19 | 24 | 30 |
| Schüsse je Mannschaft | 11,822 | 11,699 | 12,117 | 11,907 |
| Schüsse aufs Tor | 33,68 % | 32,84 % | 33,91 % | 34,10 % |
| Passquote | 79,49 % | 79,49 % | 79,44 % | 79,35 % |
| Fouls je Mannschaft | 10,428 | 9,725 | 10,383 | 9,949 |
| Ecken je Mannschaft | 4,352 | 4,109 | 4,407 | 4,331 |
| Tore nach Standards | 257 | 252 | 280 | 264 |
| Anteil nach Standards | 22,91 % | 23,33 % | 24,69 % | 23,20 % |
| Kopfballanteil | 16,84 % | 17,78 % | 19,05 % | 19,07 % |
| Verwandelte / geschossene Strafstösse | 89 / 113 | 83 / 108 | 95 / 124 | 82 / 104 |
| Team-Saisons über 15 % von je 36 | 8 | 8 | 7 | 9 |
| Gruppen über 15 % / Tore daraus | 9 / 34 | 13 / 56 | 8 / 31 | 9 / 38 |
| Höchster Anteil | 4 von 10 (40,00 %) | 4 von 13 (30,77 %) | 4 von 15 (26,67 %) | 4 von 18 (22,22 %) |

Ab Startwert 42 ändern sich gegenüber 4AP 396 von 396 Spielverläufen und 360 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AP 396 von 396 Spielverläufen und 363 Endresultate.

Die Hauptreihe trifft die Heimsiegquote mit 43,69 %. Die Fouls sinken auf 9,72 je Team bei einer Untergrenze von 10. Auch Remis, Auswärtssiege, Ecken, torlose Partien, Standardtore und Muster verfehlen ihre Zielbereiche. Die achte verfehlte Zeile ist der Stichprobenumfang. Die Gegenprobe trifft die Vorgaben für Remis und torlose Spiele, verfehlt aber die Heimsiegquote mit 40,40 %.

Die Mustergrenze wird in acht von 36 Mannschaftssaisons der Hauptreihe und neun von 36 der Gegenprobe überschritten. Im Vorgänger waren es acht und sieben. Das jeweilige Maximum sinkt. In der Hauptreihe erzielte Team 2 in der zweiten Saison vier von 13 Toren mit platzierten Strafstössen. Alle neun betroffenen Muster der Gegenprobe entstehen aus dem Spiel.

Die [56 Treffer ab 42](Tore-4AQ.md) und [38 Treffer ab 1042](Tore-Gegenprobe.md) sind mit Zielschritten dokumentiert. Die [Gruppenauswertung](Torgruppen.md) ordnet die Wiederholungen ein. Zusätzliche Partien ändern die Überschreitung einer bereits abgeschlossenen Mannschaftssaison nicht. Der Abnahmelauf über mindestens 10 000 Ligapartien bleibt ausstehend.

## Tests und Nachweise

- Zwölf von 18 gezielten Prüfungen scheiterten auf 4AP. Im ersten Entwurf verwendete die letzte Prüfung beim Laufpass des Torwarts die Geschwindigkeit eines Feldspielerpasses. Zwei von vier zusätzlichen Fällen zeigten den Fehler. Die begonnene Messung wurde verworfen. Nach Korrektur bestehen alle 30 gezielt ausgewählten Fälle, darunter 28 neue.
- Im Projekt, beim Commit und im entpackten Quellarchiv bestehen jeweils 1 867 .NET-Tests unter Linux x64. Mit der Git-Versionsangabe zum Messzeitpunkt entspricht der Neubau der gemessenen Simulation byteweise. Die Unity-CLI prüfte 233 Dateien für 6000.7.0f1 ohne Fehler, Warnungen oder ungeprüfte Dateien.
- **ME-80, ME-81 und ME-83.** Voll- und Schnelllauf stimmen in beiden Reihen mit je 396 Ligaspielen überein. Alle 30 Szenen bestehen bei je 100 Versuchen ab 42, 1042 und 2242 sowie bei 500 ab 2242. Die 500er-Reihe schliesst die ersten 100 Versuche ab 2242 ein. Hinzu kommen 500 Stärkespiele, 100 Pressingpaare, 51 Attribute, neun Anweisungen und 27 Taktiken mit je 100 Partien. Die höchste Siegquote beträgt 49 %.
- **ME-82.** Alle 200 Zielschritte aus 157 verschiedenen Partien mit 438 Toren sind technisch reproduziert. Die persönliche Sichtung bleibt offen. Der interaktive Bericht ist mit beiden Szenen und sechs Fensterbreiten geprüft. Zusammen umfassen die Szenen 103 Schritte je Version.
- **QS-02.** Der Mac bestätigte 4AP mit 1 839 .NET- und zehn Unity-Tests in insgesamt 82 Sekunden. Für 4AQ bestanden auf demselben Mac alle 1 867 .NET-Tests und zehn Unity-Tests in insgesamt 81 Sekunden. Die Prüfsummen der Standardwelt und der Referenzpartie stimmen mit dem Linux-Lauf überein. Die neue Referenzpartie mit Startwert 42 und den Teams 1 und 2 endet 2:1. Sie ist unabhängig von der ersten Ligapaarung mit Startwert 42.

## Nächste Prüfung

Als Nächstes die erste Ballannahme und den Blick zum nahen Gegenspieler getrennt untersuchen. Besonders relevant sind die Rückpässe mit weniger als 2,5 m Abstand des Gegners vom Ziel und die anschliessenden Ballverluste. Ein Spieler darf für die Entscheidung nur seine eigene Wahrnehmung verwenden. ME-07 und ME-83 bleiben bindend.

```text
Partie 42 · 111440 Schritte · 32977 Ereignisse · 2:1 · D5F3F88DCD06F541588A60BFB83315307E8D0AE55A5436A504B2D08DDAB3AC0D
Test Run Successful.
Total tests: 1867
     Passed: 1867
 Total time: 1.4337 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AP und 4AQ.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 8, 'erfüllt': 64, 'offen': 1}
4AQ · 200 technische Wiedergaben, 157 verschiedene Partien, 438 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 432 500
Entwicklungsmessung · gesperrt · 536 s
```
