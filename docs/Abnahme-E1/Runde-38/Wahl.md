# Nach der Rückgabe an den Eckschützen

In 30 eingefrorenen Situationen ändert 4AP zweimal den Flankenwert und einmal die Aktion. Bei Startwert 1055 gewinnt das Dribbling. Beide betroffenen Partien verlaufen in der regulären 4AP-Wiederholung bereits vor der Wahl anders. Bei allen 15 bis zur letzten Wahl übereinstimmenden Spielspuren bleiben die neun Optionswerte gleich. Alle 15 stimmen auch zehn Sekunden nach der Ecke noch überein. Nur bei Startwert 1289 bleibt die Spur bis zum Abpfiff gleich.

## Zwei getrennte Vergleiche

**Isolierte Wahl.** Die Auswahl stammt aus dem Prüfbericht 4AO. In beiden Dateien unter `Auswahl/` müssen `Auswahl` und `Rueckgabe` den Wert 1 haben. Der C#-Leser spielt jede Partie mit der 4AO-DLL bis zur Wahl. Bereits fällige Entscheide früherer Feldspieler werden auf Kopien nachgeführt. Die DLLs erhalten denselben Spieler mit Blickrichtung und Sichtgedächtnis, alle Spielerpositionen, Ball, Taktik, Spielzeit, Spielstand und Zufallszustand. Beide verbrauchen gleich viele Zufallswerte. Die neue Wahl bleibt ausserhalb des Spielverlaufs.

**Reguläre Partien.** Beide Versionen spielen vom Anpfiff an. Der Vergleich verwendet die kumulierte Spielspur aus Positionen, Bewegung, Aktionen, Ball, Zufallszustand und Ereignissen bis zum Schritt vor der Wahl. Die Spur enthält keine einzelnen Optionswerte. Bei gleicher Spur prüft der Leser auch die isolierte 4AP-Wahl gegen die laufende Partie. Eine zweite Prüfung reicht bis zehn Sekunden nach Ausführung der Ecke. Für den Vergleich bis zum Abpfiff zählen die vollständigen Verlaufsprüfsummen aus den vier Ligaberichten. Sie müssen jeweils mit dem Schnelllauf derselben DLL übereinstimmen.

Alle 279 Optionswerte der 31 Entscheide in 4AO stimmen mit der Kontrolle überein, ebenso die gewählte Aktion und beide Zielkoordinaten. Auch die 248 Werte der acht übrigen Optionen stimmen zwischen den Versionen überein. Bei 399 setzt ein Unterbruch im selben Schritt den Empfängerindex zurück. Der vorgesehene Spieler stammt hier aus der isolierten Wiederholung. Bei 1186 wählt der Schütze zunächst in beiden Versionen ein Dribbling. Die Tabellen mit Einzelwerten verwenden pro Rückgabe den letzten Entscheid.

| Merkmal | Ab 42 | Ab 1042 | Gesamt |
| --- | ---: | ---: | ---: |
| Rückgaben an den Eckschützen in 4AO | 14 | 16 | 30 |
| Entscheide einschliesslich erneuter Wahl | 14 | 17 | 31 |
| In 4AO ausgeführte Flanken | 10 | 14 | 24 |
| Davon beim vorgesehenen Mitspieler | 0 | 1 | 1 |
| Davon bei einem anderen Mitspieler | 2 | 3 | 5 |
| Davon beim Gegner | 6 | 10 | 16 |
| Davon ohne registrierten Empfänger | 2 | 0 | 2 |
| Angriffsfolgen mit eigenem Schuss | 2 | 0 | 2 |
| Angriffsfolgen mit eigenem Tor | 1 | 0 | 1 |
| In der isolierten Prüfung tiefer bewertete Flanken | 1 | 1 | 2 |
| In der isolierten Prüfung geänderte Aktionen | 0 | 1 | 1 |
| Gleiche Spielspur vor der letzten Wahl | 8 | 7 | 15 |
| Davon in 4AO ausgeführte Flanken | 6 | 6 | 12 |
| Gleiche Spielspur bis zehn Sekunden nach der Ecke | 8 | 7 | 15 |
| Davon später bis zum Abpfiff abweichend | 8 | 6 | 14 |
| Gleiche Spielspur bis zum Abpfiff | 0 | 1 | 1 |

Für Abgaben, Schüsse und Tore zählt der ursprüngliche Angriff in 4AO bis zur nächsten gegnerischen Ballkontrolle, zum Unterbruch oder längstens zehn Sekunden nach der Ecke. Das Ergebnis dieses Angriffs lässt sich einer geänderten isolierten Wahl nicht zurechnen.

