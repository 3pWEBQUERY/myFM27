# 200 Szenen im Browser prüfen

Die mitgelieferte HTML-Datei im Browser öffnen. Sie enthält sämtliche Schritte der 200 ausgelosten Szenen, funktioniert offline und nimmt keine Bewertung vor. Für die persönliche Sichtprüfung gilt Kapitel 11.9 der PRD.

1. Die Szene abspielen. Der gelbe Strich steht für den gezogenen Zielschritt. Mit «Zielschritt» dorthin springen, mit den Pfeilen in Schritten von 50 ms vorwärts oder rückwärts gehen. Die Zeit links der Leiste ist relativ zum Zielschritt.
2. Mit der Lupe das Spiel um den Ball vergrössern. Einen Spieler anklicken oder in der Liste wählen, um ihm zu folgen. Bei Spielerauswahl beziehen sich Laufziele und Deckung auf diesen Spieler. Mit «Ball» wieder alle einbeziehen. Die Positionen sind in Metern angegeben. Die Heim- und Gastnummern oben sind die Vereins-IDs. Über das Fragezeichen sind die Prüfsummen abrufbar. Bei enger Deckung umfasst eine korallfarbene Linie beide Spieler. Bei grösserer Distanz verbindet sie eine gestrichelte Linie.
3. Jede Szene selbst als «Plausibel» oder «Unplausibel» beurteilen. Besonders auf Stillstand bei freiem Ball, Durchlaufen von Gegnern und ausbleibende Torwartreaktionen achten. Unsichere Fälle offen lassen und über die Szenennummer oder die Übersicht erneut aufrufen. «Wieder öffnen» löscht ein Urteil.
4. Regelmässig «Zwischenstand sichern» wählen und den Download im Browser prüfen. Beim Schliessen der Seite bleiben nur heruntergeladene Dateien erhalten. Mit «Laden» einen Stand desselben Laufs fortsetzen. Das Laden ersetzt die bisherigen Bewertungen nach Bestätigung.
5. Nach 200 Einzelurteilen «review.json» herunterladen. Bis zu vier unplausible Szenen erlauben das Bestehen der Sichtprüfung. Die übrigen Abnahmekriterien werden gesondert geprüft. Die Datei gehört ausschliesslich zu dem unter «Lauf» aufgeführten Messprotokoll. Für den Laborimport die Originalmessung aufbewahren und die vollständige Datei in einer Arbeitskopie des zugehörigen Berichts unter dem Namen `review.json` verwenden.

Für Sichtfelder und bewertete Optionen die Partie im Unity-Match-Labor wiederholen. Bei Ligareihen mit taktischer Erinnerung ab 4BX die zugehörige `.flrp`-Datei über «Aufzeichnung öffnen …» laden und zum Zielschritt der Szene springen. Mit dem Befehl [`replay`](../../MatchLab/README.md#taktische-erinnerung-in-ligareihen) lässt sich die Datei aus dem Originallauf erzeugen. Der Spielindex steht in der entsprechenden Zeile von `review.md` und beginnt bei null.

Für unabhängige Partien aus früheren Laborläufen in der damaligen Version «Ganze Partie» wählen, Startwert, Heim-ID, Gast-ID und Zielschritt aus der Szene übernehmen und «Neu starten» anklicken.

## Technische Wiederholung

Im Ordner dieser Anleitung mit Python 3 ab Version 3.9 und einem Export aus dem zugehörigen Datenwerkzeug ausführen. Die Zieldatei muss neu sein.

```bash
python3 -IB bauen.py ../Daten.json Sichtung-neu.html
```

Falls lokal bereits Playwright für Python und Chromium vorhanden sind, prüft der folgende optionale Aufruf die fertige Seite im Arbeitsspeicher. Mit `--chromium` kann bei Bedarf der Pfad zum Chromium-Programm angegeben werden. Die Vorschau ist eine neue Datei.

```bash
python3 -IB pruefen.py Sichtung-neu.html --bild Vorschau-neu.png
```

Der Browsertest prüft Zuordnung, Wiedergabe und Bedienung. Er bewertet keine echte Spielszene. Die Dateitests verwenden getrennte künstliche Daten mit der ungültigen Laufkennung `NUR-UI-TEST`.
