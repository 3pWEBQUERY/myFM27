# 4BS · Wie Verein 5 bei Startwert 56 zum zweiten Abschluss kommt

**Der Stürmer läuft gezielt auf den Torhüter zu, obwohl er den sicher gefangenen Ball sehen kann.** Der Abstand sinkt von 5,118 m beim Fang auf 0,600 m beim Abschlag. In der bisherigen Simulation verhindert Handbesitz den Zweikampf, der Stürmer versucht aber weiterhin, den Ball zu erreichen. Die Korrektur beendet dieses Anlaufen beim nächsten Blick auf den gehaltenen Ball. Sie schiebt keinen Spieler weg und lässt den tatsächlichen Bremsweg bestehen.

## Nachgespielte Partie 4BS

Im Labor «Ganze Partie», Startwert 56, Heim-ID 5, Gast-ID 1, Zielschritt 88216. Der Verlauf stimmt mit beiden gespeicherten Prüfsummen in `Erste/run.json` überein. Die hier verwendeten IDs bezeichnen Personen.

* **88216–88289** · Nach kurzer Ecke von ID 233 und Flanke von ID 216 köpft ID 235 aufs Tor. Der Torhüter ID 1 fängt den Ball in 88289. Der eigene Ballbesitz des Torhüters beendet den ersten Angriff.
* **88290** · Der Torhüter sieht den Stürmer. Er plant einen Pass in den Lauf von ID 18 zu X/Y 6,034/31,882 m. Für die sichere Ballkontrolle sind 22 Schritte vorgesehen. Die Abgabe wird in 88311 möglich.
* **88296** · ID 235 richtet seinen Lauf auf den gehaltenen Ball aus. Das Ziel liegt bei 2,978/32,446 m. Torhüter und festgehaltener Ball liegen unmittelbar davor bei 2,928/33,066 m. Der Stürmer bewegt sich bereits mit rund 4,9 m/s auf den Torhüter zu.
* **88304** · Der Torhüter schaut über die Schulter. Er hat ID 235 zuletzt in 88290 gesehen. Seine fortgeschriebene Schätzung liegt bei 5,586/35,188 m. Tatsächlich ist der Stürmer vor dem Bewegungsschritt schon bei 4,949/33,644 m. Der Torhüter wählt die Klärung in Richtung 49,940/4,400 m. Der nächste reguläre Blick wäre 88314.
* **88311** · ID 235 zielt auf 2,950/32,873 m. Der Torhüter ist zu Beginn des Schritts bei 2,940/32,997 m. Sein Abschlag trifft den Stürmer noch im selben Schritt.
* **88317–88338** · Erst in 88317 erobert ID 235 den Ball. Nach dem Abschluss in 88336 überquert der Ball in 88338 vollständig die Linie. F3 zählt ab dem Besitzwechsel 21 Schritte, 1,05 s, null Pässe.

Die Bewertungen des Torhüters sind Entscheidungswerte. Eine Flanke wurde nicht angeboten. Bei sicher gehaltenem Ball setzt die Ausführung auch «Halten» oder «Dribbling» in eine Klärung um (`Play.cs`, 181–191).

| Blick | Fuss | Lauf | Steil | Wechsel | Dribbling | Schuss | Halten | Klären |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 88290 | 41 | **45** | 8 | 19 | 4 | −276 | 19 | 42 |
| 88304 | −7 | 1 | −23 | −15 | −5 | −257 | 8 | **45** |

## Die drei Blocks

Die vollständigen Zustände nach jedem Schritt belegen drei weitere Kontakte des Torhüters zwischen den sichtbaren Blockereignissen und der Eroberung. Sie lösen keinen eigenen Paradeeintrag aus, weil es sich um den Abpraller der Klärung handelt. Alle Ortsangaben in Millimetern. Als Abstand zählt der horizontale Abstand des Ballmittelpunkts zur jeweiligen Spielfigur.

| Schritt | Letzter Kontakt | Ball X/Y/Z | Abstand zum Spieler | Abstand zwischen Spielern |
|---:|---:|---:|---:|---:|
| 88311 | 235 | 3197 / 32817 / 242 | 270 | 600 |
| 88312 | 1 | 2922 / 32786 / 441 | 238 | 600 |
| 88313 | 235 | 2923 / 32767 / 448 | 390 | 600 |
| 88314 | 1 | 2923 / 32767 / 448 | 276 | 605 |
| 88315 | 235 | 2905 / 32692 / 459 | 270 | 619 |
| 88316 | 1 | 2857 / 32685 / 467 | 380 | 635 |

Bei so engem Körperkontakt kann ein Ball mehrfach abprallen. Die drei Blocks liegen jeweils 0,10 s auseinander. Der zweite Block verwendet die Breite des Oberkörpers zu früh. Das Modell prüft den nächsten Kontakt mit dem Torhüter schon wieder nach 0,05 s. In 88314 ändert sich der Impuls sogar am unveränderten Ballort. Die Daten belegen eine enge Abprallfolge. Drei bewusst ausgeführte neue Torhüterreaktionen in dieser Zeit wären sportlich unglaubwürdig. Der Versuch zum Handbesitz lässt die Abprallphysik unverändert. Ein zweiter, getrennter Versuch korrigiert die Kontaktgeometrie.

