# Paket 4 · Runde 42 · Fouls, Vorteil und Strafraumlinie

[4AS](Basis.md) · [4AT](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Fouls](Fouls.md) · [Standards](Standards.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**4AT erfüllt 65 von 73 Kriterien in der Hauptreihe. 4AS erfüllte 64.** Fouls je Team und Strafstösse je Partie liegen jetzt in beiden Reihen im Zielbereich. Die Verwertung der Strafstösse verfehlt das Ziel in beiden Reihen. Unentschieden, Auswärtssiege, Ecken, der Anteil der Standardtore und die Vielfalt der Tormuster verfehlen es ebenfalls. ME-07 und ME-83 sperren die Übernahme. Die Grenzwerte bleiben unverändert.

## Im Match-Labor nachspielen

«Ganze Partie» wählen, Startwert, Heim- und Gast-ID sowie Zielschritt eintragen und «Neu starten» wählen. Die Einstiege liegen vier Sekunden vor der betreffenden Aktion. «Einzelschritt» führt jeweils 50 ms weiter. Im separaten Prüfarchiv lassen sich die Aufzeichnungen `Vorteil-4AT.html` und `Strafraum-4AT.html` auch direkt im Browser öffnen.

| Startwert | Heim | Gast | Zielschritt | Szene |
| ---: | ---: | ---: | ---: | --- |
| 54 | 12 | 3 | 61334 | Flanke und Foul vor dem Tor |
| 54 | 12 | 3 | 61775 | Strafstoss und Parade |
| 89 | 3 | 2 | 5145 | Abgefangener Pass nach dem Foul |
| 69 | 8 | 2 | 30960 | Rückpfiff an den Kontaktort |

### Weshalb ein Strafstoss entsteht

Bei Startwert 54 flankt Gast Nr. 7 in Schritt 61347. Gast Nr. 10 nimmt an. In Schritt 61414 foult Heim Nr. 4. Die fortlaufenden Prüfsummen für Spielbewegung, Absichten, Ball und Zufallszustand stimmen bis zum vorherigen Schritt überein.

- Der Verteidiger steht 23,7 cm vor der Strafraumlinie. In 4AS erhält Gast dort einen direkten Freistoss.
- Das ausgestreckte Bein trifft im Modell den zugewandten Rand des Angreifers. Der berechnete Kontakt liegt 44,8 cm innerhalb des Strafraums. Für die Entscheidung zählt dieser Punkt. Zur Ausführung legt 4AT den Ball auf den Elfmeterpunkt.
- Gast Nr. 7 schiesst in Schritt 61855. Heim Nr. 1 hält neun Schritte später. Die Partie endet in beiden Versionen 0:0.

### Weshalb ein Fehlpass zum Rückpfiff führt

Bei Startwert 89 foult Gast Nr. 9 in Schritt 5225 Heim Nr. 6. Der Gefoulte passt drei Schritte später. Beim Flug des Balls erlischt in 4AS bereits in Schritt 5235 die Möglichkeit zum Rückpfiff. Nach 21,78 m erreicht Gast Nr. 4 den Ball. In 4AT pfeift der Schiedsrichter 1,75 Sekunden nach dem Foul in Schritt 5260 zurück. Die begünstigte Mannschaft hatte den Pass nie unter Kontrolle. Der direkte Freistoss liegt bei 63,875 / 15,432 m.

Bei Startwert 69 foult Heim Nr. 7 in Schritt 31040 Gast Nr. 8. Das Zuspiel ab Schritt 31048 endet in Schritt 31072. Die Aufzeichnung zeigt zusätzlich, wie sich der Ort für den Rückpfiff durch das ausgestreckte Bein um rund 1,04 m verschiebt.

### Startwert 42 · Die Ligapartie mit Heim 12 und Gast 1

Die ganze Partie startet bei Zielschritt 0. Sie endete in 4AS 3:4 und in 4AT 2:2. Der erste Unterschied in den vier fortlaufenden Prüfsummen tritt in Schritt 19046 auf. Beide Versionen zeigen dem Gastspieler Rot. Der direkte Freistoss liegt in 4AT an einem anderen Ort. Mit den veränderten Eingaben nach diesem Entscheid entwickelt sich auch der Rest der Partie anders.

| Spielstand | Zielschritt | Abschluss | Tor | Schütze | Schussart |
| --- | ---: | ---: | ---: | --- | --- |
| 0:1 | 30823 | 30903 | 30908 | Gast Nr. 10 | Innenseite |
| 0:2 | 37066 | 37146 | 37151 | Gast Nr. 10 | Innenseite |
| 1:2 | 84710 | 84790 | 84793 | Heim Nr. 11 | Innenseite |
| 2:2 | 103326 | 103406 | 103407 | Heim Nr. 25 | Innenseite |

### Startwert 42 · Die Referenz mit Heim 1 und Gast 2

Die technische Referenz verwendet andere Vereine als die erste Ligapaarung. Ihr erster Unterschied liegt in Schritt 13604. Die [ersten 24 Paarungen](Paarungen.md) zeigen die jeweiligen Einstiege und die erste festgestellte Abweichung.

| Spielstand | Zielschritt | Abschluss | Tor | Schütze | Schussart |
| --- | ---: | ---: | ---: | --- | --- |
| 1:0 | 25218 | 25298 | 25308 | Heim Nr. 10 | Kopfball |
| 2:0 | 53696 | 53776 | 53785 | Heim Nr. 11 | Vollspann |

## Regeln und Modellgrenzen

- **ME-26.** Für das Kollisionsrisiko im Zweikampf berechnet die Simulation bei gleichbleibenden Geschwindigkeiten den frühesten Kontakt zweier Körper innerhalb der nächsten vier Schritte. Die beiden Radien zu je 300 mm entsprechen dem bisherigen Abstand für die Körpertrennung. Läufe, die sich seitlich verfehlen, verursachen keinen Kollisionszuschlag. Ein gleicher zusätzlicher Querimpuls beider Spieler verändert die relative Bewegung nicht.
- **ME-26, ME-50 und ME-52.** Die Simulation unterscheidet Nahkontakt bis einschliesslich 760 mm und den Einsatz des ausgestreckten Beins bis zur Zweikampfreichweite. Bei Nahkontakt zählt weiterhin der Standort des Täters. Beim ausgestreckten Bein liegt der angenommene Kontakt 300 mm vom Mittelpunkt des Gegners in Richtung des Verteidigers. Das ist eine Näherung. Beim Wechsel zwischen den beiden Kontaktarten kann der Ort sprunghaft wechseln. Bei Halten zählt der festgehaltene Spieler, bei Handspiel der Ball. Die Linie gehört zum Strafraum. Spielfortsetzung, Notbremse und Rückpfiff verwenden denselben Kontaktort.
- **ME-52.** Für den Vorteil gelten unverändert 50 Schritte und mehr als fünf Meter Raumgewinn. Beim Dribbling zählt die Ballposition. Bei einem Zuspiel zählt die regelkonforme Annahme. Ein Abpraller allein genügt nicht. Wird der erste Pass im Zeitfenster abgefangen, geht er für den Gegner ins Aus oder kommt er zu einem aktiv im Abseits stehenden Mitspieler, kann die Mannschaft den ursprünglichen Freistoss erhalten. Der Schuss beendet den Vorteil unmittelbar. Bei einem zweiten Foul der verteidigenden Mannschaft bleibt ein günstigerer Freistoss in Angriffsrichtung erhalten. Ein Strafstoss hat Vorrang. Die Karte für das zweite Foul bleibt wirksam.

## Ligavergleich

Die erste Schweizer Liga umfasst zwölf Vereine. Pro Reihe werden drei vollständige Saisons mit 396 Partien gespielt. Der Vergleich verwendet bei jeder Paarung dieselben Eingaben für 4AS (`64680c7`) und 4AT (`baa807b`). Beide Versionen verwenden denselben Datensatz. Die Gegenprobe beginnt bei 1042 und wird separat ausgewertet. Sie ersetzt keine Partie der Hauptreihe.

| Messgrösse | 4AS ab 42 | 4AT ab 42 | 4AS ab 1042 | 4AT ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 171 / 87 / 138 | 171 / 83 / 142 | 159 / 100 / 137 | 174 / 86 / 136 |
| Tore | 1064 | 1042 | 1116 | 1007 |
| Tore je Spiel | 2,687 | 2,631 | 2,818 | 2,543 |
| Torlose Spiele | 28 | 25 | 29 | 22 |
| Schüsse je Mannschaft | 12,042 | 11,668 | 11,890 | 11,956 |
| Schüsse aufs Tor | 33,75 % | 33,31 % | 34,13 % | 33,49 % |
| Passquote | 79,49 % | 79,55 % | 79,42 % | 79,46 % |
| Fouls je Mannschaft | 9,923 | 10,152 | 9,923 | 10,105 |
| Ecken je Mannschaft | 4,451 | 4,231 | 4,434 | 4,442 |
| Tore nach Standards | 227 | 250 | 271 | 214 |
| Anteil nach Standards | 21,33 % | 23,99 % | 24,28 % | 21,25 % |
| Kopfballanteil | 15,13 % | 16,89 % | 17,38 % | 16,98 % |
| Verwandelte / geschossene Strafstösse | 74 / 93 | 82 / 102 | 89 / 111 | 75 / 107 |
| Team-Saisons über 15 % von je 36 | 7 | 7 | 7 | 9 |
| Gruppen über 15 % / Tore daraus | 9 / 34 | 8 / 31 | 10 / 31 | 9 / 33 |
| Höchster Anteil | 4 von 19 (21,05 %) | 6 von 26 (23,08 %) | 2 von 11 (18,18 %) | 5 von 24 (20,83 %) |

Ab Startwert 42 ändern sich gegenüber 4AS 396 von 396 Spielverläufen und 354 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AS 396 von 396 Spielverläufen und 362 Endresultate.

In allen 792 Partien von 4AT stimmen Voll- und Schnelllauf bei Ergebnis und Verlauf überein. Gegenüber 4AS ändern sich 716 Endresultate. Eine einzelne frühe Entscheidung kann die gesamte weitere Partie verändern. Die Summen allein erklären deshalb keine einzelne Regelwirkung.

### Vergleichbare Zweikämpfe

Die [Foulauswertung](Fouls.md) findet 1 560 Zweikämpfe mit lokal übereinstimmendem Spielzustand. Bei einem dieser Kontakte führt der neue Ort zu einem Strafstoss, bei zwei weiteren zu einem direkten Freistoss ausserhalb des Strafraums. In 21 Fällen fing der Gegner in 4AS den ersten Pass mehr als fünf Meter vor dem Foulort ab. Bei gleichem Passzeitpunkt und gleicher Passart pfeift 4AT in allen 21 Fällen genau in diesem Moment zurück.

In der Hauptreihe steigt die Zahl der Rückpfiffe von 369 auf 557 bei 2 141 gewährten Vorteilen in 4AT. In der Gegenprobe steigt sie von 396 auf 535 bei 2 225 Vorteilen in 4AT. Siebenmal bleibt in der Hauptreihe bei einem weiteren Foul der frühere Freistossort erhalten. In den beiden Reihen von 4AS verzeichnete das Labor 98 bzw. 101 direkte gegnerische Ballgewinne nach dem ersten Pass im laufenden Vorteil mehr als fünf Meter vor dem Foulort. In 4AT bleiben davon je null Einträge. Beim Rückpfiff wird der Ballgewinn nicht mehr als gültige Aktion gezählt.

### Standards und Chancen

Die [Aufteilung nach Schussart und Torwartaktion](Standards.md) zeigt 82 Treffer bei 102 Strafstössen in der Hauptreihe (80,39 %) und 75 bei 107 in der Gegenprobe (70,09 %). Das Ziel liegt bei 74 bis 80 %. In jeder Reihe gehen sechs Schüsse am Tor vorbei oder an den Rahmen. Die Torhüter halten 14 bzw. 26. Alle 63 Vollspannschüsse kommen aufs Tor, doch nur 20 von 29 bzw. 17 von 34 führen zum Treffer. Bei den Schüssen mit der Innenseite sind es 51 von 61 bzw. 43 von 55. Die kleinen Gruppen erlauben noch keine allgemeine Aussage über die beste Schussart.

Bei den Ecken kommt es binnen zehn Sekunden in 17,88 % bzw. 17,84 % der Ausführungen zum eigenen Abschluss. Aus 3 317 bzw. 3 486 ausgeführten Ecken entstehen 123 bzw. 103 Tore. Die Gegenprobe verfehlt mit 2,543 Toren je Spiel und 5,56 % torlosen Spielen zwei weitere Zielbereiche.

### Wiederkehrende Tormuster

![Häufigstes Tormuster in jeder der sechs Saisons](Tormuster.svg)

In 4AT überschreiten 16 der 72 Mannschaftssaisons die Grenze von 15 %, in 4AS waren es 14. Neun zuvor auffällige Mannschaftssaisons halten die Grenze nun ein, elf überschreiten sie neu und fünf bleiben darüber. Das Labor bewertet jede Mannschaft und jede Saison einzeln. Zusätzliche Saisons gleichen eine Überschreitung nicht aus.

Die [31 Treffer der Hauptreihe](Tore-4AT.md) und die [33 Treffer der Gegenprobe](Tore-Gegenprobe.md) in diesen Gruppen lassen sich im Editor nachspielen. In der Hauptreihe fällt insbesondere Team 5 mit sechs ähnlichen Treffern bei 26 Saisontoren auf. In der Gegenprobe erzielt Team 12 fünf seiner 24 Tore per Strafstoss mit der Innenseite. Die [rechnerische Gegenüberstellung](Torgruppen.md) trennt die Wahl der Schussart vom vorausgehenden Spielaufbau. Die Vergleichsrechnungen verändern weder Tore noch Kriterien.

## Nachweise und Grenzen

- **Tests vor der Änderung.** Auf 4AS scheiterten 22 von 26 neuen Fällen zu Zweikämpfen und 18 von 30 zum Vorteil. 4AT besteht alle 56. Der Kopfballtest prüft den Entscheid im selben Schritt durch direkten Aufruf der Annahme. Er deckt keine vollständige Flugbahn ab.
- **Build.** Unter Linux bestehen im Prüfbau, im Git-Prüflauf und aus dem entpackten Projekt je 2 014 .NET-Tests mit identischen Namen und Häufigkeiten. Der Build meldet jeweils null Fehler und null Warnungen. Die statische Projektprüfung umfasst 233 Dateien. Der Mac-Nachweis mit 1 958 .NET-Tests und zehn Unity-Tests sowie die gespielte Laborpartie gelten für 4AS. Unity auf dem Mac ist für 4AT noch offen.
- **ME-80 und ME-83.** Zusätzlich zur Liga wurden 500 Stärkepartien, 100 Pressingpaare, 51 Attribute und neun Anweisungen geprüft. Die höchste Siegquote unter 27 Taktiken mit je 100 Partien beträgt 47 %. Diese Versuche zählen nicht zu den mindestens 10 000 Ligapartien.
- **ME-81.** Jeweils 30 von 30 Szenen bestehen bei den Startwerten 42, 1042 und 2242. Bei 2242 umfasst die Reihe mit 500 Versuchen pro Szene die ersten 100 Versuche.
- **ME-82.** Die technische Wiedergabe der 200 ausgewählten Szenen umfasst 157 verschiedene Partien mit 395 Toren ohne abweichende Verläufe. Die persönliche Sichtung ist offen. Das separate Prüfarchiv enthält `Match-Labor-4AT.html` mit beiden Messreihen und den drei aufgezeichneten Szenen. Für die interaktive Prüfung im Editor stehen oben die Einstiege.
- **Nächster Schritt 4AU.** Bei Strafstössen die Wahl der Schussart, die Zielposition und den ersten Schritt des Torwarts untersuchen. Bei Ecken die Entstehung und die anschliessende Kopfballchance getrennt prüfen. Für die wiederkehrenden Tore aus dem Spiel die Laufwege und die verfügbaren Abschlussoptionen vergleichen. Die Simulation darf dafür weder Ergebnisse vorgeben noch Treffer nachträglich verändern.

### Auszug aus den Originalprotokollen

```text
Partie 42 · 110800 Schritte · 32395 Ereignisse · 2:0 · 31DEE52F971F14A5B5EFE4F83E9A565A92A95F8914359B8519B7EDBA065BF544
Test Run Successful.
Total tests: 2014
     Passed: 2014
 Total time: 1.4855 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AS und 4AT.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 7, 'erfüllt': 65, 'offen': 1}
4AT · 200 technische Wiedergaben, 157 verschiedene Partien, 395 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 431 500
Entwicklungsmessung · gesperrt · 604 s
```
