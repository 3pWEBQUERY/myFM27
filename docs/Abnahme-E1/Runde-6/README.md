# 4H · Flanken, Folgeecken und schnelle Ballgewinne

**Die Match-Engine bleibt gesperrt.** 4H erfüllt 63 von 73 Prüfzeilen, 4G erfüllte 65. Die Zahl der Team-Saisons mit wiederkehrenden Tormustern über 15 % sinkt von sieben auf sechs. Gleichzeitig steigt der höchste Anteil auf **fünf von 17 Toren oder 29,41 %**. In der Stichprobe fallen zu wenige Tore und es gibt zu wenige Ecken. ME-07 sperrt weiterhin Paket 5 und die Karriere. ME-83 erlaubt keine Übernahme.

[4G](Basis.md) · [4H](Kandidat.md) · [Vergleich](Vergleich.md) · [Alle 21 betroffenen Tore in ME-82](Tore-4H.md) · [Kontakthöhen in 4G](Flug-4G.md)

## Was sich verändert hat

In 4G konnte die Abwehr einen unerreichbaren Punkt als Ziel für einen Abfanglauf wählen. Bei Startwert 42 lag der letzte berechnete Punkt 23,434 m vom späteren Kontakt entfernt. Die frühere Messung der Höhe unmittelbar nach der Ballannahme ergab stets 110 mm. Vor der Annahme sprangen die sieben untersuchten Bälle einmal auf und erreichten beim Kontakt Höhen zwischen 439 und 1 352 mm.

- `b227149` korrigiert die Suche der Verteidiger nach dem ersten erreichbaren Punkt. Dabei zählen Sichtung, Flug samt Aufprall, Untergrund, Sprunghöhe und Bewegung beider Spieler. Die Abwehr berücksichtigt bei Kopfballklärungen vor dem eigenen Tor die eigene Laufrichtung und beobachteten Druck. Im Zweikampf bleibt die Reichweite für jeden Kandidaten gleich. Ein Schulterblick gibt keinen Zugriff auf unbeobachtete Ballbewegungen.
- `7d909f2` verwendet für beide Teams dieselbe Flugberechnung auf Grundlage ihrer jeweiligen Beobachtungen. Je weiter ein Spieler bei einem Kopfball seitlich zum Ball reichen muss, desto schwieriger wird das gezielte Umlenken aufs Tor. Seine Kopfballtechnik fliesst in diese Entscheidung ein.

Die Änderungen betreffen ME-10, ME-11, ME-15, ME-16, ME-25, ME-26, ME-30, ME-32 und ME-50. Die Kriterien und die Einteilung der Angriffsmuster aus dem [Messprotokoll](../../MESSPROTOKOLL-E1.md) blieben unverändert.

## Dieselben drei Saisons in vier Fassungen

Jede Fassung durchlief dieselben 396 Ligapartien mit den Startwerten 42 bis 437 in beiden Modi. Die erste Schweizer Liga umfasst zwölf Teams. Jeder Verein spielt je Serie elfmal zu Hause und elfmal auswärts. Die Zwischenstände dienten der Fehlersuche. Ihre Taktikversuche wurden nach der Ligamessung abgebrochen.

| Fassung | Tore | Tore je Spiel | Ecken je Team | Team-Saisons über 15 % | Höchster Anteil |
|---|---:|---:|---:|---:|---:|
| 4G | 1 074 | 2,712 | 4,862 | 7/36 | 22,58 % |
| Abfanglauf der Abwehr und Zweikampf | 942 | 2,379 | 6,298 | 7/36 | 25,00 % |
| Zusätzlich Kopfballabwehr | 867 | 2,189 | 4,302 | 13/36 | 27,78 % |
| 4H mit gemeinsamer Flugberechnung | 994 | 2,510 | 3,991 | 6/36 | 29,41 % |

### Was nach einer Ligaecke geschieht

| Fassung | Zugesprochen | Ausgeführt | Nächste Spielfortsetzung ebenfalls Ecke | Direkte Kopfabwehren | Davon direkt zur nächsten Ecke |
|---|---:|---:|---:|---:|---:|
| 4G | 3 851 | 3 815 | 1 549 | 1 409 | 1 129 |
| Abfanglauf der Abwehr und Zweikampf | 4 988 | 4 930 | 2 690 | 2 785 | 2 296 |
| Zusätzlich Kopfballabwehr | 3 407 | 3 375 | 1 196 | 1 908 | 899 |
| 4H | 3 161 | 3 134 | 982 | 1 169 | 689 |

