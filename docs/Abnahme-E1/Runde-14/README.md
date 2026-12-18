# 4P · Schüsse, Paraden und wiederkehrende Torfolgen

**Die Engine bleibt gesperrt. 62 von 73 Kriterien sind erfüllt, zehn verfehlt und die menschliche Sichtprüfung ist offen.** In den 396 Ligapartien fallen 113 Tore mehr als in 4O. Mit 2,52 Toren pro Partie liegt 4P weiter unter dem Ziel von 2,6 bis 3,0. Die Schüsse aufs Tor steigen von 32,27 auf 33,47 %.

Gegenüber 4O liegt die Quote der Platzverweise neu im Ziel. Dafür verfehlen die Remisquote und der Strafraumanteil ihre Grenzen. Insgesamt besteht ein Kriterium weniger. In der Hauptmessung überschreitet eine von 36 Team-Saisons die Mustergrenze, in der unabhängigen Gegenprobe sind es sieben. Beide Reihen scheitern damit an Kapitel 11.9. Die bisherige Grundlage bleibt erhalten. Der Code von 4P liegt unter `700fbee` auf dem Entwicklungszweig.

[Basis 4O](Basis.md) · [Kandidat 4P](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Drei Tore der Hauptmessung](Tore-4P.md) · [29 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Projektstatus](../../STATUS.md)

## Was änderte sich zwischen 4O und 4P?

Die erste Schweizer Liga spielt für jeden Stand dieselben 396 Paarungen. Die drei Serien mit je 132 Spielen beginnen bei 42, 174 und 306. Die Zeilen bauen aufeinander auf. Die Messungen der Zwischenstände dienen dem Vergleich einzelner Änderungen. Sie zählen weder für die Freigabe noch als weitere Saisons von 4P.

| Stand | Tore | Schüsse aufs Tor | Torlos | Team-Saisons über 15 % | Tore aus diesen Mustern |
| --- | ---: | ---: | ---: | ---: | ---: |
| 4O | 886 | 3 042 / 9 428 | 44 | 12 | 50 |
| Zusätzlich gemeinsame Torwartreichweite | 971 | 2 962 / 9 406 | 26 | 7 | 35 |
| Zusätzlich Schussflug und Distanzfehler | 946 | 2 965 / 9 476 | 35 | 11 | 42 |
| Zusätzlich Ballmitnahme | 936 | 2 961 / 9 482 | 43 | 9 | 36 |
| Zusätzlich Anlauf, endgültiger Verlauf von 4P | 999 | 3 154 / 9 423 | 39 | 1 | 3 |

Im letzten Schritt erzielten die Teams in 165 Paarungen mehr und in 142 weniger Tore. Die abschliessende Überarbeitung der Berechnungsfunktionen liess alle 396 Verläufe gegenüber dem Anlaufversuch unverändert. Der Einfluss eines einzelnen Kontakts lässt sich aus diesen Ergebnissen allein nicht ableiten. Jede veränderte Aktion kann den weiteren Spielverlauf verändern.

### Kontrollierte Schüsse ohne Torhüter

Das Prüffeld enthält 630 Situationen je Stand. Zwei Spielrichtungen, sieben Distanzen zur Torlinie, drei seitliche Abstände, fünf Anläufe und drei Druckstufen ergeben je 256 Kontakte mit identischer Zufallsfolge. Der Spieler hat Abschluss 15, Weitschüsse 11 und Technik 16. Das Ziel liegt in der Tormitte. Die verspiegelten Reihen ergeben identische Zählungen. Ein Treffer setzt die vollständige Überquerung der Linie voraus. Die Zahlen gelten nur für das leere Tor im Prüffeld.

| Versuche | 4O | Nach Flug und Ballmitnahme | 4P |
| --- | ---: | ---: | ---: |
| Alle 161 280 | 53 146 | 55 290 | 64 416 |
| Anlauf mit 3,6 m/s, 32 256 Versuche | 10 480 | 10 840 | 14 304 |
| Alle Vorwärtsläufe ohne Druck, 32 256 Versuche | 14 608 | 15 230 | 21 264 |

Der verzögerte Pass änderte im isolierten Schussversuch keinen Wert. Die zusätzliche Korrektur des Anlaufs liess alle Versuche aus dem Stand und aus der Rückwärtsbewegung unverändert. Bei Vorwärtsläufen mit Druckstufe 40 gingen im letzten Stand 12 378 Versuche ins leere Tor, bei Stufe 80 noch 7 650. Die Druckstufen liegen auf einer Skala von 0 bis 100.

### Regeln und Annahmen

