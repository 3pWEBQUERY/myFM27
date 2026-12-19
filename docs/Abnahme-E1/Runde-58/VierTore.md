# 4BS · Die vier Treffer von Verein 5

**Vier von 24 Toren fallen in dieselbe F3-Gruppe, also 16,67 %.** Damit überschreitet Verein 5 in der ersten Laborsaison die Grenze von 15 %. Allen vier Treffern geht ein Ballgewinn im gegnerischen Strafraum voraus. Dreimal schliesst der Spieler selbst ab, der den Ball erobert. Einmal legt er einem Mitspieler auf.

## Vom Ballgewinn bis zum Tor

Der Schlüssel `None/direkt/1/schnell/Placed` bedeutet hier, dass die vier Angriffe aus dem Spiel heraus im mittleren Drittel der Platzbreite beginnen. Bei «direkt» zählen null oder ein Passversuch, bei «schnell» vergehen bis zum Tor weniger als sieben Sekunden. Die Schützen treffen jeweils mit der Innenseite. Die Spielsituationen unterscheiden sich insbesondere beim Ballgewinn und bei der Entfernung zum Tor.

| Startwert | Heim/Gast | Ballgewinn durch ID | Ballort beim Gewinn in m | Pässe | Schütze ID | Schussort in m | Distanz zur Tormitte |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 56 | 5/1 | 235 | 2,875 / 32,181 | 0 | 235 | 1,909 / 31,458 | 3,179 m |
| 127 | 5/3 | 236 | 3,668 / 37,882 | 1 | 237 | 6,465 / 31,530 | 6,921 m |
| 153 | 11/5 | 235 | 89,866 / 34,050 | 0 | 235 | 90,564 / 35,002 | 14,471 m |
| 160 | 5/2 | 236 | 94,022 / 30,524 | 0 | 236 | 93,830 / 30,975 | 11,572 m |

* **56** · Die Klärung von ID 1 prallt an ID 235 ab. Die Schritte 88311, 88313 und 88315 zeigen drei Blockkontakte. Ab 88317 kontrolliert ID 235 den Ball und schliesst nach einem erfolglosen Zweikampf von ID 18 aus kurzer Entfernung ab.
* **127** · ID 117 fängt die Flanke von ID 216 ab. Nur 0,15 s später gewinnt ID 236 den Ball im Zweikampf zurück und spielt den einzigen erfolgreichen Pass dieser vier Angriffe in den Lauf von ID 237. ID 237 steht beim Schuss weiter vom Tor entfernt als ID 236 beim Ballgewinn.
* **153** · Ein Pass von ID 231 in den Fuss landet beim Gegner mit ID 537. Nach 0,50 s holt sich ID 235 den Ball im Zweikampf. Die Gegenspieler 536 und 537 können ihn vor dem weitesten der vier Abschlüsse nicht stoppen.
* **160** · ID 236 fängt den Laufpass von ID 70 ab und schiesst schon 0,60 s später. Dieser vierte Treffer führt bei der endgültigen Torzahl zur Überschreitung.

## Zeit und Wiederholung

In «Ganze Partie» Startwert, Heim- und Gast-ID sowie den Zielschritt eingeben. Die Zielschritte entsprechen `Tore.md` und liegen sechs Sekunden vor dem jeweiligen Schuss. Die Angriffsdauer beginnt beim Ballgewinn. Ein Schritt dauert 0,05 s.

| Startwert | Zielschritt | Gewinn | Schuss | Tor | Bis Schuss | Ballflug | Gesamt |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 56 | 88216 | 88317 | 88336 | 88338 | 0,95 s | 0,10 s | 21 Schritte · 1,05 s |
| 127 | 64989 | 65072 | 65109 | 65117 | 1,85 s | 0,40 s | 45 Schritte · 2,25 s |
| 153 | 84793 | 84887 | 84913 | 84931 | 1,30 s | 0,90 s | 44 Schritte · 2,20 s |
| 160 | 21442 | 21550 | 21562 | 21575 | 0,60 s | 0,65 s | 25 Schritte · 1,25 s |

Die Orte sind X/Y des Balls im Labor. Die Distanz ist die ebene Luftlinie vom Ball beim Schuss zur Mitte der Torlinie bei X = 0 oder 105 m und Y = 34 m. Sie ist auf Millimeter gerundet. Die Passzählung beginnt nach dem jeweiligen Besitzwechsel. Die vorherige Flanke bei 127 und der frühere Pass bei 153 gehören zum vorherigen Ballbesitz.

## Programmprüfung

Mit .NET 8 im Ordner `VierTore` starten. Die erste Zeile prüft zehn Fälle sowie Programm, Spieldaten und Auswahl ohne Spielwiederholung. Die zweite führt dieselben Prüfungen durch und spielt die vier Partien je einmal vollständig nach.

```bash
bash pruefen.sh --tests
bash pruefen.sh
```

Die Vorgaben sind `../Messung` für DLLs und Spieldaten sowie `../Erste` für `run.json`. Bei anderer Ablage die beiden Verzeichnisse in dieser Reihenfolge als Argumente angeben.

**Ergebnis** · 10 von 10 Tests bestanden. Alle vier neuen Vollverläufe stimmen mit beiden gespeicherten Prüfsummen pro Partie überein. Die Tore und die Reihenfolge der F3-Schlüssel stimmen ebenfalls. Das Programm liest beim Schuss die ursprünglichen Zähler für Beginn, Pässe und Zone und prüft diese gegen die Ereignisse. `Beleg.log` enthält die Kennungen, Koordinaten in Millimetern und Ereignisse. Ein erneuter Lauf schreibt nach `lauf/Pruefung.log`.
