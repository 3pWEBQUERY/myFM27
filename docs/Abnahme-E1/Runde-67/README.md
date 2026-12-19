# 4CB · Der Ball vor dem gegnerischen Fuss

**Die erste Saison schliesst 4CB aus.** Bei 132 Spielen je Modus und 365 Toren überschreiten drei von zwölf Vereinen die Mustergrenze. [Team 10](Beispiele.md) erzielt sechs seiner 25 Tore nach direktem, schnellem Aufbau durch die Mitte und Abschluss mit der Innenseite. Zwei dieser Treffer folgen auf einen Zweikampf mit Balleroberung, zwei auf einen Laufpass, einer auf einen Steilpass und einer auf einen Block. Gemäss F3 gehören sie alle zum selben Muster. Im Match-Labor [Spiel 117](Spiel-117.flrp) laden, Zielschritt 90162 wählen und neu starten. Spieler 500 gewinnt den Ball bei Schritt 90271, schiesst bei 90282 und trifft bei 90286.

## Ballübernahme ohne Zweikampf

Beim Dribbling oder Halten kann die Vorlage weiter als 1,12 m vom bisherigen Ballführer wegspringen. Ein Gegner ausserhalb der Zweikampfreichweite kann den Ball dann unmittelbar am Fuss kontrollieren. Es gelten die bisherigen Sperrzeiten. Der Ball muss am Boden rollen, im Sichtfeld und in Reichweite liegen und sich aus der eigenen Beobachtung ausreichend genau vorhersagen lassen. Körperkontakt mit einem ungesehenen Ball bleibt physikalisch möglich.

- In den ersten zwölf Partien von 4CA gab es 32 geometrisch passende Situationen. 30 waren gesperrt. Von den beiden übrigen erfüllte eine die zusätzliche Prognoseprüfung.
- In Partie 47 lag der Ball bei Schritt 30780 noch 1174 mm von Spieler 335 und 317 mm von Spieler 282 entfernt. Der Abstand der beiden Körper betrug 1330 mm. Spieler 282 übernimmt den Ball bei einem Schätzfehler von 81 mm einen Schritt früher.
- In Partie 50 lag die Schätzung des Gegners bei Schritt 65375 in 4CA um 547 mm daneben. Dieser Zustand rechtfertigt keine Übernahme. Bei der Wiederholung mit 4CB ändert sich bereits Schritt 65371. Spieler 539 sieht die Vorlage in Griffweite und übernimmt bei nur 15 mm Prognosefehler. Die späteren Zustände sind deshalb nicht direkt vergleichbar.

## Kontrollen

- Vier von acht neuen Tests scheiterten vor der Änderung. Danach bestanden 265/265 gezielte und 2544/2544 gesamte .NET-Tests. Statische Unity-Prüfung von 239 Dateien ohne Fehler und Warnungen. Der Mac-Editor ist hier nicht verfügbar.
- [Erste Saison](Liga.md) mit 10,9242 Schüssen und 4,5000 Ecken je Mannschaft und Partie. 50 von 73 Prüfzeilen erfüllt, darunter alle 30 Szenenreihen mit je 100 Versuchen. 126 der 132 Verläufe ändern sich gegenüber 4CA. Voll- und Schnelllauf stimmen überein.
- [Erste zwölf Spiele](Varianten.md) mit [348 erfolgreichen Seitenwechseln](Aktionen.md) gegenüber 127 in 4BP.
- Offline-Player mit 200 Ausschnitten aus 103 Partien und 32 200 Zuständen technisch geprüft. Vier Fenstergrössen ohne externe Anfragen und JavaScript-Fehler. Keine persönlichen Bewertungen.

## Vergleich mit und ohne taktische Erinnerung

Der vorab [festgelegte Paarvergleich](../../MESSPROTOKOLL-E1.md#4cb--paarvergleich-der-taktischen-erinnerung) verwendet für beide Reihen dieselbe Assembly, dieselben Daten und dieselben Paarungen. Die [Auswertung je Saison](Paarprobe.md) und die unabhängigen Nachzählungen für [eine Saison](Muster.md), [drei Saisons mit Erinnerung](Serie-Muster.md) und [drei ohne Erinnerung](Kontrolle-Muster.md) verwenden die ursprünglichen Grenzen.

In 352 der 378 Begegnungen nach den drei Auftaktspieltagen ändert sich der Verlauf. Mit Erinnerung überschreiten 6 der 36 Mannschaftssaisons die Grenze, ohne Erinnerung 7. Je nach Saison ist die Zahl höher, niedriger oder gleich. Die Stichprobe belegt eine Wirkung auf den Verlauf. Sie belegt keine verlässliche Verminderung der Musterhäufungen.

Zur unabhängigen Kontrolle im Projektordner ausführen.

```bash
python3 -IB tools/MatchReview/Muster/TestRisiko.py
for ordner in Erste Serie Kontrolle
do
    python3 -IB tools/MatchReview/Muster/Risiko.py "docs/Abnahme-E1/Runde-67/$ordner"
done
```