- **ME-41 und ME-42.** Beim Hechten über Schulterhöhe teilen sich seitliche Reichweite, Tiefe und Höhe die verfügbare Streckung. Die Höhe der Schulter liegt im Modell bei 80 % der Körpergrösse. Die bisher getrennten Maxima liessen sich zugleich ausschöpfen.
- **ME-14 und ME-32.** Abschluss und Weitschüsse gehen zwischen 16 und 20 m linear gewichtet in die Ausführung ein. Bislang löste ein Millimeter mehr Distanz direkt an der 18-Meter-Grenze selbst bei identischen Fähigkeiten einen Sprung im zusätzlichen Fehler aus. Die Grenze von 18 m bleibt der Beginn des Distanzzuschlags. Der Übergangsbereich ist eine Modellannahme.
- **ME-30 und ME-32.** Der Schütze plant den Schlenzer aus dem laufenden Spiel mit derselben Schwerkraft, demselben Luftwiderstand und abnehmendem Effet wie beim freien Ball. Drei Rechenschritte bestimmen Vorhalt und Höhe vor der Streuung. In acht kontrollierten Versuchen lagen die Abweichungen von der Zielmitte bei 27 bis 71 mm, in 4O bei 309 bis 945 mm.
- **ME-14.** Beim Vollspann und Schlenzer stabilisiert der Anlauf in Schussrichtung den Kontakt. Seitliche Bewegung, Technik und Druck beeinflussen die Wirkung. Für den Vorteil gilt eine Obergrenze von 160 mm je Schritt für die Differenz aus Vorwärts- und Querbewegung. Mit Technik 20 und ohne Druck kann der Richtungs- und Höhenfehler dadurch um bis zu 40 % sinken. Diese Gewichtung ist eine Modellannahme. Die Stärke des Impulses und die drei unabhängigen Zufallsziehungen bleiben von diesem Vorteil unberührt.
- **ME-22.** Wird ein Pass in den Fuss oder in den Lauf wegen eines blockierten Wegs verschoben, bleibt der Spieler bis zur erneuten Entscheidung am rollenden Ball orientiert. Die schon bestehende Frist und die freie Ballbewegung gelten weiterhin. Bei einem enteilenden Ball verliert der Spieler den Besitz in beiden Spielrichtungen.

## Warum drei Tore für die Sperre ausreichen

Bei Team 9 entfallen in der zweiten Serie drei von 14 Toren auf `Corner/direkt/2/schnell/Header`. Die Obergrenze von 15 % erlaubt bei 14 Toren höchstens zwei. Die 85 ausgeführten Eckbälle dieses Teams führten zu 13 ersten Kopfabschlüssen. 47 Ecken kamen von der Seite mit der Querkoordinate 68 m. Von den acht ersten Kopfabschlüssen nach diesen 47 Ecken gingen fünf aufs Tor und drei ins Tor.

| Startwert | Kopfballschritt | Schütze | Abstand zur Torlinie | Nächster gegnerischer Feldspieler zum Ball | Verlauf bis zum Tor |
| ---: | ---: | ---: | ---: | ---: | --- |
| 263 | 103 688 | 440 | 9,424 m | 1,054 m | Latte bei 103 703, Boden bei 103 707, Tor bei 103 714 |
| 295 | 48 415 | 449 | 2,556 m | 2,562 m | Parade bei 48 420, Tor bei 48 426 |
| 295 | 56 977 | 443 | 5,973 m | 1,814 m | Latte und Tor in zwei Flugabschnitten desselben Schritts 56 984 |

Die Abstände stammen aus der erneuten Berechnung der Kontakte. Bei keinem dieser Kopfbälle war ein gegnerischer Feldspieler innerhalb des einen Meters für das Luftduell. Beim ersten fehlten dem nächsten Verteidiger 54 mm in der Horizontalen. Beim zweiten zielte die Ecke auf Spieler 443, Spieler 449 kam an den Ball. Beim dritten hatten drei Gegner Spieler 443 als Deckungsziel gespeichert. Der nächste blieb 1,814 m entfernt.

Die drei Treffer gehören nach dem vorab festgelegten [Messverfahren](../../MESSPROTOKOLL-E1.md) trotz verschiedener Schützen, Ballwege und Torwartaktionen zum selben Muster. Der Anteil dieser abgeschlossenen Saison lässt sich durch mehr Spiele in anderen Saisons nicht ändern. Im Prüfarchiv belegen 5 350 Positionen gegnerischer Feldspieler und 611 Ballschritte aus zehn vollständig nachgerechneten Partien die 13 ersten Kopfabschlüsse.

## Zusätzliche Gegenprobe mit neuen Startwerten

Nach Festlegung des Kandidaten wurden mit unveränderten Programmdateien noch einmal die gleichen drei vollständigen Spielpläne je Stand ab Startwert 1042 gerechnet. Die Gegenprobe ist separat ausgewiesen. Sie erhält keine zusätzlichen Stärkespiele oder Taktikversuche.

| Kennzahl der Gegenprobe | 4O | 4P |
| --- | ---: | ---: |
| Tore | 874 | 1 011 |
| Tore pro Partie | 2,21 | 2,55 |
| Torlose Partien | 46 | 35 |
| Schüsse aufs Tor | 31,68 % | 33,11 % |
| Erfolgreiche Strafstösse | 59 / 78 | 43 / 70 |
| Überschreitungen in Team-Saisons | 12 / 36 | 7 / 36 |
| Höchster Musteranteil | 4 / 13 | 7 / 27 |
| Szenen im Ziel bei 100 Versuchen ab 1042 | 29 / 30 | 30 / 30 |

