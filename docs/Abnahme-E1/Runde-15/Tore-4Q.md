# 4Q · Tore aller Muster über 15 %

[Zur Auswertung](README.md)

Die folgenden Angaben gelten ausschliesslich für den Stand 4Q. Im Unity-Editor unter «Football Legacy → ME-82» die ganze Partie auswählen. Startwert, Heim-ID, Gast-ID und Zielschritt aus der betreffenden Zeile eintragen und «Neu starten» wählen. Der Zielschritt liegt vier Sekunden vor dem Ballgewinn oder der Ausführung der Spielfortsetzung. Im Anschluss mit «Abspielen» oder «Einzelschritt» bis zum Tor verfolgen. Alle Angaben sind Rechenschritte zu 50 ms.

Das [Prüfverfahren](../../MESSPROTOKOLL-E1.md) ordnet jedes Tor nach Spielfortsetzung, Passzahl, Ausgangszone in der Breite, Dauer und Abschluss ein. `None` am Anfang bedeutet laufendes Spiel. `direkt` umfasst null oder einen Pass. Die Zonen 0 und 2 liegen an den Seiten, 1 in der Mitte. Bei `schnell` vergehen bis zum Tor weniger als sieben Sekunden. Der Torzeitpunkt folgt aus dem vollständigen Überqueren der Linie.

## Hauptmessung ab Startwert 42

### Serie 1 · Team 2

`DirectFreeKick/direkt/1/schnell/Power` · 3 von 12 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 55 | 4 | 2 | 58375 | 58455 | 0 | 58455 | 58479 |
| 99 | 7 | 2 | 4129 | 4209 | 0 | 4209 | 4239 |
| 160 | 5 | 2 | 14493 | 14573 | 0 | 14573 | 14601 |

`None/direkt/1/schnell/Power` · 2 von 12 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 48 | 2 | 12 | 4378 | 4458 | 1 | 4553 | 4560 |
| 89 | 3 | 2 | 17548 | 17628 | 1 | 17745 | 17755 |

### Serie 2 · Team 2

`None/direkt/1/mittel/Power` · 2 von 13 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 231 | 7 | 2 | 39237 | 39317 | 1 | 39481 | 39490 |
| 292 | 5 | 2 | 34771 | 34851 | 1 | 35004 | 35019 |

### Serie 3 · Team 4

`None/direkt/1/schnell/Power` · 6 von 30 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 309 | 4 | 9 | 55165 | 55245 | 0 | 55314 | 55320 |
| 331 | 6 | 4 | 37805 | 37885 | 0 | 37945 | 37963 |
| 338 | 4 | 8 | 108496 | 108576 | 1 | 108685 | 108695 |
| 375 | 9 | 4 | 7966 | 8046 | 0 | 8057 | 8071 |
| 390 | 12 | 4 | 63554 | 63634 | 1 | 63752 | 63757 |
| 425 | 4 | 3 | 59377 | 59457 | 0 | 59522 | 59530 |

### Serie 3 · Team 12

`Corner/direkt/2/schnell/Header` · 6 von 31 Toren

| Startwert | Heim-ID | Gast-ID | Zielschritt | Angriffsbeginn | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 318 | 12 | 3 | 83814 | 83894 | 1 | 83942 | 83949 |
| 330 | 12 | 5 | 11697 | 11777 | 1 | 11821 | 11827 |
| 390 | 12 | 4 | 52287 | 52367 | 1 | 52415 | 52428 |
| 396 | 5 | 12 | 2418 | 2498 | 1 | 2537 | 2548 |
| 396 | 5 | 12 | 72519 | 72599 | 1 | 72644 | 72653 |
| 402 | 12 | 6 | 20373 | 20453 | 1 | 20502 | 20519 |

Insgesamt 19 Tore aus 17 verschiedenen Spielen, 5 Überschreitungen in 4 Team-Saisons.
