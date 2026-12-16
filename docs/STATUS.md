# Football Legacy – Status E1 «Spielbarer Kern»

**Paket 1 «Projektgerüst» ist abgenommen.** Alle 11 Tests auf dem Mac sind bestanden. Der Build für Apple Silicon und die Prüfung der .dmg waren erfolgreich. Paket 2 wartet auf «weiter».

## Erledigt

- Die hochgeladene Fassung «Football Legacy – PRD Mac (Gesamtumfang).md» vom 15. Dezember 2026 wurde unverändert als [PRD.md](PRD.md) abgelegt. Alle 30 Kapitel einschliesslich Anhang wurden gelesen.
- Der [Plan für E1](PLAN-E1.md) ordnet die Anforderungen elf Paketen zu und nennt die jeweiligen Abnahmekriterien.
- [CLAUDE.md](../CLAUDE.md) enthält die Projektregeln und die geplante Ordnerstruktur. Das lokale Git-Repository liegt in `Football-Legacy/`. Es wurde kein bestehender Projektordner vorgefunden.

## Bestätigte Entscheide

- **F1** ist geklärt. Der Rechenkern der Schnellsimulation entsteht in Paket 3 für den vollständigen Vergleich in Paket 4. Paket 5 integriert ihn für fremde Partien. ME-07 gilt weiterhin.
- **F2** ist geklärt. E1 liefert eine interne, unsignierte .dmg ohne Notarisierung. Die automatische lokale Signatur der App durch Unity ist ausdrücklich erlaubt.
- **F12** ist teilweise geklärt. Der Projektinhaber bestätigt, dass Unity 6.7 auf seinem Mac installiert, lizenziert und einsatzbereit ist. Aus diesem Arbeitsbereich besteht kein direkter Zugriff auf das Gerät.

## Nachweise aus Schritt 0

| Dokumentprüfung | Ergebnis |
| --- | --- |
| Original und Arbeitskopie | Bytegleich, je 103 620 Bytes |
| E1-IDs aus Kapitel 5–27 | 134 von 134 als Hauptzeile zugeordnet, keine fehlenden, doppelten oder zusätzlichen IDs |
| E1-Zeilen ohne ID | 4 von 4 berücksichtigt, Karriere und Schnellstart in Paket 8, Ligen und nationale Pokale in Paket 6 |
| Vorgaben im Abnahmeplan | 12 Match-Zielkorridore aus Kapitel 27, 15 Kriterien aus Kapitel 11.9, 9 E1-Leistungsbudgets aus Kapitel 24 |

Die Zahlen belegen die Vollständigkeit der Planung. Die technischen Nachweise folgen je Paket.

## Paket 1 · Projektgerüst

**QS-01 · .NET unter Linux x86_64.** Die Simulation kompiliert für .NET Standard 2.1. Das .NET-Projekt und die Unity-Assembly mit `noEngineReferences` binden dieselben C#-Quellen ein. Die .NET-Tests laufen ausserhalb von Unity. Der lokale Git-Hook führt sie bei Änderungen an Simulation und Testprojekten vor dem Commit aus.

Auszug aus dem Lauf von `./scripts/test.sh` mit SDK 8.0.428 und Release-Konfiguration

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.08
Test Run Successful.
Total tests: 7
     Passed: 7
 Total time: 0.5625 Seconds
```

Geprüft wurden die Assembly-Grenze, ausgewählte verbotene Quellen für Zufall und Zeit sowie die Trennung von Befehlen und Abfragen. Ein zweiter Lauf aus einer frischen Kopie des Git-Index mit Leerzeichen im Projektpfad bestand alle sieben Tests in 0,6181 s. Die Messungen der Leistungsbudgets aus Kapitel 24 folgen in Paket 11.

**MAC-01 · Projektstruktur.** Unity 6000.7.0f1 LTS mit URP 17.7.0. Das Projekt verwendet die offiziellen Projektdaten der Vorlage `com.unity.template.urp-blank` 17.3.2 aus dem Unity-CLI-Katalog. Manifest und Paketsperrdatei sind bytegleich mit der Vorlage. Die Startszene ist die technische Basisszene. Das Spiel erhält seine Bedienoberfläche in Paket 8.

Ausgabe der Unity-CLI 1.3.0 bei `unity projects verify . --strict --expect-editor 6000.7.0f1 --format json` (Feld `data.summary`)

```json
{
  "errors": 0,
  "warnings": 0,
  "filesScanned": 69,
  "unverifiable": 0
}
```

Die sechs Prüfungen betreffen fehlende und verwaiste Metadaten, doppelte GUIDs, Konfliktmarker, Manifest und Editorversion. Sie prüfen keine Kompilierung im Unity-Editor.

**MAC-07 · Build-Ablauf.** Das [Mac-Skript](../scripts/build-mac.command) führt die .NET-Tests, vier Unity-EditMode-Tests, den ARM64-Build, die Prüfung der Mindestversion und die Erstellung und Verifikation der .dmg aus. Unter Linux bestanden beide Shell-Skripte und der Git-Hook die Syntaxprüfung und ShellCheck 0.10.0. Der Aufruf der Mac-Vorprüfung endet hier erwartungsgemäss mit Exit 1 und `Abbruch – Für die .app und .dmg wird macOS benötigt.`

**Mac-Testlauf des Projektinhabers.** Die übermittelte Terminalausgabe zu `Simulation_net8.0_20261216085033.trx` bestätigt sieben bestandene .NET-Tests in 0,2604 s. Unity konnte das Projekt importieren, im Editor kompilieren und alle vier EditMode-Tests ausführen. Der Ausschnitt enthält keine separate Laufzeit für Unity.

```text
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 7
     Bestanden: 7
 Gesamtzeit: 0.2604 Sekunden

