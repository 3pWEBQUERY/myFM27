# 4S · Wer erreicht die Flanke?

**Die Karriere bleibt gesperrt.** Der Versuch verbessert die Ergebnisverteilung und die Verwertung der Strafstösse. Er verschlechtert die Torausbeute in beiden Stichproben. In der Hauptreihe erfüllt 4S **62 von 73** Kriterien gegenüber 64 in 4R. Zehn Kriterien sind verfehlt. Die menschliche Sichtprüfung ist offen. Der Stand `0d5a44e` bleibt auf dem Entwicklungszweig `e1/paket-4-abnahme`.

[Bericht 4R](Basis.md) · [Bericht 4S](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [34 Tore der Hauptmessung](Tore-4S.md) · [31 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

## Eine Szene im 2D-Debugger

Im Unity-Editor den Stand 4S öffnen. Unter **Football Legacy → ME-82** die ganze Partie wählen, die Werte eintragen und «Neu starten» drücken. «Laufziel», «Deckung» und «Sichtfeld» einblenden. Die Zahlen in der Spalte «Schritt» sind Simulationsschritte von je 50 ms.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Ecke | Kopfball | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 267 | 2 | 8 | 76472 | 76552 | 76594 | 76604 |

| Schritt | Beobachtung beim Heimverteidiger mit Spieler-ID 61 |
| ---: | --- |
| 76585 | Der Verteidiger ist 0,60 m vom Schützen entfernt. Sein Laufziel liegt aber noch 2,197 m neben dem späteren Kontaktpunkt des Balls. |
| 76589 | Der Verteidiger sieht Ball und Schützen neu. Er korrigiert sein Ziel bis auf 0,205 m an den späteren Kontaktpunkt. Ihm bleiben fünf Schritte, also 0,25 s, für eine Distanz von 2,187 m bis zum Ballkontakt. |
| 76594 | Spieler 390 köpft. Der nächste gegnerische Feldspieler steht noch 1,945 m vom Ball entfernt. Die Reichweite für das Luftduell beträgt 1 m. |

Der tatsächliche Kontaktpunkt ist nur für die nachträgliche Auswertung bekannt. Die Simulation entscheidet anhand der jeweiligen Wahrnehmung. Im zweiten Beispiel mit Startwert **208**, Heim-ID **2**, Gast-ID **10** und Zielschritt **38487** hat der nächste Feldspieler während des gesamten Flugs kein Ziel innerhalb eines Meters um den späteren Kontaktpunkt. Beim Kopfball in Schritt 38608 ist er 1,566 m entfernt.

## Was die Freigabe verhindert

Pro Stichprobe wurden drei vollständige Saisons mit zwölf erfundenen Teams und je 132 Partien der obersten Schweizer Liga gespielt. Ein Angriffsmuster darf höchstens 15 % der Tore eines Teams in einer Saison ausmachen. In der ersten Serie erzielt Team 2 zweimal aus demselben Strafstossmuster ein Tor. Bei elf Treffern sind das 18,18 %. In der Gegenprobe erzielt Team 2 drei seiner elf Treffer aus demselben Freistossmuster. Das ergibt 27,27 %.

Diese abgeschlossenen Saisons verfehlen die Vorgabe unabhängig von weiteren Spielen. Die Entwicklungsmessungen liefern deshalb keinen Abnahmenachweis über mindestens 10 000 Partien. Die Modi laufen paarweise mit derselben Physik. Ihre Ergebnisse und SHA-256-Verläufe stimmen für jedes der 396 Spiele beider Reihen je Build überein. Die Gegenprobe, Zwischenstände und Zusatzversuche bleiben von der Hauptmessung getrennt.

| Kennzahl | 4R ab 42 | 4S ab 42 | 4R ab 1042 | 4S ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 1 055 | 939 | 1 039 | 977 |
| Tore je Partie | 2,664 | 2,371 | 2,624 | 2,467 |
| Heimsiege / Remis / Auswärtssiege | 161 / 107 / 128 | 180 / 104 / 112 | 164 / 98 / 134 | 179 / 99 / 118 |
| Torlose Partien | 30 | 45 | 26 | 34 |
| Schüsse / davon aufs Tor | 9 497 / 3 232 | 8 841 / 2 975 | 9 505 / 3 248 | 8 890 / 3 097 |
| Schüsse aus dem Strafraum | 5 187 | 4 755 | 5 257 | 4 755 |
| Kopfballtore | 190 | 203 | 205 | 202 |
| Strafstösse verwandelt / ausgeführt | 54 / 76 | 71 / 91 | 88 / 105 | 70 / 88 |
| Team-Saisons über 15 % von 36 | 10 | 8 | 5 | 7 |
| Auffällige Gruppen / Tore darin | 14 / 47 | 11 / 34 | 8 / 32 | 9 / 31 |

Von den zehn betroffenen Team-Saisons der Hauptreihe in 4R bleibt eine auch in 4S über der Grenze. Sieben weitere kommen hinzu. In der Gegenprobe verbleiben zwei von fünf, fünf kommen hinzu. Die vier auffälligen Eckballmuster der Hauptreihe ergeben 18 Tore, fünf Gruppen aus dem laufenden Spiel zehn, ein Freistossmuster vier und ein Strafstossmuster zwei. Für die 34 Treffer aus 28 Spielen wurden 227 Ereignisse ohne Lauf- und Spielfortsetzungseinträge ausgewertet.

### Verfehlte Kriterien der Hauptreihe

| Prüfung | 4S | Ziel |
| --- | ---: | ---: |
| Partien je Modus | 396 | mindestens 10 000 |
| Tore je Partie | 2,371 | 2,6–3,0 |
| Ecken je Team | 4,086 | 4,5–5,5 |
| Strafstösse je Partie | 0,230 | 0,25–0,35 |
| Partien ohne Tor | 11,364 % | 6–9 % |
| Tore nach der Pause | 52,609 % | 53–57 % |
| Schüsse aus dem Strafraum | 53,784 % | 55–65 % |
| Kopfballtore | 21,619 % | 14–20 % |
| Häufigstes Muster je Team und Saison | 18,182 % | höchstens 15 % |
| Grösster Anstieg der Siegquote | 28,144 Prozentpunkte | höchstens 25 |

Zur Stärkekurve kommen 500 separate Paarungen hinzu. Der grösste Sprung liegt zwischen den Gruppen mit 21–35 und mehr als 35 Punkten Unterschied. Die stärkere Mannschaft gewinnt 124 von 184 bzw. 107 von 112 Spielen. Gewertet werden die ungerundeten Quoten.

## Was die Abwehr anders macht

**Übergabe einer Flanke.** Ein Verteidiger überlässt die Flugbahn einem näheren Mitspieler, wenn dieser den Ball gemäss letzter Beobachtung rechtzeitig erreichen kann. Die Rechnung berücksichtigt Geschwindigkeit, Beschleunigung, Bremsweg, Höhe und Kontaktweite. Bei einer engen Deckung während einer Flanke legt der Verteidiger sein Ziel an die ballseitige Schulter des Angreifers. Er schätzt dessen Ort vier Schritte voraus und berücksichtigt den Lauf zur Torlinie dabei nur einmal.

**Absicherung eines Konters.** Bei einem frisch gesehenen zentralen Dribbling Richtung Tor versucht der nächste geeignete Feldspieler zwischen Ball und Tor die Schussbahn zwei bis sechs Meter vor dem Angreifer zu schliessen. Die Regel berücksichtigt unter anderem die Entfernung zum Tor, einen sichtbaren Mitspieler in Zweikampfentfernung und den Schutz einer zweiten Spitze näher am Tor. Diese Entscheidungen greifen für beide Mannschaften ohne Bezug zu Identitäten, Torquoten oder bisherigen Angriffsmustern.

| Stand ab 42, je 396 Spiele pro Modus | Schüsse | Tore | Kopfballtore | Team-Saisons über 15 % |
| --- | ---: | ---: | ---: | ---: |
| 4R | 9 497 | 1 055 | 190 | 10 |
| Mit Reichweitenprüfung bei der Übergabe | 9 462 | 952 | 212 | 10 |
| Zusätzlich Absicherung zentraler Konter | 8 829 | 982 | 208 | 13 |
| 4S mit zusätzlicher Schulterdeckung | 8 841 | 939 | 203 | 8 |

Die einzelnen Schritte ändern jeweils alle 396 Spielverläufe. Die Unterschiede der Endergebnisse belegen deshalb keine eindeutige Ursache. Beim Hinzufügen der Konterabsicherung sinkt die Zahl der Schüsse um 633. Die Torausbeute sinkt bereits im ersten Versuch mit der Reichweitenprüfung.

### Entscheidungen aus denselben Spielsituationen

Aus 19 Partien von 4R stammen 453 Stellungen vor vier Kontertoren von Spieler 183 und 26 ersten Kopfabschlüssen von Team 8 nach Ecken. Pro Durchgang wurden 1 260 Entscheidungen je Build verglichen. Mit einer neu aufgebauten Wahrnehmung und ausgeglichener Taktik ändert sich bei den Kontern keine der 177 Entscheidungen. Unter 24 torseitigen Beobachtungen in der Nähe sind dabei nur dreimal Ball und Schütze zugleich bekannt.

Mit den bisherigen Sichtungen, der Blickrichtung und dem Teamplan aus der Partie sind Ball und Schütze in allen 24 Fällen bekannt. Für 4R stimmen Ziel, Tempo und Deckung des Schützen in allen 177 Entscheidungen mit dem vollständigen Spiel überein. 4S ändert vier davon. Bei Startwert 45 und Schritt 69666 zielt Spieler 432 nun 6,0 m vor den Angreifer und 0,265 m seitlich versetzt. Bisher waren es 13,866 m und 4,805 m. Die drei anderen Änderungen betreffen Spieler 114 bei Startwert 95.

Bei den Ecken ändern sich mit der bisherigen Wahrnehmung 322 von 1 083 Entscheidungen. Bei 4R liegt das Ziel in einer von 105 Zuteilungen zum Schützen im Abstand von 0,60–0,98 m zu dessen fortgeschriebener Position. Bei 4S sind es 55 von 103. Die Versuche verwenden für beide Builds denselben Versuchszufall. Sie isolieren einzelne Entscheidungen. Über den Ausgang eines weitergespielten Angriffs geben sie keine Auskunft.

### Der tatsächliche Ballkontakt nach Ecken

In der ersten Serie führt Team 8 in 4R 89 Ecken aus, in 4S sind es 104. Die Zahl der ersten Kopfabschlüsse steigt von 26 auf 31, die Tore daraus sinken von neun auf sechs. In der gesamten Hauptmessung liegen die Kopfballtore aus den auffälligen Eckballgruppen dagegen bei 13 und 18. Die folgenden Zeilen beschreiben jeweils eine Auswahl und dürfen sich überschneiden.

| Auswahl | Kopfbälle | Kein Feldspieler im Radius von 1 m | Nah genug, Sprunghöhe reicht nicht | Luftduell |
| --- | ---: | ---: | ---: | ---: |
| Team 8, Serie 1, 4R | 26 | 14 | 3 | 9 |
| Team 8, Serie 1, 4S | 31 | 15 | 8 | 8 |
| Tore aus auffälligen Eckballgruppen, 4R | 13 | 4 | 3 | 6 |
| Tore aus auffälligen Eckballgruppen, 4S | 18 | 12 | 2 | 4 |

Bei zwölf der 18 Treffer in 4S ist kein gegnerischer Feldspieler im Radius. In elf dieser zwölf Fälle ist der Schütze während der letzten zehn Schritte vor dem Kopfball zumindest zeitweise einem Verteidiger zugeteilt. Bei sieben der zwölf Fälle liegt in dieser halben Sekunde kein einziges Laufziel eines gegnerischen Feldspielers im Radius um den späteren Kontaktpunkt. In fünf Fällen erreicht mindestens ein Laufziel diesen Bereich, der Spieler selbst kommt zu spät. Die Messung erfasst in 4S 7 790 Feldspielerpositionen vom Eckstoss bis zum Kopfball. Sie betrifft nur die ausgewählten Tore.

### Wo die Abschlüsse fehlen

Ein Angriff mit Dribbling enthält mindestens einen entsprechenden Ballkontakt des Teams seit dem letzten Ballgewinn, der Spielfortsetzung, dem Periodenwechsel oder dem letzten eigenen Schuss. Damit kann auch ein Mitspieler des Schützen gedribbelt haben. Die Distanz bezieht sich auf die Torlinie. Zum Zentrum zählen Schussorte bis 13,5 m seitlich der Tormitte.

| Schüsse nach Dribbling | 4R | 4S | Tore 4R | Tore 4S |
| --- | ---: | ---: | ---: | ---: |
| Zentrum bis 11 m | 863 | 781 | 205 | 159 |
| Zentrum über 11 bis 16,5 m | 2 266 | 1 877 | 208 | 173 |
| Zentrum über 16,5 bis 20 m | 1 607 | 1 335 | 73 | 43 |
| Zentrum über 20 bis 32 m | 1 658 | 1 701 | 30 | 21 |
| Seitlich oder weiter als 32 m | 12 | 6 | 2 | 0 |
| Gesamt | 6 406 | 5 700 | 518 | 396 |

Zwischen 11 und 20 m fehlen 661 Schüsse und 65 direkt zugeordnete Tore. Angriffe ohne Dribbling ergeben 3 091 bzw. 3 141 Schüsse mit 493 bzw. 495 Toren. Weitere 44 bzw. 48 Treffer ohne zugeordneten Schuss zählen zum Spielergebnis. Damit sind alle 1 055 bzw. 939 Tore erfasst.

## Prüfungen und nächste Arbeit

- 26 neue Testfälle. Alle 1 383 .NET-Tests bestanden im Prüfbuild, beim Commit und aus dem entpackten Projekt. Die strikte Unity-Projektprüfung mit erwarteter Version 6000.7.0f1 meldete bei 233 Dateien keine Fehler oder Warnungen. Die Messungen liefen unter Linux x64. Für 4S fehlen ein Lauf im Unity-Editor und die Prüfung auf dem Mac.
- Alle 30 Szenen bestanden mit je 100 Startwerten ab 42 und mit je 500 ab 2242. Die ersten 100 der zweiten Reihe bestanden auch separat und werden nur einmal gezählt.
- 51 Attribute und neun Anweisungen zeigen die geforderten Wirkungen. Bei 100 Pressingpaaren steigen Ballgewinnhöhe, gegnerische Abseitsfälle und Raum hinter der Abwehr. 27 Taktiken mit je 100 Partien erreichen höchstens 49 % Siege.
- Die technische Prüfung erreichte alle 200 gezogenen Zielschritte in 157 verschiedenen Partien mit 320 Toren. Die Verläufe stimmten überein. Alle 200 menschlichen Bewertungen bleiben offen.
- Als Nächstes bei denselben zentralen Dribblings den Zeitpunkt der Absicherung, freie Anspielstationen und die anschliessende Schusswahl vergleichen. Bei den Eckbällen die Fälle ohne rechtzeitiges Ziel von jenen mit zu spätem Antritt trennen. Die PRD-Grenzen und das Messverfahren bleiben unverändert. ME-07 und ME-83 sperren die Übernahme und Paket 5.
