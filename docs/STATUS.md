# Football Legacy – Status E1 «Spielbarer Kern»

**Paket 2 «Simulationskern» ist zum Quellstand `e0597e6` abgenommen.** Auf dem Mac bestanden alle 141 Tests. Unity und .NET auf dem Mac sowie .NET unter Linux erzeugten dieselbe Standardwelt.

**Härtung vom 18. Dezember 2026.** Nach einer Gesamtanalyse wurde der abgenommene Kern gehärtet und beschleunigt. Unter Linux bestanden 146 .NET-Tests bei unveränderter Standardwelt. Eine Match-Engine gibt es noch nicht, sie beginnt erst mit Paket 3.

**Entscheide vom 18. Dezember 2026.** Der Projektinhaber hat alle 33 Punkte des [Messprotokolls](VORSCHLAG-ENGINE-E1.md) bestätigt. Damit sind F3, F5, F6, F7 und F13 geschlossen. Die Bestätigung ist kein «weiter» für Paket 3.

**Startwelt nach F13.** Die Startwelt ist nach V28 bis V32 geändert. Unter Linux bestehen 178 .NET-Tests. Die Standardwelt hat die neue Prüfsumme `F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F`. Der Mac- und Unity-Lauf für die Härtung und die neue Startwelt steht aus.