Die letzte Spalte zählt nur Abwehrkopfbälle aus der ursprünglichen Flanke in Richtung der eigenen Torlinie, auf die ohne weitere Spielerberührung eine Ecke für dasselbe angreifende Team folgt. Die Ligastatistik zählt zugesprochene Ecken. Eine vor dem Abpfiff zugesprochene Ecke kann ohne Ausführung bleiben. Die Zahlen zeigen, wie sich die vollständigen Partien entwickelt haben. Nach der ersten abweichenden Aktion können sich auch alle späteren Ausgangslagen unterscheiden.

In 4H fallen 179 von 994 Toren aus einem Angriffsmuster nach Ecke, in 4G waren es 233 von 1 074. Die Zahl der Überschreitungen nach Ecken sinkt von fünf auf zwei. Die Eckenzahl unterschreitet jetzt den Sollbereich von 4,5 bis 5,5 je Team.

### Kontrollversuch mit gleich ausgelösten Ecken

Pro Paarung wurden beide Teams als Angreifer von beiden Seiten geprüft. Bei allen 1 584 Ausgangslagen stimmen unter anderem Startwert, Ausführungsschritt, Spielerpositionen, Zielspieler und Ballimpuls zwischen den Fassungen überein. Die Zuordnung folgt dem im Passereignis erfassten Kontaktspieler. Eine Aktion ohne zugeordneten Spieler zählt separat. Abschlüsse und Tore betreffen die ersten acht Sekunden bis zum Ballverlust oder Spielunterbruch.

| Fassung | Abwehr | Torhüter | Angriff | Ohne Zuordnung | Abschlüsse | Tore |
|---|---:|---:|---:|---:|---:|---:|
| 4G | 885 | 39 | 637 | 23 | 354 | 80 |
| Abfanglauf der Abwehr und Zweikampf | 1 254 | 32 | 285 | 13 | 154 | 36 |
| Zusätzlich Kopfballabwehr | 1 254 | 32 | 285 | 13 | 154 | 36 |
| 4H | 768 | 28 | 776 | 12 | 422 | 73 |

Mit der neuen Flugberechnung ausschliesslich für die Abwehr fiel die Zahl der Kontakte des Angriffs von 637 auf 285. In 4H liegt sie bei 776. In 391 Fällen war dabei ein gegnerischer Feldspieler weniger als 1,50 m entfernt, in 4G in 210 Fällen. Diese kontrollierten Ausgangslagen zählen separat und fliessen in keine Ligaquote ein.

## Weshalb Team 5 die Grenze überschreitet

In Serie 2 erzielt Team 5 fünf Tore nach einem Ballgewinn im mittleren Drittel der Feldbreite, höchstens einem Pass und einem platzierten Schuss in weniger als sieben Sekunden. Bei vier Toren nimmt Team 5 dem Gegner den Ball innerhalb von 0,80 Sekunden nach dessen Ballgewinn wieder ab. Bei Startwert 239 fängt Spieler 237 einen Pass ab.

| Startwert | Zeit bis zur Rückeroberung | Spieler bei Ballgewinn | Pässe | Schütze | Abstand zur Torlinie | Nächster gegnerischer Feldspieler zum Schussort |
|---:|---:|---:|---:|---:|---:|---:|
| 205 | 0,55 s | 237 | 1 | 236 | 7,333 m | 0,437 m |
| 226 | 0,15 s | 237 | 0 | 237 | 10,420 m | 3,605 m |
| 239 | – | 237 | 0 | 237 | 4,388 m | 5,539 m |
| 249 | 0,50 s | 232 | 0 | 232 | 3,179 m | 0,301 m |
| 305 | 0,80 s | 235 | 0 | 235 | 4,468 m | 0,528 m |

Die Positionen der Gegner stammen vom Ende des Schussschritts. Die Nähe allein belegt keine Möglichkeit zum Block. Alle fünf Tore wurden mitsamt Vorgeschichte erneut berechnet und gegen die gespeicherten Verläufe geprüft.

Über alle drei Serien folgen in 4H von 128 schnellen direkten Toren aus dem Zentrum mit bekannter Abschlussart 77 auf zwei Ballgewinne innerhalb von weniger als einer Sekunde. In 4G waren es 103 von 167.

### Vergleich mit erfolglosen Angriffen desselben Vereins

