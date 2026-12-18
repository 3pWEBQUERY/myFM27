# Daten für die persönliche Sichtung

Der Exporter spielt jede in der Stichprobe enthaltene Partie genau einmal bis zum Abpfiff. Für jeden der 200 ausgelosten Schritte speichert er die abgefragten Originalpositionen der vorhergehenden und folgenden vier Sekunden im Abstand von 50 ms. An der Grenze einer Partie kann das Fenster kürzer sein. Die Wiedergabe prüft Spielstand und vollständige Verlaufsprüfsumme. Bei Ligareihen mit taktischer Erinnerung ab 4BX lädt sie die gespeicherten Ausgangszustände beider Vereine und vergleicht nach Abpfiff die beiden Folgezustände mit `run.json`. Dafür muss sie die früheren Spieltage nicht erneut simulieren. Ältere Messungen lassen sich mit den damaligen DLLs und unabhängigen Partien wiedergeben. Die Vorlage mit 200 offenen Entscheidungen bleibt unverändert.

## Aufruf

Im Ordner dieser Datei mit .NET SDK 8 und Python ab 3.9 ausführen. Die drei Pfade an die entpackte Messung anpassen. Der erste Ordner enthält die beiden Labor-DLLs und Assets. Der zweite enthält run.json, review.json, report.json und vorhandene Zusatznachweise. Als Ausgabe eine neue Datei wählen.

```bash
bash Wiederholen.sh "$MESSUNG" "$BERICHT" "$AUSGABE" 1
python3 -IB Pruefen.py "$MESSUNG" "$BERICHT" "$AUSGABE"
```

Der letzte Parameter des Shell-Skripts bestimmt die maximale Zahl paralleler Partien. Standard ist ein Auftrag. Der Zielordner muss existieren. Das Skript legt den Bau des Hilfsprogramms in einem neuen Unterordner neben der Ausgabedatei ab. Die Torwartrolle ergibt sich über die Personen-ID aus der öffentlichen Abfrage der Standardwelt. Positionen, Laufziele, Deckung, Abseitslinien und Ball kommen aus der öffentlichen Abfrage des 2D-Debuggers.

## Datenformat

Der Eintrag `review` enthält die unbewertete Vorlage. `scenes` entspricht exakt der Reihenfolge der Beobachtungen, einschliesslich mehrerer Stichproben aus derselben Partie. Jede Szene hat einen Startwert, die beiden Vereins-IDs, den ausgelosten Schritt, den ersten gezeigten Schritt und die Prüfsumme des vollständigen Spielverlaufs. Der Schritt eines Einzelbildes ist `first` plus dessen nullbasierter Index.

- `ball` gibt X, Y und Höhe in Millimetern an.
- `score` gibt die Tore von Heim und Gast an.
- `owner` ist der Spielerindex am Ball oder −1 bei freiem Ball.
- `lines` enthält die beiden Abseitslinien in Millimetern.
- `players` enthält zuerst elf Heim-, dann elf Gastplätze. Die acht Zahlen pro Eintrag stehen für X, Y, Nummer (0 bei inaktivem Spieler), Personen-ID, Torwart (1 oder 0), Laufziel X, Laufziel Y und Index des gedeckten Spielers (−1 ohne Zuordnung).

Die technische Prüfung bewertet keine Spielsituation. Ein vollständiges Urteil entsteht erst durch die persönliche Sichtung.
