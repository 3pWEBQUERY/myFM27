# Erste Unterschiede in den Partien

## Zusätzliche Referenz, Startwert 42 mit Heim 1 und Gast 2

Bis einschliesslich Schritt 2265 stimmen die vier fortlaufenden Prüfsummen überein. In Schritt 2266 unterscheiden sich die Geschwindigkeiten des Eckballs von Heim Nr. 10. Das Match-Labor zeigt die Szene ab Zielschritt 2186. Die Referenz endet 2:0 in 4AT und 4:0 in 4AU.

## Erste 24 Paarungen der Hauptreihe

Bei 18 Spielen erscheint der erste Unterschied beim Eckball, bei 2 beim Strafstoss und bei 1 beim Schuss aus dem Spiel. 3 Verläufe sind identisch. In 18 Partien ändert sich der Endstand.

In «Ganze Partie» führt das Ziel vier Sekunden vor die erste Abweichung. Bei Ecken stehen hier die Geschwindigkeiten in Feldlänge, Feldbreite und Höhe in Millimetern pro 50 ms. Bei Schüssen sind es die Schussart und die Geschwindigkeit quer zum Feld. Bei einem Schuss aus dem Spiel kann sich der Ball im selben Schritt schon bewegen.

| Startwert | Heim | Gast | Ziel | Schritt | Erster Unterschied | 4AT | 4AU | Ende 4AT | Ende 4AU |
| ---: | ---: | ---: | ---: | ---: | --- | --- | --- | --- | --- |
| 42 | 12 | 1 | 84053 | 84133 | Ecke | 270 / -1149 / 739 | 275 / -1134 / 720 | 2:2 | 0:2 |
| 43 | 2 | 11 | 93657 | 93737 | Ecke | -158 / 1085 / 662 | -165 / 1058 / 614 | 2:2 | 1:1 |
| 44 | 3 | 10 | 75425 | 75505 | Ecke | 196 / -1008 / 732 | 204 / -976 / 673 | 3:1 | 2:3 |
| 45 | 4 | 9 | – | – | identisch | – | – | 2:0 | 2:0 |
| 46 | 5 | 8 | 49720 | 49800 | Strafstoss | Innenseite · 211 | Innenseite · 221 | 0:1 | 0:2 |
| 47 | 6 | 7 | 35033 | 35113 | Ecke | 263 / -1158 / 698 | 266 / -1147 / 681 | 1:5 | 3:3 |
| 48 | 2 | 12 | 35602 | 35682 | Ecke | 314 / -956 / 669 | 315 / -954 / 667 | 1:4 | 1:1 |
| 49 | 1 | 3 | 94334 | 94414 | Ecke | -366 / -1089 / 735 | -377 / -1046 / 672 | 4:0 | 6:0 |
| 50 | 11 | 4 | 32898 | 32978 | Ecke | -118 / -1128 / 672 | -114 / -1140 / 694 | 1:4 | 2:3 |
| 51 | 10 | 5 | 25998 | 26078 | Ecke | 400 / -1153 / 673 | 414 / -1102 / 605 | 2:1 | 0:2 |
| 52 | 9 | 6 | 15092 | 15172 | Ecke | 149 / -1023 / 654 | 168 / -986 / 593 | 1:0 | 1:1 |
| 53 | 8 | 7 | 76216 | 76296 | Ecke | 219 / -1033 / 733 | 229 / -1009 / 685 | 1:1 | 1:1 |
| 54 | 12 | 3 | 10995 | 11075 | Ecke | 246 / 1138 / 703 | 246 / 1141 / 707 | 0:0 | 3:0 |
| 55 | 4 | 2 | 60280 | 60360 | Ecke | -226 / 1008 / 680 | -237 / 975 / 622 | 2:1 | 1:1 |
| 56 | 5 | 1 | 13662 | 13742 | Schuss aus dem Spiel | Innenseite · 557 | Vollspann · 741 | 0:4 | 1:0 |
| 57 | 6 | 11 | – | – | identisch | – | – | 0:1 | 0:1 |
| 58 | 7 | 10 | 33124 | 33204 | Ecke | -221 / -1049 / 648 | -203 / -1093 / 723 | 1:1 | 2:1 |
| 59 | 8 | 9 | 35598 | 35678 | Ecke | 321 / -1074 / 749 | 303 / -1110 / 859 | 1:0 | 3:3 |
| 60 | 4 | 12 | 20937 | 21017 | Ecke | 263 / -1077 / 698 | 277 / -1025 / 612 | 1:1 | 0:1 |
| 61 | 3 | 5 | 10752 | 10832 | Ecke | 252 / -1053 / 716 | 261 / -1016 / 652 | 2:2 | 0:3 |
| 62 | 2 | 6 | 14141 | 14221 | Ecke | 283 / 1071 / 674 | 305 / 1027 / 611 | 0:1 | 1:2 |
| 63 | 1 | 7 | – | – | identisch | – | – | 3:1 | 3:1 |
| 64 | 11 | 8 | 35192 | 35272 | Ecke | 214 / 1012 / 581 | 217 / 1005 / 570 | 0:1 | 0:1 |
| 65 | 10 | 9 | 30946 | 31026 | Strafstoss | Vollspann · -155 | Vollspann · -163 | 2:1 | 2:1 |

## Kontrolle

Die beiden Simulationen laufen mit gleichen Paarungen und Startwerten Schritt für Schritt. Verglichen werden die fortlaufenden Prüfsummen für Spielerbewegung, Absichten, Ball und Zufallszustand. Der Ballzustand unmittelbar vor der ersten Abweichung muss gleich sein. Die abschliessenden SHA-256-Werte einschliesslich der Ereignisse werden mit den Ergebnissen beider Ausführungsmodi abgeglichen. Für die zusätzliche Referenzpartie gilt die Referenzdatei des jeweiligen Builds.
