# 4U · Der erste Kontakt nach einer Ecke

**Paket 4 bleibt gesperrt.** 4U erfüllt 59 von 73 Kriterien, 4T erfüllte 60. Der Kopfballanteil liegt jetzt in beiden Messreihen zwischen 14 und 20 %. Die Torzahl fällt jedoch auf 2,30 pro Partie. In der Hauptmessung fehlen 121 Tore zur Untergrenze von 2,6. Besonders auffällig ist, wie oft der Torhüter im besetzten Torraum vor den Feldspielern an den Ball kommt.

[Stand 4T](Basis.md) · [Stand 4U](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [42 Tore der Hauptmessung](Tore-4U.md) · [48 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

## Drei Ausschnitte für den 2D-Debugger

In Unity mit 4U unter **Football Legacy → ME-82** die ganze Partie wählen. Die ersten vier Werte eintragen, «Neu starten» und dann «Abspielen» oder «Einzelschritt» wählen. Ein Schritt dauert 50 ms. Für den ersten Vergleich gelten dieselben Eingaben auch in 4T.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Beobachtung in 4U |
| ---: | ---: | ---: | ---: | --- |
| 68 | 7 | 3 | 7589 | Ecke bei 7669. Torhüter 109 erreicht den Ball bei 7715. In 4T erzielte Spieler 343 mit dem Kopfball bei 7716 ein Tor. |
| 129 | 7 | 1 | 36641 | Spieler 342 sieht den laufenden Torhüter bei 36721. Er schlenzt bei 36730 in die freiere Ecke. Tor bei 36735. |
| 319 | 4 | 2 | 102690 | Zweiter direkter Freistosstreffer von Team 2 in dieser Partie. Vollspann bei 102770, Tor bei 102798. Der erste Freistoss beginnt bei 1557. |

## Was die beiden Messungen zeigen

Jede Spalte umfasst 396 Ligapartien mit zwölf erfundenen Mannschaften in drei Saisons. Die Hauptmessung beginnt bei Startwert 42, die Gegenprobe bei 1042. Zwischen 4T und 4U stimmen die jeweiligen Eingaben und Stärken überein. Innerhalb jedes Builds liefern Vollsimulation und schnelle Ausführung für sämtliche Paarungen identische Ergebnisse und SHA-256-Verläufe. Die Abnahme verwendet die ungerundeten Werte.

| Kennzahl | 4T ab 42 | 4U ab 42 | 4T ab 1042 | 4U ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 979 | 909 | 1 003 | 912 |
| Tore je Partie | 2,472 | 2,295 | 2,533 | 2,303 |
| Heimsiege / Remis / Auswärtssiege | 164 / 95 / 137 | 168 / 87 / 141 | 158 / 122 / 116 | 145 / 108 / 143 |
| Torlose Spiele | 30 | 35 | 33 | 43 |
| Schüsse / davon aufs Tor | 9 050 / 3 057 | 8 671 / 2 868 | 8 929 / 3 027 | 8 751 / 2 857 |
| Abschlüsse aus dem Strafraum | 4 917 | 4 475 | 4 812 | 4 561 |
| Kopfballtore | 225 | 163 | 200 | 152 |
| Anteil Kopfballtore | 22,98 % | 17,93 % | 19,94 % | 16,67 % |
| Tore nach Ecken / davon per Kopf | 172 / 150 | 96 / 94 | 142 / 122 | 107 / 95 |
| Tore nach Standards inkl. Strafstössen | 297 | 221 | 287 | 236 |
| Strafstösse verwandelt / ausgeführt | 73 / 88 | 69 / 81 | 80 / 99 | 60 / 80 |
| Team-Saisons über der Mustergrenze von 36 | 9 | 11 | 10 | 11 |
| Gruppen über 15 % / Tore darin | 9 / 41 | 15 / 42 | 15 / 40 | 14 / 48 |

In der Hauptmessung gibt es 76 Tore weniger nach Ecken und sechs mehr aus allen übrigen Angriffen zusammen. In der Gegenprobe fallen nach Ecken 35 Tore weniger und aus allen übrigen Angriffen 56 weniger. Die neuen Werte beim Kopfball sind in beiden Reihen günstig. Bei der Entstehung anderer Tore gehen die Reihen auseinander.

## Torraum und erster Kontakt

In 4T erhielt der Torhüter bei einer Ecke zunächst ein Laufziel nahe der Grundlinie. Die vorherige Berechnung erlaubte den gezielten Anlauf auf den sinkenden Ball erst in den letzten 14 Schritten. In 4U hält der Torhüter bei einer vom Tor weg geschlagenen hohen Flanke zunächst seine Tiefe. Danach schätzt er die Flugbahn aus seiner Beobachtung. Für den Anlauf im Torraum prüft er bis zu 46 Schritte mit demselben Bewegungsmodell wie im Spiel. Die eigentliche Parade wird weiterhin im jeweiligen Ballabschnitt berechnet.

**Beispiel aus Partie 68.** Zehn Schritte nach der Ausführung steht der Torhüter in 4U weiterhin 2,20 m vor dem Tor. In 4T ist er schon auf 1,43 m zurückgelaufen. Bei der ersten Berührung in 4U beträgt sein horizontaler Abstand zum freien Endpunkt des Balls 83 mm. Beim Kopfball einen Schritt später in 4T waren es 4,718 m.

| Erste Berührung nach einer Ecke | 4T | 4U |
| --- | ---: | ---: |
| Ecken zugesprochen / ausgeführt | 3 364 / 3 324 | 3 078 / 3 042 |
| Ende eines Spielabschnitts vor dem Kontakt | 2 | 3 |
| Ausgewertete erste Kontakte | 3 322 | 3 039 |
| Torhüter / verteidigender Feldspieler / Angreifer | 33 / 2 061 / 1 228 | 704 / 1 523 / 812 |
| Direkte Kopfballabschlüsse / Tore daraus | 701 / 147 | 480 / 89 |
| Erste Kontakte im Torraum | 886 | 825 |
| Davon Torhüter zuerst | 33 (3,72 %) | 702 (85,09 %) |
| Davon Angreifer zuerst | 332 | 52 |
| Direkte Kopfballtore im Torraum | 62 | 9 |
| Direkte Kopfballtore ausserhalb | 85 | 80 |
| Nächste Spielfortsetzung ebenfalls Ecke | 1 076 | 828 |
| Davon direkt nach Kopfabwehr zur eigenen Grundlinie | 740 | 543 |

Der Torraum reicht bis 5,50 m vor die Linie und seitlich bis 9,16 m ab der Tormitte. Gemessen wird der freie Endpunkt des Balls im Kontaktschritt. Eine Parade kann bereits auf dem Weg zu diesem Punkt stattfinden. Die Zahl der direkten Kopfballtore umfasst nur den ersten Kontakt. Bei allen Toren nach Ecken zählen auch spätere Abschlüsse derselben Angriffsphase.

**Offener Befund bei umkämpften Bällen.** Bei 426 der 702 Torhüterkontakte im Torraum ist mindestens ein Feldspieler höchstens einen Meter vom freien Endpunkt entfernt. Bei 185 steht dort ein Angreifer, in 35 dieser Fälle liegt die Ballhöhe bei höchstens 2,30 m. Der Abstand allein belegt keinen möglichen Kopfball. Die Simulation prüft eine mögliche Torhüterparade entlang des Ballwegs vor dem Kopfball am Schrittende. Als Nächstes ist zu prüfen, wer innerhalb desselben Schritts mit seiner tatsächlichen Reichweite zuerst an den Ball kommt. Für den Torhüteranteil gibt die PRD keine eigene Quote vor.

Von den 286 fehlenden Eckenzuteilungen gegenüber 4T entfallen rechnerisch 248 auf die Differenz bei Folgeecken. Eine Folgeecke bezeichnet hier jede Ecke, die unmittelbar als nächste Spielfortsetzung auf eine Ecke folgt. 197 der 248 entfallen auf die Untergruppe direkt nach Kopfabwehr zur eigenen Linie.

### Vergleich gleicher Flugbahnen

- **Mit allen Spielern.** 526 Ecken haben in beiden Builds gleiche Startwerte, Teams, Ausführungszeitpunkte, normierte Flugbahnen bis zum ersten Eingriff und erfasste Torhüter-Ausgangswerte. 123-mal kommt jetzt der Torhüter vor einem Feldspieler an den Ball. 91 dieser Kontakte gehörten in 4T der Abwehr und 32 dem Angriff. Fünf davon führten in 4T unmittelbar zu Kopfballtoren.
- **Torhüter allein.** Für die 3 322 Ecken aus 4T mit Kontakt wurde die normierte Flugbahn mit dem Torhüter seines Vereins im Ausgangszustand bis höchstens zum ursprünglichen Kontaktschritt durchgespielt. Ohne andere Spieler gelang der Zugriff in 4T 58-mal, nach der neuen Flugberechnung 608-mal und mit der geänderten Ausgangsposition und Blickführung 849-mal. In 4U fing der Torhüter 647 Bälle und wehrte 202 ab. Bei 32 der ursprünglichen 147 direkten Kopfballtore erreichte er den Ball früher, bei 21 im gleichen Schritt. Das ist eine isolierte Bewegungsprobe. Die Ergebnisse zählen nicht als zusätzliche Ligaspiele.

## Schusswahl bei sichtbarem Torhüter

| Stand ab 42 | Tore | Kopfballtore | Schüsse | Im Strafraum | Team-Saisons über 15 % |
| --- | ---: | ---: | ---: | ---: | ---: |
| 4T | 979 | 225 | 9 050 | 4 917 | 9 |
| Mit neuem Anlauf auf hohe Flanken | 940 | 189 | 8 882 | 4 704 | 7 |
| Zusätzlich Ausgangsposition und Blickführung | 883 | 168 | 8 624 | 4 463 | 9 |
| 4U mit Wahl der freieren Torecke | 909 | 163 | 8 671 | 4 475 | 11 |

Bei einem bereits gewählten Schuss im Strafraum schätzt der Schütze die ersten Schritte des gerade beobachteten Torhüters und vergleicht den freien Platz auf beiden Seiten. Nur wenn beide Ziele sichtbar sind und die andere Bahn zugleich weniger verstellt ist, kommt ein Wechsel infrage. Bei 66 cm Torhüterversatz zielte der Schütze in vier Spiegelungen vorher je 8 von 16 Mal und jetzt je 16 von 16 Mal zur freieren Seite.

In 55 von 396 Spielen weicht der Verlauf gegenüber dem letzten Zwischenstand ab. In allen 55 Fällen zeigt die erste abweichende aufgezeichnete Schussentscheidung bei sonst gleichen erfassten Werten auf die andere Seite. Bei 26 Paaren schiesst derselbe Spieler in beiden Fassungen zum gleichen Zeitpunkt, spätestens zehn Schritte nach der Entscheidung. In 25 Paaren stimmt auch der Ballort überein. Die Schussart kann sich mit dem Ziel ändern. Im Zwischenstand gingen 13 der 26 Schüsse aufs Tor und zwei ins Tor. In 4U gingen 14 aufs Tor und 13 ins Tor. Für die übrigen 29 Fälle lässt sich dieser direkte Vergleich nicht ziehen. Die Stichprobe umfasst gezielt geänderte Entscheidungen.

## Was die Freigabe verhindert

| Kriterium der Hauptmessung | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10 000 |
| Tore je Partie | 2,295455 | 2,6–3 |
| Unentschieden | 21,969697 % | 23–27 % |
| Auswärtssiege | 35,606061 % | 28–33 % |
| Schüsse je Team | 10,948232 | 11–14 |
| Fouls je Team | 9,792929 | 10–13 |
| Ecken je Team | 3,886364 | 4,5–5,5 |
| Strafstösse je Partie | 0,204545 | 0,25–0,35 |
| Schüsse aus dem Strafraum | 51,608811 % | 55–65 % |
| Standardtore inkl. Strafstösse | 24,312431 % | 25–32 % |
| Verwandelte Strafstösse | 85,185185 % | 74–80 % |
| Häufigstes Muster je Team und Saison | 33,333333 % | 0–15 % |
| Stärkeunterschied >35 · Siegquote | 88,392857 % | 90–100 % |

In beiden Messreihen überschreiten elf von 36 Team-Saisons die Grenze für wiederkehrende Angriffsmuster. In der Hauptmessung erzielt Team 2 in Saison 3 drei von neun Toren mit demselben Vollspann-Freistossmuster. In Saison 2 der Gegenprobe sind es drei von elf. In der Hauptmessung betreffen die Überschreitungen 42 Treffer in 36 Spielen. Alle 297 zugehörigen Ereignisse ohne Lauf- und Spielfortsetzungseinträge sind im Prüfarchiv enthalten. Die Gegenprobe enthält 48 Treffer in 45 Spielen. Weitere Saisons können eine bereits festgestellte Überschreitung pro Team und Saison nicht ausgleichen. Die Vorgaben bleiben unverändert.

## Nachweise

- Die vollständige Abnahme über mindestens 10 000 Ligaspiele steht aus. Die 500 zusätzlichen Stärkespiele dienen nur der Stärkekurve. Bei mehr als 35 Punkten Stärkeunterschied gewinnt die stärkere Mannschaft 99 von 112 Partien.
- 34 neue Testfälle. 1 441 von 1 441 .NET-Tests bestanden im Prüfbuild, im Git-Hook und aus dem entpackten Projekt. Die strikte Unity-Projektprüfung meldet bei 233 Dateien keine Fehler oder Warnungen. Alle aktuellen Messungen stammen von Linux x64. Der Unity-Editor und der Mac wurden für 4U nicht geprüft.
- Alle 30 Szenen bestehen mit 100 Startwerten ab 42 und 500 ab 2242. Die Teilkontrolle mit den ersten 100 ab 2242 zählt zur zweiten Serie.
- Die automatische Wiedergabe erreichte 200 Zielschritte in 157 verschiedenen Partien mit 373 Toren ohne Abweichung. Alle 200 menschlichen Bewertungen sind offen.
- 51 Attribute, neun Anweisungen und 100 Pressingpaare wurden überprüft. Die höchste Siegquote von 27 Taktiken mit je 100 Spielen beträgt 47 %.
