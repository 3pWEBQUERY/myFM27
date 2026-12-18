# Paket 4 · Runde 32 · Kopfballablagen und Ecken

[4AI](Basis.md) · [4AJ](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**Keine Freigabe.** 4AJ erreicht 64 von 73 Kriterien, 4AI erreichte 66. Nach dem ersten geänderten Kopfball je Partie erreichen in beiden Reihen mehr Bälle einen Mitspieler. Die Mannschaften kommen häufiger zum Abschluss. Viele frühere Abstösse werden allerdings zu Einwürfen. Ecken, Standardtore, Strafstossverwertung und Musterhäufigkeit verfehlen in beiden Reihen die Vorgaben. ME-07 sperrt die Karriere und ME-83 die Übernahme.

## Beispiele im 2D-Debugger · ME-82

Im Unity-Editor «Football Legacy → ME-82» öffnen. Als Ausgangslage die ganze Partie wählen, Startwert, Heim-ID, Gast-ID und Zielschritt eintragen. «Neu starten» wählen und den angegebenen Spieler auswählen. Der Zielschritt liegt vier Sekunden vor der Ablage. Für das Feld «Anspiel» kann man auch den genauen Kopfballschritt als Ziel setzen. Eine Sofortaktion im Luftduell hat im Debugger keine eigene vollständige Bewertungsliste.

| Startwert | Heim | Gast | Zielschritt | Kopfball | Spieler | Anspiel in 4AJ | Ausgang 4AI | Ausgang 4AJ |
| ---: | ---: | ---: | ---: | ---: | --- | --- | --- | --- |
| 142 | 10 | 2 | 4293 | 4373 | Gast Nr. 6 | Nr. 11 | angekommen, Abstoss | angekommen, Tor |
| 58 | 7 | 10 | 9521 | 9601 | Heim Nr. 7 | Nr. 6 | verfehlt, Abstoss | angekommen, Abschluss, Ballverlust |
| 42 | 12 | 1 | 25393 | 25473 | Heim Nr. 7 | Nr. 9 | verfehlt, Abstoss | angekommen, Ballverlust |
| 44 | 3 | 10 | 4200 | 4280 | Heim Nr. 6 | Nr. 11 | angekommen, Abstoss | verfehlt, Einwurf |
| 48 | 2 | 12 | 4229 | 4309 | Gast Nr. 7 | Nr. 9 | verfehlt, Ballverlust | verfehlt, Ballverlust |

**Startwert 142.** Gast Nr. 6 erreicht in Schritt 4373 den Ball in 1,862 m Höhe. Gast Nr. 11 erhält ihn in beiden Versionen. Bei 4AI liegt der Ball beim Anschlusskontakt noch auf Kopfhöhe und fliegt nach dem nächsten Kopfball in Schritt 4417 ins Toraus. Bei 4AJ spielt Nr. 6 kürzer und flacher. Im weiteren Angriff schliesst Gast Nr. 10 in Schritt 4469 ab. Der Kopfball überquert in Schritt 4482 die Torlinie. Der Angriff begann mit einem Einwurf und zählt gemäss Messverfahren nicht als Standardtor.

**Startwert 44.** Hier scheitert die neue Ablage. Der Ball geht ins Seitenaus. Ein sichtbarer Lauf und ein Ziel innerhalb des Spielfelds garantieren keinen erfolgreichen Pass. Alle fünf Beispiele wurden mit der Spielabfrage beider Bibliotheken nachgestellt. Die Darstellung auf dem Mac bleibt zu prüfen.

## Vom Kopfball zum zweiten Ball · ME-10, ME-12, ME-14, ME-25 und ME-30

In 4AI entscheidet ein Feldspieler bei einem hohen Ball zuerst über den direkten Abschluss. Ist dieser nicht möglich, klärt er den Ball. Im Angriffsdrittel liegt das Ziel dabei 18 Meter weiter vorn, höchstens auf der Grundlinie, und jeweils 4,8 Meter von der näheren Seitenlinie entfernt. Ein Kopfball mit viel Tempo kann so ohne weiteren Kontakt ins Aus gehen. In den beiden Reihen enden 3 313 von 8 792 und 3 425 von 9 068 Abstössen nach solchen Kopfballklärungen des Angriffs.

4AJ prüft vor der Klärung, ob ein angespielter Mitspieler den Angriff fortsetzen könnte. Dafür gelten diese Entscheidungen.

1. Der direkte Kopfball aufs Tor behält Vorrang. Eine Ablage kommt nur im Angriffsdrittel bei höchstens 75 cm waagrechtem Abstand zum Ball infrage. Die Sprunghöhe und der Ausgang des Luftduells wurden zu diesem Zeitpunkt schon geprüft.
2. Der Spieler benötigt eine eigene Beobachtung des Balls und des Mitspielers. Sie darf höchstens drei Schritte plus den Wert für Antizipation zurückliegen. Er schreibt den Lauf ab der ursprünglichen Sichtung höchstens um diese Dauer fort. Für den Entscheid zählen die beobachteten Laufwege und die geschätzte Abseitslinie.
3. Der Mitspieler und der geschätzte Annahmeort müssen 2 bis 14 Meter entfernt sein. Der Zielpunkt muss vor oder auf Höhe der Körperquerachse und mindestens einen Meter innerhalb der Feldgrenzen liegen. Das bekannte Risiko im Passweg muss wie bei der kurzen Freistossvariante unter 28 Punkten liegen. Unter verbleibenden Zielen entscheiden Torgefahr, Risiko und Distanz.
4. Die Ablage ist ein Pass in den Lauf. Kopfballtechnik und Distanz begrenzen die Schärfe. Den vertikalen Impuls berechnet der Spieler für eine angestrebte Ankunft auf Kniehöhe. Streuung, Ballphysik und Reaktionen der anderen Spieler bestimmen den tatsächlichen Verlauf. Das Feld «Anspiel» zeigt den beabsichtigten Empfänger. Die Statistik zählt den wirklichen Kontakt.

Die Auswahl ändert keine Vorentscheidung über einen direkten Abschluss. Vor dem eigenen Tor gilt die bisherige Notabwehr. Die Simulation erhält keine Informationen über Saisonanteile, frühere Muster oder die Vorgaben der Abnahme.

## Wie die Ereignisse ausgewertet wurden · ME-80 und ME-83

Jede der vier Reihen besteht aus drei Saisons mit jeweils zwölf Vereinen und 132 Spielen. Für die Nachmessung wurde jede Partie mit derselben Simulationsbibliothek Schritt für Schritt neu ausgeführt. Die Eingaben, Tore und die Verlaufsprüfsummen wurden mit den ursprünglichen Ergebnissen in beiden Modi verglichen. Wiederholungen zählen nicht als zusätzliche Partien. Das Prüfarchiv enthält die Rohdaten, das Messprogramm und die Auswertung.

Bei allen Abstössen und Ecken wird die letzte Ballberührung vor dem Aus ausgewertet. Beim Torhüter zählt die Person unabhängig von der Aktion. Bei einem Feldspieler wird eine Klärung ab 1,10 Meter Ballhöhe als Kopfball gewertet. Ein Abpraller nach Körperkontakt zählt getrennt.

Die Tabelle unterscheidet zugesprochene und ausgeführte Ecken. Fällt die Pause oder der Schlusspfiff in die Vorbereitung, bleibt die Ecke zugesprochen. Für einen Abschluss nach der Ecke gilt das festgelegte Zeitfenster von höchstens 200 Schritten ab der Ausführung. Eine gegnerische Ballkontrolle, eine neue Spielfortsetzung oder das Ende des Spielabschnitts beendet die Beobachtung. Bei mehreren Abschlüssen zählt die Schussart des ersten. Ein späterer Nachschuss kann trotzdem ein Tor aus der Ecke sein.

Bei Kopfballablagen beobachten wir die ersten sieben Sekunden ab dem Abspiel. Wir beenden die Beobachtung beim ersten Ballgewinn, Tor, Ende des Spielabschnitts oder der nächsten Spielfortsetzung. Mehrere Ablagen im selben Angriff können dasselbe Folgeereignis haben. Die Werte zählen Aktionen. Ob die Ablage ankommt, beurteilen wir unabhängig davon anhand des vollständigen Passereignisses.

## Auswertung der Ballkontakte

| Messgrösse | 4AI ab 42 | 4AJ ab 42 | 4AI ab 1042 | 4AJ ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Abstösse | 8792 | 7759 | 9068 | 7777 |
| Nach Kopfballklärung des Angriffs | 3313 | 2118 | 3425 | 2110 |
| Kopfballklärungen und Ablagen im Angriffsdrittel | 8124 | 8111 | 8138 | 8186 |
| Davon Ablagen | 0 | 2801 | 0 | 2941 |
| Beim Mitspieler angekommen | 0 | 1604 | 0 | 1675 |
| Davon beim vorgesehenen Mitspieler | 0 | 1591 | 0 | 1659 |
| Ablage mit Folgeabschluss | 0 | 135 | 0 | 132 |
| Ablage mit anschliessendem Tor | 0 | 27 | 0 | 18 |
| Ablage mit anschliessender Ecke | 0 | 28 | 0 | 17 |
| Ecken | 3137 | 3217 | 3151 | 3209 |
| Nach letztem Kontakt des Torwarts | 1263 | 1328 | 1237 | 1316 |
| Nach Kopfballklärung | 759 | 787 | 746 | 801 |
| Nach flacher Klärung | 571 | 541 | 570 | 534 |
| Nach Block | 301 | 318 | 329 | 321 |
| Übrige Kontakte vor Ecken | 243 | 243 | 269 | 237 |
| Ecken ausgeführt | 3105 | 3191 | 3128 | 3184 |
| Davon bei einem Mitspieler angekommen | 924 | 870 | 886 | 877 |
| Ecken mit Abschluss | 572 | 535 | 538 | 534 |
| Erster Abschluss per Kopf | 535 | 505 | 519 | 512 |
| Davon aufs Tor | 264 | 261 | 255 | 258 |
| Tore nach Ecken | 102 | 108 | 92 | 92 |
| Davon per Kopf | 91 | 94 | 87 | 82 |
| Tore nach direkten Freistössen | 47 | 32 | 45 | 52 |
| Tore nach indirekten Freistössen | 0 | 1 | 0 | 0 |
| Tore nach Elfmetern samt Nachschüssen | 92 | 92 | 84 | 86 |

### Erste geänderte Entscheidung pro Partie

| Messgrösse | 4AI ab 42 | 4AJ ab 42 | 4AI ab 1042 | 4AJ ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Paarweise verglichene Situationen | 395 | 395 | 394 | 394 |
| Kopfball erreicht eigenen Mitspieler | 42 | 222 | 30 | 221 |
| Abstösse als nächste Unterbrechung im Zeitfenster | 185 | 22 | 188 | 20 |
| Einwürfe | 0 | 165 | 0 | 157 |
| Eckball, Abstoss oder Einwurf | 185 | 191 | 188 | 182 |
| Gegnerische Ballgewinne | 167 | 164 | 171 | 165 |
| Ecken | 0 | 4 | 0 | 5 |
| Mit Abschluss | 6 | 21 | 1 | 18 |
| Mit eigenem Tor | 1 | 5 | 0 | 1 |

Bei der ersten geänderten Entscheidung einer Partie stimmen Startwert, Paarung, Schritt, ausführender Spieler, Position, Ausrichtung und Ballkoordinaten mit der zugehörigen Kopfballklärung in 4AI überein. Verglichen werden nur solche Paare. Die späteren Ereignisse sind als mögliche Folgen der veränderten Spielzüge zu lesen. Ein abweichender weiterer Spielverlauf kann auch die nächsten Entscheidungen und den Zufallsstrom verändern.

## Welche Ablagen im Seitenaus enden

| Kopfballablagen in 4AJ | Ab 42 | Angekommen | Ins Seitenaus | Ab 1042 | Angekommen | Ins Seitenaus |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Alle | 2801 | 1604 | 925 | 2941 | 1675 | 943 |
| Direkt nach Einwurf | 2617 | 1490 | 922 | 2722 | 1528 | 942 |
| Ablage zum Einwerfenden | 2565 | 1459 | 922 | 2667 | 1495 | 942 |
| Nach Einwurf zu einem Dritten | 52 | 31 | 0 | 55 | 33 | 0 |
| Direkt nach Abstoss | 34 | 17 | 0 | 30 | 17 | 0 |
| Direkt nach Ecke | 5 | 4 | 0 | 8 | 6 | 0 |
| Näher zur Seitenlinie als der Ball | 2684 | 1530 | 925 | 2819 | 1596 | 943 |
| Ziel höchstens 3 m von der Seitenlinie | 2184 | 1246 | 873 | 2239 | 1272 | 892 |
| Ziel über 3 m von der Seitenlinie | 617 | 358 | 52 | 702 | 403 | 51 |
| Abstand zum Ziel unter 4 m | 1932 | 1083 | 673 | 2025 | 1137 | 672 |
| Abstand zum Ziel ab 4 m | 869 | 521 | 252 | 916 | 538 | 271 |

Die Zeilen beschreiben teilweise dieselben Aktionen. «Direkt» setzt voraus, dass der vorangegangene Pass beim ausführenden Spieler auf den exakten Koordinaten des Kopfballs endet. Für «Ins Seitenaus» muss die Ablage selbst die Seitenlinie vollständig überqueren. Ein späterer Einwurf desselben Angriffs zählt hier nicht. Die Zielentfernung bezieht sich auf den Ball, die Reichweite bei der Entscheidung auf den Spieler.

**Fast alle Ablagen ins Seitenaus sind Rückgaben an den Einwerfenden.** In der Hauptreihe trifft das auf 922 von 925 Fällen zu, in der Gegenprobe auf 942 von 943. Bei Zielpunkten höchstens drei Meter von der Linie entfernt enden rund 40 % der Ablagen im Aus. Bei mehr als drei Metern sind es in beiden Reihen weniger als 9 %. Die Grenze von drei Metern dient der Beschreibung der Daten und ist keine zusätzliche Spielregel.

Beim ersten vergleichbaren Kopfball je Partie erreicht in 4AJ mehr als die Hälfte der Zuspiele einen Mitspieler. Doch statt der früheren Abstösse gibt es nun häufig Einwürfe. Die Summe der Eckbälle, Abstösse und Einwürfe im Zeitfenster ändert sich in der Hauptreihe von 185 auf 191, in der Gegenprobe von 188 auf 182. Die Zahl der anschliessenden Abschlüsse steigt in beiden Reihen. Aus den wenigen Toren lässt sich keine verlässliche Änderung der Torquote ableiten.

**Nächster Prüfpunkt.** Beim Einwurf den Weg des Einwerfenden zurück aufs Feld, die Zeit bis zu seinem nächsten Ballkontakt und die Landestelle der Ablage zusammen prüfen. Für Ecken bleiben zwei Fragen getrennt. Wo berührt die Abwehr den Ball vor dem Aus und wer erreicht die anschliessende Hereingabe zuerst? Keine dieser Fragen lässt sich über eine vorgegebene Zahl an Eckbällen oder Toren lösen.

## Zwei getrennte Ligareihen

| Messgrösse | 4AI ab 42 | 4AJ ab 42 | 4AI ab 1042 | 4AJ ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 163 / 98 / 135 | 175 / 88 / 133 | 177 / 101 / 118 | 174 / 99 / 123 |
| Tore | 1072 | 1144 | 1037 | 1075 |
| Tore je Spiel | 2,707 | 2,889 | 2,619 | 2,715 |
| Torlose Spiele | 30 | 25 | 23 | 25 |
| Schüsse je Mannschaft | 11,035 | 11,609 | 11,270 | 11,475 |
| Schüsse aufs Tor | 33,70 % | 33,80 % | 32,10 % | 33,07 % |
| Passquote | 78,89 % | 78,93 % | 78,90 % | 78,96 % |
| Fouls je Mannschaft | 10,130 | 10,306 | 10,131 | 10,242 |
| Ecken je Mannschaft | 3,961 | 4,062 | 3,979 | 4,052 |
| Tore nach Standards | 241 | 233 | 221 | 230 |
| Anteil nach Standards | 22,48 % | 20,37 % | 21,31 % | 21,40 % |
| Kopfballanteil | 14,55 % | 14,86 % | 14,37 % | 14,23 % |
| Verwandelte / geschossene Strafstösse | 91 / 114 | 92 / 113 | 84 / 109 | 86 / 106 |
| Team-Saisons über 15 % von je 36 | 9 | 3 | 6 | 9 |
| Gruppen über 15 % / Tore daraus | 12 / 37 | 3 / 13 | 7 / 22 | 10 / 39 |
| Höchster Anteil | 3 von 11 (27,27 %) | 4 von 14 (28,57 %) | 5 von 18 (27,78 %) | 4 von 20 (20,00 %) |

Ab Startwert 42 ändern sich gegenüber 4AI 395 von 396 Spielverläufen und 353 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AI 394 von 396 Spielverläufen und 356 Endresultate.

### Noch verfehlte Werte der Hauptreihe

| Messgrösse | Einheit | Ist | Vorgabe |
| --- | --- | ---: | ---: |
| Partien der obersten Liga |  | 396 | ≥ 10000 |
| Unentschieden | % | 22,222222 | 23–27 |
| Auswärtssiege | % | 33,585859 | 28–33 |
| Ecken je Team |  | 4,061869 | 4,5–5,5 |
| Tore in der zweiten Halbzeit | % | 52,01049 | 53–57 |
| Standardtore inkl. Strafstösse | % | 20,367133 | 25–32 |
| Verwandelte Strafstösse | % | 81,415929 | 74–80 |
| Häufigstes Muster je Team und Saison | % | 28,571429 | 0–15 |

In 4AJ liegt die Quote der Heimsiege in beiden Reihen im Zielbereich. In der Hauptreihe fehlen vier Remis bis zur Untergrenze von 23 %. 133 Auswärtssiege sind drei mehr als bei maximal 33 % erlaubt. Die Gegenprobe erfüllt alle drei Ergebnisquoten.

**Ecken und Standardtore.** Bei 396 Partien erfordert der Zielbereich mindestens 3 564 Ecken. In der Hauptreihe fehlen 347, in der Gegenprobe 355. In der Hauptreihe nehmen die Tore nach Ecke um sechs zu. Nach direkten Freistössen fallen 15 Tore weniger und nach indirekten Freistössen eines mehr. Die 92 Tore nach Strafstössen bleiben gleich. Damit fallen insgesamt acht Standardtore weniger, während die Gesamtzahl der Treffer um 72 steigt. Die Untergrenze von 25 % verlangt bei diesen Torsummen mindestens 286 bzw. 269 Standardtore. Es sind 233 bzw. 230.

Für die Strafstossverwertung zählt der erste Schuss. Der Anteil liegt in beiden Reihen über 80 %. Bei unveränderter Zahl von Strafstössen wären höchstens 90 von 113 bzw. 84 von 106 Treffern zulässig gewesen. Beim Anteil der Standardtore zählt auch ein späterer Treffer während der festgelegten Angriffsphase.

**Angriffsmuster.** Die Hauptreihe enthält drei Gruppen über 15 %. Team 11 trifft viermal nach schnellem zentralem Aufbau mit Schlenzer, bei 14 Saisontoren. Team 9 trifft sechsmal nach schnellem zentralem Aufbau mit Vollspann, bei 28 Toren. Team 2 trifft dreimal über denselben Flügel nach zwei bis vier Pässen mit Vollspann, bei 15 Toren. Die [13 betroffenen Treffer](Tore-4AJ.md) stammen aus 13 Partien.

In der [Gegenprobe](Tore-Gegenprobe.md) betreffen zehn Gruppen neun Team-Saisons und 39 Treffer in 34 Partien. Sechs dieser Gruppen sind schnelle zentrale Angriffe mit höchstens einem Pass. In der Hauptreihe sinkt die Zahl betroffener Team-Saisons von neun auf drei, in der Gegenprobe steigt sie von sechs auf neun. Eine verlässliche Verbesserung der Angriffsmuster ist nicht belegt.

Bereits abgeschlossene Saisons bleiben auch nach weiteren Spielen über der Mustergrenze. Für die Endabnahme ist ein neuer Stand mit mindestens 10 000 Ligapartien erforderlich. Für diese Fassung bleiben die Entwicklungsmessungen getrennt. Kein Grenzwert und keine Musterkategorie wurden verändert.

## Technische Prüfungen · ME-04, ME-81, QS-01 und QS-02

- 4AI entspricht `7077b3a`, 4AJ entspricht `044c8b5`. Die strenge Unity-Projektprüfung für 6000.7.0f1 erfasst 233 Dateien ohne Fehler, Warnungen oder ungeprüfte Dateien. Die Entwicklungsmessungen liefen unter Linux x64 mit .NET 8 und parallelen Aufgaben.
- Vor der Korrektur scheitern sechs von 17 gezielten Fällen. Nach der Änderung bestehen 387 ausgewählte Tests. 14 weitere prüfen unter anderem Entfernungsgrenzen, die Wahl zwischen zwei Empfängern und Läufe aus dem Spielfeld. Danach bestehen 401 ausgewählte Tests. Der Git-Commit und das entpackte Quellarchiv bestehen jeweils alle 1 748 Tests.
- Die Referenzpartie mit Startwert 42, Heim 1 und Gast 2 endet 3:0. Beide Modi erzeugen dieselben 111 240 Schritte und 32 960 Ereignisse. Die Verläufe und Endergebnisse aller 396 Ligaspiele jeder Reihe stimmen zwischen Voll- und Schnelllauf überein.
- Alle 30 Szenen bestehen bei je 100 Versuchen ab 42, 1042 und 2242 sowie 500 ab 2242. Die letzte Reihe umfasst die ersten 100 Versuche ab 2242. In der Hauptmessung kommen 500 Stärkespiele, 27 Taktiken mit je 100 Spielen, 100 Pressingpaare sowie die Kontrollen für 51 Attribute und neun Anweisungen hinzu.
- Die 200 technischen Wiedergaben stammen aus 157 verschiedenen Partien mit 465 Toren. Die Verlaufsprüfsummen stimmen überein. Die persönliche Bewertung der 200 Szenen und die Prüfung auf dem Mac bleiben offen.

Auszug aus dem Test des Quellarchivs und der endgültigen Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1748
     Passed: 1748
 Total time: 1.1640 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 623 s
```
