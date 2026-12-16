# Nachtlauf der Match-Engine · QS-03

Der [Nachtlauf](../scripts/nachtlauf.sh) prüft die Match-Engine nach Kapitel 11.9 und 27. Er verwendet das [Match-Labor](../tools/MatchLab/README.md) und die Grenzen aus dem [Messprotokoll](MESSPROTOKOLL-E1.md). Alle Berichte bleiben im Projekt. **Die Ausführung um 03.30 Uhr ist vorbereitet. Auf dem Mac ist sie noch nicht aktiviert.**

## Aufruf im Projektordner

Voraussetzungen sind das .NET SDK ab Version 8 mit der .NET-8-Laufzeit, Bash und `shasum`. Das Skript bevorzugt das SDK in `.local-tools/sdk/`. Beim ersten Lauf kann NuGet Internetzugang für die fixierten Abhängigkeiten benötigen. Unity muss hierfür nicht laufen.

| Befehl | Wirkung |
| --- | --- |
| `bash scripts/nachtlauf.sh --plan` | Zeigt die drei Laborbefehle ohne Messung an. |
| `bash scripts/test-nachtlauf.sh` | Prüft Plan, Zeitvorlage, Abbruch bei fehlenden Eingaben und einen Diagnoselauf. Auf dem Mac prüft `plutil` die Vorlage, unter Linux Python 3. |
| `bash scripts/nachtlauf.sh --diagnose` | Spielt eine Partie je Modus und jede feste Szene einmal. Prüft 100 Messpaare pro Merkmal. Die Taktiksuche entfällt. Die Diagnose zählt nicht zur Abnahme. |
| `bash scripts/nachtlauf.sh` | Startet sofort den vollständigen Nachtlauf. |
| `bash scripts/nachtlauf.sh --plist` | Erzeugt die Zeitvorlage mit dem aktuellen Projektpfad und gibt ihren Speicherort aus. |

Jeder Messlauf beginnt mit `scripts/test.sh`. Nach erfolgreichem Release-Build und grünen .NET-Tests kopiert das Skript die geprüften Assemblies und Eingabedaten in einen neuen Ordner unter `Build/Nachtlauf/`. Änderungen an den Daten zwischen den Prüfzeitpunkten sowie fehlende Berichtsdateien führen zum Abbruch. Der vollständige Nachtlauf verwendet vier Threads und den Startwert 42.

- 10 032 Partien der ersten Schweizer Liga in jedem Modus, entsprechend 76 vollständigen Serien. Zusätzliche Spiele für die Stärkekurve zählen separat.
- 30 Szenen zu je 100 Durchgängen und je 100 Messpaare für 51 Attribute und neun Anweisungen.
- 27 Taktiken zu je 100 Partien gegen gleich starke Gegner. Weitere 100 Spielpaare für den Pressingvergleich.

## Bericht lesen

Die erste Ausgabezeile nennt den Laufordner. Der Name beginnt mit `Nacht-` oder `Diagnose-` und enthält die Startzeit in UTC. Jede Ausführung behält ihre eigenen Ergebnisse.

- `status.txt` nennt Zustand und Dauer. Bei Exit 1 den Fehler in `ablauf.log` prüfen. Ein abgebrochener Lauf kann unvollständige Dateien enthalten.
- `Bericht/report.md` und `Bericht/report.json` enthalten Sollwerte, Messwerte, Abweichungen und offene Nachweise. `Bericht/run.json` und `Bericht/evidence.json` enthalten die Rohdaten und Zusatzmessungen.
- **Ein frischer Lauf endet regulär mit Exit 2 und bleibt gesperrt.** Die 200 Beobachtungen in `Bericht/review.json` sind offen. Offene oder verfehlte Kriterien bleiben auch bei bestandenen .NET-Tests sichtbar. Ein unerwarteter Laborerfolg ohne Sichtprüfung löst einen Abbruch aus.

Vor der manuellen Sichtprüfung im Laufordner die Prüfsummen kontrollieren. Den maschinellen Bericht unverändert aufbewahren. Für den Import der Beobachtungen eine eigene Kopie anlegen.

```bash
shasum -a 256 -c eingaben.sha256
shasum -a 256 -c messung.sha256
mkdir Sichtpruefung && cp Bericht/* Sichtpruefung/
```

Nur bei intakten Prüfsummen und mit dem zugehörigen Engine-Stand im [Debugger](../README.md#2d-debugger-im-unity-editor) die Stellen aus `Sichtpruefung/review.md` beurteilen. Nach der vollständigen Erfassung in `Sichtpruefung/review.json` im Laufordner `dotnet FootballLegacy.MatchLab.dll review Sichtpruefung` ausführen. Bei ausschliesslich lokalem SDK lautet der Aufruf `../../../.local-tools/sdk/dotnet FootballLegacy.MatchLab.dll review Sichtpruefung`. Die Freigabe nach ME-07 erfordert ausserdem den Build- und Gerätevergleich.

## Zeitvorlage für macOS

`bash scripts/nachtlauf.sh --plist` schreibt `Build/Nachtlauf/ch.footballlegacy.matchlab.plist`. Die Vorlage verwendet den absoluten Pfad zum Skript und die lokale Uhrzeit 03.30 Uhr. Nach einem Umzug des Projektordners die Vorlage neu erzeugen. Sie lässt sich mit `plutil -lint Build/Nachtlauf/ch.footballlegacy.matchlab.plist` prüfen.

Erst nach ausdrücklicher Zustimmung des Projektinhabers darf der Auftrag als LaunchAgent in der angemeldeten macOS-Sitzung geladen werden. Die Vorlage allein plant keinen Lauf.

| Zweck nach Zustimmung | Befehl im Projektordner |
| --- | --- |
| Bis zur Abmeldung laden | `launchctl bootstrap "gui/$(id -u)" "$PWD/Build/Nachtlauf/ch.footballlegacy.matchlab.plist"` |
| Zustand prüfen | `launchctl print "gui/$(id -u)/ch.footballlegacy.matchlab"` |
| Wieder entladen | `launchctl bootout "gui/$(id -u)/ch.footballlegacy.matchlab"` |

Ein Nachweis für QS-03 auf dem Mac besteht aus dem automatisch gestarteten Laufordner mit Uhrzeit, Protokoll und vollständigem Bericht.
