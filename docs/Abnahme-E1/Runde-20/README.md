# 4V · Kopfball vor der Parade und Abschlüsse am Strafraum

**Paket 4 bleibt gesperrt.** 4V erfüllt 63 von 73 Kriterien, 4U erfüllte 59. Der Strafraumanteil steigt in beiden Reihen auf rund 53,7 %. Das Ziel beginnt bei 55 %. Die Hauptmessung ergibt 941 Tore in 396 Partien, die Gegenprobe 985. Für mindestens 2,6 Tore pro Partie wären in jeder Reihe 1 030 Tore nötig. Die häufigsten Muster erreichen 25,00 % und 29,41 % bei einer Obergrenze von 15 % pro Team und Saison.

[Stand 4U](Basis.md) · [Stand 4V](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [41 auffällige Tore der Hauptmessung](Tore-4V.md) · [45 der Gegenprobe](Tore-Gegenprobe.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

## Vier Szenen für den 2D-Debugger

In Unity mit 4V unter **Football Legacy → ME-82** die ganze Partie wählen. Je Zeile die vier Zahlen eintragen, «Neu starten» und dann «Abspielen» oder «Einzelschritt» wählen. Der Vorlauf von 80 Schritten entspricht vier Sekunden.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Beobachtung |
| ---: | ---: | ---: | ---: | --- |
| 186 | 12 | 3 | 28826 | Ecke bei 28906. Bei 28946 köpft Spieler 122 in 2,312 m Höhe und trifft. In 4U griff der Torhüter bei derselben Flanke zuerst ein. |
| 374 | 10 | 3 | 42206 | Spieler 502 trifft mit Vollspann aus 16,12 m Abstand zur Torlinie bei einem Schuss ab 42286. Im zweiten Zwischenstand ging der Ball am Tor vorbei. |
| 74 | 4 | 8 | 82115 | Direkter Freistoss durch Spieler 184 bei 82195. Tor bei 82226. Erster von fünf Treffern dieses Musters für Team 4 in der ersten Saison. |
| 1044 | 3 | 10 | 104993 | Gegenprobe. Ecke bei 105073, Kopfball bei 105117 und Tor bei 105127. Team 10 erreicht in der ersten Saison fünf von 17 Toren mit diesem Muster. |

## Was sich in beiden Messreihen verändert

Jede Spalte umfasst dieselben zwölf erfundenen Mannschaften und drei vollständige Saisons der obersten Schweizer Liga. Innerhalb der jeweiligen Reihe stimmen Paarungen, Stärken und Startwerte überein. Vollsimulation und schnelle Ausführung ergeben in jedem der 396 Fälle je Spalte dieselben Resultate und SHA-256-Verläufe. Die Gegenprobe wird separat ausgewiesen. Die Grenzwerte gelten ungerundet.

| Kennzahl | 4U ab 42 | 4V ab 42 | 4U ab 1042 | 4V ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 909 | 941 | 912 | 985 |
| Tore je Partie | 2,295 | 2,376 | 2,303 | 2,487 |
| Heimsiege / Remis / Auswärtssiege | 168 / 87 / 141 | 168 / 101 / 127 | 145 / 108 / 143 | 160 / 100 / 136 |
| Torlose Partien | 35 | 38 | 43 | 28 |
| Schüsse / davon aufs Tor | 8 671 / 2 868 | 8 872 / 2 961 | 8 751 / 2 857 | 8 813 / 3 000 |
| Schüsse im Strafraum | 4 475 (51,61 %) | 4 760 (53,65 %) | 4 561 (52,12 %) | 4 731 (53,68 %) |
| Kopfballtore | 163 (17,93 %) | 149 (15,83 %) | 152 (16,67 %) | 169 (17,16 %) |
| Ecken | 3 078 | 3 192 | 3 175 | 3 088 |
| Standardtore inkl. Strafstössen | 221 | 220 | 236 | 260 |
| Tore nach Ecken / direkten Freistössen | 96 / 56 | 98 / 58 | 107 / 69 | 117 / 67 |
| Verwandelte / ausgeführte Strafstösse | 69 / 81 | 64 / 79 | 60 / 80 | 76 / 93 |
| Fouls | 7 756 | 7 936 | 7 982 | 7 911 |
| Team-Saisons über 15 % von 36 | 11 | 10 | 11 | 11 |
| Muster über 15 % / Tore daraus | 15 / 42 | 12 / 41 | 14 / 48 | 14 / 45 |
| Grösster Anteil eines Musters | 33,33 % | 25,00 % | 27,27 % | 29,41 % |

Beide Reihen liefern mehr Strafraumabschlüsse und mehr Tore. Die Kopfballquote bleibt im Zielbereich von 14 bis 20 %. Die Ecken und torlosen Partien entwickeln sich unterschiedlich. Nur die Hauptmessung enthält die vollständigen Zusatzprüfungen zu Stärke, Attributen, Anweisungen, Pressing und Taktik.

## Was jede Änderung beiträgt

Vier Läufe verwenden dieselben 396 Paarungen ab Startwert 42. Jede Zeile enthält die vorangegangenen Änderungen. Eine abweichende Aktion kann den gesamten weiteren Spielverlauf verändern.

| Stand | Geänderte Verläufe gegenüber der vorigen Zeile | Tore | Schüsse | Im Strafraum | Kopfballtore | Team-Saisons über 15 % |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 4U | – | 909 | 8 671 | 4 475 | 163 | 11 |
| Früher Kopfball | 7 | 906 | 8 672 | 4 484 | 164 | 12 |
| Zusätzlich freier Laufweg | 385 | 1 020 | 8 954 | 4 795 | 190 | 11 |
| 4V mit dosierter Schärfe | 396 | 941 | 8 872 | 4 760 | 149 | 10 |

**ME-03, ME-25 und ME-41/42.** Die Engine prüft bei einer Flanke den nächsten Punkt zu Kopf und Händen auf demselben Flugabschnitt. Die Zeitpunkte werden vor der Rundung verglichen. Erreicht ein Feldspieler den Ball in mindestens 1,56 m Höhe und beträgt der waagrechte Abstand zum Ball höchstens 32 cm, kann er vor den Händen zum Kopfball kommen. Bei Gleichstand greift der Torhüter zuerst ein. Für das anschliessende Luftduell gelten die bisherigen Regeln zu Sprung, Stellung und Mut.

Im ersten Zwischenstand lassen sich alle sieben Änderungen auf Ecken zurückführen. Sechsmal war ein Angreifer und einmal ein Verteidiger früher am Ball. Fünf Kontakte führten zu einer Klärung, zwei zu einem Kopfballabschluss. In 4V liegen acht sofortige Klärungen oder Schüsse nach Ecken auf einem früheren Punkt der Flugbahn. Bei 284 Ecken stimmen die erfassten Ausgangswerte für Flug und Torhüter zwischen 4U und 4V überein. Zweimal wechselte der erste Kontakt vom Torhüter zum Angriff. Die übrigen 282 blieben in derselben Gruppe.

4V verzeichnet 3 192 zugesprochene und 3 171 ausgeführte Ecken. Eine Flanke endete mit dem Schlusspfiff vor dem ersten Kontakt. Bei 708 von 826 Kontakten im Torraum griff der Torhüter zuerst ein, bei 165 davon war ein Angreifer höchstens einen Meter entfernt. Zur Vergleichbarkeit wird diese Zone in beiden Builds anhand des freien Endpunkts im Kontaktschritt eingeteilt. Der tatsächliche Kontakt kann früher liegen.

**ME-10, ME-12 und ME-22.** Vor dem Strafraum berücksichtigt der Ballführende die Sicht und die Bewegung bekannter Gegenspieler bis zur nächsten Entscheidung. Er vergleicht die mögliche Verbesserung des Schusswinkels und der Entfernung mit dem Gewinn an Torgefahr beim Weiterlaufen. Er verwendet den höheren Wert einmal. Bei der ersten Vorlage muss er den Ball sichern können. In beiden Richtungen prüft ein Test die letzten 80 cm des Laufs bei 17 und 21 m Abstand.

**ME-14 und ME-32.** Die kontrollierte eigene Vorlage verbessert bei Vollspann und Schlenzer auch die Dosierung der Schärfe. Der Einfluss steigt zwischen 13,5 und 17,5 m und hängt von Technik, Zeit, Druck, Balltempo und Reichweite ab. Bei vollem Druck oder einer Vorlage ausser Reichweite gibt es keinen Vorteil. Die Anzahl der Zufallsziehungen bleibt gleich.

Gegenüber dem zweiten Zwischenstand fallen in 4V insgesamt 79 Tore weniger. Für den ersten abweichenden Abschluss stimmen bei 388 Paaren Schütze, Zeitpunkt, Abstände, Schussart und weitere erfasste Ausgangswerte überein. Acht Partien erlauben diesen Vergleich nicht. Unter den 388 Schüssen gehen 88 statt 87 aufs Tor und elf statt sieben ins Tor. Der kleine direkte Gewinn erklärt die schlechtere Gesamtbilanz nicht. Der Einfluss auf den späteren Spielverlauf muss separat untersucht werden.

| Abstand zur Torlinie | 4U Schüsse / Tore | Zweiter Zwischenstand Schüsse / Tore | 4V Schüsse / Tore |
| --- | ---: | ---: | ---: |
| Bis 11 m | 1 155 / 284 | 1 254 / 337 | 1 178 / 312 |
| Über 11 bis 16,5 m | 2 219 / 196 | 2 415 / 217 | 2 492 / 221 |
| Über 16,5 bis 20 m | 1 683 / 54 | 1 756 / 58 | 1 722 / 63 |
| Über 20 bis 32 m | 2 009 / 22 | 1 900 / 21 | 1 901 / 29 |

Diese Auswertung zählt Schüsse mit dem Fuss ohne direkte Standardausführung bis 13,5 m seitlich der Tormitte. Die Entfernung ist der senkrechte Abstand zur Torlinie. Beim äusseren Bereich entsprechen 29 von 1 901 Abschlüssen einer Ausbeute von 1,53 %.

## Weshalb sich dieselben Angriffe wiederholen

Die Hauptmessung enthält 41 Tore aus zwölf Gruppen über 15 %. Davon beginnen 16 mit einem direkten Freistoss, drei mit einem Strafstoss und 22 im laufenden Spiel. Die Gegenprobe enthält 45 Tore aus 14 Gruppen, davon 22 nach Ecken, acht nach direkten Freistössen und 15 aus dem laufenden Spiel. Eine Änderung allein an den Freistössen kann die Überschreitungen daher nicht beheben.

**ME-50.** Die Wahl bei direkten Freistössen folgt einer starren Ortsregel. Bei weniger als 28 m Abstand zur Torlinie und weniger als 17 m seitlichem Abstand zur Mitte wurden alle 480 direkten Freistösse geschossen. Ausserhalb dieses Rechtecks wurden alle 5 641 als Pass in den Fuss ausgeführt. Die 396 erneut berechneten Partien stimmen mit den gespeicherten Verläufen überein. Bei 310 der 480 Schüsse befand sich ein weiterer eigener Feldspieler im Umkreis von 12 m. Diese Distanz allein sagt nichts über einen freien Passweg aus.

| Luftlinie zur Tormitte | Schüsse | Aufs Tor | Direkt verwandelt |
| --- | ---: | ---: | ---: |
| Unter 20 m | 83 | 27 | 3 |
| 20 bis unter 24 m | 173 | 118 | 21 |
| 24 bis unter 28 m | 180 | 131 | 26 |
| Ab 28 m | 44 | 34 | 5 |

Die Mauer, der Anlauf und die Flugkurve verdienen besonders bei kurzen Freistössen eine Prüfung. Für Team 4 führten in der ersten Saison fünf von 14 Freistössen mit Vollspann zum Tor. Spieler 184 erzielte drei, Spieler 183 zwei. Die fünf Treffer entsprechen 25 % der 20 Saisontore. Von den 58 Toren nach direkten Freistössen in der gesamten Hauptmessung fielen 55 direkt aus dem Schuss. Die anderen drei gehören zur anschliessenden Angriffsphase.

## Abnahme und nächste Prüfung

| Kriterium der Hauptmessung | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Tore je Partie | 2,376263 | 2,6–3 |
| Ecken je Team | 4,030303 | 4,5–5,5 |
| Strafstösse je Partie | 0,199495 | 0,25–0,35 |
| Partien ohne Tore | 9,59596 % | 6–9 % |
| Schüsse aus dem Strafraum | 53,651939 % | 55–65 % |
| Standardtore inkl. Strafstösse | 23,379384 % | 25–32 % |
| Verwandelte Strafstösse | 81,012658 % | 74–80 % |
| Häufigstes Muster je Team und Saison | 25 % | 0–15 % |

- **ME-04, ME-05 und ME-81.** 38 neue Tests. Im Prüfbuild, beim Commit und aus dem entpackten Projekt bestanden je 1 479 von 1 479 .NET-Tests. Die Unity-CLI prüfte 233 Dateien ohne Warnungen und Fehler. Partie 42 ergab 110 800 Schritte und 33 001 identische Ereignisse. Alle 30 Szenen bestanden mit je 100 Startwerten ab 42 und je 500 ab 2242. Szene 9 erreicht in den ersten 100 Versuchen ab 2242 mit 3 von 100 genau die Untergrenze. Diese Teilmenge zählt nicht zusätzlich.
- **Labor.** Die Hauptmessung umfasst 396 Ligapartien je Modus, 500 zusätzliche Stärkespiele, alle 51 Attributprüfungen, neun Anweisungen, 100 Pressingpaare und 27 Taktiken zu je 100 Partien. Der höchste Taktikwert beträgt 46 Siege in 100 Partien. 200 Zielschritte aus 157 verschiedenen Partien mit 361 Toren wurden technisch reproduziert. Die menschliche Sichtung steht bei 0 von 200. Alle Ergebnisse stammen von Linux x64. Unity-Editor, Mac-Vergleich und Gerätebudgets sind offen.
- **ME-07 und ME-83.** 9 Kriterien sind verfehlt und die Sichtprüfung ist offen. Zusätzliche Ligaspiele könnten die Muster in abgeschlossenen Team-Saisons nicht mehr ändern. Der Lauf über mindestens 10 000 Partien je Modus bleibt ausstehend. Die Sperre für Paket 5 und die Karriere bleibt bestehen.
- **Nächster Versuch.** Für kurze Freistösse zuerst den Flug über die Mauer und die Sicht auf Anspielstationen nachstellen. Dann die Entscheidung zwischen Pass und Abschluss mit den bestehenden E1-Aktionen prüfen. Die spätere Entwicklung nach einer kontrollierten Schussvorlage und die Kopfballdeckung bei Ecken der Gegenprobe brauchen getrennte Vergleiche. Alle bisherigen Grenzwerte bleiben bestehen.
