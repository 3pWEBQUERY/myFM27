# E1 · Bewegung, Zweikämpfe und Torhüter

Die [Bewegungsregeln](../Assets/FootballLegacy/Simulation/Match/Motion/Motion.cs), [Zweikämpfe](../Assets/FootballLegacy/Simulation/Match/Motion/Duels.cs) und [Torhüteraktionen](../Assets/FootballLegacy/Simulation/Match/Motion/Keeping.cs) verwenden 26 Attribute. Die folgenden Messungen betreffen ME-05, ME-20, ME-21, ME-24 bis ME-27, ME-29 und ME-40 bis ME-42.

## Vergleich mit fünf zusätzlichen Punkten

Die [Labormessung](../Assets/FootballLegacy/Simulation/Match/Motion/MotionProbes.cs) erstellt pro Versuch einen Spieler und einen Gegner. Für den zweiten Durchgang behält sie Profil, Stellung, Gegner und Zufallsstrom bei und erhöht genau ein Attribut um fünf Punkte. Die Ausgangswerte lassen diese Steigerung ohne Begrenzung zu. Der Startwert der Versuchsreihe ist `0x464c4d4f54494f4e`.

Die letzte Spalte zeigt die mittlere gerichtete Änderung der ersten Fassung im isolierten .NET-8-Testlauf unter Linux mit je 100 Versuchspaaren. Für den aktuellen Kandidaten gelten die Messwerte aus dem [Labor](../tools/MatchLab/README.md) im Bericht nach `effects`. Eine kleinere Abweichung, Verdrängung oder Ermüdung zählt als positive Wirkung. Bei Aggressivität wird die Zunahme der Fouls gemessen. Ein Schritt dauert 50 ms. Richtungsanteile sind auf 1000 normiert.

| Attribut | Zielkennzahl | Änderung |
| --- | --- | ---: |
| Antritt · Acceleration | Zurückgelegte Millimeter nach acht Schritten aus dem Stand | 179,64 |
| Schnelligkeit · Pace | Vorwärtsgeschwindigkeit in mm je Schritt nach 45 Schritten | 45 |
| Beweglichkeit · Agility | Seitlicher Anteil der Körperrichtung im ersten Schritt einer 90°-Drehung | 62,77 |
| Ballannahme · FirstTouch | Anteil der Ausrichtung zum Tor nach seitlicher Ballannahme | 153,51 |
| Mitspielen mit dem Fuss · Footwork | Ausrichtung zum Tor bei der Ballannahme des Torhüters | 149,94 |
| Kraft · Strength | Millimeter weniger Verdrängung beim Schulterkontakt | 12,42 |
| Balance · Balance | Millimeter weniger Verdrängung beim Schulterkontakt | 8,44 |
| Ausdauer · Stamina | Ermüdungspunkte weniger nach zehn Minuten Pendellauf | 0,85 |
| Grundfitness · NaturalFitness | Ermüdungspunkte weniger nach zehn Minuten Pendellauf | 0,61 |
| Robustheit · Resilience | Ermüdungspunkte weniger nach zehn Minuten Pendellauf | 0,40 |
| Sprint-Erholung · SprintRecovery | Gewonnene Reservepunkte nach vier Sekunden Gehen, Skala 0–1000 | 136 |
| Zweikampf · Tackling | Saubere Ballgewinne je 128 Angriffe auf den Ball | 10,09 |
| Antizipation · Anticipation | Saubere Ballgewinne je 128 Angriffe auf den Ball | 4,75 |
| Dribbling · Dribbling | Vergebliche Zugriffe des Gegners je 128 Zweikämpfe | 10,19 |
| Aggressivität · Aggression | Fouls einschliesslich taktischer und rücksichtsloser Eingriffe je 128 Zweikämpfe | 1,07 |
| Mut · Bravery | Gewonnene Luftduelle je 128 Versuche | 7,11 |
| Sprungkraft · Jumping | Gewonnene Luftduelle je 128 Versuche | 3,34 |
| Stellungsspiel im Tor · GoalPositioning | Millimeter weniger seitliche Abweichung von der Verbindung Ball–Tormitte | 105,07 |
| Strafraumbeherrschung · CommandOfArea | Gewünschtes Anlauftempo in mm je Schritt beim Abfangen einer Flanke | 50 |
| Herauslaufen · RushingOut | Zusätzliche Millimeter vor der Torlinie als Ziel beim Eins-gegen-eins | 920 |
| Flanken abfangen · ClaimingCrosses | Gefangene Flanken je 60 Flugbahnen | 4,86 |
| Fangsicherheit · Handling | Gefangene Schüsse je 60 Flugbahnen | 1,97 |
| Reflexe · Reflexes | Abgewehrte oder gefangene Schüsse je 60 Flugbahnen | 5,62 |
| Eins-gegen-eins · OneOnOnes | Gestoppte Bälle beim Dribbling je 60 Anläufe | 2,41 |
| Elfmeter halten · SavingPenalties | Gehaltene oder abgewehrte Elfmeter je 60 Flugbahnen | 2,58 |
| Fausten · Punching | Summe der Vorwärtsgeschwindigkeiten gefausteter Bälle in mm je Schritt über 60 Flanken | 4023,80 |

## Kontrollmessung und Grenzen

Für Kraft und Balance dient die Laufstrecke nach 45 geraden Schritten als unabhängige Kontrolle. Bei allen übrigen Attributen dient die seitliche Verdrängung im Schulterkontakt als Kontrolle. Beide Kontrollszenen beginnen jeweils mit einem frischen Spieler. Der Mittelwert der **absoluten** Abweichung betrug bei allen 26 Attributen 0 mm. Gegenläufige Effekte können sich bei dieser Berechnung nicht aufheben.

Die [Tests](../dotnet/Simulation.Tests/Match/Motion/) prüfen die Messreihe, eine weitere feste Ausgangslage pro Attribut und Grenzfälle der Bewegung. Die Laufstrecke summiert den zurückgelegten Weg je Schritt in Millimetern. Eine Positionskorrektur nach Körperkontakt erhöht sie nicht. Die Sprintreserve erholt sich bei geringer Laufgeschwindigkeit. Die längere Ermüdung bleibt bestehen und begrenzt Höchsttempo und Ballkontrolle.

Die Einzelszenen belegen die Wirkung in den beschriebenen Situationen. Die tatsächliche Laufstrecke von 105–116 km pro Mannschaft und die Abnahme über mindestens 10 000 Partien sind in Paket 4 gesondert nachzuweisen.
