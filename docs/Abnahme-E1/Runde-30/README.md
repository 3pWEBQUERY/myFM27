# Paket 4 · Runde 30 · Sichtkontakt beim Absichern

[Ausgangsstand 4AE](Basis.md) · [Erster Versuch 4AF](Vorversuch.md) · [Korrektur 4AG](Kandidat.md) · [4AE und 4AG](Vergleich.md) · [4AF und 4AG](Direktvergleich.md) · [Messregeln](../../MESSPROTOKOLL-E1.md)

**ME-07 und ME-83 sperren weiterhin die Übernahme.** 4AG erfüllt 64 von 73 Kriterien. 4AE erreichte 65, der erste Versuch 4AF erreichte 63. Die Verteidiger halten den Ballführer beim Schulterblick häufiger im Sichtfeld. Im Vergleich zu 4AE erreichen die Anteile der Kopfballtore und der Tore nach der Pause nun den Zielbereich. Tore pro Spiel, Remis und Strafstossverwertung verfehlen ihn neu. Die Mustergrenze wird in der Hauptreihe weiterhin verletzt. Bei acht von 36 Team-Saisons liegt mindestens eine Gruppe über 15 %. Die [34 betroffenen Tore](Tore-4AG.md) stammen aus 28 Partien.

## Drei Beispiele für den 2D-Debugger · ME-82

Im Unity-Editor unter «Football Legacy → ME-82» die ganze Partie auswählen. Startwert, Heim-ID, Gast-ID und Zielschritt eingeben und «Neu starten» wählen. Den genannten Verteidiger auswählen und «Sichtfeld», «Laufziel» und «Deckung» aktivieren. Die Aktion folgt jeweils nach 80 Schritten oder vier Sekunden. Zum genauen Prüfen lässt sich auch der Entscheidungsschritt direkt als Zielschritt laden.

| Startwert | Heim | Gast | Zielschritt | Entscheidung | Verteidiger | Deckt in 4AG | Laufziel 4AE in m | Laufziel 4AG in m |
| ---: | ---: | ---: | ---: | ---: | --- | --- | --- | --- |
| 83 | 1 | 2 | 7723 | 7803 | Heim Nr. 4 | Gast Nr. 11 | 12,3 / 34,8 | 23,6 / 30,5 |
| 129 | 7 | 1 | 2509 | 2589 | Heim Nr. 6 | Gast Nr. 8 | 23,0 / 11,4 | 26,2 / 28,6 |
| 162 | 12 | 10 | 17286 | 17366 | Gast Nr. 3 | Heim Nr. 10 | 93,7 / 40,5 | 86,2 / 36,9 |

In diesen drei Schritten zeigt 4AE keine Deckungszuordnung. 4AG behält die Deckung in den ersten beiden Beispielen bei und übernimmt den Ballführer im dritten. In allen drei Fällen ändert sich das Laufziel. Die Werte stammen aus den Spielabfragen der beiden unveränderten Bibliotheken. Geprüft wurden Blickrichtung, Laufziel, Deckung, Trikotnummer und abschliessende Verlaufsprüfsumme. Die Darstellung im Unity-Editor auf dem Mac bleibt ungeprüft.

## Auslöser und Regel · ME-10, ME-11 und ME-16

In 4AE fallen 20 der 24 Tore aus zu häufigen Gruppen nach einem zentralen Ballgewinn mit höchstens einem Pass in weniger als sieben Sekunden. Die 20 Angriffe aus 19 Spielen wurden schrittweise rekonstruiert. In der Partie mit Startwert 289, Heim 8 und Gast 10, erkennt Verteidiger 484 den Dribbler zunächst. Bei den Entscheidungen 13697 und 13707 fehlt ihm die aktuelle Sichtung. Ein isolierter Vergleich im ersten dieser Schritte zeigt, dass der angepasste Blick den Gegner und den Ball sichtbar hält. Dies ist eine Untersuchung der alten Spielsituation. Die komplette Partie verläuft nach der ersten Änderung anders.

Der Verteidiger nutzt die letzte gemeinsame Sichtung von Ball und Dribbler. Er schreibt die beobachtete Bewegung höchstens drei Schritte plus Antizipation fort. Nur wenn der Lauf die bestehende Gefahrenzone der Absicherung erreicht, darf er die Blickrichtung anpassen. Der erwartete Läufer muss mit einer Längsgeschwindigkeit von mindestens 110 mm pro Schritt auf das Tor zulaufen, höchstens 32 m vor der Torlinie und höchstens 13,5 m seitlich der Mitte sein. Der Verteidiger steht mindestens 1,8 m näher an der Torlinie. Die Entfernung zum erwarteten Läufer beträgt höchstens 14,5 m.

