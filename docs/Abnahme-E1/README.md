# Paket 4 · Erste Prüfung der Match-Engine

**Archiv.** Die vollständigen Messungen für [4BT](Runde-59/README.md), [4BS](Runde-58/README.md) und [4BP](Runde-55/README.md) zeigen, weshalb die Freigabe noch aussteht. Die unten genannten Startwerte und Zielschritte gelten für die hier genannten Builds.

**Ergebnis vom 16. Dezember 2026 · keine Freigabe.** Die [Basis](Basis.md) erfüllt 52 von 73 Prüfzeilen. Der [Kandidat](Kandidat.md) erfüllt 66 von 73. Der Kandidat verfehlt sechs Ziele. Die Sichtprüfung bleibt offen. Jede Zeile muss bestehen. Der [Vergleich](Vergleich.md) weist beide Builds einzeln aus. ME-07 sperrt Paket 5, ME-83 sperrt die Übernahme.

## Was sich geändert hat

Pro Build wurden 10 032 Partien der ersten Schweizer Liga zweimal vollständig berechnet. Die 76 Saisonserien der zwölf Teams mit Hin- und Rückrunde verwenden dieselben Paarungen und Startwerte von 42 bis 10 073. Der Schnelllauf bündelt die Rechenschritte. Es gab **je Build null abweichende Ergebnisse oder Verläufe zwischen den Modi**. Vergleicht man hingegen die bisherige mit der geänderten Engine, weichen erwartungsgemäss alle 10 032 Verläufe voneinander ab.

Die Basis erzielte pro Modus 63 772 Tore, der Kandidat 27 127. Das Mittel sank von 6,357 auf 2,704 Tore pro Spiel. Der Anteil torloser Partien stieg von 0,169 % auf 7,107 %. Der Kandidat erreicht die acht Einzelwerte von Kapitel 11.9 für Torlosigkeit, zweite Halbzeit, Strafraumschüsse, erwartete Tore, Standards, Strafstösse, Kopfball und Laufleistung. Beide Builds bestehen alle 30 festgelegten Szenen mit je 100 Versuchen.

## Verfehlte Ziele des Kandidaten

| Prüfung | Soll | Basis | Kandidat |
| --- | ---: | ---: | ---: |
| Heimsiege (%) | 42–46 | 41,647 | 35,606 |
| Unentschieden (%) | 23–27 | 24,213 | 34,071 |
| Passquote (%) | 78–86 | 56,556 | 76,117 |
| Ecken je Team | 4,5–5,5 | 3,137 | 4,075 |
| Häufigstes Muster je Team und Saison (%) | bis 15 | 43 | 42,857 |
| Stärkeunterschied >35 · Siegquote (%) | ab 90 | 91,337 | 86,634 |

Die Anzeige rundet auf drei Nachkommastellen. Die Prüfung verwendet die ungerundeten Zahlen. Der Kandidat verzeichnet 3 572 Heimsiege, 3 418 Remis und 3 042 Auswärtssiege. Von den Remis endeten 713 mit 0:0, 1 636 mit 1:1 und 854 mit 2:2. Bei über 35 Stärkepunkten Abstand gewann die stärkere Mannschaft 350 von 404 Partien. Die Siegquote steigt über alle fünf Klassen. Die höchste Klasse bleibt unter 90 %.

Im Vergleich zur Basis liegen die Auswärtssiege wieder im Zielbereich. Die Remis und die höchste Stärkeklasse lagen zuvor im Zielbereich und sind nun ausserhalb. Die Abnahme verlangt Korrekturen am Spielverhalten. Tore, Remis und Heimsiege dürfen gemäss ME-01 nicht vorgegeben werden.

## Angriffsmuster reproduzieren

In der Basis überschritten 907 von 912 Team-Saisons die 15-%-Grenze, im Kandidaten 628. Keine Mannschaft erzielte weniger als sieben Saisontore. Das häufigste problematische Muster ist ein Angriff aus dem mittleren Breitenstreifen mit höchstens einem Pass, weniger als sieben Sekunden Dauer und einem platzierten Schuss ohne zugeordneten Standard. Dieses Muster überstieg die Grenze in der Basis 902-mal, im Kandidaten 519-mal. Im Kandidaten überschritten auch 109 Team-Saisons mit platzierten Strafstössen die Grenze. Mehrere Überschreitungen pro Team und Saison sind möglich.

