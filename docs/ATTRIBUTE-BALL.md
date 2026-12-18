# Ballkontakte und Attributwirkung in E1

Die Messung zu ME-05, ME-14, ME-22, ME-32 und ME-33 prüft die Ausführung eines gewählten Ballkontakts. Der [Versuch im Labor](../Assets/FootballLegacy/Simulation/Match/Ball/BallProbes.cs) ruft dieselbe [Kontaktberechnung](../Assets/FootballLegacy/Simulation/Match/Ball/Kicking.cs) wie die Vollsimulation auf. Die Abnahme ganzer Partien nach Kapitel 11.9 und 27 folgt in Paket 4.

## Messverfahren

Je Paar verwenden beide Spieler dasselbe Profil. Bei einem von ihnen steigt genau das geprüfte Attribut um fünf Punkte. Die Versuche starten in der Feldmitte mit Blick in die positive x-Richtung auf trockenem Rasen, ohne Laufbewegung, Müdigkeit, Druck oder Regen. Der Startwert des Profils ist 7, die Stärke 65, das Alter 23. Feldspieler haben die Hauptposition zentrales Mittelfeld, Torhüter die Hauptposition Torhüter.

- **Zielgrösse.** Der absolute Querfehler gibt an, um wie viele Millimeter die Anfangsrichtung auf 10 Metern Vortrieb seitlich abweicht. Die Berechnung je Kontakt ist `abs(10000 × VY / VX)` mit ganzzahliger Division. Diese Projektion trennt die Richtung von der Geschwindigkeit und gilt auch für kurze Berührungen im Dribbling. Die Messreihe startet mit 197309. Der Laborwert `Change` ist der Mittelwert der gepaarten Differenzen aus Ausgangsfehler minus Fehler nach der Erhöhung. Ein positiver Wert zeigt bessere Präzision.
- **Schärfe.** Die Regeltests vergleichen zusätzlich die Spannweite der Geschwindigkeitskomponente in Zielrichtung in Millimetern je 50 ms. Eine kleinere Spannweite bedeutet geringere Streuung der Schärfe.
- **Kontrolle.** Mit einer zweiten Zufallsfolge ab 1559 führt das Paar eine sachfremde Aktion aus. Für Feldspieler ist das ein Einwurf, für das Attribut «Weite Einwürfe» ein Pass in den Fuss. Bei «Mitspielen mit dem Fuss» dient ein Abwurf als Kontrolle, bei «Abwurf» und «Abschlag» ein Fusspass. Der Laborwert `UnrelatedChange` mittelt die Summe der absoluten Änderungen von VX, VY und VZ pro Kontrollkontakt. Ziel ist exakt 0. Damit kann sich eine Änderung in einer Richtung nicht durch die Gegenrichtung aufheben.

## Build A · Messwerte für 256 Paare je Attribut

Die Tabelle dokumentiert **Build A** vor der Anpassung von Passstärke, Querfehlern und Schüssen. Für jeden neueren Stand gilt der Abschnitt «Wirkungsmessungen» in `report.md` des jeweiligen Laufordners. Der [Laborbefehl](../tools/MatchLab/Program.cs) `effects <Laufordner> 256` ergänzt den Bericht mit den Daten desselben Builds. Die einzelnen Messwerte stehen in `evidence.json`.

Die [Regeltests](../dotnet/Simulation.Tests/Match/Ball/KickingTests.cs) berechnen den Zielwert unabhängig vom Labor aus den Einzelkontakten und prüfen die Übereinstimmung vor dem Runden. Die 15 Kontrollwerte waren jeweils 0. Der Laboraufruf verlangt mindestens 100 Paare.