**Paket 3 «Match-Engine und Labor» läuft.** Der Projektinhaber hat am 18. Dezember 2026 «direkt weiter» angeordnet. Sein Mac-Lauf vom selben Tag prüfte den Zweig `main` und nicht die neue Startwelt. Die Einzelheiten stehen im Abschnitt [Startwelt nach F13](#startwelt-nach-f13).

## Erledigt

- Die hochgeladene Fassung «Football Legacy – PRD Mac (Gesamtumfang).md» vom 15. Dezember 2026 wurde unverändert als [PRD.md](PRD.md) abgelegt. Alle 30 Kapitel einschliesslich Anhang wurden gelesen.
- Der [Plan für E1](PLAN-E1.md) ordnet die Anforderungen elf Paketen zu und nennt die jeweiligen Abnahmekriterien.
- [CLAUDE.md](../CLAUDE.md) enthält die Projektregeln und die geplante Ordnerstruktur. Das lokale Git-Repository liegt in `Football-Legacy/`. Es wurde kein bestehender Projektordner vorgefunden.

## Bestätigte Entscheide

- **F1** ist geklärt. Der Rechenkern der Schnellsimulation entsteht in Paket 3 für den vollständigen Vergleich in Paket 4. Paket 5 integriert ihn für fremde Partien. ME-07 gilt weiterhin.
- **F2** ist geklärt. E1 liefert eine interne, unsignierte .dmg ohne Notarisierung. Die automatische lokale Signatur der App durch Unity ist ausdrücklich erlaubt.
- **F4** ist geklärt. Die mittlere Welt hat 80 000 Personen und je Liga 12–24 Vereine. Jeder Verein hat 25 Profis und 20 Reservespieler. Die Wertebereiche beider Ligastufen überlappen sich. Als Grundlage für die interne Ausschlussliste sind öffentliche Fussballdaten und kuratierte Ergänzungen bestätigt. Nur die Prüfsummen der Sperreinträge kommen ins Spiel.
- **F3** ist geklärt (V26, V27). Paket 4 misst die Angriffsmuster je Mannschaft über 27 Laborsaisons. Die 30-Saisons-Korridore gehören zu E3.
- **F5** ist geklärt (V1 bis V11). Der Umfang der Engine mit 16 Rollen, vier Schussarten, sechs Passarten, zehn Teamanweisungen, Regelkern ohne Handspiel und 47 von 51 wirksamen Attributen steht im [Messprotokoll](VORSCHLAG-ENGINE-E1.md).
- **F6** ist geklärt (V12 bis V14). Linienübertritt und vollständige Ereignisdaten gelten für die Vollsimulation. Die Schnellsimulation zieht nie einen Endstand.
- **F7** ist geklärt (V15 bis V25). Abnahmeliga ist die oberste Liga von England in der Standardwelt. Stichproben, Definitionen, die Bezugstabelle der erwarteten Tore und die 30 Szenen sind festgelegt. Zielwerte mit der Kennzeichnung E sind eigene Festlegungen ohne Datengrundlage und seit der Bestätigung eingefroren.
- **F13** ist geklärt (V28 bis V32) und im Abschnitt [Startwelt nach F13](#startwelt-nach-f13) umgesetzt. V28 enthielt einen Widerspruch zwischen Regel und Rechenbeispiel. Auf Rückfrage vom 18. Dezember 2026 gilt der Abschlag von 2 Punkten je Jahr ab 32 Jahren, also 12 Punkte bei 37 Jahren.
- **Zwei Abweichungen von den Projektregeln** sind ausdrücklich bestätigt. Der 2D-Debugger des Labors entsteht als eigenständige HTML-Datei statt als Werkzeug im Unity-Editor (V24). Die statistischen Läufe der Engine-Abnahme rechnen unter Linux, der Mac bestätigt die Gleichheit mit den Prüfsummen von 200 Partien und misst alle Leistungsbudgets (V33).
- **F12** ist teilweise geklärt. Der Mac des Projektinhabers hat 16 GB RAM. Unity 6000.7.0f1 ist dort einsatzbereit. Die Testumgebung für QS-05 bleibt offen.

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

## Paket 2 · Simulationskern

**WELT-01 bis WELT-05, WELT-13 und WELT-15.** Die [Weltdaten](../Assets/StreamingAssets/FootballLegacy/World.txt) legen die acht Länder mit zwei Ligen und einem Pokal fest. SplitMix64 arbeitet mit ganzzahligen Schritten. Die Standardwelt nutzt den Startwert `0x464c2d45312d3031`. Eine neue Welt erhält genau einen externen 64-Bit-Startwert. Beide speichern Startart, Startwert und aktuellen Generatorzustand. Die Personen- und Vereinskennnummern der Kader sind bei 25 000, 80 000 und 200 000 Personen gleich. Die zusätzlichen Personen kommen erst nach allen Kadern hinzu.

**Umsetzung von F4.** Ligagrössen, Spielbeginn am 1. Juli 2026 und die Berufsanteile im freien Personenpool sind in den Weltdaten einstellbar. Die Anfangsgehälter und Vertragslaufzeiten sind technische Startwerte. Die Werte beschreiben eine erfundene Welt. In der mittleren Standardwelt spielen 7 200 Profis und 5 760 Reservespieler in Vereinen. 42 091 Spieler sind vereinsfrei. Hinzu kommen 8 916 Trainer, 3 811 Scouts, 2 517 Ärzte, 3 235 Berater, 4 529 Schiedsrichter und 1 941 Journalisten. Jeder Verein hat einen Stab aus acht Personen, ein Stadion, einen Rivalen mit wechselseitiger Zuordnung und eine gespeicherte Auswahl für das 2D-Wappen und beide Trikots.

Die Wertepaare geben je Nation die erste und zweite Liga an. Stärke ist der Mittelwert der internen Profistärken (1–200), Finanzkraft ein Index (1–100) und Infrastruktur eine Stufe (1–20). Geprüft sind Streuung, höhere Erstligamittel und Überschneidung der Bereiche in allen acht Nationen der Standardwelt. Die Tabelle zeigt die am 16. Dezember 2026 abgenommene Standardwelt. Die Werte der neuen Standardwelt stehen im Abschnitt [Startwelt nach F13](#startwelt-nach-f13).

| Nation | Vereine | Stärke | Finanzkraft | Infrastruktur |
| --- | ---: | ---: | ---: | ---: |
| Schweiz | 12 / 12 | 112,5 / 90,3 | 37,2 / 23,4 | 12,6 / 9,2 |
| Deutschland | 18 / 18 | 143,6 / 120,3 | 72,3 / 48,5 | 16,2 / 12,7 |
| Österreich | 12 / 16 | 110,4 / 88,6 | 35,2 / 19,9 | 11,9 / 8,9 |
| England | 20 / 24 | 154,6 / 128,8 | 82,1 / 58,5 | 16,9 / 13,7 |
| Spanien | 20 / 22 | 147,6 / 123,2 | 70,5 / 45,8 | 16,1 / 13,0 |
| Italien | 20 / 20 | 142,7 / 118,8 | 67,0 / 44,1 | 14,9 / 11,8 |
| Frankreich | 18 / 18 | 136,8 / 115,2 | 61,9 / 40,5 | 14,9 / 12,3 |
| Niederlande | 18 / 20 | 126,4 / 102,0 | 52,0 / 30,6 | 14,1 / 11,2 |

**SPI-01 bis SPI-04, SPI-06 und SPI-09.** Die Spielerprofile umfassen die Attributgruppen, zwölf verborgene Merkmale, Stabsschätzungen, 15 Positionen, körperliche Daten und den Zustand mit bis zu zehn Spielnoten. Die Tests prüfen alle 81 000 Kombinationen aus 27 Altersstufen, 200 Stärken und 15 Positionen sowie die binäre Wiederherstellung. Die laufende Entwicklung, Umschulung und Veränderungen durch Spiele und Training folgen mit den zugehörigen Paketen.

**QS-06.** Der Generator verwendet sechs Sprachräume. Die [Ausschlussliste](NAMEN.md) umfasst 17 671 öffentliche und 308 ergänzende Prüfsummen. Beim Generieren und Laden laufen die Inhaltsprüfungen. Tests verändern unter anderem Vereinsnamen, Kader, Wettbewerbe, Kennnummern und gesperrte Bezeichnungen. Reale Übereinstimmungen ausserhalb des Listenbestands bleiben möglich.

**KTO-06 und Kapitel 24.** Lokale Sicherungen folgen dem Spieltag, dem Wochenwechsel am Montag oder dem Monatswechsel. Die Anzahl der behaltenen Sicherungen wird pro Karriere übergeben. Das Format `FLG1` schützt Header und komprimierte Daten mit SHA-256. Es verwendet DEFLATE und eine temporäre Datei im Zielverzeichnis mit anschliessendem Austausch. Modellversion 2 speichert auch die Karriereeinträge. Ein Test lädt das interne Ausgangsformat 1 ohne Chronik. Weitere Tests prüfen Abbrüche, Beschädigungen, unbekannte Versionen und das erneute Speichern nach 111 zusätzlichen Zufallsziehungen. Die Fortsetzung wird ausserdem mit 1 000 weiteren Namen verglichen. Partien und Saisonfortschritt folgen in Paket 3 und 6. Die Datensätze für Verträge, Transfers, Spiele, Ereignisse, Nachrichten und Trainerprofil enthalten noch keine Abläufe der Vereinsführung.

**Messung unter Linux x86_64.** Originalauszug aus `./scripts/test.sh` mit .NET SDK 8.0.428, Release, `Simulation_net8.0_20261216091305.trx`. Die Zeiten sind Einzelmessungen mit der mittleren Standardwelt. Die Referenzmessung auf dem MacBook Air M1 steht aus.

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.74
Standardwelt inkl. Regeln und Prüfung 583 ms, speichern 395 ms, laden inkl. Prüfung 383 ms, roh 8421441 Bytes, komprimiert 3917730 Bytes.
Datenprüfung: 8 Nationen, 288 Vereine, 576 vollständige Kader, 24 gültige Wettbewerbe, 80000 Personen, 17979 Sperreinträge, keine Namen beanstandet.
SHA-256 Standardwelt 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E

Test Run Successful.
Total tests: 135
     Passed: 135
 Total time: 13.4194 Seconds
```

**Hintergrundverarbeitung und Mac-Prüfung.** Die [WorldFactory](../Assets/FootballLegacy/Client/WorldFactory.cs) liest die Weltdaten und startet Erzeugung und Laden auf einem Hintergrundthread. Drei .NET-Tests prüfen den externen Startwert samt Reproduktion, den asynchronen Start mit Speichern und Laden sowie den Abbruch vor dem ersten Dateizugriff. Der Git-Hook berücksichtigt auch Änderungen an diesen Quellen und an den Weltdaten.

Die Unity-CLI hat 137 Dateien mit `unity projects verify . --strict --expect-editor 6000.7.0f1 --format json` geprüft. Ergebnis waren null Fehler, null Warnungen und null nicht prüfbare Dateien. Bash und ShellCheck 0.10.0 haben beide Skripte und den Git-Hook geprüft.

**Abnahme auf dem Mac · Paket 2.** Der Projektinhaber hat `bash scripts/build-mac.command --test` mit Unity 6000.7.0f1 und dem .NET SDK 8.0.428 auf Apple Silicon ausgeführt. Die übermittelte Ausgabe zu `Simulation_net8.0_20261216091714.trx` bestätigt 135 bestandene .NET-Tests und sechs bestandene Unity-EditMode-Tests. Der gesamte Skriptlauf einschliesslich SDK-Download dauerte 53 Sekunden. Geprüfter Quellstand des Projektarchivs ist `e0597e6`.

Auszug aus der Mac-Terminalausgabe

```text
Mac arm64 · macOS 26.6.2 · 17179869184 Bytes RAM
Der Buildvorgang wurde erfolgreich ausgeführt.
    0 Warnung(en)
    0 Fehler
Standardwelt inkl. Regeln und Prüfung 230 ms, speichern 192 ms, laden inkl. Prüfung 94 ms, roh 8421441 Bytes, komprimiert 3917730 Bytes.
Datenprüfung: 8 Nationen, 288 Vereine, 576 vollständige Kader, 24 gültige Wettbewerbe, 80000 Personen, 17979 Sperreinträge, keine Namen beanstandet.
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 135
     Bestanden: 135
 Gesamtzeit: 5.0190 Sekunden
Unity EditMode · Passed · 6 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 1116 ms · Speichern 401 ms · Laden 592 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
```

**Vergleich der Standardwelt.** Alle 135 .NET-Testnamen und die 26 Ergebniszeilen zu Profilen, Inhaltsprüfung, Berufsgruppen, Ligen und Weltprüfsumme stimmen mit den Linux-Protokollen überein. Der erneute Linux-Lauf bestand alle 135 Tests in 13,3116 Sekunden. Unity auf dem Mac bestätigt dieselbe SHA-256-Prüfsumme des unkomprimierten Weltzustands vor und nach dem Speichern und Laden. Der komprimierte Spielstand war in allen drei Umgebungen 3 917 730 Bytes gross.

**Grenzen des Nachweises.** Der Modus `--test` endet vor dem App-Build. Die .dmg aus Paket 1 bleibt unverändert. Die Messwerte aus dem Unity-Editor gelten für den getesteten Mac mit 16 GB RAM. Der Referenztest auf einem MacBook Air M1 mit 8 GB gemäss QS-05 folgt in Paket 11.

## Analyse und Härtung des Kerns nach Paket 2

**Auftrag und Umfang.** Der Auftrag vom 18. Dezember 2026 lautete, Projekt und Dokumente zu analysieren und die Engine zu verbessern. Eine Match-Engine existiert noch nicht. Paket 3 bleibt ohne «weiter» und ohne Entscheide zu F5 bis F7 gesperrt. Verbessert wurde deshalb nur der abgenommene Simulationskern. Der Inhalt der Standardwelt blieb unverändert. Betroffen sind QS-01, KTO-06 mit Kapitel 24 sowie QS-06 mit WELT-03 und WELT-15.

**Geprüft.** Gelesen wurden PRD, Plan, Status, Namensdokument, alle Quellen der Simulation, der Unity-Anbindung, der Tests, der Skripte und die Weltdaten. Dazu kamen einmalige Experimente mit einem Messprogramm ausserhalb des Repositorys.

| Experiment | Ergebnis |
| --- | --- |
| Acht kleine Welten gleichzeitig mit demselben Startwert erzeugen | Eine einzige Weltprüfsumme |
| 6 000 gezielt beschädigte Spielstandinhalte laden | Keine unerwartete Ausnahme. 505 Inhalte blieben gültige Welten und wurden bytegleich wieder gespeichert |
| Grosse Welt mit 200 000 Personen, vor der Beschleunigung | Erzeugen 2 293 ms, speichern 1 241 ms, laden 1 236 ms, 9 476 451 Bytes |
| Sprach- und Regionsabhängigkeit der Quellen | Alle Vergleiche und Zahlenumwandlungen sind kulturneutral. Ein bestehender Test läuft mit türkischer Regionseinstellung |

**Korrekturen.** Zu jedem Mangel entstand zuerst ein fehlschlagender Test.

| Befund | Messung vor der Korrektur | Korrektur | Tests |
| --- | --- | --- | --- |
| QS-01 · Die Sitzung für Befehle und Abfragen schützte ihren Zustand nicht. Die Projektregeln sehen Hintergrund-Threads vor | Von 800 000 Befehlen aus acht Threads kamen 755 570 an. Eine Abfrage sah den Zwischenstand 7 statt 0 | Befehle und Abfragen laufen einzeln hinter einer Sperre | Drei neue Tests in `SessionTests` |
| KTO-06 · Der Spielstandbehälter forderte die deklarierte Nutzlänge ungeprüft an | Eine Datei mit 53 Bytes und gültiger Prüfsumme forderte 268 438 472 Bytes an | DEFLATE dehnt höchstens auf das 1032-Fache. Grössere Angaben werden vor der Anforderung abgelehnt | Ein Test zur Anforderung, fünf Fälle mit 0 bis 16 777 216 Nullbytes |
| KTO-06 · Für den Leser fehlte ein Dauertest mit zufälligen Schäden | Kein Fehler gefunden | Fester Zufallstest mit 200 beschädigten Inhalten | `RandomlyDamagedContentIsEitherRejectedOrAValidWorldThatSavesUnchanged` |
| QS-06 · Die Namensprüfung erzeugte je Name ein neues SHA-256-Rechenwerk | 80 000 Prüfsummen in 354 ms | Ein Rechenwerk je Thread und direkte Hex-Ausgabe | Vergleich von 20 000 Namen auf acht Threads mit der dokumentierten Regel und einem mit `sha256sum` berechneten Wert |

**Messung unter Linux x86_64.** Ubuntu 24.04.5, Intel Xeon mit 2,10 GHz, vier Kerne, 16 GB RAM, .NET SDK 8.0.134 aus dem Ubuntu-Paketarchiv, Release. Die erste Zeile stammt aus `./scripts/test.sh` und ist eine Einzelmessung. Die übrigen Zeilen sind Mediane aus neun warmen Läufen des Messprogramms. Das Speichern ist von den Änderungen nicht betroffen.

| Messgrösse mit der mittleren Standardwelt | Vorher | Nachher |
| --- | ---: | ---: |
| Testskript: erzeugen / speichern / laden | 943 / 457 / 419 ms | 411 / 459 / 240 ms |
| 80 000 Namensprüfsummen | 354 ms | 102 ms |
| Standardwelt erzeugen inklusive Prüfung | 945 ms | 509 ms |
| Spielstand laden inklusive Prüfung | 653 ms | 413 ms |
| Weltprüfung allein | 422 ms | 197 ms |

Originalauszug aus `./scripts/test.sh` zum Quellstand `bbfa5cf`, `Simulation_net8.0_20261218161317.trx`

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.12
Standardwelt inkl. Regeln und Prüfung 411 ms, speichern 459 ms, laden inkl. Prüfung 240 ms, roh 8421441 Bytes, komprimiert 3917730 Bytes.
Datenprüfung: 8 Nationen, 288 Vereine, 576 vollständige Kader, 24 gültige Wettbewerbe, 80000 Personen, 17979 Sperreinträge, keine Namen beanstandet.
Beschädigte Spielstände: 186 abgelehnt, 14 als gültige Welt geladen und bytegleich gespeichert.
SHA-256 Standardwelt 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E

Test Run Successful.
Total tests: 146
     Passed: 146
 Total time: 16.3660 Seconds
```

**Grenzen des Nachweises.** Die Änderungen sind nur unter Linux mit .NET geprüft. Unity hat diesen Quellstand weder kompiliert noch getestet. Auf dem Mac soll `bash scripts/build-mac.command --test` 146 .NET-Tests, sechs Unity-Tests und dieselbe Weltprüfsumme bestätigen. Wie stark die Beschleunigung unter Unity wirkt, ist nicht gemessen. Die Abnahme von Paket 2 bezieht sich weiterhin auf den Quellstand `e0597e6`.

**Beobachtungen ohne Änderung.** Die folgenden Punkte hätten die abgenommene Standardwelt und ihre Prüfsumme verändert und blieben deshalb in der Härtung unberührt. Der Projektinhaber hat sie mit F13 entschieden. Die Umsetzung steht im folgenden Abschnitt.

| Beobachtung in der mittleren Standardwelt | Zahlen |
| --- | --- |
| Die Stärke der Profis hängt nicht vom Alter ab. Nur das Potenzial sinkt | 17–20 Jahre Stärke 123,9 und Potenzial 152,9 · 21–24 Jahre 124,7 und 143,4 · 25–28 Jahre 125,0 und 132,3 · 29–32 Jahre 123,7 und 123,7 · 33–37 Jahre 124,9 und 124,9 |
| Spitznamen wiederholen sich | 77 verschiedene Spitznamen bei 288 Vereinen. 79 Gruppen gleicher Spitznamen innerhalb einer Nation mit 259 Vereinen, grösste Gruppe sieben Vereine |
| Gleiche Farbpaare in derselben Liga | 23 Vereinspaare in 16 Ligen |
| Rivalen entstehen aus benachbarten Kennnummern | Fünf Gruppen von Vereinen am selben Ort, keine davon ist als Rivalität eingetragen |

## Startwelt nach F13

**Auftrag und Umfang.** Der Projektinhaber hat V28 bis V32 des [Messprotokolls](VORSCHLAG-ENGINE-E1.md) am 18. Dezember 2026 bestätigt. Die Änderung betrifft WELT-01, WELT-03, WELT-04, WELT-05 und WELT-15 aus dem abgenommenen Paket 2. Sie ergibt eine neue Standardwelt mit neuer Prüfsumme. Paket 3 ist nicht begonnen.

**Regeln.** Die Zahlenwerte der Alterskurve stehen in den Zeilen `age` und `agecurve` der [Weltdaten](../Assets/StreamingAssets/FootballLegacy/World.txt), die Spitznamen in den [Namensdaten](../Assets/StreamingAssets/FootballLegacy/Names.txt).

| Punkt | Regel in der Umsetzung |
| --- | --- |
| V28 · Stärke und Alter | Die Stärke eines Spielers ist die Stärke seiner Mannschaft plus individuelle Streuung, minus Abschlag nach Alter, plus Ausgleich. Unter 24 Jahren beträgt der Abschlag 4 Punkte je Jahr, von 24 bis 31 Jahren null, ab 32 Jahren 2 Punkte je Jahr. Profis und vereinslose Spieler sind 17 bis 37 Jahre alt mit der Mitte bei 27, Reservespieler gleichverteilt 16 bis 23. Der Ausgleich ist der Erwartungswert des Abschlags in der jeweiligen Altersverteilung, auf ganze Punkte gerundet. Das sind 4 Punkte für Profis und vereinslose Spieler bei genau 448/121 = 3,70 und 18 Punkte für die Reserve. Das Potenzial entsteht unverändert aus der Stärke und dem Entwicklungszuschlag |
| V29 · Spitznamen | Jeder Sprachraum hat 48 Spitznamen, zusammen 288. Über alle Sprachräume ist jeder nur einmal vorhanden, verglichen wird die normalisierte Schreibweise. Gesperrte Spitznamen entfallen beim Laden der Namensdaten. Der Generator zieht je Nation ohne Zurücklegen. Die Regeln verlangen schon beim Laden für jeden Sprachraum einer Nation mindestens so viele Spitznamen wie Vereine. Die Weltprüfung lehnt doppelte Spitznamen in einer Nation ab |
| V30 · Farbpaare | Haupt- und Zweitfarbe ergeben 128 geordnete Paare. Der Generator zieht je Verein neu, bis das Paar in der Nation frei ist. Die Weltprüfung lehnt doppelte Paare in einer Nation ab |
| V31 · Rivalen am selben Ort | Zuerst entstehen die Paare wie bisher aus benachbarten Vereinen einer Liga. Danach geht der Generator die Vereine einer Nation in Reihenfolge der Kennnummern durch. Der zweite Verein an einem Ort wird Rivale des ersten, die beiden bisherigen Partner bilden ein neues Paar. Ein dritter Verein am selben Ort wartet auf einen vierten |
| V32 · Zufallsströme | Aus dem Startwert entstehen der Reihe nach vier Ströme für Namen, Vereinsidentität, Kader und freie Personen. Der Zustand nach diesen vier Zügen ist der gespeicherte Generatorzustand der Welt |

| Strom | Gezogene Werte |
| --- | --- |
| Namen | Sprachraum je Verein und je freier Person, Namen von Orten, Vereinen, Stadien, Wettbewerben und Personen sowie die Spitznamen |
| Vereinsidentität | Je Verein ein Zug als Startwert eines eigenen Zweigs. Daraus folgen der Reihe nach Philosophie, Gründungsjahr, Fanfaktor sowie Farben, Wappen und Trikots. Eine Neuziehung der Farben verschiebt keinen anderen Verein |
| Kader | Reihenfolge der Stärkebänder einer Liga, Stärke, Finanzkraft, Infrastruktur und Stadionplätze der Vereine, Alter, Stärke, Profil und Vertrag der Spieler und des Stabs |
| Freie Personen | Nation, Stärke, Alter und Profil |

**Tests.** Zu jeder Regel entstand zuerst ein Test. Gegen den unveränderten Generator schlugen fünf der ersten sechs Tests fehl. Die Profis von 17 bis 19 Jahren lagen 0,18 statt 18,09 Punkte unter dem Mittel ihres Kaders. Geänderte Namensdaten verschoben die übrigen Werte, ein kleinerer Kader verschob Vereinsidentität und freie Personen. Die Rivalen am selben Ort fehlten. In der ersten geprüften Nation gab es 19 verschiedene Spitznamen bei 24 Vereinen. Der sechste Test hält die Ligamittel fest und bestand vor und nach der Änderung. Insgesamt kamen 32 Testfälle hinzu, 14 in `StartWorldTests`, acht in `NameGeneratorTests` und zehn Fälle für ungültige Weltregeln.

| Regel | Tests |
| --- | --- |
| Alterskurve und Ausgleich | `AgeCurveAndBalanceMatchTheConfirmedValues`, `PlayerAgesStayInsideTheRangesOfTheWorldData`, `AbilityFollowsTheConfirmedAgeCurveInSquadsAndAmongFreePlayers`, `EverySquadTypeKeepsTheMeanStrengthOfItsLeague`, zehn Fälle mit ungültigen Zeilen `age` und `agecurve` |
| Spitznamen | `NicknamesAreDrawnWithoutReplacementUntilTheSupplyIsExhausted` in sechs Sprachräumen, `BlockedNicknamesLeaveTheSupplyBeforeTheFirstDraw`, `TheSameNicknameInTwoLanguagesOrSpellingsIsRejected`, `TooFewOrBlockedNicknamesFailBeforeTheFirstDraw`, `EveryLanguageShipsAtLeastFortyEightDistinctUnblockedNicknames` |
| Farbpaare | `ColourPairsAreRedrawnInsideTheClubBranchUntilFree`, `NicknamesAndColourPairsAreUniqueWithinEveryNation` |
| Weltprüfung | `DuplicateNicknameOrColourPairInOneNationIsRejectedButAllowedAcrossNations` |
| Rivalen am selben Ort | `ClubsInTheSamePlaceBecomeRivalsAndTheirFormerPartnersFormANewPair` mit der Standardwelt und einer Welt mit zwölf Orten je Sprachraum |
| Zufallsströme | `ChangedNameDataShiftsNoOtherValue`, `ChangedSquadSizeShiftsNeitherClubIdentityNorFreePersons`, `ClubIdentityDependsOnlyOnSeedAndClubNumber`, `RandomStreamsOfTheStandardWorldNeverOverlap` |

**Messung unter Linux x86_64.** Ubuntu 24.04.5, Intel Xeon mit 2,10 GHz, vier Kerne, 16 GB RAM, .NET SDK 8.0.134 aus dem Ubuntu-Paketarchiv, Release. Originalauszug aus `./scripts/test.sh` zum Quellstand `52a496f`, `Simulation_net8.0_20261218170011.trx`. Die Zeiten sind Einzelmessungen. Vier Läufe des Testskripts ergaben für das Erzeugen 403 bis 518 ms. Vor der Änderung waren es in zwei Läufen 377 und 411 ms.

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.04
Profis 17–19 Jahre: 333 Spieler, Abstand zum Mittel der Gruppe -18.19, erwartet -18.36
Profis 20–23 Jahre: 1337 Spieler, Abstand zum Mittel der Gruppe -5.38, erwartet -5.39
Profis 24–31 Jahre: 4286 Spieler, Abstand zum Mittel der Gruppe 3.59, erwartet 3.55
Profis 32–34 Jahre: 868 Spieler, Abstand zum Mittel der Gruppe -0.23, erwartet -0.09
Profis 35–37 Jahre: 376 Spieler, Abstand zum Mittel der Gruppe -5.20, erwartet -5.43
Reserve 16–17 Jahre: 1409 Spieler, Abstand zum Mittel der Gruppe -11.37, erwartet -11.43
Reserve 18–19 Jahre: 1478 Spieler, Abstand zum Mittel der Gruppe -4.03, erwartet -3.82
Reserve 20–21 Jahre: 1426 Spieler, Abstand zum Mittel der Gruppe 3.93, erwartet 3.82
Reserve 22–23 Jahre: 1447 Spieler, Abstand zum Mittel der Gruppe 11.31, erwartet 11.40
Vereinslose 17–19 Jahre: 2125 Spieler, Abstand zum Mittel der Gruppe -18.94, erwartet -18.92
Vereinslose 20–23 Jahre: 7596 Spieler, Abstand zum Mittel der Gruppe -5.28, erwartet -5.34
Vereinslose 24–31 Jahre: 25120 Spieler, Abstand zum Mittel der Gruppe 3.70, erwartet 3.70
Vereinslose 32–34 Jahre: 5236 Spieler, Abstand zum Mittel der Gruppe -0.17, erwartet -0.03
Vereinslose 35–37 Jahre: 2014 Spieler, Abstand zum Mittel der Gruppe -5.76, erwartet -5.61
Rivalen am selben Ort: 5 Paare in der Standardwelt, 120 Paare in der Welt mit zwölf Orten je Sprachraum.
Farbpaare: 36 von 288 Vereinen neu gezogen, alle Paare je Nation verschieden.
Spitznamen: 288 Einträge in sechs Sprachräumen, alle verschieden, keiner gesperrt.
Standardwelt inkl. Regeln und Prüfung 518 ms, speichern 440 ms, laden inkl. Prüfung 218 ms, roh 8422267 Bytes, komprimiert 3925251 Bytes.
Datenprüfung: 8 Nationen, 288 Vereine, 576 vollständige Kader, 24 gültige Wettbewerbe, 80000 Personen, 17979 Sperreinträge, keine Namen beanstandet.
Alter: Profis 17–37 im Mittel 26.99, Reserve 16–23 im Mittel 19.51, vereinslose Spieler 17–37 im Mittel 27.01.
Beschädigte Spielstände: 185 abgelehnt, 15 als gültige Welt geladen und bytegleich gespeichert.
Zufallsströme: 293 Startpunkte, kleinster Abstand 2^49.7 Züge.
SHA-256 Standardwelt F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F

Test Run Successful.
Total tests: 178
     Passed: 178
 Total time: 17.5163 Seconds
```

**Neue Standardwelt.** Die Wertepaare geben je Nation die erste und zweite Liga an. Die Vorgabe ist die Stärke der Liga aus den Weltdaten, für die Reserve vermindert um den Reserveabstand von 24 Punkten. Der Test lässt 2,0 Punkte Abstand zu. Die grössten Abstände sind 1,4 Punkte bei den Profis der ersten Liga von Italien und bei der Reserve der zweiten Liga von Deutschland. Die Zahl der Personen je Beruf ist unverändert.

| Nation | Vereine | Stärke Profis | Vorgabe | Stärke Reserve | Vorgabe | Finanzkraft | Infrastruktur |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Schweiz | 12 / 12 | 112,6 / 92,1 | 112 / 91 | 88,3 / 67,0 | 88 / 67 | 38,0 / 23,2 | 11,8 / 9,1 |
| Deutschland | 18 / 18 | 144,0 / 120,8 | 144 / 121 | 120,0 / 95,6 | 120 / 97 | 70,7 / 49,2 | 16,0 / 13,2 |
| Österreich | 12 / 16 | 110,9 / 88,4 | 111 / 88 | 87,0 / 63,4 | 87 / 64 | 36,2 / 19,1 | 12,1 / 9,1 |
| England | 20 / 24 | 154,9 / 130,4 | 155 / 130 | 131,0 / 105,2 | 131 / 106 | 81,0 / 58,4 | 16,8 / 14,2 |
| Spanien | 20 / 22 | 149,1 / 124,2 | 148 / 124 | 125,1 / 99,6 | 124 / 100 | 70,5 / 47,0 | 16,4 / 12,8 |
| Italien | 20 / 20 | 141,6 / 118,4 | 143 / 119 | 118,2 / 94,4 | 119 / 95 | 68,7 / 42,8 | 14,6 / 11,7 |
| Frankreich | 18 / 18 | 137,7 / 114,6 | 137 / 115 | 113,1 / 90,2 | 113 / 91 | 63,1 / 39,3 | 15,1 / 12,2 |
| Niederlande | 18 / 20 | 126,4 / 100,8 | 126 / 102 | 102,2 / 77,5 | 102 / 78 | 51,5 / 28,6 | 13,7 / 10,9 |

**Vergleich mit den Beobachtungen vor der Änderung.** Die Werte der neuen Welt stammen aus dem Messprogramm ausserhalb des Repositorys.

| Beobachtung in der mittleren Standardwelt | Vorher | Nachher |
| --- | --- | --- |
| Stärke und Potenzial der Profis nach Alter | 17–20 Jahre 123,9 und 152,9 · 21–24 Jahre 124,7 und 143,4 · 25–28 Jahre 125,0 und 132,3 · 29–32 Jahre 123,7 und 123,7 · 33–37 Jahre 124,9 und 124,9 | 17–20 Jahre 108,7 und 138,3 · 21–24 Jahre 122,7 und 141,3 · 25–28 Jahre 128,5 und 136,0 · 29–32 Jahre 128,9 und 128,9 · 33–37 Jahre 121,5 und 121,5 |
| Spitznamen | 77 verschiedene bei 288 Vereinen, 79 Gruppen gleicher Spitznamen innerhalb einer Nation | 246 verschiedene bei 288 Vereinen, keine Dublette innerhalb einer Nation |
| Gleiche Farbpaare | 23 Vereinspaare in 16 Ligen | Keines, weder in einer Liga noch in einer Nation |
| Vereine am selben Ort | Fünf Gruppen, keine als Rivalität eingetragen | Fünf Paare, alle gegenseitige Rivalen |
| Spielstand | 8 421 441 Bytes roh, 3 917 730 Bytes komprimiert | 8 422 267 Bytes roh, 3 925 251 Bytes komprimiert |

**Grenzen des Nachweises.** Die neue Startwelt ist nur unter Linux mit .NET geprüft. Unity hat diesen Quellstand weder kompiliert noch getestet. Der Unity-Test `WorldFactoryTests` erwartet bereits die neue Prüfsumme. Auf dem Mac soll `bash scripts/build-mac.command --test` 178 .NET-Tests, sechs Unity-Tests und die Prüfsumme `F9C4DD0E…E459F` bestätigen. Die Abnahme von Paket 2 bezieht sich weiterhin auf den Quellstand `e0597e6` mit der früheren Standardwelt.

**Mac-Lauf vom 18. Dezember 2026.** Der Projektinhaber hat `bash scripts/build-mac.command --test` im Ordner `myFM27-main` ausgeführt. Dieser Ordner enthält den Zweig `main` mit dem Quellstand `5d96806`. Die Ausgabe zu `Simulation_net8.0_20261218180712.trx` zeigt 135 bestandene .NET-Tests, sechs bestandene Unity-Tests und die frühere Prüfsumme `252BCFF2…3523E`. Der Lauf bestätigt damit erneut den abgenommenen Stand von Paket 2. Er prüft weder die Härtung noch die neue Startwelt. Diese liegen auf dem Zweig `claude/determined-lovelace-vm84w9`. Erwartet sind dort 178 .NET-Tests und die Prüfsumme `F9C4DD0E…E459F`.

```text
Mac arm64 · macOS 26.6.2 · 17179869184 Bytes RAM
Standardwelt inkl. Regeln und Prüfung 235 ms, speichern 192 ms, laden inkl. Prüfung 118 ms, roh 8421441 Bytes, komprimiert 3917730 Bytes.
SHA-256 Standardwelt 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Gesamtzahl Tests: 135
     Bestanden: 135
 Gesamtzeit: 5.0950 Sekunden
Unity EditMode · Passed · 6 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 1038 ms · Speichern 353 ms · Laden 532 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Tests abgeschlossen · Dauer 54 s
```

Der Projektinhaber hat danach angeordnet, direkt mit Paket 3 weiterzufahren. Die Engine entsteht auf der neuen Standardwelt. Weicht ein späterer Mac-Lauf von der Linux-Prüfsumme ab, sind alle Messungen auf dieser Welt zu wiederholen.

**Folgen der Änderung.**

- Ein Spielstand der früheren Standardwelt lässt sich nicht mehr laden. Im Experiment wurde sie mit dem Quellstand `d792491` gespeichert (3 917 730 Bytes) und mit dem neuen Stand geladen. Die Weltprüfung lehnte sie mit «Doppelter Spitzname.» ab. Eine Migration gibt es nicht. Spielstände entstanden bisher nur in Tests und wurden dort wieder gelöscht.
- Zwölf Vereine haben ihren Rivalen in der anderen Liga derselben Nation. Drei der fünf Ortspaare verbinden beide Ligastufen, ihre früheren Partner bilden drei weitere Paare über die Ligagrenze.
- Der Ausgleich der Profis ist gerundet. Im Erwartungswert liegt ein Profikader damit 0,30 Punkte über der Stärke seines Vereins.
- Kein Ort der Standardwelt hat mehr als zwei Vereine. Dieser Fall ist nur mit der Testwelt geprüft.
- Die Ausschlussliste hat keine eigene Quelle für Spitznamen realer Vereine. Die 288 Spitznamen sind erfunden und von Hand auf bekannte Spitznamen durchgesehen. Ein datengestützter Nachweis fehlt.

## Paket 3 · Match-Engine und Labor

Das Paket läuft seit dem 18. Dezember 2026. Es ist noch nicht abgeschlossen. Die Tabelle zeigt den tatsächlichen Stand je Arbeitsschritt. Jeder Schritt endet mit grünem Testskript und einem eigenen Commit.

| Schritt | Inhalt | Stand |
| --- | --- | --- |
| 3.1 | Festkomma-Rechenkern nach V15 | Erledigt, Commit `71cd612` |
| 3.2 | Matchdaten und Eingaben nach V1, V4, V9, V10 und V15 | Erledigt, Commit `2f8e8b2` |
| 3.3 | Ballphysik und Tor (ME-01, ME-30, ME-31) | Erledigt, Commit `3795e7f` |
| 3.4 | Bewegung und Kondition (ME-03, ME-20, ME-27, ME-29) | Erledigt |
| 3.5 | Spielkern mit Wahrnehmung, Entscheidungen, Aktionen, Zweikämpfen und Torhüter | Offen |
| 3.6 | Regeln, Standards, Heimvorteil und KI-Trainer im Spiel | Offen |
| 3.7 | Ereignisdaten, Kennzahlen und Matchaufzeichnung | Offen |
| 3.8 | Rechenkern der Schnellsimulation | Offen |
| 3.9 | Labor mit Massensimulation, 30 Szenen, HTML-Debugger und Build-Vergleich | Offen |
| 3.10 | Dokumentation und Bericht | Offen |

### Schritt 3.1 · Festkomma-Rechenkern

`Assets/FootballLegacy/Simulation/Match/FixedMath.cs` enthält Sinus, Kosinus, Arkustangens, Wurzel und gerundete Produkte als reine Ganzzahlfunktionen. Ein Winkel hat 65 536 Teile je Vollkreis. Die Tabellen entstehen beim ersten Zugriff aus Reihen mit ganzen Zahlen und nicht aus Funktionen der Laufzeitbibliothek. Acht Tests vergleichen mit Referenzwerten. Sie dürfen dafür Gleitkommazahlen nutzen, weil sie den Zustand der Simulation nicht verändern.

```text
Arkustangens: grösste Abweichung 0.659 von 65536 Winkelteilen.
Sinus und Kosinus: grösste Abweichung 0.969 von 65536 Teilen.
SHA-256 Rechentabellen 005B39BFA4B7E23E791DAE5C8E5E516894574BA241C6A3E269BA148A503D0EB1
```

Der Fingerabdruck der Tabellen steht fest im Test. Er muss auf dem Mac und in Unity gleich sein. Dieser Vergleich steht noch aus.

### Schritt 3.2 · Matchdaten und Eingaben

| Datei | Inhalt |
| --- | --- |
| `Assets/StreamingAssets/FootballLegacy/Tactics.txt` | Sechs Formationen (V9), elf Rollen mit Ball und fünf gegen den Ball (V1), Standardrolle je Position, Handschrift der fünf Philosophien und offene Trainerregeln (V10), Laborwerte der Wechsel (V7), Wirkung der Positionseignung |
| `Match/Pitch.cs` | Feldmasse nach ME-03. Eine Längeneinheit ist ein Zwanzigstel Millimeter |
| `Match/Tactics.cs`, `Match/TacticRules.cs` | Zehn Teamanweisungen (V4) als kompakter Wert, Formationen und Rollen als Daten, vollständige Prüfung beim Laden |
| `Match/MatchInput.cs` | Kader, Aufstellung, Platzzustand, Startwert und Eingriffe. Startwert und Eingriffe bilden die Matchaufzeichnung (ME-04) |
| `Match/LineupBuilder.cs` | Aufstellung der KI: beste Elf auf den Hauptpositionen, stärkere der zwei Formationen der Philosophie, Bank mit Torhüter und einem Spieler je Position |
| `Players/PlayerProfile.cs` | Referenzspieler nach V15 und Kopie mit einem geänderten Attribut für V20 |

35 Tests prüfen diese Daten. Der Test zu V9 bestätigt die Annahme des Messprotokolls an der Standardwelt:

```text
Aufstellungen: 1728 Formationen von 288 Profikadern mit Spielern auf der Hauptposition besetzt.
Formationswahl: 136 von 288 Profikadern wählen die zweite Formation ihrer Philosophie.
```

Ein erster Entwurf zog einen stärkeren Spieler auf fremder Position einem schwächeren auf der Hauptposition vor. Der Test zu V9 deckte das auf. Die Regel folgt jetzt dem Wortlaut von V10. Nur wenn auf einer Position niemand verfügbar ist, rückt der geeignetste übrige Spieler nach.

Die Wirkung der Positionseignung (820, 900, 960 und 1000 Promille) ist eine eigene Festlegung und steht in den Daten. Die PRD nennt dafür keinen Wert.

Testskript nach Schritt 3.2 unter Linux:

```text
Test Run Successful.
Total tests: 221
     Passed: 221
 Total time: 21.9358 Seconds
Results File: /home/user/myFM27/Build/Tests/Simulation_net8.0_20261218172931.trx
```

### Schritt 3.3 · Ballphysik und Tor

`Match/Ball.cs` rechnet den Ball als freien Körper mit Schwerkraft, Luftwiderstand, Effet, Aufsprung und Rollreibung (ME-30 ohne Wind). Trockener, nasser und schlechter Rasen haben eigene Werte für Rollreibung, Rücksprung und Tempoverlust beim Aufsetzen. Auf schlechtem Platz streut der Aufsprung und der rollende Ball verspringt gelegentlich. Pfosten und Latte sind Zylinder mit 12 cm Durchmesser. Nahe am Tor rechnet der Ball in Teilschritten von 4 cm und prallt an der Kontaktnormalen ab (ME-31). Ein Tor zählt nur, wenn der ganze Ball die Linie zwischen den Pfosten und unter der Latte überquert hat (ME-01). Alle Zahlen stehen in `Match.txt`. `Match/MatchRules.cs` lehnt fehlende, doppelte, unbekannte und ungültige Werte ab.

Der Luftwiderstand folgt dem Widerstandsbeiwert 0,25 eines Fussballs: Verzögerung = 0,01326 · v². Die Rollreibung liegt im Bereich der Rollprüfung für Rasenplätze (4 bis 8 m Rollweite nach der Rampe).

```text
Flugweite: 36.76 m bei 25 m/s und 30 Grad (ohne Luft 55.22 m), 7.76 m bei 10 m/s (ohne Luft 8.84 m).
Rollweite bei 3.74 m/s: trocken 4.96 m, nass 6.62 m, schlechter Platz 3.62 m.
Rücksprung aus 2 m: trocken 0.62 m, nass 0.46 m, schlechter Platz 0.39 m.
Effet bei 25 m/s: ohne 25.81 m gerade, voller Seitendrall 4.26 m Abweichung, halber 2.13 m, Vorwärtsdrall 16.93 m, Rückwärtsdrall 40.14 m.
Pfosten bei 18 m/s: 210 Tore, 16 via Pfosten ins Tor, 40 zurück ins Feld, 14 via Pfosten ins Aus, 182 daneben.
Pfosten bei 34 m/s: 210 Tore, 20 via Pfosten ins Tor, 38 zurück ins Feld, 12 via Pfosten ins Aus, 182 daneben.
Latte bei 28 m/s: 124 Tore, 7 via Latte ins Tor, 21 zurück ins Feld, 7 via Latte über das Tor, 112 darüber.
Schlechter Platz: 200 gleiche Bälle streuen seitlich über 4.51 m.
```

21 Tests decken Flug, Energieverlust bis zum Stillstand, Rollen, Aufsprung, Effet, Pfosten, Latte, Linienübertritt, Abprall von Körpern, Wiederholbarkeit und ungültige Daten ab. Zwei Erwartungen im ersten Testentwurf waren zu eng geschätzt (Flugweite mindestens 38 m, Lattentest ohne Luftwiderstand). Sie folgen jetzt der physikalischen Grundlage. Der Abprall von Spielern und Torhüter gehört zu Schritt 3.5, weil er die Spieler braucht.

### Schritt 3.4 · Bewegung und Kondition

`Match/Actor.cs` enthält den Spieler auf dem Feld. Die Beschleunigung nimmt mit dem Tempo ab und endet beim Höchsttempo. Bremsen und Querbeschleunigung sind begrenzt, daraus folgt ein Wendekreis, der mit dem Tempo wächst (ME-20). Der Körper dreht mit begrenzter Rate. Seitwärts, rückwärts und aus verkehrter Stellung ist der Spieler langsamer. Zwei Körper können nicht am selben Ort stehen, der schwerere weicht weniger. Die Kondition hat zwei Speicher (ME-27): Die Sprintreserve leert sich über 78 % des Höchsttempos und füllt sich mit der Sprint-Erholung. Der Ausdauerspeicher sinkt mit dem Weg, Sprints kosten mehr. Müdigkeit senkt das Höchsttempo und erhöht die Streuung der Ausführung. Attribute ohne Wert für den Spielertyp (Feldspieler im Tor und umgekehrt) erhalten den Datenwert `MissingSkill`.

| Attribut | Wirkung | Messwert des Referenzspielers |
| --- | --- | --- |
| Schnelligkeit | Höchsttempo 7,6 m/s plus 0,11 m/s je Punkt | 8,67 m/s bei 10, 8,89 m/s bei 12, 9,21 m/s bei 15 |
| Antritt | Beschleunigung im Stand 6,5 m/s² plus 0,3 m/s² je Punkt | Erste 10 m in 1,90 s bei 10, 1,86 s bei 12, 1,81 s bei 15 |
| Beweglichkeit | Querbeschleunigung 5,5 m/s² plus 0,25 m/s² je Punkt | Wende um 90 Grad bei 5 m/s in 0,70 s bei 10 und 0,60 s bei 15 |
| Sprint-Erholung | Füllrate der Sprintreserve | Voll nach 25,25 s bei 10, 20,50 s bei 12, 19,30 s bei 15 |
| Ausdauer | Verbrauch je Weg | Nach 11 km Restspeicher 41 % bei 10, 45 % bei 12, 52 % bei 15 |

```text
Höchsttempo: Schnelligkeit 10 8.67 m/s, 12 8.89 m/s, 15 9.21 m/s. 40 m aus dem Stand: 5.41 s gegen 5.19 s.
Erste 10 m aus dem Stand: Antritt 10 1.90 s, 12 1.86 s, 15 1.81 s.
Bremsen: 40 m Sprint mit Halt in 6.05 s, 0.00 m über das Ziel hinaus.
Wende um 90 Grad: im Trab 0.86 m Auslauf in 0.50 s, im Sprint 4.89 m in 1.10 s. Bei 5 m/s: Beweglichkeit 10 0.70 s, 15 0.60 s.
Mit Blick nach vorn: vorwärts 8.89 m/s, seitwärts 6.15 m/s, rückwärts 4.91 m/s.
Sprintreserve: leer nach 7.30 s Vollsprint, danach 6.96 m/s. Voll nach 20.50 s bei Sprint-Erholung 12, 25.25 s bei 10, 19.30 s bei 15.
Ausdauer nach 90 Minuten gleicher Belastung: Ausdauer 10: 10.93 km, Speicher 41 %, Höchsttempo 8.47 m/s. Ausdauer 12: 10.96 km, Speicher 45 %, Höchsttempo 8.57 m/s. Ausdauer 15: 11.00 km, Speicher 52 %, Höchsttempo 8.72 m/s. Frisch 8.92 m/s.
3 km Pendellauf: im Trab 15.0 % des Speichers verbraucht, im Sprint 17.3 %.
```

Zehn Tests prüfen Höchsttempo, Antritt, Bremsweg, Wendekreis, Körperdrehung, Sprintreserve, Ausdauer, Startzustand aus dem Profil und den Körperkontakt. Ein Test über 6 000 Schritte mit zufälligen Zielen weist nach, dass kein Spieler gleitet oder springt: Ort und Tempo gehören in jedem Schritt zusammen, und das Tempo ändert sich nie stärker als Antritt, Bremse und Wende erlauben.

Der erste Entwurf verfehlte drei eigene Zielwerte. Die ersten 10 m dauerten 2,03 s, der Vollsprint hielt 9,45 s und eine Kehrtwende kostete keine Zeit. Antritt und Sprintreserve sind in den Daten nachgestellt, und der Antritt gegen die Blickrichtung ist jetzt schwächer. Die Laufleistung einer ganzen Partie (ME-29) lässt sich erst mit dem Spielkern messen.

## Stand der Arbeitspakete

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | Abgenommen | Keiner |
| 2 Simulationskern | Abgenommen zum Quellstand `e0597e6`. Härtung und Startwelt nach F13 nur unter Linux geprüft | Mac- und Unity-Lauf auf dem Entwicklungszweig mit der neuen Weltprüfsumme. Der Lauf vom 18. Dezember prüfte `main` |
| 3 Match-Engine und Labor | In Arbeit seit dem 18. Dezember 2026 | Vollsimulation, Rechenkern der Schnellsimulation, 30 Szenentests, 2D-Debugger, Geräte- und Build-Vergleich |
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

- **F8–F11** betreffen Wettbewerbsregeln, Grenzen zwischen den Etappen, Vereinsführung und Kontodienste. Der [Fragenkatalog](PLAN-E1.md#offene-fragen) nennt die ausstehenden Entscheide. Neun Ersatzspieler und die Wechselregeln der Engine gelten als Laborwerte, bis F8 entschieden ist.
- **Eigene Zielwerte.** Die Bezugstabelle der erwarteten Tore und fast alle Szenenkorridore im [Messprotokoll](VORSCHLAG-ENGINE-E1.md) sind eigene Festlegungen ohne Datengrundlage (Kennzeichnung E). Erweist sich ein Wert in der ersten vollständigen Messung als unhaltbar, folgt ein begründeter Änderungsantrag. Die Ziele werden nicht still an die Engine angepasst.
- **Startwelt nach F13.** Der Mac- und Unity-Lauf steht aus. Spielstände der früheren Standardwelt werden beim Laden abgelehnt, eine Migration gibt es nicht. Zwölf Vereine haben ihren Rivalen in der anderen Liga. Für die Spitznamen fehlt ein datengestützter Abgleich mit realen Vereinen. Die Einzelheiten stehen im Abschnitt [Startwelt nach F13](#startwelt-nach-f13).
- **Sitzung.** Eine Abfrage wartet, solange ein Befehl läuft. Lange Abläufe wie der Tagesfortschritt müssen in Paket 6 in kurze Befehle zerlegt werden oder eine entkoppelte Ansicht erhalten, damit der Hauptthread frei bleibt.
- **Spielstand.** Nach einem harten Absturz während des Speicherns bleibt die temporäre Datei im Zielordner liegen. Ein Aufräumen ist noch nicht gebaut. Der Austausch eines bestehenden Spielstands ist auf dem Mac mit .NET geprüft, unter Unity nur das erste Speichern.
- **F12** betrifft die Testumgebung. Der aktuelle Arbeitsbereich läuft unter Linux x86_64 und hat keinen direkten Zugriff auf den vorgesehenen Mac. Die Unity-CLI meldet hier keinen installierten Editor. Das Mac-Werkzeug `hdiutil` fehlt. Für QS-05 fehlt weiterhin das Referenzgerät mit 8 GB RAM.

Das .NET SDK 8.0.428, die NuGet-Testabhängigkeiten, ShellCheck und die Unity-CLI 1.3.0 lagen im ignorierten Verzeichnis `.local-tools/` des früheren Arbeitsbereichs. Der Arbeitsbereich vom 18. Dezember 2026 ist ein neuer Linux-Container ohne dieses Verzeichnis. Dort stammt das .NET SDK 8.0.134 aus dem Ubuntu-Paketarchiv. Unity-CLI und ShellCheck wurden dort nicht verwendet. In der Linux-Umgebung wurden keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
