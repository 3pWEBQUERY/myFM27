# Paket 4 · Dritte Abnahme der Match-Engine

**16. Dezember 2026 · keine Freigabe.** Der Zwischenstand 4C erfüllt 70 von 73 Prüfzeilen. Die Taktiksuche blieb beim letzten Spiel hängen. Drei zuvor verfehlte Quoten liegen wieder im Zielbereich. Ein Angriffsmuster erreicht in einer Saison 40 % der Tore eines Teams. Zulässig sind höchstens 15 %. Die persönliche Sichtprüfung steht aus. ME-07 sperrt die nachfolgenden Pakete, ME-83 die Übernahme des Kandidaten.

Die [Korrektur 4D](Korrektur.md) hat einen eigenen Messbericht. Die folgenden Ergebnisse gelten für den früheren Stand 4C.

## Vergleich mit der zweiten Runde

Die [Basis](Basis.md) ist der [vorherige Prüfkandidat](../Runde-2/README.md) aus `dfd1a24`. Der [neue Kandidat](Kandidat.md) stammt aus `7a977c6`. Beide Builds verwenden dieselben Daten, zwölf fiktive Mannschaften der ersten Schweizer Liga und die Startwerte 42 bis 10 073. Jede der 76 Serien umfasst 132 Partien mit Hin- und Rückrunde. Das [Messprotokoll](../../MESSPROTOKOLL-E1.md) und die Grenzwerte blieben unverändert.

| Prüfung | Soll | Basis | Kandidat |
| --- | ---: | ---: | ---: |
| Heimsiege | 42–46 % | 41,427 % | 42,255 % |
| Tore nach der Pause | 53–57 % | 52,490 % | 53,328 % |
| Schüsse aus dem Strafraum | 55–65 % | 54,985 % | 55,766 % |
| Höchster Anteil eines Angriffsmusters je Team und Saison | höchstens 15 % | 42,857 % | 40,000 % |
| Team-Saisons über der Grenze | 0 von 912 | 378 | 307 |

Die Tabelle rundet auf drei Stellen. Für die Entscheidung gelten die ungerundeten Werte. Der Kandidat lieferte je Modus 4 239 Heimsiege, 2 569 Unentschieden und 3 224 Auswärtssiege. Bei 28 336 Toren fielen im Mittel 2,825 pro Spiel. 6,290 % der Partien endeten 0:0.

In **allen 10 032 Paarungen** stimmen die Ergebnisse und Verlaufsprüfsummen zwischen Vollsimulation und schnellem Labormodus überein. Beide Modi berechnen den Ballflug und alle Einzelereignisse. Der [Build-Vergleich](Vergleich.md) meldet 10 032 Unterschiede zwischen den Vollsimulationen der alten und der geänderten Engine. Das sind zwei getrennte Vergleiche.

## Vier Eckballtore aus zehn Saisontoren

Team 2 erzielte in Serie 30 vier Tore nach einer Ecke aus demselben äusseren Breitendrittel. In allen vier Fällen folgte nach höchstens einem Pass ein platzierter Abschluss. Bis zum Tor vergingen jeweils weniger als sieben Sekunden ab Ausführung. Bei zehn Saisontoren ist eine Wiederholung bereits zu viel. Ein Treffer ergibt 10 %, zwei ergeben 20 %. Die vier Treffer kamen von drei Schützen. Die Auswertung fasst sie nach dem Spielzug zusammen.

Die folgenden Angaben gelten ausschliesslich für 4C (7a977c6). Nach der Korrektur in 4D entstehen andere Spielzüge. Der Zielschritt liegt jeweils drei Sekunden vor der Ausführung. «Eckball» bezeichnet den Moment des Zuspiels. Der Abstand misst die Tiefe des Abschlussorts zur Torlinie. Für jede Partie wurden die komplette Verlaufsprüfsumme, der Spielzug und der vollständige Torlinienübertritt überprüft.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Eckball | Abschluss | Tor | Schütze (ID) | Abstand zur Torlinie |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 3922 | 2 | 5 | 8885 | 8945 | 8996 | 8999 | 78 | 3.62 m |
| 3942 | 12 | 2 | 61374 | 61434 | 61493 | 61496 | 77 | 3.71 m |
| 3970 | 10 | 2 | 94891 | 94951 | 95002 | 95006 | 76 | 4.01 m |
| 3998 | 9 | 2 | 60455 | 60515 | 60578 | 60581 | 77 | 3.01 m |

## Was sich ausserhalb der vier Beispiele zeigt

Von den 912 Team-Saisons bestehen 605 die Musterprüfung. Die übrigen 307 überschreiten die Grenze. In 65 davon spielt mindestens ein Eckballmuster eine Rolle, in 246 mindestens ein schneller Angriff aus der Mitte ohne Standard. Diese Gruppen überlappen sich. 221 Team-Saisons verfehlen die Grenze ausschliesslich wegen solcher zentralen Angriffe, 42 ausschliesslich wegen Ecken. Kein Team blieb bei weniger als sieben Toren.