Das Maximum des Kandidaten liegt bei Team 2 in der zwölften Serie. **9 von 21 Toren** gehören zum selben Muster. Für jedes dieser Tore wurde die Partie erneut berechnet und der Verlauf mit der Rohmessung abgeglichen. Im Match-Labor «Ganze Partie» wählen, Startwert, Heim- und Gast-ID sowie Zielschritt eintragen und neu starten. Die Wiedergabe hält acht Spielsekunden vor dem Tor. Diese neun Fälle bilden eine gezielte Fehleranalyse und zählen separat von den 200 zufällig gezogenen Sichtproben.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Torschuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1500 | 2 | 12 | 97091 | 97245 | 97251 |
| 1561 | 11 | 2 | 89250 | 89406 | 89410 |
| 1561 | 11 | 2 | 96462 | 96611 | 96622 |
| 1566 | 12 | 2 | 45790 | 45946 | 45950 |
| 1587 | 2 | 8 | 94087 | 94243 | 94247 |
| 1594 | 10 | 2 | 83963 | 84116 | 84123 |
| 1607 | 2 | 3 | 57332 | 57491 | 57492 |
| 1612 | 5 | 2 | 55284 | 55437 | 55444 |
| 1617 | 2 | 7 | 33751 | 33909 | 33911 |

## Zusatzprüfungen

Je Build kamen 500 Stärkespiele, 51 Attribut- und neun Anweisungsreihen mit je 100 Messpaaren sowie 27 Taktiken mit je 100 Partien hinzu. Die höchste Siegquote einer Taktik im Kandidaten lag bei 49 %. Die vollständigen Wirkungsmessungen stehen in den Einzelberichten.

Für die zusätzliche Pressingprüfung wurden je Build 100 Partienpaare bei Pressing 25 und 75 gemessen. Bei der Basis wurde diese Reihe nach dem ursprünglichen Laborlauf mit derselben Simulationsdatei ergänzt. Die neuen Berichte prüfen bei beiden Builds dieselben drei Veränderungen. Jeder Mittelwert muss strikt steigen.

| Kennzahl | Kandidat bei Pressing 25 → 75 | Ergebnis |
| --- | --- | --- |
| Ballgewinnhöhe | 46,025215 → 49,284739 m | erfüllt |
| Gegner im Abseits | 1,360000 → 2,350000 je Partie | erfüllt |
| Raum hinter der Abwehr | 28,307613 → 31,157236 m | erfüllt |

## Offene Nachweise

Je Build sind alle 200 zufälligen Sichtproben offen. Die 200 Punkte stammen aus 196 verschiedenen Partien. Der Wiedergabecode erreichte unter .NET jeden Zielschritt. Spielstand, Ballposition und -höhe, Besitzer und Abseitslinien stimmten mit einem getrennten Einzelschrittlauf überein. Alle Verläufe passten zu den Rohdaten. In diesen 196 Partien pro Build wurden für die Basis 1 264 Tore und für den Kandidaten 522 Tore mit vollständig überquerter Torlinie protokolliert. Ob die Bewegungen plausibel sind, muss ein Mensch im 2D-Debugger beurteilen. Erlaubt sind höchstens vier unplausible Stellen je Build.

Der aktuelle Gerätevergleich in Unity auf Apple Silicon und der automatische Nachtlauf auf dem Mac stehen aus. Die frühere Bestätigung des Projektinhabers gilt ausschliesslich für Paket 3.

## Messdateien

Gemessen unter Linux x86_64 mit .NET SDK 8.0.428 im Release-Modus, vier parallelen Aufgaben und dem [vorab festgelegten Prüfverfahren](../MESSPROTOKOLL-E1.md). Der Ausgangsstand liegt in Git bei `23382ac`, die geprüften Quellen des Kandidaten bei `20bc577`. Die SHA-256-Werte in den Einzelberichten bezeichnen die tatsächlich ausgeführten Dateien. Ein erneutes Kompilieren kann durch die im Build vermerkte Git-Revision einen anderen Dateihash erzeugen. Die Datenprüfsumme war für beide Builds gleich.

Das separate Archiv `Football-Legacy-E1-Paket-4-Pruefberichte.zip` enthält Rohdaten, Laborberichte, technische Wiedergaben, unbewertete Stichproben, .NET-Protokolle und Prüfsummen. Die Messwerte wurden zusätzlich unabhängig aus den JSON-Dateien nachgerechnet. Die beiden Messläufe teilten sich zeitweise dieselben Prozessoren. Laufzeiten sind keine Leistungsnachweise für QS-05.
