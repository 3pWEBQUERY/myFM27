# ME-81 · 30 Szenentests für E1

Die PRD legt Anzahl und vier Pflichtsituationen fest. Die Korridore in diesem Dokument sind vor dem ersten Lauf formulierte Hypothesen für die beschriebenen Spielsituationen. Sie stammen aus der Geometrie und den Handlungsoptionen der jeweiligen Szene. Für die Freigabe in Paket 4 gelten zusätzlich alle Zielwerte aus Kapitel 11.9 und 27.

**Eingabestand.** [MatchScenes.txt](../Assets/StreamingAssets/FootballLegacy/MatchScenes.txt) · Version 1 · SHA-256 `2007e6c9a5563500046556967744cd602ca23410610261f6679118fa085a5f60`. Das Labor und der 2D-Debugger verwenden denselben [Szenenstart](../Assets/FootballLegacy/Simulation/Match/Scenarios/SceneSuite.cs). Für den Build-Vergleich müssen Szenendatei, Weltdaten, Paarung, Versuchsanzahl und Startwerte übereinstimmen. Änderungen an den Erwartungen erfordern eine eigenständige Begründung und einen neuen Vergleichsstand.

## Messverfahren

- Je Versuch beginnt eine neue Vollsimulation mit den Vereinen 1 und 2 der Standardwelt. Beide spielen im 4-4-2. Die 22 Startpositionen, Laufrichtungen und die Balllage kommen aus der Szenendatei. Jeder weitere Schritt erfolgt in der Match-Engine mit 20 Schritten pro Spielsekunde.
- Für jede Szene wird dieselbe Folge aufeinanderfolgender Startwerte verwendet. Der erste Startwert gehört zum ersten Versuch. Im Bericht stehen Versuchszahl, Erfolge, beide Grenzen und der jeweils erste beobachtete Startwert mit und ohne Treffer. Der Index im Programm ist die Szenennummer minus eins.
- Die Beobachtung beginnt nach dem Setzen der Szene. Sie endet mit dem ersten Tor, dem nächsten Spielunterbruch, dem Periodenende oder dem Ablauf des Zeitfensters. Ein Tor am Ende zählt mit. Bei der Strafstossszene beendet eine erfolgreiche Parade den Versuch. Geht der Ball nach dem Kontakt noch durch denselben Schuss ins Tor, zählt der Treffer. Ein Nachschuss nach dem Kontakt gehört nicht mehr zum Versuch.
- Ein Treffer bedeutet, dass das angegebene Ereignis der beobachteten Mannschaft mindestens einmal eintrat. Der Gegenfall umfasst alle übrigen Verläufe einschliesslich erfolgloser oder ausbleibender Aktionen. Jeder Versuch zählt genau einmal. Der Anteil des Gegenfalls ergibt sich aus 100 % abzüglich des Trefferanteils.
- Bei weniger als 100 Versuchen je Szene bleibt die Freigabe gesperrt. Für grössere Stichproben und genau 100 Versuche gelten die Grenzen einschliesslich beider Endpunkte. Verglichen werden die exakten Anzahlen durch ganzzahlige Kreuzmultiplikation. Die kurzen technischen Tests prüfen die Auswertung und die Wiederholbarkeit, die eigentliche Verteilungsprüfung erfolgt im Labor.
- Schüsse und Zweikämpfe zählen bereits als Versuch. Ein Schuss aufs Tor erfordert das entsprechende Erfolgsmerkmal der Engine. Bei Pässen zählt eine bestätigte Ankunft. Flanken zählen als ausgeführte Hereingaben, Kopfballabschlüsse als Schüsse mit Kopfballtechnik. Ballgewinn und Tor erfordern das jeweilige Ereignis. Eine Parade erfordert einen Torwartkontakt mit erfolgreicher Abwehr eines Schusses aufs Tor. Ein am Tor vorbeifliegender Ball kann auch dann keine Parade ergeben, wenn ihn der Torwart fängt.

## Vorab festgelegte Erwartungen