In vier Team-Saisons reichen selbst vier verschiedene Schussarten bei unverändertem Aufbau und gleicher Torzahl rechnerisch nicht aus. Ein Beispiel ist Team 2 in Serie 9. Von insgesamt 13 Toren fielen sechs aus der Mitte mit maximal einem Pass und unter sieben Sekunden. Bei 13 Toren bleibt höchstens ein Treffer pro Muster unter 15 %. Vier Schussarten reichen damit nur für vier dieser sechs Tore. Die Prüfung verwendet jede Saison separat. Weder werden Treffer umgebucht noch Muster nachträglich aufgeteilt.

### Ballgewinne in den ersten drei Serien

Je Build wurden die ersten 396 Partien zur Untersuchung der schnellen zentralen Angriffe nochmals mit sämtlichen Ereignissen berechnet. Alle Verläufe stimmten mit den Messdateien des jeweiligen Builds überein. Bei den Toren mit zugeordnetem Schuss sank die Anzahl solcher Treffer von 275 auf 257. In 169 bzw. 154 Fällen hatte die gegnerische Mannschaft weniger als eine Sekunde vorher selbst den Ball zurückgewonnen. Diese Beschreibung der Ereignisfolge belegt keine Ursache.

| Abschluss | Basis | 4C |
| --- | ---: | ---: |
| Innenseite | 136 | 94 |
| Vollspann | 68 | 75 |
| Kopfball | 53 | 62 |
| Schlenzer | 18 | 26 |
| Ohne zugeordneten Torschuss, separat gezählt | 13 | 14 |

## Abbruch bei Startwert 141

Nach den 10 032 Ligapaarungen, 30 Szenen mit je 100 Versuchen und 500 zusätzlichen Stärkespielen endeten 26 der 27 Taktikvarianten regulär. In der letzten Variante lief die hundertste Partie mit Heim-ID 3 und Gast-ID 11 auf neutralem Platz ohne Traineränderungen. Der Gast spielte 4-2-3-1 mit Mentalität und Pressing je 75. Nach Schritt 73 846 erreichte der Schütze den Anstosspunkt nicht mehr. Bei Schritt 145 000 stand er weiterhin bei 43,596 m statt 52,5 m. Die Prüfung wurde gestoppt. Die erneute Ausführung dieser Variante mit begrenzter Schrittzahl bestätigte den Fehler in genau einer von 100 Partien.

Der Nachtlauf brach nach 1 773 Sekunden ab. Die Auswertung der 51 Attribute, neun Anweisungen und 100 Pressingpaare wurde separat mit denselben eingefrorenen Assemblies und einer Kopie der unveränderten Rohdaten ausgeführt. Die Dateiprüfsummen stimmen überein. Alle drei Pressingwerte stiegen. Die Taktiksuche bleibt in diesem Bericht offen. Eine unabhängige Nachrechnung bestätigte die Statistiken aus den beiden Rohdatensätzen.

## Sichtprüfung und Gerät

Beide Builds verwenden dieselben 200 zufälligen Zielschritte aus 196 Partien. Die technische Wiedergabe in 4C stimmte in allen 200 Fällen bei Spielstand, Ballposition, Höhe, Ballbesitz und Abseitslinien mit den Einzelschritten überein. Die 526 Tore dieser 196 Partien wurden auf vollständigen Torlinienübertritt geprüft. Die 534 Tore im Wiedergabeprotokoll schliessen mehrfach gezogene Partien ein. Die vier gezielt nachgespielten Eckbälle zählen separat.

**0 von 200 Szenen je Build menschlich bewertet.** Die persönliche Prüfung im 2D-Debugger, der Gerätevergleich auf Apple Silicon und der zeitgesteuerte Nachtlauf auf dem Mac sind zurückgestellt. Pro Build dürfen höchstens vier zufällige Szenen unplausibel sein.

## Originalausgaben der Messung unter Linux

.NET SDK 8.0.428, Release, vier parallele Aufgaben. Die Ligaspiele benötigten zusammen 1 427 322 ms. Der letzte Berichtsstand stammt aus dem getrennten Nachtrag.

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111800 Schritte · 31644 Ereignisse · 4:0 · 4BD4BD4D52636ECE87E168059D9C0FCCB9A2C5E491AA3069A998B23D9D75F473
Test Run Successful.
Total tests: 674
     Passed: 674
 Total time: 25.7326 Seconds
Taktik 2/75/50 · 36/100 Siege
Unerwarteter Labor-Exitcode 143 bei experiments.
Nacht · abgebrochen · siehe ablauf.log · 1773 s
Bericht/report.md · 10032 Partien je Modus · 67/73 Kriterien erfüllt · gesperrt.
Bericht/report.md · 10032 Partien je Modus · 70/73 Kriterien erfüllt · gesperrt.
Build/Paket-4C/Vergleich/comparison.md · 10032/10032 Vollverläufe abweichend · gesperrt.
```
