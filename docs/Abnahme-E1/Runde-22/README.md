# 4X · Entscheidung vor dem direkten Freistoss

**59 von 73 Prüfungen bestanden. Paket 4 bleibt gesperrt.** Mit den 510 Freistössen aus 4W und identischen Ausgangslagen fallen in 4X im Beobachtungsfenster 39 statt 22 Tore. In beiden Ligareihen steigen die Torzahlen. Das Minimum von 2,6 Toren pro Partie und die Obergrenze von 15 % je Angriffsmuster bleiben verfehlt.

[Stand 4W](Basis.md) · [Stand 4X](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [31 Tore der Hauptmessung](Tore-4X.md) · [46 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

## Beispiele für den 2D-Debugger

Im Unity-Projekt 4X unter **Football Legacy → ME-82** die ganze Partie wählen, die vier Zahlen eintragen und «Neu starten» drücken. Die Zielschritte liegen jeweils vier Sekunden vor dem entscheidenden Freistoss oder Angriff.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Beobachtung |
| ---: | ---: | ---: | ---: | --- |
| 51 | 10 | 5 | 17545 | Spieler 501 schiesst bei 17625 direkt und trifft bei 17654. In 4W wählte er den Pass zu 502. |
| 78 | 12 | 7 | 64702 | Spieler 343 passt unverändert zu 342 und erzielt nach einem Schlenzer das Tor bei 64879. |
| 164 | 1 | 8 | 72371 | Hier trifft die neue Wahl schlechter. Der frühere Pass zu 24 führte zum Tor. Der Schuss von 25 bei 72451 bleibt ohne Tor. |
| 89 | 3 | 2 | 27521 | Nach dem Abschirmen klärt Spieler 78 bei 27662. Der Ball überquert bei 27689 die Linie. Der letzte Impuls ist eine Klärung. |
| 165 | 2 | 7 | 82578 | Team 2 kommt in den Strafraum. Spieler 77 hat bei 82725 den letzten Kontakt vor dem gegnerischen Ballgewinn bei 82731. |

## Gleiche Freistösse, zwei Entscheidungen

ME-10, ME-12, ME-30 und ME-50. Der Schütze berücksichtigt, ob er die Mauer mit einer angepassten Flugbahn überwinden kann. Vor einem kurzen Pass schätzt er die Gefahr durch sichtbare Verteidiger bis zum Abschluss des Empfängers. Ein langes Zuspiel in eine weitere Distanzschussposition verliert an Wert. Diese Schätzung verwendet typische Reaktions- und Antrittswerte, keine verborgenen Gegnerattribute.

Die Messung im Ordner `Paartest` spielt die Partie bis zum betrachteten Freistoss nach 4W. Ort, Schütze, vorgesehener Empfänger und Zufallszustand werden kontrolliert. Nur diese Entscheidung wird mit 4X wiederholt. Der Versuch endet spätestens nach zehn Sekunden, früher bei Ballgewinn der Gegenseite, Spielfortsetzung, Periodenende oder Tor. Es zählt der erste eigene Abschluss.

| Wahl | Fälle | Schüsse 4W / 4X | Aufs Tor 4W / 4X | Tore 4W / 4X |
| --- | ---: | ---: | ---: | ---: |
| Weiterhin Schuss | 85 | 85 / 85 | 65 / 65 | 9 / 9 |
| Weiterhin Pass | 305 | 134 / 134 | 39 / 39 | 10 / 10 |
| Schuss anstelle des Passes | 120 | 43 / 120 | 7 / 87 | 3 / 20 |
| Alle | 510 | 262 / 339 | 111 / 191 | 22 / 39 |

In 18 Fällen trifft nur 4X, in einem nur 4W und in 21 treffen beide. Bei 61 früheren Pässen stand ein gegnerischer Feldspieler bei der Annahme weniger als drei Meter entfernt. Nur sechsmal schoss der Empfänger selbst als Erster. 4X entscheidet sich in 53 dieser 61 Fälle für den direkten Abschluss. Die erste veränderte Wahl pro Partie wurde in allen 100 abweichenden Ligaverläufen bestätigt.

## Ligabetrieb im Labor

Jede Spalte umfasst drei vollständige Serien der obersten Schweizer Liga mit zwölf erfundenen Vereinen. Je Startwertreihe wurden dieselben Paarungen und Stärken verwendet. Ergebnisse und SHA-256-Verläufe stimmen zwischen Voll- und Schnelllauf in jeder Spalte überein. Die Gegenprobe bleibt separat.

| Kennzahl | 4W ab 42 | 4X ab 42 | 4W ab 1042 | 4X ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 932 | 956 | 912 | 934 |
| Tore je Partie | 2,354 | 2,414 | 2,303 | 2,359 |
| Heimsiege / Remis / Auswärtssiege | 151 / 109 / 136 | 150 / 111 / 135 | 149 / 101 / 146 | 156 / 95 / 145 |
| Torlose Partien | 43 | 40 | 41 | 41 |
| Schüsse / davon aufs Tor | 8 653 / 2 839 | 8 761 / 2 928 | 8 631 / 2 815 | 8 784 / 2 904 |
| Schüsse im Strafraum | 4 875 (56,34 %) | 4 895 (55,87 %) | 4 852 (56,22 %) | 4 854 (55,26 %) |
| Kopfballtore | 136 (14,59 %) | 144 (15,06 %) | 155 (17,00 %) | 157 (16,81 %) |
| Ecken | 3 088 | 3 068 | 3 072 | 3 194 |
| Standardtore inkl. Strafstössen | 181 | 206 | 207 | 222 |
| Tore nach Ecken / direkten Freistössen | 83 / 25 | 86 / 50 | 104 / 28 | 106 / 43 |
| Verwandelte / ausgeführte Strafstösse | 73 / 87 | 70 / 83 | 75 / 92 | 73 / 92 |
| Fouls | 7 857 | 7 844 | 7 830 | 7 791 |
| Team-Saisons über 15 % von 36 | 7 | 7 | 9 | 11 |
| Muster über 15 % / Tore daraus | 7 / 20 | 13 / 31 | 10 / 40 | 13 / 46 |
| Grösster Anteil eines Musters | 21,05 % | 25,00 % | 20,00 % | 25,00 % |

Die vollständige Hauptmessung ergibt 6 033 direkte Freistösse. 545 liegen in der Schusszone. Bei 204 Schüssen fallen im Zehnsekundenfenster 33 Tore, bei 341 Pässen zwölf. Alle 341 Pässe kommen an. Eine getrennte Wiederholung dieser 341 Situationen mit erzwungenem Schuss ergibt 39 Tore. Der kurze Pass bleibt zu häufig. Die reguläre Angriffszählung berücksichtigt alle Ausführungsorte und kommt auf 50 Treffer nach direkten Freistössen.

### Warum Team 2 auffällt

In der ersten Serie erzielt Team 2 bei 110 Schüssen und 29 Schüssen aufs Tor sechs Treffer. Alle sechs Muster sind verschieden. Bereits ein einzelnes Tor entspricht 16,67 %. Die vereinbarte 15-%-Grenze bleibt damit rechnerisch verfehlt. In Serie drei kommt ein einzelnes Freistossmuster auf drei von zwölf Treffern.

Der Ordner `Chancen` enthält alle 66 Partien dieses Teams pro untersuchter Reihe. Eine Folge beginnt bei Ballgewinn, Ausführung eines Standards oder Ballkontakt nach einem Seitenwechsel des Ballbesitzes. Die Gebiete beruhen auf den Positionen bei den erfassten Aktionen. In der ersten Saison erreicht Team 2 in 144 Folgen den Strafraum, die Gegner in 350. In 78 der 144 Fälle bleibt der Abschluss aus. Bei Startwert 165 enden alle vier Folgen mit Strafraumkontakt ohne Schuss.

### Falsches Ziel nach dem Abschirmen

In der ersten Auswertung des Tores bei Startwert 89 war die vorherige Berührung bei 27654 als letzter Impuls vermerkt. Der neu geprüfte Auszug und die Torlinienaufzeichnung nennen die Klärung bei 27662. Alle 31 Tore der Hauptmessung in Gruppen über 15 % wurden anhand von 386 Ereignissen geprüft.

Beim Prüfen dieser Szene fiel ein Fehler in 4X auf. Nach mehr als drei Sekunden im Ballbesitz wurde Abschirmen in eine Klärung umgewandelt. Das vorhandene Ziel direkt am Spieler blieb erhalten. Bei Startwert 89 lag es 85 mm vom Spieler und 224 mm vom Ball entfernt. Der kleine Versatz bestimmte die Richtung des wuchtigen Tritts. Der Ordner `Halten` enthält 1 465 solche Aktionen in 389 der 396 Spiele. 1 308 davon entstanden im letzten Drittel. Der Spielverlauf stimmt für alle 396 Wiederholungen mit der ursprünglichen Messung überein.

## 13 verfehlte Kriterien der Hauptmessung

| Kriterium der Hauptmessung | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Tore je Partie | 2,414141 | 2,6–3 |
| Heimsiege | 37,878788 % | 42–46 % |
| Unentschieden | 28,030303 % | 23–27 % |
| Auswärtssiege | 34,090909 % | 28–33 % |
| Fouls je Team | 9,90404 | 10–13 |
| Ecken je Team | 3,873737 | 4,5–5,5 |
| Strafstösse je Partie | 0,209596 | 0,25–0,35 |
| Partien ohne Tore | 10,10101 % | 6–9 % |
| Standardtore inkl. Strafstösse | 21,548117 % | 25–32 % |
| Verwandelte Strafstösse | 84,337349 % | 74–80 % |
| Häufigstes Muster je Team und Saison | 25 % | 0–15 % |
| Stärkeunterschied >35 · Siegquote | 89,285714 % | 90–100 % |

## Prüfumfang und offene Abnahme

1 535 von 1 535 Tests bestanden unter Linux x64 in der Vorprüfung, im Prüfbuild, beim Commit und aus dem entpackten Quellarchiv. Für Unity 6000.7.0f1 wurden 233 Projektdateien ohne Fehler oder Warnungen geprüft. Die Referenzpartie blieb unverändert. Alle 30 Szenen bestanden mit je 100 Versuchen ab 42 und 1042 sowie 500 ab 2242. In der Freistossszene gingen 400 von 500 Versuchen aufs Tor.

Alle 51 Attribute, neun Anweisungen und die drei Pressingprüfungen mit 100 Paaren bestehen. Die höchste Siegzahl aus 27 Taktiken beträgt 48 von 100 Spielen. 500 Zusatzspiele zählen ausschliesslich für den Stärkevergleich. Die 200 technischen Wiedergaben aus 157 Partien mit 372 Toren zeigen keine Abweichung. Die menschliche Sichtprüfung steht bei 0 von 200.

Die Übernahme ist nach ME-07 und ME-83 gesperrt. Weitere Partien können die Musteranteile abgeschlossener Saisons nicht mehr ändern. Mindestens 10 000 Partien je Modus, der Vergleich im Mac-Editor und die Gerätebudgets bleiben offen.