Ist die erwartete Position schon sichtbar, bleibt der Blick unverändert. Sonst richtet der Spieler den Blick quer zur Richtung des erwarteten Gegners, möglichst nahe am vorgesehenen Blick. Danach erfasst er das Feld mit dem bisherigen Öffnungswinkel. Der Lauf kann in der Zwischenzeit die Richtung geändert haben. Weder Torhüter noch Feldspieler mit anderer Deckungsaufgabe wenden die Regel an. Körperstellung, Kräfte, Rundblicktermine und Reaktionsregel bleiben erhalten.

### Korrektur nach eigenem Ballgewinn

Die erste Variante 4AF verwendete die letzte Beobachtung auch nach eigener Balleroberung. Auf den Ausgangsstellungen von 4AE änderte das in 22 Fällen den Blick und in sieben Fällen die gewählte Aktion. Vier zusätzliche Tests wiesen das Problem in beiden Spielrichtungen nach. 4AG beendet die Absicherung sofort bei eigenem Ballbesitz. Das ist eine dem Spieler bekannte Information. Das Verhalten gegenüber verdeckten Mit- und Gegenspielern bleibt an die Wahrnehmung gebunden.

Von 4 777 geänderten Blickentscheidungen des ersten Versuchs in den Ausgangsstellungen von 4AE entfallen genau die 22 Fälle bei eigenem Ballbesitz. Die übrigen 4 755 Datensätze stimmen vollständig überein. In den tatsächlichen Spielverläufen von 4AF betraf der Fehler 40 Entscheidungen in 37 Spielen. In der Hauptreihe ändern sich durch die Korrektur 27 von 396 Verläufen und 23 Endresultate. Keine Abweichung zwischen 4AF und 4AG tritt in der Hauptreihe ohne einen solchen Blickwechsel im ersten Versuch auf.

## Direkter Vergleich ohne spätere Folgeeffekte

Die Messanwendung kopiert Zustand, Sichtungen, Optionen und Zufallszustand vor der Entscheidung und berechnet beide Alternativen. Der Vergleich prüft die Verlaufsprüfsummen mit den unveränderten Bibliotheken. Für die erste geänderte Blickrichtung jeder Partie stimmen die Ausgangsdaten der beiden Messläufe überein. Spätere Situationen können sich bereits unterscheiden.

| Erste geänderte Entscheidung pro Partie | 4AE | 4AG |
| --- | ---: | ---: |
| Gemeinsame Ausgangslagen | 396 | 396 |
| Ball und zuvor beobachteter Läufer frisch gesehen | 1 | 382 |
| Ball und derselbe weiterhin dribbelnde Gegner frisch gesehen | 1 | 182 |
| Tatsächlicher Ballführer frisch gesehen und als Deckungsziel gewählt | 0 | 68 |

Bei 360 dieser Entscheidungen ändern sich Laufziel oder Tempo, bei 78 die Deckungszuordnung. Diese Stichprobe enthält ausschliesslich geänderte Blicke. Die Werte sind keine Sichtquoten für alle Zweikämpfe.

Unter den 4 755 betroffenen Situationen der ursprünglichen Hauptreihe sieht der Verteidiger mit der neuen Regel in 4 522 Fällen zusätzlich Ball und Läufer gemeinsam. Einmal verliert er diese gemeinsame Sicht. Bei Startwert 306 und Schritt 70772 ist der Ball nach einem Schuss bereits frei. Dieser Fall bleibt als Grenze der Vorausschau dokumentiert. In drei der 20 rekonstruierten Torangriffe von 4AE verändert der Blick unmittelbar die Deckung. Ob die neue Entscheidung ein Tor verhindert hätte, lässt sich aus einem einzelnen Schritt nicht ableiten.

## Ligamessung · ME-80 und ME-83

Je Stand und Reihe werden drei vollständige Saisons der obersten Schweizer Liga mit zwölf Teams und je 132 Spielen berechnet. Die Paarungen und Startwerte sind je Vergleich identisch. Voll- und Schnelllauf liefern in beiden Reihen je Stand dieselben Ergebnisse und Verlaufsprüfsummen. Stärkespiele, Taktikversuche und Gegenprobe werden getrennt ausgewertet.

