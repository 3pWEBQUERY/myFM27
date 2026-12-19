# Football Legacy – Schreibe Fussball Geschichte

## Pakete 2 und 3 auf dem Mac prüfen

Der Simulationskern erzeugt eine Standardwelt mit 80 000 Personen und 288 Vereinen oder eine neue Welt mit eigenem Startwert. Seit Paket 3 rechnet die Match-Engine ganze Partien, das [Labor](#labor-der-match-engine) prüft sie. Die Startszene zeigt weiterhin die URP-Vorlage. Die Spieloberfläche gehört zu Paket 8.

**Voraussetzungen.** Apple Silicon, macOS ab 12 und ein bereits lizenzierter, einmal gestarteter Unity-Editor 6000.7.0f1 (6.7 LTS) mit macOS-Buildunterstützung. Das Projekt vor dem Build im Editor schliessen. Beim ersten Lauf benötigen Unity und NuGet Internetzugang für ihre Abhängigkeiten.

Das ZIP in einen eigenen Ordner entpacken, damit die bisherige Projektkopie erhalten bleibt. Im Terminal in den neuen Ordner mit dieser Datei wechseln. Für die Pakete 2 und 3 genügen der reine Testlauf und danach der Gerätevergleich des Labors.

```bash
bash scripts/build-mac.command --test
```

```bash
bash scripts/lab.sh pruefsummen
```

Das erste Skript kompiliert, führt die .NET-Tests und sechs Unity-EditMode-Tests aus und endet vor dem App-Build. Die Prüfung erzeugt weder eine App noch eine Signatur. Der Unity-Test liest die vier Datendateien aus `StreamingAssets/FootballLegacy`, vergleicht die Standardwelt mit dem SHA-256-Wert der unabhängigen Simulation und prüft Speichern und Laden. Der Parameter `--test` gibt den Berichtsordner unter `Build/` aus. Die Zusammenfassung des .NET-Laufs, die Zeile «Unity EditMode» und die Zeile «Standardwelt Unity» genügen für die Prüfung im Chat. Im Fehlerfall ist die erste Fehlermeldung aus `dotnet.log` oder `editmode.log` hilfreich. Der Gerätevergleich rechnet 200 Partien in rund einer Minute und endet mit «Ergebnis: gleich» oder nennt die abweichenden Partien. Zum Stand vom 19. Dezember 2026 gehören 530 .NET-Tests und die Standardwelt `F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F`.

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

## Labor der Match-Engine

Das Labor unter `tools/MatchLab/` rechnet Partien ohne Darstellung und prüft die Engine gegen die Zielwerte der PRD. Es läuft mit .NET 8 unter Linux und auf dem Mac und verwendet dieselben Quellen und Datendateien wie das Spiel. `bash scripts/lab.sh` baut es und führt einen Befehl aus. Das Skript nutzt das .NET SDK und den Paketordner des Testskripts und lädt nichts herunter. Nach einem frischen Entpacken darum zuerst `bash scripts/test.sh` ausführen.

```bash
bash scripts/lab.sh hilfe
```

| Befehl | Zweck |
| --- | --- |
| `masse` | Massensimulation einer Liga mit Bericht über Soll, Ist und Abweichung für alle Zielwerte (ME-80) |
| `szenen` | Die 30 Szenen mit ihren Zielkorridoren, je 2 000 Läufe (ME-81, V25) |
| `debugger` | 2D-Debugger als eigenständige HTML-Datei für eine Szene oder einen Ausschnitt einer Partie (ME-82, V24) |
| `pruefsummen` | Prüfsummen von 200 Partien gegen die mitgelieferte Referenz `tools/MatchLab/Referenz/Pruefsummen.txt` (QS-02, V33) |
| `build` | Vergleich zweier gespeicherter Läufe mit denselben Startwerten (ME-83) |
| `vergleich` | Vollsimulation gegen Schnellsimulation auf denselben Paarungen (V23) |
| `kurve` | Siegquote der stärkeren Mannschaft über neun Stärkeunterschiede (V19) |
| `staerken`, `spur`, `optionen` | Diagnose: Mannschaften einer Liga, Ereignisse eines Ausschnitts, gewählte Aktionen am Ball |

**Gerätevergleich auf dem Mac.** Der folgende Befehl rechnet 200 Partien und vergleicht ihre Prüfsummen mit der Referenz aus der Linux-Umgebung. Er dauert rund eine Minute, schreibt nichts ausserhalb des Projektordners und endet mit «Ergebnis: gleich» oder nennt die abweichenden Partien.

```bash
bash scripts/lab.sh pruefsummen
```

Eine Laufdatei aus `masse --lauf Datei` und `szenen --lauf Datei` hält alle Partien und Szenenzählungen eines Standes fest. `build LaufA LaufB` stellt zwei solche Läufe nebeneinander. Die Datei des Debuggers öffnet jeder Browser ohne Netzwerkzugriff.

## Herkunft und Stand

- [Weltparameter](Assets/StreamingAssets/FootballLegacy/World.txt) · [Namensprüfung und Quellen](docs/NAMEN.md)
- [Status und Messwerte](docs/STATUS.md) · [Plan E1](docs/PLAN-E1.md) · [PRD](docs/PRD.md) · [Projektregeln](CLAUDE.md)
- Unity 6000.7.0f1, Revision `ea2b73bb28cf`, URP 17.7.0, UI Toolkit. Die Unity-CLI 1.3.0 lieferte im Vorlagenkatalog das offizielle [URP-Projektarchiv 17.3.2](https://download.packages.unity.com/com.unity.template.urp-blank/-/com.unity.template.urp-blank-17.3.2.tgz). Die SHA-256 des Archivs lautet `c57bae0423c7b583bbd92325d5d6f05f00ba047ea377e1f1f8d6ba7c68928fe1`.
- Die Paketdateien stammen unverändert aus der Vorlage. Paketänderungen ausschliesslich über Unity oder die Unity-CLI vornehmen. Die lokale Library, das Tutorial und die Readme-Assets der Vorlage sind ausgenommen. [Lizenz der Unity-Vorlage](docs/licenses/Unity-URP-Template.md).
