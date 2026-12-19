# Paket 4 · Zweite Abnahme der Match-Engine

**16. Dezember 2026 · gesperrt.** 68 von 73 Prüfzeilen sind erfüllt, vier verfehlt und eine offen. In der [ersten Runde](../README.md) erfüllte der Kandidat 66 von 73 Prüfzeilen. ME-07 sperrt Paket 5, ME-83 die Übernahme. Der letzte freigegebene Stand bleibt Paket 2.

## Ergebnis der 76 Saisonserien

Die 12 Mannschaften der ersten fiktiven Schweizer Liga spielen je 22 Partien pro Serie. Die 10 032 Paarungen je Modus verwenden dieselben Eingaben und Startwerte von 42 bis 10 073 wie in der ersten Runde. Die [Basis](Basis.md) ist der damalige Kandidat aus `20bc577`. Der [neue Kandidat](Kandidat.md) stammt aus `dfd1a24`. Der [Vergleich](Vergleich.md) stellt beide Stände einzeln gegenüber.

Der neue Kandidat erzielte in der Vollsimulation und im schnellen Labormodus je 28 129 Tore. Bei keiner der 10 032 Paarungen unterschieden sich Ergebnis oder Verlauf zwischen den Modi. Die 4 156 Heimsiege, 2 587 Remis und 3 289 Auswärtssiege ergeben 41,427 %, 25,787 % und 32,785 %. Pro Partie fielen 2,804 Tore. Der Anteil der Partien ohne Tor liegt bei 6,539 %.

### Verfehlte statistische Ziele

| Kennzahl | Soll | Basis | Kandidat | Zählung des Kandidaten |
| --- | ---: | ---: | ---: | --- |
| Heimsiege | 42–46 % | 35,606 % | 41,427 % | 4 156 von 10 032 |
| Tore nach der Pause | 53–57 % | 53,268 % | 52,490 % | 14 765 von 28 129 |
| Schüsse aus dem Strafraum | 55–65 % | 55,196 % | 54,985 % | 138 333 von 251 584 |
| Höchster Anteil eines Angriffsmusters je Mannschaft und Saison | bis 15 % | 42,857 % | 42,857 % | 6 von 14 bei Team 3 in Serie 37 |

Die Abnahme vergleicht die ungerundeten Werte mit den vorab vereinbarten Grenzen. Auch der Abstand von rund 0,015 Prozentpunkten bei den Strafraumschüssen zählt als verfehlt. Die beiden Anteile für zweite Halbzeit und Strafraumschüsse lagen in der ersten Runde innerhalb des Korridors.

### Wieder im Zielbereich

| Kennzahl | Soll | Basis | Kandidat |
| --- | ---: | ---: | ---: |
| Unentschieden | 23–27 % | 34,071 % | 25,787 % |
| Passquote | 78–86 % | 76,117 % | 78,680 % |
| Ecken je Team | 4,5–5,5 | 4,075 | 4,522 |
| Siegquote bei mehr als 35 Stärkepunkten Abstand | mindestens 90 % | 86,634 % | 93,812 % |

Die Siegquote steigt über alle fünf Stärkeklassen von 30,167 über 44,160, 60,656 und 73,519 auf 93,812 %. In der höchsten Gruppe gewann das stärkere Team 379 von 404 Spielen. Die 500 gesonderten Stärkespiele zählen nur für die Stärkekurve. Alle 30 festgelegten Szenen bestehen bei jeweils 100 Versuchen.

## Angriffsmuster prüfen

378 der 912 Team-Saisons verletzen mindestens einmal die Grenze. Die übrigen 534 bestehen diese Prüfung. Keine der 912 Mannschaften blieb ohne Tor oder bei weniger als sieben Toren. In der vorigen Runde lagen 628 Team-Saisons über der Grenze. Der Vergleich enthält auch eine Korrektur der Messung. Der ursprüngliche Code teilte die Breite in 23, 23 und 22 Meter. Der neue Stand verwendet die in [F3](../../MESSPROTOKOLL-E1.md) festgelegten drei gleich grossen Drittel von 68 Metern. Die alte Auswertung bleibt archiviert. Wie viel vom Unterschied auf die korrigierte Zoneneinteilung entfällt, wurde nicht separat gemessen.