| Nr. | Situation | Fenster | Gesuchtes Ereignis | Anteil | Begründung |
| ---: | --- | ---: | --- | ---: | --- |
| 01 | Konter zwei gegen eins | 10 s | Heim · Schuss | 35–95 % | Zwei Angreifer können den einzelnen Verteidiger überspielen. Der Weg zum Tor lässt Zeit zur Rückkehr der Abwehr. |
| 02 | Ecke von links | 8 s | Heim · Schuss | 5–50 % | Die Strafraumbesetzung erlaubt Abschlüsse, der erste Kontakt gehört oft der Abwehr. |
| 03 | Pressingfalle an der Seitenlinie | 6 s | Gast · Ballgewinn | 20–90 % | Die Seitenlinie und zwei nahe Gegner begrenzen die Passwinkel. |
| 04 | Eins gegen eins vor dem Tor | 6 s | Heim · Tor | 12–78 % | Der Angreifer hat Raum zum Abschluss, der Keeper kann den Winkel verkürzen. |
| 05 | Freier Aufbau im Zentrum | 5 s | Heim · Angekommener Pass | 45–100 % | Im Spielaufbau stehen mehrere kurze Anspielstationen ohne direkten Gegner bereit. |
| 06 | Pressing auf den Innenverteidiger | 5 s | Gast · Ballgewinn | 15–90 % | Der Stürmer kann den Innenverteidiger bereits beim ersten Kontakt stören. |
| 07 | Flügel frei vor der Grundlinie | 6 s | Heim · Flanke | 8–100 % | Auf dem Flügel ist der Weg zur Grundlinie frei, zwei Spieler besetzen die Mitte. |
| 08 | Abschluss aus dem Halbraum | 5 s | Heim · Schuss | 25–100 % | Ein schräger Weg zum Tor erlaubt sowohl einen Abschluss als auch einen Querpass. |
| 09 | Distanzschuss vor tiefem Block | 5 s | Heim · Schuss | 3–75 % | Aus über 20 Metern stehen mehrere Gegner zwischen Ball und Tor. |
| 10 | Spitzer Winkel am kurzen Pfosten | 5 s | Heim · Tor | 0–38 % | Die sichtbare Toröffnung ist eng, der Keeper deckt den kurzen Pfosten. |
| 11 | Schulterduell im Strafraumvorfeld | 3 s | Gast · Zweikampf | 30–100 % | Ballführender und Gegner starten weniger als einen Meter voneinander entfernt. |
| 12 | Gegenrichtung unter Druck | 5 s | Heim · Ballgewinn | 13–92 % | Der Gast hat den Ball im direkten Zugriff eines heimischen Mittelfeldspielers. |
| 13 | Freie Lücke am Strafraum | 5 s | Heim · Schuss aufs Tor | 15–85 % | Die beiden Innenverteidiger stehen weit auseinander. Ein freies Schussfeld erhöht die Chance auf einen Schuss aufs Tor. |
| 14 | Rückraum unter Gegnerdruck | 5 s | Heim · Angekommener Pass | 10–90 % | Ein Gegner verkürzt den Abstand zum Mittelfeldspieler. Ein Ausweg bleibt über den Flügel. |
| 15 | Verfolgter Konter auf rechts | 8 s | Heim · Schuss | 15–95 % | Der zurückeilende Verteidiger kann den Ballführenden seitlich stellen. |
| 16 | Überzahl des Gastes im Zentrum | 6 s | Gast · Angekommener Pass | 35–100 % | Die Gäste haben im Zentrum Zeit, aus mehreren Passoptionen zu wählen. |
| 17 | Anstoss mit kurzer Ablage | 5 s | Heim · Angekommener Pass | 70–100 % | Die Abstandsregel schützt die Ablage, ein Mitspieler steht unmittelbar hinter dem Ball. |
| 18 | Abstoss gegen hohes Pressing | 8 s | Heim · Angekommener Pass | 15–95 % | Der Gegner deckt beide Innenverteidiger. Es bleibt die Wahl zwischen flachem Aufbau und langem Ball. |
| 19 | Einwurf an der Mittellinie | 5 s | Heim · Angekommener Pass | 40–100 % | Ein naher Mitspieler ist anspielbar, der Gegner steht tiefer. |
| 20 | Einwurf am eigenen Strafraum | 6 s | Gast · Ballgewinn | 5–85 % | Der Einwurf muss nahe der eigenen Grundlinie an einem eng gedeckten Mitspieler vorbeikommen. |
| 21 | Direkter Freistoss vor der Mauer | 6 s | Heim · Schuss aufs Tor | 10–85 % | Eine Vierermauer schränkt das direkte Schussfenster ein. |
| 22 | Indirekter Freistoss im Halbfeld | 6 s | Heim · Angekommener Pass | 20–100 % | Die indirekte Ausführung begünstigt den Pass vor einem Abschluss. |
| 23 | Strafstoss nach Foul | 4 s | Heim · Tor | 60–92 % | Eine einzelne Paarung von Schütze und Keeper kann vom ligaweiten Mittel abweichen. Der Korridor aus Kapitel 11.9 gilt separat. |
| 24 | Schiedsrichterball in der eigenen Hälfte | 6 s | Heim · Angekommener Pass | 30–100 % | Bis zur Freigabe des Balls darf der Gegner den Empfänger nicht bedrängen. |
| 25 | Ecke von rechts zum Kopfball | 8 s | Heim · Kopfballabschluss | 2–55 % | Die hohe Hereingabe muss erst einen Angreifer in erreichbarer Kopfballhöhe finden. |
| 26 | Flacher Ball in die Tormitte | 2 s | Gast · Parade | 65–100 % | Ein zentraler, flacher Ball verlangt dem Torhüter kaum seitliche Bewegung ab. |
| 27 | Schuss am langen Pfosten vorbei | 2 s | Heim · Tor | 0–5 % | Die Flugbahn führt am Tor vorbei. Für einen Treffer wäre eine Ablenkung nötig. |
| 28 | Hohe Flanke in den Fünfmeterraum | 5 s | Heim · Kopfballabschluss | 1–65 % | Die Flanke sinkt im erreichbaren Bereich von Stürmer und Keeper. |
| 29 | Steilpass durch den Abwehrkanal | 9 s | Heim · Schuss | 10–95 % | Der Angreifer läuft in den Kanal, die Abwehr kann den Passweg noch schliessen. |
| 30 | Ballgewinn im Passweg | 4 s | Gast · Ballgewinn | 35–100 % | Ein gegnerischer Mittelfeldspieler steht direkt im Weg eines flachen Passes. |

