# 4O · Ecken, Luftduelle und Torwartposition

**Paket 4 bleibt gesperrt.** 63 von 73 Kriterien sind erfüllt, neun verfehlt und die menschliche Sichtprüfung ist offen. Vier weitere Werte liegen im Zielbereich. Die Auswärtssiege erreichen 32,58 %, die Schüsse aufs Tor 32,27 %, die Strafstossverwertung 77,65 % und die Siegquote bei einem Stärkeunterschied über 35 beträgt 93,75 %. Kein zuvor erfülltes Kriterium geht verloren.

Die Teams erzielen 2,24 statt der geforderten 2,6 bis 3,0 Tore pro Partie. Zwölf der 36 Team-Saisons überschreiten die Grenze von 15 % für ein einzelnes Angriffsmuster. Bei Verein 1 entfällt die frühere Häufung der Eckballtore. Er erzielt in Serie 3 jedoch sieben von 33 Toren mit einem schnellen zentralen Angriff und Vollspann.

[Basis 4N](Basis.md) · [Kandidat 4O](Kandidat.md) · [Vergleich](Vergleich.md) · [50 Tore im Debugger](Tore-4O.md) · [Projektstatus](../../STATUS.md)

## Welchen Unterschied machen die längeren Ecken?

Für den Vergleich wurden dieselben 396 Paarungen der obersten Schweizer Liga je Stand und Modus gespielt. Die drei Serien mit je 132 Partien beginnen mit den Startwerten 42, 174 und 306. «Nur Flug» bezeichnet den Versuch aus [Runde 12](../Runde-12/README.md). Er verändert gegenüber 4N ausschliesslich die Abgabe bei Eckbällen. 4O kombiniert diese Änderung mit der Spielerauswahl im Luftduell, der Positionierung des Torhüters und der Ausführung gestreckter Kopfbälle.

| Merkmal | 4N | Nur Flug | 4O |
|---|---:|---:|---:|
| Ligatore | 890 | 979 | 886 |
| Tore je Partie | 2,25 | 2,47 | 2,24 |
| Ecken | 3 563 | 3 235 | 3 372 |
| Tore nach Eckballmustern | 159 | 231 | 142 |
| Davon per Kopf | 105 | 196 | 112 |
| Alle Kopfballtore | 173 | 267 | 158 |
| Kopfballanteil | 19,44 % | 27,27 % | 17,83 % |
| Schüsse aufs Tor | 2 939 | 2 987 | 3 042 |
| Torlose Partien | 39 | 29 | 44 |
| Team-Saisons mit mindestens einer Überschreitung | 11 / 36 | 12 / 36 | 12 / 36 |

In 4O liegt der Anteil der Kopfballtore innerhalb der geforderten 14 bis 20 %. Die 158 Kopfballtore verteilen sich auf 1 208 Versuche. Die Abwehr klärt 651 hohe Ecken per Kopf unmittelbar zur nächsten Ecke. In 4N waren es noch 869. Die Gesamtzahl der Ecken liegt mit 4,26 je Team und Spiel unter der Untergrenze von 4,5.

### Verein 1 in allen 66 Partien

Als erster Kopfabschluss zählt ein Kopfball nach der Ecke vor einem weiteren protokollierten Pass, Schuss, Ballkontakt, einer Parade, einem Ballgewinn oder einer neuen Spielfortsetzung. Das ist enger gefasst als ein Tormuster, das auch einen zweiten Abschluss enthalten kann. Alle 66 Verläufe je Fassung wurden vollständig nachgespielt und mit den Prüfsummen beider Modi verglichen.

| Nach Ecken von Verein 1 | 4N | Nur Flug | 4O |
|---|---:|---:|---:|
| Ausgeführte Ecken | 301 | 298 | 339 |
| Erste Kopfabschlüsse | 90 | 66 | 75 |
| Davon durch den vorgesehenen Empfänger | 3 | 39 | 42 |
| Aufs Tor | 43 | 44 | 40 |
| Tore aus diesen Abschlüssen | 19 | 25 | 13 |
| Treffer bei höchstens 5,50 m zur Torlinie | 11 / 40 | 14 / 17 | 7 / 19 |
| Treffer bei mehr als 80 cm Abstand zum Ball | 2 / 13 | 5 / 5 | 2 / 15 |