- In 247 Team-Saisons überschritten schnelle zentrale Angriffe ohne Standard mit höchstens einem Pass und platziertem Abschluss die Grenze. In 212 Fällen war dies die einzige Überschreitung.
- In 286 Fällen betrafen alle Überschreitungen schnelle zentrale Angriffe ohne Standard mit höchstens einem Pass. In 54 Fällen waren ausschliesslich Standards betroffen. Ein verändertes Verhalten nach Ballgewinnen allein würde die zweite Gruppe nicht beheben.
- In fünf Team-Saisons fielen aus schnellen zentralen Ballgewinnen so viele Tore, dass selbst eine gleichmässige Aufteilung derselben Treffer auf alle vier Schussarten die Grenze verfehlen würde. Bei Team 3 in Serie 37 sind höchstens zwei Treffer je Muster zulässig. Die neun schnellen zentralen Treffer verteilen sich auf sechs mit der Innenseite, zwei Schlenzer und einen Vollspannschuss.
- Bei Team 2 in Serie 47 waren vier von 13 Treffern direkte Strafstösse. Zwei gleichartige Treffer wären bereits 15,38 %. Die drei vorgesehenen Schussarten mit dem Fuss reichen bei dieser konkreten Verteilung für höchstens drei verschiedene direkte Strafstösse. Die vierte Ausführung wiederholt zwangsläufig ein Muster. Dieser Befund gilt für diese Serie. Er beweist keine allgemeine Unmöglichkeit für eine geänderte Simulation.

Für den nächsten Schritt sind deshalb die Entstehung der Chancen, das Verhalten nach Ballverlusten und die Ursachen der Strafstösse zu untersuchen. Die Engine darf weder den Anteil schon gefallener Tore noch künftige Saisonwerte zur Lenkung des Spielausgangs verwenden. Das Labor misst die Verteilung erst nach dem Spiel.

### Sechs Tore im Debugger nachspielen

Für diese Beispiele den neuen Kandidaten im Unity-Editor öffnen und «Football Legacy → ME-82 → Ganze Partie» wählen. Die Zeilen enthalten Startwert, Heim-ID, Gast-ID und Zielschritt. «Neu starten» hält fünf Sekunden vor dem Ballgewinn an. Ab dort abspielen oder in Einzelschritten prüfen. Für alle sechs Tore stimmen der neu gerechnete Verlauf und die vollständige Musterliste mit den Rohmessungen überein. Bei jedem Tor war der Ball vollständig über der Linie.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Abschluss | Tor |
| ---: | ---: | ---: | ---: | --- | ---: | ---: |
| 4806 | 12 | 3 | 93215 | Ballgewinn bei 93315 | 93406 | 93416 |
| 4813 | 3 | 5 | 60138 | Ballgewinn bei 60238 | 60251 | 60259 |
| 4827 | 3 | 9 | 7393 | Ballgewinn bei 7493 | 7549 | 7559 |
| 4841 | 3 | 2 | 98996 | Ballgewinn bei 99096 | 99141 | 99154 |
| 4867 | 3 | 1 | 87689 | Ballgewinn bei 87789 | 87850 | 87859 |
| 4918 | 3 | 6 | 83691 | Ballgewinn bei 83791 | 83802 | 83808 |

### Vier direkte Strafstösse in Serie 47

Bei diesen Beispielen liegt der Zielschritt fünf Sekunden vor dem Foul. Die vier separat nachgerechneten Partien stimmen mit den gemessenen Verlaufshashes überein. Auf das gegnerische Foul folgten jeweils ein Strafstoss und der volle Torlinienübertritt. Die Einträge weisen die Position der Szene im Spiel nach. Ob eine Situation glaubwürdig aussieht, beurteilt ein Mensch.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Foul | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | --- | ---: |
| 6148 | 2 | 10 | 97688 | 97788 | Innenseite bei 98229 | 98238 |
| 6171 | 7 | 2 | 24892 | 24992 | Vollspann bei 25433 | 25442 |
| 6200 | 6 | 2 | 96141 | 96241 | Innenseite bei 96682 | 96691 |
| 6227 | 2 | 3 | 42054 | 42154 | Innenseite bei 42595 | 42605 |

## Zusatzprüfungen