Die Gegenprobe bestätigt die höhere Torquote. Die Häufigkeit wiederkehrender Muster schwankt stark. In der zweiten Serie erzielt Team 8 sieben von 27 Toren nach zwei bis vier Pässen durch die Mitte in mittlerem Tempo mit Vollspann. Bei drei weiteren Überschreitungen handelt es sich um Vollspannabschlüsse, bei den übrigen drei um Eckballmuster. Alle [29 betroffenen Tore aus 27 Partien](Tore-Gegenprobe.md) sind im Debugger auffindbar.

In 4P liegt die Strafstossverwertung der Gegenprobe mit 61,43 % deutlich unter den geforderten 74–80 %. Die Standardtore verfehlen mit 24,93 % die Untergrenze von 25 %. Im regulären Vergleich ab 42 bestehen beide Kriterien. Beim Szenentest «Eins gegen eins vor dem Tor» erreicht 4O ab 1042 nur 10 von 100 Toren bei mindestens zwölf. 4P erreicht 18 von 100.

## Welche Abschlüsse bleiben problematisch?

| Abschlüsse im Hauptlauf | 4O Tore / Schüsse | 4P Tore / Schüsse | 4P erwartete Tore |
| --- | ---: | ---: | ---: |
| Ausserhalb des Strafraums ohne direkte Freistösse | 62 / 3 695 | 85 / 3 721 | 290,84 |
| Direkte Freistösse | 33 / 490 | 60 / 520 | 43,29 |
| Im Strafraum ohne Strafstösse | 683 / 5 158 | 755 / 5 105 | 659,52 |
| Strafstösse | 66 / 85 | 60 / 77 | 59,29 |

Ausserhalb des Strafraums steigen die Tore insgesamt von 95 auf 145. Dazu tragen die direkten Freistösse mit 27 zusätzlichen Toren bei. Die Schätzung für die übrigen Distanzschüsse bleibt deutlich höher als die Ausbeute. Im Strafraum ist die Abweichung umgekehrt. Die bisherige xG-Formel bleibt unverändert. Sie schätzt vor dem Kontakt die Chance und steuert den Ausgang nicht. Weitere 39 Tore fallen ohne zugeordneten Schuss, davon 19 mit letzter Berührung durch den Gegner.

Den 999 Toren fehlen 31 bis zur Untergrenze von 1 030 in 396 Partien. 39 Spiele endeten torlos, zulässig wären höchstens 35. Von 9 423 Schüssen kommen 5 182 aus dem Strafraum. Das ergibt 54,9931 %. Beim selben Nenner wären mindestens 5 183 nötig. Ausserdem verfehlen Heimsiege, Remis, Fouls, Ecken und Strafstösse pro Partie ihre Grenzen. Die Liste verwendet die ungerundeten Werte aus dem Labor.

## Weitere Nachweise

- **ME-04 und QS-01.** 1 257 von 1 257 Tests im Projekt sowie erneut aus der entpackten Kopie. Partie 42 endet 1 zu 0 mit 110 280 Schritten und 31 451 Ereignissen. Der Spielverlauf stimmt bei Einzelberechnung und Schnelllauf überein.
- **ME-80 und ME-83.** Alle 396 Hauptpaarungen stimmen in beiden Modi mit der unabhängigen Kontrollrechnung überein. Die 396 zusätzlichen Paarungen ab 1042 stimmen ebenfalls zwischen beiden Modi überein. Die 500 zusätzlichen Stärkespiele zählen ausschliesslich für die Stärkekurve. Bei mehr als 35 Punkten Unterschied gewinnt das stärkere Team 104 von 112 Partien.
- **ME-81.** 30 von 30 Szenen ab 42 mit 100 Versuchen und ab 2242 mit 500 Versuchen bestanden. Auch die ersten 100 Versuche der zweiten Gruppe bestehen separat. Szene 9 liegt dabei mit drei von 100 direkt an der Untergrenze.
- **Taktik und Attribute.** Alle 51 Attribute und neun Anweisungen zeigten in je 100 Versuchen die geforderte Wirkung. Die 100 Pressingpaare bestanden alle drei Prüfungen. Die erfolgreichste der 27 Taktiken gewann 51 von 100 Spielen gegen den gleich starken Vergleichsgegner.
- **ME-82.** Die technische Wiedergabe erreichte alle 200 angeforderten Zeitpunkte aus 157 Partien mit identischem Verlauf. Die manuelle Plausibilitätsprüfung ist bei allen 200 Einträgen offen.
- **QS-05.** Die Unity-CLI prüfte 233 Dateien ohne Warnung oder Fehler für Editor 6000.7.0f1. Die Messungen stammen aus Linux. Ein Unity-Lauf auf dem Mac und die Prüfung auf dem Referenzgerät stehen aus.

**ME-07.** Der Freigabelauf mit mindestens 10 000 Ligapartien je Modus bleibt offen. Die drei Serien je Stichprobe und die zusätzlichen Einzelversuche zählen getrennt. Die nächste Prüfung sollte untersuchen, warum Verteidiger bei hohen Eckbällen den möglichen Kontaktpunkt verpassen und wie häufig Zweikämpfe im Strafraum zu einem Strafstoss führen.
