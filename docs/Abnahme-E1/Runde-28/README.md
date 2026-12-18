# Paket 4 · Runde 28 · Schüsse aufs Tor und Paraden

[4AC](Basis.md) · [4AD](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [43 Tore der Hauptreihe](Tore-4AD.md) · [23 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messregeln](../../MESSPROTOKOLL-E1.md)

**Paket 4 bleibt nach ME-07 und ME-83 gesperrt.** 63 von 73 Kriterien sind erfüllt. Die neue Wertung korrigiert alle 325 in 4AC identifizierten Fehlschüsse. Die Hauptreihe erreicht 29,35 % Schüsse aufs Tor. Bei 9 203 Schüssen braucht es für mindestens 32 % wenigstens 2 945. Mit 2 701 fehlen 244. Die zweite Startreihe bestätigt das Problem mit 28,59 %.

Die Abnahme erfordert mindestens 10 000 Ligapartien. Schon die drei abgeschlossenen Saisons der Hauptreihe verletzen die 15-%-Grenze, die für jede Mannschaft in jeder Saison gilt. Zusätzliche Partien können diese Verletzungen nicht mehr beheben. Die Entwicklungsmessung endet deshalb nach 396 Ligapartien je Modus. Die unabhängige Gegenprobe, Stärkespiele und Taktikversuche fliessen nicht in diese Zahl ein.

## Was der Torwart tatsächlich verhindert · ME-31, ME-41 und SPI-17

Die Statistik zählt eine Parade, wenn der Ball ohne Eingriff im Tor gelandet wäre und der Schütze mit demselben Abschluss kein Tor mehr erzielt. Die Simulation setzt für diese Prüfung die bereits berechnete Flugbahn ab dem Ende des Kontaktschritts mit einer Ballkopie fort. Sie verwendet Drall, Schwerkraft, Rasen, Pfosten und Latte des Spiels. Ein schon im Kontaktschritt erkannter Austritt gilt unmittelbar. Die Berechnung verändert weder den Ball im Spiel noch den Zufallszustand.

Der Torwartkontakt bleibt als Ereignis erhalten. Sein Erfolgsmerkmal entscheidet, ob der Torwart eine Parade und die zugehörigen Notenpunkte erhält. Geht der Ball nach der Berührung ins Tor, zählt der Schuss genau einmal als Schuss aufs Tor. Das gilt auch für die drei Treffer in der Hauptreihe, bei denen die erste Flugbahn am Tor vorbeigeführt hätte. In der Strafstossszene zählt ein ins Tor abgelenkter Schuss. Ein anschliessender neuer Schuss gehört nicht mehr zum Strafstoss.

| Kennzahl | Hauptreihe ab 42 | Gegenprobe ab 1042 |
| --- | ---: | ---: |
| Ligapartien je Modus | 396 | 396 |
| Schüsse | 9 203 | 9 098 |
| In 4AC als aufs Tor gewertet | 3 026 | 2 917 |
| In 4AD als aufs Tor gewertet | 2 701 | 2 601 |
| Quote in 4AD | 29,349125 % | 28,588701 % |
| Torwartkontakte bei Schüssen | 2 102 | 1 999 |
| Davon erfolgreiche Paraden | 1 707 | 1 633 |
| Davon Treffer nach Kontakt | 70 | 50 |
| Davon Kontakte bei Fehlschüssen | 325 | 316 |
| Alle Tore | 1 036 | 1 014 |
| Tore je Partie | 2,616 | 2,561 |
| Gleicher physischer Ablauf wie 4AC | 396 von 396 | 396 von 396 |
| Durch Wertungen geänderte Prüfsummen | 251 | 239 |

In der Hauptreihe entstehen 994 Tore aus einem als Schuss erfassten Abschluss. Zusammen mit den 1 707 erfolgreichen Paraden ergibt das genau 2 701 Schüsse aufs Tor. Weitere 42 Tore entstanden aus anderen Aktionen. Bei den 325 gestrichenen Fehlschüssen würde der Ball ohne Torwart 216-mal ausserhalb des Tors die Grundlinie und siebenmal die Seitenlinie überqueren. Weitere 102 Bälle kämen zum Stillstand.

## Nachspielen in ME-82

Im Unity-Editor «Football Legacy → ME-82» öffnen, die ganze Partie wählen und nach Eingabe der Werte «Neu starten» drücken.

| Beobachtung | Startwert | Heim | Gast | Zielschritt | Schuss | Kontakt |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Spieler 25 schiesst neben das Tor. Torwart 584 fängt ohne Parade. | 42 | 12 | 1 | 13561 | 13641 | 13661 |
| Kopfball von Spieler 24 auf das linke Tor, abgewehrt | 42 | 12 | 1 | 19049 | 19129 | 19151 |
| Vollspannschuss von Spieler 607 auf das rechte Tor, abgewehrt | 42 | 12 | 1 | 49903 | 49983 | 49998 |
| Spieler 184 trifft erst durch die Ablenkung in Schritt 69050 | 227 | 3 | 4 | 68959 | 69039 | 69040 |
| Spieler 608 trifft trotz Kontakt in Schritt 12156 | 54 | 12 | 3 | 12058 | 12138 | 12149 |

Die unveränderte Einzelprüfung auf den beiden Bibliotheken meldet für die ersten drei Fälle in 4AC eine Abweichung und in 4AD keine. Die Auswertung der gesamten Hauptreihe bestätigt jede Korrektur gegen die schon vor der Änderung aufgezeichneten Flugbahnen.

## Schusswahl und Angriffsmuster

| Schussart | Abschlüsse | Aufs Tor | Anteil | Tore | Korrigierte Fehlschüsse |
| --- | ---: | ---: | ---: | ---: | ---: |
| Vollspann | 4 879 | 1 098 | 22,50 % | 319 | 116 |
| Innenseite | 1 783 | 730 | 40,94 % | 369 | 106 |
| Schlenzer | 1 508 | 412 | 27,32 % | 161 | 40 |
| Kopfball | 1 033 | 461 | 44,63 % | 145 | 63 |

3 371 der 4 126 Schüsse ausserhalb des Strafraums sind Vollspannschüsse. Davon gehen 639 aufs Tor. Bei 2 195 würde der Ball ohne weitere Kontakte die Grundlinie seitlich neben dem Tor überqueren. Bei 326 läge er zwischen den Pfosten über der Latte. Für 111 dieser 3 371 Abschlüsse fehlt die ungestörte Flugbahn ab dem Ende des Schussschritts. Die nächste Untersuchung sollte bei der Wahl des Ziels, der Abweichung vom Ziel und dem Druck beim Abschluss ansetzen. Die Gruppen unterscheiden sich auch in Distanz und Schusswinkel. Ihre Trefferquoten belegen deshalb keine generelle Überlegenheit einer Schusstechnik.

In der Hauptreihe überschreiten elf von 36 Team-Saisons die 15-%-Grenze. Das Maximum liegt bei drei von zehn Treffern von Team 2 in Serie eins. Fünf der 13 zu häufigen Gruppen betreffen schnelle zentrale Angriffe mit höchstens einem Pass und einem Vollspannabschluss. Bei zwölf dieser 17 Tore gab es gar keinen Pass, bei zehn erfolgte der Schuss im Strafraum. Die Gegenprobe enthält fünf Überschreitungen in fünf Team-Saisons mit einem Maximum von fünf aus 22 Toren. Die Messregel bleibt unverändert.

## Woher die Ecken kommen

In der Hauptreihe fehlen 660 Ecken bis zur Untergrenze von 3 564. Die Zusprache zählt auch dann, wenn die Spielzeit vor der Ausführung endet. Eine Folgeecke ist eine Ecke, bei der die unmittelbar vorherige Spielfortsetzung ebenfalls eine Ecke war. Die Zuordnung stützt sich auf den letzten Ballkontakt, protokollierte Körperblocks und die Aktion beim Übertritt der Grundlinie.

| Letzte Aktion | Ecken | Davon Folgeecken |
| --- | ---: | ---: |
| Klärung | 1 268 | 577 |
| Erfolgreiche Parade | 903 | 123 |
| Torwartkontakt bei Fehlschuss | 177 | 25 |
| Körperblock eines Schusses | 72 | 4 |
| Anderer Körperblock | 237 | 35 |
| Pass | 165 | 8 |
| Übrige Fälle | 82 | 6 |
| **Gesamt** | **2 904** | **778** |

493 der 778 Folgeecken entstehen direkt aus einer Kopfabwehr zur eigenen Torlinie. 177 Ecken nach einem Torwartkontakt bei einem Fehlschuss bleiben regelkonform erhalten. Die Korrektur der Schussstatistik verändert keine Spielfortsetzung.

## Verfehlte Vorgaben der Hauptreihe

| Kriterium | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Unentschieden | 21,969697 % | 23–27 % |
| Auswärtssiege | 34,343434 % | 28–33 % |
| Schüsse aufs Tor | 29,349125 % | 32–38 % |
| Fouls je Team | 9,944444 | 10–13 |
| Ecken je Team | 3,666667 | 4,5–5,5 |
| Standardtore inkl. Strafstösse | 20,559846 % | 25–32 % |
| Kopfballtore | 13,996139 % | 14–20 % |
| Häufigstes Muster je Team und Saison | 30 % | 0–15 % |

## Prüfung und Grenzen · ME-04, ME-80 bis ME-83, QS-01 und QS-02

- Quellstände `12e2e4c` und `7b31b97`, identische Spieldaten. Alle 792 Paarungen wurden in beiden Modi gespielt und separat nachgerechnet. Die Prüfsumme umfasst Bewegung, Entscheidungen, Ballzustand, Zufall und Ereignisse. In einer Kopie der Ereignisse wurden ausschliesslich die früheren Erfolgsmerkmale des Schusses und des Torwartkontakts wieder eingesetzt. Die alte Prüfsumme wurde in allen 792 Fällen exakt wiederhergestellt. Von den Mannschaftswerten ändert sich nur die Zahl der Schüsse aufs Tor.
- Die zusätzliche Ballkopie vor dem Schritt des Eingriffs bestätigt in 2 071 Fällen die frühere Flugbahn bis zum identischen Endpunkt. Bei 31 Kontakten fielen Schuss und Berührung in denselben Schritt. Für diese lag bereits die Kontrolle aus 4AC innerhalb des Schritts vor. Die Notenstatistik wurde für jede Mannschaft und jeden Torwart gegen die erfassten Ereignisse geprüft.
- Alle 30 Szenen bestehen bei 100 Versuchen ab 42 und bei 100 sowie 500 Versuchen ab 2242. Die kleinere Reihe ab 2242 ist in der grösseren enthalten. Bei 500 Versuchen sinken die Schüsse aufs Tor in Szene 13 von 343 auf 328 und in Szene 21 von 400 auf 383. Kein Zielkorridor wurde angepasst.
- Alle 500 Stärkespiele liefern identische Ergebnisse. 27 Taktiken mit je 100 Spielen erreichen höchstens 46 % Siege. 100 Pressingpaare sowie 51 Attributwirkungen und neun Anweisungen werden getrennt geprüft. 200 technische Wiedergaben ersetzen die menschliche Plausibilitätsprüfung nicht.
- 13 von 22 gezielten Prüfungen scheiterten mit 4AC. Alle 22 bestehen in 4AD. Die gesamte Testsuite besteht auch aus dem entpackten Git-Archiv unter Linux x64 mit .NET 8. Die Unity-CLI prüft 233 Dateien ohne Fehler und Warnungen. Die Prüfung im Unity-Editor und auf dem Mac steht aus.

Ausgabe des Quellarchivtests und der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1653
     Passed: 1653
 Total time: 1.3218 Minutes
Bericht/report.md · 396 Partien je Modus · 63/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 518 s
```
