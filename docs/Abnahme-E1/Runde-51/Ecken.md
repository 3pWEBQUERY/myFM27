# Sechs Kopfballtore von Team 10 nach Ecken in 4BC

Untersucht ist die erste Saison von Team 10 mit 22 Spielen und 27 Toren. Das Muster `Corner/direkt/2/schnell/Header` kommt sechsmal vor. Fünf Partien wurden mit den Original-DLLs und Originaldaten vollständig nachgespielt. Der berechnete Verlauf jeder Partie stimmt mit beiden hinterlegten Prüfsummen und den Tormustern beider Mannschaften überein. Der Nachlauf prüft ausgewählte Szenen. Er misst weder die Häufigkeit pro Ecke noch die Wirkung einer Regeländerung.

## Vom Eckstoss bis zur Torlinie

Alle Positionen und Abstände sind in Millimetern angegeben. Ein Schritt dauert 50 ms. Die Spieler sind über Personen-IDs bezeichnet. «Ziel» bezeichnet die beabsichtigte Position beim Treten, «Empfänger» die dabei ausgewählte Person. Der Passeintrag wird nach Ballkontakt mit der tatsächlich erreichten Person fortgeschrieben. Für die Linie wurde der Ball ab dem vorangehenden Schritt mit der Originalphysik erneut bewegt und mit den Koordinaten des Torereignisses abgeglichen. In allen sechs Fällen lag der ganze Ball jenseits der Torlinie.

| Startwert · Tor | Heim–Gast | Ecke | Kopf | Schütze Ecke | Ziel X/Y | Empfänger | Kopfball | Linie X/Y/Z |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 58 · 22012 | 7–10 | 21970 | 22003 | 484 | 8951/39365 | 494 | 494 | -111/36732/258 |
| 65 · 11460 | 10–9 | 11406 | 11443 | 484 | 99107/38573 | 494 | 494 | 105111/32404/1595 |
| 76 · 17008 | 2–10 | 16955 | 17001 | 484 | 5743/30043 | 501 | 494 | -111/31831/710 |
| 110 · 39285 | 10–3 | 39224 | 39273 | 484 | 96746/29557 | 501 | 501 | 105111/31476/1081 |
| 110 · 70749 | 10–3 | 70697 | 70736 | 484 | 10016/38404 | 494 | 494 | -111/36619/612 |
| 137 · 107992 | 11–10 | 107929 | 107976 | 498 | 94911/30266 | 499 | 502 | 105111/37237/897 |

## Sicht und Alternativen

Alle neun weiteren Feldspieler sind beim Treten im Sichtfeld des Schützen. Die fünf Strafraumpaare sind als Angreifer–nächster Verteidiger angegeben. Bei allen neun beträgt der jeweilige Abstand zum nächsten gegnerischen Feldspieler 1150 mm. Spieler 493 ist jeweils der nächste Mitspieler des Eckschützen und bereits 24 351 mm entfernt. Die vier übrigen Feldspieler ausserhalb des Strafraums stehen noch weiter weg. Damit fehlt bei jeder dieser Ecken eine kurze Anspielstation.

| Startwert · Tor | Im Strafraum | Ausserhalb | Kürzester Pass nach ausserhalb |
| --- | --- | --- | --- |
| 58 · 22012 | 493–322, 494–327, 496–326, 501–328, 502–336 | 482, 483, 488, 495 | 50202 |
| 65 · 11460 | 493–428, 494–432, 496–430, 501–434, 502–442 | 482, 483, 488, 495 | 50202 |
| 76 · 17008 | 493–57, 494–59, 496–61, 501–64, 502–71 | 482, 483, 488, 495 | 50202 |
| 110 · 39285 | 493–110, 494–113, 496–114, 501–117, 502–124 | 482, 483, 488, 495 | 50202 |
| 110 · 70749 | 493–110, 494–113, 496–114, 501–117, 502–124 | 482, 483, 488, 495 | 50202 |
| 137 · 107992 | 493–534, 494–536, 496–537, 499–541, 502–548 | 482, 484, 485, 488 | 48192 |

In `Restarts.cs` legt die Aufstellung fünf Spuren im Strafraum fest. Bei der Ausführung bestimmt die Simulation einen Zielraum, korrigiert eine leere Spur und wählt dort den nächsten sichtbaren Mitspieler im Strafraum. Sie spielt bei einer Ecke immer eine Flanke. Ein kurzer Pass wird hier weder angeboten noch gegen eine Flanke abgewogen.

## Kopfball und Deckung

«Abstand / Höhe» gibt den horizontalen Abstand zum Ball und die maximale erreichbare Ballhöhe für diesen Zeitpunkt an. «Deckt» steht für die explizite Zuordnung zum späteren Torschützen beim Kopfball. Ein leerer Eintrag schliesst einen Zweikampf in Ballnähe nicht aus. Der jeweils nächste gegnerische Feldspieler und die Deckungszuordnung können voneinander abweichen.

| Startwert · Tor | Angreifer | Ballhöhe | Abstand / Höhe | Gegner | Abstand / Höhe | Deckt | Luftduell |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 58 · 22012 | 494 | 2322 | 666 / 2567 | 322 | 139 / 2357 | – | gewonnen |
| 65 · 11460 | 494 | 2318 | 185 / 2567 | 432 | 2056 / 2410 | 432 | zu weit |
| 76 · 17008 | 494 | 2550 | 717 / 2567 | 64 | 135 / 2382 | 59, 61 | zu hoch |
| 110 · 39285 | 501 | 2148 | 454 / 2273 | 114 | 537 / 2587 | 117 | gewonnen |
| 110 · 70749 | 494 | 2217 | 516 / 2567 | 113 | 418 / 2401 | – | gewonnen |
| 137 · 107992 | 502 | 2415 | 282 / 2508 | 541 | 810 / 2491 | 548 | gewonnen |

