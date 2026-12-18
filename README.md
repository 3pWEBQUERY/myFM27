# Football Legacy – Schreibe Fussball Geschichte

## Paket 4 · Match-Engine und Match-Labor auf dem Mac

Der [Entwicklungsstand 4BP](docs/Abnahme-E1/Runde-55/README.md) enthält die Angriffsvarianten aus ME-19 sowie Korrekturen für Passrichtung, Ballannahme und Blick vor dem Abschluss. In 113 der 912 Mannschaftssaisons überschreitet ein Muster die zulässigen 15 %. Die Messungen von 4BP und dem [früheren Stand 4BN](docs/Abnahme-E1/Runde-53/README.md) sind getrennt dokumentiert. Paket 4 ist gesperrt.

Der Simulationskern erzeugt eine Standardwelt mit 80 000 Personen und 288 Vereinen oder eine neue Welt mit eigenem Startwert. Die Startszene zeigt weiterhin die URP-Vorlage. Die Match-Engine läuft im Labor. Das Fenster für die Entwicklung öffnet sich im Editor. Die Spieloberfläche folgt in Paket 8.

**Voraussetzungen.** Apple Silicon, macOS ab 12 und ein bereits lizenzierter, einmal gestarteter Unity-Editor 6000.7.0f1 (6.7 LTS) mit macOS-Buildunterstützung. Das Projekt vor dem Build im Editor schliessen. Beim ersten Lauf benötigen Unity und NuGet Internetzugang für ihre Abhängigkeiten.

