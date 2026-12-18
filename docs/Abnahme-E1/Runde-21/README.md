# 4W · Wann lohnt sich der kurze Freistoss?

**Paket 4 bleibt gesperrt.** In 4W sind 58 von 73 Kriterien erfüllt, gegenüber 63 in 4V. Der Anteil der Strafraumabschlüsse liegt in beiden Messreihen im Zielbereich. Die Zahl der Standardtore sinkt dagegen in der Hauptmessung von 220 auf 181 und in der Gegenprobe von 260 auf 207. Der deutlichste Verlust entsteht nach direkten Freistössen.

[Stand 4V](Basis.md) · [Stand 4W](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [20 Tore der Hauptmessung](Tore-4W.md) · [40 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

## Vier Situationen im 2D-Debugger

Im Unity-Projekt 4W unter **Football Legacy → ME-82** die ganze Partie wählen. Die vier Werte einer Zeile eintragen und «Neu starten» drücken. «Abspielen» oder «Einzelschritt» startet vier Sekunden vor dem beschriebenen Freistoss, Schuss oder Angriff. Der Debugger zeigt den tatsächlichen Verlauf von 4W. Der separate Schussversuch ist nur in den Prüfberichten enthalten.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Beobachtung |
| ---: | ---: | ---: | ---: | --- |
| 78 | 12 | 7 | 64702 | Bei 64782 spielt Spieler 343 zu Spieler 342. Er schiesst bei 64859 selbst mit einem Schlenzer und trifft bei 64879. |
| 51 | 10 | 5 | 17545 | Bei 17625 passt Spieler 501 zu Spieler 502. Der Gegner gewinnt den Ball vor dem ersten Abschluss. Im separaten Versuch trifft der direkte Schuss bei 17654. |
| 62 | 2 | 6 | 13908 | Spieler 78 trifft nach einem Vollspannschuss bei 13988 aus 15,57 m Abstand zur Torlinie. Im Zwischenstand mit angepasstem Freistossbogen blieb der Schuss ohne Tor. |
| 351 | 5 | 11 | 79926 | Der Angriff beginnt bei 80006. Drei Pässe, Schuss bei 80200 und Tor bei 80210. Eines von vier Toren desselben Musters für Team 5 in der dritten Saison. |

## Zwei getrennte Ligareihen

Jede Spalte umfasst drei vollständige Saisons der obersten Schweizer Liga mit zwölf erfundenen Vereinen. Die Eingaben von 4V und 4W sind innerhalb jeder Reihe identisch. Vollsimulation und Schnelllauf liefern in jeder Spalte für alle 396 Partien paarweise übereinstimmende Ergebnisse und SHA-256-Verläufe. Für die Abnahme gelten ungerundete Werte. Die Gegenprobe ab 1042 bleibt separat.

| Kennzahl | 4V ab 42 | 4W ab 42 | 4V ab 1042 | 4W ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 941 | 932 | 985 | 912 |
| Tore je Partie | 2,376 | 2,354 | 2,487 | 2,303 |
| Heimsiege / Remis / Auswärtssiege | 168 / 101 / 127 | 151 / 109 / 136 | 160 / 100 / 136 | 149 / 101 / 146 |
| Torlose Partien | 38 | 43 | 28 | 41 |
| Schüsse / davon aufs Tor | 8 872 / 2 961 | 8 653 / 2 839 | 8 813 / 3 000 | 8 631 / 2 815 |
| Schüsse im Strafraum | 4 760 (53,65 %) | 4 875 (56,34 %) | 4 731 (53,68 %) | 4 852 (56,22 %) |
| Kopfballtore | 149 (15,83 %) | 136 (14,59 %) | 169 (17,16 %) | 155 (17,00 %) |
| Ecken | 3 192 | 3 088 | 3 088 | 3 072 |
| Standardtore inkl. Strafstössen | 220 | 181 | 260 | 207 |
| Tore nach Ecken / direkten Freistössen | 98 / 58 | 83 / 25 | 117 / 67 | 104 / 28 |
| Verwandelte / ausgeführte Strafstösse | 64 / 79 | 73 / 87 | 76 / 93 | 75 / 92 |
| Fouls | 7 936 | 7 857 | 7 911 | 7 830 |
| Team-Saisons über 15 % von 36 | 10 | 7 | 11 | 9 |
| Muster über 15 % / Tore daraus | 12 / 41 | 7 / 20 | 14 / 45 | 10 / 40 |
| Grösster Anteil eines Musters | 25,00 % | 21,05 % | 29,41 % | 20,00 % |

## Was die drei Änderungen einzeln bewirken

Für die Hauptmessung gibt es zwei Zwischenstände mit denselben 396 Paarungen. Die letzte Änderung betrifft nur die Dosierung beim Abschluss mit dem Fuss nach eigener Ballführung. Sie gilt unabhängig vom Spielstand. Jeder Stand besteht alle 30 Szenenreihen mit je 100 Versuchen ab 42.

| Stand | Tore | Schüsse | Im Strafraum | Standardtore | Team-Saisons über 15 % | Tore aus solchen Mustern |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 4V | 941 | 8 872 | 4 760 | 220 | 10 | 41 |
| Wahl zwischen Schuss und Pass | 874 | 8 642 | 4 864 | 180 | 7 | 27 |
| Zusätzlich Flugbahn über die Mauer | 875 | 8 621 | 4 861 | 178 | 5 | 23 |
| 4W mit Schusskontrolle im Lauf | 932 | 8 653 | 4 875 | 181 | 7 | 20 |

Bei der Wahl zwischen Pass und Schuss ändern sich 267 von 396 Verläufen. Der angepasste Bogen verändert gegenüber dieser ersten Variante 22 Verläufe, die Ballkontrolle danach alle 396. Auch spätere Szenen können dadurch anders ausgehen. Die Torzahlen allein zeigen deshalb nur die Gesamtwirkung über die jeweilige Serie.

### ME-10, ME-12, ME-50 und ME-52 · Freistosswahl

In 4V schossen die Spieler bei allen 480 direkten Freistössen innerhalb der bisherigen Schusszone selbst. Die Zone umfasst weniger als 28 m Abstand zur Torlinie und weniger als 17 m seitlichen Abstand zur Tormitte. In 4W prüft der Schütze den beobachteten Passweg, die Abseitslinie und die Abschlussposition eines Mitspielers in 2 bis 18 m Entfernung. Neben dem möglichen Raumgewinn zählen der Winkel zum Tor und das Freistosskönnen des Schützen.

Von 6 036 direkten Freistössen lagen 510 in der Zone. Die Spieler erkannten hier jeweils eine Mauer. 85 Mal schossen sie selbst, davon 65 Mal aufs Tor mit neun direkten Treffern. 425 Mal passten sie zu einem im selben Schritt beobachteten Mitspieler. Alle 425 Zuspiele erreichten das vorgesehene Ziel. Aber in 248 Fällen kam es danach im Beobachtungsfenster zu keinem eigenen Schuss.

**Was wäre bei einem direkten Schuss passiert?** Der getrennte Versuch im Ordner `Schussprobe` startet für jeden dieser 425 Pässe die Partie mit identischen Eingaben neu. Erst wenn die Engine bei demselben Freistoss denselben Empfänger gewählt hat, löst die Versuchsversion stattdessen einen Schuss aus. Geprüft werden Startwert, Teams, Schütze, Lage, Empfänger und Schritt. Die beiden Wege können danach unterschiedliche Zufallszahlen verbrauchen. Ein zweiter Lauf aus dem entpackten Quellarchiv lieferte eine bytegleiche Ergebnistabelle.

Das Fenster umfasst höchstens 200 Schritte oder zehn Sekunden. Es endet vorzeitig bei gegnerischem Ballgewinn, einer neuen Spielfortsetzung, einem Periodenende oder einem Tor. Die Spalten «aufs Tor» zählen jeweils den ersten eigenen Schuss. Die Tore schliessen mögliche Nachschüsse ein.

| Ausgangslage | Fälle | Aufs Tor nach Pass | Tore nach Pass | Direktschuss aufs Tor | Tore nach Direktschuss |
| --- | ---: | ---: | ---: | ---: | ---: |
| Alle gewählten Pässe | 425 | 46 | 13 | 288 | 54 |
| Unter 6 m seitlich der Tormitte | 293 | 25 | 8 | 195 | 41 |
| 6 bis unter 12 m seitlich | 113 | 17 | 4 | 79 | 11 |
| 12 bis unter 17 m seitlich | 19 | 4 | 1 | 14 | 2 |

In vier Situationen treffen beide Varianten, in neun nur der Passweg und in 50 nur die Schussvariante. Von den 54 Treffern fallen 53 direkt. Die Differenz von 41 Treffern darf nicht zu den 932 Ligatoren addiert werden. Eine andere Ausführung ändert auch den weiteren Verlauf der Partie. Die 25 in der Ligastatistik ausgewiesenen Tore nach direkten Freistössen verwenden die reguläre Angriffszählung aller Freistösse. Für das Experiment gelten die engere Schusszone und das eigene Zeitfenster.

**Folgerung für die nächste Korrektur.** Der Spieler überschätzt den Raumgewinn durch einen sicheren Pass. Die Wahl bewertet die typische Flugbahn vor der Anpassung an die Mauer. Sie sollte auch die tatsächlich erreichbare Schussbahn und den Druck bis zur ersten Schussmöglichkeit des Empfängers berücksichtigen. Bei zentralen Freistössen ist die Differenz am grössten. Die neun Fälle, in denen nur der Pass zum Tor führt, bleiben wichtige Gegenbeispiele.

### ME-30, ME-32 und ME-50 · Die Mauer

Bei einer erkannten Mauer berechnet der Spieler den ungestörten Flug mit Schwerkraft und Luftwiderstand. Falls die übliche Bahn zu flach ist, nimmt er in Schritten von 25 mm pro Simulationsschritt Schärfe heraus. Das Ziel für den Ballmittelpunkt liegt bei 2,30 m über dem Boden an der Mauer und bei 0,30 bis 2,10 m an der Torlinie. Erst danach wirkt die Ausführungsstreuung. Ist keine passende Bahn möglich, bleibt der übliche Schuss erhalten.

In der gespiegelten Prüfung mit 16,5 m Abstand stieg der Ball an der Mauer von 1 845 auf 2 294 mm. An der Torlinie erreichte er 2 063 mm. Bei 24 m blieb der Schuss unverändert. In Szene 21 gingen 36 von 100 Freistössen aufs Tor. Die Zusatzreihe ab 2242 ergab 158 von 500, davon 32 in den ersten 100 Versuchen. Hier zählt das Ereignis «aufs Tor», auch wenn der Torhüter hält.

### ME-14 und ME-22 · Abschluss im Lauf

Rollt der Ball nach eigener Ballführung im Schritt des Spielers mit, helfen Ballannahme und passende Geschwindigkeit bei der Schussdosierung. Quergeschwindigkeit, schlechter Kontakt und Druck verringern den Vorteil. Ein fremder Ball, ein hoher Ball und voller Druck schliessen ihn aus.

Im Vergleich zum Zwischenstand mit angepasstem Bogen lässt sich der erste unterschiedliche Schuss in 395 von 396 Spielen mit übereinstimmenden erfassten Ausgangswerten vergleichen. 142 statt 134 Schüsse gehen aufs Tor. Es fallen 34 statt 35 Tore. Fünf Schüsse führen nur mit der neuen Dosierung zum Tor, sechs nur mit der bisherigen. Die über alle Spiele gezählten 57 zusätzlichen Tore lassen sich daher nicht dem ersten geänderten Schuss allein zuschreiben.

## Welche Muster die Freigabe verhindern

In der Hauptmessung stammen 17 der 20 Tore über der Mustergrenze aus dem laufenden Spiel, drei aus Strafstössen. Alle sieben betroffenen Team-Saisons enden mit weniger als 20 Treffern. Der höchste Anteil liegt bei Team 5 mit vier von 19 Toren. In der Gegenprobe kommt Team 5 in der zweiten Saison auf fünf von 25 Toren mit demselben Muster. Der Angriff beginnt im zentralen Korridor, umfasst zwei bis vier Pässe, dauert sieben bis unter 18 Sekunden und endet mit einem Vollspannschuss.

Die beiden Reihen ergeben 20 Tore aus 19 Partien und 40 Tore aus 34 Partien in Gruppen über 15 %. Zusätzliche Partien verändern eine abgeschlossene Team-Saison nicht mehr. Daher wurde 4W nicht auf 10 000 Partien je Modus erweitert. Die vollständige Abnahme bleibt erforderlich.

## 14 verfehlte Kriterien der Hauptmessung

| Kriterium der Hauptmessung | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Tore je Partie | 2,353535 | 2,6–3 |
| Heimsiege | 38,131313 % | 42–46 % |
| Unentschieden | 27,525253 % | 23–27 % |
| Auswärtssiege | 34,343434 % | 28–33 % |
| Schüsse je Team | 10,925505 | 11–14 |
| Fouls je Team | 9,920455 | 10–13 |
| Rote Karten je Partie | 0,14899 | 0,15–0,25 |
| Ecken je Team | 3,89899 | 4,5–5,5 |
| Strafstösse je Partie | 0,219697 | 0,25–0,35 |
| Partien ohne Tore | 10,858586 % | 6–9 % |
| Standardtore inkl. Strafstösse | 19,420601 % | 25–32 % |
| Verwandelte Strafstösse | 83,908046 % | 74–80 % |
| Häufigstes Muster je Team und Saison | 21,052632 % | 0–15 % |

## Tests und offene Abnahme

- 1 515 von 1 515 .NET-Tests bestanden im Prüfbuild, beim Commit und nach dem Entpacken des Quellarchivs. Die 36 neuen Fälle prüfen Schusswahl, Flugbahn und Ballkontrolle. Im ersten Gesamtlauf wich die Referenzpartie vom Vorgänger ab. Erst nach zwei übereinstimmenden Durchläufen mit 109 800 Schritten und 32 490 Ereignissen wurde die Referenz aktualisiert.
- Die 30 Laborszenen bestehen bei je 100 Versuchen ab 42 und ab 1042 sowie bei 500 ab 2242. Die ersten 100 ab 2242 sind in den 500 enthalten. In Szene 9 entsprechen drei Schüsse in diesen ersten 100 Versuchen genau der Untergrenze. Über 500 Versuche waren es 32.
- Das Labor prüfte 51 Attribute, neun Anweisungen, 100 Pressingpaare, 500 zusätzliche Stärkespiele und 27 Taktiken mit je 100 Spielen. Die höchste Siegzahl betrug 47 von 100. Bei über 35 Punkten Stärkeunterschied gewann das stärkere Team 102 von 112 Spielen. Die Zusatzspiele zählen ausschliesslich für ihre jeweiligen Prüfungen.
- Alle 200 technischen Wiedergaben erreichten ihren Zielschritt. Sie betreffen 157 verschiedene Partien mit 367 Toren. Die menschliche Sichtprüfung steht bei 0 von 200.
- Linux x64 mit .NET 8. Die strikte Projektprüfung für Unity 6000.7.0f1 umfasst 233 Dateien ohne Fehler oder Warnungen. Der Vergleich im Mac-Editor und die Leistungsmessung auf dem Zielgerät sind offen. ME-07 und ME-83 sperren die Übernahme und den Ausbau der Karriere.
