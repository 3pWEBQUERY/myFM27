# Persönliche Sichtprüfung für ME-82

Im Prüfarchiv von 4BW gehören die Sichtproben im Hauptordner zu 4BT. Die zusätzliche Datei unter «Paket-4BW/Sichtung.html» ist eine Vorschau der ersten Saison. Ein Export daraus passt zu keinem der vollständigen Abnahmeläufe. Die Daten von 4BS und 4BP dienen dem Vergleich. Die mitgelieferte Datei «Sichtung.html» lässt sich ohne Installation im Browser öffnen. Die 200 Szenen stammen aus einem einzelnen Laborlauf. Für die Bedienung gibt es eine [Anleitung](Fenster/Anleitung.md). Die Ansicht ist eine technische Wiedergabe. Für die Sichtkegel, Entscheidungswerte oder den Verlauf ausserhalb des Ausschnitts dient das Unity-Match-Labor.

Bei Ligareihen mit taktischer Erinnerung ab 4BX gehört die Vorgeschichte der Vereine zum Spielstart. Über [`replay`](../MatchLab/README.md#taktische-erinnerung-in-ligareihen) im zugehörigen Labor eine `.flrp`-Datei für den Spielindex aus `review.md` erstellen. Die Zählung beginnt bei null. Im Unity-Match-Labor mit «Aufzeichnung öffnen …» laden und zum angegebenen Schritt springen. Bei den früheren unabhängigen Partien genügen Startwert und Vereins-IDs in «Ganze Partie» mit der damaligen Engine und Spielwelt.

Die Anwendung setzt keine Urteile. Zwischenstände lassen sich herunterladen und wieder laden. Erst nach der letzten Einzelentscheidung lässt sich die vollständige Datei `review.json` speichern. Bei 200 Urteilen sind bis zu vier unplausible Szenen zulässig. Die anderen Kriterien aus Kapitel 11.9 und 27 gelten unverändert.

## Ausgefüllte Datei ins Labor übernehmen

Nur das Labor aus dem zu dieser Sichtprüfung gehörenden Prüfarchiv verwenden. Das folgende Beispiel geht vom entpackten Projektordner aus. Das Prüfarchiv muss als eigener Ordner daneben liegen. Das Werkzeug benötigt die .NET-8-Laufzeit und legt im Projekt unter `Build/` eine neue Arbeitskopie an. Bericht, Eingabedaten und Originalvorlage bleiben unverändert.

```bash
messung="../Football-Legacy-E1-Paket-4BW-Pruefberichte/Paket-4BT/Messung"
bash tools/MatchReview/Uebernehmen.sh "$messung" "$HOME/Downloads/review.json"
```

Das Labor gleicht die Prüfsummen, die Anzahl und die Reihenfolge aller Einträge ab. Status 0 bedeutet bestanden, 2 eine gültige Übernahme mit gesperrtem Build und 1 einen Fehler. Im neuen Bericht zeigt die Zeile «Unplausible Szenen in der Sichtprüfung» das Ergebnis. Ein Zwischenstand wird abgelehnt.

## Sichtproben aus Originaldaten wiederherstellen

Das ist nur für die technische Kontrolle nötig. Der Messordner muss die beiden ursprünglichen DLLs, die Spieldaten unter `Assets/StreamingAssets/FootballLegacy` und den unveränderten Lauf unter `Bericht/` enthalten. Den folgenden Befehl mit .NET SDK 8 und Python ab 3.9 im Projektordner starten. Die Zahl begrenzt die parallelen Aufgaben.

```bash
messung="../Football-Legacy-E1-Paket-4BW-Pruefberichte/Paket-4BT/Messung"
bash tools/MatchReview/Erstellen.sh "$messung" 2
```

Die Ausgabe liegt in einem neuen Ordner unter `Build/`. Der [Exporter](Daten/README.md) berechnet jede benötigte Partie bis zum Abpfiff, vergleicht ihre vollständige Prüfsumme sowie das Ergebnis und speichert die originalen Schritte um die ausgewählte Stelle. Bei Ligareihen mit taktischer Erinnerung übernimmt der Exporter die gespeicherten Ausgangszustände und prüft die beiden Folgezustände nach Abpfiff. Der Browser greift nur auf die so geprüften Daten zu. Bei einem anderen Build oder einer geänderten Vorlage bricht der Export ab.
