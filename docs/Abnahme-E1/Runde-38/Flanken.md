# Wen erreicht die Flanke?

Jede Reihe enthält 396 Schweizer Ligapartien. Für die Zusatzauswertung werden alle Partien erneut Schritt für Schritt gespielt. Jede Verlaufsprüfsumme muss mit beiden Labormodi übereinstimmen. Für jede Mannschaft und Partie müssen zudem die Zahl der Ecken und die Tore nach Ecke mit dem Labor übereinstimmen.

| Beobachtung | 4AO ab 42 | 4AP ab 42 | 4AO ab 1042 | 4AP ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Flanken aus dem Spiel | 15353 | 14727 | 15288 | 14627 |
| Davon mit erkennbarem Zielspieler bei der Abgabe | 15353 | 14726 | 15288 | 14627 |
| Mitspieler erreicht | 4418 | 4310 | 4431 | 4353 |
| Anteil der Flanken zum eigenen Team | 28,78 % | 29,27 % | 28,98 % | 29,76 % |
| Vorgesehenen Spieler erreicht | 3463 | 3522 | 3534 | 3546 |
| Anteil beim vorgesehenen Spieler unter den Flanken mit Zielspieler | 22,56 % | 23,92 % | 23,12 % | 24,24 % |
| Eigener Schuss im folgenden Zeitfenster | 1618 | 1615 | 1715 | 1630 |
| Schussanteil je Flanke | 10,54 % | 10,97 % | 11,22 % | 11,14 % |
| Zielspieler bei Abgabe mindestens 5 m vom Zielpunkt entfernt | 5507 | 4251 | 5381 | 4177 |
| Davon wie vorgesehen angekommen | 1098 | 1014 | 1116 | 1078 |
| Zielspieler bei Abgabe noch vor 87,8 m Angriffstiefe | 9374 | 8526 | 9306 | 8346 |
| Davon wie vorgesehen angekommen bei dieser Tiefe | 2134 | 2102 | 2158 | 2120 |
| Zugesprochene Ecken | 3464 | 3447 | 3409 | 3490 |
| Tore nach Ecke | 147 | 117 | 133 | 141 |
| Erste Aktion nach der Ecke ist eine Klärung im Angriff | 296 | 286 | 322 | 284 |
| Davon mit Abseitspfiff gegen den Schützen im Zeitfenster | 5 | 7 | 3 | 6 |
| Klärung erreicht den Eckschützen | 107 | 114 | 118 | 97 |
| Danach ein eigener Schuss | 14 | 12 | 12 | 6 |
| Danach ein eigenes Tor | 2 | 2 | 5 | 3 |
| Eckschütze flankt erneut | 93 | 94 | 104 | 82 |
| Davon zu einem Mitspieler | 33 | 49 | 48 | 25 |
| Davon genau zum vorgesehenen Mitspieler | 14 | 22 | 26 | 9 |
| Eckschütze spielt in den Fuss | 0 | 2 | 0 | 1 |
| Eckschütze spielt in den Lauf | 1 | 6 | 5 | 5 |
| Andere Abgabe oder Schuss des Eckschützen | 0 | 0 | 0 | 0 |
| Keine folgende Abgabe des Schützen im Zeitfenster | 13 | 12 | 9 | 9 |

## Wie weit ist der Empfänger bei der Abgabe vom Zielpunkt entfernt?

Die Zellen nennen die beim vorgesehenen Spieler angekommenen Flanken im Verhältnis zu allen Flanken der jeweiligen Distanzgruppe. Der Nenner zählt die Versuche. Der Anteil kann auch dann steigen, wenn es weniger erfolgreiche Zuspiele gibt.

| Abstand | 4AO ab 42 | 4AP ab 42 | 4AO ab 1042 | 4AP ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| 0 bis unter 2 m | 763 / 3636 (20,98 %) | 837 / 3739 (22,39 %) | 826 / 3667 (22,53 %) | 827 / 3835 (21,56 %) |
| 2 bis unter 4 m | 1354 / 5210 (25,99 %) | 1401 / 5629 (24,89 %) | 1328 / 5206 (25,51 %) | 1375 / 5508 (24,96 %) |
| 4 bis unter 6 m | 456 / 1924 (23,70 %) | 482 / 1978 (24,37 %) | 483 / 1930 (25,03 %) | 501 / 1970 (25,43 %) |
| 6 bis unter 8 m | 467 / 2117 (22,06 %) | 457 / 1778 (25,70 %) | 450 / 2010 (22,39 %) | 451 / 1726 (26,13 %) |
| 8 bis unter 10 m | 406 / 2184 (18,59 %) | 332 / 1497 (22,18 %) | 427 / 2199 (19,42 %) | 380 / 1491 (25,49 %) |
| 10 m oder mehr | 17 / 282 (6,03 %) | 13 / 105 (12,38 %) | 20 / 276 (7,25 %) | 12 / 97 (12,37 %) |

## Abgrenzung

«Aus dem Spiel» umfasst jede protokollierte Flanke ohne direkte Spielfortsetzung, einschliesslich der zweiten Flanken nach Ecken. Am Ende des Abgabeschritts wird der anvisierte Spieler aus der Entscheidung des Schützen gesichert. Der aufgelöste Pass im Ereignisprotokoll nennt den tatsächlichen Empfänger. Bei einem Unterbruch im selben Schritt kann der ursprüngliche Spielerindex bereits fehlen. Die Quote für den vorgesehenen Spieler verwendet nur Flanken mit erkennbarem Zielspieler.

Der Abstand wird aus Zielkoordinaten und tatsächlicher Spielerposition beim Abspiel berechnet. 5 m sind eine Auswertungsgrenze. Die Simulation selbst bewertet die Entfernung zur Zeit der Entscheidung mit den zuletzt gesehenen Werten. Bei einer Angriffstiefe unter 87,8 m verschiebt die Zielwahl die Flanke mindestens bis auf diese Höhe.

Das Zeitfenster endet nach 200 Schritten (10 Sekunden) ab Flanke beziehungsweise ab Ausführung der Ecke, beim ersten Ballgewinn, Unterbruch, Periodenende oder Tor. «Eigener Schuss» zählt pro Ausgangsaktion höchstens einmal. Mehrere Flanken können zum selben Angriff gehören. Die Schussanteile belegen keine direkte Torvorlage.

Eine Rückgabe setzt voraus, dass die erste protokollierte Ballaktion nach der Ecke eine erfolgreiche Klärung des angreifenden Teams zum Schützen ist. Seine folgende Abgabe zählt nur, wenn er selbst den nächsten Pass oder Schuss innerhalb des Fensters spielt. Die Aktion «Klären» bezeichnet den technischen Eintrag im Ereignisprotokoll, unabhängig von der Absicht des Kopfspielers. Die vier Reihen werden getrennt ausgewiesen. Sie enthalten unterschiedliche Spielsituationen, auch wenn die Paarungen gleich sind.