### Hauptmessung ab Startwert 42

| Messgrösse | 4AE | 4AF | 4AG |
| --- | ---: | ---: | ---: |
| Tore | 1 030 | 1 027 | 1 022 |
| Heimsiege / Remis / Auswärtssiege | 174 / 101 / 121 | 162 / 111 / 123 | 167 / 107 / 122 |
| Schüsse aufs Tor / Schüsse | 2 932 / 9 036 | 2 939 / 9 115 | 2 932 / 9 116 |
| Anteil aufs Tor | 32,45 % | 32,24 % | 32,16 % |
| Ecken je Team | 4,01 | 4,13 | 4,15 |
| Verwandelte / getretene Strafstösse | 72 / 96 | 82 / 96 | 80 / 95 |
| Tore in der zweiten Halbzeit | 52,72 % | 56,09 % | 55,68 % |
| Standardtore | 20,49 % | 22,88 % | 22,50 % |
| Kopfballtore | 13,88 % | 16,46 % | 16,34 % |
| Team-Saisons über 15 % von je 36 | 6 | 8 | 8 |
| Höchster Anteil eines Musters | 22,22 % | 27,27 % | 30,00 % |
| Gruppen über 15 % / Tore daraus | 6 / 24 | 9 / 32 | 10 / 34 |
| Davon schnelle zentrale Tore nach höchstens einem Pass | 20 | 12 | 17 |

### Gegenprobe ab Startwert 1042

| Messgrösse | 4AE | 4AF | 4AG |
| --- | ---: | ---: | ---: |
| Tore | 1 106 | 1 044 | 1 044 |
| Heimsiege / Remis / Auswärtssiege | 172 / 105 / 119 | 181 / 94 / 121 | 178 / 94 / 124 |
| Schüsse aufs Tor / Schüsse | 2 913 / 9 183 | 2 829 / 8 891 | 2 829 / 8 884 |
| Anteil aufs Tor | 31,72 % | 31,82 % | 31,84 % |
| Ecken je Team | 3,81 | 4,01 | 4,00 |
| Verwandelte / getretene Strafstösse | 88 / 109 | 81 / 101 | 81 / 100 |
| Tore in der zweiten Halbzeit | 54,97 % | 53,35 % | 53,26 % |
| Standardtore | 20,98 % | 22,22 % | 22,41 % |
| Kopfballtore | 13,74 % | 15,13 % | 15,42 % |
| Team-Saisons über 15 % von je 36 | 12 | 10 | 10 |
| Höchster Anteil eines Musters | 20,00 % | 23,08 % | 30,00 % |
| Gruppen über 15 % / Tore daraus | 13 / 55 | 18 / 51 | 18 / 52 |
| Davon schnelle zentrale Tore nach höchstens einem Pass | 34 | 31 | 31 |

## Was weiter fehlt

| Kriterium | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Tore je Partie | 2,580808 | 2,6–3 |
| Unentschieden | 27,020202 % | 23–27 % |
| Ecken je Team | 4,145202 | 4,5–5,5 |
| Strafstösse je Partie | 0,239899 | 0,25–0,35 |
| Standardtore inkl. Strafstösse | 22,504892 % | 25–32 % |
| Verwandelte Strafstösse | 84,210526 % | 74–80 % |
| Häufigstes Muster je Team und Saison | 30 % | 0–15 % |

Bei 396 Spielen wären mindestens 1 030 Tore nötig. Es fehlen acht. Die 107 Remis überschreiten die Obergrenze um ein Spiel. Zu den geforderten 4,5 Ecken je Team fehlen 281 Ecken. 80 von 95 Strafstössen werden verwandelt. Drei mit der Innenseite verwandelte Strafstösse von Team 2 bei zehn Saisontoren in Serie zwei stellen das häufigste Muster. Die tatsächliche Ausführung und alle Muster bleiben nach dem vereinbarten Verfahren erfasst.

### Weshalb wir weiter prüfen

