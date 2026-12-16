# Paket 4 · Ballannahme und Kopfballreaktion

**4F ist ein Entwicklungsstand. Die Abnahme bleibt gesperrt.** Bei denselben 396 Paarungen lagen in [4D](Basis.md) 13 von 36 Team-Saisons über der Mustergrenze, in [4E](Zwischenstand.md) sechs und in [4F](Kandidat.md) sieben. Der höchste Anteil ist auf 28,57 % gestiegen. Zulässig sind höchstens 15 % in jeder einzelnen Team-Saison. Auch die Heim- und Auswärtssiegquoten liegen in den drei Serien ausserhalb der Zielbereiche.

[Vergleich 4D mit 4E](Vergleich-4D-4E.md) · [Vergleich 4E mit 4F](Vergleich-4E-4F.md) · [Alle betroffenen Tore in 4F](Tore-4F.md)

## Was sich im Spiel geändert hat

- In 4D verlor Spieler 221 in der Partie mit Startwert 424 nach der Annahme den Ball beim Aufdrehen. 4E berücksichtigt beim nächsten Schritt sowohl die freie Ballbewegung als auch das beabsichtigte Laufziel. Beschleunigung und Höchstgeschwindigkeit begrenzen die Korrektur. Beim Klären und Anlaufen zählt, wann der Spieler seinen Gegner zuletzt gesehen hat.
- Nach einem Zweikampf können unbeteiligte Spieler sofort nachsetzen. Ein verfehlter Griff des Torhüters führt im selben Schritt zu keinem zweiten automatischen Fang. Die Reichweite bei der Fussabwehr und die Zeit für einen unbedrängten Sprung werden gesondert geprüft.
- In 4E zeigten die Partien 85 und 59 Kopfballkontakte schon 50 bzw. 150 ms nach der Klärung, in 707 bzw. 756 mm horizontalem Abstand. Die Prüfung der Reaktionszeit und Sicht fehlte ab 1,10 m Ballhöhe. In 4F gilt sie auch bei hohen Zuspielen. Ein körpernaher Kontakt bleibt möglich. Tests decken beide Spielrichtungen, die sichtbare und die ungesehene Flugbahn sowie vorbereitete und überraschende Flanken ab.

## Gleiche Spielpläne, unterschiedliche Verläufe

Alle drei Stände verwenden die Startwerte 42 bis 437, dieselben Teams und dieselben [Messregeln](../../MESSPROTOKOLL-E1.md). Die erste Schweizer Liga spielt je Serie 132 Partien. Jedes Team bestreitet 22 Spiele. Jede Zahl in der Tabelle gilt für einen einzigen Modus des betreffenden Builds. Voll- und Schnelllauf ergaben jeweils identische Spielstände und Verlaufshashes. Zwischen je zwei aufeinanderfolgenden Builds änderten sich alle 396 Verläufe. Unterschiede zwischen den Serien belegen keinen ursächlichen Effekt eines einzelnen Eingriffs.

| Messgrösse | 4D · 18db5fd | 4E · 81241bc | 4F · 13273b1 | Ziel |
| --- | ---: | ---: | ---: | ---: |
| Ligapartien je Modus | 396 | 396 | 396 | ≥ 10 000 |
| Tore | 1 131 | 1 092 | 1 114 | |
| Tore pro Partie | 2,856 | 2,758 | 2,813 | 2,6–3,0 |
| Heimsiege | 42,17 % | 39,90 % | 41,16 % | 42–46 % |
| Unentschieden | 25,76 % | 28,28 % | 24,75 % | 23–27 % |
| Auswärtssiege | 32,07 % | 31,82 % | 34,09 % | 28–33 % |
| Rote Karten pro Partie | 0,141 | 0,207 | 0,197 | 0,15–0,25 |
| Strafstösse pro Partie | 0,230 | 0,217 | 0,250 | 0,25–0,35 |
| Partien ohne Tore | 4,04 % | 10,10 % | 6,57 % | 6–9 % |
| Verwandelte Strafstösse | 80,22 % | 82,56 % | 74,75 % | 74–80 % |
| Kopfballtore | 20,07 % | 18,59 % | 15,35 % | 14–20 % |
| Team-Saisons über der Mustergrenze | 13 | 6 | 7 | 0 |
| Höchster Anteil | 25 % | 25 % | 28,57 % | ≤ 15 % |
| Abweichende Verläufe der beiden Modi | 0 | 0 | 0 | 0 |

Die Auswertung rechnet mit ungerundeten Werten. Beispiel aus 4F, Serie 1, Team 4 — fünf von 33 Toren entsprechen rund 15,15 % und verfehlen die Vorgabe. In Serie 2 bestanden alle zwölf Teams diese Prüfung. Eine spätere fehlerfreie Serie kann die früheren Überschreitungen bei denselben Eingaben nicht ausgleichen. Die [10 032 Partien mit 4C](../Runde-3/README.md) zählen ausschliesslich für die damals gemessene Version.

## Klärungen vor Kopfballtoren

Die folgende Teilmenge umfasst schnelle zentrale Angriffe aus dem laufenden Spiel mit höchstens einem Pass und zugeordnetem Schuss. Die letzte Zeile zählt den Abstand zwischen der gegnerischen Klärung und dem erneuten Ballgewinn. Der Torlinienübertritt kann später folgen.

| Teilmenge | 4D | 4E | 4F |
| --- | ---: | ---: | ---: |
| Tore dieser Angriffe | 292 | 187 | 167 |
| Davon Kopfballtore | 67 | 43 | 23 |
| Davon nach gegnerischer Klärung | 65 | 38 | 19 |
| Davon Ballgewinn im nächsten Schritt | 30 | 22 | 5 |

