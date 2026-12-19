# 4CG · Reichweite der zweiten Hand

**Keine Freigabe.** In der ersten Saison erreichen Schüsse und Ecken je Mannschaft die geforderten Korridore. 341 Tore in 132 Partien entsprechen 2,5833 statt der verlangten 2,6 bis 3 pro Spiel. Vier Vereine liegen [über der Mustergrenze](Liga.md). [Elf Aufzeichnungen](Alle.md) belegen die 13 Treffer, darunter drei geschlenzte Strafstösse von Spieler 163. Das Labor behält die vollständige Musterdefinition bei.

## ME-31 und ME-41

Für den ersten Kontakt bestimmen Tiefe, Höhe und seitlicher Abstand gemeinsam die Reichweite. Zum Festhalten eines harten seitlichen Schusses verwendete der Torwart für die zweite Hand erneut die volle seitliche Spannweite. 4CG berechnet den letzten erreichbaren Millimeter auf derselben Höhe und Tiefe aus derselben Kontaktgleichung. Die erste Berührung, die Richtung der Abwehr, die Flugbahn und die Zuordnung von Ecken bleiben unverändert.

| Versuche je Lage und Richtung | 4CF | 4CG |
| --- | ---: | ---: |
| Auf Torwartebene, seitlich 1829 mm, 900 mm je Schritt | 86/160 | 86/160 |
| 450 mm nach vorne, gleicher harter Schuss | 86/160 | 0/160 |
| 450 mm nach vorne, 400 mm je Schritt | 126/160 | 126/160 |
| 432 mm nach vorne, 1898 mm Höhe, 900 mm je Schritt | 52/160 | 0/160 |

Beide Seiten und Richtungen liefern dieselben Fangzahlen. Beim harten Schuss mit 450 mm Vorgriff geht der abgewehrte Ball in allen vier gespiegelten Szenen neben dem Pfosten ins Toraus. Bei 460 mm Vorgriff verfehlt der Torwart den Ball. Acht Tests deckten den ursprünglichen Fehler auf. Vier zusätzliche Tests fanden eine Rundungsabweichung an der Reichweitengrenze. 162/162 gezielte und 2660/2660 .NET-Tests bestanden, die vollständige Auswahl in 1,4958 Minuten.

## Gleiche Paarungen und Startwerte

| Messung über 132 Spiele | 4CF | 4CG |
| --- | ---: | ---: |
| Festgehaltene Schüsse | 254 | 239 |
| Abpraller bei Torwartkontakt | 573 | 616 |
| Davon anschliessend Ecke | 429 | 451 |
| Davon anschliessend Tor | 23 | 20 |
| Davon andere Fortsetzung | 121 | 145 |
| Ecken je Team und Partie | 4,3220 | 4,5152 |
| Schüsse je Team und Partie | 11,4205 | 11,5189 |

Alle 132 Wiederholungen pro Stand stimmen mit beiden Verlaufsprüfsummen und den Vereinszuständen überein. Ausgewertet werden protokollierte Schusseingriffe. Eine Abwehr liegt vor, wenn der Ball nach dem Eingriff frei weiterfliegt. Für die Fortsetzung zählt das nächste Ereignis ohne Läufe und Wechsel. Eine veränderte Parade kann den weiteren Spielverlauf ändern. Deshalb lassen sich einzelne Ecken in dieser Tabelle nicht direkt einander zuordnen.

[Bericht](Erste/report.json) mit 51/73 erfüllten Kriterien und [Musterzählung](Muster.md). Alle 30 Szenenreihen mit je 100 Versuchen bestanden. Die statische Unity-Prüfung umfasst 243 Dateien ohne Befund. Der Offline-Player spielte 200 Szenen in vier Fenstergrössen technisch ab. Persönliche Urteile 0/200. Unity-Editor und Mac-Build sind offen.