## Regelfrage und Versuch

`Referee.cs` unterbindet in Zeile 44 bei Handbesitz jeden Zweikampf. `Play.cs` löscht diesen Zustand bei der Abgabe in Zeile 367. `Blocks.cs` behandelt den anschliessenden Kontakt als Ablenkung. Es folgt kein Freistoss. Der Block ist physisch belegt, rund 334 mm horizontal vom Abspielort entfernt. Die Simulation bildet die Bewegung von der Hand zum Fuss beim Abschlag nicht als eigene Phase ab. Aus den protokollierten Daten lässt sich deshalb kein sicheres Urteil über einen Regelverstoss während der Freigabe ableiten. Für das blosse Stehen in der Nähe gibt es keinen neuen Pfiff.

`Handbesitz.patch` ergänzt die individuelle Wahrnehmung. Ein Spieler sieht den Handbesitz nur, wenn er Ball und Besitzer erkennt. Bis zum nächsten Blick gilt seine bisherige Beobachtung. Mit wahrgenommenem Handbesitz nutzt er die normale Deckung. Der freie Ball, ein Abpraller und der Ball am Fuss bleiben angreifbar.

**Tests** · In der unveränderten Basis 3f289b2 waren 6 der 14 neuen Fälle rot. Mit Korrektur bestanden die 14 und 65 bestehende Prüfungen. Dazu gehören beide Spielrichtungen, verdeckte Besitzwechsel, das Abbremsen, der freie Ball in Handhöhe und der nahe stehende Gegner.

**Isolierte Zweierszene** · Verwendet werden die Profile 1 und 235, ihre Orte und Geschwindigkeiten aus Schritt 88295, derselbe nächste Blick des Stürmers und dieselbe vorbereitete Klärung in 88311. Das Heimrecht ist für die Spielrichtung in der ersten Hälfte getauscht. Andere Spieler und frühere Entscheidungen fehlen in diesem Versuch. Im Originalversuch beträgt der geringste Abstand 600 mm und der Ball wird geblockt. Mit Korrektur läuft ID 235 zunächst weiter, bremst ab und wechselt erst zwölf Schritte später die Längsrichtung. Der geringste Abstand beträgt 2541 mm und bei der Abgabe 2673 mm. Der Abschlag bleibt in diesem Schritt frei. Das Ergebnis gilt für die Zweierszene. Der Spielausgang der korrigierten Vollpartie ist damit offen.

## Separater Versuch zur Höhe beim Block

Der zweite Block in 88313 beginnt mit dem Ball bei 2922 / 32786 / 441, der horizontalen Bewegung 38 / −612 und einer Steiggeschwindigkeit von 237 mm pro Schritt. Nach dem ersten Anteil der Schwerkraft bleiben 225 mm vertikaler Weg. Die Achse von ID 235 steht bei 3248 / 32551. Am nächsten Punkt zur Körperachse läge der Ball 534 mm hoch. Die bisherige Berechnung nimmt deshalb einen Radius von 390 mm für den gesamten Schritt an. Schon auf 448 mm Höhe wird der Ball abgelenkt, obwohl der dort geltende Radius nur 270 mm beträgt.

`Geometrie.patch` prüft innerhalb jeder durchflogenen Höhenzone die erste horizontale Berührung und den Eintritt in die Zone gemeinsam. Die vorhandenen Radien bleiben bei 270 mm unter 490 mm, 390 mm von 490 bis 1449 mm und 250 mm ab 1450 mm bis zur Grössenbegrenzung. Der früheste Kontakt zählt. Im isolierten Nachspiel der originalen Flugstrecke tritt die Kugel bei 490 mm in die breitere Kontaktfläche ein. Es gibt weiterhin eine Ablenkung.

**Tests** · Vor der Korrektur waren 11 der 14 neuen Prüfungen rot. Mit Korrektur bestanden 14 von 14 und im erweiterten Lauf 352 von 352 Tests. Die neuen Fälle umfassen beide Höhenwechsel auf- und abwärts bei schnellen Schüssen und freien Bällen, die Grenzwerte selbst, den Anstieg bis 489 mm, den seitlichen Eintritt in den grösseren Radius und den ursprünglichen Abpraller. Die Änderung gilt unabhängig von Mannschaften, Spielständen und Messungen.

## Wiederholen

Mit .NET 8 im Ordner `Klaerung` startet `bash diagnose.sh` das Originalspiel. `bash szene.sh` vergleicht die isolierte Szene mit der Original-DLL und der Datei in `Variante`. Die DLL im Ordner `Variante` enthält ausschliesslich die Änderung am Handbesitz. Die getrennten .NET-Tests lassen sich mit `dotnet test dotnet/Simulation.Tests -c Release --filter Name~BlockHeight` in einem Projekt mit der ergänzten Geometrie wiederholen. Die Original-DLL und Spieldaten liegen im benachbarten Ordner `Messung`, die Laufkennung unter `../Erste/run.json`. Die Protokolle stehen unter `lauf`. Der Vollspielhash ist `ADCCA3803B599D03882A4E7B6EA14ECFF536A6A6049E422BF712BFAA04759E5E`.