Bei Verein 1 liegt in 4O kein Eckballmuster mehr über 15 %. Die unterschiedlichen Schussorte und Laufwege erschweren es, die Wirkung einzelner Änderungen aus dem Saisonergebnis abzulesen. Dazu dienen die getrennten Prüfungen im Archiv.

### Vier Prüfungen mit festgelegten Ausgangslagen

1. **Eckballhöhe (ME-30, ME-33).** Alle acht kontrollierten Flanken aus den vier Ecken hatten im alten Stand den Boden vor der Zielebene berührt. 4O berücksichtigt die Abbremsung in allen drei Raumrichtungen. Für Ecken entfällt die bisherige Obergrenze von 590 mm je 50 ms für die senkrechte Startgeschwindigkeit. Bei allen 1 701 ungestreuten Flanken schnitt der Ball die Zielebene im Sinkflug zwischen 1,634 und 1,715 m Höhe. Die Abweichung vom Sollwert 1,68 m blieb kleiner als der Ballradius von 11 cm. Der freie Flug bleibt nach der Abgabe unverändert.
2. **Sprungreichweite (ME-25).** Im Versuch mit der einzelnen Flugkorrektur war bei neun von 24 protokollierten Luftduellen kein gegnerischer Feldspieler in Reichweite. Beim Startwert 352 und Schritt 39 163 stand der nächste Verteidiger 507 mm entfernt. Zur Höhe von 2 529 mm fehlten ihm noch 336 mm. Jetzt prüft die Simulation die Höhe vor der Auswahl des nächsten Spielers je Mannschaft. Ein erreichbarer zweiter Spieler bleibt so im Rennen.
3. **Stellungsspiel (ME-40 bis ME-42).** Bei 55 von 85 Sichtungen hoher Hereingaben aus den untersuchten Torszenen des Flugversuchs ändert sich das Laufziel des Torhüters. Bei Startwert 49 war der Ball am Ende der bisherigen 14 Schritte noch 6,708 m hoch. 4O verfolgt die freie Flugbahn bis auf Fanghöhe. Am Schussschritt 58 198 steht der Torhüter in 4O nur 0,21 m seitlich der Tormitte, zuvor 3,05 m. Der identische Kopfball von Spieler 24 geht in beiden Fassungen bei 58 207 ins Tor.
4. **Gestreckter Kopfball (ME-32).** In 34 Partien des Flugversuchs wurde bei je einem der 66 ersten Kopfabschlüsse nur der Ballimpuls ausgetauscht. Vorgeschichte, Spieler, Anflug, Ziel und erwartete Tore stimmen jeweils überein. Bei höchstens 45 cm horizontalem Abstand zur Spielerachse bleiben alle 18 Verläufe identisch. Bei den übrigen 48 Abschlüssen behält der Ball einen Teil seiner Quer- und Höhenbewegung. Der Umfang hängt von der Kopfballtechnik und vom Abstand ab. 26 statt 30 Versuche erreichen das Tor, 13 statt 15 treffen. Sechs frühere Tore entfallen und vier neue kommen hinzu. Die Grenze von 45 cm und die Gewichtung sind Modellannahmen.

## Warum die Abnahme weiterhin scheitert

In der Stichprobe fehlen 144 Tore bis zur Untergrenze von 2,6 je Partie. Die 44 torlosen Spiele enthalten 906 Schüsse, davon 233 aufs Tor. Bei höchstens 9 % dürften 35 Spiele torlos bleiben. Nur 95 der 4 185 Schüsse ausserhalb des Strafraums führen zum Tor. Von 5 243 Abschlüssen im Strafraum treffen 749. Weitere 42 Tore entstehen ohne zugeordneten Schuss, etwa nach Klärungen oder Flanken. Gezählt wird der vollständige Torlinienübertritt.

| Verfehlte Untergrenze | Ist | Erforderlich bei 396 Spielen |
|---|---:|---:|
| Treffer | 886 | 1 030 |
| Heimsiege | 165 | 167 |
| Fouls beider Teams | 7 608 | 7 920 |
| Platzverweise | 58 | 60 |
| Ecken | 3 372 | 3 564 |
| Strafstösse | 85 | 99 |

