# Paket 4 · Runde 29 · Vollspannschüsse aus der Distanz

[4AD](Basis.md) · [4AE](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [24 Tore der Hauptreihe](Tore-4AE.md) · [55 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messregeln](../../MESSPROTOKOLL-E1.md)

**Die Hauptreihe erfüllt 65 von 73 Kriterien. ME-07 und ME-83 sperren die Übernahme.** In der ersten Reihe steigt der Anteil der Schüsse aufs Tor von 29,35 auf 32,45 %. Die Gegenprobe bestätigt die Richtung, bleibt mit 31,72 % aber unter der geforderten Untergrenze von 32 %. Auch die Häufigkeit einzelner Angriffsmuster schwankt zwischen den beiden Reihen.

Für jede Reihe spielen die zwölf Teams der ersten Schweizer Liga drei vollständige Saisons mit 132 Partien. Die erste Reihe beginnt bei Startwert 42, die zweite bei 1042. In beiden Reihen verletzen bereits abgeschlossene Team-Saisons die Grenze von 15 %. Weitere Partien können diese Überschreitungen nicht mehr beheben. Die Entwicklungsmessung endet deshalb bei 396 Ligaspielen je Reihe und Modus. Für eine Freigabe braucht ein korrigierter Stand mindestens 10 000 Partien in einer Abnahmereihe. Taktikversuche, Stärkespiele und Gegenprobe zählen separat.

## Drei Schüsse zum Nachspielen · ME-82

Im Unity-Editor «Football Legacy → ME-82» öffnen. Für die ganze Partie Startwert, Heim-ID, Gast-ID und Zielschritt aus der Tabelle eintragen und «Neu starten» wählen. Nach 80 Schritten oder vier Sekunden folgt der Schuss. Die Angaben für 4AD lassen sich im vorherigen Projekt prüfen.

| Startwert | Heim | Gast | Zielschritt | Schuss | 4AD | 4AE |
| ---: | ---: | ---: | ---: | ---: | --- | --- |
| 70 | 9 | 1 | 5039 | 5119 | Spieler 24 schiesst am linken Tor vorbei. | Der Ball überquert bei 5134 knapp innerhalb des Pfostens die Torlinie. |
| 79 | 8 | 6 | 2461 | 2541 | Der Torwart berührt den Fehlschuss von Spieler 290 bei 2562. | Der Ball käme ins Tor. Der Eingriff bei 2562 ist eine Parade. |
| 254 | 1 | 5 | 1889 | 1969 | Spieler 24 trifft bei 1985. | Der Torwart pariert bei 1981. Bei 1991 wird eine Ecke zugesprochen. |

## Welchen Unterschied die Richtung macht · ME-14 und ME-32

Die Zielpunkte sämtlicher 3 371 Vollspannschüsse von ausserhalb des Strafraums lagen in 4AD zwischen den Pfosten. Das Problem lag bei der Ausführung. Bei einem Vollspannschuss aus dem Spiel zieht ein Feldspieler weiterhin drei Zufallswerte. Für die Richtung gilt bis 13,5 m zum Ziel die bisherige Gleichverteilung. Ab 18 m entspricht die Verteilung einer in ganzen Zahlen angenäherten symmetrischen Dreiecksverteilung. Dazwischen wächst der Anteil der Korrektur linear. Kleine Abweichungen kommen häufiger vor. Die äussersten Fehler nach beiden Seiten bleiben möglich. Druck, Technik, Anlauf und Ballkontrolle bestimmen weiter die Fehlerbreite. Das Modell verändert weder den gewählten Zielpunkt noch die Regeln für Torwartkontakte und Torlinienübertritte.

**Vergleich bei identischem Spielstand vor der Schussabgabe.** Für jede Paarung wird der erste Schuss mit verändertem horizontalem Impuls verwendet. Alle vorangegangenen Schüsse und die erfassten Ausgangsbedingungen stimmen überein. Die Prüfung vergleicht die tatsächlichen Aktionen mit dem freien Flug einer Ballkopie ab der Schussabgabe. Im freien Flug wirken Ballphysik und Torrahmen weiter. Weitere Spieler greifen nur in der echten Partie ein.

| Erster veränderter Schuss pro Partie | 4AD | 4AE |
| --- | ---: | ---: |
| Geprüfte Paare | 396 | 396 |
| Freier Flug ins Tor | 82 | 108 |
| In der Partie aufs Tor | 75 | 99 |
| Davon pariert | 60 | 79 |
| Davon Tore | 15 | 20 |
| Zugehörige Ecken | 44 | 66 |

24 zusätzliche Schüsse gehen aufs Tor. Acht Schüsse führen neu zu einem Tor, drei frühere Treffer werden gehalten. Das dritte Beispiel oben zeigt einen solchen Fall. Die Abwehrspieler und der Torwart können weiter reagieren. Die Endergebnisse sind kein fester Aufschlag auf die alten Resultate.

**Alle Flugbahnen.** Bei allen 9 203 alten Schusslagen wurden beide Impulse unabhängig vom weiteren Spielverlauf durchgerechnet. Im freien Flug gehen 284 zusätzliche Bälle ins Tor, 247 davon von ausserhalb des Strafraums. Im neuen Satz aus 9 036 Schusslagen sind es 304 zusätzliche und ein verlorener Treffer im freien Flug. Die beiden Sätze enthalten ab der ersten Abweichung unterschiedliche Situationen. Nur die erste geänderte Schussabgabe jedes Spiels erlaubt den obigen direkten Vergleich mit allen Mitspielern.

## Beide Entwicklungsreihen · ME-80 und ME-83

| Messung | 4AD ab 42 | 4AE ab 42 | 4AD ab 1042 | 4AE ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 1 036 | 1 030 | 1 014 | 1 106 |
| Heimsiege / Remis / Auswärtssiege | 173 / 87 / 136 | 174 / 101 / 121 | 178 / 92 / 126 | 172 / 105 / 119 |
| Schüsse aufs Tor / alle Schüsse | 2 701 / 9 203 | 2 932 / 9 036 | 2 601 / 9 098 | 2 913 / 9 183 |
| Anteil aufs Tor | 29,35 % | 32,45 % | 28,59 % | 31,72 % |
| Ecken | 2 904 | 3 174 | 2 890 | 3 016 |
| Standardtore | 213 | 211 | 202 | 232 |
| Kopfballtore | 145 | 143 | 161 | 152 |
| Strafstösse | 108 | 96 | 97 | 109 |
| Team-Saisons über 15 % von je 36 | 11 | 6 | 5 | 12 |
| Höchster Anteil | 30,00 % | 22,22 % | 22,73 % | 20,00 % |

Die Hauptreihe liegt bei Remis, Auswärtssiegen, Schüssen aufs Tor und Fouls neu im Korridor. Dagegen fallen die Anzahl der Strafstösse und der Toranteil nach der Pause unter die Untergrenzen. In der Gegenprobe fehlen bei 9 183 Schüssen 26 Schüsse aufs Tor. Rote Karten und die Verwertung der Strafstösse liegen dort ebenfalls ausserhalb ihrer Korridore. Die Auswertung verwendet jeweils die ungerundeten Messwerte.

Bei allen 792 Paarungen stimmen Ergebnis und Verlaufsprüfsumme zwischen Voll- und Schnelllauf des jeweiligen Builds überein. Zwischen den Builds ändern sich alle 792 Verläufe. In der Hauptreihe fallen in 154 Spielen mehr und in 155 weniger Tore. In der Gegenprobe sind es 178 und 147.

## Offene Kriterien der Hauptreihe

| Kriterium | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Ecken je Team | 4,007576 | 4,5–5,5 |
| Strafstösse je Partie | 0,242424 | 0,25–0,35 |
| Tore in der zweiten Halbzeit | 52,718447 % | 53–57 % |
| Standardtore inkl. Strafstösse | 20,485437 % | 25–32 % |
| Kopfballtore | 13,883495 % | 14–20 % |
| Häufigstes Muster je Team und Saison | 22,222222 % | 0–15 % |

Die persönliche Sichtung von 200 Szenen ist zusätzlich offen. Das Labor hat die 200 Zielschritte aus 157 verschiedenen Partien technisch wiederholt. In diesen Partien fielen 385 Tore. Es gab keine Abweichung der Verläufe. Eine Beurteilung der Plausibilität steht aus.

## Ecken und Standardtore

Von 3 174 zugesprochenen Ecken werden 3 133 ausgeführt. Zur Untergrenze von 4,5 Ecken je Team fehlen 390. 1 048 Ecken folgen einer Parade, zuvor waren es 903. Die übrigen Zuwächse verteilen sich unter anderem auf Klärungen und Pässe. In 804 Fällen ist die nächste Spielfortsetzung erneut eine Ecke. 489 davon entstehen durch eine direkte Kopfabwehr zur eigenen Torlinie ohne weitere Berührung.

In der Hauptreihe entstehen 95 Tore aus Ecken, 44 aus direkten Freistössen und 72 aus Strafstössen. Von den 143 Kopfballtoren folgen 85 auf eine Ecke. Die Zahl der Eckballtore stieg um fünf, jene der Strafstosstore sank um 13. Der Anteil der Standardtore bleibt bei 20,49 %. Auch die Gegenprobe verfehlt mit 20,98 % den Zielbereich von 25 bis 32 %.

## Wo sich die Angriffe wiederholen

Die Hauptreihe enthält sechs Gruppen über 15 % mit insgesamt 24 Toren. Die höchste Quote entsteht durch zwei Strafstosstore mit der Innenseite bei neun Saisontoren von Team 2. Die grösste Gruppe erzielt Team 8 in Serie zwei mit acht von 38 Toren durch schnelle Angriffe aus der Mitte mit Vollspannabschluss.

Bei 20 der 24 Tore vergehen zwischen dem Ballgewinn in der Mitte und dem Tor weniger als sieben Sekunden. In dieser Zeit spielt die Mannschaft höchstens einen Pass. Vor dem Ballgewinn stehen in 14 Fällen ein Pass und in sechs Fällen ein Zweikampf. Bei zwölf dieser 20 Tore war die Torlinie beim Ballgewinn noch mehr als 25 Meter entfernt. Bei 15 vergehen bis zum Tor höchstens fünf Sekunden. Diese Zeitpunkte erlauben im Debugger eine gezielte Prüfung der Absicherung hinter dem Ball und der Entscheidung zwischen sofortigem Abschluss und Abspiel.

Die Gegenprobe enthält 13 Gruppen mit 55 Toren in zwölf Team-Saisons. Fünf Gruppen sind schnelle zentrale Vollspannabschlüsse mit höchstens einem Pass. Vier weitere beginnen in der Mitte und umfassen zwei bis vier Pässe. Bis zum Tor vergehen dabei sieben bis unter 18 Sekunden. Die vereinbarte Einteilung und alle Grenzwerte gelten unverändert. Als Nächstes sind deshalb die tatsächlichen Passwege, die Absicherung und die verfügbaren Optionen nach Ballgewinn zu untersuchen.

## Technische Nachweise · ME-81, QS-01 und QS-02

- Code `1ce35c1` und Basis `7b31b97`. Vor der Korrektur scheiterten acht von 14 neuen Tests. Danach bestanden alle 187 gezielt geprüften Fälle sowie der gesamte .NET-Testlauf.
- Die 30 Szenen bestanden mit je 100 Versuchen ab 42, 100 ab 1042, 100 ab 2242 und 500 ab 2242. Die letzten beiden Reihen haben dieselben ersten 100 Versuche. Sie werden getrennt ausgewiesen.
- 500 zusätzliche Stärkespiele, 27 Taktiken mit je 100 Spielen, 100 Pressingpaare sowie 51 Attribute und neun Anweisungen mit je 100 Versuchen. Die höchste Siegquote einer Taktik beträgt 52 %.
- Die technische Unity-Prüfung unter Linux x64 meldet für 233 Dateien null Fehler, null Warnungen und null ungeprüfte Dateien. Unity-EditMode, Laufzeiten auf dem Mac und der Gerätevergleich bleiben offen.

Ausgabe des Quellarchivtests und der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1667
     Passed: 1667
 Total time: 1.8136 Minutes
Bericht/report.md · 396 Partien je Modus · 65/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 571 s
```
