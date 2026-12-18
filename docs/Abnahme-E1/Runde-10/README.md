# 4L · Flanken verfolgen und Schüsse ausführen

**Paket 4 bleibt gesperrt.** 61 von 73 Kriterien sind erfüllt, fünf mehr als in 4K. Elf sind verfehlt. Die menschliche Sichtprüfung ist offen. In fünf der 36 Team-Saisons überschreitet mindestens ein Angriffsmuster die Grenze von 15 %. Der höchste Anteil liegt bei 4 von 13 Toren oder 30,77 %. Zusätzliche Partien ändern die Werte dieser abgeschlossenen Saisons nicht. Deshalb blieb es bei der Entwicklungsmessung. Die Freigabe über mindestens 10 000 Partien nach Kapitel 11.9 steht aus.

[4K](Basis.md) · [4L](Kandidat.md) · [Vergleich](Vergleich.md) · [24 Tore im Debugger](Tore-4L.md)

## Was bei den Ecken passiert

In 22 Partien fallen 24 Treffer aus sechs Mustern über der Grenze. Drei dieser Muster enden mit einem Kopfball nach einer Ecke. Je ein weiteres entsteht aus dem Spiel, einem Strafstoss und einem direkten Freistoss. Das [Prüfverfahren](../../MESSPROTOKOLL-E1.md) bleibt unverändert. Die Zonen 0 und 2 beziehen sich auf die Feldkoordinaten. Nach dem Seitenwechsel liegt dieselbe Zone auf dem anderen Flügel der angreifenden Mannschaft.

| Serie | Team | Ausgangslage und Abschluss | Tore | Anteil |
|---:|---:|---|---:|---:|
| 1 | 1 | Ecke aus Zone 0, Kopfball | 7/34 | 20,59 % |
| 2 | 2 | Ecke aus Zone 2, Kopfball | 3/16 | 18,75 % |
| 2 | 3 | Ecke aus Zone 2, Kopfball | 4/13 | 30,77 % |
| 2 | 3 | Aus dem Spiel, zentral, Innenseite | 3/13 | 23,08 % |
| 3 | 2 | Strafstoss, Innenseite | 3/18 | 16,67 % |
| 3 | 4 | Direkter Freistoss, Vollspann | 4/21 | 19,05 % |

**Im Debugger nachspielen.** Im Menü «Football Legacy → ME-82» die ganze Partie wählen. Startwert 207, Heim-ID 3, Gast-ID 9 und Zielschritt 35 604 eingeben. Nach «Neu starten» die Ecke in Schritt 35 684, den Kopfball in 35 716 und den Übertritt über die Torlinie in 35 731 verfolgen. Die übrigen drei Treffer dieses Musters fallen bei den Startwerten 259, 266 und 280.

### Kontrollversuch zur Blickrichtung

Bei einer gegnerischen Hereingabe orientiert sich der Verteidiger im eigenen Strafraum an der zuletzt beobachteten Bewegung von Ball und Gegenspieler. Ein gemeinsamer Blick soll beide im Sichtfeld halten. Die Entscheidung verwendet nur gespeicherte Beobachtungen. Die neue Sichtung muss anschliessend den normalen Sichttest bestehen.

Um den Effekt zu trennen, setzte die Gegenprobe bei den 14 auffälligen Kopfballtoren nach Ecken aus [4K](../Runde-9/README.md) an. Die 527 protokollierten Ausgangsschritte und 14 Ausgangsverläufe stimmen mit der Referenz überein. Erst nach dem Eckpass wechselt die Blickregel. Der Vergleich endet beim ursprünglichen Kopfball oder beim früheren Erstkontakt in der Variante.