| Attribut | Geprüfte Aktion | Querfehler in mm, vorher → +5 | Spannweite in mm je Schritt, vorher → +5 |
| --- | --- | ---: | ---: |
| Ballannahme (`FirstTouch`) | Ball beim Dribbling vorlegen | 498,5 → 417,5 | 34 → 26 |
| Dribbling (`Dribbling`) | Ball beim Dribbling vorlegen | 498,5 → 367,4 | 34 → 22 |
| Passen (`Passing`) | Pass in den Fuss, 11 m | 475,7 → 351,6 | 95 → 71 |
| Flanken (`Crossing`) | Flanke, 11 m | 429,8 → 304,2 | 135 → 97 |
| Abschluss (`Finishing`) | Innenseite, 11 m | 761,1 → 572,0 | 231 → 175 |
| Weitschüsse (`LongShots`) | Vollspann, 23 m | 969,4 → 719,3 | 288 → 214 |
| Kopfballspiel (`Heading`) | Kopfball aus 1,75 m Höhe, 11 m | 615,8 → 365,2 | 104 → 62 |
| Technik (`Technique`) | Steilpass, 11 m | 477,8 → 403,1 | 123 → 103 |
| Freistösse (`FreeKicks`) | Direkter Freistoss, 22 m | 919,1 → 668,4 | 273 → 199 |
| Eckbälle (`Corners`) | Eckball, 28 m | 531,3 → 406,4 | 211 → 163 |
| Elfmeter (`Penalties`) | Strafstoss, 11 m | 798,4 → 610,4 | 281 → 215 |
| Weite Einwürfe (`LongThrows`) | Einwurf aus 1,80 m Höhe, 15 m | 353,3 → 227,4 | 87 → 57 |
| Abschlag (`Kicking`) | Abstoss, 44 m | 357,1 → 231,4 | 191 → 125 |
| Mitspielen mit dem Fuss (`Footwork`) | Pass des Torhüters in den Fuss, 11 m | 325,8 → 200,2 | 66 → 41 |
| Abwurf (`Throwing`) | Abwurf aus 1,75 m Höhe, 22 m | 279,3 → 153,8 | 89 → 50 |

## Weitere Wirkungen und Grenzen

Die Ballannahme und das Dribbling beeinflussen auch den Abstand, den der Ball beim nächsten Kontakt zurücklegt. Die Technik geht bei Schlenzern in Auswahl und Effet ein. Hohe Bälle führen beim Abschluss zum Kopfball. Druck, Stellung zum Ziel, Tempo, schwacher Fuss, Rasen, Regen und Müdigkeit beeinflussen die Streuung. Gesonderte Tests variieren diese Faktoren einzeln.

Die [Ballphysik](../Assets/FootballLegacy/Simulation/Match/Ball/BallPhysics.cs) berechnet danach Flug, Rollen und Abpraller. Ein Treffer setzt den vollständigen Übertritt über die Torlinie voraus. Die [Physiktests](../dotnet/Simulation.Tests/Match/Ball/BallPhysicsTests.cs) prüfen unter anderem die Reihenfolge von Kontakten mit dem Torrahmen und dem Linienübertritt innerhalb eines Schritts.

## Elfmeterschiessen nach Verlängerung

Bei einem unentschiedenen K.-o.-Spiel nach beiden Hälften der Verlängerung beginnt das [Elfmeterschiessen](../Assets/FootballLegacy/Simulation/Match/Ball/Shootout.cs) gemäss ME-52. Beide Mannschaften schiessen auf das rechte Tor. Ein reproduzierbarer Losentscheid bestimmt die Reihenfolge. Aktive Spieler treten in gleich grossen Gruppen an. Alle Berechtigten schiessen einmal, bevor sich die Reihenfolge wiederholt.

Die ersten fünf Versuche je Mannschaft enden vorzeitig, sobald der Rückstand uneinholbar ist. Bei Gleichstand nach fünf Versuchen folgen vollständige Paare. Der Torhüter kann den Ball fangen oder ablenken. Abpraller bleiben im Spiel, bis der Ball stillsteht oder das Feld verlässt. Ein Treffer erfordert den vollständigen Übertritt über die Torlinie. Jeder Versuch erhält ein eigenes Ereignis `Shootout`. Treffer erhöhen ausschliesslich `PenaltyShootout`. Die [Regeltests](../dotnet/Simulation.Tests/Match/Ball/ShootoutTests.cs) prüfen den Übergang zur Entscheidung, die Schützenfolge, Torlinie und Torrahmen, Paraden, Statistik und Wiederholbarkeit.