Diese Anzahlen veranschaulichen den Abstand bei gleichem Stichprobenumfang. Die Engine bestimmt keinen Ausgang aus den Sollwerten. Am deutlichsten weichen die Distanzabschlüsse von der eigenen Chancenbewertung ab. Bei 4 185 Schüssen ausserhalb des Strafraums standen den 95 Toren 328,2 erwartete Tore gegenüber. Das ist ein Anlass, sowohl die Schussausführung als auch die Schätzung zu überprüfen.

### 13 Überschreitungen in zwölf Team-Saisons

Sieben Gruppen beginnen im laufenden Spiel, fünf bei Ecken und eine beim Strafstoss. [Alle 50 Tore aus 43 Partien](Tore-4O.md) sind mit 534 Ereignissen ohne Lauf- und Restart-Einträge belegt. Der grösste Anteil beträgt 25 % bei Verein 2 in der zweiten Serie. Zweimal führen schnelle zentrale Angriffe mit Vollspann zum Tor, bei insgesamt acht Treffern.

Verein 1 trifft in der dritten Serie siebenmal auf diese Art. Das sind 21,21 % seiner 33 Tore. Die Angriffe beginnen mit drei gewonnenen Zweikämpfen, zwei abgefangenen Pässen und zwei Ballverlusten des Gegners. Vier Tore fallen nach einem Pass und drei ohne Pass. Die einzelnen Abläufe unterscheiden sich, fallen jedoch gemäss [Messprotokoll](../../MESSPROTOKOLL-E1.md) in dieselbe Gruppe.

**Wiederholung im Match-Labor.** Im Unity-Editor über «Football Legacy → ME-82» die ganze Partie wählen. Startwert, Vereins-IDs und Zielschritt übernehmen und «Neu starten» wählen. Die Angaben gelten für 4O.

| Szene | Startwert | Heim / Gast | Zielschritt | Abschluss | Tor |
|---|---:|---:|---:|---:|---:|
| Torwartposition bei hoher Ecke | 49 | 1 / 3 | 58 072 | 58 198 | 58 207 |
| Pass und Ballgewinn im selben Schritt | 208 | 2 / 10 | 59 312 | 59 461 | 59 469 |
| Abgefangener Laufpass vor Vollspann | 313 | 1 / 3 | 44 081 | 44 270 | 44 284 |
| Aufgeschobenes Abspiel, dann Ballverlust | 393 | 7 / 1 | 19 100 | 19 275 | 19 283 |
| Erneuter Ballgewinn im Zweikampf | 393 | 7 / 1 | 83 679 | 83 775 | 83 789 |

Bei 208 spielt der Gegner in Schritt 59 392 zuerst den Pass, danach erobert Spieler 77 den Ball. Das Kontrollskript zählte beim ersten Abgleich den früheren Pass mit. Die Nachrechnung beachtet jetzt die Reihenfolge innerhalb des Schritts und bestätigt den Abschluss ohne eigenen Pass. Das Ergebnis und die Zuordnung blieben gleich.

## Zwei getrennte Korrekturversuche

**Laufweg bei blockiertem Abspiel (ME-22).** Bei Startwert 393 und Schritt 19 148 kontrolliert Verteidiger 327 den Ball. Der geplante Pass auf 334 wird mehrfach aufgeschoben. Nach 22 Schritten endet die Anpassung der Bewegung an den Ball. Der Passgeber läuft schon zum Empfänger und verliert den Ball. Verein 1 trifft bei 19 283.

Der Einzelversuch hält die Bewegungskorrektur bei aufgeschobenem Pass bis zur nächsten Entscheidung innerhalb der bisherigen Wartezeit aufrecht. Zwei der vier neuen Testfälle scheiterten zuerst. Danach bestanden 35 gezielte Tests. Bei erst zur untersuchten Annahme eingeschalteter Regel bleibt die Vorgeschichte bis 19 170 gleich. Bei 19 179 beträgt der Abstand zum Ball 955 statt 1 476 mm. Spieler 327 behauptet den Ball und spielt bei 19 189 ab. Spieler 334 nimmt bei 19 204 an. Das Gegentor im untersuchten Zeitfenster entfällt. Bei Aktivierung ab Anpfiff änderte sich der Verlauf bereits früher. Der Versuch belegt die lokale Wirkung und lässt die Ligawirkung offen.