Bei Startwert 335 sah Verteidiger 534 den Angreifer 493 ursprünglich zuletzt in Schritt 88 863. Im Versuch sah er ihn auch in 88 874, 88 885 und 88 896. Beim Kopfball schrumpfte der Positionsfehler von 7,298 auf 0,194 m und der Abstand zum Ball von 6,116 auf 2,134 m. Der Verteidiger kam dennoch nicht an den Ball. In beiden Varianten fiel das Tor in Schritt 88 908. Die Werte gelten nur für den isolierten Versuch mit der alten Ausgangslage.

Über alle 14 Fälle sank der Median des Positionsfehlers von 4,382 auf 1,328 m. Acht Kopfbälle erfolgten im selben Schritt, sechs davon führten wieder zu Toren. Die Fälle wurden wegen ihrer ursprünglichen Torerfolge ausgewählt. Sie eignen sich für den Vergleich der Laufwege, eine allgemeine Torquote lässt sich daraus nicht ableiten.

### Gegenprobe mit allen 396 Ligaspielen

Für einen direkten Kopfballversuch muss die ursprüngliche Eckflanke bis zum Kontakt unterwegs sein. Die letzte Berührung, Aktion und Flugzeit werden geprüft. Die Musterstatistik erfasst auch weitere Kontakte im selben Angriff. In 4L zählen daher vier weitere Tore zum Eckballmuster mit Kopfballabschluss.

| Beobachtung | 4K | 4L |
|---|---:|---:|
| Ausgeführte Ecken | 3 503 | 3 585 |
| Direkte Kopfballversuche | 725 | 767 |
| Daraus erzielte Tore | 108 | 111 |
| Versuche mit Luftduell | 204 | 210 |
| Ursprüngliches Gegenüber deckt den Schützen und hat ihn seit der Ecke gesehen | 449 | 390 |
| Davon letzte Sichtung im ersten Schritt nach der Ecke | 196 | 63 |
| Davon spätere Sichtung | 253 | 327 |
| Median des Positionsfehlers bei den zugeordneten Verteidigern | 1,885 m | 0,985 m |

Die Verteidiger verfügen häufiger über eine neuere Beobachtung. Die Zahl der direkten Kopfballtore bleibt hoch. Eine direkte Kopfabwehr ins eigene Toraus ging 884 ausgeführten Ecken voraus. Daraus entstanden 177 direkte Kopfballabschlüsse und 23 Treffer. Von den 14 betroffenen Kopfballtoren über der Mustergrenze fallen nur zwei nach einer solchen Abwehr. In 13 der 14 Fälle gab es beim Abschluss kein Luftduell.

### Weshalb die Entfernung zum Eckpunkt wichtig ist

617 der 767 direkten Kopfballabschlüsse und 72 der 111 Tore stammen vom Angriffsplatz 6. Die Platznummer ist der ab null gezählte Index in der Aufstellung. Bei normalen Eckpositionen liegt dieser Platz 24,351 m vom Ball entfernt, Platz 7 liegt 29,978 m entfernt. Das Spiel prüft die Flugbahn für den Abfanglauf nur unter 26 m.

In einer isolierten Probe standen die Spieler beim Eckstoss an ihren vorgesehenen Positionen. Bei sonst identischer Hereingabe änderte sich die Startposition des Spielers auf Platz 6 um einen Millimeter. Eine separate Abfrage der Flugbahn ergab in allen 1 920 Paaren dieselbe positive Ankunftszeit. Trotzdem unterschied sich das angeforderte Lauftempo bei der ersten Entscheidung in jedem Paar.

| Abstand zum Ball | Angefordertes Tempo im Median | Direkte Kopfballabschlüsse des Angriffs |
|---|---:|---:|
| 25 999 mm | 387 mm je Schritt | 481/1 920 |
| 26 000 mm | 120 mm je Schritt | 249/1 920 |