## Warum zwei Werte sinken

Der Passgeber schreibt den beobachteten Lauf bis zum angenommenen Abbremsen fort. Für die restliche Flugzeit rechnet er mit 0,25 m pro Schritt und 0,98 m Kopfballreichweite. Je volle 0,205 m Fehlstrecke kostet die Flanke einen Punkt, höchstens 38. Python berechnet den Abzug für alle 30 zuletzt gewählten Flanken unabhängig nach.

| Startwert | Flug in Schritten | Schritte bis Bremsende | Restweg | Reichweite | Flanke 4AO | Flanke 4AP | Dribbling | Wahl 4AP |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 126 | 14 | 13 | 2,323 m | 1,230 m | 69 | 64 | 46 | Flanke |
| 1055 | 14 | 13 | 2,530 m | 1,230 m | 63 | 57 | 58 | Dribbling |

## Alternativen und Raum in 4AO

Bei den 24 ausgeführten Flanken liegt der Median bei 71,5 Punkten. Der Laufpass erreicht 42,5 und der Fusspass 33,5 Punkte. Die beste Alternative ist 13× Dribbling, 6× Halten, 2× Fusspass, 2× Laufpass, 1× Laufpass / Halten. Bei Gleichstand stehen beide Optionen in derselben Zeile.

Im Strafraum stehen beim Entscheid im Median 4 Mitspieler und 6 Gegner einschliesslich Torhüter. In 8 Fällen besteht eine freie Rückpassmöglichkeit. Dafür zählt eine frische Sichtung in 1,8 bis 18 m Entfernung, mindestens 1,8 m hinter dem Ballführer, ohne Abseitsstellung und mit mindestens 2,5 m Abstand zum nächsten Gegner. Diese nachträgliche Messung berücksichtigt den tatsächlichen Gegnerabstand. Der Passweg kann trotzdem versperrt sein.

Bei 23 der 24 Flanken sieht der Schütze den vorgesehenen Empfänger im selben Schritt. Bei 22 steht der Empfänger im Strafraum. Der nächste Gegner steht bei 4 Flanken weniger als 2,5 m vom Empfänger entfernt. Am Zielpunkt beträgt der Abstand in 3 Fällen weniger als 2,5 m.

