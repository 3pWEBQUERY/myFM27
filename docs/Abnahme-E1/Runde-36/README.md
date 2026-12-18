# Paket 4 · Runde 36 · Schulterblick im Angriffsdrittel

[4AM](Basis.md) · [4AN](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**Keine Freigabe.** 4AN erreicht 64 von 73 Kriterien gegenüber 63 in 4AM. Beim ersten Blick nach der Ballannahme sehen die Spieler in 26 von 27 direkt vergleichbaren Fällen eine freie Anspielstation. In 4AM waren es elf. Über beide Ligareihen hinweg überschreiten noch acht von 72 Teamsaisons die Grenze für wiederkehrende Tormuster, zuvor waren es 17. In beiden Reihen gibt es zu wenige Ecken und zu wenige Tore nach Standards. ME-07 sperrt den Karriereausbau und ME-83 die Übernahme.

## Im 2D-Debugger nachspielen · ME-82

In Unity «Football Legacy → ME-82» öffnen, die ganze Partie wählen und Startwert, Heim-ID, Gast-ID und Zielschritt eintragen. Nach «Neu starten» den genannten Spieler auswählen. Sichtfeld und Anspiel einblenden. Der Zielschritt liegt vier Sekunden vor der Annahme. Der erste Blick folgt einen Schritt nach dem Kontakt.

| Startwert | Heim | Gast | Zielschritt | Spieler | Blick bei Schritt | Freie Nummern 4AM → 4AN | Erste Wahl 4AM | Erste Wahl 4AN |
| ---: | ---: | ---: | ---: | --- | ---: | --- | --- | --- |
| 43 | 2 | 11 | 4197 | Heim Nr. 8 | 4278 | – → 7/11 | Laufpass an Nr. 7 | Fusspass an Nr. 11 |
| 55 | 4 | 2 | 2178 | Heim Nr. 10 | 2259 | – → – | Halten | Halten |
| 89 | 3 | 2 | 630 | Gast Nr. 10 | 711 | – → – | Laufpass an Nr. 11 | Halten |
| 99 | 7 | 2 | 1783 | Gast Nr. 10 | 1864 | – → – | Halten | Halten |
| 109 | 11 | 2 | 318 | Heim Nr. 11 | 399 | – → – | Dribbling | Halten |
| 121 | 2 | 4 | 407 | Gast Nr. 7 | 488 | – → 9/10 | Laufpass an Nr. 6 | Laufpass an Nr. 9 |
| 155 | 2 | 3 | 6987 | Gast Nr. 7 | 7068 | – → 9/10 | Laufpass an Nr. 6 | Laufpass an Nr. 9 |
| 160 | 5 | 2 | 8577 | Gast Nr. 11 | 8658 | – → 10 | Halten | Halten |
| 287 | 2 | 3 | 1468 | Gast Nr. 11 | 1549 | – → – | Dribbling | Dribbling |
| 292 | 5 | 2 | 3117 | Gast Nr. 7 | 3198 | – → 11 | Flanke an Nr. 10 | Flanke an Nr. 11 |
| 363 | 7 | 2 | 9703 | Heim Nr. 11 | 9784 | – → 10 | Halten | Halten |

Für jedes Beispiel stimmen bis einschliesslich Annahme in allen 81 abgefragten Schritten Ball, Spielstand, Abseitslinien und sämtliche angezeigten Spielerdaten beider Versionen überein. Die freien Nummern sind die frisch erkannten kurzen Anspielstationen mit mindestens 2,5 m Abstand zum nächsten Gegner. Die erste Entscheidung kann sich vor der Ausführung ändern.

Die Auswahl nimmt pro Mannschaftsgruppe den ersten passenden Startwert je beobachtetem Verlauf. Vorrang haben neu erkannte oder aus dem Blick geratene freie Optionen. Danach folgen Schüsse nur in einer Version und sonstige Unterschiede der Entscheidung. Die Beispiele dienen der Sichtprüfung und sind keine Häufigkeitsmessung.

**Beispiel mit Startwert 43.** Heim Nr. 8 gewinnt in Schritt 4277 den Ball. Im nächsten Schritt sieht er in 4AN die freien Mitspieler Nr. 7 und 11. In 4AM sieht er beide in diesem Moment nicht im aktuellen Sichtfeld. Er wählt aus der Erinnerung einen Pass in den Lauf von Nr. 7. In Schritt 4328 gewinnt der Gegner den Ball. In 4AN spielt er stattdessen in Schritt 4290 in den Fuss von Nr. 11. Der Pass kommt in Schritt 4322 an. Nach mehreren Zweikämpfen gewinnt der Gegner in Schritt 4374 den Ball. Der bessere erste Pass führt in diesem Beispiel zu keinem Abschluss.

## Der Blick beim ersten Kontakt · ME-10, ME-12 und ME-15

Die Auswertung von 4AM zeigte, dass Team 2 nach einem Kontakt im Angriffsdrittel seltener bis auf 20 m an die Tormitte herankam als seine Gegner. Deshalb wurden die ersten Entscheidungen nach kontrollierten Ballannahmen betrachtet. In 4AM sahen die Empfänger von Team 2 bei 191 von 468 Annahmen mit deutlich vom Tor abgewandtem Körper und mindestens einer freien kurzen Option eine solche Anspielstation.

4AN zieht einen Schulterblick vor, wenn der Feldspieler einen kürzlich beobachteten freien Ball im Angriffsdrittel kontrolliert und die gegnerische Tormitte ausserhalb seines Blickfelds liegt. Der letzte Blick auf den freien Ball darf höchstens 16 Schritte zurückliegen. Eine bereits fällige Umschau bleibt erhalten.

Ist ein kurzer Vorwärtspass aus der Erinnerung möglich, behält der Spieler seine Blickrichtung. Hierfür muss der vorhergesagte Ort eines Mitspielers mindestens 1,8 m weiter vorne und höchstens 18 m entfernt sein. Die letzte Sichtung muss innerhalb der bisherigen Vorausschau von drei Schritten zuzüglich Antizipation liegen. Der Spieler muss weder wissen, ob der Lauf noch andauert, noch ob diese Option tatsächlich frei ist.

Andernfalls blickt er quer zur Körperachse über die dem Tor zugewandte Schulter. Bei exakt gerader Ausrichtung entscheidet der starke Fuss über die Seite. Der Kopf dreht sich unabhängig vom Körper. Erst im so bestimmten Blickfeld werden die beobachteten Kontakte aktualisiert. Der nächste reguläre Schulterblick hängt wie zuvor von der Übersicht ab.

Die Laufziele der Mitspieler und die Bewertung der Passarten wurden nicht geändert. Für die Bewertung eines Zuspiels stehen nun teilweise andere Beobachtungen zur Verfügung. Mannschaftsnummer, Spielstand und Musterhäufigkeit haben keinen Einfluss auf die zusätzliche Blickentscheidung.

## Was der erste Blick bewirkt

Für den [Vergleich der Ballannahmen](Sicht.md) wurden in jeder Version die 132 Ligapartien mit Team 2 ausgewertet. «Frei» bedeutet in dieser Diagnose, dass der Mitspieler nicht im Abseits steht, höchstens 18 m entfernt und mindestens 1,8 m weiter vorne ist und mindestens 2,5 m Abstand zum nächsten Gegner hat. Ein Verteidiger kann den Passweg trotzdem versperren.

Bei jeder Paarung liess sich der erste veränderte Blick vergleichen. Über eine getrennte Abfrage wurden die angezeigten Zustände der 22 Spieler und des Balls bis zur Annahme sowie die Sichtbarkeit der Anspielstationen nachgerechnet. In 27 der 132 Fälle war zum Zeitpunkt des Blickwechsels mindestens eine kurze Option frei.

| Ergebnis dieser 27 Fälle | 4AM | 4AN |
| --- | ---: | ---: |
| Freie Anspielstation frisch gesehen | 11 | 26 |
| Eine solche Option als erstes Ziel gewählt | 5 | 14 |
| Als nächste Aktion einen Pass mit mindestens 1,8 m Raumgewinn angebracht | 3 | 6 |
| Eigener Abschluss innerhalb von sieben Sekunden vor dem nächsten Ballverlust oder Unterbruch | 2 | 3 |

In 16 Fällen erkennt nur 4AN eine freie Option, in einem nur 4AM. Bei den angekommenen Pässen mit Raumgewinn ist der Anstieg weniger eindeutig. In der Hauptreihe steigt die Zahl von null auf vier. In der Gegenprobe sinkt sie von drei auf zwei. Ein zusätzlicher Abschluss in der kleinen Stichprobe lässt keinen sicheren Schluss auf die Torhäufigkeit zu.

**Alle Annahmen mit deutlich vom Tor abgewandtem Körper und kurzer freier Option.** In den später auseinanderlaufenden Partien sieht Team 2 diese Option in 440 von 499 Fällen statt 191 von 468. Bei seinen Gegnern sind es 521 von 591 statt 331 von 626. Die Verbesserung der Sichtbarkeit tritt bei beiden Seiten in allen drei gemessenen Abstandsgruppen auf. Die Zahl eigener Abschlüsse von Team 2 innerhalb der folgenden sieben Sekunden steigt von 30 auf 34. Bei den Gegnern sinkt sie von 83 auf 80.

**Spielaufbau.** In [64 541 Ballbesitzfolgen von 4AN](Aufbau.md) kommt Team 2 insgesamt auf 786 Schüsse und 92 Tore. In 4AM waren es 706 und 78. In der Gegenprobe steigt die Zahl der Schüsse lediglich von 349 auf 355. Bei 1 350 von 7 541 Angriffen mit Kontakt im Angriffsdrittel kommt Team 2 bis auf 20 m an die Tormitte heran. Das entspricht 17,9 %. Die Gegner erreichen 28,2 %. Die bessere Sichtbarkeit allein schliesst diese Lücke nicht.

## Szene 9 · Distanzschuss vor tiefem Block

Das Labor prüft einen Abschluss der Heimmannschaft innerhalb der ersten fünf Sekunden. Der Schuss kann nach einer Weiterleitung von einem anderen Spieler kommen. Startwert 2242 und Grenzen von 3 bis 75 % sind bei allen Versionen gleich. Die ersten 100 Versuche sind Teil der Reihe mit 500 Versuchen.

| Version | Mit Schuss von 100 | Startwerte mit Schuss | Mit Schuss von 500 |
| --- | ---: | --- | ---: |
| 4AM | 3 | 2271, 2283, 2292 | 32 |
| Vorprobe | 1 | 2283 | 23 |
| 4AN | 3 | 2271, 2283, 2292 | 32 |

| Startwert | Blick in Schritt 46 | Erste Wahl 4AM | Erste Wahl Vorprobe | Erste Wahl 4AN | Schuss in 4AN |
| ---: | --- | --- | --- | --- | ---: |
| 2271 | Nr. 7 | Laufpass | Fusspass | Laufpass | 90 |
| 2292 | Nr. 7 | Laufpass | Fusspass | Laufpass | 92 |

Die Vorprobe zieht den Blick zur Tormitte vor, obwohl der Mitspieler für den Doppelpass im vorherigen Schritt sichtbar war. In 4AN bleibt bei einer noch aktuellen kurzen Anspielstation der bisherige Blick erhalten. Die beiden angegebenen Schüsse kommen so wieder zustande. Die Vorprobe wurde nach Verfehlen der Kontrollgruppe verworfen. Für sie liegt keine abgeschlossene Ligaabnahme vor.

## Ligavergleich · Kapitel 11.9 und 27

| Messgrösse | 4AM ab 42 | 4AN ab 42 | 4AM ab 1042 | 4AN ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 175 / 87 / 134 | 161 / 94 / 141 | 168 / 92 / 136 | 177 / 85 / 134 |
| Tore | 1155 | 1161 | 1153 | 1133 |
| Tore je Spiel | 2,917 | 2,932 | 2,912 | 2,861 |
| Torlose Spiele | 16 | 33 | 23 | 19 |
| Schüsse je Mannschaft | 11,770 | 11,938 | 12,061 | 11,963 |
| Schüsse aufs Tor | 33,67 % | 33,80 % | 33,67 % | 33,45 % |
| Passquote | 79,41 % | 79,34 % | 79,31 % | 79,29 % |
| Fouls je Mannschaft | 10,319 | 10,139 | 10,211 | 10,308 |
| Ecken je Mannschaft | 4,201 | 4,370 | 4,465 | 4,268 |
| Tore nach Standards | 250 | 255 | 247 | 267 |
| Anteil nach Standards | 21,65 % | 21,96 % | 21,42 % | 23,57 % |
| Kopfballanteil | 16,19 % | 16,11 % | 17,61 % | 17,48 % |
| Verwandelte / geschossene Strafstösse | 87 / 103 | 79 / 97 | 68 / 92 | 77 / 103 |
| Team-Saisons über 15 % von je 36 | 10 | 5 | 7 | 3 |
| Gruppen über 15 % / Tore daraus | 11 / 49 | 5 / 24 | 9 / 28 | 3 / 13 |
| Höchster Anteil | 4 von 13 (30,77 %) | 4 von 19 (21,05 %) | 3 von 11 (27,27 %) | 4 von 15 (26,67 %) |

Ab Startwert 42 ändern sich gegenüber 4AM 396 von 396 Spielverläufen und 358 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AM 396 von 396 Spielverläufen und 360 Endresultate.

**Mustergrenze.** Insgesamt überschreiten acht von 72 Teamsaisons die Grenze, zuvor 17 von 72. Davon entfallen fünf auf die Hauptreihe und drei auf die Gegenprobe. Team 2 überschreitet die Grenze noch in einer von sechs Saisons. In der dritten Saison der Gegenprobe trifft es viermal bei 15 Toren nach zentralem Aufbau mit zwei bis vier Pässen, mittlerem Tempo und Innenseitenabschluss. Dies entspricht 26,67 %. In der Hauptreihe ist der höchste Anteil bei Team 3 mit vier von 19 Toren zu finden.

Alle betroffenen Angriffe sind in der [Hauptreihe](Tore-4AN.md) und [Gegenprobe](Tore-Gegenprobe.md) mit Zielschritt und Torlinienübertritt nachspielbar. Die [Verteilung der Muster](Torgruppen.md) enthält zusätzlich zwei Vergleichsrechnungen. Die Messregeln und Grenzwerte bleiben unverändert. Jede Überschreitung in einer abgeschlossenen Saison bleibt auch bei mehr Spielen bestehen. Die Abnahme über mindestens 10 000 Ligapartien wurde deshalb für diesen Stand nicht gestartet.

| Weitere Prüfung | Ziel | 4AN ab 42 | 4AN ab 1042 |
| --- | ---: | ---: | ---: |
| Heimsiege | 42–46 % | 40,66 % | 44,70 % |
| Remis | 23–27 % | 23,74 % | 21,46 % |
| Auswärtssiege | 28–33 % | 35,61 % | 33,84 % |
| Torlose Spiele | 6–9 % | 8,33 % | 4,80 % |
| Tore nach der Pause | 53–57 % | 55,73 % | 54,63 % |
| Strafstösse je Spiel | 0,25–0,35 | 0,245 | 0,260 |
| Verwandelte Strafstösse | 74–80 % | 81,44 % | 74,76 % |

Beide Reihen erreichen den Zielbereich für Tore je Partie und Tore nach der Pause. Die Hauptreihe erreicht erstmals in diesem Vergleich auch den Korridor für torlose Spiele. In der Gegenprobe fehlen dafür fünf torlose Spiele. Die Reihen werden für die Prüfung getrennt beurteilt.

## Was nach Ecken passiert · ME-15, ME-50 und ME-52

Das Labor zählt Treffer nach Ecken, direkten und indirekten Freistössen und Strafstössen innerhalb von zehn Sekunden ohne gegnerische Kontrolle. Die Quote liegt in beiden Reihen unter dem Mindestwert von 25 %. Die [Auswertung aller 6 841 zugesprochenen Ecken](Ecken.md) trennt die Zusprache, die Ausführung und den nächsten Ballkontakt. Die Nachsimulation bestätigt für beide Mannschaften jeder Partie die Zahl der Ecken und die Zahl der Tore daraus.

In 618 Fällen war die erste protokollierte Aktion der angreifenden Mannschaft nach der Ecke eine Klärung. Daraus entstanden acht Angriffe mit mindestens einem Schuss und ein Tor. 329 dieser Abläufe endeten mit einem indirekten Freistoss. Bei allen 329 wurde Abseits protokolliert. 321-mal traf es den Eckschützen selbst, ohne weiteren Pass oder Schuss zwischen Klärung und Abseitspfiff. Das betrifft 169 Fälle der Hauptreihe und 152 der Gegenprobe.

Die Ausnahme vom Abseits gilt bei direkter Annahme der Ecke. Bei der Weiterleitung eines Mitspielers zählt dessen Kontaktzeitpunkt. Zwei getrennt über die Spielabfrage geprüfte Beispiele zeigen, dass der Schütze bei dieser Weiterleitung noch näher zur Grundlinie steht als Ball und zweitletzter Gegner.

| Startwert | Heim | Gast | Zielschritt | Eckschütze | Ecke | Weiterleitung | Vorsprung zur Abseitslinie | Pfiff |
| ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: |
| 45 | 4 | 9 | 21726 | Heim Nr. 11 | 21806 | Nr. 7 in 21841 | 4,516 m | 21872 |
| 1043 | 2 | 11 | 18278 | Gast Nr. 11 | 18358 | Nr. 9 in 18395 | 5,541 m | 18433 |

**Nächster Prüfpunkt.** Nach dem Eckball orientiert sich der Schütze zum Strafraum. Zu untersuchen ist, ob er sich rechtzeitig hinter dem Ball anbieten kann und ob die auf den Flügel gerichtete Klärung eine sichtbare legale Anspielstation berücksichtigt. Die Abseitsregel bleibt bestehen. Der Befund belegt noch nicht, wie viele zusätzliche Torchancen ein anderer Laufweg ermöglichen würde.

## Tests und Nachweise

- **Fehler zuerst nachgestellt.** Der erste Testentwurf platzierte den ankommenden Ball bei der Kontrolle mit Blick nach vorne versehentlich hinter dem Empfänger. Nach Berichtigung schlugen in 4AM sechs der zehn neuen Fälle fehl. Die Vorprobe bestand 294 ausgewählte Tests, verfehlte aber die Kontrollgruppe in Szene 9. Ihre Ligamessung wurde abgebrochen. In der erweiterten Testreihe reproduzierten zwei Tests den überflüssigen Blick beim Doppelpass. 4AN besteht 298 ausgewählte Tests einschliesslich aller 14 neuen Fälle.
- **Projekt und Archiv.** Im Arbeitsverzeichnis, beim Commit und aus dem frisch entpackten Quellarchiv bestanden jeweils 1 810 Tests. Die Referenzpartie mit Startwert 42 und den Teams 1 und 2 endet 2:1. In beiden Modi stimmen die Schrittzahl von 111 360 und alle 33 374 Ereignisse überein. Für die Liga bildet das Labor mit diesem Startwert eine andere Paarung.
- **ME-80 und ME-81.** Alle 792 Ligaspiele stimmen zwischen Voll- und Schnelllauf im Verlauf überein. Die 30 Szenen bestehen bei je 100 Versuchen ab 42, 1042 und 2242 sowie 500 ab 2242. Die 500 enthalten die ersten 100 Versuche dieser Gruppe. Die 500 Stärkespiele, 27 Taktiken mit je 100 Spielen, 100 Pressingpaare, 51 Attribute und neun Anweisungen werden getrennt von den Ligaspielen ausgewertet.
- **ME-82.** Die 200 technischen Wiedergaben aus 157 verschiedenen Partien mit insgesamt 457 Toren erreichen die vorgesehenen Schritte. Die elf Beispiele zur Annahme und die beiden Beispiele zu Ecken sind über die Spielabfrage geprüft. Die persönliche Sichtung bleibt offen.
- **Plattform.** Die Berechnungen liefen unter Linux x64. Die strenge Unity-Projektprüfung für 6000.7.0f1 meldet bei 233 Dateien keine Fehler, Warnungen oder ungeprüften Dateien. Unity-Editor, Mac-Build und Gerätemessungen wurden für diesen Stand nicht ausgeführt.

```text
Test Run Successful.
Total tests: 1810
     Passed: 1810
 Total time: 1.2351 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 532 s
```