## Datenformat

Jedes mit `@` beginnende Raster enthält der Reihe nach die Plätze 0 bis 10 der Heimmannschaft und 11 bis 21 des Gastes. Die Plätze 0 und 11 gehören den Torhütern. Heim greift von links nach rechts an, der Gast in Gegenrichtung. Die linke obere Feldecke ist der Ursprung. Spielerkoordinaten sind in Dezimetern gespeichert, die Simulation rechnet in Millimetern. Bewegte Spieler erhalten zusätzlich die beiden Geschwindigkeitskomponenten in Millimetern je Schritt und schauen in Laufrichtung.

Die Szenenzeilen enthalten Nummer, Name, Raster, letzten Ballkontakt, Standard, Zeitfenster in Sekunden, beobachtete Mannschaft, Ereignis, untere und obere Grenze in Promille sowie geänderte Spielerpositionen. Ohne Flugbahn bezeichnet der Ballkontakt den aktuellen Besitzer oder den Schützen des Standards. Bei den Szenen 26 bis 30 enthält die Zeile nach dem Pluszeichen zusätzlich die dreidimensionale Ballposition in Millimetern, den Geschwindigkeitsvektor in Millimetern je Schritt und die ausgeführte Aktion. Die Werte setzen den Ball bereits im Flug oder im Rollen ein.

Bei Ergebnissen ausserhalb eines Korridors lässt sich der Verlauf über die Szenennummer und den jeweiligen Startwert im Debugger untersuchen. Ein einzelner gelungener Versuch reicht für keine Verteilungsprüfung aus.
