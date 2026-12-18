# Football Legacy – Status E1 «Spielbarer Kern»

**Paket 2 «Simulationskern» ist abgenommen.** Auf dem Mac bestanden alle 141 Tests. Unity und .NET auf dem Mac sowie .NET unter Linux erzeugten dieselbe Standardwelt. Paket 3 wartet auf «weiter».

**Stand 18. Dezember 2026.** Nach einer Gesamtanalyse wurde der abgenommene Kern gehärtet und beschleunigt. Unter Linux bestehen 146 .NET-Tests bei bytegleicher Standardwelt. Der Mac- und Unity-Lauf für diesen Stand steht aus. Eine Match-Engine gibt es noch nicht, sie beginnt erst mit Paket 3.

**Entscheide vom 18. Dezember 2026.** Der Projektinhaber hat alle 33 Punkte des [Messprotokolls](VORSCHLAG-ENGINE-E1.md) bestätigt. Damit sind F3, F5, F6, F7 und F13 geschlossen. Die Bestätigung ist kein «weiter» für Paket 3.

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
- **F13** ist geklärt (V28 bis V32). Die Startwelt wird vor Paket 3 geändert. V28 enthielt einen Widerspruch zwischen Regel und Rechenbeispiel. Auf Rückfrage vom 18. Dezember 2026 gilt der Abschlag von 2 Punkten je Jahr ab 32 Jahren, also 12 Punkte bei 37 Jahren.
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

Die Wertepaare geben je Nation die erste und zweite Liga an. Stärke ist der Mittelwert der internen Profistärken (1–200), Finanzkraft ein Index (1–100) und Infrastruktur eine Stufe (1–20). Geprüft sind Streuung, höhere Erstligamittel und Überschneidung der Bereiche in allen acht Nationen der Standardwelt.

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

**Beobachtungen ohne Änderung.** Die folgenden Punkte würden die abgenommene Standardwelt und ihre Prüfsumme verändern. Sie brauchen einen Entscheid des Projektinhabers und sind als F13 im Abschnitt zu den Hindernissen erfasst.

| Beobachtung in der mittleren Standardwelt | Zahlen |
| --- | --- |
| Die Stärke der Profis hängt nicht vom Alter ab. Nur das Potenzial sinkt | 17–20 Jahre Stärke 123,9 und Potenzial 152,9 · 21–24 Jahre 124,7 und 143,4 · 25–28 Jahre 125,0 und 132,3 · 29–32 Jahre 123,7 und 123,7 · 33–37 Jahre 124,9 und 124,9 |
| Spitznamen wiederholen sich | 77 verschiedene Spitznamen bei 288 Vereinen. 79 Gruppen gleicher Spitznamen innerhalb einer Nation mit 259 Vereinen, grösste Gruppe sieben Vereine |
| Gleiche Farbpaare in derselben Liga | 23 Vereinspaare in 16 Ligen |
| Rivalen entstehen aus benachbarten Kennnummern | Fünf Gruppen von Vereinen am selben Ort, keine davon ist als Rivalität eingetragen |

## Stand der Arbeitspakete

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | Abgenommen | Keiner |
| 2 Simulationskern | Abgenommen, Härtung vom 18. Dezember nur unter Linux geprüft | Mac- und Unity-Lauf zum Quellstand `bbfa5cf` |
| 3 Match-Engine und Labor | Wartet auf «weiter» | Vollsimulation, Rechenkern der Schnellsimulation, 30 Szenentests, 2D-Debugger, Geräte- und Build-Vergleich |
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
- **Sitzung.** Eine Abfrage wartet, solange ein Befehl läuft. Lange Abläufe wie der Tagesfortschritt müssen in Paket 6 in kurze Befehle zerlegt werden oder eine entkoppelte Ansicht erhalten, damit der Hauptthread frei bleibt.
- **Spielstand.** Nach einem harten Absturz während des Speicherns bleibt die temporäre Datei im Zielordner liegen. Ein Aufräumen ist noch nicht gebaut. Der Austausch eines bestehenden Spielstands ist auf dem Mac mit .NET geprüft, unter Unity nur das erste Speichern.
- **F12** betrifft die Testumgebung. Der aktuelle Arbeitsbereich läuft unter Linux x86_64 und hat keinen direkten Zugriff auf den vorgesehenen Mac. Die Unity-CLI meldet hier keinen installierten Editor. Das Mac-Werkzeug `hdiutil` fehlt. Für QS-05 fehlt weiterhin das Referenzgerät mit 8 GB RAM.

Das .NET SDK 8.0.428, die NuGet-Testabhängigkeiten, ShellCheck und die Unity-CLI 1.3.0 lagen im ignorierten Verzeichnis `.local-tools/` des früheren Arbeitsbereichs. Der Arbeitsbereich vom 18. Dezember 2026 ist ein neuer Linux-Container ohne dieses Verzeichnis. Dort stammt das .NET SDK 8.0.134 aus dem Ubuntu-Paketarchiv. Unity-CLI und ShellCheck wurden dort nicht verwendet. In der Linux-Umgebung wurden keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
