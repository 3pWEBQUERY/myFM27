# Football Legacy – Status E1 «Spielbarer Kern»

**Paket 2 «Simulationskern» ist zum Quellstand `e0597e6` abgenommen.** Auf dem Mac bestanden alle 141 Tests. Unity und .NET auf dem Mac sowie .NET unter Linux erzeugten dieselbe Standardwelt.

**Härtung vom 18. Dezember 2026.** Nach einer Gesamtanalyse wurde der abgenommene Kern gehärtet und beschleunigt. Unter Linux bestanden 146 .NET-Tests bei unveränderter Standardwelt. Eine Match-Engine gibt es noch nicht, sie beginnt erst mit Paket 3.

**Entscheide vom 18. Dezember 2026.** Der Projektinhaber hat alle 33 Punkte des [Messprotokolls](VORSCHLAG-ENGINE-E1.md) bestätigt. Damit sind F3, F5, F6, F7 und F13 geschlossen. Die Bestätigung ist kein «weiter» für Paket 3.

**Startwelt nach F13.** Die Startwelt ist nach V28 bis V32 geändert. Unter Linux bestehen 178 .NET-Tests. Die Standardwelt hat die neue Prüfsumme `F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F`. Der Mac- und Unity-Lauf für die Härtung und die neue Startwelt steht aus.

