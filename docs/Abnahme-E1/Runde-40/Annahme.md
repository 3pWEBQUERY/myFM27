# Erste Abweichung je Ligapartie

In den ersten 24 Paarungen ab Startwert 42 unterscheiden sich die Verläufe 22-mal zuerst bei der Ballmitnahme und zweimal beim Zurückziehen eines Passes. Bei 15 der 22 Ballmitnahmen hatte der Spieler gerade den Ball gewonnen. In den anderen 7 Fällen blieb er beim selben Team.

Beide Versionen laufen Schritt für Schritt mit denselben Eingaben. Verglichen werden die laufenden Prüfsummen der Bewegung, der Entscheidungen, der Ballphysik, des Besitzes und des Zufallszustands. Die Prüfsumme des letzten gemeinsamen Schrittes muss gleich sein. Die vollständigen Verläufe einschliesslich der Ereignisse müssen mit dem jeweiligen Voll- und Schnelllauf im Labor übereinstimmen.

## Nach dem ersten Kontakt

In 19 der 22 Fälle bleibt der Spieler in beiden Versionen vier Schritte lang ununterbrochen in Ballbesitz. Nach diesen 0,20 Sekunden ist der Abstand vom Ball zum nächsten Gegner in 4AR 12-mal grösser, 7-mal kleiner und 0-mal unverändert. Der Abstand allein erlaubt keine Aussage über den Erfolg des nächsten Passes.

## Nachspielen im 2D-Debugger

«Football Legacy → ME-82» öffnen und die ganze Partie wählen. Startwert, Heim-ID, Gast-ID und Zielschritt eingeben. Mit «Neu starten» zum Schritt springen. H steht für Heim und G für Gast. Geschwindigkeiten sind als X / Y in Millimetern pro Schritt angegeben. Die Abstandsspalte vergleicht nur ununterbrochenen Ballbesitz in beiden Versionen vier Schritte später. Die letzte Spalte zeigt den Ballbesitzer eine Sekunde später in 4AQ und 4AR.

| Startwert | Heim | Gast | Schritt | Spieler | Erste Abweichung | Ball 4AQ | Ball 4AR | Abstand zum Gegner Δ mm | Besitz nach 1 s |
| ---: | ---: | ---: | ---: | --- | --- | ---: | ---: | ---: | --- |
| 42 | 12 | 1 | 448 | G8 | Ballgewinn | -121 / 90 | -126 / 94 | +7 | frei → frei |
| 43 | 2 | 11 | 833 | H2 | Ballgewinn | -58 / 48 | -56 / 47 | -8 | frei → frei |
| 44 | 3 | 10 | 242 | G11 | Ballgewinn | -142 / 47 | -143 / 48 | +5 | frei → frei |
| 45 | 4 | 9 | 1475 | H10 | Ballgewinn | -65 / -31 | -66 / -31 | +4 | frei → frei |
| 46 | 5 | 8 | 326 | H8 | Ballgewinn | -11 / 9 | -15 / 11 | +10 | frei → frei |
| 47 | 6 | 7 | 162 | H7 | Annahme | 103 / 92 | 107 / 92 | +15 | frei → frei |
| 48 | 2 | 12 | 892 | H9 | Annahme | 17 / -70 | 16 / -74 | +16 | H9 → H9 |
| 49 | 1 | 3 | 2732 | G8 | Annahme | -92 / 3 | -87 / 7 | – | frei → frei |
| 50 | 11 | 4 | 176 | G10 | Ballgewinn | -1 / 38 | -1 / 40 | +6 | G10 → G10 |
| 51 | 10 | 5 | 139 | H11 | Pass zurückgezogen | 543 / -284 | 0 / 0 | – | frei → H11 |
| 52 | 9 | 6 | 196 | H11 | Annahme | 157 / 64 | 158 / 65 | +5 | frei → frei |
| 53 | 8 | 7 | 197 | H8 | Pass zurückgezogen | 20 / 21 | -8 / 56 | – | G10 → G10 |
| 54 | 12 | 3 | 735 | G10 | Ballgewinn | -4 / -58 | -8 / -60 | +13 | frei → frei |
| 55 | 4 | 2 | 2363 | H6 | Annahme | 148 / -163 | 149 / -162 | +5 | G9 → G9 |
| 56 | 5 | 1 | 2077 | G4 | Ballgewinn | -46 / 81 | -43 / 82 | -12 | frei → frei |
| 57 | 6 | 11 | 256 | G6 | Ballgewinn | 135 / 56 | 136 / 52 | – | H9 → H9 |
| 58 | 7 | 10 | 2165 | H2 | Ballgewinn | 169 / 152 | 171 / 151 | +8 | frei → frei |
| 59 | 8 | 9 | 431 | H8 | Annahme | 49 / 61 | 48 / 63 | -6 | frei → frei |
| 60 | 4 | 12 | 585 | G9 | Ballgewinn | -37 / -53 | -40 / -51 | -4 | G9 → G9 |
| 61 | 3 | 5 | 164 | H8 | Ballgewinn | -46 / -176 | -46 / -175 | -2 | H8 → H8 |
| 62 | 2 | 6 | 528 | H10 | Annahme | 35 / -5 | 34 / -4 | -6 | frei → frei |
| 63 | 1 | 7 | 104 | G10 | Ballgewinn | -109 / 142 | -105 / 144 | -11 | G10 → G10 |
| 64 | 11 | 8 | 507 | H11 | Ballgewinn | 76 / 28 | 82 / 28 | +23 | frei → frei |
| 65 | 10 | 9 | 474 | H6 | Ballgewinn | 123 / 18 | 122 / 21 | – | frei → frei |

Die Stichprobe verwendet jede Partie nur bis zur ersten beobachteten Abweichung und erfasst anschliessend 20 weitere Schritte. Bei den zwei zurückgezogenen Pässen gilt die Zeile dem ursprünglichen Passgeber. Die 24 Wiederholungen pro Version zählen zu den jeweiligen Ligareihen und erhöhen deren Umfang nicht.