Alle 51 Attributwirkungen und neun Anweisungen wurden mit jeweils 100 Messpaaren bestätigt. Die höchste Siegquote unter 27 Taktiken mit je 100 Partien lag bei 56 % für Formation 2, Mentalität 75 und Pressing 75. Die Grenze liegt bei 60 %. Der gesonderte Pressingvergleich über 100 Paare ergab bei der Umstellung von 25 auf 75 die erwarteten Anstiege.

| Prüfung | Pressing 25 | Pressing 75 |
| --- | ---: | ---: |
| Höhe der Ballgewinne | 45,533 m | 49,445 m |
| Gegnerisches Abseits je Partie | 1,38 | 2,55 |
| Raum hinter der Abwehr | 28,266 m | 31,785 m |

## Offene Sichtprüfung und Gerätenachweis

**0 von 200 Szenen menschlich beurteilt.** Beide Builds verwenden dieselben 200 zufälligen Zielschritte in 196 verschiedenen Partien. Zulässig sind höchstens vier unplausible Beobachtungen je Build. Die gesonderten sechs Angriffe und vier Strafstösse oben sind gezielt ausgewählte Fehlerfälle. Sie zählen nicht als zufällige Beobachtungen.

Die technische Wiedergabe unter Linux erreichte alle 200 Zielschritte des neuen Kandidaten. Spielstand, Ballposition und -höhe, Ballbesitz und beide Abseitslinien stimmten mit der schrittweisen Berechnung überein. In den 196 verschiedenen Partien lagen alle 509 Tore vollständig hinter der Torlinie. Mehrfach gezogene Partien erklären die 516 Tore im Wiedergabeprotokoll. Die Prüfung des sichtbaren Verhaltens im Unity-Editor ist weiterhin offen.

Für den [Mac-Test](../../../README.md) bei geschlossenem Editor im Projektordner `bash scripts/build-mac.command --test` ausführen. Der frühere Screenshot des Debuggers und die frühere Unity-Referenz aus Paket 3 bestätigen nur frühere Versionen. Der neue Vergleich auf Apple Silicon und die zeitgesteuerte Ausführung auf dem Mac stehen noch aus.

## Nachweise

Der manuell ausgelöste [Nachtlauf](../../NACHTLAUF.md) unter Linux x86_64 verwendete .NET SDK 8.0.428, Release und vier parallele Aufgaben. Die 10 032 Spielpaare benötigten 1 395 308 ms. Zusammen mit Builds, Tests und weiteren Messungen dauerte der Lauf 1 668 Sekunden. Dies ist keine Leistungsmessung auf dem Referenzgerät. Die Simulation und das Labor stammen aus einer vor dem Lauf eingefrorenen Kopie. Die gespeicherten Prüfsummen der Eingaben und Ergebnisse stimmen. Die unabhängige Nachrechnung aus den JSON-Dateien bestätigt die Messwerte.

Auszug aus den tatsächlichen Protokollen

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110800 Schritte · 32211 Ereignisse · 2:0 · F0C7B52039784381DA7FCAD835CF1634989E29DA09839CECD51047120E3AF83F
Test Run Successful.
Total tests: 627
     Passed: 627
 Total time: 25.4491 Seconds
Bericht/report.md · 10032 Partien je Modus · 68/73 Kriterien erfüllt · gesperrt.
Nacht · gesperrt · siehe Bericht/report.md · 1668 s
Build/Paket-4B/Vergleich/comparison.md · 10032/10032 Vollverläufe abweichend · gesperrt.
```

Die letzte Zeile vergleicht die **beiden unterschiedlichen Builds** bei identischen Eingaben. Innerhalb jedes Builds beträgt die Zahl abweichender Verläufe zwischen Voll- und Schnelllauf null. Der reguläre Exitcode 2 bei der Auswertung signalisiert die fehlende Freigabe.

Das Archiv `Football-Legacy-E1-Paket-4B-Pruefberichte.zip` enthält die Rohdaten, Prüfsummen, Testausgaben, technischen Wiedergaben, unbewerteten Stichproben, Saisontabellen und ausführbaren Laborprogramme. Die [Anleitung für das Labor](../../../tools/MatchLab/README.md) beschreibt die Sichtprüfung. Für den Import müssen die Assemblies und Eingabedaten zum jeweiligen Lauf passen. Ein frischer Build kann eine andere Git-Revision und damit einen anderen Datei-Hash enthalten.
