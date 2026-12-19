# E1 · Wahrnehmung, Entscheidungen und Laufwege

ME-05, ME-10 bis ME-13, ME-15 und ME-16. Die [16 Rollen](../Assets/StreamingAssets/FootballLegacy/MatchRoles.txt) legen die Grundstaffelung, Laufbereitschaft, Aktionsvorlieben sowie Pressing- und Deckungsradien fest.

## Ablauf eines Entscheids

1. Das [Sichtfeld](../Assets/FootballLegacy/Simulation/Match/Decisions/PitchVision.cs) folgt der Körperrichtung. Ein Schulterblick erfasst den Raum dahinter. Nach Sichtverlust schreibt der Spieler die letzte beobachtete Bewegung kurz fort. Dann verwirft er die Beobachtung. Ein Seitenwechsel leert sein Gedächtnis für die vorige Aufstellung.
2. Die nächste Reaktion folgt nach 4 bis 20 Schritten zu je 50 ms. Konzentration und Antizipation verkürzen die Wartezeit. Müdigkeit und eine überraschende Änderung am Ball verlängern sie.
3. Bei Ballbesitz bewertet der Spieler [neun Aktionen](../Assets/FootballLegacy/Simulation/Match/Decisions/BallOptions.cs). Er vergleicht die erwartete Torgefahr mit dem Verlustrisiko aus Gegnerdruck, versperrtem Weg und veralteten Beobachtungen. Er berücksichtigt den Winkel zum Tor, freien Raum für ein Dribbling und die Länge der möglichen Pässe. Bei den fünf Passvarianten behält er pro Variante den besten bekannten Adressaten. Der Debugger erhält die Punktwerte. Der Wert −1000 kennzeichnet eine fehlende Anspielmöglichkeit.
4. [Ohne Ball](../Assets/FootballLegacy/Simulation/Match/Decisions/DecisionEngine.cs) bietet sich der Spieler kurz oder in der Tiefe an, hinterläuft am Flügel, rückt ein oder besetzt eine Strafraumzone. Gegen den Ball verfolgt er gegnerische Läufe, übergibt die Deckung an der Zonengrenze, schirmt das Zentrum ab oder sichert hinter dem pressenden Mitspieler. Bei freiem Ball läuft der nach eigener Wahrnehmung nächste Spieler zum erwarteten Treffpunkt.

Für den Treffpunkt mit einem freien Ball schätzt der Spieler aus der beobachteten Flugbahn, ab wann er den Ball erreichen kann. Bei hohen Bällen und langen Laufwegen hängt die Genauigkeit der Einschätzung von seiner Antizipation ab. Ballferne Mitspieler verschieben sich in ruhigerem Tempo.

Bei flachen Pässen prüft der Passgeber, ob ein sichtbarer Gegenspieler die Passlinie rechtzeitig kreuzen könnte. Für ein Zuspiel in den Fuss berücksichtigt er die Bewegung und den geschätzten Bremsweg des Empfängers. Bei eigenem Angriff sichert ein Innenverteidiger den zentralen Konterweg ab. Bei gegnerischem Ballbesitz verfolgt er startende Stürmer auch hinter der Abwehrlinie. Die [Szenentests zu Entscheidungen](../dotnet/Simulation.Tests/Match/Decisions/DecisionTests.cs) prüfen diese Regeln unabhängig von den 30 Laborreihen.

## Messverfahren und Messstand A

Die [Laborfunktion](../Assets/FootballLegacy/Simulation/Match/Decisions/DecisionProbes.cs) zieht aus den ersten 256 geeigneten Spielerprofilen der Standardwelt mit Zurücklegen. Jede Reihe beginnt mit dem Startwert `0x4d452d31302d3136`. Innerhalb eines Paars gelten dieselben Startwerte, Positionen und Bewegungen. Die [Tests](../dotnet/Simulation.Tests/Match/Decisions/DecisionProbeTests.cs) messen mindestens 100 Paare und vergleichen zwei Läufe zu je 256 Paaren auf identische Ergebnisse. Die folgenden Mittelwerte stammen aus dem .NET-8-Test unter Linux für Build A mit 256 Paaren pro Reihe (`Build/Paket-3/tests-a.log`, Simulationskennung beginnt mit `47A95FC91A42`).

Für die Beurteilung eines späteren Kandidaten gilt dessen eigener Bericht. Der Laborbefehl `effects <Laufordner> 256` ergänzt die Messwerte in `report.md` und die Nachweise in `evidence.json` im Laufordner. Der Build und die Daten müssen mit dem vorausgehenden Lauf übereinstimmen. Änderungen an Laufwegen und Zweikämpfen können insbesondere die Ergebnisse für Pressing und Zweikampfhärte verschieben.