**Paket 3 «Match-Engine und Labor» ist gebaut, aber nicht abgenommen.** Der Projektinhaber hat am 18. Dezember 2026 «direkt weiter» angeordnet. Seit dem 19. Dezember 2026 liegen Vollsimulation, Rechenkern der Schnellsimulation und Labor vor. Unter Linux bestehen 530 .NET-Tests. Der Kandidat besteht in einer Laborsaison 10 von 21 Zielwerten und 3 von 30 Szenen. Der Mac-Lauf vom 18. Dezember prüfte den Zweig `main` und nicht den Entwicklungszweig. Der Mac- und Unity-Lauf mit Gerätevergleich steht aus. Paket 4 hat nicht begonnen. Die Einzelheiten stehen im Abschnitt [Stand von Paket 3](#schritt-310--stand-von-paket-3).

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

Das Paket lief vom 18. bis 19. Dezember 2026. Alle zehn Arbeitsschritte sind erledigt. Abgenommen ist es nicht, der Lauf auf dem Mac fehlt. Die Tabelle zeigt den Stand je Arbeitsschritt. Jeder Schritt endet mit grünem Testskript und einem eigenen Commit.

| Schritt | Inhalt | Stand |
| --- | --- | --- |
| 3.1 | Festkomma-Rechenkern nach V15 | Erledigt, Commit `71cd612` |
| 3.2 | Matchdaten und Eingaben nach V1, V4, V9, V10 und V15 | Erledigt, Commit `2f8e8b2` |
| 3.3 | Ballphysik und Tor (ME-01, ME-30, ME-31) | Erledigt, Commit `3795e7f` |
| 3.4 | Bewegung und Kondition (ME-03, ME-20, ME-27, ME-29) | Erledigt, Commit `39ddf25`. Antritt und Wendigkeit in 3.5 nachgestellt |
| 3.5 | Spielkern mit Wahrnehmung, Entscheidungen, Aktionen, Zweikämpfen und Torhüter | Erledigt, Commit `d9a00cd` |
| 3.6 | Regeln, Standards, Heimvorteil und KI-Trainer im Spiel | Erledigt, Commit `280e134` |
| 3.7 | Ereignisdaten, Kennzahlen und Matchaufzeichnung | Erledigt, Commit `90be126` |
| 3.8 | Rechenkern der Schnellsimulation | Erledigt, Commit `659521e` |
| 3.9 | Labor mit Massensimulation, 30 Szenen, HTML-Debugger und Build-Vergleich | Erledigt, Commit `6f33e39` |
| 3.10 | Dokumentation und Bericht | Erledigt |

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
| Antritt | Beschleunigung im Stand 8,675 m/s² plus 0,15 m/s² je Punkt | Erste 10 m in 1,86 s bei 10, 1,84 s bei 12, 1,81 s bei 15 |
| Beweglichkeit | Querbeschleunigung 7,31 m/s² plus 0,125 m/s² je Punkt | Wende um 90 Grad bei 5 m/s in 0,65 s bei 10 und 0,60 s bei 15 |
| Sprint-Erholung | Füllrate der Sprintreserve | Voll nach 25,25 s bei 10, 20,50 s bei 12, 19,30 s bei 15 |
| Ausdauer | Verbrauch je Weg | Nach 11 km Restspeicher 41 % bei 10, 45 % bei 12, 52 % bei 15 |

```text
Höchsttempo: Schnelligkeit 10 8.67 m/s, 12 8.89 m/s, 15 9.21 m/s. 40 m aus dem Stand: 5.38 s gegen 5.16 s.
Erste 10 m aus dem Stand: Antritt 10 1.86 s, 12 1.84 s, 15 1.81 s.
Bremsen: 40 m Sprint mit Halt in 6.00 s, 0.00 m über das Ziel hinaus.
Wende um 90 Grad: im Trab 0.83 m Auslauf in 0.45 s, im Sprint 4.75 m in 1.05 s. Bei 5 m/s: Beweglichkeit 10 0.65 s, 15 0.60 s.
Mit Blick nach vorn: vorwärts 8.89 m/s, seitwärts 6.15 m/s, rückwärts 4.91 m/s.
Sprintreserve: leer nach 7.20 s Vollsprint, danach 6.96 m/s. Voll nach 20.50 s bei Sprint-Erholung 12, 25.25 s bei 10, 19.30 s bei 15.
Ausdauer nach 90 Minuten gleicher Belastung: Ausdauer 10: 10.95 km, Speicher 41 %, Höchsttempo 8.46 m/s. Ausdauer 12: 10.98 km, Speicher 45 %, Höchsttempo 8.57 m/s. Ausdauer 15: 11.03 km, Speicher 52 %, Höchsttempo 8.72 m/s. Frisch 8.92 m/s.
3 km Pendellauf: im Trab 15.0 % des Speichers verbraucht, im Sprint 17.4 %.
```

Zehn Tests prüfen Höchsttempo, Antritt, Bremsweg, Wendekreis, Körperdrehung, Sprintreserve, Ausdauer, Startzustand aus dem Profil und den Körperkontakt. Ein Test über 6 000 Schritte mit zufälligen Zielen weist nach, dass kein Spieler gleitet oder springt: Ort und Tempo gehören in jedem Schritt zusammen, und das Tempo ändert sich nie stärker als Antritt, Bremse und Wende erlauben.

Der erste Entwurf verfehlte drei eigene Zielwerte. Die ersten 10 m dauerten 2,03 s, der Vollsprint hielt 9,45 s und eine Kehrtwende kostete keine Zeit. Antritt und Sprintreserve sind in den Daten nachgestellt, und der Antritt gegen die Blickrichtung ist jetzt schwächer. Die Laufleistung einer ganzen Partie (ME-29) lässt sich erst mit dem Spielkern messen.

Nachtrag aus Schritt 3.5: Antritt und Beweglichkeit streuten zwischen schwachen und starken Spielern zu weit. Ein Attributpunkt entschied Laufduelle fast allein. Die Spanne je Punkt ist halbiert, der Wert des Referenzspielers mit 12 Punkten bleibt gleich. Tabelle und Ausgabe oben zeigen den neuen Stand. Der Test zum Antritt verlangt deshalb noch 0,035 s Vorsprung auf 10 m statt 0,08 s.

### Schritt 3.5 · Spielkern

Der Spielkern liegt in `Match/MatchEngine*.cs` (neun Teildateien, 3 350 Zeilen) und rechnet ausschliesslich mit ganzen Zahlen nach V15. Er spielt eine ganze Partie mit 20 Rechenschritten je Sekunde. Alle 470 Stellgrössen stehen im Abschnitt «Spielkern» der Datei `Match.txt` und werden beim Laden geprüft. `MatchParameters.cs` nennt sie als Aufzählung, damit kein Name als Text im Code steht.

| Teil | Datei | Regeln |
| --- | --- | --- |
| Ablauf | `MatchEngine.cs`, `MatchEngine.Flow.cs` | Rechenschritt, Halbzeiten, Befehle zwischen den Schritten, Ereignisliste nach DAT-01 |
| Wahrnehmung | `ActorState.cs`, `MatchEngine.cs` | Jeder Spieler hat ein eigenes Bild von Ball und Mitspielern. Es altert ausserhalb des Blickfelds, Umblicken frischt es auf (ME-10 bis ME-12) |
| Entscheid ohne Ball | `MatchEngine.Decide.cs` | Sollplatz aus Formation und Ballort, Verschieben, Abwehrlinie, Herausrücken, Pressing, Decken, Deckungsschatten, Verfolgen, acht Laufarten (ME-13 bis ME-17, ME-21 bis ME-26) |
| Entscheid mit Ball | `MatchEngine.Carrier.cs` | Zehn bewertete Optionen mit Risikogewicht aus Mentalität, Rolle, Spielstand und Minute |
| Ausführung | `MatchEngine.Ball.cs` | Annahme, Ballführung, sieben Passarten, vier Schussarten, Streuung nach Körperstellung, Tempo, Druck, Fuss, Platz und Müdigkeit (ME-32 bis ME-36) |
| Zweikampf | `MatchEngine.Duel.cs` | Tackling im Stand, Grätsche, Rempler, Luftduell, Foul und taktisches Foul (ME-40 bis ME-44) |
| Torhüter | `MatchEngine.Keeper.cs` | Stellung auf der Linie Ball–Tor, Parade, Fangen und Abwehren, Flanken, Herauslaufen, Eins-gegen-eins, Abwurf (ME-60 bis ME-62) |
| Szenen | `MatchEngine.Scene.cs` | Stellt eine Lage aus Spielern, Ball und Ballbesitzer her. Dieselbe Schnittstelle nutzen später die 30 Szenen des Labors (ME-81) |

Standards, Abseits, Vorteil, Karten, Wechsel, Nachspielzeit, Verlängerung und Elfmeterschiessen sind in `MatchEngine.Restart.cs` und `MatchEngine.Flow.cs` gebaut und laufen in jeder Partie mit. Ihre Regeltests gehören zu Schritt 3.6 und fehlen noch.

**Tests.** 106 Testfälle in fünf Klassen prüfen den Spielkern. `MatchCoreTests` (53) weist die Wiederholbarkeit, den Spielstand und die Wirkung jedes Attributs nach: Für 47 Attribute verändert ein anderer Wert den Verlauf einer Partie oder einer gestellten Szene, für die vier Attribute ohne Wirkung in E1 (Führungsqualität, Kommunikation, Grundfitness, Belastbarkeit) bleibt die Partie Schritt für Schritt gleich (V11). `MatchMindTests` (12), `MatchShapeTests` (18), `MatchActionTests` (15) und `MatchKeeperTests` (8) messen je eine Regel in gestellten Szenen mit Referenzspielern. Jeder Test verlangt die Richtung der Wirkung und einen Mindestabstand, nicht nur einen Unterschied.

```text
Schätzfehler nach 1,5 s ohne Sicht: Antizipation 5 6.25 m, 12 4.50 m, 19 2.75 m
Umblicken in zwei Minuten, zehn Feldspieler: Übersicht 5 344, 19 756; Antizipation 5 481, 19 732
Reaktionszeit: Referenz 0.319 s, Konzentration 5 0.364 s, 19 0.280 s, Antizipation 5 0.355 s, 19 0.286 s, müde 0.419 s, überrascht 0.450 s, überrascht mit Antizipation 19 0.345 s, Konzentration 5 in Minute 1 0.350 s, in Minute 44 0.386 s
Risikogewicht: ausgewogen 970, sehr defensiv 1050, sehr offensiv 890, Spielmacher 850, Rückstand in Minute 80 784, Führung in Minute 85 1120
Erster Pass in 120 Szenen: 52 zum freien, 8 zum gedeckten Mitspieler
Eigener Abschluss aus 24 m in 150 Szenen: sehr defensiv 23, sehr offensiv 32, Teamwork 3 32, Teamwork 20 14
Verteidiger ohne Anspielstation, zwei Gegner auf 1,2 m: 12 m vor dem eigenen Tor klären 80 von 80 (0 verlieren den Ball), an der Mittellinie klären 0 (3 verlieren den Ball)
Tiefenlauf des Stürmers in 3 s: an der Abwehrlinie 40 von 40, weit davor 0 von 40
Tiefenläufe ohne Zuspiel in 20 Szenen zu 15 s: 50 Starts, längste Zeit am Stück im Abseits 7.0 s
Ohne-Ball-Bewegung 4 und 20: Fehlstarts in 60 Szenen zu 8 s 26 und 0; Zeit bis zum Start bei möglichem Pass 0.95 s und 0.63 s
Hinterlaufen in 3 s: offensiver Aussenverteidiger 30 von 30, defensiver 0 von 30
Hinterlaufen beim ersten Entscheid auf 86 Breiten: ballnaher Aussenverteidiger 86, ballferner 0
Verschieben: Mitte der Sollplätze bei Ball rechts 11.3 m, links -11.3 m; Breite gegen den Ball 31.2 m, mit Ball 45.3 m; Länge gegen den Ball 24.0 m, mit Ball 39.3 m
Abwehrlinie bei Ball des Gegners an der Mittellinie: tief 26.5 m, normal 22.5 m, hoch 18.5 m hinter der Mittellinie
Herausrücken: Abstand zum Ballführenden von 7.1 m auf 2.0 m in 2 s
Verfolgen: 44 von 44 Tiefenläufen begleitet, Abstand nach acht Metern Lauf im Mittel 1.6 m
Deckungsschatten: Stürmer 1.0 m neben der Passlinie, 17.9 m vom Ball, Gegner 22.7 m vom Ball
Abstand des Laufziels zum Gegenspieler: Decken 4 3.44 m, 20 2.72 m; Stellungsspiel 4 3.71 m, 20 2.87 m
Streuung in Promille: ruhig 1000, quer 1450, rückwärts 1900, im Lauf mit 6 m/s 1240, direkt 1225, Volley 1675, schwacher Fuss 1360, nass 1060, schlechter Platz 1150, müde 1249, fremde Position 1219
Streuung unter Druck: frei 1000, Gegner 4 m 1000, 2 m 1081, 0,8 m 1180; bei 0,8 m mit Nervenstärke 4 1260, 20 1100
Richtungsfehler eines Passes über 25 m: Passen 5 4.64°, 19 1.25°; Flanke mit Flanken 5 6.06°, 19 1.66°
Pass über 25 m: flach 15.0 m/s, Steilpass 12.6 m/s, hoher Ball Scheitel 4.4 m, Flanke Scheitel 3.4 m
Rechenschritte bis zum Abspiel und Drehung: Ziel vorn 0 / 0°, seitlich 0 / 16°, im Rücken 10 / 174°
Ballannahme, Abprall in mm/s und saubere Annahmen von 150: Ballannahme 5 1977 / 52, 19 588 / 150; scharfes Zuspiel 1653, weiches 1177; bedrängt 1640, frei 1283; offene Annahmen: Ballannahme 5 49, 19 143, bedrängt 0
Lauf mit Ball über 4 s: Dribbling 5 11.1 m, 5.4 Berührungen, Ball bis 2.07 m weg; Dribbling 19 14.8 m, 7.2 Berührungen, Ball bis 1.69 m weg
Schüsse aufs leere Tor von 200: aus 14 m mit Abschluss 5 83, 19 122; aus 26 m mit Weitschuss 5 61, 19 104; aus 14 m frei 102, bedrängt 93
Rempler gegen den Ballführenden, gewonnen von allen: gleich stark 11/300, Gegner kräftiger 211/300, Ballführender kräftiger 0/300, Balance 20 0/300, Balance 3 103/300
Hoher Ball zwischen zwei Spieler, Heimspieler zuerst am Ball: gleichwertig 92/190, Sprungkraft 19 164/193, Sprungkraft 5 23/196, näher am Ball 155/190, mutiger 113/190, besseres Timing 162/190, kräftiger 173/190
Erster Zweikampf in 400 Szenen. Referenz: sauber 65, abgefälscht 36, Foul 33, verfehlt 52, Grätschen 0. Zweikampf 4: sauber 60, abgefälscht 28, Foul 45, verfehlt 53, Grätschen 0. Zweikampf 20: sauber 80, abgefälscht 34, Foul 23, verfehlt 49, Grätschen 0. Dribbelstarker Gegner: sauber 43, abgefälscht 28, Foul 41, verfehlt 39, Grätschen 0. Hart: sauber 86, abgefälscht 37, Foul 67, verfehlt 49, Grätschen 107. Zurückhaltend: sauber 57, abgefälscht 32, Foul 32, verfehlt 45, Grätschen 0
Acht Partien: Pässe flach 3331, hoch 1628, steil 25, Flanke 203, zurück 3277, direkt 3692, Abwurf 42, Einwürfe 265; Schüsse Vollspann 138, Innenseite 63, Kopfball 48, Volley 23
Zweikämpfe in acht Partien: sauber 705, abgefälscht 341, Foul 122, verfehlt 612, Grätschen 314, taktische Fouls 10
Torhüter, Abstand zur Linie Ball–Tormitte und zur Tormitte: Ball zentral 22 m 0.04 / 3.5 m, halbrechts 0.03 / 4.9 m, halblinks 0.03 / 4.9 m, Ball in der gegnerischen Hälfte 0.02 / 11.4 m
Seitliche Fehlstellung des Torhüters: Stellungsspiel 4 0.46 m, 20 0.02 m
300 Schüsse aus 16 m. Referenz: 148 aufs Tor, 26 Tore, 16 gefangen, 106 abgewehrt. Reflexe 4: 149 aufs Tor, 33 Tore, 31 gefangen, 85 abgewehrt. Reflexe 20: 144 aufs Tor, 12 Tore, 19 gefangen, 113 abgewehrt. Beweglichkeit 4: 149 aufs Tor, 32 Tore, 17 gefangen, 100 abgewehrt. Beweglichkeit 20: 147 aufs Tor, 22 Tore, 18 gefangen, 107 abgewehrt. Fangsicherheit 4: 148 aufs Tor, 27 Tore, 1 gefangen, 120 abgewehrt. Fangsicherheit 20: 148 aufs Tor, 26 Tore, 64 gefangen, 58 abgewehrt. Abgewehrte Bälle zunächst im Spiel: 106 von 106
Hoher Ball an den Elfmeterpunkt, 100 Szenen. Erreichbar: Strafraumbeherrschung 4 kommt 66, 12 85, 20 100; zuerst am Ball 65, 85, 100. Nicht erreichbar: Strafraumbeherrschung 4 kommt 8, 20 0
200 Flanken vor das Tor. Referenz: am Ball 92, gefangen 53, gefaustet 16, fallen gelassen 23. Flanken abfangen 4: am Ball 92, gefangen 14, gefaustet 57, fallen gelassen 21. 20: am Ball 92, gefangen 89, gefaustet 0, fallen gelassen 3. Faustabwehr 4: 11.0 m/s, 20: 19.0 m/s
Steilpass in den Strafraum, 150 Szenen: Herauslaufen 4 Torhüter zuerst 124, Stürmer zuerst 26; Herauslaufen 20 Torhüter 150, Stürmer 0
Eins-gegen-eins in 200 Szenen: Eins-gegen-eins 4 63 Tore, 31 Bälle vom Fuss genommen, beim Schuss 6.5 m vor dem Tor; 20 44 Tore, 66 vom Fuss genommen, 7.8 m vor dem Tor
```

**Fehler, die die Regeltests aufdeckten.** Jeder Punkt hatte zuerst einen fehlschlagenden Test und ist danach korrigiert.

- Das Hinterlaufen startete nur auf 39 von 86 Breiten. Das Produkt zweier Feldkoordinaten sprengte 32 Bit. Die Seite wird jetzt über die Vorzeichen verglichen.
- Ein Verteidiger trabte einem sprintenden Tiefenläufer nur nach (8 von 36 Läufen begleitet). Er läuft jetzt auf den vorausberechneten Ort und sprintet ab 4,2 m/s Lauftempo des Gegners (44 von 44).
- Im Deckungsschatten stand der Stürmer 2,5 m neben der Passlinie. Die Linie zählt jetzt stärker als die Enge der Deckung (1,0 m).
- Ein Stürmer blieb nach einem Tiefenlauf im Abseits stehen (68 % der Zeit). Ein Lauf endet jetzt nach 2,5 s, danach folgen 2 s Pause hinter der Linie.
- Ein fallen gelassener Schuss zählte als gehalten, und das folgende Tor ging ohne Torschützen in die Liste. Der Ball gilt jetzt als abgewehrt, das Tor gehört dem Schützen.
- Der Referenztorhüter liess 45 von 92 Flanken fallen. Für das Fangen einer Flanke gilt eine eigene Stellgrösse (53 gefangen, 16 gefaustet, 23 fallen gelassen).
- Der bessere Torhüter im Eins-gegen-eins kassierte mehr Tore (65 gegen 55), weil er zu früh stehen blieb. Er hält den Abstand jetzt später (44 gegen 63).
- Eine Rolle, die vor dem Aufstellen der Szene gesetzt wurde, ging verloren. Gestellte Spieler drehten sich zu einem alten Blickpunkt. Beides betraf nur die Szenenschnittstelle.

**Ligaprobe.** 120 Partien der englischen ersten Liga mit KI-Trainern unter Linux. Die Probe ist ein Werkzeug der Entwicklung und ersetzt weder die Massensimulation des Labors (Schritt 3.9) noch die Abnahme (Paket 4).

```text
Tore 3.08 (2.6-3.0) | H/U/A 43/20/38 (42-46/23-27/28-33) | Schüsse je Team 13.1 (11-14) | aufs Tor 33% (32-38)
Passquote 79.0% (78-86) | Fouls je Team 10.4 (10-13) | Gelb 3.45 (3.5-4.5) | Rot 0.11 (0.15-0.25)
Ecken je Team 3.1 (4.5-5.5) | Elfmeter 0.18 (0.25-0.35) | Abseits je Team 2.2 (1.5-2.5) | xG 3.09 | Pässe 1599 | Tacklings 236 | Spielzeit 70.9
Heim-Auswärts 0.32 Tore, Schüsse 14.3:11.9, im Strafraum 9.3:7.6, xG 1.70:1.39, Tore 1.70:1.38, Pässe 803:796, Passquote 79.1:79.0%, Besitz 50%
Stärkeabstand 20+: 30 Spiele, Tordifferenz 1.70, Favorit siegt 70%, Remis 20%, Kantersiege 20%
```

Fünf von elf Korridoren aus Kapitel 27 sind in der Probe getroffen (Schüsse, Schüsse aufs Tor, Passquote, Fouls, Abseits). Tore, Unentschieden, Auswärtssiege, Gelb, Rot, Ecken und Elfmeter liegen ausserhalb. Das Einstellen auf die Korridore ist Aufgabe der Abnahme in Paket 4 und geschieht dort mit mindestens 10 000 Partien.

**Bekannte Mängel des Spielkerns.** Die Liste ist der Stand nach Schritt 3.5 und geht in die Abnahme ein.

- Die Laufleistung liegt bei 136 km je Mannschaft statt 105 bis 116 km. Der Sprintanteil ist mit 0,4 % zu tief, die Sprintreserve leert sich in einer Partie nie. Die Sprint-Erholung wirkt deshalb nur in gestellten Lagen.
- Formationen und Mentalitäten sind unausgewogen. Mannschaften im 4-3-3 erzielen in der Probe deutlich mehr Tore, als ihre Stärke erwarten lässt, das defensive 5-4-1 fast keine. Das verletzt das Kriterium «keine Übertaktik».
- Die Attribute wirken zusammen stärker als einzeln. Ein Stärkeabstand von 10 Punkten ergibt 0,62 Tore Differenz, 16 % der Partien enden mit vier oder mehr Toren Abstand.
- Die Tore verteilen sich gleichmässig über die Partie. Der verlangte Anteil von 53 bis 57 % in der zweiten Halbzeit ist nicht belegt.
- Pressende Spieler weichen oft zurück. Nur etwa 45 % der gestellten Lagen zeigen innert 8 s einen Zweikampf.
- Die Laufziele der Verteidiger zittern, weil das Stellungsspiel bei jedem Entscheid neu streut.
- Steilpässe sind mit etwa drei je Partie selten. Faustabwehren kommen in Partien kaum vor.
- Der Torhüter wehrt 87 % der gehaltenen Schüsse ab und fängt nur 13 %. Im Gedränge lässt er noch jede vierte Flanke fallen.
- Das Attribut Zweikampf wirkt schwach. Der Anteil sauberer Tacklings steigt von 32 % bei 4 auf 43 % bei 20.
- Behoben in Schritt 3.7: Während einer freien Ballführung entstanden mehrere Annahme-Ereignisse hintereinander. Die Zählung der Annahmen war dadurch zu hoch.
- Beweglichkeit wirkt auf den Wendekreis im Lauf, nicht auf die Drehung im Stand.

### Schritt 3.6 · Regeln, Standards, Heimvorteil und KI-Trainer

Die Regeln aus Kapitel 11 sind in gestellten Szenen und in ganzen Partien geprüft. Der Code dafür lag seit Schritt 3.5 in `MatchEngine.Restart.cs` und `MatchEngine.Flow.cs` und lief in jeder Partie mit. Die Regeltests fanden darin elf Fehler, die jetzt korrigiert sind. Der Spielkern umfasst danach 3 462 Zeilen und 479 Stellgrössen.

| Teil | PRD | Geprüfte Regeln | Testklasse |
| --- | --- | --- | --- |
| Spielfortsetzungen | ME-50 | Anstoss, Abstoss, Ecke, Einwurf, direkter und indirekter Freistoss, Strafstoss und Schiedsrichterball werden mit Aufstellung, Abstand und Ausführung gespielt. Kein Ergebnis wird gewürfelt | `MatchRestartTests` (14) |
| Regelkern | ME-52, V7 | Abseits nur beim Eingreifen und zum Zeitpunkt des Abspiels, kein Abseits beim Einwurf. Sofortiger Pfiff, Vorteil und zurückgepfiffener Vorteil. Strafstoss im Strafraum. Gelb und Rot nach Härte, Notbremse, zweite Gelbe, Unterzahl und Feldspieler im Tor. Rückpassregel. Zeitspiel und Nachspielzeit aus den echten Unterbrüchen. Fünf Wechsel in drei Fenstern, Halbzeit ohne Fenster, ein Wechsel und ein Fenster mehr in der Verlängerung. Verlängerung und Elfmeterschiessen | `MatchRuleTests` (27) |
| Heimvorteil | ME-63 | Zuschauer verkürzen die Reaktionszeit der Heimelf und verschieben die Schwelle des Schiedsrichters. Die Reise kostet die Gäste Ausdauer bis zu einer Obergrenze. Der fremde Platz verschlechtert Annahme und Schuss der Gäste. Ohne Zuschauer und Reise bleibt nur der Platz. Einen festen Bonus gibt es nicht | `MatchHomeTests` (5), `MatchRuleTests` |
| KI-Trainer | ME-71, V10, ME-73 | Ab Minute 60 ersetzt er müde Spieler positionsgetreu. Im Rückstand hebt er die Mentalität ab Minute 70 um eine und ab Minute 80 um zwei Stufen. In Führung senkt er sie ab Minute 80 um eine Stufe und spielt auf Zeit. Er handelt nur am Unterbruch und mit denselben Befehlen wie ein Mensch | `MatchCoachTests` (6) |
| Teamanweisungen | V4 | Tempo, Passlänge, Spielaufbau, Pressingintensität und Zeitspiel verändern messbar das Spiel der eigenen Elf. Mentalität, Breite, Abwehrlinie, Pressinghöhe und Zweikampfhärte sind seit Schritt 3.5 geprüft | `MatchInstructionTests` (5) |

Die Zahlen des KI-Trainers stehen als Daten in `Tactics.txt`. Für den Nachweis nach ME-73 spielt ein Test die Entscheide des KI-Trainers als Befehle eines Menschen nach. In vier Partien sind Ergebnis und alle Ereignisse ausser den Taktikmeldungen gleich.

**Tests.** 57 neue Testfälle in fünf Klassen, zusammen mit den bisherigen 415 von 415 bestanden. Die Ausgaben sind die echten Messzeilen des Laufs vom 18. Dezember 2026 unter Linux.

```text
Abstoss in 12 Szenen, mittlere Länge und Abstösse unter 30 m: Passlänge kurz 33.5 m / 4, gemischt 42.9 m / 0, lang 53.9 m / 0
16 Ecken: 16 als Flanke, Ziel im Strafraum 16
Einwurf in 40 Szenen: weite Einwürfe 4 im Mittel 6.6 m, höchstens 14.0 m; 20 im Mittel 8.0 m, höchstens 25.3 m
Direkter Freistoss aus 22 m in 150 Szenen. Freistösse 5: 4 Tore, 43 aufs Tor, 45 geblockt, 62 daneben. Freistösse 19: 20 Tore, 84 aufs Tor, 35 geblockt, 31 daneben
300 Strafstösse. Referenz: 229 Tore (76 %), 57 gehalten, 14 verschossen, nach Abwehr im Spiel 31. Elfmeter 5: 182 Tore (61 %), 104 gehalten, 14 verschossen. Elfmeter 19: 288 Tore (96 %), 6 gehalten, 6 verschossen. Elfmeter halten 4: 235 Tore (78 %), 51 gehalten, 14 verschossen. Elfmeter halten 20: 218 Tore (73 %), 68 gehalten, 14 verschossen
Acht Partien: Anstösse 44, Abstösse 85, Einwürfe 267, Ecken 38, direkte Freistösse 147, indirekte Freistösse 27, Strafstösse 3, Schiedsrichterbälle 0
Abseits und Annahmen in 24 Szenen: hinter dem vorletzten Gegner 24/0, auf gleicher Höhe 0/24, eigene Hälfte 0/24, hinter dem Ball 0/23
Pass in den Raum hinter die Abwehr: 9 von 24 Annahmen hinter dem vorletzten Gegner, kein Abseitspfiff. Aus dem Abseits entgegengekommen: 24 von 24 abgepfiffen, davon 24 vor dem vorletzten Gegner
Torhüter in 20 Szenen, mit der Hand / mit dem Fuss: Rückpass 0/20, Pass des Gegners 18/14, Einwurf des Mitspielers 0/20, Kopfball des Mitspielers 20/12
Rückpässe zum Torhüter in je 120 Szenen: 31 über 18 m, 0 über 33 m, davon hoch 0
Klärung eines hohen Balls 14 m vor dem eigenen Tor in 200 Szenen: zentral 0 Eigentore und 0 Ecken, seitlich 0 Eigentore und 199 Ecken
Einwurf nach 10 s Unterbruch: ohne Zeitspiel 10.1 s, mit Zeitspiel 14.1 s (davon 4.0 s Nachspielzeit), Einwurf des Gegners 10.1 s
Nachspielzeit in Minuten, drei Partien je erste und zweite Halbzeit: 2, 4, 0, 3, 3, 4
24 Pokalpartien: 3 mit Verlängerung, 1 mit Elfmeterschiessen
300 Elfmeterschiessen: im Mittel 10.8 Schüsse, längstes 34, 85 mit Verlängerung nach je fünf Schüssen, 74 % verwandelt, 22 % gehalten, Heimelf gewinnt 155
KI-Trainer in 12 Partien: Mentalität +1 9-mal, +2 8-mal, -1 mit Zeitspiel 8-mal, zurück auf den Ausgangswert 1-mal
KI-Trainer in 12 Partien: 114 Wechsel, der früheste in Minute 60, 0 in einer Verlängerung
Reaktionszeit in ms. Heimelf: leeres Stadion 385, halb voll 375, voll 360. Gäste: leer 385, voll 385
Fehlende Ausdauer der Gäste in Promille: 0 km 0, 200 km 7, 800 km 30, 2400 km 30
Mittlere Abweichung des Balls nach der Annahme in m/s. Trocken: Heimelf 1.21, Gäste 1.27. Nass: Heimelf 1.37, Gäste 1.47
Tempo niedrig / normal / hoch in 6 Partien: Zeit am Ball von der Annahme bis zum Abspiel 1.63 / 1.35 / 1.17 s, Pässe je Minute Ballbesitz 20.1 / 21.5 / 21.8, Torhüter hält den Ball 4.0 / 4.0 / 1.5 s, Passquote 80.6 / 81.1 / 78.6 %
Passlänge kurz / gemischt / lang in 6 Partien: mittlere Länge 12.4 / 13.5 / 16.5 m, Pässe über 30 m 4.5 / 8.8 / 12.2 %, Passquote 80.9 / 81.1 / 77.2 %, Abschläge des Torhüters 0 / 0 / 100 %
Spielaufbau durch die Mitte / gemischt / über die Flügel in 6 Partien: Pässe in die Aussenbahnen 6.5 / 16.2 / 29.3 %, in die Mitte 71.8 / 49.4 / 28.8 %
Pressingintensität niedrig / normal / hoch in 6 Partien: Zweikämpfe 103 / 104 / 137, Sprints 73 / 79 / 112, Schüsse des Gegners 14.2 / 7.0 / 4.8
Zeitspiel aus / an in 6 Partien: Pässe je Minute Ballbesitz 21.5 / 17.4, Pässe nach vorn 49.0 / 43.8 %, Torhüter hält den Ball 4.0 / 5.5 s, Dauer der Partie 92.8 / 94.3 min

Total tests: 415
     Passed: 415
 Total time: 1.0979 Minutes
```

**Fehler, die die Regeltests aufdeckten.** Jeder Punkt hatte zuerst einen fehlschlagenden Test und ist danach korrigiert.

- Ein Tor direkt aus einem indirekten Freistoss oder einem Einwurf zählte. Ohne zweite Berührung gibt es jetzt Abstoss.
- Ein Strafstoss, den der Torhüter ins eigene Tor lenkte, fehlte in der Zählung der verwandelten Strafstösse.
- Nur 26 % der Strafstösse führten zum Tor. Schütze und Torhüter haben jetzt eigene Stellgrössen für Streuung, Ahnen der Ecke und Reaktion (76 % mit Referenzspielern).
- Direkte Freistösse blieben fast alle in der Mauer (0 bis 2 Tore in 150 Szenen). Der Schütze löst jetzt eine Flugbahn über die Mauer mit Vorwärtsdrall (4 bis 20 Tore je nach Attribut).
- Der Torhüter nahm den Rückpass und den Einwurf eines Mitspielers in die Hand (18 und 20 von 20 Szenen). Die Sperre gilt jetzt je Mannschaft, auch für Einwürfe und auch für die Parade. Nach der Annahme durch einen Feldspieler ist der Ball wieder frei.
- Wechsel, die in der Pause für die zweite Halbzeit bestellt wurden, verbrauchten ein Fenster. Bis zum Anstoss gelten sie jetzt als Pausenwechsel.
- Im Elfmeterschiessen zählte ein abgewehrter Ball als Tor, wenn er im selben Rechenschritt die Linie überquerte (87 % verwandelt, jetzt 74 %).
- Der KI-Trainer beurteilte die Pause mit der Minute der nächsten Halbzeit und stellte zur Halbzeit auf Schlussphase um. Er rechnet jetzt mit der Minute des Pfiffs.
- Das Zeitspiel des KI-Trainers griff erst beim nächsten Unterbruch, das eines Menschen sofort. Der KI-Trainer entscheidet jetzt vor der Berechnung des Unterbruchs.
- «Passlänge lang» änderte das Spiel aus dem Lauf kaum (13,8 gegen 13,5 m). Kurze Pässe werden bei dieser Anweisung jetzt abgewertet (16,5 m).
- Elf Eigentore in 60 Partien. Fünf entstanden aus Kopfballklärungen, die aus zentraler Lage absichtlich hinter die eigene Torlinie gingen, zwei aus hohen Rückpässen zum Torhüter. Geklärt wird hinter die Torlinie nur noch neben dem Torraum, hohe Bälle zum eigenen Torhüter gibt es nicht mehr (3 Eigentore in 60 Partien, alle abgefälschte Schüsse).

**Ligaprobe.** Dieselben 120 Partien wie in Schritt 3.5.

```text
Tore 2.99 (2.6-3.0) | H/U/A 43/20/38 (42-46/23-27/28-33) | Schüsse je Team 12.5 (11-14) | aufs Tor 38% (32-38)
Passquote 78.9% (78-86) | Fouls je Team 10.2 (10-13) | Gelb 3.34 (3.5-4.5) | Rot 0.12 (0.15-0.25)
Ecken je Team 2.2 (4.5-5.5) | Elfmeter 0.16 (0.25-0.35) | Abseits je Team 2.4 (1.5-2.5) | xG 2.75 | Pässe 1629 | Tacklings 237 | Spielzeit 72.1
Heim-Auswärts 0.19 Tore, Schüsse 13.6:11.5, im Strafraum 8.3:7.0, xG 1.50:1.26, Tore 1.59:1.40, Pässe 819:810, Passquote 78.8:79.1%, Besitz 50%
Stärkeabstand 20+: 30 Spiele, Tordifferenz 1.37, Favorit siegt 53%, Remis 17%, Kantersiege 20%
```

Sechs von elf Korridoren aus Kapitel 27 sind in der Probe getroffen (Tore, Schüsse, Schüsse aufs Tor, Passquote, Fouls, Abseits). Unentschieden, Auswärtssiege, Gelb, Rot, Ecken und Elfmeter liegen ausserhalb. Eine Zählung über 60 Partien ergab 29 % Tore nach Standards, 17 % Kopfballtore und 42 % Tore in der zweiten Halbzeit.

**Bekannte Mängel der Regeln.** Die Liste ergänzt die Mängel aus Schritt 3.5 und geht in die Abnahme ein.

- Ecken sind mit 2,2 je Mannschaft zu selten. Seit Klärungen aus zentraler Lage nicht mehr hinter die Torlinie gehen, sank der Wert von 3,1. Geblockte Flanken und Schüsse führen zu selten zur Ecke.
- Elfmeter (0,16), Gelbe (3,34) und Rote Karten (0,12) liegen unter dem Korridor, Unentschieden mit 20 % ebenfalls.
- Das Attribut Elfmeter spreizt stark: 61 % verwandelt bei 5, 96 % bei 19.
- Der Abstoss geht auch bei «Passlänge kurz» meist weit. Nur 4 von 12 bleiben unter 30 m. Ein flacher Rückpass über 33 m wird nie gewählt.
- Direkte Freistösse aufs Tor sind mit 1,8 je Partie häufig.
- «Tempo hoch» verkürzt die Zeit am Ball, verändert die Zahl der Pässe je Minute Ballbesitz aber kaum (21,8 gegen 21,5).
- Die KI-Trainer schöpfen die fünf Wechsel fast immer aus (114 Wechsel in 12 Partien). In der Stichprobe gab es keinen Wechsel in einer Verlängerung. Der zusätzliche Wechsel ist nur mit Befehlen geprüft.
- In Ligapartien kamen weder Faustabwehren noch Schiedsrichterbälle vor. Beide sind nur in gestellten Szenen belegt.
- Die Platzvertrautheit wirkt in jeder Partie für die Heimelf. Einen neutralen Platz kennt die Engine nicht, das hängt an F8.

### Schritt 3.7 · Ereignisdaten, Kennzahlen und Matchaufzeichnung

Eine voll simulierte Partie liefert jetzt vollständige Ereignisdaten, daraus berechnete Kennzahlen, ein Partieergebnis in der Form von V14 und eine Matchaufzeichnung aus Startwert und Eingaben. Neu sind `MatchStatistics.cs` (165 Zeilen), `MatchResult.cs` (284) und `MatchRecord.cs` (255). Der Spielkern erhielt die Ballkontrolle je Mannschaft, das Ereignis «Lauf mit Ball» und 25 neue Stellgrössen, zusammen sind es 504.

| Teil | PRD | Inhalt | Testklasse |
| --- | --- | --- | --- |
| Ereignisdaten | DAT-01, V12 | Jeder Pass, Schuss, Zweikampf, Ballgewinn und Lauf steht mit Ort, Zeit, Spieler und Ergebnis im Ereignisprotokoll. Ein Ballgewinn entsteht genau dann, wenn die Kontrolle über den Ball die Mannschaft wechselt. Eine Annahme zählt einmal je Ballbesitz eines Spielers. Ein Lauf ohne Ball trägt das Ergebnis «angespielt» oder «nicht angespielt». Ein Lauf mit Ball ab 3 m trägt Start, Ende, Dauer und Ausgang | `MatchEventTests` (8) |
| Kennzahlen | DAT-02, V8, V17, V18 | `MatchStatistics` zählt 49 Werte je Mannschaft aus den Ereignissen: Tore nach Halbzeit und Art, Schüsse, erwartete Tore und Schussqualität, Pässe nach Länge (bis 15 m, bis 30 m, darüber), Ballgewinne nach Spielfelddrittel in Spielrichtung, Pressingintensität als Pässe des Gegners je Defensivaktion, Fouls, Karten, Abseits, Ecken und Strafstösse. Ballbesitz und Laufleistung kommen aus dem Spielkern | `MatchStatisticsTests` (8) |
| Partieergebnis | V14 | `MatchResult` hält Aufstellung, Wechsel, Tore mit Minute, Schütze, Vorlage und Art, Karten mit Minute, die Mannschaftswerte und je Spieler Einsatz, Startelf, Minuten, Tore, Vorlagen, Schüsse, Karten und Note. Torhüter tragen zusätzlich Gegentore und Spiele ohne Gegentor. Die Schnellsimulation liefert in Schritt 3.8 dieselbe Form | `MatchResultTests` (9) |
| Matchaufzeichnung | ME-04, QS-02 | `MatchRecord` speichert Startwert, Platz, Zuschauer, Anreise, beide Kader mit Profilen, Taktik und alle Eingriffe. Das Nachspielen ergibt dieselbe Partie mit derselben Prüfsumme (SHA-256 über alle Ereignisse und den Stand von Ball und Spielern). Jede Szene lässt sich bis zu ihrem Rechenschritt wiederholen. Die Aufzeichnung ist an den Fingerabdruck der Regeldaten gebunden | `MatchRecordTests` (10) |

Die Spielminute zählt ab 1 und nennt die Nachspielzeit getrennt («45+2»). Gespielte Minuten zählen ohne Nachspielzeit, ein eingesetzter Spieler hat mindestens eine Minute. Die Gewichte der Spielernote stehen als Daten in `Match.txt` und sind Laborwerte, bis F10 den Umfang des Spielberichts festlegt. Dasselbe gilt für die Regel, dass ein Spiel ohne Gegentor mindestens 60 Minuten Einsatz verlangt.

**Tests.** 35 neue Testfälle in vier Klassen, zusammen mit den bisherigen 450 von 450 bestanden in 2,02 Minuten. Die Ausgaben sind die echten Messzeilen des Laufs vom 18. Dezember 2026 unter Linux.

```text
Ereignisse in acht Partien: 58890, im Mittel 7361 je Partie
Pässe und Einwürfe in acht Partien: 13156, angekommen 10279
Schüsse in acht Partien: 209, Tore 30, davon Eigentore 1
Zweikämpfe in acht Partien: Tacklings 1912, Luftduelle 182, Rempler 2420
Ballgewinne in acht Partien: 3856, eigenes Drittel 947, Mitte 2527, Angriffsdrittel 382; Wechsel der Kontrolle ohne Ballgewinn 0, Ballgewinn ohne Wechsel 0; saubere Tacklings im Stand 668, davon mit Ballgewinn 668
Annahmen in acht Partien: 10529, davon wiederholt ohne Ballkontakt eines anderen 0
Läufe ohne Ball in acht Partien, alle / angespielt: Depth 3587 / 442, ComeShort 9561 / 1690, Overlap 517 / 128, Box 1665 / 160
Läufe mit Ball ab 3 m in acht Partien: 5467, im Mittel 8.3 m; mit Abspiel oder Schuss 3312, Ball verloren 2085, gefoult 67
Acht Partien, ausgeführt von zugesprochen: Ecken 38 von 38, Strafstösse 3 von 3
Pässe nach Länge in acht Partien: kurz 63.7 %, mittel 26.9 %, lang 9.4 %
Schussqualität in acht Partien: 26.1 erwartete Tore aus 209 Schüssen, 0.125 je Schuss
Pässe des Gegners je Defensivaktion in 12 Partien: Pressingintensität niedrig 3.46, hoch 3.02
Acht Partien: 30 Tore, davon 16 mit Vorlage, 23 Karten, 57 Wechsel
Karten in der Nachspielzeit in acht Partien: 2
Noten in acht Partien ab 45 Minuten Einsatz: 176 Spieler, Mittel 6.54, Streuung 0.57, tiefste 5.5, höchste 8.8; Torschützen 7.52, übrige 6.42; Sieger 6.89, Verlierer 6.16; Tor 6.81, Abwehr 6.37, Mittelfeld 6.44, Angriff 6.88
Spiele ohne Gegentor in acht Partien: 5 von 16 Torhütern
Torhüterwechsel zur Pause, Startwert 69: Gegentore 2 und 1
24 Pokalpartien: 3 mit Verlängerung, 1 mit Elfmeterschiessen
Grösse der Matchaufzeichnung in acht Partien: 4337 bis 4337 Bytes
Prüfsumme der ersten von acht Partien: 8E8107F38BDBFD155E61A3F3DB66CBCCF0209583F54E97F652E1D8408A3F9AA2
Matchaufzeichnung mit Eingriffen: 3995 Bytes; je ein verfälschtes Byte: 3692 abgelehnt, 303 lesbar

Total tests: 450
     Passed: 450
 Total time: 2.0171 Minutes
```

**Mit fehlschlagenden Tests gefundene und behobene Fehler.**

- Annahmen wurden mehrfach gezählt. 892 von 11 442 Annahmen in acht Partien stammten vom selben Spieler, ohne dass ein anderer den Ball berührt hatte. Legt sich ein Spieler den Ball vor und holt ihn selbst wieder, ist das keine neue Annahme mehr. Der Mangel war in Schritt 3.5 vermerkt.
- 2 123 Wechsel der Ballkontrolle hatten kein Ereignis «Ballgewinn». Der Spielkern führt jetzt die Mannschaft, die den Ball zuletzt kontrollierte. Jeder Wechsel erzeugt genau einen Ballgewinn.
- Läufe ohne Ball hatten kein Ergebnis. Sie tragen jetzt «angespielt», wenn der Läufer den Ball innert zehn Sekunden erhält, sonst «nicht angespielt».
- Läufe mit Ball standen nicht im Protokoll. Das neue Ereignis nennt Start, Ende, Dauer und Ausgang.
- Ein Tor hatte keinen Schuss: Eine Flanke von der Mittellinie flog unberührt ins Tor. Ein Pass, der ins Tor geht, zählt jetzt als Schuss aufs Tor mit seinem Wert der erwarteten Tore.
- Eine Aufzeichnung mitten im Spiel verlor einen geplanten Eingriff, der genau im aufgezeichneten Rechenschritt fällig war.
- Eine Aufzeichnung unmittelbar nach einem Eingriff von der Seitenlinie liess sich nicht bestätigen, weil das Nachspielen den Eingriff erst einen Schritt später ausführte. Nach jedem Rechenschritt sind jetzt alle Eingriffe bis zu diesem Schritt ausgeführt. Der Verlauf bestehender Partien bleibt gleich.

**Ligaprobe.** Dieselben 120 Partien wie in den Schritten 3.5 und 3.6.

```text
Tore 2.99 (2.6-3.0) | H/U/A 43/20/38 (42-46/23-27/28-33) | Schüsse je Team 12.6 (11-14) | aufs Tor 39% (32-38)
Passquote 78.9% (78-86) | Fouls je Team 10.2 (10-13) | Gelb 3.34 (3.5-4.5) | Rot 0.12 (0.15-0.25)
Ecken je Team 2.2 (4.5-5.5) | Elfmeter 0.16 (0.25-0.35) | Abseits je Team 2.4 (1.5-2.5) | xG 2.78 | Pässe 1629 | Tacklings 237 | Spielzeit 72.1
Heim-Auswärts 0.19 Tore, Schüsse 13.7:11.5, im Strafraum 8.3:7.1, xG 1.50:1.27, Tore 1.59:1.40, Pässe 819:810, Passquote 78.8:79.1%, Besitz 50%
Stärkeabstand 20+: 30 Spiele, Tordifferenz 1.37, Favorit siegt 53%, Remis 17%, Kantersiege 20%
```

Fünf von elf Korridoren aus Kapitel 27 sind in der Probe getroffen (Tore, Schüsse, Passquote, Fouls, Abseits). Der Anteil der Schüsse aufs Tor liegt neu mit 39 % knapp über dem Korridor, weil Tore aus einem Pass jetzt als Schuss aufs Tor zählen. Die übrigen Werte sind gegenüber Schritt 3.6 unverändert.

**Bekannte Mängel der Daten und des Spielkerns.** Die Liste ergänzt die Mängel aus den Schritten 3.5 und 3.6 und geht in die Abnahme ein.

- Der Ball wechselt in den acht Partien 482-mal je Partie die Mannschaft. Die Ligaprobe zeigt dazu 1 629 Pässe und 237 Tacklings je Partie. Das Spiel läuft überwiegend zwischen Mittelfeld und Angriff: Auf einen Platz im Angriff entfallen im Mittel 95 angekommene Pässe und 48 Ballgewinne je Partie, auf einen Platz in der Abwehr 23 Pässe und 6,5 Ballgewinne, auf den Torhüter 6 Pässe. Der Spielaufbau über die Abwehr fehlt weitgehend.
- Die Pressingintensität liegt mit 3,0 bis 3,5 Pässen des Gegners je Defensivaktion sehr tief. Das folgt aus der hohen Zahl der Tacklings. Der Wert gilt wörtlich nach V8 für das ganze Feld, ohne Einschränkung auf eine Zone.
- Als Lauf ohne Ball stehen nur Tiefenlauf, Entgegenkommen, Hinterlaufen und Lauf in den Strafraum im Protokoll. Freilaufen, Einrücken, Anlaufen und Verfolgen erzeugen kein Ereignis.
- Eine Flanke von der Mittellinie in den Torraum kann unberührt ins Tor fliegen. Der Torhüter fängt sie nicht ab.
- Die Gewichte der Spielernote sind an acht Partien und an der heutigen, ungleichen Ballverteilung eingestellt. Nach der Abnahme des Spielkerns müssen sie neu eingestellt werden. F10 ist offen.
- Eine Aufzeichnung lässt sich nur mit denselben Regeldaten abspielen. Der Fingerabdruck umfasst `Match.txt` und `Tactics.txt`. Eine Migration älterer Aufzeichnungen gibt es nicht. `Positions.txt` gehört nicht dazu, weil der Spielkern die Datei nicht liest.
- Die Aufzeichnung trägt keine eigene Prüfsumme über ihre Bytes. Ein verfälschtes Attribut in einem Spielerprofil ergibt eine lesbare Aufzeichnung, die das Nachspielen dann nicht bestätigt.
- Der Vergleich ganzer Partien zwischen Linux und dem Mac nach QS-02 und V33 steht aus. Die Prüfsummen dafür sind vorhanden. Seit Schritt 3.9 liegen die Referenz über 200 Partien und der Befehl `bash scripts/lab.sh pruefsummen` vor, der Lauf auf dem Mac fehlt.
- Ballbesitz und Laufleistung lassen sich nicht allein aus den Ereignissen berechnen. Sie stehen nur bei einer gerechneten Partie zur Verfügung.

### Schritt 3.8 · Rechenkern der Schnellsimulation

Fremde Partien lassen sich jetzt ohne Ballphysik rechnen. Neu sind `QuickMatch.cs` (543 Zeilen) und `MatchRules.Quick.cs` (83). Der Rechenkern liefert dasselbe `MatchResult` wie die Vollsimulation mit allen Daten nach V14. Seine 62 Stellgrössen stehen in `Match.txt`: 32 Einzelwerte und 30 Tabellen. Zusammen mit dem Spielkern sind es 536 Namen. Die Einbindung in den Saisonbetrieb gehört zu Paket 5 und ist durch ME-07 gesperrt.

| Teil | PRD | Inhalt |
| --- | --- | --- |
| Ablauf | ME-02, V13 | Die Partie läuft als Folge von Angriffsphasen, vier je Spielminute. Jede Phase gehört einer Mannschaft und endet mit Foul, Abseits, Schuss, Ecke oder ohne Ereignis. Ein Endstand wird nie gezogen: Ein Tor entsteht nur aus einem Schuss mit Zone, Schütze und Wert der erwarteten Tore nach V18 |
| Stärken | V13 | Je Spieler entstehen aus den Attributen die Fähigkeiten Aufbau, Torgefahr, Abwehr, Abschluss, Fernschuss, Kopfball, Torhüter, Strafstoss und Freistoss. Die Mannschaft zählt sie nach Position, Eignung für den Platz und Ermüdung zusammen. Der Ballbesitz folgt dem Aufbau, die Zahl der Schüsse dem Aufbau und der Torgefahr gegen die Abwehr des Gegners, das Tor dem Schützen gegen den Torhüter |
| Anweisungen | V4, V13 | Alle zehn Teamanweisungen wirken. Die Tabelle unten nennt die Wirkung |
| Heimrecht | ME-63 | Zuschauer stärken die Heimelf und verschieben die Schwelle des Schiedsrichters. Der fremde Platz schwächt die Gäste, die Anreise kostet sie Ausdauer wie in der Vollsimulation. Einen festen Bonus gibt es nicht |
| Trainer | V13 | Beide Mannschaften führt derselbe Trainer nach den Regeln aus `Tactics.txt`: Mentalität nach Spielstand und Minute, Zeitspiel bei Führung, müde Feldspieler positionsgetreu ersetzen, fünf Wechsel in drei Fenstern, in der Verlängerung je eines mehr. Das Kennzeichen «KI-Trainer» liest der Rechenkern nicht. Eingriffe von der Seitenlinie lehnt er ab |
| Regeln | ME-02 | Verwarnung, Gelb-Rot und Platzverweis mit leerem Platz, Feldspieler im Tor nach Platzverweis des Torhüters, Strafstoss, direkter Freistoss, Freistossflanke, Ecke, Verlängerung und Elfmeterschiessen mit fünf Schützen und anschliessend paarweiser Entscheidung |
| Daten | V14 | Aufstellung, Wechsel, Tore mit Minute, Schütze, Vorlage und Art, Karten mit Minute, je Mannschaft Tore, Schüsse, Schüsse aufs Tor, erwartete Tore, Ballbesitz, Fouls, Ecken und Abseits, je Spieler Einsatz, Startelf, Minuten, Tore, Vorlagen, Schüsse, Karten und Note, bei Torhütern Gegentore und Spiele ohne Gegentor |

Gerechnet wird ganzzahlig mit dem Zufallsgenerator der Simulation. Gleicher Startwert und gleiche Eingaben ergeben dieselbe Partie.

| Anweisung | Wirkung der höchsten gegenüber der mittleren Stufe im Rechenkern |
| --- | --- |
| Mentalität | Torgefahr +24 %, Abwehr −12 % |
| Tempo | Chancen +8 %, Aufbau −4 %, Ausdauerverlust +8 % |
| Passlänge | Torgefahr +9 %, Aufbau −4 %, eigenes Abseits +25 % |
| Breite | Anteil der Kopfbälle +25 % |
| Spielaufbau | Anteil der Kopfbälle +15 % |
| Zeitspiel | 8 % aller Phasen der Partie verstreichen, der Ball bleibt bei der Mannschaft, die auf Zeit spielt |
| Pressinghöhe | Aufbau des Gegners −2 %, Torgefahr des Gegners +3 % |
| Pressingintensität | Aufbau des Gegners −4 %, eigene Fouls +15 %, Ausdauerverlust +10 % |
| Höhe der Abwehrlinie | Abseits des Gegners +35 %, Torgefahr des Gegners +7 % |
| Zweikampfhärte | Eigene Fouls +25 %, Karten je Foul +30 %, Abwehr +5 % |

Ein Abseits beendet einen Angriff: 70 % der zusätzlichen Abseitsstellungen gehen von den Schüssen ab. So halten sich Abseitsfalle und Raum hinter der Linie die Waage, ebenso direktes Spiel und Abseits bei langen Pässen. Die Gewichte je Position sind so gewählt, dass jeder Feldspieler dieselbe Hebelwirkung hat. Eine Formation verschiebt damit das Gewicht zwischen Angriff und Abwehr und ist nicht von sich aus stärker.

**Tests.** 45 neue Testfälle in `QuickMatchTests` (31 Tests und 14 Fälle ungültiger Regeldaten), zusammen mit den bisherigen 495 von 495 bestanden in 1,80 Minuten. Die Ausgaben sind die echten Messzeilen des Laufs vom 18. Dezember 2026 unter Linux. Die Zeilen ohne Mengenangabe beruhen je Stufe auf 4 000 bis 20 000 Partien zweier Referenzmannschaften mit wechselndem Heimrecht.

```text
3000 Pokalpartien gleich starker Mannschaften: 659 nach 90 Minuten unentschieden, 659 mit Verlängerung, 394 in der Verlängerung entschieden, 265 Elfmeterschiessen, davon 101 mit mehr als fünf Treffern einer Seite
Tore je Schuss des Gegners mit Torhüter 13.3 %; in 825 Partien mit Platzverweis des Torhüters bis zur 20. Minute 15.9 % (7418 Platzverweise des Torhüters in 20000 Partien)
Abwehrlinie tief/hoch: Abseits des Gegners 1.48/3.10, Schüsse des Gegners 13.83/13.70; nur der Raum hinter der Linie 13.23/14.26, nur die Abseitsfalle 14.36/13.19
Pressinghöhe tief/hoch: Ballbesitz 49.7/50.3 %; ohne Wirkung auf den Aufbau Schüsse des Gegners 13.55/13.99
Rechenzeit 40 µs je Partie auf einem Kern (4000 Partien, 3.25 Tore je Partie); 144 Partien eines Spieltags aller Ligen: 5.8 ms
Tore je 90 Minuten zu elft 1.85:1.74, nach dem Platzverweis eines Feldspielers 1.63:2.00 (3982 Fälle)
Schüsse je Partie auf trockenem Platz 27.52, nassem 27.08, schlechtem 26.65
Heimsieg/Remis/Auswärtssieg ohne Zuschauer 41.2/22.1/36.6 %, volles Stadion 46.0/21.4/32.6 %; Tore 1.86:1.76 und 1.97:1.65
Verwarnungen je Foul Heim/Gäste ohne Zuschauer 15.8 %/15.7 %, volles Stadion 14.2 %/17.2 %
Ausgangslage: Tore je Schuss 13.0 % gegen 13.2 %, Schüsse 13.74 gegen 13.86, Ballbesitz 49.9 %, Kopfballtore 0.166
Abschluss 16: Tore je Schuss 14.1 %, Schüsse 13.74
Torhüter 16: Tore je Schuss des Gegners 11.7 %, Schüsse des Gegners 13.85
Abwehr 16: Schüsse des Gegners 11.50, eigene Schüsse 13.77
Aufbau 16: Ballbesitz 52.6 %, eigene Schüsse 15.76
Angriff 16: eigene Schüsse 14.87, Ballbesitz 49.9 %
Kopfball 16: Kopfballtore 0.188
Zweikampfhärte tief/hoch: eigene Fouls 7.19/12.03, Karten je Foul 13.0 %/20.9 %, Platzverweise 0.022/0.120; ohne zusätzliche Fouls Schüsse des Gegners 14.49/13.05
Passlänge kurz/lang: eigenes Abseits 1.84/2.83, Ballbesitz 50.4/49.3 %, eigene Schüsse 13.90/13.50; ohne Kosten des Abseits 13.59/13.91
Mentalität 0 bis 4, eigene Schüsse und Schüsse des Gegners: 11.94/12.01 12.85/12.89 13.70/13.76 14.58/14.63 15.43/15.42
Siege/Niederlagen in % gegen das ausgewogene 4-4-2: 4-4-2 38.0/39.6; 4-3-3 38.2/39.2; 4-2-3-1 39.1/39.5; 3-5-2 37.0/39.6; 4-4-1-1 37.6/39.6; 5-4-1 36.9/40.2; Mentality=0 38.1/38.7; Mentality=1 38.9/39.3; Mentality=3 38.9/40.3; Mentality=4 38.9/40.5; Tempo=0 38.2/39.4; Tempo=2 38.5/39.8; PassLength=0 39.5/39.0; PassLength=2 37.0/40.5; Width=0 38.1/39.7; Width=2 38.1/39.6; BuildUp=0 38.1/39.6; BuildUp=2 38.0/39.6; TimeWasting=1 38.6/38.7; PressHeight=0 37.6/39.6; PressHeight=2 38.9/39.0; PressIntensity=0 38.2/39.7; PressIntensity=2 39.3/39.4; DefensiveLine=0 38.8/39.0; DefensiveLine=2 39.4/39.3; TackleHardness=0 38.0/39.6; TackleHardness=2 38.3/39.1;
Beste Abweichung vom ausgewogenen 4-4-2: PassLength=0 mit 39.5 % Siegen, schwächste: 5-4-1 mit 36.9 %
380 Ligapartien der Schnellsimulation: 9671 Schüsse, 3610 aufs Tor, 1196 Tore, 1110.4 erwartete Tore
Pressingintensität tief/hoch: eigene Fouls 8.41/10.82, Ballbesitz 49.4/50.4 %, mittlere Minute der Wechsel 74.0/62.0
Je Einsatz in der Startelf Abwehr/Mittelfeld/Angriff: Schüsse 0.61/1.16/2.03, Tore 0.068/0.123/0.282, Vorlagen 0.039/0.099/0.082, Verwarnungen 0.151/0.163/0.089; Schüsse der Torhüter 0
Erwartete Tore je Schuss 0.114, Tore je Schuss 0.132; nur beste Zone 0.458, nur Distanz 0.017
Tore der 380 Ligapartien: 889 aus dem Spiel, 250 nach Standards, 57 Strafstösse, 203 Kopfballtore
Ausdauer 4/20: Wechsel 5.00/0.00, mittlere Minute 61.0/0.0, Siege 35.7/39.8 %, Schüsse 13.37/14.04
Tempo tief/hoch: Schüsse 13.33/14.03, Ballbesitz 50.6/49.3 %, mittlere Minute der Wechsel 72.0/63.0
Tore des rechten Verteidigers in 20000 Partien: ohne besondere Stärke 1522, als bester Strafstossschütze 3383 (davon 1860 Strafstösse), als bester Freistossschütze 2676; Strafstosstore des ersten Feldspielers ohne besondere Stärke 1733
Wechsel 2768 in 760 Einsätzen von Mannschaften, 3.64 je Mannschaft
Einsätze 11128, mittlere Note 6.46, Spiele ohne Gegentor 161 von 760 Torhütern, Platzverweise 38
Schüsse für und gegen die Formation, Siege/Niederlagen in % gegen ein ausgewogenes 4-4-2: 4-4-2 13.74:13.79 37.7/40.2; 4-3-3 13.65:13.60 38.1/39.8; 4-2-3-1 14.13:14.04 38.8/39.9; 3-5-2 12.24:12.49 36.9/40.5; 4-4-1-1 13.71:13.72 37.6/40.2; 5-4-1 12.30:12.57 36.9/40.4;
Mittlere Minute der Wechsel der Gäste ohne Anreise 68.0, mit 800 km 64.0; Heimelf 68.0 und 68.0
38000 Partien der Schnellsimulation gegen 380 der Vollsimulation: Tore 3.23 (3.23), Heimsiege 44.5 % (44.7), Auswärtssiege 33.1 % (35.3), Schüsse 25.92 (26.05), aufs Tor 9.87 (9.97), Fouls 20.81 (20.80), Gelb 3.23 (3.23), Rot 0.13 (0.14), Ecken 4.90 (4.94), Abseits 4.22 (4.21)
Siegquote der stärkeren Mannschaft nach Unterschied: 0 → 38.8 % 10 → 49.3 % 20 → 61.1 % 30 → 60.7 % 40 → 70.7 % 60 → 79.6 % 80 → 91.5 % 100 → 94.9 % 120 → 97.0 %
Zeitspiel aus/ein: eigene Schüsse 13.73/12.74, Schüsse des Gegners 13.78/12.68, Fouls beider 19.20/17.75, Ballbesitz 49.9/53.8 %, Siege/Niederlagen 38.3/39.7 und 38.8/39.0 %
Kopfballtore aus dem Spiel je Partie: Breite eng/breit 0.130/0.222, Spielaufbau Zentrum/Flügel 0.148/0.199

Total tests: 495
     Passed: 495
 Total time: 1.7953 Minutes
```

**Vergleich mit der Vollsimulation nach ME-02.** Bezug sind die 380 Paarungen der obersten Liga von England, je einmal voll simuliert. Die Schnellsimulation rechnet dieselben Paarungen je 200-mal. Geeicht ist sie an den Ligawerten.

| Wert je Partie | Vollsimulation (380) | Schnellsimulation (76 000) |
| --- | ---: | ---: |
| Tore | 3,23 | 3,22 |
| Heimsieg / Remis / Auswärtssieg in % | 44,7 / 20,0 / 35,3 | 44,4 / 22,2 / 33,4 |
| Schüsse | 26,05 | 25,91 |
| Schüsse aufs Tor | 9,97 | 9,86 |
| Erwartete Tore | 3,00 | 2,97 |
| Fouls | 20,80 | 20,80 |
| Verwarnungen | 3,23 | 3,24 |
| Platzverweise | 0,14 | 0,13 |
| Ecken | 4,94 | 4,90 |
| Abseits | 4,21 | 4,22 |
| Wechsel | 7,65 | 7,28 |
| Tore nach Standards | 0,94 | 0,86 |
| Kopfballtore | 0,56 | 0,55 |
| Strafstosstore | 0,192 | 0,194 |
| Ballbesitz der Heimelf in % | 50,5 | 51,0 |
| Streuung der Tordifferenz je Mannschaft | 1,437 | 0,416 |

Tore und Heimsiege liegen innerhalb der Grenzen von V23 (±0,05 Tore, ±1 Prozentpunkt). Die Auswärtssiege weichen um 1,9 Prozentpunkte ab und liegen damit ausserhalb. Der Nachweis nach V23 über 41 040 und 410 400 Partien gehört zur Abnahme in Paket 4.

**Rechenzeit.** 40 µs je Partie auf einem Kern des Linux-Containers, 18 µs je Partie bei vier Kernen. 144 Partien eines Spieltags aller Ligen brauchen damit rund 6 ms Rechenkern. Das Budget von 1,5 Sekunden gilt für den ganzen Spieltag auf dem Referenzgerät. Die Messung auf dem Mac steht aus.

**Mit den neuen Tests gefundene und behobene Fehler.**

- Torhüter schossen aufs Tor: 34 Schüsse in 380 Ligapartien. Die Auswahl des Schützen bei Kopfbällen und Fernschüssen rechnete das Abwehr- und Aufbaugewicht des Torhüters mit. Der Torhüter schiesst und köpft nicht mehr.
- Formationen mit mehr Verteidigern waren ohne Gegenwert stärker. Ein 5-4-1 gab gegen dasselbe 4-4-2 nur 12,50 Schüsse zu und kam selbst auf 14,38. Die Gewichte je Position sind neu berechnet. Jetzt lässt das 5-4-1 12,57 Schüsse zu und kommt auf 12,30.
- Zeitspiel schadete nur der eigenen Mannschaft, sie gewann noch 33,5 % der Partien. Jetzt verstreicht Zeit der Partie für beide.
- Abseits kostete nichts. Lange Pässe und eine hohe Abwehrlinie hatten damit nur Nachteile. Jetzt beendet ein Abseits einen Angriff, lange Pässe erhöhen die Torgefahr.
- Negative Anteile und Promillewerte über dem Ganzen in den Regeldaten der Schnellsimulation wurden nicht abgelehnt.

Die ersten beiden Fehler liessen Tests fehlschlagen. Die Schwächen bei Zeitspiel und Abseits zeigten die Messzeilen der neuen Tests, die zugehörigen Tests entstanden mit der Korrektur.

**Hauptmangel der Vollsimulation, sichtbar geworden beim Eichen.** Die Vollsimulation reagiert auf Stärke und Formation sprunghaft. Das ist kein Rückschritt aus diesem Schritt, der Mangel besteht seit Schritt 3.5. Ohne Korrektur besteht die Abnahme nach V19 und V22 nicht.

- Zwei Referenzmannschaften im 4-4-2, die Heimelf mit allen Attributen um zwei Punkte höher, je 48 Partien: Schüsse 21,9:5,1, Tore 2,71:0,54, 88 % Siege. Mit vier Punkten: Schüsse 40,0:2,1, Tore 6,08:0,15, 100 % Siege. Mit zwei Punkten tiefer: 8 % Siege. V19 verlangt höchstens 15 Prozentpunkte je Stufe.
- Gleiche Referenzmannschaften, je 24 Partien gegen ein ausgewogenes 4-4-2: 4-3-3 mit hohem Pressing und hoher Linie 23,5:2,6 Schüsse und 83 % Siege, 4-3-3 ausgewogen 16,4:8,2 Schüsse und 63 % Siege, 5-4-1 ausgewogen 4,1:11,9 Schüsse und 13 % Siege, 5-4-1 mit den Anweisungen der Philosophie «Defence» 2,5:16,0 Schüsse. V22 erlaubt der besten Taktik höchstens 60 % Siege.
- In der Liga folgen die Ergebnisse darum der Formation mehr als der Stärke. Mannschaft 181 (Stärke 169, 4-3-3 mit hohem Pressing) erzielt 3,45:0,26 Tore je Partie. Die drei Mannschaften mit 5-4-1 erzielen 0,18 bis 0,26 Tore und 1,9 bis 3,3 Schüsse je Partie. Die stärkste Mannschaft 187 (Stärke 179, 4-4-2) kommt auf 1,58:1,24 Tore.

Der Rechenkern der Schnellsimulation bildet diese Ausschläge bewusst nicht nach. Er erfüllt die Form von V19 (Zeile «Siegquote der stärkeren Mannschaft») und kennt keine überlegene Einzelabweichung (Zeile «Beste Abweichung»).

**Bekannte Mängel und Grenzen der Schnellsimulation.**

- Sie ist nur an den Ligawerten geeicht. Die Tordifferenz je Mannschaft streut in der Vollsimulation mit 1,437 Toren je Partie, in der Schnellsimulation mit 0,416. Die Rangfolge der Mannschaften stimmt nur lose überein (Korrelation 0,39). Daraus folgen auch mehr Unentschieden und weniger Auswärtssiege. Nach der Korrektur der Vollsimulation ist neu zu eichen.
- Der Test `TheLeagueFollowsTheFullSimulation` vergleicht mit festen Bezugswerten der Vollsimulation aus diesem Schritt. Ändert sich die Vollsimulation, misst das Labor den Bezug neu.
- Die Grösse der Wirkungen von Anweisungen und Formationen ist ein Laborwert. Sie ist auf Ausgewogenheit eingestellt und noch nicht an der Vollsimulation geeicht, weil deren Taktikwirkung nicht belastbar ist.
- Nicht abgebildet sind die Rollen mit Ball nach V1, Eigentore, Nachspielzeit, Verletzungen und das Wetter über den Platzzustand hinaus. Alle Ereignisse tragen die Nachspielzeit null.
- Die Spielernote entsteht aus weniger Eingaben als in der Vollsimulation: Tore, Vorlagen, Schüsse, Fouls, Paraden, Karten, Gegentore und Ergebnis. Das Mittel liegt bei 6,46 gegenüber 6,54.
- Die Wechsel liegen mit 7,28 je Partie unter den 7,65 der Vollsimulation, die Tore nach Standards mit 0,86 unter 0,94.
- Nach einem Platzverweis des Torhüters kommt kein Ersatztorhüter. Der Trainer ersetzt wie in der Vollsimulation nur müde Feldspieler.
- Die Siegquote steigt zwischen 20 und 30 Punkten Unterschied nicht (61,1 und 60,7 %). Der Profilgenerator vergibt bei beiden Unterschieden dieselben Grundwerte der Attribute, weil er ganzzahlig rechnet. Die Messregel von V19 lässt das zu.
- `QuickProbeTests` und `ProbeTests` waren ausdrücklich zu startende Diagnosen im Testprojekt. Schritt 3.9 hat sie durch die Laborbefehle `masse`, `vergleich`, `staerken`, `spur` und `optionen` ersetzt und entfernt.

### Schritt 3.9 · Labor

Das Labor ist ein eigenes .NET-Programm unter `tools/MatchLab/` mit 15 Quelldateien und 2900 Zeilen C#. Es bindet die Simulation als Projekt ein, liest dieselben Datendateien wie das Spiel und rechnet jede Partie mit der unveränderten Engine. Die Simulation verweist nicht auf das Labor. Sie gewährt ihm wie dem Testprojekt nur Einblick in ihre internen Typen. `bash scripts/lab.sh <Befehl>` baut es und führt einen Befehl aus. Die Engine-Abnahme mit mindestens 10 000 Partien ist Paket 4 und hat nicht begonnen.

| Befehl | PRD | Inhalt |
| --- | --- | --- |
| `masse` | ME-80, V16, V17 | Laborsaisons einer Liga ohne Darstellung auf allen Kernen. Der Spielplan ist eine doppelte Runde nach dem Kreisverfahren. Den Startwert jeder Partie bestimmen Basisstartwert, Saison, Runde und beide Mannschaften, das Ergebnis hängt darum nicht von der Zahl der Kerne ab. Der Bericht nennt für die 21 Zielwerte aus `Data/Targets.txt` Soll, Ist, 95-%-Vertrauensbereich, Abweichung und Urteil. Liegt eine Korridorgrenze im Vertrauensbereich, sagt das Urteil das dazu. Auf Wunsch folgt die Tabelle je Mannschaft |
| `szenen` | ME-81, V25 | Die 30 Szenen stehen als Aufbau in `Scenes/Catalogue.cs`, ihre 95 Ausgänge mit Korridor in `Data/Scenes.txt`. Eine Bühne stellt Referenzspieler und Ball, danach rechnet die Engine wie im Spiel. Standards, Strafstoss, Anstoss und Elfmeterschiessen stellt die Engine selbst auf. Je Szene laufen 2 000 Läufe mit eigenem Startwert. Eine Szene besteht, wenn jeder Anteil im Korridor liegt |
| `debugger` | ME-82, V24 | Eine Aufzeichnung hält je Rechenschritt Ball, 22 Spieler, Absicht, Laufziel, Deckung, Abseitslinien und die bewerteten Optionen der Entscheidung fest. Daraus entsteht eine einzelne HTML-Datei ohne Netzwerkzugriff mit Zeitleiste und schaltbaren Ebenen für Sichtfelder, bewertete Optionen, Laufziele, Deckungszuordnungen und Abseitslinien. Quelle ist eine Szene oder ein Ausschnitt einer Laborpartie |
| `pruefsummen` | QS-02, V33 | Rechnet 200 Partien und vergleicht Startwert, Rechenschritte, Tore und SHA-256 jeder Partie mit der eingecheckten Referenz `Referenz/Pruefsummen.txt`. Der Kopf der Referenz nennt Regeldaten, Welt und Eingaben. Abweichungen werden je Partie gemeldet |
| `build` | ME-83 | Stellt zwei gespeicherte Läufe nebeneinander: gleiche Eingaben, Partien mit gleicher Prüfsumme, jeder Zielwert in A und B mit Unterschied und Rauschen, Szenen mit anderer Zählung, Zahl der verschlechterten und verbesserten Urteile. Übernommen wird nach ME-83 nur ein Stand, der alle verglichenen Zielwerte und Szenen besteht. Sonst endet der Befehl mit Fehlercode |
| `vergleich` | ME-02, V23 | Vollsimulation und Rechenkern der Schnellsimulation auf denselben Paarungen. Die Schnellsimulation rechnet jede Paarung mehrfach. Verbindlich sind Tore je Spiel, Heimsiegquote und Auswärtssiegquote, dazu kommen zehn Zeilen ohne Grenze |
| `kurve` | V19 | Zwei Kader aus dem Profilgenerator im 4-4-2 mit neun Stärkeunterschieden, je zur Hälfte mit getauschtem Heimrecht, mit den vier Messregeln |
| `staerken`, `spur`, `optionen` | – | Diagnose: Mannschaften einer Liga mit Stärke und Aufstellung, Ereignisse eines Ausschnitts, gewählte Aktionen am Ball. Sie lösen die Diagnosetests `ProbeTests`, `QuickProbeTests`, `StateTrace` und `ChoiceProbe` ab, die aus dem Testprojekt entfernt sind |

Eine Laufdatei aus `masse --lauf` und `szenen --lauf` hält Programm, Regeldaten, Welt, Eingaben, jede Partie mit Prüfsumme und alle Szenenzählungen fest. Programm ist der SHA-256 der Simulations-Assembly, Regeldaten jener von `Match.txt` und `Tactics.txt`.

**Tests.** 34 neue Testfälle in `LabTests` und ein neuer Regeltest in `MatchRuleTests`. Mit den bisherigen 495 sind es 530, alle 530 bestanden in 2,22 Minuten. Das Testprojekt bindet das Labor ein, damit Spielplan, Startwerte, Schätzer, Zielwert- und Szenendaten, Bühne, Regelprüfer, Debugger-Ausgabe, Prüfsummen, Build-Vergleich und Stärkekurve geprüft sind. Lauf vom 19. Dezember 2026 unter Linux.

```text
Torhüter in 20 Szenen, mit der Hand / mit dem Fuss: Rückpass 0/20, Pass des Gegners 18/14, Einwurf des Mitspielers 0/20, Kopfball des Mitspielers 20/12
Torhüter spielt den Rückpass in 20 von 20 Szenen kurz weiter: danach mit der Hand 0, mit dem Fuss 2

Test Run Successful.
Total tests: 530
     Passed: 530
 Total time: 2.2206 Minutes
```

**Gefundene Fehler.** Jeder Fehler hatte zuerst einen fehlschlagenden Test.

| Fehler | Test | Korrektur |
| --- | --- | --- |
| Das Labor baute eine andere Welt als das Spiel (Prüfsumme `CFBE627A…` statt `F9C4DD0E…`). Es lief im .NET-Modus ohne Sprachdaten, in dem die Unicode-Zerlegung der Namensprüfung nichts tut | `TheLabBuildsTheSameWorldAsTheGame` | Der Modus ist entfernt. Das Labor bricht ab, wenn die Laufzeit Unicode nicht zerlegt. Die Referenzprüfsummen sind neu geschrieben |
| Rückpassregel der Engine: Spielte der Torhüter einen Rückpass selbst kurz weiter, durfte er den Ball danach aufnehmen. In 2 von 20 Testszenen nahm er ihn mit der Hand | `TheKeepersOwnKickDoesNotLiftTheBackPassRule` | Die Sperre bleibt, bis ein anderer Spieler den Ball berührt. In 380 Partien und 30 Szenen ändert das keine Prüfsumme und keine Zählung |
| Szene 29 zählte eine Parade nach Balleroberung des Stürmers und einen Abpraller vom Mitspieler als Handspiel nach Rückpass (0,4 %) | `TheBackPassSceneDoesNotCountALegalClaimAsHandling`, `TheBackPassCheckerFollowsTheLawOfTheGame` | Ein eigener Regelprüfer liest die Ereignisse. Die Szene zeigt jetzt 0 von 2 000 |
| Der Build-Vergleich endete ohne Fehlercode, obwohl sein Urteil die Übernahme ablehnte | `TheBuildComparisonCountsEqualChecksumsAndRegressions` | Fehlercode und Urteil folgen derselben Regel |

Beim Bau der Szenen zeigten Ereignisspuren sechs Aufbaufehler, die vor dem ersten Bericht korrigiert sind: Die Bühne überschrieb den gesetzten Ausführenden (Szenen 13 und 19 endeten bei der eigenen Annahme), der Steilpass lief durch die Füsse des Stürmers (13), der Empfänger der Verlagerung stand im Abseits (16), vier gegen drei Spieler konnten nie aufbauen (18), der lange Ball ging immer zum Torhüter (19), die Klärung des Verteidigers blieb ungezählt (15).

**Laborläufe des Kandidaten.** Linux x86_64 mit vier Kernen, .NET SDK 8.0.134, 19. Dezember 2026. Stand: Programm `69B6F505F7C5`, Regeldaten `F6805E4E2526`, Standardwelt `F9C4DD0E26BA`. Alle Ausgaben sind unverändert übernommen, entfernt sind nur die Zeilen mit dem Dateipfad des Berichts. Eine Laborsaison ist ein Werkzeuglauf und ersetzt die Abnahme nicht.

Massensimulation, eine Laborsaison der Abnahmeliga:

```text
Massensimulation der Vollsimulation (ME-80)
Stand: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526 · Standardwelt F9C4DD0E26BA
Eingaben: Auslastung 700 ‰ · Anreise 150 km · Platz trocken · Aufstellung und Wechsel durch die KI nach V10

Liga EN1 «Summit Crown League» · 20 Mannschaften · 380 Partien · Laborsaison 1 · Basisstartwert 1
| Kennzahl                             | Soll           | Ist   | ±95 % | Abweichung | Urteil                                 | Quelle       |
| ------------------------------------ | -------------- | ----- | ----- | ---------- | -------------------------------------- | ------------ |
| Tore je Spiel                        | 2.60–3.00      | 3.11  | 0.19  | +0.11      | verfehlt, Grenze im Vertrauensbereich  | Kapitel 27   |
| Heimsieg                             | 42.0–46.0 %    | 49.5  | 5.0   | +3.5       | verfehlt, Grenze im Vertrauensbereich  | Kapitel 27   |
| Unentschieden                        | 23.0–27.0 %    | 15.8  | 3.7   | −7.2       | verfehlt                               | Kapitel 27   |
| Auswärtssieg                         | 28.0–33.0 %    | 34.7  | 4.8   | +1.7       | verfehlt, Grenze im Vertrauensbereich  | Kapitel 27   |
| Schüsse je Team                      | 11.00–14.00    | 13.11 | 0.39  | 0          | bestanden                              | Kapitel 27   |
| Anteil Schüsse aufs Tor              | 32.0–38.0 %    | 37.1  | 0.9   | 0          | bestanden, Grenze im Vertrauensbereich | Kapitel 27   |
| Passquote                            | 78.0–86.0 %    | 79.0  | 0.2   | 0          | bestanden                              | Kapitel 27   |
| Fouls je Team                        | 10.00–13.00    | 10.44 | 0.27  | 0          | bestanden                              | Kapitel 27   |
| Gelbe Karten je Spiel                | 3.50–4.50      | 3.36  | 0.19  | −0.14      | verfehlt, Grenze im Vertrauensbereich  | Kapitel 27   |
| Rote Karten je Spiel                 | 0.150–0.250    | 0.158 | 0.045 | 0          | bestanden, Grenze im Vertrauensbereich | Kapitel 27   |
| Ecken je Team                        | 4.50–5.50      | 2.45  | 0.13  | −2.05      | verfehlt                               | Kapitel 27   |
| Strafstösse je Spiel                 | 0.250–0.350    | 0.192 | 0.042 | −0.058     | verfehlt                               | Kapitel 27   |
| Abseits je Team                      | 1.50–2.50      | 2.08  | 0.14  | 0          | bestanden                              | Kapitel 27   |
| Torlose Partien                      | 6.0–9.0 %      | 5.5   | 2.3   | −0.5       | verfehlt, Grenze im Vertrauensbereich  | Kapitel 11.9 |
| Tore in der zweiten Halbzeit         | 53.0–57.0 %    | 47.5  | 3.0   | −5.5       | verfehlt                               | Kapitel 11.9 |
| Schüsse aus dem Strafraum            | 55.0–65.0 %    | 62.2  | 1.2   | 0          | bestanden                              | Kapitel 11.9 |
| Erwartete Tore je Schuss             | 0.090–0.120    | 0.114 | 0.002 | 0          | bestanden                              | Kapitel 11.9 |
| Tore nach Standards mit Strafstössen | 25.0–32.0 %    | 29.6  | 2.6   | 0          | bestanden, Grenze im Vertrauensbereich | Kapitel 11.9 |
| Verwandelte Strafstösse              | 74.0–80.0 %    | 86.3  | 7.9   | +6.3       | verfehlt, Grenze im Vertrauensbereich  | Kapitel 11.9 |
| Kopfballtore                         | 14.0–20.0 %    | 16.2  | 2.1   | 0          | bestanden                              | Kapitel 11.9 |
| Laufleistung je Mannschaft           | 105.0–116.0 km | 137.1 | 0.5   | +21.1      | verfehlt                               | Kapitel 11.9 |
Bestanden: 10 von 21 Zielwerten.
Tore Heim 1.81 · Gäste 1.29 · Schüsse Heim 14.1 · Gäste 12.1 · erwartete Tore je Spiel 2.99
Pässe je Spiel 1620 · kurz 64.0 % · mittel 26.2 % · lang 9.8 % · Flanken 22.4 · Einwürfe 33.0 · Freistösse 23.7
Tacklings 238.1 · abgefangen 259.3 · Klärungen 21.4 · Blocks 2.2 · Paraden 7.5 · gewonnene Luftduelle 22.4
Ballgewinne 493.2 · eigenes Drittel 23.8 % · Mitte 67.0 % · Angriffsdrittel 9.2 % · Ballbesitz Heim 50.5 % · Spieldauer 96.6 min

| Nr. | Stärke | Formation | Anweisungen | Spiele | Punkte je Spiel | Tore | Gegentore | Schüsse | Gegner | Ballbesitz % |
| --- | ------ | --------- | ----------- | ------ | --------------- | ---- | --------- | ------- | ------ | ------------ |
| 181 | 169.0  | 4-3-3     | 2111102221  | 38     | 2.79            | 3.42 | 0.42      | 29.4    | 4.4    | 50.9         |
| 209 | 176.3  | 4-3-3     | 2001101111  | 38     | 2.63            | 3.18 | 0.76      | 22.5    | 7.6    | 53.2         |
| 199 | 175.0  | 4-2-3-1   | 2001101111  | 38     | 2.16            | 2.53 | 0.84      | 20.3    | 8.7    | 52.9         |
| 215 | 134.9  | 4-3-3     | 2111102221  | 38     | 2.08            | 1.66 | 1.00      | 12.2    | 8.7    | 47.6         |
| 211 | 143.7  | 4-3-3     | 2111102221  | 38     | 2.05            | 2.37 | 1.16      | 18.2    | 6.6    | 49.2         |
| 189 | 155.5  | 4-3-3     | 2001101111  | 38     | 1.92            | 2.39 | 1.26      | 18.0    | 11.9   | 51.3         |
| 193 | 174.7  | 4-4-1-1   | 2211100111  | 38     | 1.84            | 1.95 | 1.18      | 17.9    | 10.1   | 49.3         |
| 177 | 160.8  | 4-2-3-1   | 2001101111  | 38     | 1.47            | 1.66 | 1.89      | 14.5    | 11.2   | 51.8         |
| 179 | 148.9  | 4-3-3     | 2001101111  | 38     | 1.45            | 1.53 | 1.84      | 13.6    | 12.8   | 50.1         |
| 187 | 179.0  | 4-4-2     | 2111101111  | 38     | 1.42            | 1.45 | 1.08      | 12.5    | 9.8    | 51.7         |
| 213 | 164.1  | 4-4-2     | 2111101111  | 38     | 1.39            | 1.66 | 1.37      | 10.7    | 13.9   | 51.2         |
| 197 | 155.6  | 4-2-3-1   | 2001101111  | 38     | 1.26            | 1.21 | 1.71      | 11.8    | 13.2   | 51.7         |
| 201 | 151.0  | 4-3-3     | 2001101111  | 38     | 1.18            | 1.37 | 1.84      | 12.9    | 12.9   | 50.3         |
| 185 | 163.1  | 4-4-2     | 2211100111  | 38     | 1.13            | 1.26 | 1.84      | 13.9    | 13.9   | 47.0         |
| 205 | 156.6  | 4-4-2     | 2211100111  | 38     | 0.92            | 0.89 | 2.05      | 9.3     | 19.9   | 46.7         |
| 191 | 153.9  | 4-4-1-1   | 2211100111  | 38     | 0.92            | 0.84 | 2.08      | 10.0    | 16.9   | 47.0         |
| 183 | 159.1  | 5-4-1     | 1111100101  | 38     | 0.68            | 0.45 | 1.74      | 3.3     | 18.6   | 49.4         |
| 207 | 148.6  | 4-4-2     | 2111101111  | 38     | 0.61            | 0.74 | 2.13      | 7.6     | 16.9   | 49.9         |
| 203 | 158.0  | 5-4-1     | 1111100101  | 38     | 0.32            | 0.32 | 2.29      | 1.9     | 20.3   | 50.1         |
| 195 | 148.0  | 5-4-1     | 1111100101  | 38     | 0.18            | 0.18 | 2.55      | 1.9     | 24.0   | 48.8         |
Rechenzeit: 98.4 s auf 4 Kernen, 1.04 Kernsekunden je Partie.
```

Elf von 21 Zielwerten sind verfehlt: Tore, Heimsiege, Unentschieden, Auswärtssiege, Gelbe Karten, Ecken, Strafstösse, torlose Partien, Tore in der zweiten Halbzeit, verwandelte Strafstösse und Laufleistung. Bei sechs davon liegt die Korridorgrenze im Vertrauensbereich der einen Saison.

Szenen, je 2 000 Läufe:

```text
Szenentests der Vollsimulation (ME-81, V25)
Stand: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526
Eingaben: Referenzspieler nach V15 · trockener Platz · ohne Publikum und Anreise · 2000 Läufe je Szene · Basisstartwert 1

| Nr | Szene                               | Ausgang                                            | Soll %  | Ist % | ±95 % | Versuche | Urteil    | Szene bestanden |
| -- | ----------------------------------- | -------------------------------------------------- | ------- | ----- | ----- | -------- | --------- | --------------- |
| 1  | Strafstoss                          | Tor                                                | 74–80   | 75.8  | 1.9   | 2000     | bestanden | nein            |
|    |                                     | Torhüter wehrt ab                                  | 13–20   | 20.4  | 1.8   | 2000     | verfehlt  |                 |
|    |                                     | Pfosten, Latte oder daneben                        | 4–9     | 3.6   | 0.9   | 2000     | verfehlt  |                 |
| 2  | Eins-gegen-eins                     | Tor                                                | 30–42   | 11.4  | 1.5   | 2000     | verfehlt  | nein            |
|    |                                     | Torhüter wehrt ab oder sichert                     | 28–40   | 33.2  | 2.1   | 2000     | bestanden |                 |
|    |                                     | Neben das Tor                                      | 8–16    | 33.1  | 2.1   | 2000     | verfehlt  |                 |
|    |                                     | Vom Verteidiger gestellt                           | 10–22   | 21.4  | 1.8   | 2000     | bestanden |                 |
| 3  | Freier Schuss aus 11 m              | Tor                                                | 28–40   | 26.5  | 2.0   | 2000     | verfehlt  | nein            |
|    |                                     | Parade                                             | 35–48   | 44.7  | 2.2   | 2000     | bestanden |                 |
|    |                                     | Neben oder über das Tor                            | 15–28   | 28.0  | 2.0   | 2000     | verfehlt  |                 |
| 4  | Schuss aus 20 m                     | Tor                                                | 3–7     | 0.0   | 0.2   | 2000     | verfehlt  | nein            |
|    |                                     | Parade                                             | 22–34   | 0.0   | 0.2   | 2000     | verfehlt  |                 |
|    |                                     | Geblockt                                           | 18–30   | 65.0  | 2.1   | 2000     | verfehlt  |                 |
|    |                                     | Neben oder über das Tor                            | 35–50   | 35.1  | 2.1   | 2000     | bestanden |                 |
| 5  | Spitzer Winkel                      | Tor                                                | 5–10    | 13.6  | 1.6   | 2000     | verfehlt  | nein            |
|    |                                     | Parade                                             | 35–50   | 48.6  | 2.2   | 2000     | bestanden |                 |
|    |                                     | Neben das Tor                                      | 40–55   | 37.3  | 2.1   | 2000     | verfehlt  |                 |
| 6  | Kopfball nach Flanke                | Angreifer gewinnt das Luftduell                    | 42–58   | 32.6  | 2.1   | 2000     | verfehlt  | nein            |
|    |                                     | Kopfball aufs Tor                                  | 16–28   | 23.2  | 1.9   | 2000     | bestanden |                 |
|    |                                     | Tor                                                | 6–12    | 17.2  | 1.7   | 2000     | verfehlt  |                 |
| 7  | Direkter Freistoss aus 22 m         | Tor                                                | 4–9     | 4.9   | 1.0   | 2000     | bestanden | nein            |
|    |                                     | Parade                                             | 15–28   | 37.1  | 2.1   | 2000     | verfehlt  |                 |
|    |                                     | In die Mauer                                       | 22–35   | 28.1  | 2.0   | 2000     | bestanden |                 |
|    |                                     | Neben oder über das Tor                            | 35–50   | 30.0  | 2.0   | 2000     | verfehlt  |                 |
| 8  | Abpraller                           | Stürmer zuerst am Ball                             | 42–58   | 63.7  | 2.1   | 2000     | verfehlt  | nein            |
|    |                                     | Tor innert 3 s                                     | 15–28   | 25.6  | 2.0   | 2000     | bestanden |                 |
| 9  | Konter 2 gegen 1                    | Abschluss                                          | 70–88   | 4.7   | 1.0   | 2000     | verfehlt  | nein            |
|    |                                     | Tor                                                | 28–42   | 0.8   | 0.5   | 2000     | verfehlt  |                 |
|    |                                     | Ballgewinn des Verteidigers                        | 8–20    | 76.9  | 1.9   | 2000     | verfehlt  |                 |
|    |                                     | Abseits                                            | 2–10    | 0.4   | 0.4   | 2000     | verfehlt  |                 |
| 10 | Konter 3 gegen 2                    | Abschluss                                          | 60–80   | 1.5   | 0.6   | 2000     | verfehlt  | nein            |
|    |                                     | Tor                                                | 20–32   | 0.1   | 0.3   | 2000     | verfehlt  |                 |
|    |                                     | Ballgewinn der Verteidiger                         | 15–30   | 83.0  | 1.7   | 2000     | verfehlt  |                 |
|    |                                     | Abseits                                            | 3–10    | 0.7   | 0.5   | 2000     | verfehlt  |                 |
| 11 | Flanke vom rechten Flügel           | Mitspieler zuerst am Ball                          | 20–33   | 37.0  | 2.1   | 2000     | verfehlt  | nein            |
|    |                                     | Abschluss                                          | 14–26   | 25.8  | 2.0   | 2000     | bestanden |                 |
|    |                                     | Tor                                                | 3–7     | 3.8   | 0.9   | 2000     | bestanden |                 |
|    |                                     | Torhüter fängt oder faustet                        | 8–18    | 3.9   | 0.9   | 2000     | verfehlt  |                 |
|    |                                     | Verteidiger klärt                                  | 45–62   | 58.6  | 2.2   | 2000     | bestanden |                 |
| 12 | Hinterlaufen                        | Hinterlaufender angespielt                         | 35–55   | 28.7  | 2.0   | 2000     | verfehlt  | nein            |
|    |                                     | Flanke oder Eindringen in den Strafraum innert 8 s | 45–65   | 16.0  | 1.7   | 2000     | verfehlt  |                 |
|    |                                     | Ballverlust                                        | 20–35   | 58.8  | 2.2   | 2000     | verfehlt  |                 |
| 13 | Steilpass                           | Stürmer frei am Ball                               | 18–30   | 14.7  | 1.6   | 2000     | verfehlt  | nein            |
|    |                                     | Abseits                                            | 12–25   | 0.0   | 0.2   | 2000     | verfehlt  |                 |
|    |                                     | Abgefangen                                         | 30–45   | 85.3  | 1.6   | 2000     | verfehlt  |                 |
|    |                                     | Torhüter läuft ab                                  | 8–18    | 0.0   | 0.2   | 2000     | verfehlt  |                 |
|    |                                     | Ball im Aus                                        | 3–10    | 0.0   | 0.2   | 2000     | verfehlt  |                 |
| 14 | Positionsangriff gegen tiefen Block | Abschluss                                          | 15–28   | 20.5  | 1.8   | 2000     | bestanden | nein            |
|    |                                     | Ballverlust                                        | 35–52   | 76.6  | 1.9   | 2000     | verfehlt  |                 |
|    |                                     | Ballbesitz gehalten                                | 25–42   | 3.0   | 0.8   | 2000     | verfehlt  |                 |
| 15 | Dribbling 1 gegen 1 am Flügel       | Vorbei                                             | 32–46   | 14.7  | 1.6   | 2000     | verfehlt  | nein            |
|    |                                     | Sauberer Ballgewinn                                | 28–42   | 17.6  | 1.7   | 2000     | verfehlt  |                 |
|    |                                     | Foul                                               | 8–16    | 1.1   | 0.6   | 2000     | verfehlt  |                 |
|    |                                     | Ball im Aus oder frei                              | 8–20    | 66.6  | 2.1   | 2000     | verfehlt  |                 |
| 16 | Verlagerung über 45 m               | Kontrollierte Annahme                              | 62–80   | 3.7   | 0.9   | 2000     | verfehlt  | nein            |
|    |                                     | Abgefangen                                         | 8–20    | 26.8  | 2.0   | 2000     | verfehlt  |                 |
|    |                                     | Im Aus                                             | 8–20    | 2.1   | 0.7   | 2000     | verfehlt  |                 |
| 17 | Pressingfalle an der Seitenlinie    | Ballgewinn innert 6 s                              | 28–42   | 18.6  | 1.8   | 2000     | verfehlt  | nein            |
|    |                                     | Langer Befreiungsschlag                            | 22–36   | 13.1  | 1.5   | 2000     | verfehlt  |                 |
|    |                                     | Spielerische Lösung                                | 15–28   | 60.9  | 2.2   | 2000     | verfehlt  |                 |
|    |                                     | Foul oder Einwurf                                  | 8–20    | 6.2   | 1.1   | 2000     | verfehlt  |                 |
| 18 | Kurzer Abstoss gegen hohes Pressing | Ballgewinn im Angriffsdrittel innert 10 s          | 12–24   | 5.2   | 1.1   | 2000     | verfehlt  | nein            |
|    |                                     | Aufbau über die Mittellinie                        | 50–68   | 0.4   | 0.4   | 2000     | verfehlt  |                 |
|    |                                     | Langer Ball                                        | 15–30   | 88.6  | 1.5   | 2000     | verfehlt  |                 |
| 19 | Hohe Abwehrlinie gegen langen Ball  | Abseits                                            | 25–42   | 0.0   | 0.2   | 2000     | verfehlt  | nein            |
|    |                                     | Verteidiger oder Torhüter zuerst am Ball           | 35–50   | 98.9  | 0.6   | 2000     | verfehlt  |                 |
|    |                                     | Stürmer frei am Ball                               | 15–28   | 0.5   | 0.4   | 2000     | verfehlt  |                 |
| 20 | Letzter Mann                        | Sauberer Ballgewinn                                | 25–40   | 6.9   | 1.2   | 2000     | verfehlt  | nein            |
|    |                                     | Foul mit Roter Karte                               | 8–18    | 0.5   | 0.4   | 2000     | verfehlt  |                 |
|    |                                     | Abschluss                                          | 45–62   | 57.8  | 2.2   | 2000     | bestanden |                 |
| 21 | Luftduell nach Abschlag             | Sieg im Luftduell je Spieler                       | 44–56   | 51.0  | 2.9   | 1149     | bestanden | nein            |
|    |                                     | Foul                                               | 4–10    | 5.1   | 1.0   | 2000     | bestanden |                 |
|    |                                     | Zweiter Ball bei der Mannschaft des Siegers        | 50–65   | 34.9  | 3.5   | 742      | verfehlt  |                 |
| 22 | Rücklage in den Rückraum            | Abschluss                                          | 40–58   | 32.8  | 2.1   | 2000     | verfehlt  | nein            |
|    |                                     | Tor                                                | 10–18   | 7.4   | 1.2   | 2000     | verfehlt  |                 |
|    |                                     | Geblockt oder geklärt                              | 40–55   | 75.3  | 1.9   | 2000     | verfehlt  |                 |
| 23 | Ecke                                | Angreifer zuerst am Ball                           | 20–32   | 58.5  | 2.2   | 2000     | verfehlt  | nein            |
|    |                                     | Abschluss                                          | 16–28   | 57.2  | 2.2   | 2000     | verfehlt  |                 |
|    |                                     | Tor                                                | 2.5–4.5 | 8.2   | 1.3   | 2000     | verfehlt  |                 |
|    |                                     | Torhüter fängt oder faustet                        | 8–18    | 0.5   | 0.4   | 2000     | verfehlt  |                 |
|    |                                     | Gegner in der anderen Hälfte am Ball innert 15 s   | 3–10    | 1.8   | 0.7   | 2000     | verfehlt  |                 |
| 24 | Freistoss aus dem Halbfeld          | Angreifer zuerst am Ball                           | 18–30   | 23.3  | 1.9   | 2000     | bestanden | ja              |
|    |                                     | Abschluss                                          | 12–22   | 16.1  | 1.7   | 2000     | bestanden |                 |
|    |                                     | Tor                                                | 2–4     | 3.6   | 0.9   | 2000     | bestanden |                 |
| 25 | Einwurf im Angriffsdrittel          | Ballbesitz nach 5 s gehalten                       | 60–78   | 47.5  | 2.2   | 2000     | verfehlt  | nein            |
| 26 | Langer Abstoss                      | Eigene Mannschaft kontrolliert den zweiten Ball    | 40–55   | 55.9  | 2.2   | 2000     | verfehlt  | nein            |
| 27 | Anstoss                             | Ballbesitz nach 10 s gehalten                      | 85–100  | 51.1  | 2.2   | 2000     | verfehlt  | nein            |
|    |                                     | Regelverstoss                                      | 0       | 0.0   | 0.2   | 2000     | bestanden |                 |
| 28 | Elfmeterschiessen                   | Verwandelt                                         | 74–80   | 74.8  | 0.6   | 21437    | bestanden | ja              |
|    |                                     | Sieger steht fest                                  | 100     | 100.0 | 0.2   | 2000     | bestanden |                 |
|    |                                     | Reihenfolge und Abbruch regelgerecht               | 100     | 100.0 | 0.2   | 2000     | bestanden |                 |
| 29 | Rückpass zum Torhüter unter Druck   | Torhüter nimmt den Ball mit der Hand auf           | 0       | 0.0   | 0.2   | 2000     | bestanden | nein            |
|    |                                     | Ball sicher aus dem eigenen Drittel gespielt       | 85–100  | 36.7  | 2.1   | 2000     | verfehlt  |                 |
|    |                                     | Ballverlust im eigenen Drittel                     | 0–8     | 38.7  | 2.2   | 2000     | verfehlt  |                 |
| 30 | Laufduell über 40 m                 | Der schnellere Spieler zuerst am Ball              | 90–100  | 100.0 | 0.2   | 2000     | bestanden | ja              |
Bestanden: 3 von 30 Szenen.
Rechenzeit: 17.0 s auf 4 Kernen.
```

Bestanden sind die Szenen 24, 28 und 30. Von 95 Ausgängen liegen 26 im Korridor.

Vollsimulation gegen Schnellsimulation:

```text
Vollsimulation gegen Schnellsimulation auf denselben Paarungen (V23, ME-02)
Stand: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526 · Standardwelt F9C4DD0E26BA
Eingaben: Auslastung 700 ‰ · Anreise 150 km · Platz trocken · Aufstellung und Wechsel durch die KI nach V10

Liga EN1 «Summit Crown League» · 380 Partien der Vollsimulation · 3800 Partien der Schnellsimulation · Basisstartwert 1
| Kennzahl                  | Vollsimulation | Schnellsimulation | Unterschied | Zufallsbereich | Grenze | Urteil      |
| ------------------------- | -------------- | ----------------- | ----------- | -------------- | ------ | ----------- |
| Tore je Spiel             | 3.105          | 3.245             | +0.140      | ±0.200         | 0.050  | verfehlt    |
| Heimsiegquote in %        | 49.47          | 45.66             | −3.82       | ±5.28          | 1.00   | verfehlt    |
| Auswärtssiegquote in %    | 34.74          | 33.05             | −1.68       | ±5.02          | 1.00   | verfehlt    |
| Unentschieden in %        | 15.79          | 21.29             | +5.50       | ±3.90          | –      | ohne Grenze |
| Tore der Heimelf          | 1.811          | 1.789             | −0.022      | ±0.182         | –      | ohne Grenze |
| Schüsse je Spiel          | 26.22          | 25.96             | −0.26       | ±0.80          | –      | ohne Grenze |
| Schüsse aufs Tor je Spiel | 9.72           | 9.95              | +0.22       | ±0.41          | –      | ohne Grenze |
| Erwartete Tore je Spiel   | 2.989          | 2.977             | −0.012      | ±0.121         | –      | ohne Grenze |
| Fouls je Spiel            | 20.89          | 20.77             | −0.12       | ±0.56          | –      | ohne Grenze |
| Gelbe Karten je Spiel     | 3.36           | 3.25              | −0.11       | ±0.20          | –      | ohne Grenze |
| Rote Karten je Spiel      | 0.158          | 0.130             | −0.028      | ±0.046         | –      | ohne Grenze |
| Ecken je Spiel            | 4.90           | 4.90              | +0.00       | ±0.27          | –      | ohne Grenze |
| Abseits je Spiel          | 4.16           | 4.23              | +0.07       | ±0.28          | –      | ohne Grenze |
Verbindlich sind die ersten drei Zeilen. Bestanden: 0 von 3.
Tordifferenz je Mannschaft und Partie: Streuung voll 1.390, schnell 0.419, Zusammenhang 0.45.
Rechenzeit: Vollsimulation 1.02 Kernsekunden je Partie, Schnellsimulation 222 Kernmikrosekunden je Partie.
```

Mit 380 Partien ist der Zufallsbereich fünfmal so breit wie die Grenze. Der Nachweis nach V23 braucht 41 040 und 410 400 Partien und gehört zu Paket 4.

Wiederholungsvergleich der Prüfsummen:

```text
Prüfsummen der Vollsimulation (QS-02, V33)
Stand: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526 · Standardwelt F9C4DD0E26BA
Eingaben: Auslastung 700 ‰ · Anreise 150 km · Platz trocken · Aufstellung und Wechsel durch die KI nach V10
200 Partien der Liga EN1 ab Laborsaison 1 · Basisstartwert 1 · 52.9 s
Vergleich mit der Referenz: 200 von 200 Partien stimmen überein.
Ergebnis: gleich. Jede Partie hat dieselbe Prüfsumme.
```

Die Referenz entstand vor der Korrektur der Rückpassregel, der Vergleich lief danach. Der Gerätevergleich auf dem Mac steht aus.

Build-Vergleich, A vor und B nach der Korrektur der Rückpassregel:

```text
Build-Vergleich mit denselben Startwerten (ME-83)
A «Lauf»: Programm 30B0E583D679 · Regeldaten F6805E4E2526 · Welt F9C4DD0E26BA
B «Lauf»: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526 · Welt F9C4DD0E26BA
Eingaben: gleich.
Partien mit gleicher Prüfsumme: 380 von 380.

(21 Zielwerte: A und B gleich, Änderung «gleich»)
Szenen: A besteht 3 von 30, B besteht 3 von 30. Alle Szenenzählungen sind gleich.

Verschlechtert (in A bestanden, in B verfehlt): 0 · verbessert: 0 · in B verfehlt: 80
Urteil: B besteht nicht alle Zielwerte und Szenen. Nach ME-83 wird die Änderung so nicht übernommen. Gegenüber A verschlechtert sich nichts.
```

Build-Vergleich gegen eine Variante. B verwendet einen kopierten Datenordner, in dem `PenaltySigma` von 480 auf 700 steht (grössere Streuung des Strafstosses). Gezeigt sind die Zeilen mit Änderung:

```text
Build-Vergleich mit denselben Startwerten (ME-83)
A «Lauf»: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526 · Welt F9C4DD0E26BA
B «Lauf»: Programm 69B6F505F7C5 · Regeldaten B6953D5DE03A · Welt F9C4DD0E26BA
Eingaben: gleich.
Partien mit gleicher Prüfsumme: 310 von 380.

Zielwerte über 380 und 380 Partien:
| Kennzahl                             | Soll           | A     | B     | B − A  | Rauschen ± | A         | B         | Änderung    |
| ------------------------------------ | -------------- | ----- | ----- | ------ | ---------- | --------- | --------- | ----------- |
| Tore je Spiel                        | 2.60–3.00      | 3.11  | 3.11  | +0.00  | 0.27       | verfehlt  | verfehlt  | im Rauschen |
| Unentschieden                        | 23.0–27.0 %    | 15.8  | 15.5  | −0.3   | 5.2        | verfehlt  | verfehlt  | im Rauschen |
| Auswärtssieg                         | 28.0–33.0 %    | 34.7  | 35.0  | +0.3   | 6.8        | verfehlt  | verfehlt  | im Rauschen |
| Schüsse je Team                      | 11.00–14.00    | 13.11 | 13.16 | +0.05  | 0.55       | bestanden | bestanden | im Rauschen |
| Anteil Schüsse aufs Tor              | 32.0–38.0 %    | 37.1  | 37.0  | −0.0   | 1.3        | bestanden | bestanden | im Rauschen |
| Passquote                            | 78.0–86.0 %    | 79.0  | 79.0  | +0.0   | 0.3        | bestanden | bestanden | im Rauschen |
| Fouls je Team                        | 10.00–13.00    | 10.44 | 10.43 | −0.02  | 0.38       | bestanden | bestanden | im Rauschen |
| Gelbe Karten je Spiel                | 3.50–4.50      | 3.36  | 3.33  | −0.03  | 0.27       | verfehlt  | verfehlt  | im Rauschen |
| Ecken je Team                        | 4.50–5.50      | 2.45  | 2.44  | −0.01  | 0.18       | verfehlt  | verfehlt  | im Rauschen |
| Strafstösse je Spiel                 | 0.250–0.350    | 0.192 | 0.208 | +0.016 | 0.063      | verfehlt  | verfehlt  | im Rauschen |
| Abseits je Team                      | 1.50–2.50      | 2.08  | 2.04  | −0.04  | 0.19       | bestanden | bestanden | im Rauschen |
| Tore in der zweiten Halbzeit         | 53.0–57.0 %    | 47.5  | 48.1  | +0.6   | 4.2        | verfehlt  | verfehlt  | im Rauschen |
| Schüsse aus dem Strafraum            | 55.0–65.0 %    | 62.2  | 62.3  | +0.1   | 1.7        | bestanden | bestanden | im Rauschen |
| Erwartete Tore je Schuss             | 0.090–0.120    | 0.114 | 0.115 | +0.001 | 0.003      | bestanden | bestanden | im Rauschen |
| Tore nach Standards mit Strafstössen | 25.0–32.0 %    | 29.6  | 30.3  | +0.7   | 3.8        | bestanden | bestanden | im Rauschen |
| Verwandelte Strafstösse              | 74.0–80.0 %    | 86.3  | 77.2  | −9.1   | 12.4       | verfehlt  | bestanden | im Rauschen |
| Kopfballtore                         | 14.0–20.0 %    | 16.2  | 16.5  | +0.3   | 3.0        | bestanden | bestanden | im Rauschen |
| Laufleistung je Mannschaft           | 105.0–116.0 km | 137.1 | 137.1 | +0.0   | 0.7        | verfehlt  | verfehlt  | im Rauschen |

Szenen: A besteht 3 von 30, B besteht 2 von 30. 4 Ausgänge mit anderer Zählung:
| Nr | Szene             | Ausgang                     | Soll % | A %  | B %  | B − A | A         | B        | Änderung |
| -- | ----------------- | --------------------------- | ------ | ---- | ---- | ----- | --------- | -------- | -------- |
| 1  | Strafstoss        | Tor                         | 74–80  | 75.8 | 65.3 | −10.5 | bestanden | verfehlt | deutlich |
| 1  | Strafstoss        | Torhüter wehrt ab           | 13–20  | 20.4 | 23.5 | +3.1  | verfehlt  | verfehlt | deutlich |
| 1  | Strafstoss        | Pfosten, Latte oder daneben | 4–9    | 3.6  | 10.8 | +7.3  | verfehlt  | verfehlt | deutlich |
| 28 | Elfmeterschiessen | Verwandelt                  | 74–80  | 74.8 | 63.8 | −11.0 | bestanden | verfehlt | deutlich |

Verschlechtert (in A bestanden, in B verfehlt): 2 · verbessert: 1 · in B verfehlt: 81
Urteil: B besteht nicht alle Zielwerte und Szenen. Nach ME-83 wird die Änderung so nicht übernommen.
```

Der Vergleich findet die 70 Partien mit geänderter Prüfsumme, die beiden verschlechterten Szenen und den verbesserten Zielwert.

Stärkekurve mit 100 statt 2 000 Partien je Stufe:

```text
Stärkekurve (V19): Kader aus dem Profilgenerator, 4-4-2, ausgewogen, Stärken symmetrisch um 110
Stand: Programm 69B6F505F7C5 · Regeldaten F6805E4E2526 · Standardwelt F9C4DD0E26BA
Eingaben: Auslastung 700 ‰ · Anreise 150 km · Platz trocken · Aufstellung und Wechsel durch die KI nach V10
100 Partien je Stufe, je zur Hälfte mit getauschtem Heimrecht · Basisstartwert 1

| Abstand | Stärken   | Partien | Sieg % | ±95 % | Remis % | Niederlage % | Tore  | Gegentore |
| ------- | --------- | ------- | ------ | ----- | ------- | ------------ | ----- | --------- |
| 0       | 110 / 110 | 100     | 29.0   | 9.5   | 32.0    | 39.0         | 0.93  | 1.08      |
| 10      | 115 / 105 | 100     | 52.0   | 9.7   | 28.0    | 20.0         | 1.33  | 0.57      |
| 20      | 120 / 100 | 100     | 78.0   | 9.1   | 13.0    | 9.0          | 2.19  | 0.39      |
| 30      | 125 / 95  | 100     | 68.0   | 9.7   | 25.0    | 7.0          | 1.94  | 0.42      |
| 40      | 130 / 90  | 100     | 91.0   | 7.2   | 6.0     | 3.0          | 2.86  | 0.23      |
| 60      | 140 / 80  | 100     | 95.0   | 6.2   | 5.0     | 0.0          | 4.32  | 0.13      |
| 80      | 150 / 70  | 100     | 100.0  | 3.7   | 0.0     | 0.0          | 7.47  | 0.10      |
| 100     | 160 / 60  | 100     | 100.0  | 3.7   | 0.0     | 0.0          | 8.63  | 0.04      |
| 120     | 170 / 50  | 100     | 100.0  | 3.7   | 0.0     | 0.0          | 11.28 | 0.01      |

| Messregel nach V19                                                                                     | Ist                    | Urteil    |
| ------------------------------------------------------------------------------------------------------ | ---------------------- | --------- |
| Stetig steigend: Die Siegquote sinkt von Stufe zu Stufe nie um mehr als 2 Prozentpunkte                | grösster Rückgang 10.0 | verfehlt  |
| Ohne Sprünge: Sie steigt zwischen zwei Stufen nie um mehr als 15 Prozentpunkte                         | grösster Anstieg 26.0  | verfehlt  |
| Keine Obergrenze unter 90 %: Bei 120 Punkten gewinnt die stärkere Mannschaft mindestens 90 %           | 100.0 %                | bestanden |
| Fairness bei Gleichstand: Bei 0 Punkten unterscheiden sich die Siegquoten um höchstens 3 Prozentpunkte | Unterschied 10.0       | verfehlt  |
Rechenzeit: 214.1 s.
```

Mit 100 Partien schwankt jede Stufe um rund 10 Prozentpunkte. Die Messregeln «stetig» und «Fairness» lassen sich so nicht beurteilen. Der Sprung von 26 Punkten zwischen 10 und 20 Punkten Unterschied und die Torverhältnisse ab 60 Punkten (4,32:0,13 bis 11,28:0,01) liegen ausserhalb des Zufalls. Der Lauf mit 2 000 Partien je Stufe gehört zu Paket 4.

**Sichtprüfung des Debuggers.** Zwei Dateien des Kandidaten sind in Chromium geöffnet und geprüft: Szene 9 mit 50 Rechenschritten (39 KB) und 40 Sekunden der Partie Chalkleigh Ironwings gegen Ravenbay Ironwings ab Minute 30 mit 800 Rechenschritten (600 KB). Die Seite meldet keinen Skriptfehler. Sichtbar sind Spielfeld, Ball und 22 Spieler mit Blickrichtung, der Sichtkegel des gewählten Spielers, die Optionslinien mit Nutzen und der gewählten Option in Grün, Laufziele, Deckungslinien, beide Abseitslinien, die Angaben zum gewählten Spieler und die Optionstabelle der letzten Entscheidung (im geprüften Bild 18 Optionen bei 2,25 s). 53 der 800 Schritte tragen bewertete Optionen. Die Sichtprüfung von 200 Szenen durch den Projektinhaber nach V24 gehört zu Paket 4.

**Rechenzeit.** Vollsimulation 1,04 Kernsekunden je Partie, eine Laborsaison in 98 s auf vier Kernen. Schnellsimulation 222 Kernmikrosekunden je Partie. 30 Szenen mit je 2 000 Läufen in 17 s. 200 Prüfsummen in 53 s. Die 10 260 Partien der Abnahme brauchen auf dieser Maschine rund 45 Minuten.

**Was das Labor an der Engine zeigt.** Die Werte sind Befunde des Kandidaten und Hindernisse für Paket 4. Eingestellt ist in diesem Schritt nichts.

- Formation und Stärke wirken sprunghaft. Die drei Mannschaften im 5-4-1 kommen auf 1,9 bis 3,3 Schüsse und 0,18 bis 0,45 Tore je Partie. Mannschaft 181 erzielt im 4-3-3 mit hohem Pressing 29,4 Schüsse und 3,42:0,42 Tore, die stärkste Mannschaft 187 im 4-4-2 holt 1,42 Punkte je Spiel. Ab 80 Punkten Unterschied gewinnt der stärkere Kader jede Partie mit 7 bis 11 Toren.
- Der Ball geht zu leicht verloren. Nach dem Anstoss hält die Mannschaft den Ball nach 10 s nur in 51 % der Läufe (Szene 27), im Positionsangriff verliert sie ihn in 77 % (14), der Konter in Überzahl endet zu 77 und 83 % beim Verteidiger (9, 10), der Rückpass unter Druck zu 39 % mit Ballverlust im eigenen Drittel (29), die Verlagerung kommt in 4 % kontrolliert an (16).
- Abseits entsteht in den Szenen 13 und 19 nie, in der Liga liegt es mit 2,08 je Mannschaft im Korridor. Ob Aufbau oder Abwehrverhalten die Ursache ist, klärt Paket 4 mit dem Debugger.
- Schüsse aus 20 m erreichen das Tor nicht: 65 % geblockt, keine Parade, kein Tor (Szene 4). Im Eins-gegen-eins fallen 11 % statt 30 bis 42 % Tore, ein Drittel der Schüsse geht daneben (2).
- Ecken sind zu selten und zu gefährlich: 2,45 je Mannschaft statt 4,5 bis 5,5, aber 58,5 % erste Bälle der Angreifer und 8,2 % Tore je Ecke (Szene 23). Der Torhüter fängt oder faustet 0,5 % der Ecken und 3,9 % der Flanken.
- Unentschieden 15,8 % statt 23 bis 27 %, Tore in der zweiten Halbzeit 47,5 % statt 53 bis 57 %, Laufleistung 137 km statt 105 bis 116 km.
- Strafstösse: In der Liga werden 86,3 % verwandelt (73 Strafstösse, ±7,9), mit Referenzspielern 75,8 %. Der Torhüter wehrt dort 20,4 % ab, 3,6 % gehen daneben.

**Grenzen und Offenes im Labor.**

- Der Gerätevergleich nach QS-02 und V33 braucht den Mac: `bash scripts/lab.sh pruefsummen` auf dem Stand dieses Zweigs. Unter Linux ist nur die Wiederholung belegt.
- Die Welt hängt von der Unicode-Zerlegung der Laufzeit ab. .NET unter Linux und der Unity-Editor auf dem Mac ergaben in Paket 2 dieselbe Welt. Für die gebaute App (IL2CPP) fehlt dieser Nachweis. Er gehört zum Mac-Build.
- Nicht gebaut sind die Messwerkzeuge für Attributwirkung (V20), Taktikwirkung (V21), Übertaktik-Suche (V22), die Stichprobe von 200 Szenen mit den automatischen Prüfern (V24) und die Angriffsmuster (V26). Sie gehören zum Abnahmeprotokoll von Paket 4. Attrappen dafür gibt es nicht.
- Nicht gerechnet sind die 15 weiteren Ligen (`masse --liga alle`), die 27 Laborsaisons der Abnahmeliga, die Stärkekurve mit 2 000 Partien je Stufe und der Vergleich beider Simulationen im Umfang von V23.
- Die Bühne erkennt Ballberührungen an der letzten Berührung je Rechenschritt. Berühren zwei Spieler den Ball im selben Schritt, sieht sie nur den zweiten. Betroffen sind die Ausgänge «zuerst am Ball». Die Rückpassprüfung der Szene 29 liest darum die Ereignisse.
- Die Szenenkorridore sind eigene Festlegungen (Kennzeichnung E in V25). Kein Korridor ist an die Engine angepasst.
- Szene 23 unterscheidet kurz ausgeführte Ecken nicht. In 50 geprüften Läufen kam keine vor.
- Der Build-Vergleich lehnt vor der ersten Abnahme jeden Stand ab, weil der Kandidat nicht alle Zielwerte besteht. Bis dahin zählt die Zeile «verschlechtert».

### Schritt 3.10 · Stand von Paket 3

Paket 3 ist gebaut und unter Linux geprüft. Es umfasst 27 Quelldateien der Engine mit 6 932 Zeilen unter `Assets/FootballLegacy/Simulation/Match/`, die Regeldaten `Match.txt` und `Tactics.txt`, den Rechenkern der Schnellsimulation und das Labor mit 15 Quelldateien und 2 900 Zeilen. Die Zahl der Testfälle stieg in Paket 3 von 178 auf 530. Abgenommen ist das Paket nicht: Der Lauf auf dem Mac fehlt. Über die Freigabe des Builds entscheidet Paket 4.

| Abnahmepunkt aus dem [Plan](PLAN-E1.md#labor) | Stand | Nachweis |
| --- | --- | --- |
| Engine und Labor kompilieren | Erfüllt unter Linux mit .NET. Unity hat den Code von Paket 3 noch nicht kompiliert | `bash scripts/test.sh` vom 19. Dezember 2026: 530 von 530 in 2,33 Minuten |
| Jede Regel besitzt einen aussagekräftigen Test | Erfüllt für alle gebauten Regeln | Abschnitte 3.1 bis 3.9 |
| Tatsächliche Szenenverteilungen | Liegen vor. 3 von 30 Szenen bestehen | Abschnitt 3.9 |
| Wiederholungsvergleich | Erfüllt. 200 von 200 Partien mit gleicher Prüfsumme | Abschnitt 3.9 |
| Gerätevergleich | Offen. Er braucht den Mac | – |
| Sichtprüfung des Debuggers | In Chromium unter Linux erfolgt. Der Blick des Projektinhabers auf dem Mac steht aus | Abschnitt 3.9 |
| Massensimulationsbericht | Liegt vor. 10 von 21 Zielwerten in einer Laborsaison | Abschnitt 3.9 |
| Build-Vergleich | Liegt vor, an zwei Standpaaren gezeigt | Abschnitt 3.9 |

**Ausstehender Lauf auf dem Mac.** Die beiden übermittelten Ausgaben vom 18. Dezember 2026 sind derselbe Lauf im Ordner `myFM27-main`. Er prüfte den Zweig `main` mit 135 Tests und der früheren Weltprüfsumme `252BCFF2…`. Paket 3 liegt auf dem Zweig `claude/determined-lovelace-vm84w9`. Für den Nachweis muss dieser Zweig auf dem Mac liegen, als ZIP des Zweigs in einem eigenen Ordner oder nach einer Zusammenführung mit `main`. Zwei Befehle genügen.

```bash
bash scripts/build-mac.command --test
```

```bash
bash scripts/lab.sh pruefsummen
```

Erwartet sind 530 bestandene .NET-Tests, 6 bestandene Unity-Tests, die Standardwelt `F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F` in .NET und Unity und die Zeile «200 von 200 Partien stimmen überein». Weicht eine Prüfsumme ab, nennt das Labor die Partie. Dann ist der Determinismus zwischen den Geräten verletzt und zuerst zu klären.

**Hindernisse für Paket 4.** Der Kandidat besteht die Abnahme nach Kapitel 11.9 und 27 so nicht. Die Befunde stehen im Abschnitt 3.9 unter «Was das Labor an der Engine zeigt». Die beiden Hauptmängel sind die sprunghafte Wirkung von Stärke und Formation und die zu häufigen Ballverluste. Sie berühren V19, V22, fast alle Szenen und die Eichung der Schnellsimulation. Für die Abnahme fehlen ausserdem die Messwerkzeuge zu V20, V21, V22, V24 und V26. Wo die Korrektur der Engine eingeordnet wird, ist als [F14](PLAN-E1.md#engine-vor-den-paketen-3-und-4) offen.

## Stand der Arbeitspakete

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | Abgenommen | Keiner |
| 2 Simulationskern | Abgenommen zum Quellstand `e0597e6`. Härtung und Startwelt nach F13 nur unter Linux geprüft | Mac- und Unity-Lauf auf dem Entwicklungszweig mit der neuen Weltprüfsumme. Der Lauf vom 18. Dezember prüfte `main` |
| 3 Match-Engine und Labor | Gebaut am 19. Dezember 2026, unter Linux geprüft. Nicht abgenommen | Mac- und Unity-Lauf auf dem Entwicklungszweig: 530 Tests, Weltprüfsumme und Gerätevergleich über 200 Partien |
| 4 Engine-Abnahme | Offen, nicht begonnen. Der Kandidat aus Paket 3 besteht die Zielwerte nicht | Korrektur der Engine nach F14, Messwerkzeuge zu V20, V21, V22, V24 und V26, mindestens 10 000 Partien, Vergleich beider Simulationen, alle Grenzwerte und Sichtprüfung von 200 Szenen |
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
- **Engine-Kandidat.** Die Vollsimulation verfehlt in einer Laborsaison 11 von 21 Zielwerten und 27 von 30 Szenen. Hauptmängel sind die sprunghafte Wirkung von Stärke und Formation und zu häufige Ballverluste. Die Schnellsimulation ist an diesem Stand geeicht und muss nach der Korrektur neu geeicht werden. Die Befunde stehen im Abschnitt [Labor](#schritt-39--labor). ME-07 sperrt die Pakete 5 bis 11 bis zur bestandenen Abnahme.
- **Mac-Lauf für Paket 3.** Unity hat den Code der Match-Engine noch nicht kompiliert. Der Gerätevergleich über 200 Partien fehlt. Die Welt hängt von der Unicode-Zerlegung der Laufzeit ab, für die gebaute App fehlt dieser Nachweis.
- **Eigene Zielwerte.** Die Bezugstabelle der erwarteten Tore und fast alle Szenenkorridore im [Messprotokoll](VORSCHLAG-ENGINE-E1.md) sind eigene Festlegungen ohne Datengrundlage (Kennzeichnung E). Erweist sich ein Wert in der ersten vollständigen Messung als unhaltbar, folgt ein begründeter Änderungsantrag. Die Ziele werden nicht still an die Engine angepasst.
- **Startwelt nach F13.** Der Mac- und Unity-Lauf steht aus. Spielstände der früheren Standardwelt werden beim Laden abgelehnt, eine Migration gibt es nicht. Zwölf Vereine haben ihren Rivalen in der anderen Liga. Für die Spitznamen fehlt ein datengestützter Abgleich mit realen Vereinen. Die Einzelheiten stehen im Abschnitt [Startwelt nach F13](#startwelt-nach-f13).
- **Sitzung.** Eine Abfrage wartet, solange ein Befehl läuft. Lange Abläufe wie der Tagesfortschritt müssen in Paket 6 in kurze Befehle zerlegt werden oder eine entkoppelte Ansicht erhalten, damit der Hauptthread frei bleibt.
- **Spielstand.** Nach einem harten Absturz während des Speicherns bleibt die temporäre Datei im Zielordner liegen. Ein Aufräumen ist noch nicht gebaut. Der Austausch eines bestehenden Spielstands ist auf dem Mac mit .NET geprüft, unter Unity nur das erste Speichern.
- **F12** betrifft die Testumgebung. Der aktuelle Arbeitsbereich läuft unter Linux x86_64 und hat keinen direkten Zugriff auf den vorgesehenen Mac. Die Unity-CLI meldet hier keinen installierten Editor. Das Mac-Werkzeug `hdiutil` fehlt. Für QS-05 fehlt weiterhin das Referenzgerät mit 8 GB RAM.

Das .NET SDK 8.0.428, die NuGet-Testabhängigkeiten, ShellCheck und die Unity-CLI 1.3.0 lagen im ignorierten Verzeichnis `.local-tools/` des früheren Arbeitsbereichs. Der Arbeitsbereich vom 18. Dezember 2026 ist ein neuer Linux-Container ohne dieses Verzeichnis. Dort stammt das .NET SDK 8.0.134 aus dem Ubuntu-Paketarchiv. Unity-CLI und ShellCheck wurden dort nicht verwendet. In der Linux-Umgebung wurden keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
