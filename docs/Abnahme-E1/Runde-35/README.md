# Paket 4 · Runde 35 · Stellung zum Ball beim Vollspann

[4AL](Basis.md) · [4AM](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**Keine Freigabe.** 4AM erreicht 63 von 73 Kriterien gegenüber 64 in 4AL. Die Torzahl pro Partie liegt in beiden Gruppen im Zielbereich. Der bisherige Vollspann aus seitlicher Rücklage tritt in keiner der 792 Partien mehr auf. In der Hauptreihe überschreiten aber zehn statt sieben Teamsaisons die Mustergrenze. Auch Standardtore, Ecken und torlose Spiele sind in beiden Gruppen zu selten. ME-07 sperrt den Karriereausbau und ME-83 die Übernahme.

## Im 2D-Debugger nachspielen · ME-82

Im Unity-Editor «Football Legacy → ME-82» und die ganze Partie wählen. Startwert, Heim-ID, Gast-ID und Zielschritt eintragen. Nach «Neu starten» den angegebenen Schützen wählen. Zwischen Zielschritt und Schuss liegen vier Sekunden. Bis zum Kontakt sind alle 80 abgefragten Schritte in den angezeigten Vergleichsdaten identisch.

| Startwert | Heim | Gast | Zielschritt | Schütze | Schuss | Art in 4AM | Tempo 4AL / 4AM in m/s | Tor in 4AL | Tor in 4AM |
| ---: | ---: | ---: | ---: | --- | ---: | --- | ---: | ---: | ---: |
| 76 | 2 | 10 | 32444 | Gast Nr. 10 | 32524 | Innenseite | 26,46 / 20,40 | 32538 | – |
| 65 | 10 | 9 | 2119 | Gast Nr. 11 | 2199 | Innenseite | 32,66 / 25,32 | – | 2208 |
| 196 | 11 | 8 | 466 | Gast Nr. 11 | 546 | Innenseite | 33,76 / 28,52 | 558 | 560 |
| 43 | 2 | 11 | 22373 | Gast Nr. 11 | 22453 | Innenseite | 29,52 / 22,92 | – | – |
| 237 | 3 | 8 | 3661 | Gast Nr. 10 | 3741 | Vollspann | 43,08 / 38,92 | 3752 | – |
| 338 | 4 | 8 | 4766 | Heim Nr. 10 | 4846 | Vollspann | 21,74 / 20,62 | – | 4859 |
| 55 | 4 | 2 | 29947 | Heim Nr. 10 | 30027 | Vollspann | 26,38 / 26,34 | 30040 | 30040 |
| 42 | 12 | 1 | 23428 | Gast Nr. 10 | 23508 | Vollspann | 24,96 / 24,96 | – | – |

In 4AL sind alle ausgewählten Abschlüsse Vollspannschüsse. Je Kontaktart und vorkommendem Torergebnis der beiden Versionen steht hier der erste passende Startwert der Hauptreihe. In beiden Versionen muss der Ball seit einem Schritt unterwegs sein. Ein Tor muss innerhalb von zwei Sekunden fallen. Das Tempo ist der horizontale Betrag nach dem ersten Bewegungsschritt. Die Torspalte jeder Version zeigt den Schritt des Treffers oder einen Strich bei einem Abschluss ohne Tor. Die Beispiele zeigen einzelne Verläufe. Die Häufigkeiten stehen im Vergleich aller Schüsse.

**Startwert 76.** Der Ball liegt beim Schuss von Gast Nr. 10 in Schritt 32524 um 19,7 cm hinter und 50,5 cm neben ihm. In 4AL fällt in Schritt 32538 das Tor. In 4AM pariert der Torwart genau in diesem Schritt. Das Spiel wird in Schritt 32553 in der Ecke fortgesetzt. Die Gegenrichtung zeigt Startwert 65. Gast Nr. 11 trifft in 4AM nach einem Kontakt des Gegners. In 4AL behält dieser den Ball.

Die acht Beispiele lassen sich in der jeweiligen Projektfassung über die angegebene Kombination aus Startwert und Vereins-IDs nachspielen. Die abgefragten Positionen, Schussarten, Geschwindigkeiten und Torereignisse stehen in den Prüfberichten. Das technische Nachspielen ersetzt die persönliche Sichtprüfung nicht.

## Was sich beim Kontakt ändert · ME-14, ME-21, ME-22 und ME-32

Bei vier der elf untersuchten Tore von Team 10 in 4AL lag der Ball seitlich hinter dem Standbein. Die Flugbahn führte am Körper vorbei, aber der Schütze konnte den Fuss trotzdem mit vollem Schwung durchziehen. Alle elf Stellen sind in der [Schussauswertung](Abschluesse.md) aufgeführt.

Die Stellung wird entlang und quer zur gewählten Schussrichtung gemessen. Liegt der Ball mehr als 11 cm hinter und mindestens 27 cm neben dem Spieler, führt er ihn mit der Innenseite, wenn er sonst mit Vollspann schiessen würde. Direkt hinter dem Standbein legt er ihn wie bisher zuerst zur Seite. Für den freien Vollspann sinkt mit der Entfernung zum Ball der Anteil der Schusskraft, der über den Grundimpuls der Innenseite hinausgeht.

| Abstand zwischen Schütze und Ball | Grundtempo vor Anlauf und Streuung |
| --- | ---: |
| Bis 45 cm | 27,8 m/s |
| 85 cm | 25,2 m/s |
| 125 cm | 22,6 m/s |

Die Werte dazwischen folgen einer linearen Abstufung. Sie verwenden denselben Entfernungsbereich wie der bestehende Fehler bei gestrecktem Kontakt. Der Anteil aus dem Anlauf bleibt erhalten. Die Regeln greifen ausschliesslich für Feldspieler aus dem laufenden Spiel bei einer Ballhöhe unter 49 cm. Die Grenzwerte sind Modellentscheidungen. Weder die Zielkorridore noch das Verfahren zur Bestimmung der Angriffsmuster wurden geändert.

## Vergleich am selben Ballkontakt

In 4AL gab es in den beiden Ligareihen 1 043 und 1 008 flache Vollspannschüsse aus seitlicher Rücklage. In 4AM gibt es in beiden Gruppen keinen mehr. Diese Gesamtzahlen beschreiben verschiedene Spielverläufe. Für den direkten Vergleich wurde je Partie nur der erste Schuss mit einer abweichenden Schussart oder Ballbewegung ausgewertet. Bei allen 792 Paarungen stimmen die erfassten Ausgangsdaten dieses Schusses überein.

| Änderung am ersten abweichenden Schuss | Fälle | Tore 4AL | Tore 4AM | Nur 4AL trifft | Nur 4AM trifft |
| --- | ---: | ---: | ---: | ---: | ---: |
| Wechsel zur Innenseite | 228 | 17 | 11 | 8 | 2 |
| Weniger Kraft beim gestreckten Vollspann | 564 | 31 | 28 | 7 | 4 |
| Zusammen | 792 | 48 | 39 | 15 | 6 |

Bei den direkt vergleichbaren Abschlüssen fallen neun Tore weniger. Der gesamte Spielverlauf ändert sich danach bei jeder Paarung. In der Hauptreihe sinkt die Zahl aller Tore um 78, in der Gegenprobe steigt sie um sechs. Daraus lässt sich kein verlässlicher Rückgang der Gesamtzahl ableiten. Die [Schussauswertung](Abschluesse.md) trennt die Gruppen und nennt die Geschwindigkeiten.

## Ligavergleich · Kapitel 11.9 und 27

| Messgrösse | 4AL ab 42 | 4AM ab 42 | 4AL ab 1042 | 4AM ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 177 / 92 / 127 | 175 / 87 / 134 | 177 / 94 / 125 | 168 / 92 / 136 |
| Tore | 1233 | 1155 | 1147 | 1153 |
| Tore je Spiel | 3,114 | 2,917 | 2,896 | 2,912 |
| Torlose Spiele | 17 | 16 | 17 | 23 |
| Schüsse je Mannschaft | 11,976 | 11,770 | 11,745 | 12,061 |
| Schüsse aufs Tor | 33,16 % | 33,67 % | 33,23 % | 33,67 % |
| Passquote | 79,55 % | 79,41 % | 79,43 % | 79,31 % |
| Fouls je Mannschaft | 10,486 | 10,319 | 10,236 | 10,211 |
| Ecken je Mannschaft | 4,240 | 4,201 | 4,340 | 4,465 |
| Tore nach Standards | 269 | 250 | 270 | 247 |
| Anteil nach Standards | 21,82 % | 21,65 % | 23,54 % | 21,42 % |
| Kopfballanteil | 17,03 % | 16,19 % | 17,79 % | 17,61 % |
| Verwandelte / geschossene Strafstösse | 83 / 101 | 87 / 103 | 68 / 87 | 68 / 92 |
| Team-Saisons über 15 % von je 36 | 7 | 10 | 8 | 7 |
| Gruppen über 15 % / Tore daraus | 9 / 34 | 11 / 49 | 8 / 34 | 9 / 28 |
| Höchster Anteil | 11 von 39 (28,21 %) | 4 von 13 (30,77 %) | 4 von 18 (22,22 %) | 3 von 11 (27,27 %) |

Ab Startwert 42 ändern sich gegenüber 4AL 396 von 396 Spielverläufen und 361 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AL 396 von 396 Spielverläufen und 364 Endresultate.

**Zielkorridore.** Die mittlere Torzahl liegt in beiden Gruppen zwischen 2,6 und 3,0. Der Anteil der Schüsse aufs Tor liegt in beiden bei rund 33,67 %. Beide Werte liegen im Soll. Für mindestens 6 % torlose Partien wären je 24 nötig. Die Hauptreihe erreicht 16, die Gegenprobe 23. Auch Ecken, Standardtore, Auswärtssiege und die Verwertung der Strafstösse liegen in beiden ausserhalb des jeweiligen Bereichs.

| Weitere Prüfung | Soll | 4AM ab 42 | 4AM ab 1042 |
| --- | ---: | ---: | ---: |
| Unentschieden | 23–27 % | 21,97 % | 23,23 % |
| Auswärtssiege | 28–33 % | 33,84 % | 34,34 % |
| Tore nach der Pause | 53–57 % | 52,9870 % | 53,8595 % |
| Strafstösse je Partie | 0,25–0,35 | 0,260 | 0,232 |
| Verwandelte Strafstösse | 74–80 % | 84,47 % | 73,91 % |

Die ungerundeten Grenzen entscheiden. In der Hauptreihe fallen 612 von 1 155 Toren nach der Pause. Schon ein Treffer mehr in dieser Hälfte würde bei unveränderter Torzahl für 53 % reichen. Die Gegenprobe enthält eigene Ligaspiele und Szenen. Die Experimente zu Taktik, Pressing, Stärke, Attributen und Anweisungen gehören nur zur Hauptmessung.

**Musterhäufigkeit.** In der dritten Serie der Hauptreihe erzielt Team 10 noch fünf von 29 Toren nach demselben schnellen zentralen Angriff mit Vollspann, davon vier unmittelbar ohne Pass. In 4AL waren es elf von 39, davon acht ohne Pass. Auch fünf von 29 überschreiten 15 %. Das Maximum ist nun bei Team 2 mit vier von 13. Die [49 betroffenen Treffer der Hauptreihe](Tore-4AM.md) und die [28 der Gegenprobe](Tore-Gegenprobe.md) sind einzeln nachspielbar.

Aus 7 und 8 betroffenen Teamsaisons in 4AL werden 10 und 7 in 4AM. Die [Aufschlüsselung der Muster](Torgruppen.md) zeigt, wie sich die Fälle auf Schussarten verteilen. In der Hauptreihe fallen fünf Teamsaisons durch Treffer mit der Innenseite auf, vier durch Vollspann und zwei durch Kopfball. Mehrere Gruppen können dieselbe Mannschaft betreffen. Bei einer rechnerischen Neuverteilung nur der Schussart innerhalb derselben übrigen Merkmale wären im Mittel 6,73 und 5,16 Überschreitungen zu erwarten. Das ist eine Vergleichsrechnung mit den tatsächlich beobachteten Toren. Sie ist keine Prognose und hat keinen Einfluss auf die Freigabe.

Ein längerer Lauf kann die Anteile der abgeschlossenen Saisons nicht mehr verändern. Deshalb wurde dieser Stand nach den beiden Entwicklungsreihen nicht für die Abnahme über mindestens 10 000 Partien gestartet.

## Wo Team 2 seine Angriffe verliert

Team 2 überschreitet die 15-%-Grenze in allen sechs untersuchten Saisons von 4AM. Das Team erzielt 19, 11 und 13 Tore in der Hauptreihe und 12, 11 und 12 in der Gegenprobe. In fünf dieser sechs Serien ist bereits der zweite Treffer mit demselben Muster zu viel. Die Verstösse betreffen Strafstösse, Kopfbälle und Angriffe aus dem Spiel. Eine einzige Schussart erklärt die Häufung nicht.

Für den [Vergleich aller 64 051 Ballbesitzfolgen](Aufbau.md) wurden beide Mannschaften in den 132 Spielen mit Team 2 betrachtet. Team 2 hat eine Startelf mit Stärke 91. Seine jeweiligen Gegner kommen im Mittel auf 116. Die folgenden Unterschiede sind Anhaltspunkte für die Untersuchung der Spielzüge. Die Stärke soll weiter wirksam sein.

| Angriffe in beiden Gruppen zusammen | Team 2 | Gegner |
| --- | ---: | ---: |
| Angekommene Pässe mit mindestens 10 m Raumgewinn | 7 710 | 7 393 |
| Ballgewinn im mittleren Längsdrittel | 12 678 | 14 629 |
| Davon mit Kontakt im Angriffsdrittel | 2 104 | 3 574 |
| Alle Ballbesitzfolgen mit Kontakt im Angriffsdrittel | 7 311 | 10 717 |
| Davon bis auf 20 m an die Tormitte herangekommen | 1 264 | 3 074 |
| Davon mit mindestens einem Abschluss | 499 | 1 634 |
| Schüsse insgesamt | 706 | 2 079 |

Team 2 erreicht aus dem Angriffsdrittel in 17,3 % der Fälle die letzten 20 m vor der Tormitte. Die Gegner kommen auf 28,7 %. Von diesen Angriffen bringen die beiden Seiten 39,5 % bzw. 53,2 % zum Abschluss. Der Unterschied ist schon vor dem Schuss sichtbar.

**Nächste Untersuchung für ME-10, ME-12 und ME-15.** Bei Ballannahmen im Angriffsdrittel die tatsächlich sichtbaren Passwege, die Laufziele freier Mitspieler und den ersten Gegnerkontakt vergleichen. Zu prüfen ist, ob freie Anspielstationen rechtzeitig erkannt werden. Die Analyse sollte für beide Seiten dieselben Entfernungen und Druckverhältnisse anlegen. Ein Bonus für eine bestimmte Mannschaft würde diesen Befund nicht erklären.

## Tests und Nachweise

- **Erstlauf.** Im Entwurf des neuen Tests waren der Name des direkten Freistosses und der Attributzugriff beim Torwart fehlerhaft. Mit korrigiertem Testaufbau scheiterten in 4AL sechs von acht Fällen. Die seitliche Rücklage führte zum Vollspann und bei 85 cm Abstand betrug der Impuls ohne Anlauf 1 389 statt der erwarteten 1 260 ± 5 mm je Schritt. In 4AM bestehen alle acht neuen Fälle sowie alle 367 ausgewählten Tests einschliesslich dieser acht.
- **Quellstand.** Je 1 796 Tests im Projekt, beim Commit und aus einem frisch entpackten Quellarchiv bestanden. Die Referenz mit Startwert 42 und den Teams 1 und 2 endet 1:1. In beiden Modi stimmen die Schrittzahl von 110 760 und alle 32 045 Ereignisse überein. Die Liga verwendet bei diesem Startwert eine andere Paarung.
- **ME-80 und ME-81.** In beiden Ligareihen stimmen die Verläufe der beiden Modi in allen je 396 Partien überein. Alle 30 Szenen bestehen bei jeweils 100 Versuchen ab 42, 1042 und 2242 sowie 500 Versuchen ab 2242. Letztere enthalten die ersten 100 dieser Gruppe. Die 500 zusätzlichen Stärkespiele, 27 Taktiken zu je 100 Spielen, 100 Pressingpaare, 51 Attribute und neun Anweisungen werden getrennt von der Ligastichprobe geprüft. Die höchste Siegquote einer Taktik beträgt 46 %. Alle 51 Attribute und alle neun Anweisungen zeigen die verlangte Wirkung.
- **ME-82.** Die 200 technischen Wiedergaben mit 157 verschiedenen Partien und 469 Toren erreichen die vorgesehenen Schritte. Acht weitere Beispiele sind in beiden Ständen über die Spielabfrage geprüft. Die persönliche Sichtung steht aus.
- **Plattform.** Die Berechnungen liefen unter Linux x64. Die strenge Unity-Projektprüfung für 6000.7.0f1 erfasste 233 Dateien ohne Fehler, Warnungen oder ungeprüfte Dateien. Unity-Editor, Mac-Build und Gerätemessungen wurden für diesen Stand nicht ausgeführt.

```text
Test Run Successful.
Total tests: 1796
     Passed: 1796
 Total time: 1.4842 Minutes
Bericht/report.md · 396 Partien je Modus · 63/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 560 s
```
