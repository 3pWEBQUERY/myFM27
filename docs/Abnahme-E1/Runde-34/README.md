# Paket 4 · Runde 34 · Freilaufen nach dem Einwurf

[4AK](Basis.md) · [4AL](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**Keine Freigabe.** 4AL erreicht 64 von 73 Kriterien. 4AK erreichte 66. Die Rückgaben nach Einwürfen gelingen wesentlich häufiger. Die Hauptreihe liegt mit 3,114 Toren je Spiel über der Obergrenze. In beiden Gruppen sind torlose Partien, Ecken und Standardtore zu selten. Auch die Mustergrenze wird überschritten. ME-07 sperrt den Karriereausbau, ME-83 die Übernahme.

## Ein Beispiel im 2D-Debugger · ME-82

Im Unity-Editor «Football Legacy → ME-82» öffnen und die ganze Partie wählen. **Startwert 134, Heim-ID 3, Gast-ID 7, Zielschritt 3461.** Nach «Neu starten» Heim Nr. 6 wählen und das Laufziel einblenden. Vier Sekunden später wirft er auf Nr. 7 ein. Mit Einzelschritten lässt sich beobachten, wie er anschliessend ins Feld läuft.

In Schritt 3555 stehen der Ball und der Kopfballspieler in beiden Versionen an derselben Stelle. Nr. 6 hat sich in 4AK um 88,5 cm entlang der Linie und 1,14 m ins Feld bewegt. In 4AL steht er noch auf Höhe der Abwurfstelle und bereits 1,495 m im Feld. Nr. 7 köpft die Rückgabe auf den beobachteten Lauf. In 4AL nimmt Nr. 6 den Ball in Schritt 3566 an. In 4AK geht die Rückgabe in Schritt 3577 ins Aus.

Die Tabelle enthält vier anschauliche Verbesserungen und einen Fall, in dem beide Rückgaben ankommen. Die Auswahl stellt keine Erfolgsquote dar. Für diese Beispiele stimmen die abgefragten Ballkoordinaten vom Abwurf bis zum Kopfball einschliesslich überein. Die anschliessende Flugrichtung darf abweichen. In der letzten Spalte ist die tatsächliche Annahme des Einwerfers angegeben.

| Startwert | Heim | Gast | Zielschritt | Abwurf | Einwerfer | Kopfball | Rückgabe 4AK | Rückgabe 4AL |
| ---: | ---: | ---: | ---: | ---: | --- | --- | --- | --- |
| 134 | 3 | 7 | 3461 | 3541 | Heim Nr. 6 | 3555 · Nr. 7 | Aus in 3577 | angenommen in 3566 |
| 232 | 6 | 3 | 2864 | 2944 | Gast Nr. 8 | 2959 · Nr. 7 | Aus in 2977 | angenommen in 2970 |
| 259 | 5 | 3 | 1981 | 2061 | Gast Nr. 9 | 2076 · Nr. 7 | Aus in 2097 | angenommen in 2087 |
| 313 | 1 | 3 | 4217 | 4297 | Heim Nr. 9 | 4312 · Nr. 7 | Aus in 4335 | angenommen in 4322 |
| 105 | 3 | 8 | 6385 | 6465 | Heim Nr. 6 | 6479 · Nr. 7 | angenommen in 6490 | angenommen in 6489 |

Verschiebung des Einwerfers zwischen Abwurf und Kopfball, in Metern. Die Werte sind Beträge.

| Startwert | Entlang der Linie 4AK | Entlang der Linie 4AL | Ins Spielfeld 4AK | Ins Spielfeld 4AL |
| ---: | ---: | ---: | ---: | ---: |
| 134 | 0,885 | 0,000 | 1,140 | 1,495 |
| 232 | 0,600 | 0,000 | 1,090 | 1,478 |
| 259 | 0,923 | 0,000 | 1,409 | 1,650 |
| 313 | 0,729 | 0,000 | 1,316 | 1,769 |
| 105 | 0,865 | 0,000 | 1,125 | 1,495 |

## Wie der Einwerfer wieder anspielbar wird · ME-10, ME-11 und ME-15

In 4AK will der Einwerfer nach dem Abwurf zunächst den freien Ball abfangen. Diese erste Berührung wäre regelwidrig. Erkennt er beim nächsten Blick, dass ein anderer Spieler näher ist, wechselt er sein Laufziel. Der Mitspieler kann die Rückgabe dann schon auf den zuvor beobachteten Lauf vorbereitet haben.

Das lässt sich in 4AK mit Startwert 44, Heim 3 und Gast 10 nachstellen. Nach dem Einwurf in Schritt 5791 liegt das erste Laufziel des Werfers rund 12,1 m entlang der Linie und 16,2 m im Feld. In Schritt 5803 wechselt sein Ziel auf die andere Seite der Abwurfstelle. Die Rückgabe erfolgt in Schritt 5805. In Schritt 5820 beträgt der kleinste waagrechte Abstand noch 1,272 m. Der letzte Blick auf den Ball stammt aus Schritt 5803. Der Ball geht in Schritt 5829 ins Aus. Nach einer früheren Änderung im selben Spiel gelten diese Koordinaten und Schritte nur für 4AK.

Für 4AL gelten folgende Entscheidungen.

1. Nur der Einwerfer merkt sich Ort und Zeitpunkt seines Abwurfs. Beim nächsten regulären Entscheid bietet er sich auf Höhe der Abwurfstelle drei Meter im Feld an. Das gewünschte Lauftempo ist auf 155 mm je Schritt begrenzt, entsprechend 3,1 m/s. Die bestehenden Regeln für Beschleunigung, Abbremsen und Körperkontakt bestimmen seine tatsächliche Position.
2. Bei jedem regulären Blick prüft er, ob er noch den eigenen freien Wurf beobachtet. Die letzte bekannte Flugzeit muss zur vergangenen Zeit seit dem Abwurf passen. Ein sichtbarer neuer Pass, Ballbesitz oder Wechsel der angreifenden Mannschaft beendet den Lauf. Eine verdeckte Änderung liefert ihm keine Information.
3. Bis einschliesslich zum 20. Schritt nach dem Abwurf kann er dieses Laufziel wählen. Beim nächsten Entscheid danach gelten wieder die normalen Laufwege. Eine neue Spielfortsetzung löscht die Erinnerung. Die Regel zur unerlaubten zweiten Berührung bleibt bestehen.

Die Werte für Laufziel, Tempo und Zeitfenster sind Entwicklungsentscheidungen für diesen Versuch. Ballphysik, Kopfballtechnik, Sichtweite, Reaktionsintervalle, Streuung und Abnahmekriterien bleiben unverändert.

## Auswertung der Einwürfe · ME-80 und ME-83

Für jede Version wurden drei Schweizer Ligasaisons ab Startwert 42 und drei weitere ab 1042 gemessen. Jede Reihe besteht aus 396 Paarungen mit zwölf Teams. Die Wiederholung derselben Spiele für die Kontaktanalyse zählt nicht als zusätzliche Stichprobe. Die für 4AK erneut erzeugten Kontaktprotokolle stimmen byteweise mit den ursprünglichen Dateien überein.

Bei jedem Abwurf wird festgehalten, wohin der Einwerfer im ersten Schritt läuft und wo er beim Folgekontakt steht. Als direkte Rückgabe zählt eine Kopfballablage, deren beabsichtigtes Ziel der Einwerfer ist. Der tatsächliche Empfänger wird aus dem abgeschlossenen Passereignis gelesen. Die Klassifikation als direkter Kontakt verlangt zusätzlich, dass die freie Flugbahn des Einwurfs am Ort dieses Kontakts endet. Eine Rückgabe ins Seitenaus endet mit der Ballmitte mehr als elf Zentimeter jenseits der Linie. Der geringste Abstand zum Einwerfer wird während des freien Rückflugs vor dem Aus gemessen.

Für den Vergleich gleicher Ausgangslagen zählt ausschliesslich der erste Einwurf jeder Partie. Startwert, Paarung, Abwurfschritt, Team, Einwerfer, Position, Anfangsgeschwindigkeit und angespielter Spieler müssen übereinstimmen. Die weiteren Einwürfe derselben Partie können bereits zu unterschiedlichen Spielverläufen gehören. Für einen Folgeabschluss oder ein Tor beobachten wir ab dem Abwurf weniger als 140 Schritte, also sieben Sekunden. Die Beobachtung endet früher bei einem Ballgewinn, einer neuen Spielfortsetzung, einem Tor oder dem Ende des Spielabschnitts.

Der Anteil der Kopfballrückgaben, die den Einwerfer erreichen, steigt in der Hauptreihe von 42,09 % auf 90,75 % und in der Gegenprobe von 44,31 % auf 89,85 %. Die direkten Ausbälle gehen von 576 auf 36 und von 558 auf 40 zurück.

Die Zahl der Rückgaben bleibt annähernd gleich. Beim Kopfball steht der Einwerfer in 4AL meist auf Höhe der Abwurfstelle und weiter innerhalb des Feldes. Bei den ersten Einwürfen jeder Partie sinkt die Zahl der Rückgaben ins Aus von 14 auf null bzw. von 17 auf eine. In dieser kleineren Stichprobe steigen die Folgeabschlüsse in einer Gruppe und sinken in der anderen.

**Grenzen der Aussage.** Die Entscheidung über den Laufweg kann auch nachfolgende Positionen, Aktionen und Zufallsziehungen verändern. Die Unterschiede in der gesamten Ligastatistik lassen sich daher nicht einzelnen Einwürfen zuschreiben. In beiden Gruppen steigen auch die Abstösse innert sieben Sekunden nach dem Einwurf. In der Hauptreihe endet bei Startwert 394 die Halbzeit genau einen Schritt nach dem Abwurf. Dieser Einwurf zählt zur Gesamtzahl. Die erste Laufbewegung kann dort nicht mehr ausgewertet werden.

| Messgrösse | 4AK ab 42 | 4AL ab 42 | 4AK ab 1042 | 4AL ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Abwürfe mit beobachtetem erstem Laufschritt | 14644 | 14299 | 14746 | 14361 |
| Laufziel 3 m im Feld auf Höhe des Abwurfs | 0 | 14299 | 0 | 14361 |
| Rückgaben zum Einwerfer | 1504 | 1492 | 1555 | 1527 |
| Davon beim Einwerfer angekommen | 633 | 1354 | 689 | 1372 |
| Ankunftsquote beim Einwerfer | 42,09 % | 90,75 % | 44,31 % | 89,85 % |
| Beim Einwerfer angekommen je 100 Abwürfe | 4,32 | 9,47 | 4,67 | 9,55 |
| Direkt ins Seitenaus | 576 | 36 | 558 | 40 |
| Restliche Rückgaben | 295 | 102 | 308 | 115 |
| Median der seitlichen Verschiebung entlang der Linie bis zur Ablage in m | 0,969 | 0,000 | 0,983 | 0,000 |
| Median des Abstands zur Seitenlinie bei der Ablage in m | 1,240 | 1,695 | 1,223 | 1,695 |
| Bei Ausbällen ohne neue Sichtung der Rückgabe vor dem Aus | 185 | 6 | 186 | 9 |
| Bei Ausbällen kleinster Abstand zum Einwerfer in m, Median | 1,323 | 1,222 | 1,367 | 1,196 |
| Ausgeführte Einwürfe | 14644 | 14300 | 14746 | 14361 |
| Weiterer Einwurf innert sieben Sekunden | 880 | 269 | 882 | 254 |
| Abstoss innert sieben Sekunden | 1039 | 1134 | 1064 | 1228 |
| Abschluss des eigenen Teams innert sieben Sekunden | 284 | 306 | 295 | 363 |
| Tor des eigenen Teams innert sieben Sekunden | 50 | 56 | 46 | 60 |

### Erster Einwurf je Partie


| Messgrösse | ab 42 | ab 1042 |
| --- | ---: | ---: |
| Erster identischer Abwurf je Spiel | 396 | 396 |
| Beide Male Rückgabe auf den Einwerfer | 15 | 26 |
| 4AK Rückgabe versucht | 42 | 44 |
| 4AL Rückgabe versucht | 36 | 40 |
| 4AK beim Einwerfer angekommen | 19 | 17 |
| 4AL beim Einwerfer angekommen | 31 | 37 |
| 4AK Rückgabe ins Aus | 14 | 17 |
| 4AL Rückgabe ins Aus | 0 | 1 |
| In 4AK ins Aus, in 4AL beim Einwerfer angekommen | 6 | 11 |
| In 4AK beim Einwerfer angekommen, in 4AL ins Aus | 0 | 0 |
| 4AK Folgeabschluss | 11 | 13 |
| 4AL Folgeabschluss | 15 | 9 |
| 4AK Tor | 1 | 2 |
| 4AL Tor | 1 | 3 |

[Sämtliche Ballkontakte und Eckballzahlen](Kontakte.md) · [Schützen und Schussentfernungen](Torgruppen.md) · [Abschlüsse und Abwehrpositionen für Team 9 und 10](Abschluesse.md)

## Ligavergleich · Kapitel 11.9 und 27

| Messgrösse | 4AK ab 42 | 4AL ab 42 | 4AK ab 1042 | 4AL ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 176 / 92 / 128 | 177 / 92 / 127 | 178 / 78 / 140 | 177 / 94 / 125 |
| Tore | 1178 | 1233 | 1181 | 1147 |
| Tore je Spiel | 2,975 | 3,114 | 2,982 | 2,896 |
| Torlose Spiele | 23 | 17 | 25 | 17 |
| Schüsse je Mannschaft | 11,999 | 11,976 | 11,691 | 11,745 |
| Schüsse aufs Tor | 33,08 % | 33,16 % | 32,96 % | 33,23 % |
| Passquote | 79,41 % | 79,55 % | 79,35 % | 79,43 % |
| Fouls je Mannschaft | 10,481 | 10,486 | 10,485 | 10,236 |
| Ecken je Mannschaft | 4,269 | 4,240 | 4,203 | 4,340 |
| Tore nach Standards | 284 | 269 | 276 | 270 |
| Anteil nach Standards | 24,11 % | 21,82 % | 23,37 % | 23,54 % |
| Kopfballanteil | 16,38 % | 17,03 % | 15,92 % | 17,79 % |
| Verwandelte / geschossene Strafstösse | 95 / 120 | 83 / 101 | 86 / 104 | 68 / 87 |
| Team-Saisons über 15 % von je 36 | 8 | 7 | 5 | 8 |
| Gruppen über 15 % / Tore daraus | 10 / 46 | 9 / 34 | 7 / 22 | 8 / 34 |
| Höchster Anteil | 6 von 23 (26,09 %) | 11 von 39 (28,21 %) | 1 von 3 (33,33 %) | 4 von 18 (22,22 %) |

Ab Startwert 42 ändern sich gegenüber 4AK 396 von 396 Spielverläufen und 369 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AK 396 von 396 Spielverläufen und 369 Endresultate.

Die drei Ergebnisquoten liegen in beiden Gruppen im Soll. Die Zahl der Tore ist uneinheitlich. Die Hauptreihe überschreitet die Obergrenze von drei Toren je Spiel, die Gegenprobe ergibt 2,896. In beiden Gruppen ergeben sich 17 torlose Partien. Für mindestens 6 % wären bei 396 Partien jeweils 24 nötig.

| Grösse | Soll | Ab 42 | Ab 1042 |
| --- | ---: | ---: | ---: |
| Ecken je Mannschaft | 4,5–5,5 | 4,240 | 4,340 |
| Fehlende Ecken bis zum unteren Grenzwert | 0 | 206 | 127 |
| Tore aus Standards | 25–32 % | 21,82 % | 23,54 % |
| Tore nach der Pause | 53–57 % | 52,39 % | 56,06 % |
| Strafstösse je Spiel | 0,25–0,35 | 0,255 | 0,220 |
| Verwertete Strafstösse | 74–80 % | 82,18 % | 78,16 % |

In der ersten Gruppe überschreiten sieben statt acht Teamsaisons die Mustergrenze. In der Gegenprobe sind es acht statt fünf. Der höchste Wert der ersten Gruppe beträgt 11 von 39 Toren bei Team 10 in der dritten Saison. In der Gegenprobe führt Team 4 mit vier von 18. Alle betroffenen Treffer lassen sich in der [Hauptreihe](Tore-4AL.md) und der [Gegenprobe](Tore-Gegenprobe.md) über die angegebenen Schritte nachspielen.

Ein grösserer Stichprobenumfang kann die Werte abgeschlossener Teamsaisons nicht mehr ändern. Die Abnahme über mindestens 10 000 Ligapartien bleibt offen. Die Regeln für Muster, die 15-%-Grenze und die Zielkorridore wurden unverändert angewendet.

## Warum die Mustergrenze weiterhin scheitert · Kapitel 11.9

In 4AK fielen die schnellen zentralen Vollspannabschlüsse von Team 9 auf. In 4AL weist Team 10 den höchsten Anteil auf. Die Zusatzmessung erfasst alle Abschlüsse beider Teams aus ihren jeweils 66 Partien je Gruppe. Sie liefert Hinweise für die nächste Untersuchung. Die Teams wurden aufgrund auffälliger Ergebnisse ausgewählt. Eine Aussage über die gesamte Liga lässt sich daraus nicht ableiten.

Beim schnellen zentralen Angriff zählen wir einen Ballgewinn im mittleren Drittel der Spielfeldbreite und höchstens einen Pass. Für die Schusszahl muss der Abschluss vor Ablauf von sieben Sekunden erfolgen. Für die Tore gilt weiterhin die strengere Messung des Labors bis zum Torlinienübertritt. Der Abstand wird beim Schuss zwischen Schütze und nächstem gegnerischen Feldspieler gemessen. Ein Feldspieler näher an der Torlinie kann seitlich ausserhalb der Schussbahn stehen. Die Druckzahl des Spiels berücksichtigt auch Torwart und Umfeld.

**Team 10, dritte Saison der Hauptreihe.** Von 64 solchen Schüssen gehen 53 mit Vollspann ab. Elf Treffer zählen zum selben Muster. Acht fallen ohne Pass nach dem Ballgewinn. Sechs Tore erzielt Spieler 501 und fünf Spieler 502. Nur bei einem Treffer steht kein gegnerischer Feldspieler näher an der Torlinie als der Schütze. Bei sechs Treffern beträgt der Abstand zum nächsten gegnerischen Feldspieler höchstens zwei Meter. Der Median liegt bei 1,447 m.

Zwei Stellen im Debugger zeigen den Unterschied. Bei Startwert 308 mit Heim 3 und Gast 10 ab Schritt 27197 schiesst der Gast in Schritt 27325 bei 6,832 m Abstand zum nächsten gegnerischen Feldspieler. Bei Startwert 416 mit Heim 10 und Gast 6 ab Schritt 13544 schliesst der Gastgeber in Schritt 13637 bei 60 cm Abstand ab. Beide Tore zählen zum selben Muster.

**Nächste Untersuchung.** In der Hauptreihe wählt Team 10 in allen drei Saisons bei rund vier von fünf dieser Abschlüsse den Vollspann. Die Zahl der Tore mit diesem Muster steigt von einem über drei auf elf. Die Häufigkeit allein erklärt den Unterschied nicht. Anhand von Schussbahn, Deckung und Torwartposition prüfen, welche Abschlüsse unter Druck ins Tor gelangen. Die Engine darf weder einzelne Teams oder Spieler noch eine vorgegebene Torverteilung bevorzugen.

## Technischer Nachweis

- **Tests.** Zwei Fehler im anfänglichen Testaufbau wurden behoben. Der indirekte Freistoss benötigt einen aktiven Gegenspieler. Der Test vergleicht den gespeicherten Abwurf direkt, damit ein fehlender Wert zu einem eindeutigen Testfehler führt. Im korrigierten Erstlauf auf 4AK scheiterten sechs von acht neuen Fällen am Laufweg. Beide Tests zur verbotenen zweiten Berührung bestanden. Mit der Korrektur bestanden 422 gezielte Tests, nach weiteren zwölf Grenzfällen 434. Der Commit und das entpackte Quellarchiv bestehen jeweils 1 788 Tests.
- **Reproduzierbarkeit.** Die Referenz mit Startwert 42 und den Teams 1 und 2 endet 3:0. Beide Modi liefern 111 400 Schritte und 32 173 identische Ereignisse. Die Liga verwendet bei diesem Startwert eine andere Paarung. In beiden Ligareihen stimmen alle Verläufe der Voll- und Schnellsimulation überein.
- **ME-81.** Alle 30 Szenen bestehen bei jeweils 100 Versuchen ab 42, 1042 und 2242 sowie 500 Versuchen ab 2242. Die 500 enthalten die 100 ab 2242. Hinzu kommen die unabhängigen Prüfungen mit 500 Stärkespielen, 27 Taktiken zu je 100 Partien, 100 Pressingpaaren, 51 Attributen und neun Anweisungen. Diese Versuche zählen nicht zur Grösse der Ligastichprobe.
- **Plattform.** Die strenge Unity-Projektprüfung für 6000.7.0f1 erfasste 233 Dateien ohne Fehler, Warnungen oder ungeprüfte Dateien. Die Berechnungen liefen unter Linux x64. Die 200 technischen Wiedergaben aus 157 verschiedenen Partien erreichten alle vorgesehenen Schritte mit identischen Verläufen. Die persönliche Sichtung und der Test im Unity-Editor auf dem Mac stehen noch aus.

```text
Test Run Successful.
Total tests: 1788
     Passed: 1788
 Total time: 1.7660 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 608 s
```