In den 66 Spielen von Team 5 wurden alle 8 315 Ballgewinne in der mittleren Zone der Feldbreite erfasst. Die Tabelle beschränkt sich auf Rückeroberungen durch einen Zweikampf innerhalb von weniger als einer Sekunde nach dem gegnerischen Ballgewinn. Der Angriff zählt bis zum zweiten Pass, dem nächsten Ballverlust, einer Spielfortsetzung oder dem Ablauf von sieben Sekunden. Eine Angriffsfolge mit mehreren Schüssen zählt in der dritten Spalte einmal.

| Serie | Schnelle Rückeroberungen im Zweikampf | Davon mit Schuss | Tore | Davon platziert |
|---|---:|---:|---:|---:|
| 1 | 217 | 15 | 2 | 2 |
| 2 | 186 | 15 | 5 | 4 |
| 3 | 179 | 15 | 1 | 0 |

Vier der fünf platzierten Tore des häufigsten Musters in Serie 2 fallen nach einer solchen Rückeroberung. Der fünfte platzierte Treffer folgt auf den abgefangenen Pass bei Startwert 239. Die Zahl der Angriffe mit Schuss ist in allen drei Serien gleich, die Torzahl schwankt stark. Die nächste Prüfung gilt der Kontrolle bei der Ballannahme und der Reaktion beider Spieler, insbesondere bei Rückeroberungen nach nur drei Rechenschritten.

## Stand der Abnahme

| Kennzahl | Ziel | 4G | 4H |
|---|---:|---:|---:|
| Tore je Partie | 2,6–3,0 | 2,712 | 2,510 |
| Heimsiege | 42–46 % | 43,94 % | 41,67 % |
| Unentschieden | 23–27 % | 28,28 % | 29,04 % |
| Auswärtssiege | 28–33 % | 27,78 % | 29,29 % |
| Torlose Spiele | 6–9 % | 9,09 % | 8,84 % |
| Ecken je Team | 4,5–5,5 | 4,862 | 3,991 |
| Strafstösse je Partie | 0,25–0,35 | 0,230 | 0,197 |
| Verwandelte Strafstösse | 74–80 % | 71,43 % | 65,38 % |
| Schüsse aus dem Strafraum | 55–65 % | 56,16 % | 54,87 % |
| Höchster Musteranteil | bis 15 % | 22,58 % | 29,41 % |

Die Auswertung verwendet ungerundete Werte. Für 4H stimmen alle 396 Ergebnisse und Verlaufsprüfsummen der beiden Modi überein. Gegenüber 4G haben sich alle 396 Verläufe geändert. In beiden Ausführungen zählt jedes Tor erst nach dem physischen Überqueren der Torlinie.

- **Simulation und Tests.** 78 neue Fälle seit 4G. 892 von 892 Tests bestanden unter .NET 8 im Release-Build und erneut aus dem entpackten Projekt. Das Referenzspiel 42 endete 3:0 mit 111 320 Schritten und 32 100 Ereignissen in beiden Modi. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnungen. Die Unity-EditMode-Tests auf dem Mac stehen aus.
- **Labor.** Alle 30 Szenen bestanden mit je 100 Läufen. Auch die separate Reihe mit je 500 Läufen ab Startwert 2242 bestand. In Szene 28 kam der Angriff in 61 von 100 und 313 von 500 Versuchen zum Kopfball. Die Obergrenze beträgt 65 %. Die 500 zusätzlichen Stärkespiele zählen ausschliesslich zur Stärkekurve.
- **Taktik.** Das Labor bestätigte die Wirkung aller 51 Attribute und neun Anweisungen in je 100 Versuchen. Die 100 Vergleichspaare erfüllten alle drei Pressingkriterien. Im Vergleich der 27 Taktiken mit je 100 Spielen lag die höchste Siegquote bei 48 %. Die Obergrenze liegt bei 60 %.
- **Wiedergabe.** Alle 200 vorgegebenen Zeitpunkte liessen sich mit Einzelschritten reproduzieren. Sie stammen aus 157 verschiedenen Partien mit 377 Toren. Kein Zeitpunkt wurde durch einen Menschen bewertet. Die Sichtprüfung bleibt offen.
- **Abnahmelauf.** Sechs vollständige Team-Saisons verfehlen bereits die für jede Saison geltende Obergrenze. Zusätzliche Partien können diese Überschreitungen nicht aufheben. Für 4H wurde deshalb kein Lauf über mindestens 10 000 Ligapartien gestartet. Frühere Messungen werden nicht angerechnet.
