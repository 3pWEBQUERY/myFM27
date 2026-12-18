# 4AX · Freistösse von der Seite

**18. Dezember 2026 · Versuchszweig ohne Freigabe.** Der neue Freistoss erreicht in 247 zusätzlichen Fällen den eigenen Spieler. Das brachte im kontrollierten Versuch mehr Abschlüsse, bei gleich vielen Toren. In der Liga liegen zwei Ergebnisquoten ausserhalb des Ziels. Sechs abgeschlossene Mannschaftssaisons überschreiten die Grenze für Tormuster.

[Freistossversuch](Freistoesse.md) · [Ligamessung](Messung.md) · [Gleiche Eingaben in 4AW und 4AX](Vergleich.md) · [Einzelkontrolle](Kontrolle.md) · [Prüfverfahren](../../MESSPROTOKOLL-E1.md)

## Was der Schütze sehen kann

Vor einem direkten Freistoss näher als 28 m zur gegnerischen Torlinie und mindestens 17 m seitlich der Mitte prüft der Schütze, wen er sieht. Er spielt kurz, wenn sich das Zuspiel anbietet. Sonst kann er den Ball in den Lauf eines erreichbaren Mitspielers flanken. Die Abseitslage gilt zum Zeitpunkt der Ballabgabe. Bei weniger als zwei beobachteten Gegnern darf der Empfänger nicht vor dem Ball stehen. Ohne brauchbares Ziel bleibt der Schuss möglich.

In 1 056 Paaren ist der Spielzustand einschliesslich Zufallszustand vor der Ausführung gleich. Alle 601 zuvor gelungenen Zuspiele erreichen denselben Spieler. Bei 4AX kommen 848 Zuspiele an. Es gibt 616 flache Pässe und 440 Flanken, 146 statt 48 Angriffe mit Abschluss und jeweils 13 Tore. Die Probe prüft die Ausführung in festgelegten Situationen. Sie zählt separat zur Liga.

Im Labor mit Startwert **47**, Heim **6**, Gast **7**, Zielschritt **743** spielen. In Schritt 823 versucht 4AW den flachen Ball auf Spieler 336 und verliert den Ball. In 4AX flankt Spieler 289 zu Spieler 290. Der Pass gelingt. Bei **61 / 3 / 5 / 25761** spielt der Schütze in Schritt 25841 flach zum sichtbaren Mitspieler.

## Erste drei Saisons

Beide kurzen Messungen beginnen bei Startwert 42. 396 Paarungen je Modus und 500 zusätzliche Stärkespiele haben je identische Eingaben. 118 der 396 Verläufe unterscheiden sich zwischen den Versionen. Innerhalb beider Versionen gibt es keine Abweichung zwischen Voll- und Schnelllauf. Diese 396 Spiele von 4AW sind im grossen Lauf bereits enthalten. Die Werte von 4AW lassen sich nicht auf 4AX übertragen.

| Messwert | 4AW | 4AX | Soll |
| --- | ---: | ---: | ---: |
| Tore | 1 068 | 1 106 | |
| Heimsiege | 45,96 % | 45,71 % | 42–46 % |
| Unentschieden | 21,97 % | 20,71 % | 23–27 % |
| Auswärtssiege | 32,07 % | 33,59 % | 28–33 % |
| Standardtore | 26,69 % | 25,68 % | 25–32 % |
| Höchster Anteil eines Musters | 21,05 % | 25,00 % | ≤ 15 % |
| Mannschaftssaisons über der Grenze | 10 von 36 | 6 von 36 | 0 |

## Warum die 25 % stimmen

Verein 2 verwandelt in Saison 2 dieselben sechs Strafstösse in beiden Versionen. Viermal trifft er mit der Innenseite und zweimal mit Vollspann. Die vier Abschlüsse mit der Innenseite haben das Muster `Penalty/direkt/1/schnell/Placed`. Das Muster bleibt gleich, auch wenn die Schützen und die Punkte des Linienübertritts verschieden sind. Der Anteil steigt von 4 von 19 auf 4 von 16 Saisontoren. Bei 16 Toren sind maximal zwei gleiche Muster erlaubt. Weitere Ligaserien verändern diese bereits abgeschlossene Saison nicht.

Die erneute Simulation jeder Partie stimmt mit ihrer gespeicherten Verlaufsprüfsumme überein. Die Werte gelten für beide Builds. Bei 241 schiesst in der ersten Halbzeit auch die Heimmannschaft einen Strafstoss. Die Tabelle zeigt ausschliesslich die Tore von Verein 2 vom Punkt.

| Startwert | Heim | Gast | Zielschritt | Schuss | Tor | Technik |
| ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 187 | 4 | 2 | 87632 | 87712 | 87723 | Innenseite |
| 201 | 8 | 2 | 108936 | 109016 | 109026 | Innenseite |
| 208 | 2 | 10 | 37849 | 37929 | 37938 | Innenseite |
| 231 | 7 | 2 | 60897 | 60977 | 60986 | Vollspann |
| 241 | 11 | 2 | 57918 | 57998 | 58007 | Vollspann |
| 292 | 5 | 2 | 29647 | 29727 | 29736 | Innenseite |

## Alle Tore im Match-Labor

«Ganze Partie» mit Startwert 42, Heim 1 und Gast 2 wählen. Jeweils den Zielschritt eingeben und neu starten. Bei 0 beginnt das ganze Spiel. Vier Sekunden entsprechen 80 Schritten. Die Spalte «Tor» bezeichnet den vollständigen Übertritt des Balls über die Linie.

| Stand | Zielschritt | Abschluss | Tor | Art |
| --- | ---: | ---: | ---: | --- |
| 1:0 | 4512 | 4592 | 4601 | Kopfball nach Ecke |
| 2:0 | 24628 | 24708 | 24714 | Innenseite |
| 3:0 | 39311 | 39391 | 39403 | Innenseite |
| 4:0 | 48953 | 49033 | 49043 | Kopfball nach Ecke |
| 5:0 | 90295 | 90375 | 90390 | Innenseite |
| 6:0 | 94476 | 94556 | 94572 | Kopfball nach Ecke |

## Technische Nachweise und Grenzen

15 neue Prüffälle scheiterten vor der Änderung. Alle 2 138 .NET-Tests bestehen unter Linux, auch im entpackten Projekt. Die statische Unity-Prüfung umfasst 233 Dateien. 30 von 30 Szenen mit je 100 Versuchen, alle 51 Attribute und neun Anweisungen bestehen. Die letzten Zeilen des Archivtests und der Referenzlauf lauten wie folgt.

```text
Test Run Successful.
Total tests: 2138
     Passed: 2138
 Total time: 1.4898 Minutes

Startwert 42 · 112680 Schritte · 32654 identische Ereignisse · 6:0 · Voll- und Schnelllauf
2D32776F5E40E57720D8D69B8DE59C30C03F0809E13C7F65278E2AB98132B04C
```

Insgesamt sind 64 von 73 Kriterien erfüllt. Vier sind verfehlt, darunter der Umfang von mindestens 10 000 Partien. Die drei Pressingvergleiche, die Taktiksuche und die persönliche Sichtprüfung sind in 4AX offen. Die Unity-Tests auf dem Mac stehen aus. Wegen der bereits nachgewiesenen Überschreitung bleibt 4AX ein getrennter Versuch. ME-07 und ME-83 gelten unverändert.
