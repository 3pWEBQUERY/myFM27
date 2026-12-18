# 4T · Freie Schussbahn und rechtzeitige Absicherung

**Die Karriere bleibt gesperrt.** 4T besteht 60 von 73 Kriterien gegenüber 62 in 4S. Zwölf sind verfehlt, die menschliche Sichtprüfung ist offen. Es gibt mehr Abschlüsse aus dem Zentrum und weniger torlose Partien. Der Kopfballanteil steigt in der Hauptmessung auf knapp 23 %. In beiden Ligareihen wird die Grenze für wiederkehrende Angriffsmuster in mehr Team-Saisons überschritten. Der Stand `2089795` bleibt auf `e1/paket-4-abnahme`.

[4S](Basis.md) · [4T](Kandidat.md) · [Vergleich mit gleichen Startwerten](Vergleich.md) · [41 Tore der Hauptmessung](Tore-4T.md) · [40 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

## Drei Szenen für den 2D-Debugger

Im Unity-Editor mit dem Stand 4T unter **Football Legacy → ME-82** die ganze Partie wählen. Startwert, Heim-ID, Gast-ID und Zielschritt eintragen, «Neu starten» drücken und mit «Abspielen» oder «Einzelschritt» den Freistoss ansehen. Ein Schritt dauert 50 ms.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Schuss | Tor | Schütze | Abstand zur Tormitte |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 319 | 4 | 2 | 1477 | 1557 | 1587 | 77 | 27,21 m |
| 340 | 2 | 10 | 23202 | 23282 | 23312 | 77 | 26,86 m |
| 385 | 2 | 4 | 2557 | 2637 | 2668 | 78 | 29,69 m |

Diese drei Treffer machen 37,5 % der acht Saisontore von Team 2 in Serie 3 aus. Der Grenzwert liegt bei 15 %. In allen zehn direkten Freistossschüssen des Teams in dieser Serie wählen die Schützen den Vollspann. Die Technikwerte der Spieler 77 und 78 liegen bei 9 und 7. Bei dieser Distanz erfordert ein Schlenzer mindestens 13, mindestens 2,5 m seitlichen Zielversatz und höchstens 28 m Weg zum Ziel. Der letzte Freistoss überschreitet auch diese Distanz.

Beim jeweils kleinsten horizontalen Abstand zur ursprünglichen Mauer stehen die drei Bälle in den Schritten 9, 9 und 8 nach der Abgabe auf 3,091 m, 3,159 m und 2,887 m Höhe. Die Messung verwendet die Positionen bei der Abgabe und ganze Rechenschritte. Ligaweit führen 39 von 361 direkten Vollspann-Freistössen und sieben von 100 Schlenzern zu einem direkt zugeordneten Tor.

## Zwei getrennte Serien mit je 396 Ligaspielen

Die Hauptmessung beginnt bei 42, die Gegenprobe bei 1042. Jede Spalte umfasst drei vollständige Spielzeiten mit denselben zwölf fiktiven Mannschaften. Im Vergleich zwischen den Builds stimmen Spielstärken und Eingaben paarweise überein. Je Build und Serie stimmen Voll- und Schnelllauf in allen 396 Ergebnissen und SHA-256-Verläufen überein. Jeder Startwert zählt einmal. Es gelten die ungerundeten Messwerte.

| Kennzahl | 4S ab 42 | 4T ab 42 | 4S ab 1042 | 4T ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 939 | 979 | 977 | 1 003 |
| Tore je Partie | 2,371 | 2,472 | 2,467 | 2,533 |
| Heimsiege / Remis / Auswärtssiege | 180 / 104 / 112 | 164 / 95 / 137 | 179 / 99 / 118 | 158 / 122 / 116 |
| Torlose Partien | 45 | 30 | 34 | 33 |
| Schüsse / davon aufs Tor | 8 841 / 2 975 | 9 050 / 3 057 | 8 890 / 3 097 | 8 929 / 3 027 |
| Schüsse aus dem Strafraum | 4 755 | 4 917 | 4 755 | 4 812 |
| Kopfballtore / davon nach Ecken | 203 / 133 | 225 / 150 | 202 / 129 | 200 / 122 |
| Strafstösse verwandelt / ausgeführt | 71 / 91 | 73 / 88 | 70 / 88 | 80 / 99 |
| Team-Saisons über 15 % von 36 | 8 | 9 | 7 | 10 |
| Auffällige Gruppen / Tore darin | 11 / 34 | 9 / 41 | 9 / 31 | 15 / 40 |

In der Hauptmessung bleiben fünf Team-Saisons über der Mustergrenze, vier kommen hinzu und drei liegen wieder im Ziel. Die 41 Tore in den neun betroffenen Gruppen verteilen sich auf vier Gruppen nach Ecken mit 16 Toren, vier aus dem Spiel mit 22 Toren und die drei Freistösse. Alle 41 wurden in 38 Partien anhand von 416 Ereignissen ohne Lauf- und Spielfortsetzungseinträge geprüft. Die Gegenprobe enthält weitere 40 Treffer aus 37 Spielen.

**Auch sechs verschiedene Tore können die Vorgabe verfehlen.** In Serie 1 der Gegenprobe trifft Team 2 sechsmal, jedes Mal mit einem anderen Angriffsmuster. Ein einzelner Treffer entspricht bereits 16,67 %. Alle sechs Gruppen verfehlen die Grenze gemäss F3/F7. Weitere Partien anderer Saisons ändern daran nichts. Die Abnahme über mindestens 10 000 Ligaspiele bleibt ausstehend. ME-07 und ME-83 sperren die Übernahme und Paket 5.

### Verfehlte Kennzahlen der Hauptmessung

| Prüfung | 4T | Ziel |
| --- | ---: | ---: |
| Ligapartien je Modus | 396 | mindestens 10 000 |
| Tore je Spiel | 2,472 | 2,6–3,0 |
| Heimsiege | 41,414 % | 42–46 % |
| Auswärtssiege | 34,596 % | 28–33 % |
| Fouls je Team | 9,893 | 10–13 |
| Rote Karten je Partie | 0,129 | 0,15–0,25 |
| Ecken je Team | 4,247 | 4,5–5,5 |
| Strafstösse je Partie | 0,222 | 0,25–0,35 |
| Schüsse aus dem Strafraum | 54,331 % | 55–65 % |
| Verwandelte Strafstösse | 82,955 % | 74–80 % |
| Kopfballtore | 22,983 % | 14–20 % |
| Höchster Musteranteil | 37,5 % | höchstens 15 % |

Die torlosen Partien liegen mit 30 von 396 bei 7,576 %, die Tore nach der Pause mit 544 von 979 bei 55,567 %. Zur Stärkekurve kommen 500 separate Paarungen hinzu. Der grösste Anstieg der Siegquote sinkt von 28,144 auf 18,944 Prozentpunkte. Alle drei Werte liegen wieder im Korridor.

## Was die Korrekturen bewirken

| Stand ab 42, je 396 Spiele pro Modus | Schüsse | Im Strafraum | Tore | Kopfballtore | Team-Saisons über 15 % |
| --- | ---: | ---: | ---: | ---: | ---: |
| 4S | 8 841 | 4 755 | 939 | 203 | 8 |
| Schussbewertung ab Ballort | 8 940 | 4 719 | 969 | 199 | 7 |
| Zusätzlich Blick zur Flanke | 8 849 | 4 722 | 958 | 197 | 9 |
| 4T einschliesslich Absicherung | 9 050 | 4 917 | 979 | 225 | 9 |

Gegenüber 4S ändern sich in 4T 395 von 396 Hauptverläufen. Die folgenden Einzelversuche verwenden jeweils dieselben früheren Spielstellungen, um Entscheidungen direkt vergleichen zu können. Sie zählen nicht als zusätzliche Ligaspiele.

### Den Schuss am Ball bewerten

Bei engem Schussweg prüft der dribbelnde Spieler beide Torecken vom aktuell gesehenen Ballort aus. Das gilt in den letzten 32 m, wenn der Ball seitlich oder vor ihm in Fussreichweite liegt und er beide Zielpunkte sieht. Die kurze Querbewegung eines gerade beobachteten Gegners zählt bereits bei der Entscheidung für oder gegen den Schuss.

Aus den ersten 66 Partien von 4S stammen 947 Entscheidungen nach Dribblings zentral zwischen 11 und 20 m vor der Torlinie. Die isolierte Wiederholung übernimmt den Zufallszustand zu Beginn des Schritts. Weitere Entscheidungen desselben Schritts können diesen Zustand im Spiel bereits verändert haben. In 934 Fällen stimmen Aktion, Schusswert, Dribbelwert und Laufziel mit der echten Partie überein. Die übrigen 13 sind vom Vergleich der Aktionswechsel ausgeschlossen.

In diesen 934 Fällen verändern sich 49 Auswertungen und acht gewählte Aktionen. Fünfmal wird aus Halten ein Schuss, einmal aus einem Schuss Halten, einmal aus Halten ein Dribbling und einmal ein Pass in den Fuss. In der identischen Stellung aus Startwert 77, Schritt 48004, verschiebt sich der Schusswert von 28 auf 48. Spieler 25 entscheidet sich für einen Schuss. Der Ball liegt 46,5 cm vor und 43,7 cm seitlich von ihm.

| Zentrale Schüsse nach Dribbling im Angriff | Schüsse 4S | Schüsse 4T | Direkt zugeordnete Tore 4S | Tore 4T |
| --- | ---: | ---: | ---: | ---: |
| Bis 11 m | 781 | 835 | 159 | 190 |
| Über 11 bis 16,5 m | 1 877 | 1 919 | 173 | 157 |
| Über 16,5 bis 20 m | 1 335 | 1 391 | 43 | 45 |

Im Zentrum bis 13,5 m seitlichem Abstand zur Tormitte ergeben sich zwischen 11 und 20 m 98 zusätzliche Schüsse und 14 weniger direkt zugeordnete Tore. Die grösste Verbesserung bei der Torausbeute liegt näher am Tor. Die Zuordnung erfasst auch Dribblings eines Mitspielers in derselben Angriffsphase.

### Erreichbare Schusswege absichern

Vor dem Herausrücken prüft der zweite Verteidiger, ob er die Schussbahn vor dem Läufer in Zweikampfweite erreichen kann. Die Schätzung berücksichtigt Antritt, Laufrichtung, Bremsweg und Höchstgeschwindigkeit. Kann ein frisch beobachteter Verfolger den Läufer bis zur nächsten Vorlage stellen, bleibt der zweite Verteidiger bei seiner normalen Aufgabe.

Aus den gleichen 66 Partien wurden 1 128 Stellungen mit 1 131 solchen Läufen geprüft. Jede Wiederholung in 4S stimmt bei Ziel, Tempo und Zuteilung mit der Partie überein. In 4T bleiben 972 Läufe unverändert. In 151 Fällen reicht die Zeit nicht, in sieben erreicht der Verfolger die Zweikampfzone und in einem Fall treffen beide Gründe zu. Eine rechnerisch mögliche Annäherung allein garantiert keinen gewonnenen Zweikampf.

### Flanke und Läufer im Blick behalten

In den 14 Spielen der 18 auffälligen Eckball-Kopfballtore von 4S wurden 786 Entscheidungen geprüft. Der Verteidiger darf bei der gemeinsamen Beobachtung von Flanke und Läufer auch die letzte bekannte Position in Deckungsnähe berücksichtigen. 18 Beobachtungen oder Entscheidungen verändern sich, darunter zwölf Laufziele. Die Zahl der aktuellen Ballsichtungen steigt von 729 auf 733. Bei Startwert 267, Schritt 76577, erhält Spieler 61 eine aktuelle Sichtung. Der bisherige Stand stützt sich noch auf eine zwölf Schritte alte Beobachtung. Das neue Laufziel liegt 0,690 m vom späteren Kontaktpunkt entfernt gegenüber 2,197 m in 4S. Diese Abstände sind nachträgliche Messwerte.

### Alle Kopfballtore nach Ecken

In der Hauptreihe fallen 150 von 225 Kopfballtoren nach Ecken. Davon entfallen 149 auf zwei Muster, die sich durch die Eckseite unterscheiden. Der Anstieg gegenüber 4S beträgt 17 Tore nach Ecken bei insgesamt 22 zusätzlichen Kopfballtoren. In der Gegenprobe sinken die Kopfballtore nach Ecken dagegen von 129 auf 122.

| Kopfballtore nach Ecken | 4S | 4T |
| --- | ---: | ---: |
| Beobachtete Partien mit solchen Treffern | 113 | 131 |
| Alle Treffer | 133 | 150 |
| Kein gegnerischer Feldspieler im Radius von 1 m | 79 | 87 |
| Feldspieler nah genug, Sprunghöhe reicht nicht | 12 | 9 |
| Mindestens ein Feldspieler erreicht Abstand und Höhe | 42 | 54 |
| Tatsächlich protokollierte Luftduelle | 41 | 54 |
| Kontakt höchstens 5,5 m vor der Torlinie | 54 | 64 |
| Torhüter höchstens 2,5 m vom Kontaktpunkt entfernt | 10 | 8 |

Abstand und Sprunghöhe sind notwendige Bedingungen. Ob ein Spieler eingreifen darf und rechtzeitig Sichtkontakt hatte, wird separat entschieden. Die Torhüterdistanz ist eine Ortsangabe. Sie belegt für sich allein keinen Fehler des Torhüters.

Bei den 16 Treffern aus den auffälligen Eckballgruppen von 4T ergeben sich neun Fälle ohne Feldspieler im Radius, zwei mit ungenügender Sprunghöhe und fünf Luftduelle. Bei den übrigen 134 Treffern sind es 78, sieben und 49. Nur aus den auffälligen Gruppen hätte man einen Rückgang von 18 auf 16 Tore abgelesen. Die grössere Stichprobe zeigt die Bedeutung der Ecken für den gesamten Kopfballanteil.

## Tests und Grenzen

- 24 neue Testfälle. Je 1 407 von 1 407 .NET-Tests bestanden beim Prüfbuild, im Git-Hook und aus dem entpackten Quellarchiv. Die Unity-CLI meldete bei 233 Dateien keine Fehler oder Warnungen. 4T wurde unter Linux x64 geprüft. Die Abnahme im Unity-Editor und auf dem Mac bleibt offen.
- Alle 30 Szenenreihen bestanden mit 100 Startwerten ab 42 und 500 ab 2242. Die gesonderte Kontrolle mit den ersten 100 ab 2242 überschneidet sich mit der zweiten Reihe.
- Die automatische Wiedergabe erreichte 200 Zielschritte in 157 verschiedenen Partien mit 374 Toren. Alle Verläufe stimmen überein. Alle 200 menschlichen Bewertungen sind noch offen.
- 51 Attribute, neun Anweisungen und 100 Pressingpaare bestanden die geforderten Prüfungen. Der Versuch mit 27 Taktiken und je 100 Partien erreicht höchstens 46 % Siege gegen ausgeglichene Gegner.

Als Nächstes soll bei gleichartigen Eckbällen der erste Kontakt von erfolgreichen und abgewehrten Flanken verglichen werden. Dafür sind der Zeitpunkt der ersten erreichbaren Flugbahn, die Position des Torhüters und der Antritt des nächsten Feldspielers relevant. Bei schwachen Teams bleibt die Entstehung eigenständiger Abschlusschancen im laufenden Spiel zu prüfen. Die Mustergrenze und alle anderen Zielwerte bleiben unverändert.