Die [24 Tore aus 4E](Tore-4E.md) und die [35 Tore aus 4F](Tore-4F.md) zu sämtlichen überschrittenen Mustern wurden aus den Eingaben neu simuliert. Bei jedem dieser Tore stimmten der Verlaufshash, Aufbau, Ausgangszone, Dauer und Abschluss. Der Ball überquerte die Linie vollständig. Diese gezielte Untersuchung ist getrennt von den zufälligen Sichtproben.

## Die vier Eckballtore von Team 2

In Serie 1 erzielte Team 2 vier von 14 Toren nach einer Ecke aus Zone 2 mit einem Pass und Abschluss per Innenseite innerhalb von sieben Sekunden. Trotz unterschiedlicher Spieler und Schussorte zählen die vier Treffer zum selben Muster. **Korrektur aus [Runde 5](../Runde-5/README.md).** In der ursprünglichen Auswertung wurde der tatsächliche Ballkontakt als geplantes Passziel gelesen. Die erneute Messung protokolliert das Ziel beim Ausführen der Ecke und den Empfänger bei der Annahme getrennt. Die letzte Spalte misst den Abstand vom Ball beim Schuss zum nächsten gegnerischen Feldspieler.

| Startwert | Zielschritt | Ecke durch ID | Empfänger und Schütze | Tor | Abstand beim Schuss |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 76 | 7 079 | 77 | 78 | 7 222 | 1,148 m |
| 94 | 75 550 | 78 | 77 | 75 699 | 5,320 m |
| 104 | 98 901 | 69 | 76 | 99 051 | 4,811 m |
| 155 | 31 222 | 72 | 78 | 31 366 | 1,007 m |

In den 66 Spielen der drei Serien erhielt Team 2 insgesamt 201 Ecken und führte 200 aus. In Partie 48 endete die Halbzeit bei Schritt 54 000, bevor die bei 53 910 zugesprochene Ecke ausgeführt werden konnte. Aus 28 der 200 Ecken entstand im gezählten Angriff mindestens ein Schuss. In 26 dieser 28 Angriffe kam der letzte Schuss vom tatsächlichen Empfänger. In elf Angriffen war der Schütze zugleich der vorgesehene Zielspieler. Für die vier Tore in der Tabelle waren die Spieler 69, 72, 76 und 69 vorgesehen. Nur bei Startwert 104 traf der ursprünglich anvisierte Spieler. Neun Tore fielen nach Ecken. Bei drei der 28 Abschlüsse war der nächste gegnerische Feldspieler über vier Meter vom Ball entfernt. Zwei davon führten zu den Treffern in den Partien 94 und 104.

**Nächster Prüfpunkt für ME-16.** Bei Startwert 104 stand Verteidiger 434 bei der Ausführung 1,15 m von Angreifer 76 entfernt. In den Schritten 99 001 und 99 041 war ihm Eckenschütze 69 als Gegenspieler zugeordnet. Beim Abschluss in Schritt 99 047 betrug sein Abstand zu 76 gut 6,36 m. Ein anderer Verteidiger war dem Schützen zu diesem Zeitpunkt näher. Zu prüfen ist, ob bei der Übergabe die letzte Sichtung und die Bedrohung im Strafraum ausreichend berücksichtigt werden. Der Verlauf allein belegt die Ursache noch nicht.

## Prüfstand

Die 30 vorab definierten Szenen bestanden in jedem Build mit je 100 Wiederholungen. Pro Stand kamen 500 gesonderte Stärkespiele, 27 Taktikvarianten mit je 100 Partien und 100 Pressingpaare hinzu. Die zusätzlichen Versuche zählen ausschliesslich für ihre jeweilige Messung. Die höchste Siegquote einer Taktik lag bei 52 % in 4D, 56 % in 4E und 52 % in 4F. Alle 51 Attribute, neun Anweisungen und drei Pressingwerte erfüllten die Vorgaben.

4D und 4E erfüllten je 65 von 73 Prüfzeilen. In 4F waren 68 erfüllt, vier verfehlt und eine offen. Zu den vier verfehlten Kriterien zählen die Mindestzahl von 10 000 Ligapartien, die beiden Siegquoten und die Mustergrenze. 163 Heimsiege, 98 Unentschieden und 135 Auswärtssiege ergeben 396 Partien.

### Testausgabe unter Linux

Die beiden Korrekturen ergänzen 45 und 14 Testfälle. Der Release-Lauf mit `bash scripts/test.sh` lieferte für 4F folgenden Auszug.

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111920 Schritte · 32018 Ereignisse · 4:0 · 93A2F0797DCB80B8650267914919C2C1515D3395CC400E4209EF626640862252
Test Run Successful.
Total tests: 758
     Passed: 758
 Total time: 1.2284 Minutes
```

Der Git-Hook und der Test des frisch entpackten Quellstands bestätigten je 758 von 758 Tests. Die Unity-CLI meldete bei 233 Dateien null Fehler und null Warnungen.

### Was offen bleibt

Die technische Wiedergabe der 200 vorab gezogenen Stellen in 4F erreichte jeden Zielschritt. Die Stichprobe umfasst 157 verschiedene Partien mit insgesamt 435 Toren. Alle überprüften Torereignisse zeigen den vollständigen Linienübertritt. Es gibt noch keine menschlichen Bewertungen. Für die Sichtprüfung sind höchstens vier unplausible Szenen von 200 zulässig.

Für 4F fehlen die vollständige Abnahme über mindestens 10 000 Ligapartien, die persönliche Sichtprüfung und der Vergleich auf dem Mac. Der nächste vollständige Lauf mit denselben Startwerten würde die bereits gemessenen Überschreitungen enthalten. Der [Projektstatus](../../STATUS.md) führt Paket 4 als gesperrt. ME-07 und ME-83 gelten unverändert.
