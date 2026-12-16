# 4J · Tore aller Muster über 15 %

[Zur Auswertung](README.md)

Die folgenden Angaben gelten ausschliesslich für den Stand 4J. Im Unity-Editor unter «Football Legacy → ME-82» die ganze Partie auswählen. Startwert, Heim-ID, Gast-ID und Zielschritt aus der betreffenden Zeile eintragen und «Neu starten» wählen. Der Zielschritt liegt vier Sekunden vor dem Ballgewinn oder der Ausführung der Spielfortsetzung. Im Anschluss mit «Abspielen» oder «Einzelschritt» bis zum Tor verfolgen. Alle Angaben sind Rechenschritte zu 50 ms.

Das [Prüfverfahren](../../MESSPROTOKOLL-E1.md) ordnet jedes Tor nach Spielfortsetzung, Passzahl, Ausgangszone in der Breite, Dauer und Abschluss ein. `None` am Anfang bedeutet laufendes Spiel. `direkt` umfasst null oder einen Pass. Die Zonen 0 und 2 liegen an den Seiten, 1 in der Mitte. Bei `schnell` vergehen bis zum Tor weniger als sieben Sekunden. Der Torzeitpunkt folgt aus dem vollständigen Überqueren der Linie.

Ein Strich in der Spalte «Schuss» kennzeichnet ein Tor ohne zugeordneten Schuss. Bei Startwert 353 berührt Spieler 77 von Team 2 den Ball nach der Klärung des Gegners. Bei Startwert 429 kommt die letzte Berührung vor Schritt 65 882 von Spieler 334 des Gegners. Beide Tore gehören zum selben Muster, obwohl die Berührungen unterschiedlich sind.

## Alle Überschreitungen

### Serie 1 · Team 3

`DirectFreeKick/direkt/1/schnell/Power` · 3 von 16 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 127 | 5 | 3 | 80382 | 80462 | 0 | 80462 | 80490 |
| 134 | 3 | 7 | 54575 | 54655 | 0 | 54655 | 54689 |
| 141 | 9 | 3 | 23870 | 23950 | 0 | 23950 | 23978 |

### Serie 1 · Team 4

`Corner/direkt/0/schnell/Header` · 3 von 17 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 60 | 4 | 12 | 23032 | 23112 | 1 | 23141 | 23150 |
| 67 | 6 | 4 | 91292 | 91372 | 1 | 91418 | 91425 |
| 88 | 4 | 1 | 24831 | 24911 | 1 | 24939 | 24947 |

`None/direkt/1/schnell/Placed` · 3 von 17 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 55 | 4 | 2 | 13031 | 13111 | 1 | 13154 | 13163 |
| 95 | 3 | 4 | 18131 | 18211 | 0 | 18312 | 18322 |
| 106 | 4 | 7 | 88558 | 88638 | 0 | 88662 | 88668 |

### Serie 2 · Team 1

`Corner/direkt/0/schnell/Header` · 5 von 32 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 188 | 5 | 1 | 90296 | 90376 | 1 | 90405 | 90418 |
| 188 | 5 | 1 | 95038 | 95118 | 1 | 95149 | 95163 |
| 215 | 1 | 2 | 27739 | 27819 | 1 | 27848 | 27861 |
| 254 | 1 | 5 | 38719 | 38799 | 1 | 38830 | 38841 |
| 286 | 1 | 4 | 19586 | 19666 | 1 | 19695 | 19711 |

### Serie 2 · Team 2

`None/direkt/1/schnell/Placed` · 3 von 16 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 187 | 4 | 2 | 47293 | 47373 | 0 | 47463 | 47472 |
| 253 | 2 | 4 | 49975 | 50055 | 1 | 50159 | 50169 |
| 302 | 9 | 2 | 36942 | 37022 | 1 | 37081 | 37086 |

### Serie 2 · Team 4

`DirectFreeKick/direkt/1/schnell/Power` · 3 von 18 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 177 | 4 | 9 | 109117 | 109197 | 0 | 109197 | 109226 |
| 192 | 4 | 12 | 20508 | 20588 | 0 | 20588 | 20618 |
| 243 | 9 | 4 | 79520 | 79600 | 0 | 79600 | 79627 |

### Serie 2 · Team 9

`DirectFreeKick/direkt/1/schnell/Power` · 2 von 13 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 273 | 9 | 3 | 57995 | 58075 | 0 | 58075 | 58102 |
| 302 | 9 | 2 | 17349 | 17429 | 0 | 17429 | 17459 |

### Serie 3 · Team 2

`None/direkt/1/schnell/None` · 2 von 11 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 353 | 3 | 2 | 54729 | 54809 | 1 | – | 54862 |
| 429 | 2 | 7 | 65719 | 65799 | 1 | – | 65882 |

`None/kurz/1/mittel/Placed` · 3 von 11 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 358 | 2 | 5 | 85935 | 86015 | 3 | 86297 | 86302 |
| 385 | 2 | 4 | 2668 | 2748 | 3 | 3057 | 3073 |
| 392 | 6 | 2 | 63714 | 63794 | 4 | 64104 | 64115 |

### Serie 3 · Team 3

`Corner/direkt/0/schnell/Header` · 3 von 16 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 313 | 1 | 3 | 33811 | 33891 | 1 | 33923 | 33932 |
| 374 | 10 | 3 | 73872 | 73952 | 1 | 74000 | 74007 |
| 412 | 3 | 11 | 104157 | 104237 | 1 | 104282 | 104288 |

### Serie 3 · Team 9

`DirectFreeKick/direkt/1/schnell/Power` · 4 von 19 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 309 | 4 | 9 | 11203 | 11283 | 0 | 11283 | 11313 |
| 361 | 9 | 11 | 926 | 1006 | 0 | 1006 | 1036 |
| 410 | 5 | 9 | 77600 | 77680 | 0 | 77680 | 77711 |
| 415 | 9 | 7 | 95115 | 95195 | 0 | 95195 | 95221 |

### Serie 3 · Team 10

`Corner/direkt/2/schnell/Header` · 5 von 33 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 308 | 3 | 10 | 102345 | 102425 | 1 | 102467 | 102477 |
| 395 | 9 | 10 | 72300 | 72380 | 1 | 72410 | 72417 |
| 395 | 9 | 10 | 76369 | 76449 | 1 | 76480 | 76490 |
| 421 | 8 | 10 | 28463 | 28543 | 1 | 28601 | 28623 |
| 433 | 10 | 1 | 70728 | 70808 | 1 | 70843 | 70852 |

Insgesamt 39 Tore aus 36 verschiedenen Spielen, 12 Überschreitungen in 10 Team-Saisons.
