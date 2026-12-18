# Der erste Unterschied im Spiel

## Referenzpartie mit Startwert 42

Mit Heim-ID 1, Gast-ID 2 und Zielschritt 1683 starten. Heim Nr. 10 schiesst in Schritt 1763. Bis einschliesslich Schritt 1770 stimmen die fortlaufenden Zustandsprüfsummen überein. Im nächsten Schritt erreicht der Gasttorwart in 4AS den Ball. Die Abwehr führt in Schritt 1775 zur Ecke. In 4AR geht der Schuss in Schritt 1773 ins Tor. Aus derselben Ausgangslage entstehen zwei verschiedene weitere Spielverläufe. Das 6:0 und das 0:0 sind deren Endstände.

## Erste 24 Ligapaarungen ab Startwert 42

Bei 13 Paarungen ist der gesamte Verlauf identisch. Die übrigen 11 unterscheiden sich zuerst bei einem Torwartkontakt. In 4AR folgt in 5 Fällen ein Tor, in 5 Fällen ein späterer Torwartkontakt und in 1 Fall ein Abstoss. In 4AS ist nach dem Kontakt in 9 Fällen das erste Folgeereignis eine Ecke.

Die Zeilen zeigen jeweils den ersten Unterschied. Das erste Folgeereignis liegt nach diesem Schritt und innerhalb von drei Sekunden. Laufereignisse bleiben in dieser Spalte unberücksichtigt. Ein Torwartkontakt kann auch einen Ball betreffen, der das Tor verfehlt hätte. H und G bezeichnen Heim und Gast, die Zahl ist die Rückennummer.

| Startwert | Heim | Gast | Zielschritt | Unterschied | Schütze | Torwart | Danach 4AR | Danach 4AS | Ende 4AR | Ende 4AS |
| ---: | ---: | ---: | ---: | ---: | --- | --- | --- | --- | --- | --- |
| 42 | 12 | 1 | 12232 | 12312 | G10 | H1 | Tor | Ecke | 0:1 | 3:4 |
| 44 | 3 | 10 | 100388 | 100468 | H21 | G1 | Tor | Ecke | 1:1 | 0:2 |
| 47 | 6 | 7 | 767 | 847 | H11 | G1 | Torwartkontakt | Pass | 3:2 | 0:1 |
| 49 | 1 | 3 | 3150 | 3230 | H11 | G1 | Torwartkontakt | Ecke | 6:0 | 3:2 |
| 52 | 9 | 6 | 110791 | 110871 | H9 | G1 | Torwartkontakt | Tor | 2:3 | 2:3 |
| 54 | 12 | 3 | 35228 | 35308 | H11 | G1 | Tor | Ecke | 3:0 | 0:0 |
| 58 | 7 | 10 | 34810 | 34890 | H8 | G1 | Tor | Ecke | 6:1 | 5:1 |
| 59 | 8 | 9 | 10946 | 11026 | G9 | H1 | Torwartkontakt | Ecke | 4:0 | 1:1 |
| 60 | 4 | 12 | 56077 | 56157 | G11 | H1 | Tor | Ecke | 2:1 | 1:2 |
| 62 | 2 | 6 | 36992 | 37072 | H10 | G1 | Abstoss | Ecke | 0:1 | 0:1 |
| 65 | 10 | 9 | 87874 | 87954 | H25 | G1 | Torwartkontakt | Ecke | 2:1 | 1:0 |

## Kontrolle

Für jede Paarung liefen beide DLLs mit denselben Eingaben Schritt für Schritt. Das Prüfprogramm vergleicht die vier fortlaufenden Prüfsummen für Bewegung, Absichten, Ball und Zufallszustand. Es prüft auch das Spielende. Die abschliessenden SHA-256-Werte einschliesslich der Ereignisse stimmen mit den jeweiligen Laborwerten aus Voll- und Schnelllauf überein. Die separate Referenzpartie wird über die jeweilige Referenzdatei geprüft. Der Vergleich verändert keinen Spielzustand.
