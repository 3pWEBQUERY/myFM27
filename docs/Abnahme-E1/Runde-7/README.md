# 4I · Ballführung, Abschluss und Parade

**4I bleibt gesperrt.** 60 von 73 Prüfzeilen sind erfüllt, zwölf verfehlt und eine offen. Gegenüber 4H sind das drei erfüllte Kriterien weniger. Die Liga liefert weniger Tore und deutlich mehr Distanzschüsse. Die Häufung von Tormustern bleibt in sechs von 36 Team-Saisons zu hoch. ME-07 und ME-83 gelten unverändert.

[4H](Basis.md) · [4I](Kandidat.md) · [Vergleich](Vergleich.md) · [23 Tore aus 19 Partien in ME-82](Tore-4I.md)

## Was die Korrektur bewirkt

Mit `2869aa7` sehen die Spieler vor ihrer Entscheidung dieselben Ausgangspositionen innerhalb eines Schritts. Sichtfeld, Erinnerung und Reaktionszeiten bleiben individuell. Die Ballführung berücksichtigt den Vorsprung des Balls und den Druck beim gestreckten Kontakt. Verlagerungen folgen sichtbaren Laufwegen. Bei einem flachen Schuss von hinten durch das eigene Standbein muss der Schütze den Ball erst seitlich vorlegen. Für die Parade zählt nur die Zeit bis zum Kontakt. Details und die zugehörigen PRD-IDs stehen im [Status](../../STATUS.md).

- In Szene 15 ging der Ball in den ersten 25 Schritten bei 4H in 82 von 87 anfänglichen Dribblings ohne unmittelbare Gegnernähe verloren, bei 4I in drei von 84. Gezählt wurden frei laufende Bälle über 1,45 m vom Spieler entfernt, ohne Aktion eines Gegners, Abspiel, Schuss oder Unterbrechung. Alle Gegner waren mehr als 1,75 m von Ball und Spieler entfernt. Über alle 100 Versuche stieg die Zahl der Versuche mit Abschluss von 15 auf 24.
- Bei 2 640 Strafstössen mit identischen Anfangsimpulsen stieg die Zahl der Treffer von 1 848 auf 2 040. Die isolierte Korrektur der Torwartzeit und 4I lieferten dieselben Resultate. Die Liga wird separat gezählt. Dort wurden 50 von 64 Strafstössen verwandelt, entsprechend 78,125 %. Die Anzahl Strafstösse je Partie bleibt zu gering.

## Ligavergleich

Verwendet wurden die gleichen 396 Paarungen und Startwerte 42 bis 437 in drei vollständigen Serien. Ergebnisse, Verläufe und ein erneuter Durchlauf für die Schussdaten stimmen innerhalb jeder Fassung bei allen 396 Paarungen überein. Zwischen den Fassungen änderten sich alle Verläufe.

| Beobachtung | 4H | 4I |
|---|---:|---:|
| Tore | 994 | 894 |
| Tore je Spiel | 2,510 | 2,258 |
| Schüsse | 9 062 | 9 956 |
| Schüsse aus dem Strafraum | 4 972 | 4 746 |
| Anteil aus dem Strafraum | 54,87 % | 47,67 % |
| Schüsse von ausserhalb nach Dribbling | 2 730 | 4 078 |
| Schüsse von ausserhalb ohne Dribbling | 1 360 | 1 132 |
| Schüsse aufs Tor | 3 022 | 2 984 |
| Erwartete Tore aus Schüssen | 1 009,067 | 1 035,653 |
| Einem Schuss zugeordnete Tore | 929 | 835 |
| Ecken je Team | 3,991 | 4,438 |
| Team-Saisons über 15 % | 6 | 6 |
| Höchster Musteranteil | 29,41 % | 25,00 % |

Die Dribbelspalte erfasst mindestens einen protokollierten Dribbelkontakt seit Ballgewinn, Spielfortsetzung oder vorigem Schuss. Die Zahlen beschreiben den gemeinsamen Effekt der Änderungen. Die Verteilung allein belegt keine einzelne Ursache. Bei schnellen zentralen Angriffen mit höchstens einem Pass und zugeordnetem Abschluss folgten 54 von 102 Toren auf eine Rückeroberung innerhalb einer Sekunde. Bei 4H waren es 77 von 128.

Der höchste Musteranteil betrifft Team 2 in Serie 3. Drei von zwölf Toren fielen nach schnellen zentralen Angriffen mit höchstens einem Pass und Vollspannabschluss. Ein rechnerischer Vergleich verteilt die beobachteten Tormuster ohne Zurücklegen auf die unveränderten Saisontorzahlen der Mannschaften. Die erwartete Zahl von Überschreitungen liegt unter dieser Annahme bei 7,40 für 4I und 6,97 für 4H. Dieses Modell dient zur Einordnung. Es beweist keine Unmöglichkeit und ändert weder die Klassifikation noch die Freigabegrenze.

## Prüfung und offene Punkte

```text
Test Run Successful.
Total tests: 953
     Passed: 953
 Total time: 51.5964 Seconds
Bericht/report.md · 396 Partien je Modus · 60/73 Kriterien erfüllt · gesperrt.
```

Alle 30 Szenen erreichten bei je 100 Versuchen ab 42 die Vorgaben, ebenso bei je 500 ab 2242. Hinzu kamen 500 Stärkespiele, 27 Taktiken mit je 100 Partien, 100 Pressingpaare, 51 Attribute und neun Anweisungen. Die höchste Taktiksiegquote betrug 47 %. Keine dieser Zusatzpartien floss in die Ligawerte ein. 200 Zielschritte aus 157 verschiedenen Partien wurden technisch reproduziert. Die menschliche Beurteilung aller 200 Szenen steht aus.

Die vollständige Messung mit mindestens 10 000 Partien je Fassung steht aus. Bereits abgeschlossene Team-Saisons bleiben gemäss [Prüfverfahren](../../MESSPROTOKOLL-E1.md) einzeln massgeblich. Weitere Saisons beseitigen die sechs Überschreitungen dieses Stands nicht. Auch die Prüfung im Unity-Editor auf dem Mac bleibt offen.

Nach der Messung wurden zwei Fehler isoliert. Bei einem Aufprall kann die Torwartprüfung die Richtung nach dem Kontakt auf die Zeit davor übertragen. Bei freier Bahn bewertet ein dribbelnder Spieler einen zurückfallenden Verfolger wie einen aufschliessenden. Die separaten Korrekturen sind in 4I noch nicht enthalten.