Vier Tore fallen nach einem gewonnenen Luftduell. In der Partie mit Startwert 65 ist der nächste Gegner mehr als zwei Meter vom Ball entfernt. Bei Startwert 76 fehlen Spieler 64 trotz nur 135 mm horizontalem Abstand 168 mm Höhe. Die physische Erreichbarkeit erklärt beide fehlenden Luftduelle.

## Torhüter

Die Spalte «Gesehen bis Kopfball» enthält die letzte Ballbeobachtung des Torhüters bis zum Kopfball. Die Blicke danach sind relativ zum Kopfball angegeben und beziehen sich ausschliesslich auf den Schussflug. Der Sichtfeldtest mit der Ausgangsposition des jeweiligen Schritts stimmt bei jedem fälligen Blick mit dem beobachteten Informationsstand überein. «Reaktion» ist die Basisreaktion in Schritten nach `Keeping.ReactionTime`, vor etwaigen Zu- und Abschlägen durch Bewegung oder Vorbereitung.

| Startwert · Tor | Torhüter | X/Y beim Kopfball | Gesehen bis Kopfball | Schritte bis Tor | Blicke und Schuss gesehen | Reaktion |
| --- | --- | --- | --- | --- | --- | --- |
| 58 · 22012 | 320 | 2012/35129 | 21998 | 9 | +4 ja | 6 |
| 65 · 11460 | 426 | 102947/36162 | 11440 | 17 | +8 nein | 7 |
| 76 · 17008 | 56 | 2427/28898 | 17000 | 7 | kein Blick | 8 |
| 110 · 39285 | 109 | 102500/32995 | 39265 | 12 | +2 ja | 8 |
| 110 · 70749 | 109 | 3006/34653 | 70728 | 13 | +2 nein, +12 nein | 8 |
| 137 · 107992 | 533 | 102283/33484 | 107963 | 16 | +9 nein | 8 |

Nur in zwei Fällen wird der Kopfballflug vor dem Tor neu erfasst. Bei Startwert 76 ist bis zum Tor kein weiterer Blick fällig. In den übrigen drei Fällen liegt der Ball beim fälligen Blick ausserhalb des Sichtfelds.

### Kontakt bei Startwert 137

| Startwert · Tor | Kontakt | Torhüter | Zuletzt gesehen | Schritte seit Sicht | Seitlich | Basis | Reichweite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 137 · 107992 | 107986 | 533 | 107963 | 23 | 1639 | 406 | 1791 |

Die letzte Beobachtung betraf die Flanke. Beim Kontakt war sie bereits 23 Schritte alt. `Keeping.ReachAt` berechnet den Sprung anhand des tatsächlichen Flugalters und gewährt einen Vorbereitungsvorteil für den Schuss. Die Streckung verlangt dabei keine Beobachtung des neuen Flugs. Die isolierte Kontaktprobe mit denselben Positionen und einem auf null gesetzten Flugalter erreicht den Ball nicht. Das ist ein Test der Reichweitenformel. Er zeigt keine alternative Partie.

`BallPhysics.WouldEnterGoal` bestätigt, dass bereits der unbeeinflusste Flug aufs Tor führte. Der Torhüter berührt den Ball, danach überquert dieser die Linie. Die Engine setzt den Erfolg der Abwehr beim Tor zurück. Das gespeicherte Ereignis `Save / False` ist deshalb schlüssig. Der Befund belegt keine Ursache des Tores durch die Berührung.

## Ansatzpunkte für E1

- ME-10, ME-11 und ME-41. Die aktive Streckung auf den neuen Schussflug braucht eine beobachtete Grundlage. Körperkontakte und bereits eingeleitete Bewegungen bleiben physisch möglich. Ein Test sollte zwei bis zum Kontakt identische Beobachtungen mit abweichender verdeckter Flugbahn vergleichen.
- ME-12, ME-15, ME-16 und ME-50. Ein anspielbarer Mitspieler kann schon vor der Ausführung in Ballnähe laufen. Der Eckschütze kann dann eine sichtbare, erreichbare kurze Option anhand von Gegnerdruck, Passweg und Torgefahr mit der Flanke vergleichen. Das erfordert auch einen Test der gegnerischen Deckung und einer zugestellten kurzen Option.
- ME-25. Die vier Luftduelle und die beiden unterschiedlichen Gründe für ein ausgebliebenes Luftduell eignen sich als Szenentests. Aus sechs erfolgreichen Abschlüssen folgt keine allgemeine Aussage zur Erfolgswahrscheinlichkeit von Kopfbällen.

## Nachvollziehen

Im Ordner mit den Messdaten `4BC` und diesem Unterordner `Ursache` läuft die Wiederholung mit `bash Ursache/Wiederholen.sh 4BC`. Bei einem separaten Berichtsordner ist dessen Pfad das zweite Argument. Das Skript vergleicht alle drei CSV-Dateien byteweise. Mit `python3 -B Ursache/Pruefen.py` werden die Tabellen und die fachlichen Prüfungen erneut erzeugt. Voraussetzung für die Wiederholung sind das .NET-8-SDK und für die Tabellen Python 3.