| Startwert | Schritt | Spur vor Wahl | Spur am Schluss | Flanke 4AO | Flanke 4AP | Beste Alternative | Strafraum eigen / Gegner | Freie Rückpässe | Ziel Nr. | Nächster Gegner am Ziel | Kontakt 4AO |
| ---: | ---: | --- | --- | ---: | ---: | --- | ---: | ---: | ---: | --- | --- |
| 52 | 64837 | anders | anders | 83 | 83 | Fusspass 74 | 4 / 6 | 1 | 7 | Nr. 5 in 7,501 m | Mitspieler Nr. 8 |
| 59 | 20055 | anders | anders | 74 | 74 | Dribbling 51 | 4 / 6 | 0 | 11 | Nr. 3 in 4,531 m | Gegner Nr. 1 |
| 85 | 5420 | gleich | anders | 68 | 68 | Dribbling 64 | 4 / 6 | 0 | 7 | Nr. 6 in 5,217 m | Gegner Nr. 4 |
| 111 | 951 | gleich | anders | 76 | 76 | Dribbling 47 | 3 / 5 | 0 | 7 | Nr. 4 in 1,425 m | Gegner Nr. 2 |
| 126 | 20761 | anders | anders | 69 | 64 | Dribbling 46 | 4 / 6 | 1 | 9 | Nr. 2 in 7,689 m | ohne Empfänger |
| 139 | 25505 | gleich | anders | 72 | 72 | Dribbling 55 | 4 / 6 | 0 | 11 | Nr. 2 in 3,497 m | ohne Empfänger |
| 155 | 29016 | anders | anders | 81 | 81 | Halten 41 | 4 / 5 | 0 | 7 | Nr. 6 in 3,055 m | Gegner Nr. 3 |
| 170 | 14878 | gleich | anders | 99 | 99 | Dribbling 67 | 5 / 6 | 0 | 11 | Nr. 2 in 7,197 m | Gegner Nr. 1 |
| 180 | 7021 | gleich | anders | 54 | 54 | Halten 44 | 3 / 5 | 0 | 7 | Nr. 4 in 3,269 m | keine Abgabe |
| 226 | 9550 | gleich | anders | 77 | 77 | Dribbling 68 | 4 / 6 | 0 | 8 | Nr. 3 in 1,411 m | Mitspieler Nr. 7 |
| 228 | 15043 | anders | anders | 80 | 80 | Laufpass 60 | 4 / 6 | 0 | 7 | Nr. 4 in 5,346 m | keine Abgabe |
| 256 | 1796 | gleich | anders | 78 | 78 | Dribbling 66 | 4 / 6 | 1 | 11 | Nr. 3 in 3,640 m | Gegner Nr. 3 |
| 333 | 5834 | anders | anders | 60 | 60 | Halten 36 | 2 / 6 | 0 | 7 | Nr. 5 in 11,438 m | keine Abgabe |
| 399 | 2942 | gleich | anders | 66 | 66 | Dribbling 59 | 4 / 6 | 0 | 9 | Nr. 6 in 2,719 m | keine Abgabe |
| 1055 | 59614 | anders | anders | 63 | 57 | Dribbling 58 | 4 / 6 | 1 | 9 | Nr. 3 in 5,176 m | Mitspieler Nr. 8 |
| 1062 | 12083 | gleich | anders | 77 | 77 | Laufpass / Halten 50 | 3 / 6 | 1 | 7 | Nr. 2 in 4,025 m | Gegner Nr. 6 |
| 1097 | 14962 | anders | anders | 70 | 70 | Fusspass 52 | 3 / 6 | 0 | 8 | Nr. 2 in 9,303 m | keine Abgabe |
| 1141 | 87173 | anders | anders | 68 | 68 | Laufpass 54 | 4 / 6 | 0 | 7 | Nr. 6 in 2,742 m | Gegner Nr. 6 |
| 1163 | 16334 | anders | anders | 67 | 67 | Halten 49 | 3 / 5 | 1 | 10 | Nr. 5 in 2,227 m | Gegner Nr. 4 |
| 1186 | 43783 | anders | anders | 60 | 60 | Dribbling 46 | 3 / 5 | 0 | 7 | Nr. 5 in 9,609 m | Mitspieler Nr. 6 |
| 1217 | 24529 | gleich | anders | 76 | 76 | Laufpass 73 | 3 / 6 | 1 | 11 | Nr. 6 in 4,635 m | Gegner Nr. 5 |
| 1223 | 4098 | gleich | anders | 79 | 79 | Dribbling 54 | 4 / 6 | 0 | 8 | Nr. 3 in 3,162 m | keine Abgabe |
| 1289 | 3430 | gleich | gleich | 65 | 65 | Halten 48 | 3 / 5 | 0 | 11 | Nr. 5 in 5,216 m | Gegner Nr. 1 |
| 1330 | 1204 | gleich | anders | 71 | 71 | Dribbling 60 | 4 / 6 | 0 | 10 | Nr. 3 in 2,678 m | Gegner Nr. 3 |
| 1334 | 9649 | anders | anders | 68 | 68 | Dribbling 53 | 4 / 6 | 0 | 7 | Nr. 4 in 7,380 m | Gegner Nr. 3 |
| 1337 | 3093 | gleich | anders | 89 | 89 | Dribbling 59 | 4 / 6 | 0 | 8 | Nr. 6 in 6,042 m | Mitspieler Nr. 7 |
| 1419 | 15101 | anders | anders | 73 | 73 | Fusspass 65 | 4 / 6 | 0 | 9 | Nr. 6 in 4,501 m | Gegner Nr. 4 |
| 1423 | 4585 | gleich | anders | 66 | 66 | Halten 53 | 4 / 5 | 0 | 11 | Nr. 2 in 2,844 m | Gegner Nr. 2 |
| 1426 | 31267 | anders | anders | 62 | 62 | Halten 54 | 3 / 6 | 0 | 11 | Nr. 2 in 5,503 m | Gegner Nr. 1 |
| 1435 | 5569 | anders | anders | 68 | 68 | Halten 48 | 4 / 5 | 1 | 7 | Nr. 4 in 2,884 m | Zielspieler Nr. 7 |

Alle Distanzen in den CSV-Dateien stehen in Millimetern. Die Spalten ohne Präfix enthalten den 4AO-Spielverlauf, `Kontrolle` die wiederholte 4AO-Wahl und `Neu` die isolierte 4AP-Wahl. Der Wert −1000 kennzeichnet eine nicht angebotene Option. `Deckung` misst den Abstand am Standort des vorgesehenen Empfängers und `GegnerAmZiel` am Zielpunkt der Flanke. Die Trikotnummer des tatsächlich erreichten Spielers ist in `KontaktNummer` verzeichnet.

Mit `bash Wahl/Wiederholen.sh` im entpackten Prüfbericht lassen sich beide CSV-Dateien und dieser Bericht neu erzeugen und byteweise vergleichen.