Bei einem Tausch der Startorte von Platz 6 und 7 wechselte auch die Verteilung der Kopfballabschlüsse. Zuvor kamen 402 von Platz 6 und 25 von Platz 7, nach dem Tausch 38 und 371. Zwei Messläufe mit je 13 440 kurzen Szenen und 467 056 Schritten ergaben bytegleiche Daten. Die Probe endet beim Erstkontakt, bei einer Unterbrechung oder nach 60 Schritten. Sie belegt den Sprung in der Laufentscheidung. Nachfolgende Reaktionen und Zufallsziehungen können abweichen. Eine Wirkung auf die Saisontore muss separat geprüft werden.

## Drei Ligaserien mit identischen Eingaben

Die zwölf Vereine der ersten Schweizer Liga spielten dreimal eine Hin- und Rückrunde. Pro Fassung sind das 396 identische Paarungen mit Startwerten 42 bis 437. Der Zwischenstand enthielt die ersten kombinierten Änderungen. Danach wurden die Grenzen bei Passzielen, sehr schwachen Schüssen und der Warteposition des Torhüters nachgeprüft. Die Taktiksuche des Zwischenstands wurde abgebrochen. Für 4L zählt ausschliesslich der Stand `011c179`.

| Messgrösse | 4K | Zwischenstand | 4L |
|---|---:|---:|---:|
| Tore | 991 | 929 | 924 |
| Tore je Spiel | 2,503 | 2,346 | 2,333 |
| Heimsiege | 139 | 160 | 163 |
| Schüsse | 10 152 | 9 954 | 9 930 |
| Aus dem Strafraum | 5 080 | 4 977 | 4 978 |
| Strafraumanteil | 50,04 % | 50,00 % | 50,13 % |
| Schüsse aufs Tor | 3 202 | 3 014 | 3 032 |
| Verwertete Strafstösse | 54/65 | 49/64 | 54/70 |
| Ecken | 3 536 | 3 618 | 3 617 |
| Team-Saisons über 15 % | 7 | 4 | 5 |
| Höchster Anteil | 27,78 % | 28,57 % | 30,77 % |

**Spielort.** Mit 163 Heimsiegen, 105 Unentschieden und 128 Auswärtssiegen liegen die Quoten bei 41,16 %, 26,52 % und 32,32 %. Für die Heimsiege gilt ein Minimum von 42 %. Von den 139 früheren Heimsiegen blieben 74 bestehen, 65 fielen weg und 89 kamen hinzu. Die Heimteams erzielten 504 Tore bei 564,878 erwarteten Toren, die Gäste 420 bei 484,429. An den Heimregeln wurde nichts geändert. Der Vergleich der kombinierten Änderungen erlaubt keine Zuschreibung an eine einzelne Ursache.

**Tore und Chancen.** Fünfundfünfzig der 924 Tore haben keinen zugeordneten Schuss. In 16 dieser Fälle berührte die Gegenseite den Ball zuletzt. Für jeden Fall wurden Verlauf und vollständiger Torlinienübertritt einzeln nachgerechnet. Die restlichen 869 Tore sind einem Schuss zugeordnet. 30,53 % der Schüsse gingen aufs Tor. Der Zielbereich beginnt bei 32 %.

### Stärkekurve

Die 500 Zusatzpartien dienen ausschliesslich der Stärkeprüfung. Pro Gruppe spielen 50 Paarungen mit vertauschtem Heimrecht je zweimal. Die zwölf Ligapartien zwischen gleich starken Teams gehen in keine Stärkegruppe ein. Paarungen, Spielstärken und Startwerte stimmen mit 4K überein.

| Stärkedifferenz | Stärkeres Team gewinnt in der Liga | Zusatzspiele | Beide zusammen | Siegquote |
|---|---:|---:|---:|---:|
| 1–5 | 16/48 | 46/100 | 62/148 | 41,89 % |
| 6–10 | 62/138 | 34/100 | 96/238 | 40,34 % |
| 11–20 | 58/102 | 59/100 | 117/202 | 57,92 % |
| 21–35 | 58/84 | 68/100 | 126/184 | 68,48 % |
| Über 35 | 11/12 | 93/100 | 104/112 | 92,86 % |

