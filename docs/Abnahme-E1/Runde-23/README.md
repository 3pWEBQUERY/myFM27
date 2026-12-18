# 4Y · Neue Entscheidung nach dem Abschirmen

**63 von 73 Kriterien erfüllt, 9 verfehlt, eine Sichtprüfung offen.** Paket 4 bleibt nach ME-07 und ME-83 gesperrt. In 4X waren 59 Kriterien erfüllt. Die folgenden Messungen sind Entwicklungsläufe unter Linux x64 mit .NET 8. Es gelten unverändert die [Messregeln](../../MESSPROTOKOLL-E1.md).

[Stand 4X](Basis.md) · [Stand 4Y](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [31 Tore der Hauptmessung](Tore-4Y.md) · [41 Tore der Gegenprobe](Tore-Gegenprobe.md)

## Drei Stellen zum Nachspielen

Im Unity-Editor «Football Legacy → ME-82» öffnen. Die ganze Partie wählen, Werte übernehmen und «Neu starten» drücken. Am Zielschritt «Einzelschritt» oder «Abspielen» wählen. Die Angaben gelten für 4Y. Ein Schritt entspricht 50 ms.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Beobachtung |
| ---: | ---: | ---: | ---: | --- |
| 42 | 12 | 1 | 31992 | Spieler 24 richtet sein Zuspiel bei 32008 auf einen Punkt 19,47 m entfernt. Zuvor war das Ziel direkt an seinen Füssen. |
| 89 | 3 | 2 | 4010 | Spieler 122 wählt bei 4044 ein Dribbling. Bei 4047 steht er noch am Ball. In 4X schlug er den Ball dort mit einem Zielabstand von 608 mm weg. |
| 249 | 5 | 10 | 98294 | Spieler 235 tritt die Ecke bei 98374. Die Verteidiger 482 und 484 sind bei 98399 beide Spieler 229 zugeteilt. Er köpft bei 98407 und trifft bei 98418. |

Der Laborfall mit Startwert 42 und den Teams 12 und 1 unterscheidet sich von der gemeinsamen .NET- und Unity-Referenz mit den Teams 1 und 2.

## Was sich am Ball ändert

In 4X löste die Zeitgrenze nach drei Sekunden Ballkontrolle eine Klärung aus. Die Aktion verwendete noch das Ziel des Abschirmens. Der Fehler trat 1 465-mal auf und betraf 389 von 396 Partien. 1 308 dieser Situationen lagen im letzten Drittel, alle Ziele weniger als 1,5 m vom Spieler entfernt. Bei 385 Klärungen war der Abstand null.

In 4Y entscheidet der Ballführende nach Ablauf der Zeit anhand seiner aktuellen Wahrnehmung erneut. Die verbleibenden Optionen behalten ihre bisherige Bewertung nach Rolle, Spielstand, Anweisung und Risiko. Für das Halten wird die gleiche Zufallsziehung verbraucht. Ein fälliger Kontakt kann die neue Entscheidung zwischen zwei geplanten Blicken auslösen. Die bisherige Regel für vom Torhüter gefangene Bälle bleibt bestehen.

### Überprüfung an allen 396 regulären Spielverläufen

Bei 1 431 Wechseln aus dem Abschirmen in 383 Partien wurde eine neue Aktion gewählt. 992 Wechsel erfolgten bei fälligem Ballkontakt. 822 davon lagen zwischen den regulären Blicken. Die Zahlen enthalten die Wechsel aus bereits laufendem Abschirmen. Wer nach drei Sekunden zum ersten Mal abschirmen wollte, kann bereits bei einem regulären Blick eine andere Entscheidung treffen. Das zeigt Startwert 89.

| Neue Wahl | Anzahl |
| --- | ---: |
| Dribbling | 651 |
| Pass in den Lauf | 395 |
| Pass in den Fuss | 206 |
| Schuss | 84 |
| Verlagerung | 48 |
| Flanke | 31 |
| Steilpass | 13 |
| Klärung | 3 |

Eine gewählte Aktion muss wegen eines möglichen Zweikampfs oder einer neuen Beobachtung vor der Ausführung nicht zwingend ausgeführt werden. Die gesonderte Erfassung aller ausgeführten Klärungen ergab folgende Werte.

| Ausgeführte Aktion | 4X | 4Y |
| --- | ---: | ---: |
| Klärungen insgesamt | 33 114 | 31 098 |
| Ziel genau am Spieler | 385 | 0 |
| Ziel weniger als 1,5 m entfernt | 1 471 | 5 |
| Unmittelbare Treffer nach einem als Klärung erfassten Pass | 13 | 0 |
| Davon ins eigene Tor | 4 | 0 |

Alle fünf kurzen Zielabstände in 4Y gehören zu Aktionen ohne vorangegangene Dauer der Ballkontrolle. Von 29 tatsächlich ausgeführten Klärungen nach mehr als drei Sekunden Kontrolle hatte keine ein Ziel unter 1,5 m. Die 13 Treffer in 4X waren direkte Folgen der alten Zwangsklärung. In beiden Fassungen kommen weitere Tore nach abgefälschten Bällen vor. Die Zahl aller Tore ohne zugeordneten Schuss sinkt von 48 auf 36. Davon entfallen in 4Y allein 20 auf Flanken mit einem Pass als letztem Kontakt. Diese Tore sind gesondert zu beurteilen.

Bei den 20 Flankentoren handelt es sich um Zuspiele aus dem laufenden Spiel. 18 wurden mindestens 30 m von der Tormitte entfernt getreten. Am weitesten entfernt stand Spieler 549 mit 46,377 m Luftlinie zur Tormitte bei Startwert 229. Der Ball überquerte die Linie 77 Schritte nach dem Abspiel. Die Flugwege und Positionen der Torhüter stehen im Prüfbericht unter `Flanken`. Eine unbeabsichtigt direkt verwandelte Flanke zählt nach einem gültigen Linienübertritt als Tor. Ob der Torhüter die Gefahr jeweils rechtzeitig erkennt, muss noch untersucht werden.

### Dieselben 1 465 Situationen mit beiden Entscheidungen

Für jede alte Zwangsklärung wird der Ausgangsstand 4X bis zum Ende der dritten Sekunde Ballkontrolle wiederholt. Ab dem nächsten Schritt ist im zweiten Lauf die Regel aus 4Y aktiv. Vor dem Wechsel stimmen die Prüfsummen der Bewegungen, Ziele, Ballzustände, Zufallswerte und Ereignisse in allen 1 465 Paaren überein. In der alten Variante muss jeweils der aufgezeichnete Spieler im ursprünglichen Schritt klären. Auch alle 396 vollständigen Verläufe der alten Variante stimmen mit der gespeicherten Ligareihe überein.

Gezählt werden die folgenden zehn Sekunden ab der Umschaltung. Ein gegnerischer Ballgewinn, eine Spielfortsetzung, ein Tor oder das Periodenende beenden die Zählung vorher. Ein Tor für die andere Mannschaft ist aus Sicht des ursprünglichen Ballführenden ein Gegentor. Die Zahlen sind Ergebnisse der einzelnen Ausgangslagen. Frühere Entscheidungen bleiben erhalten, auch wenn der reguläre Lauf mit 4Y zu diesem Zeitpunkt längst anders verläuft.

| Variante | Schüsse | Davon aufs Tor | Tore für die Mannschaft | Gegentore |
| --- | ---: | ---: | ---: | ---: |
| 4X durchgehend | 15 | 6 | 11 | 4 |
| 4Y ab der Zeitgrenze | 351 | 94 | 42 | 0 |

Von den 15 Toren der alten Variante fielen 13 unmittelbar durch die Klärung. Zwei weitere fielen noch im Beobachtungsfenster der Partien 328 und 377. Mit der neuen Regel entscheidet in allen 1 465 Situationen derselbe Spieler spätestens beim bisherigen Klärungsschritt. Am häufigsten wählt er ein Dribbling (798) oder einen Pass in den Lauf (337). Keine erste Wahl ist eine Klärung.

Bei Startwert 89 und Schritt 27662 wurde der Ball von Spieler 78 mit einem Zielabstand von 85 mm geklärt. In 4X ging der Ball bei Schritt 27689 ins Tor. Bei identischer Ausgangslage wählt der Spieler in der Vergleichsrechnung ein Dribbling. Der Gegner erobert den Ball, bevor ein Tor fällt. In der regulären Partie 4Y ändert sich der Ablauf bereits in der ersten Halbzeit. Die Werte aus der Vergleichsrechnung lassen sich deshalb nicht zur Torzahl der Liga addieren.

Die erneute Prüfung aus dem entpackten Quellarchiv ergab bei allen 396 regulären Verläufen und den 32 529 Einträgen zu Entscheidungen und Klärungen bytegleiche Dateien. Zusätzlich wurden die 20 Vergleichsfälle aus den Partien 42, 89, 120, 249, 399 und 437 erneut berechnet und abgeglichen.

## Was die beiden Ligareihen zeigen

Jede Reihe umfasst drei komplette Hin- und Rückrunden mit je 132 Spielen. Innerhalb einer Spalte zählen Voll- und Schnelllauf dieselben Partien genau einmal. Ab 42 wird der Kandidat mit dem vorherigen Stand verglichen. Ab 1042 folgt eine getrennte Gegenprobe ohne zusätzliche Taktik- und Stärketests.

| Kennzahl | 4X ab 42 | 4Y ab 42 | 4X ab 1042 | 4Y ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 956 | 943 | 934 | 979 |
| Tore je Partie | 2,414 | 2,381 | 2,359 | 2,472 |
| Heimsiege / Remis / Auswärtssiege | 150 / 111 / 135 | 173 / 94 / 129 | 156 / 95 / 145 | 168 / 97 / 131 |
| Torlose Partien | 40 | 39 | 41 | 40 |
| Schüsse / davon aufs Tor | 8 761 / 2 928 | 9 140 / 2 926 | 8 784 / 2 904 | 9 035 / 3 015 |
| Schüsse im Strafraum | 4 895 (55,87 %) | 5 060 (55,36 %) | 4 854 (55,26 %) | 5 114 (56,60 %) |
| Kopfballtore | 144 (15,06 %) | 137 (14,53 %) | 157 (16,81 %) | 171 (17,47 %) |
| Ecken | 3 068 | 3 028 | 3 194 | 3 164 |
| Standardtore inkl. Strafstössen | 206 | 208 | 222 | 220 |
| Tore nach Ecken / direkten Freistössen | 86 / 50 | 92 / 46 | 106 / 43 | 111 / 33 |
| Verwandelte / ausgeführte Strafstösse | 70 / 83 | 70 / 86 | 73 / 92 | 76 / 93 |
| Fouls | 7 844 | 7 963 | 7 791 | 7 935 |
| Team-Saisons über 15 % von 36 | 7 | 8 | 11 | 9 |
| Muster über 15 % / Tore daraus | 13 / 31 | 8 / 31 | 13 / 46 | 13 / 41 |
| Grösster Anteil eines Musters | 25,00 % | 33,33 % | 25,00 % | 30,00 % |

In der Hauptreihe erreichen die drei Ergebnisquoten, die Foulzahl und die Siegquote der klaren Favoriten jetzt die Vorgaben. Bei mehr als 35 Stärkepunkten Unterschied gewinnt der Favorit 106 von 112 Partien, zuvor 100. Der Anteil der Tore nach der Pause fällt jedoch von 54,39 % auf 51,11 %. Der Anteil der Schüsse aufs Tor liegt mit 32,013 % knapp über der Untergrenze. Trotz 379 zusätzlicher Schüsse gehen zwei weniger aufs Tor. Im Strafraum steigen die Tore aus Schüssen von 781 auf 795, ausserhalb sinken sie von 127 auf 112.

In der Gegenprobe steigt die Zahl der Tore um 45. In der Hauptreihe sinkt sie um 13. Beide Torschnitte bleiben unter 2,6. Auch die Ergebnisquoten sind noch nicht stabil. 131 Auswärtssiege in der Gegenprobe ergeben 33,081 % bei höchstens 33 %. Am häufigsten wiederholt sich dort bei Team 2 in der dritten Serie der direkte Freistoss mit Vollspann aus dem mittleren Korridor, dreimal bei zehn Toren.

## Fünf Kopfballtore in der zweiten Serie

Team 5 erzielt fünf seiner 15 Tore aus der gleichen Gruppe. Bei 15 Toren sind höchstens zwei identische Muster zulässig. Alle fünf Angriffe beginnen an der Eckfahne bei Y = 0. Sie enthalten jeweils einen Pass und dauern weniger als sieben Sekunden. Die verschiedenen Schützen und Laufwege ändern die festgelegte Zählweise nicht.

| Startwert | Ecke | Eckschütze | Kopfballspieler | Nächster gegnerischer Feldspieler | Abstand beim Kopfball | Spieler in direkter Zuordnung |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 244 | 25030 | 237 | 231 | 377 | 2,694 m | 1 |
| 249 | 19259 | 236 | 229 | 482 | 0,761 m | 1 |
| 249 | 98374 | 235 | 229 | 482 | 3,007 m | 2 |
| 259 | 66289 | 237 | 231 | 114 | 1,358 m | 1 |
| 305 | 67189 | 231 | 229 | 271 | 1,029 m | 2 |

Beim zweiten der beiden Tore in Partie 249 startet Verteidiger 482 in 1,15 m Abstand. Bei Schritt 98390 ist er 697 mm von Spieler 229 entfernt. Bei 98399 sieht er den Ball, seine letzte Sichtung des Stürmers stammt aber aus Schritt 98387. Der Abstand beträgt jetzt 2,404 m. Spieler 484 ist ebenfalls zugeteilt und steht 2,387 m entfernt. Beide planen den nächsten Blick bei 98411. Der Kopfball kommt vier Schritte früher. Die Abstände betragen dann 3,007 und 3,251 m. Die Beobachtung zeigt den zeitlichen Ablauf. Ob eine andere Blickrichtung oder ein geänderter Laufweg den Kopfball regelkonform verhindert hätte, ist offen.

Der erste Kopfball und der letzte Abschluss sind in vier der fünf Fälle derselbe Kontakt. Bei der Ecke in Schritt 19259 der Partie 249 spielt zunächst Spieler 231 den Ball in Schritt 19300 mit dem Kopf weiter. Das Labor zählt den ersten Kopfball als Abschluss. Zwei Schritte später köpft Spieler 229 ins Tor. Die erste Auswertung verglich hier die Deckung zweier verschiedener Spieler. Die korrigierte Prüfung ordnet beide Kontakte separat anhand der Ereignisliste zu. Nach der geltenden Mustervorgabe bleibt es bei einem Pass. Die Tabelle oben bezieht sich jeweils auf den Torschützen.

### Wie häufig reisst die Deckung ab?

Bei 3 028 zugesprochenen und 3 002 ausgeführten Ecken kam es 474-mal beim ersten Kontakt zu einem Kopfballabschluss. 77 dieser Kopfbälle führten zum Tor. In 40 Fällen war der jeweils nächste gegnerische Feldspieler während der Hereingabe dem späteren Kopfballspieler zugeteilt und höchstens einen Meter entfernt. Beim Kopfball betrug der Abstand zum nächsten Feldspieler dann mehr als zwei Meter. Neun dieser 40 Kopfbälle führten zu Toren. Die Grenzabstände dienen der Untersuchung des beobachteten Ablaufs. Sie sind keine neuen Abnahmekriterien.

Die nächste Untersuchung in Paket 4 sollte bei diesen 40 Situationen ansetzen. Zu unterscheiden sind ein Wechsel des Bewachers, ein veraltetes Bild vom Lauf des Stürmers und der tatsächlich erreichbare Weg beim Richtungswechsel. Eine zweite Zuordnung allein belegt keinen Fehler. Bei 153 der 474 Kopfbälle waren mindestens zwei Verteidiger demselben Angreifer zugeordnet. 25 dieser Abschlüsse führten zu einem Tor.

## 9 verfehlte Kriterien

| Kriterium der Hauptmessung | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Tore je Partie | 2,381313 | 2,6–3 |
| Ecken je Team | 3,823232 | 4,5–5,5 |
| Strafstösse je Partie | 0,217172 | 0,25–0,35 |
| Partien ohne Tore | 9,848485 % | 6–9 % |
| Tore in der zweiten Halbzeit | 51,113468 % | 53–57 % |
| Standardtore inkl. Strafstösse | 22,057264 % | 25–32 % |
| Verwandelte Strafstösse | 81,395349 % | 74–80 % |
| Häufigstes Muster je Team und Saison | 33,333333 % | 0–15 % |

Ein zusätzlicher Durchlauf kann den Musteranteil einer bereits abgeschlossenen Saison nicht mehr senken. Für die Freigabe braucht es mindestens 10 000 Partien je Modus mit demselben geeigneten Stand. Keine der beiden Entwicklungsreihen zählt als bestandene Abnahme. Der Vergleich auf dem Mac, die Sichtprüfung von 200 Szenen und der Nachweis der Gerätebudgets stehen aus.

## Nachweise

- **ME-04, ME-10, ME-12, ME-13, QS-01 und QS-02.** Die acht neuen Tests scheiterten mit 4X. Zwei verwenden echte Spielverläufe, sechs spiegeln drei Feldpositionen. Beim ersten Versuch erwarteten die sechs Tests eine neue Wahl bereits bei Schritt 61. Der nächste Kontakt nach Schritt 60 ist bei 68 fällig. Mit dieser Zeitprüfung scheitern alle acht Tests auf dem alten Stand und bestehen auf dem neuen. 65 gezielte Tests und alle 1 543 Tests des Prüfbuilds, des Commits und des entpackten Quellarchivs bestanden. Die gemeinsame Referenzpartie mit den Teams 1 und 2 änderte sich. Vor Aktualisierung der Prüfsumme war dies der einzige Fehlschlag im vollständigen Testlauf. Zwei Berechnungen ergaben je 111 280 Schritte und 32 675 identische Ereignisse in beiden Modi.
- **ME-80 und ME-81.** Alle 30 Szenen liegen bei je 100 Versuchen ab 42 und ab 1042 im Korridor. Auch bei je 100 und 500 Versuchen ab 2242 bestehen alle 30. Die 100 Versuche ab 2242 sind eine Teilmenge der 500. Die 500 gesonderten Stärkespiele sind von den beiden Ligareihen getrennt.
- **ME-05 und Kapitel 11.9.** Die Prüfungen zu allen 51 Attributen, neun Anweisungen und 100 Pressingpaaren bestehen. Bei höherem Pressing steigt die mittlere Ballgewinnhöhe von 41,70 auf 47,10 m. Der Gegner steht 2,61 statt 1,64 Mal pro Partie im Abseits. Hinter der Abwehr bleiben 32,64 statt 28,67 m. Die höchste Zahl an Siegen aus 27 Taktiken zu je 100 Spielen beträgt 46. Erlaubt sind höchstens 60.
- **ME-82.** Alle 200 automatisch ausgewählten Zielschritte aus 157 verschiedenen Partien wurden erreicht und reproduziert. In den 157 Partien fielen 366 Tore. Die technische Wiedergabe umfasst keine menschliche Beurteilung.
- **ME-83.** Gegenüber 4X ändern sich unter gleichen Eingaben 390 von 396 Verläufen in der Hauptreihe und 391 von 396 in der Gegenprobe. Pro Fassung stimmen Voll- und Schnelllauf in allen 792 Partien überein. Die beiden Startwertbereiche bleiben in der Auswertung getrennt.
- **Werkzeuge.** Die strikte Unity-Projektprüfung für 6000.7.0f1 meldete bei 233 Dateien null Fehler und null Warnungen. Die Prüfung erfolgte unter Linux. Im separaten Berichtsarchiv enthält `LESEN.md` die Anleitung zum Nachrechnen. Die Programme für die untersuchten Spielsituationen sind ausschliesslich Teil der Prüfberichte.