Das ZIP in einen eigenen Ordner entpacken, damit die bisherige Projektkopie erhalten bleibt. Der folgende Befehl setzt voraus, dass der entpackte Projektordner direkt im persönlichen Ordner liegt. Bei einem anderen Ablageort den Pfad anpassen. Der folgende Testlauf startet Unity ohne Fenster und beendet den Editor wieder. Für das sichtbare Spielfeld direkt zum Abschnitt [2D-Debugger](#2d-debugger-im-unity-editor) gehen.

```bash
cd "$HOME/Football-Legacy-E1-Paket-4BP" && bash scripts/build-mac.command --test
```

Das Skript kompiliert, führt die .NET-Tests und zehn Unity-EditMode-Tests aus und endet vor dem App-Build. Die Prüfung erzeugt weder eine App noch eine Signatur. Zwei Referenzen vergleichen den Mac mit der unabhängigen Simulation unter Linux. Der erste Test prüft die Standardwelt, der zweite den vollständigen Verlauf der Partie mit Startwert 42. Die Prüfsumme erfasst die festen Schritte und die Ereignisliste. Die Ausgabe enthält den Berichtsordner unter `Build/`. Bitte die .NET-Zusammenfassung und die Zeilen «Unity EditMode», «Standardwelt Unity» und «Match Unity» sichern. Bei einem Fehler die erste Meldung in `dotnet.log` oder `editmode.log` prüfen.

Im ausführlichen .NET-Protokoll gehören zwei Meldungen «Fehler im Match-Labor» über abweichende Nachweise und ein Bericht mit 5/43 Kriterien zu drei absichtlichen Gegenprüfungen des Imports. Für den Teststatus zählt die abschliessende Zusammenfassung. Andere Fehler sind gesondert zu prüfen.

## 2D-Debugger im Unity-Editor

Der Debugger heisst **Match-Labor** und gehört zum Projekt. Es ist keine weitere Installation nötig.

1. In Unity Hub unter «Projects» den entpackten Ordner `Football-Legacy-E1-Paket-4BP` hinzufügen und öffnen. Der richtige Ordner enthält `Assets`, `Packages` und `ProjectSettings`. Nach dem Laden in das Editorfenster klicken. Ganz oben am Mac in der Menüleiste **Football Legacy → ME-82** wählen. Das Fenster «Match-Labor» öffnet sich. Der Play-Modus ist dafür nicht erforderlich.
2. Unter «Ausgangslage» die erste Szene «Konter zwei gegen eins» wählen. Startwert 42 und Zielschritt 0 verwenden. Auf «Neu starten», «Einzelschritt» und «Am Ball» klicken. Optionswerte, Sichtfeld, Laufziele, Deckung und Abseitslinien kontrollieren. «Abspielen» im Match-Labor startet die Bewegung.
3. Für eine ganze Partie die Heim-ID und Gast-ID einstellen. Für eine Sichtprobe aus dem [Labor](tools/MatchLab/README.md) dieselben Vereins-IDs und denselben Startwert übernehmen. Den Zielschritt einstellen, neu starten und bis zur gewünschten Stelle laufen lassen. Das Fenster muss dort pausieren. Das [Messprotokoll](docs/MESSPROTOKOLL-E1.md) beschreibt die getrennte Abnahme in Paket 4.

**Direkter Start aus dem Terminal.** Wenn das Projekt geschlossen ist, im entpackten Projektordner den folgenden Befehl ausführen. Bei einer abweichenden Editorinstallation den Pfad zur Unity.app anpassen.

```bash
cd "$HOME/Football-Legacy-E1-Paket-4BP" && open -n -a "/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app" --args \
    -projectPath "$PWD" -executeMethod FootballLegacy.Editor.MatchLab.MatchDebuggerWindow.Open
```

Wenn das Fenster fehlt, im aktiven Editor oben unter «Hilfe» nach `ME-82` suchen. Falls auch der Menüeintrag fehlt, im Projektfenster nach `MatchDebuggerWindow` suchen und die erste rote Meldung unter «Window → General → Console» prüfen.

### Szenen für das sichtbare Match-Labor

«Ganze Partie» wählen und die vier Zahlen eingeben. Dann «Neu starten» und bei einer Pause «Abspielen» wählen. «Einzelschritt» entspricht 50 ms.

| Beispiel | Startwert | Heim-ID | Gast-ID | Zielschritt |
| --- | ---: | ---: | ---: | ---: |
| Referenzspiel, Endstand 5:0 | 42 | 1 | 2 | 0 |
| Spieler 24 nach einer Ecke zum 1:0 | 42 | 1 | 2 | 10498 |
| Spieler 24 nach einem Einwurf zum 2:0 | 42 | 1 | 2 | 64393 |
| Spieler 24 zum 3:0 | 42 | 1 | 2 | 76653 |
| Spieler 24 per Strafstoss zum 4:0 | 42 | 1 | 2 | 79004 |
| Spieler 17 per Strafstoss zum 5:0 | 42 | 1 | 2 | 101606 |

Diese fünf Einstiege liegen jeweils sechs Sekunden vor dem Tor. Die Angaben zu den Spielern sind Personen-IDs. Die Ligapartie mit Startwert 42 hat andere Mannschaften als dieses Referenzspiel. Die [acht Abschlüsse der zwei auffälligen Mannschaften](docs/Abnahme-E1/Runde-55/Beispiele.md) lassen sich ebenfalls im Match-Labor nachspielen. Für den Torschützenwechsel in Spiel 131 die Heim-ID 9, Gast-ID 10 und Zielschritt 85113 einstellen.

Der [Offline-Player](tools/MatchReview/README.md) im separaten Prüfarchiv zeigt die 200 ausgewählten Szenen aus **4BP**. Die Datei «Pruefung.html» vergleicht die vollständigen Läufe 4BP, 4BN und 4BC. Eine Sichtprüfung ist nur für die jeweils identische Simulation gültig.

### Optionaler Szenentest im Terminal

Nach dem erfolgreichen Aufruf mit `--test` lassen sich die 30 Laborszenen mit jeweils 100 Versuchen ohne Editorfenster prüfen. Der folgende Befehl legt einen eigenen Berichtsordner unter `Build` an.

```bash
cd "$HOME/Football-Legacy-E1-Paket-4BP" && bericht=$(mktemp -d Build/Szenen-XXXXXX) &&
  PATH="$PWD/.local-tools/sdk:$PATH" dotnet tools/MatchLab/bin/Release/net8.0/FootballLegacy.MatchLab.dll run "$bericht" 42 1 100 1
```

Der Kurzlauf enthält nur eine Ligapartie je Modus. Deshalb meldet er «gesperrt» und endet mit Status 2. Im erzeugten `report.md` die 30 Szenen einzeln prüfen. Der Kurzlauf zählt separat und verändert den mitgelieferten Messbericht nicht.

Die aktuelle Freigabe, Messwerte und offene Nachweise stehen im [Status](docs/STATUS.md). Der macOS-Build unten wird für die Prüfung von Paket 4 nicht benötigt.

## Vollständiger Mac-Build

1. Das Projekt im Unity-Editor schliessen und in den Projektordner wechseln.
2. Den gesamten Prüflauf und Build mit einem Befehl starten.

   ```bash
   bash scripts/build-mac.command
   ```

3. Der Befehl meldet den neuen Ausgabeordner unter `Build/macOS.XXXXXX/`. Bei Erfolg liegen dort `image/Football Legacy.app`, die versionierte `.dmg` und `build.txt` mit Messwerten und SHA-256. Zum Nachweis hier im Chat genügen zunächst `build.txt` und `editmode.xml`. Bei Fehlern die erste Fehlermeldung und den zugehörigen Ausschnitt aus `dotnet.log`, `editmode.log` oder `player.log` ohne persönliche Angaben teilen.

Mit `bash scripts/build-mac.command --check` lässt sich die Umgebung vorab prüfen. Der Standardpfad ist `/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity`. Bei abweichendem Installationsort die Umgebungsvariable `UNITY_EDITOR` auf den vollständigen Pfad der ausführbaren Datei setzen.

Der Ablauf prüft die Editorversion, kompiliert die Simulation, führt die .NET-Tests und die Unity-EditMode-Tests aus und baut mit Unity für ARM64. Er kontrolliert die Architektur der ausführbaren Datei und die Mindestversion in der Info.plist. Erst anschliessend erzeugt und prüft `hdiutil` das Disk-Image. Ein fehlender Testbericht oder ein fehlgeschlagener Test beendet den Ablauf vor dem Verpacken.

**Lokale Auswirkungen.** Fehlen ein geeignetes SDK oder die .NET-8-Laufzeit, lädt das Skript auf Apple Silicon das [offizielle .NET SDK 8.0.428](https://builds.dotnet.microsoft.com/dotnet/release-metadata/8.0/releases.json) in `.local-tools/` und prüft vor dem Entpacken SHA-512. Es gibt keine systemweite SDK-Installation. Der Unity-Editor kann beim Import seine üblichen lokalen Caches und Protokolle verwenden. Unity fügt der App automatisch eine lokale Signatur hinzu. Das interne Disk-Image bleibt unsigniert. Das Skript verwendet keine Developer-ID, notarisiert nichts, meldet sich bei keinem Konto an und veröffentlicht nichts.

## Simulation unabhängig von Unity

Mit installiertem .NET SDK 8 im Projektordner genügt `dotnet test FootballLegacy.sln`. Der vollständige Release-Lauf mit fixierten NuGet-Abhängigkeiten und TRX-Bericht unter `Build/Tests/` erfolgt über `bash scripts/test.sh`. Für laufende Entwicklung unterstützt `dotnet watch --project dotnet/Simulation.Tests/FootballLegacy.Simulation.Tests.csproj test` die automatische Wiederholung.

Das .NET-Projekt bindet die C#-Quellen direkt aus `Assets/FootballLegacy/Simulation/` ein. Unity kompiliert sie über die dortige Assembly-Definition. Für den asynchronen Weltstart verwenden die .NET-Tests ausserdem dieselbe `WorldFactory.cs` wie der Client. Die EditMode-Prüfungen unter `Assets/FootballLegacy/Tests/` benötigen Unity.

Im bestehenden Git-Repository ist `.githooks/pre-commit` lokal aktiv. In einem frischen Git-Klon aktiviert `git config --local core.hooksPath .githooks` die Prüfung vor Commits. Das ZIP enthält den versionierten Quellstand ohne Git-Verwaltung.

## Herkunft und Stand

- [Weltparameter](Assets/StreamingAssets/FootballLegacy/World.txt) · [Namensprüfung und Quellen](docs/NAMEN.md)
- [Status und Messwerte](docs/STATUS.md) · [Plan E1](docs/PLAN-E1.md) · [PRD](docs/PRD.md) · [Projektregeln](CLAUDE.md)
- Unity 6000.7.0f1, Revision `ea2b73bb28cf`, URP 17.7.0, UI Toolkit. Die Unity-CLI 1.3.0 lieferte im Vorlagenkatalog das offizielle [URP-Projektarchiv 17.3.2](https://download.packages.unity.com/com.unity.template.urp-blank/-/com.unity.template.urp-blank-17.3.2.tgz). Die SHA-256 des Archivs lautet `c57bae0423c7b583bbd92325d5d6f05f00ba047ea377e1f1f8d6ba7c68928fe1`.
- Die Paketdateien stammen unverändert aus der Vorlage. Paketänderungen ausschliesslich über Unity oder die Unity-CLI vornehmen. Die lokale Library, das Tutorial und die Readme-Assets der Vorlage sind ausgenommen. [Lizenz der Unity-Vorlage](docs/licenses/Unity-URP-Template.md).
