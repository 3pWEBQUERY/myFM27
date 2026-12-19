# Paket 4 · Runde 31 · Absicherung und Schussannahme

[4AG](Basis.md) · [4AH](Absicherung.md) · [4AI](Kandidat.md) · [4AG zu 4AH](Aufbauvergleich.md) · [4AH zu 4AI](Schussvergleich.md) · [4AG zu 4AI](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**Die Match-Engine ist weiterhin gesperrt.** Im Entwicklungstest erreicht 4AI 66 von 73 Kriterien, 4AH erreicht 64 und der Ausgangsstand 4AG erreichte 64. Durch die Korrektur können Feldspieler einen Schuss ausserhalb ihrer unmittelbaren Reichweite nur nach ausreichender Reaktion und mit der erforderlichen Sicht kontrollieren. Die Verteilung der Angriffsmuster erfüllt die Vorgabe noch nicht.

## Die Änderung im 2D-Debugger ansehen · ME-82

Im Unity-Editor unter «Football Legacy → ME-82» die ganze Partie auswählen. Startwert, Heim-ID, Gast-ID und Zielschritt eintragen, dann «Neu starten» wählen. Den angegebenen Feldspieler auswählen und «Sichtfeld» sowie «Laufziel» einblenden. Der Entscheidungsschritt kann zum Prüfen der Werte auch direkt als Zielschritt geladen werden.

| Startwert | Heim | Gast | Zielschritt | Entscheidung | Spieler | Beobachtung mit 4AI |
| ---: | ---: | ---: | ---: | ---: | --- | --- |
| 105 | 3 | 8 | 302 | 382 | Heim Nr. 4 | Ein Schuss passiert den Verteidiger. Der Ball bleibt in 62,2 cm Höhe frei. |
| 410 | 5 | 9 | 565 | 645 | Gast Nr. 3 | Auch im Abstand von 43,6 cm ist es nach zwei Schritten noch zu früh für einen Ausfallschritt. |
| 393 | 7 | 1 | 1428 | 1508 | Heim Nr. 4 | Der flache Schuss fliegt im Rücken vorbei. Der Verteidiger hat die neue Flugbahn noch nicht gesehen. |
| 67 | 6 | 4 | 8035 | 8115 | Gast Nr. 4 | Der Innenverteidiger rückt beim Aufbau ein. Sein Laufziel liegt bei 82,625 und 33,365 m. |
| 104 | 2 | 9 | 7374 | 7454 | Heim Nr. 4 | Der Innenverteidiger sichert das Zentrum mit einem Laufziel bei 18,698 und 37,978 m. |

Bei Startwert 105 sind die abgefragten Positionen von Spieler und Ball in Schritt 381 für 4AH und 4AI identisch. Einen Schritt später liegt der Ball 96,7 cm vom Spieler entfernt. Der Spieler hätte 13 Schritte Reaktionszeit. In 4AH geht der Schuss schon nach einem Schritt in seinen Besitz über und die Ballhöhe springt auf 11 cm. In 4AI bleibt der Schuss frei. Bei Startwert 67 lag das frühere Laufziel von 4AG bei 95,415 und 26,243 m. Die Koordinaten sind absolute Feldpositionen ab der linken oberen Ecke.

Die Angaben stammen aus der Spielabfrage der unveränderten Bibliotheken. Die vollständige Partie erreicht jeweils die im Match-Labor protokollierte Verlaufsprüfsumme. Die Darstellung auf dem Mac steht zur Prüfung aus.

## Erstes Experiment · Absicherung vor dem Ballverlust

### Was wir beobachten · ME-10, ME-11, ME-15 und ME-16

Für 4AG und 4AH wurde jede der beiden Ligareihen nochmals in Einzelschritten berechnet. Als Verlust zählt ein protokollierter gegnerischer Ballgewinn höchstens 32 m vor der eigenen Torlinie und höchstens 13,5 m seitlich der Mittelachse. Der Bereich entspricht der bisherigen Regel für zentrale Durchbrüche. Die Positionen der verteidigenden Feldspieler stammen aus dem Schritt unmittelbar vor dem Ballgewinn. Der Ort des Ballgewinns wird erst in der Auswertung bestimmt.

«Besetzt» bedeutet, dass mindestens ein Feldspieler im Dreieck zwischen Ballgewinn und beiden Pfosten oder höchstens 1,75 m seitlich davon steht. Diese Erweiterung entspricht der maximalen Zweikampfweite. Der Spieler muss näher an der eigenen Torlinie stehen als der neue Ballführer. Der Torwart zählt separat. Die Position sagt noch nichts über die tatsächliche Erreichbarkeit im Lauf aus.

Die Beobachtung endet vor Ablauf von sieben Sekunden oder bereits mit dem nächsten Ballgewinn, der nächsten Spielfortsetzung, einem Tor oder dem Halbzeitende. Für jeden Ballverlust zählen wir, ob mindestens ein Abschluss oder ein Gegentor folgt. «Rückgewinn ohne Schuss» bedeutet, dass die Mannschaft den Ball innerhalb desselben Zeitfensters vor einem Abschluss zurückgewinnt. Die Kategorien beschreiben unterschiedliche Ausgänge eines Angriffs. Die Zahl der Angriffe mit Tor ist keine zusätzliche Zahl von Schüssen.

### Zentrale Ballverluste ab Startwert 42

| Stand | Position vor dem Verlust | Fälle | Rückgewinn ohne Schuss | Mit Abschluss | Mit Gegentor |
| --- | --- | ---: | ---: | ---: | ---: |
| 4AG | Bis 32 m, alle | 7 734 | 4 611 | 1 803 (23,31 %) | 147 (1,90 %) |
| 4AG | Bis 32 m, offen | 3 514 | 1 982 | 941 (26,78 %) | 71 (2,02 %) |
| 4AG | Bis 32 m, besetzt | 4 220 | 2 629 | 862 (20,43 %) | 76 (1,80 %) |
| 4AG | Bis 16,5 m, offen | 306 | 94 | 176 (57,52 %) | 31 (10,13 %) |
| 4AG | Bis 16,5 m, besetzt | 561 | 271 | 228 (40,64 %) | 24 (4,28 %) |
| 4AH | Bis 32 m, alle | 7 572 | 4 515 | 1 699 (22,44 %) | 164 (2,17 %) |
| 4AH | Bis 32 m, offen | 3 386 | 1 911 | 879 (25,96 %) | 79 (2,33 %) |
| 4AH | Bis 32 m, besetzt | 4 186 | 2 604 | 820 (19,59 %) | 85 (2,03 %) |
| 4AH | Bis 16,5 m, offen | 303 | 95 | 175 (57,76 %) | 30 (9,90 %) |
| 4AH | Bis 16,5 m, besetzt | 534 | 238 | 226 (42,32 %) | 32 (5,99 %) |

### Zentrale Ballverluste ab Startwert 1042

| Stand | Position vor dem Verlust | Fälle | Rückgewinn ohne Schuss | Mit Abschluss | Mit Gegentor |
| --- | --- | ---: | ---: | ---: | ---: |
| 4AG | Bis 32 m, alle | 7 399 | 4 465 | 1 706 (23,06 %) | 167 (2,26 %) |
| 4AG | Bis 32 m, offen | 3 331 | 1 943 | 884 (26,54 %) | 83 (2,49 %) |
| 4AG | Bis 32 m, besetzt | 4 068 | 2 522 | 822 (20,21 %) | 84 (2,06 %) |
| 4AG | Bis 16,5 m, offen | 280 | 87 | 163 (58,21 %) | 34 (12,14 %) |
| 4AG | Bis 16,5 m, besetzt | 535 | 251 | 225 (42,06 %) | 36 (6,73 %) |
| 4AH | Bis 32 m, alle | 7 560 | 4 475 | 1 750 (23,15 %) | 160 (2,12 %) |
| 4AH | Bis 32 m, offen | 3 341 | 1 888 | 875 (26,19 %) | 67 (2,01 %) |
| 4AH | Bis 32 m, besetzt | 4 219 | 2 587 | 875 (20,74 %) | 93 (2,20 %) |
| 4AH | Bis 16,5 m, offen | 277 | 104 | 144 (51,99 %) | 23 (8,30 %) |
| 4AH | Bis 16,5 m, besetzt | 588 | 275 | 247 (42,01 %) | 45 (7,65 %) |

Bei 4AG führt der freie Weg in allen drei untersuchten Entfernungsbereichen beider Reihen häufiger zum Abschluss. Die Bereiche reichen bis 16,5 m, von über 16,5 bis 25 m und von über 25 bis 32 m. Die reinen Positionsdaten geben keine Auskunft darüber, ob eine Änderung der Abwehr das Tor verhindert hätte.

### Wie sich das Laufziel ändert

In 4AH sichert der Innenverteidiger mit der defensiven Rolle 11 den Spielaufbau ab. Er muss hinter dem Ball stehen und den ballführenden Mitspieler sowie den Gegner gerade sehen. Er berücksichtigt deren relative Geschwindigkeit bis zur nächsten eigenen Reaktion, begrenzt durch die bisherige Vorausschau von drei Schritten plus Antizipation. Ohne drohenden Zweikampf bleibt das normale Freilaufen erhalten. Dasselbe gilt bei freiem Ball, beim Torwart als Ballführer oder wenn ein sichtbarer Feldspieler die direkte Linie bereits in Zweikampfweite sichert.

Der Verteidiger bietet sich leicht versetzt hinter dem Ball an. Er wählt den bisherigen Abstand für ein kurzes Anspiel und rückt bis auf eine Zweikampfweite an die Verbindung zwischen Ball und Tormitte heran. Die normalen Bewegungsgrenzen für Bremsen, Drehen und Beschleunigen gelten weiterhin.

Bei jeder betroffenen Entscheidung wurden beide Wege mit der tatsächlichen Bewegung des Spielers bis zur nächsten Reaktion fortgeschrieben. Der Ballbezug bleibt für diesen Vergleich fest. Körperkontakte und Folgeentscheidungen gehören nur zur vollständigen Partie. Die erste betroffene Entscheidung jeder Partie beginnt in beiden Läufen mit denselben Eingaben.

| Gegenüberstellung | Entscheidungen | Näher an der Linie | Gleich weit | Weiter weg | Im erweiterten Schussweg vorher | Nachher |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Erste je Spiel | 396 | 361 | 0 | 35 | 82 | 125 |
| Alle im Verlauf von 4AG | 10 576 | 9 728 | 1 | 847 | 1 966 | 3 120 |
| Alle im Verlauf von 4AH | 10 743 | 9 893 | 0 | 850 | 2 205 | 3 426 |

Beim ersten Eingriff je Spiel beträgt der Median der seitlichen Annäherung 0,948 m. Die Messung umfasst ausschliesslich ausgelöste Entscheidungen. Die erste Zeile ist in beiden anderen Zeilen enthalten. Die vollständigen Spielverläufe weichen in 396 Fällen voneinander ab und 358 Endresultate ändern sich.

**Eine verlässliche Senkung der Gegentore lässt sich nicht nachweisen.** In der Hauptreihe sinkt die Zahl der Ballverluste mit anschliessendem Abschluss von 1 803 auf 1 699. Die Gegentore in diesem Zeitfenster steigen von 147 auf 164. In der Gegenprobe steigen die Abschlüsse von 1 706 auf 1 750 und die Gegentore sinken von 167 auf 160. Der isolierte Vorteil des neuen Laufziels reicht für eine Freigabe nicht aus.

## Zweites Experiment · Schüsse unter Kontrolle bringen

### Fehler und Änderung · ME-10, ME-11, ME-25 und ME-31

Die bisherige Kontrolle auf eine rechtzeitige Reaktion erfasste Pässe, Flanken und Klärungen. Nach Schüssen konnte ein Feldspieler mit demselben Abstand und derselben Blickrichtung den Ball wesentlich früher annehmen. Die Tests stellen die beiden Aktionen in identischen Situationen gegenüber. Bei hohen Bällen fehlte dieselbe Prüfung.

4AI wendet die bestehenden Reichweiten- und Sichtregeln auch auf die bewusste Annahme eines Schusses durch einen Feldspieler an. Ein unerwarteter körpernaher Kontakt bleibt möglich. Dasselbe gilt für einen physischen Block in der Flugbahn. Die Torwartregel, die Torlinie und die Schussstatistik bleiben unverändert.

Die Messung erfasst die Zulassung einer flachen Ballannahme bis unter 1,10 m Höhe vor der anschliessenden Regelprüfung. In 4AH waren 225 von 527 solchen Fällen in 164 Partien nach den Reaktions- und Sichtregeln für Zuspiele unzulässig. Davon betrafen 209 einen Gegner und 16 einen Mitspieler des Schützen. Eine Aktion kann beide Bedingungen verletzen und wird dann nur einmal gezählt. In 4AI bleiben bei 348 zugelassenen Schussannahmen null solcher Fälle.

Die Korrektur verändert 264 von 396 Verläufen und 213 Endresultate. In 100 der veränderten Partien wurde zuvor kein beanstandeter flacher Kontakt erfasst. Die Stichprobe der zugelassenen flachen Annahmen erfasst weder alle Kandidaten der Spielerauswahl noch hohe Bälle. Daher lässt sich nicht jede Abweichung einem der 225 Fälle zuschreiben. Die fünf für die direkte Gegenüberstellung ausgewählten Szenen haben die Startwerte 52, 66, 105, 393 und 410. Für alle fünf stimmen die abgefragten Werte im Schritt vor der Annahme überein. Im nächsten Schritt wechselt der Ball in 4AH zum jeweiligen Feldspieler, in 4AI bleibt er frei.

## Ergebnisse der Ligareihen · ME-80 und ME-83

Je Stand und Reihe wurden drei vollständige Saisons der ersten Schweizer Liga mit zwölf Vereinen und je 132 Partien berechnet. Die drei Versionen verwenden jeweils dieselben Paarungen, Startwerte und Spieldaten. Voll- und Schnelllauf liefern in jeder Reihe dieselben Resultate und Verlaufsprüfsummen. Die Gegenprobe läuft ohne Taktik- und Stärkeversuche und zählt separat.

### Hauptmessung ab Startwert 42

| Messgrösse | 4AG | 4AH | 4AI |
| --- | ---: | ---: | ---: |
| Tore | 1 022 | 1 044 | 1 072 |
| Heimsiege / Remis / Auswärtssiege | 167 / 107 / 122 | 171 / 87 / 138 | 163 / 98 / 135 |
| Schüsse aufs Tor / Schüsse | 2 932 / 9 116 | 2 855 / 8 792 | 2 945 / 8 740 |
| Anteil aufs Tor | 32,16 % | 32,47 % | 33,70 % |
| Strafstösse je Partie | 0,24 | 0,29 | 0,29 |
| Ecken je Team | 4,15 | 4,00 | 3,96 |
| Verwandelte / getretene Strafstösse | 80 / 95 | 93 / 114 | 91 / 114 |
| Tore in der zweiten Halbzeit | 55,68 % | 56,13 % | 55,22 % |
| Standardtore | 22,50 % | 20,88 % | 22,48 % |
| Kopfballtore | 16,34 % | 13,98 % | 14,55 % |
| Schnelle zentrale Tore nach maximal einem Pass | 146 | 167 | 160 |
| Team-Saisons über 15 % von je 36 | 8 | 11 | 9 |
| Höchster Anteil eines Musters | 30,00 % | 25,00 % | 27,27 % |
| Gruppen über 15 % / Tore daraus | 10 / 34 | 13 / 51 | 12 / 37 |
| Davon schnelle zentrale Tore nach höchstens einem Pass | 17 | 40 | 28 |

### Gegenprobe ab Startwert 1042

| Messgrösse | 4AG | 4AH | 4AI |
| --- | ---: | ---: | ---: |
| Tore | 1 044 | 1 050 | 1 037 |
| Heimsiege / Remis / Auswärtssiege | 178 / 94 / 124 | 166 / 98 / 132 | 177 / 101 / 118 |
| Schüsse aufs Tor / Schüsse | 2 829 / 8 884 | 2 921 / 9 088 | 2 865 / 8 926 |
| Anteil aufs Tor | 31,84 % | 32,14 % | 32,10 % |
| Strafstösse je Partie | 0,25 | 0,27 | 0,28 |
| Ecken je Team | 4,00 | 4,08 | 3,98 |
| Verwandelte / getretene Strafstösse | 81 / 100 | 79 / 108 | 84 / 109 |
| Tore in der zweiten Halbzeit | 53,26 % | 58,76 % | 56,70 % |
| Standardtore | 22,41 % | 20,19 % | 21,31 % |
| Kopfballtore | 15,42 % | 14,29 % | 14,37 % |
| Schnelle zentrale Tore nach maximal einem Pass | 168 | 160 | 147 |
| Team-Saisons über 15 % von je 36 | 10 | 7 | 6 |
| Höchster Anteil eines Musters | 30,00 % | 24,00 % | 27,78 % |
| Gruppen über 15 % / Tore daraus | 18 / 52 | 8 / 33 | 7 / 22 |
| Davon schnelle zentrale Tore nach höchstens einem Pass | 31 | 18 | 5 |

### Welche Anforderungen in der Hauptreihe von 4AI noch fehlen

| Kriterium | Ist | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Heimsiege | 41,161616 % | 42–46 % |
| Auswärtssiege | 34,090909 % | 28–33 % |
| Ecken je Team | 3,960859 | 4,5–5,5 |
| Standardtore inkl. Strafstösse | 22,481343 % | 25–32 % |
| Häufigstes Muster je Team und Saison | 27,272727 % | 0–15 % |

In der Hauptreihe fallen 1 072 Tore. Von den 114 Strafstössen werden 91 verwandelt. Das entspricht 79,82 % bei erlaubten 74 bis 80 %. Die Torquote, die Schüsse aufs Tor, die Remis, die Strafstosszahl und die Kopfballtore liegen ebenfalls im jeweiligen Zielbereich.

Bei 396 Spielen müsste es mindestens 167 Heimsiege und höchstens 130 Auswärtssiege geben. Gemessen wurden 163 und 135. In der Gegenprobe liegen alle drei Ergebnisanteile innerhalb der Vorgaben. Dafür endet dort eine Partie zu wenig torlos. Es sind 23 statt mindestens 24.

**In beiden Reihen fehlen Ecken und Standardtore.** In der Hauptreihe wurden 3 137 Ecken zugesprochen, in der Gegenprobe 3 151. Die Untergrenze liegt bei 3 564. Aus Standards fallen 241 von 1 072 Toren beziehungsweise 221 von 1 037. Bei den jeweiligen Torsummen wären mindestens 268 bzw. 260 erforderlich. Ein Tor aus dem Nachschuss nach einem Strafstoss kann ein Standardtor sein, ohne als direkt verwandelter Strafstoss zu gelten.

### Warum die Mustergrenze weiterhin verletzt wird

In der Hauptreihe gibt es zwölf Überschreitungen in neun von 36 Team-Saisons. Die 37 Tore aus diesen Gruppen stammen aus 35 Partien. Acht der zwölf Gruppen beginnen zentral im laufenden Spiel und enden nach maximal einem Pass in weniger als sieben Sekunden. Den höchsten Anteil hat Team 2 in der zweiten Saison mit drei zentralen Vollspannabschlüssen bei elf Treffern.

Alle drei Teams mit sieben bis 13 Saisontoren überschreiten die Grenze. Zwei gleiche Treffer bei 13 Toren ergeben bereits 15,38 %. Insgesamt entfallen sechs der zwölf Überschreitungen auf diese drei Team-Saisons. Auch stärkere Angriffe können sich wiederholen. Bei zwei Team-Saisons mit 27 bis 33 Toren liegt eine Gruppe über der Vorgabe.

In der Gegenprobe liegen sieben Gruppen in sechs Team-Saisons über der Grenze. Sie umfassen 22 Tore aus 20 Spielen. Hier ist nur eine Gruppe ein schneller zentraler Angriff mit höchstens einem Pass. Diese Gruppe erreicht mit fünf von 18 Treffern den höchsten Anteil von 27,78 %. Wiederkehrende Strafstösse sind für zwei weitere Überschreitungen verantwortlich.

Als Nächstes untersuchen wir Ecken und Standardtore gemeinsam. Dafür sind die Kontakte vor der Grundlinie und der erste Abschluss nach jeder Ecke getrennt zu prüfen. Bei den Angriffsmustern müssen auch die torarmen Mannschaften und die anderen Arten von Abschlüssen berücksichtigt werden. Die vereinbarten Kategorien und die Grenze von 15 % bleiben bestehen.

Die [auffälligen Tore der Hauptreihe](Tore-4AI.md) und [der Gegenprobe](Tore-Gegenprobe.md) lassen sich einzeln im Debugger nachspielen. Gemäss Kapitel 11.9 gilt die Mustergrenze für jede Mannschaft und jede Saison. Weitere Spiele ändern bereits beendete Team-Saisons nicht mehr. Deshalb endet die Entwicklungsmessung hier. Die abschliessende Abnahme erfordert mindestens 10 000 Ligapartien mit derselben Version. ME-07 und ME-83 sperren die Freigabe.

## Prüfprotokoll · ME-04, ME-81, QS-01 und QS-02

- 4AG entspricht `d03c7fd`, 4AH entspricht `5cf08ed`, 4AI entspricht `7077b3a`. Das Git-Archiv von 4AH besteht alle 1 699 Tests. Bei 4AI bestehen alle 1 717. Die strenge Projektprüfung der Unity-CLI für 6000.7.0f1 erfasst 233 Dateien ohne Warnungen, Fehler oder ungeprüfte Dateien.
- Vor der ersten Änderung scheitern acht von 14 neuen Tests. Danach bestehen 165 gezielt ausgeführte Fälle einschliesslich vier weiterer Grenzfälle. Für die Schussannahme scheitern zuerst sechs von 14 und zwei von vier Fällen. Nach dem Eingriff bestehen 232 gezielt ausgewählte Tests.
- In beiden neuen Ständen bestehen die 30 Szenen jeweils 100 Versuche ab 42, 1042 und 2242 sowie 500 Versuche ab 2242. Die beiden letzten Reihen überlappen sich in ihren ersten 100 Versuchen.
- Die Hauptreihe enthält zusätzlich 500 Stärkespiele, 27 Taktiken mit je 100 Spielen, 100 Pressingpaare sowie je 100 Versuche für 51 Attribute und neun Anweisungen. Die höchste Siegquote einer Taktik in 4AI beträgt 47 %.
- In 4AI stimmen alle 200 technischen Wiedergaben aus 157 verschiedenen Spielen mit 430 Toren mit den entsprechenden Verlaufsprüfsummen überein. Die persönliche Beurteilung ist offen. Die Laufzeiten unter paralleler Last auf Linux x64 sind keine Leistungswerte für den Mac.

Auszug aus dem Test des entpackten Quellarchivs und aus der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1717
     Passed: 1717
 Total time: 2.1364 Minutes
Bericht/report.md · 396 Partien je Modus · 66/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 662 s
```