Von der ersten zur zweiten Gruppe sinkt die kombinierte Quote um 1,56 Prozentpunkte. In den Ligaspielen steigt sie, in der Zusatzprobe sinkt sie. In beiden Gruppen trat die stärkere Mannschaft gleich häufig daheim und auswärts an. Die gemeinsame Reihe verfehlt das Kriterium der stetig steigenden Siegquote.

## Regeln und Tests

- **ME-12 und ME-33.** Die Passentscheidung bewertet die Gefahr am vorgesehenen Annahmeort. Auch das Abfangrisiko verwendet das begrenzte Ziel im Feld. Zehn von zwölf Tests zur Raumwahl und alle sechs Tests zur Spielfeldgrenze zeigten den jeweiligen Fehler vor der Korrektur.
- **ME-14, ME-30 und ME-32.** Ein seitlicher Fehler von 0,5 erhöhte den horizontalen Betrag des Schussimpulses bei gleicher Schärfe um rund 11,8 %. Alle fünf neuen Tests schlugen zunächst fehl. Die Richtung wird nun nach der Abweichung normiert. Die isolierte Korrektur senkte Szene 4 von 13/100 auf 11/100 und verfehlte die Mindestzahl 12. Ein sehr schwacher Kontakt kann den Impuls nicht mehr umkehren.
- **Vollspann aus dem Spiel.** Als Modellannahme fliesst die Bewegung des Schützen entlang der Schussrichtung in den Impuls ein. Bei gleicher Laufgeschwindigkeit und identischen Zufallsfolgen ergaben sich je 256 Versuche pro Richtung. Das horizontale Tempo betrug im Mittel vorwärts 1 577,26, schräg 1 507,18 und rückwärts 1 215,63 mm je Schritt. Ein ruhender Freistoss verwendet keinen vorigen Anlauf.
- **ME-50 und ME-52.** In 4K unterschritt ein Mitspieler bei 60 von 65 Strafstössen den Mindestabstand. Er stand 8,944 m vom Punkt entfernt. In 4L waren alle 1 397 geprüften Wartepositionen bei 70 Strafstössen zulässig. Der kleinste Abstand betrug 9,541 m. Die Prüfung kontrolliert auch die Position hinter dem Punkt und ausserhalb des Strafraums. Schütze und gegnerischer Torhüter sind von dieser Warteprüfung ausgenommen.
- **ME-81.** Alle 30 Szenen bestanden je 100 Versuche ab 42 und je 500 ab 2242. Auch die ersten 100 der zweiten Reihe bestanden. Szene 4 erreichte 14/100 und 86/500, Szene 9 erreichte 5/100 und 33/500. Die Teilmenge ab 2242 ergab jeweils 15/100 und 3/100.
- **ME-04 und ME-82.** Die 396 Ligapartien haben in beiden Modi und in der unabhängigen Nachrechnung identische Verlaufssummen. Die Wiedergabe erreichte alle 200 gezogenen Zielschritte aus 157 verschiedenen Spielen. Die technische Prüfung erteilt keine menschliche Bewertung. Die 200 Sichtungen, der Editorlauf und der Gerätevergleich auf dem Mac bleiben offen.

## Taktik, Attribute und Abnahme

Alle 51 Attribute und neun Anweisungen zeigten bei jeweils 100 Durchgängen die verlangte Wirkung. Die 27 Taktikvarianten spielten je 100 Partien. Die höchste Siegquote betrug 46 %. Bei 100 Pressingpaaren stieg die mittlere Höhe des Ballgewinns von 42,87 auf 47,23 m, die Zahl gegnerischer Abseitsstellungen von 1,90 auf 2,61 und der Raum hinter der Abwehr von 28,96 auf 32,49 m.