Unity EditMode · Passed · 4 bestanden · 0 nicht bestanden
```

**Abnahme auf dem Mac · MAC-01, MAC-07 und QS-01.** Die abschliessende Terminalausgabe des Projektinhabers bestätigt den erfolgreichen Lauf von `bash scripts/build-mac.command`. Die 118 Sekunden umfassen den gesamten Skriptlauf bis zur Verifikation des Disk-Images. Die Zeit der vier Unity-Tests ist darin enthalten.

```text
Unity 6000.7.0f1 · macOS ab 12.0 · Mach-O 64-bit executable arm64
Unity-Tests bestanden 4 · Dauer 118 s
```

| Nachweis | Ergebnis laut Mac-Ausgabe |
| --- | --- |
| App | `Build/macOS.zNtAsK/image/Football Legacy.app` |
| Disk-Image | `Build/macOS.zNtAsK/Football-Legacy-0.1.0-arm64.dmg` |
| Prüfung mit `hdiutil verify` | `VALID`, CRC32 `DAAE1914` |
| SHA-256 der .dmg | `fdf11310229a32e6adac420412def3fa4d37ba3d11bd3e42de5f800291d01d34` |

Die Artefakte liegen auf dem Mac des Projektinhabers und bleiben aus Git ausgeschlossen. Die Prüfsumme wurde aus dessen Ausgabe übernommen. Installation und Start der fertigen App werden in Paket 10 geprüft.

## Stand der Arbeitspakete

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | Abgenommen | Keiner |
| 2 Simulationskern | Wartet auf «weiter» | Reproduzierbare Welt, Datenprüfung, Speichern und Laden |
| 3 Match-Engine und Labor | Offen | Vollsimulation, Rechenkern der Schnellsimulation, 30 Szenentests, 2D-Debugger, Geräte- und Build-Vergleich |
| 4 Engine-Abnahme | Offen | Mindestens 10 000 Partien, Vergleich beider Simulationen, alle Grenzwerte und Sichtprüfung von 200 Szenen |
| 5 Schnellsimulation | Durch ME-07 gesperrt | Einbindung des geprüften Rechenkerns und laufender statistischer Abgleich |
| 6 Saisonbetrieb | Offen | Liga, Pokal, Kalender und Saisonwechsel |
| 7 Vereinsführung | Offen | Regeltests für alle E1-Vereinsfunktionen |
| 8 Oberfläche | Offen | Karriere, Vereinsführung und Spieltag in 2D und Text |
| 9 Konto und Cloud | Offen | Backend- und Integrationstests, Konflikte, Datenschutz und Offlinebetrieb |
| 10 Mac-Auslieferung | Offen | Installation und Prüfung der unsignierten, versionierten .dmg |
| 11 Etappenfreigabe | Offen | Drei automatische Saisons am Stück, eine volle manuelle Saison, Engine-Abnahme und Gerätebudgets |

## Bekannte Mängel und Hindernisse

Für die weitere Arbeit sind folgende Punkte offen.

- **F3** betrifft die Prüfung der Angriffsmuster je Mannschaft und Saison vor dem Saisonbetrieb in Paket 6.
- **F4–F11** betreffen Datenbasis, Grenzen der E1-Funktionen, Messverfahren, Wettbewerbsregeln, Vereinsführung und Kontodienste. Der [Fragenkatalog](PLAN-E1.md#offene-fragen) nennt die ausstehenden Entscheide.
- **F12** betrifft die Testumgebung. Der aktuelle Arbeitsbereich läuft unter Linux x86_64 und hat keinen direkten Zugriff auf den vorgesehenen Mac. Die Unity-CLI meldet hier keinen installierten Editor. Das Mac-Werkzeug `hdiutil` fehlt. Ob der Mac dem Referenzgerät für QS-05 entspricht, ist noch ungeprüft.

Das .NET SDK 8.0.428, die NuGet-Testabhängigkeiten, ShellCheck und die Unity-CLI 1.3.0 liegen im ignorierten Verzeichnis `.local-tools/` dieses Arbeitsbereichs. In der Linux-Umgebung wurden keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