**Diagonale Parade (ME-41).** In 4O können Höhe und seitliche Streckung gleichzeitig ihr Maximum erreichen. Im Versuch teilen sie sich oberhalb der Schulterhöhe die verfügbare Streckung mit der Tiefe. Beim Testtorhüter reduziert sich die seitliche Reichweite in 2,25 m Höhe nach 24 Schritten von 3,32 auf 2,83 m. Die Breite auf Schulterhöhe bleibt gleich. Sechs der zehn neuen Tests scheiterten zunächst. Nach der Änderung bestanden 402 gezielte Tests einschliesslich 30 Szenen. Das Raster prüfte je Stand 128 320 Schüsse.

| 396 Ligapartien je Modus | 4O | Nur Reichweite geändert |
|---|---:|---:|
| Tore insgesamt | 886 | 971 |
| Tore pro Spiel | 2,24 | 2,45 |
| Torlose Spiele | 44 | 26 |
| Schüsse aufs Tor | 32,27 % | 31,49 % |
| Kopfballtore | 158 | 186 |
| Ecken | 3 372 | 3 217 |
| Team-Saisons über der Grenze | 12 | 7 |
| Höchster Musteranteil | 25 % | 20,83 % |

Die veränderte Reichweite betrifft auch hohe Flanken und Strafstösse. In 192 Spielen ändern sich die Verläufe. In 84 Partien fallen mehr und in 41 weniger Tore. Die 85 zusätzlichen Treffer lassen sich daher nicht einzeln einer verpassten Parade zuordnen. Die Variante verfehlt unter anderem die Vorgaben für Schüsse aufs Tor, Ecken und Musterhäufigkeit. Beide Korrekturversuche liegen nur im Prüfarchiv.

## Nachweise und Umfang

- **ME-04 und ME-81.** Im ersten vollständigen Lauf wich allein die alte Referenz der Partie 42 ab. Zwei Durchläufe ergaben die neue Prüfsumme bei 110 920 Schritten und 32 411 Ereignissen. Nach dem Abgleich bestanden 1 223 von 1 223 .NET-Tests im Projekt und erneut nach dem Entpacken. Alle 30 Szenen bestanden jeweils 100 Versuche ab 42 und 500 ab 2242. Auch die ersten 100 Versuche der zweiten Reihe bestanden für sich.
- **ME-80 und ME-83.** Die 396 Paare von Voll- und Schnelllauf stimmen bis zur Prüfsumme der Ereignisse überein. Die separate Nachrechnung aller Verläufe bestätigt sie. Gegenüber 4N sind alle 396 Verläufe verändert. Die 500 zusätzlichen Stärkeprüfungen zählen ausschliesslich für die Stärkekurve. Bei mehr als 35 Punkten Abstand gewinnt das stärkere Team in 105 von 112 Fällen, also zu 93,75 %.
- **Taktik und Attribute.** Alle 51 Attribute und neun Anweisungen wirkten in jeweils 100 Versuchen messbar. Die beste von 27 Taktiken gewann 46 von 100 Spielen. Die 100 Pressingpaare erfüllten alle drei Vergleiche.
- **ME-82.** Die technische Wiedergabe erreichte alle 200 Zielschritte aus 157 verschiedenen Partien. Die menschliche Einschätzung der Plausibilität bleibt bei sämtlichen Einträgen offen.
- **QS-05.** Die Linux-Umgebung hat keinen lokalen Unity-Editor für den Mac-Nachweis. Die Unity-CLI 1.3.0 prüfte 233 Dateien für Editor 6000.7.0f1 ohne Fehler oder Warnungen. Für die Prüfung wurden die Unity-Anleitungen `unity-cli.md`, `projects-templates.md` und `diagnostics-maintenance.md` verwendet.
- **ME-07.** Die 396 Ligapartien je Modus sind eine Entwicklungsmessung. Zusätzliche Partien können den Anteil in einer bereits abgeschlossenen Saison nicht ändern. Der Freigabelauf mit mindestens 10 000 Ligapartien je Modus bleibt ebenso offen wie die Prüfung auf dem Mac. Weder ein Einzelversuch noch die Summe der Versuche ersetzt die Abnahme.