Neben der Grösse der Stichprobe, den Tormustern und der Stärkekurve verfehlt 4L acht Zielwerte. Es fallen zu wenige Tore, die Heimsiegquote liegt zu tief und die Anteile der Schüsse aufs Tor und aus dem Strafraum sind zu klein. Auch Fouls, gelbe und rote Karten sowie Strafstösse liegen unter dem Ziel. Alle Einzelwerte stehen im [Laborbericht](Kandidat.md).

Auszug aus der Ausgabe des frisch entpackten Projekts und des Match-Labors unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Test Run Successful.
Total tests: 1063
     Passed: 1063
 Total time: 1.3539 Minutes
Bericht/report.md · 396 Partien je Modus · 61/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 511 s
```

## Separater Flankenversuch · verworfen

Die vier neuen Testfälle für die 26-Meter-Grenze schlugen zunächst auf beiden Tor- und Eckseiten fehl. Bei derselben Flanke sah der Spieler in beiden Situationen einen erreichbaren Kontakt nach 31 Schritten. Sein angefordertes Tempo fiel mit einem Millimeter mehr Abstand von 403 auf 120 mm je Schritt.

Der erste Versuch liess auch die Verteidiger eine weit entfernte Hereingabe früh abfangen. Zwei bestehende Deckungstests scheiterten. Daraufhin prüften nur noch die Angreifer eine gerade sichtbare eigene Flanke auch aus grösserer Entfernung. Die Deckungsregeln blieben unverändert. Jetzt bestanden alle 193 gezielten Tests und alle 30 Szenen. Aus der separaten Projektkopie bestanden 1 067 von 1 067 Tests, ebenso bei der Wiederholung mit den exakten Bibliotheken aus der Messung. Bei der rechten Ecke in Szene 25 sank die Zahl der Erfolge von 39 auf 34 je 100 Versuche.

| Messung | 4L | Versuch mit Angreifern |
|---|---:|---:|
| Unterschiedliches Lauftempo bei 1 920 Paaren | 1 920 | 40 |
| Median der absoluten Tempodifferenz, mm je Schritt | 267 | 0 |
| Kopfballabschlüsse bei 25 999 / 26 000 mm | 481 / 249 | 419 / 420 |
| Tore in 396 Ligapartien | 924 | 859 |
| Torlose Partien | 8,84 % | 13,13 % |
| Anteil der Kopfballtore | 19,70 % | 22,93 % |
| Team-Saisons über der Mustergrenze | 5 | 10 |
| Höchster Anteil | 30,77 % | 33,33 % |

Die verbleibenden 40 Tempodifferenzen betragen je 1 mm pro Schritt bei identischem Ziel. Sie folgen aus der ganzzahligen Begrenzung auf einen Sechstel des Restwegs. In 82 anderen Paaren unterscheiden sich die Laufziele. In Liga und Stärkeprobe waren die Eingaben gegenüber 4L identisch. Alle 396 Partien im Versuch hatten in Voll- und Schnelllauf denselben Verlauf. Für Team 2 fielen in der dritten Serie nur drei Saisontore aus 129 Schüssen bei 12,489 erwarteten Toren. Jedes dieser drei unterschiedlichen Muster erreicht bereits 33,33 %.

**Entscheid.** Der Versuch bleibt ausserhalb von 4L. Sein besseres Verhalten in der Einzelszene genügt für die Übernahme nach ME-83 nicht. Die Mustergrenze ist in abgeschlossenen Serien verletzt. Für diese Variante wurden keine zusätzlichen Taktik- und Pressingreihen gestartet. Als Nächstes sind die Entscheidungen bei knappen Torchancen schwächerer Teams zu prüfen. In 4L gingen aus 4 952 Schüssen ausserhalb des Strafraums nur 120 Tore hervor. Zu untersuchen ist, wann sich trotz eines erreichbaren besseren Abschlussorts ein Distanzschuss durchsetzt.