In der Gegenprobe ab Startwert 1042 werden 1 044 Tore erzielt. Die Torquote und die 94 Remis liegen innerhalb der Vorgaben. Der Anteil der Schüsse aufs Tor fällt mit 31,84 % unter die Untergrenze. Auch Ecken, Standardtore und Strafstossverwertung liegen ausserhalb der Zielbereiche. Zehn von 36 Team-Saisons überschreiten die Mustergrenze. Die 18 betroffenen Gruppen enthalten 52 Tore aus 45 Partien. Der höchste Anteil von 30 % entfällt hier auf drei schnelle Vollspannabschlüsse von Team 2 in der ersten Saison. Die Veränderung der Zahl der betroffenen Team-Saisons gegenüber 4AE verläuft in den beiden Reihen gegenläufig.

In der Hauptreihe sinkt die Zahl der schnellen zentralen Tore nach höchstens einem Pass von 165 auf 146. Die Zahl der Team-Saisons mit einer Überschreitung bei einem beliebigen Angriffsmuster steigt gleichzeitig von sechs auf acht. Die 17 schnellen zentralen Tore der auffälligen Gruppen in der Hauptreihe von 4AG stammen aus 14 Partien. Nur bei einem dieser Angriffe verändert die Regel zwischen Ballgewinn und Schuss die Blickrichtung. Mit Startwert 163, Heim 11, Gast 9 und Zielschritt 102512 lassen sich die vier geänderten Blicke zwischen den Schritten 102636 und 102662 untersuchen. In zwei Fällen ändert sich die Deckung. Der Abschluss folgt in Schritt 102665, das Tor in Schritt 102675.

Einen Schritt vor dem Abschluss steht bei einem der 17 Tore kein verteidigender Feldspieler näher an der Torlinie als der Ball. Bei elf weiteren Toren stehen zwar Feldspieler näher an der Torlinie, doch alle ausserhalb des Dreiecks zwischen Ball und beiden Pfosten, selbst wenn es seitlich um je 1,75 m erweitert wird. Bei acht dieser elf Angriffe ist der Bereich schon beim Ballgewinn frei. Bei fünf der elf dauert es höchstens eine Sekunde bis zum Abschluss. Die Positionen beschreiben die Geometrie. Ob ein Spieler den Ball rechtzeitig hätte erreichen können, hängt auch von seiner Laufrichtung, seiner Geschwindigkeit und seiner Reaktionszeit ab.

Als Nächstes prüfen wir die seitliche Absicherung unmittelbar vor einem Ballverlust. Dabei müssen auch Angriffe ohne Tor untersucht werden, um zu sehen, wie häufig dieselbe Ausgangslage bei erfolgreicher Abwehr vorkommt.

Die Abnahme erfordert mindestens 10 000 Ligapartien des geprüften Stands. Eine Überschreitung in einer bereits abgeschlossenen Team-Saison kann durch weitere Spiele nicht behoben werden. Der Lauf endet daher nach drei vollständigen Serien. Die unabhängige [Gegenprobe](Tore-Gegenprobe.md) zählt separat. Eine persönliche Beurteilung der Plausibilität von 200 Szenen und der Gerätevergleich stehen ebenfalls aus.

## Technische Nachweise · ME-04, ME-81, QS-01 und QS-02

- Ausgangsstand `1ce35c1`, erster Versuch `fea552b`, korrigierter Stand `d03c7fd`. Acht von zehn neuen Blicktests scheiterten vor der ersten Änderung. Danach bestanden 710 gezielte Fälle. Die Korrektur für den Ballgewinn bestand anschliessend alle 192 gezielt geprüften Fälle einschliesslich der vier neuen Fehlertests.
- Alle 30 Szenen bestanden je 100 Versuche ab den Startwerten 42, 1042 und 2242 sowie je 500 ab 2242. Die letzten beiden Reihen überlappen sich in ihren ersten 100 Versuchen.
- 500 zusätzliche Stärkespiele, 27 Taktiken mit je 100 Partien, 100 Pressingpaare und je 100 Versuche für die 51 Attribute und neun Anweisungen. Die höchste Siegquote einer Taktik beträgt 45 %.
- Alle 200 technischen Wiedergaben aus 157 Partien mit 416 Toren stimmen mit den protokollierten Verläufen überein. Die persönliche Sichtung steht aus.
- Die technische Unity-Prüfung unter Linux x64 findet in 233 Dateien keine Fehler, Warnungen oder ungeprüften Dateien. Laufzeiten der Entwicklungsmessung unter paralleler Last sind kein Leistungsnachweis auf dem Mac.

Ausgabe des Quellarchivtests und der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1681
     Passed: 1681
 Total time: 2.5845 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 805 s
```