Für einen Attributversuch wird ein einzelner Ausgangswert von höchstens 15 um fünf erhöht. Für eine Teamanweisung wird ein einzelner Regler von 25 auf 75 verschoben. Die übrigen Regler stehen bei 50. Alle Zielwerte sind so gerichtet, dass eine positive Differenz die erwartete Wirkung bestätigt. Die Differenzen sind je nach Kennzahl in Millimetern, Rechenschritten, Bewertungspunkten oder als Anteil angegeben.

Als unabhängige Kontrolle dient die Reaktionsdauer. Bei der Konzentration wird stattdessen die Bewertung des Passes in den Fuss verglichen, bei der Antizipation die Bewertung des Schusses. Die mittlere absolute Kontrollabweichung war bei allen 26 Reihen null. Diese Kontrolle prüft jeweils eine sachfremde Kennzahl. Sie erfasst keine möglichen Folgewirkungen über den weiteren Spielverlauf.

### Spielerattribute

| Attribut | Geprüfte Wirkung von +5 | Mittlere Änderung |
| --- | --- | ---: |
| Übersicht · Vision | Weniger Schritte bis zum nächsten Schulterblick | 10 |
| Konzentration · Concentration | Weniger Schritte bis zum nächsten Entscheid | 1,3164 |
| Antizipation · Anticipation | Verringerung des Ortsfehlers in mm nach 0,9 s geradlinigem Lauf im Rücken | 664,8047 |
| Entscheidungen · Decisions | Verringerung der Summe absoluter Bewertungsdifferenzen bei acht Paaren gleichartiger Schusslagen | 10,9922 |
| Flair | Bewertung des Dribblings | 2,4414 |
| Mut · Bravery | Bewertung eines Abschlusses ohne nahen Gegner | 2,2383 |
| Nervenstärke · Composure | Bewertung eines Abschlusses unter Gegnerdruck | 2,0000 |
| Entschlossenheit · Determination | Bewertung eines Steilpasses bei Rückstand | 2,5703 |
| Teamwork | Bewertung des Passes in den Fuss | 2,2148 |
| Ohne-Ball-Bewegung · OffTheBall | Weiter vorne liegendes Ziel eines Tiefenlaufs in mm | 1350 |
| Stellungsspiel · Positioning | Weniger seitlicher Abstand zur Laufspur des Gegners in mm | 375 |
| Deckung · Marking | Weniger Abstand in Längsrichtung zum gedeckten Angreifer in mm | 450 |
| Einsatzfreude · WorkRate | Gewünschtes Anlauftempo beim Pressen in mm je Schritt | 20 |
| Führungsqualität · Leadership | Seitliches Absichern hinter dem herausgerückten Mitspieler in mm | 956,7734 |
| Kommunikation · Communication | Bewertung eines angekündigten Abwurfs in den Lauf | 2,2813 |
| Dribbling | Bewertung des eigenen Ballvortrags | 2,4648 |
| Mitspielen mit dem Fuss · Footwork | Bewertung des Ballvortrags durch den Torhüter | 2,6094 |

Die Antizipationsreihe verwendet Spieler mit Übersicht bis 15. So fällt der nächste planmässige Schulterblick erst nach dem Messzeitpunkt an. Ergänzende Versuche zu Dribbling, Fussarbeit, Mut und Antizipation stehen bei den [Ballkontakten](ATTRIBUTE-BALL.md) und der [Bewegung](ATTRIBUTE-BEWEGUNG.md).

### Teamanweisungen

| Regler | Geprüfte Wirkung von 25 auf 75 | Mittlere Änderung |
| --- | --- | ---: |
| Mentalität · Mentality | Laufziel weiter vorne in mm | 3500 |
| Tempo | Bewertung des schnellen Abspiels in den Fuss | 10 |
| Breite · Width | Abstand des Laufziels zur Mittelachse in mm | 4725 |
| Passlänge · Passing | Abwertung einer kurzen Passoption | 3,1875 |
| Risiko · Risk | Bewertung des riskanten Abschlusses | 6 |
| Pressing · Press | Gewünschtes Anlauftempo bei rund 12 m Abstand in mm je Schritt | 161,3906 |
| Abwehrlinie · Line | Höhere Position des absichernden Verteidigers in mm | 6500 |
| Zweikampfhärte · Tackling | Zusätzlicher Foulanteil bei der [Grätsche](../Assets/FootballLegacy/Simulation/Match/Motion/Duels.cs) aus 1,43 m | 0,1133 |
| Zeitspiel · TimeWasting | Bewertung des Haltens | 12 |

Diese Versuche prüfen einzelne Entscheidungen in definierten Situationen. Die Wirkung auf ganze Partien und die Abnahme der Match-Engine über mindestens 10 000 Spiele bleiben separat nachzuweisen.
