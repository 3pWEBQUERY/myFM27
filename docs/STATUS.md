# Football Legacy – Status E1 «Spielbarer Kern»

**Paket 4 bleibt gesperrt. Der Entwicklungsstand 4CJ liegt auf `e1/paket-4-abnahme`.** Der unveränderte Ausgangsstand liegt auf `e1/paket-3-kandidat`. Paket 2 ist der letzte abgenommene Stand. ME-07 und ME-83 sperren die Übernahme.

## Erledigt

- Die hochgeladene Fassung «Football Legacy – PRD Mac (Gesamtumfang).md» vom 15. Dezember 2026 wurde unverändert als [PRD.md](PRD.md) abgelegt. Alle 30 Kapitel einschliesslich Anhang wurden gelesen.
- Der [Plan für E1](PLAN-E1.md) ordnet die Anforderungen elf Paketen zu und nennt die jeweiligen Abnahmekriterien.
- [CLAUDE.md](../CLAUDE.md) enthält die Projektregeln und die geplante Ordnerstruktur. Das lokale Git-Repository liegt in `Football-Legacy/`. Es wurde kein bestehender Projektordner vorgefunden.

## Bestätigte Entscheide

- **ME-17** ist seit dem 19. Dezember 2026 für 4CE freigegeben. Gemeinsame Einsätze, Teamwork und Vertrautheit mit der Formation dürfen Laufwege, Doppelpässe und Übergaben verbessern. F3 bleibt unverändert.

- **ME-19 und Teile von ME-18** sind für Paket 4 freigegeben. Ab 4BQ kommen Überzahl, Seitenwechsel und Tempowechsel hinzu. Weitere Änderungen zur Verwaltung von Führungen oder zum Risiko bei Rückstand bleiben E2. Das Musterkriterium gilt weiterhin für jede volle Mannschaftssaison.

- **F1** ist geklärt. Der Rechenkern der Schnellsimulation entsteht in Paket 3 für den vollständigen Vergleich in Paket 4. Paket 5 integriert ihn für fremde Partien. ME-07 gilt weiterhin.
- **F2** ist geklärt. E1 liefert eine interne, unsignierte .dmg ohne Notarisierung. Die automatische lokale Signatur der App durch Unity ist ausdrücklich erlaubt.
- **F4** ist geklärt. Die mittlere Welt hat 80 000 Personen und je Liga 12–24 Vereine. Jeder Verein hat 25 Profis und 20 Reservespieler. Die Wertebereiche beider Ligastufen überlappen sich. Als Grundlage für die interne Ausschlussliste sind öffentliche Fussballdaten und kuratierte Ergänzungen bestätigt. Nur die Prüfsummen der Sperreinträge kommen ins Spiel.
- **F12** ist teilweise geklärt. Der Mac des Projektinhabers hat 16 GB RAM. Unity 6000.7.0f1 ist dort einsatzbereit. Die Testumgebung für QS-05 bleibt offen.

- **F3, F5, F6 und F7** sind geklärt. Siehe [Prüfverfahren](MESSPROTOKOLL-E1.md) und [30 Ausgangslagen](SZENEN-E1.md). Auch fremde Partien benötigen den physischen Torlinienübertritt und alle Einzelereignisse.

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

## Paket 3 · Match-Engine und Labor

**Kandidat für ME-01 bis ME-05, ME-07, ME-10 bis ME-16, ME-20 bis ME-22, ME-24 bis ME-27, ME-29 bis ME-33, ME-40 bis ME-42, ME-50, ME-52, ME-63, ME-71 und ME-73.** Der [Kern](../Assets/FootballLegacy/Simulation/Match/) berechnet 22 Spieler und den Ball alle 50 ms in ganzzahligen Millimetern. Jedes Tor setzt den vollständigen Linienübertritt voraus. Die Wirkung der Attribute ist für [Entscheidungen](ATTRIBUTE-ENTSCHEIDUNG.md), [Bewegung](ATTRIBUTE-BEWEGUNG.md) und [Ballabgabe](ATTRIBUTE-BALL.md) dokumentiert. Die Aufzeichnung enthält Startbedingungen und Befehle. Ein Prüflauf vergleicht den wiederhergestellten Verlauf. Der Trainer erteilt seine Anweisungen über dieselben Regeln. QS-09 prüft gleiche Verläufe bis zur ersten Anweisung.

**DAT-01, DAT-02 und SPI-17.** Spielereignisse, Laufwege und Einzelstatistiken einschliesslich Noten sind für beide Modi verfügbar. Die Auswertung umfasst Schussqualität, erwartete Tore, Passlängen, progressive Pässe und hohe Ballgewinne. Sperren liefern die betroffenen Personen-IDs. Saisonübergreifende Daten und die Anwendung von Sperren auf spätere Spieltage folgen im Saisonbetrieb.

**ME-80, ME-81 und ME-83.** Das [Labor](../tools/MatchLab/README.md) misst Partien ohne Anzeige, prüft 30 feste Szenen, vergleicht Builds mit identischen Eingaben und erstellt Berichte in Markdown und JSON. Im Schnelllauf werden Rechenschritte gebündelt. Die Berechnung überspringt keine Physik und keine Ereignisse. Der Geschwindigkeitsgewinn im späteren Hintergrundbetrieb ist noch ungemessen.

Der erste Entwicklungslauf A ergab 24 von 30 Szenen im Zielbereich, 13,33 Tore und 9,67 rote Karten je Partie. Nach Korrekturen an Ballkontakten, Zweikämpfen und Torhüterentscheidungen erreichte der Zwischenstand K alle Szenenkorridore bei je 100 Startwerten. 51 Attributtests mit +5 Punkten und neun Anweisungen zeigten bei je 100 Messpaaren die erwartete Wirkung. Der Linux-Gesamtlauf ergab 469 von 469 Tests in 20,8202 Sekunden. Bei je zwölf Partien ab Startwert 42 waren Voll- und Schnelllauf identisch. 10,75 Tore pro Spiel und 56,63 % Passquote verfehlten die Ziele deutlich.

**Letzter Stand der Simulation.** Die Vorbereitung auf reguläre Spielfortsetzungen zählt jetzt zur normalen Spielzeit. Die Engine misst die zusätzliche Zeit für Wechsel, Torjubel und Verzögerungen und berücksichtigt sie in der Nachspielzeit. Beim Freistoss haben Verteidiger eigene Positionen mit dem nötigen Abstand zum Ball. Bei Ballbesitz der eigenen Mannschaft bietet sich der Torhüter seitlich an. Tests prüfen auch die Abstände beim Anstoss, den Pass zum zurücklaufenden Torhüter und die Ballannahme ohne Gegnerdruck.

Auszug aus `bash scripts/test.sh` unter Linux x86_64 mit .NET 8.0.428 im Release-Modus

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111590 Schritte · 28210 Ereignisse · 3:0 · E7313EF7EC22443D0A368914B561A47DCB1DBBF905CA2E8342F40A4C0FA18B55
Test Run Successful.
Total tests: 478
     Passed: 478
 Total time: 22.2254 Seconds
```

**Laborserie mit dem aktuellen Kandidaten.** Beide Modi spielten dieselben 132 Begegnungen der ersten Schweizer Liga mit den Startwerten ab 42 und drei parallelen Aufgaben. Zusammen benötigten sie 23 322 ms. Diese Serie ist eine Entwicklungsmessung. Sie ersetzt weder den späteren Saisonbetrieb noch die Abnahme. Im gesonderten Build-Vergleich änderten sich alle zwölf Verläufe gegenüber A bei identischen Eingaben. Der letzte Kandidat erzielte dabei 7,00 Tore je Spiel. Für beide Builds bleibt die Übernahme gesperrt.

| Messung in der Laborserie | Ergebnis |
| --- | --- |
| Voll- und Schnelllauf | Je 835 Tore, 60 Heimsiege, 32 Unentschieden, 40 Auswärtssiege. 0 von 132 abweichende Verläufe |
| Szenen | 30 von 30 im vorab festgelegten Korridor bei je 100 Starts, 792 ms |
| Wirkungen | 51 von 51 Attributen und 9 von 9 Anweisungen mit je 100 Paaren bestanden. Sachfremde Abweichung in den Kontrollen 0 |
| Unter anderem im Ziel | Heimsiege 45,45 %, Unentschieden 24,24 %, Auswärtssiege 30,30 %, 64,32 % Schüsse aus dem Strafraum, 0,117585 erwartete Tore je Schuss, 106,04 km je Team |
| Verfehlt | 6,33 Tore je Spiel, 19,14 Schüsse je Team, 43,00 % Schüsse aufs Tor, 56,40 % Passquote, 8,82 Fouls, 3,27 Ecken und 0,36 Abseits je Team |
| Ebenfalls verfehlt | Je Spiel 2,39 gelbe und 0,258 rote Karten sowie 0,54 Strafstösse. 0 % torlose Spiele, 48,74 % Tore nach der Pause, 13,65 % Standardtore, 84,51 % verwandelte Strafstösse und 5,75 % Kopfballtore |
| Angriffsmuster | Alle zwölf Teams über 15 %. Höchster Anteil 25 von 67 Toren, also 37,31 % bei Verein 5 |
| Freigabe | 44 von 70 Berichtszeilen erfüllt. Das Labor meldet wie vorgesehen Exitcode 2 |

Die [Laboranleitung](../tools/MatchLab/README.md) beschreibt die Auswertung. Zur Wiederholung im Projektordner nach dem Release-Build mit einem neuen Ausgabeordner und verfügbarem .NET 8

```bash
dotnet tools/MatchLab/bin/Release/net8.0/FootballLegacy.MatchLab.dll run Build/Labor/Serie 42 132 100 3
dotnet tools/MatchLab/bin/Release/net8.0/FootballLegacy.MatchLab.dll effects Build/Labor/Serie 100
```

**ME-82 und QS-02.** Das [Editorfenster](../Assets/FootballLegacy/Editor/MatchLab/) zeigt Sichtfeld, bewertete Optionen, Laufziele, Deckung und Abseitslinien. Es unterstützt alle 30 Szenen, die Vereinswahl und den Sprung zu einem Prüfschritt. Der separate Test der Wiedergabesteuerung ohne Unity durchlief alle 30 Szenen mit 3 380 Schritten, verglich Einzelschritt und Zeitraffer und stoppte beim Sprung auf Schritt 1 501. Die Referenzpartie endete bei Schritt 111 590 mit 3 zu 0. Sechs Rückennummern änderten sich durch Wechsel. Die statische Prüfung ergab 41 eindeutige UXML-Namen, 73 deutsche Sprachschlüssel und keine C#-Syntaxfehler. Die Unity-CLI meldete bei 233 Dateien null Fehler und null Warnungen. ShellCheck und Bash-Syntaxprüfung bestanden.

Vier neue EditMode-Tests ergänzen die sechs bestehenden Mac-Tests. Die [Anleitung für den Mac](../README.md) beschreibt den Aufruf von `bash scripts/build-mac.command --test` und die Sichtprüfung im Menü «Football Legacy → ME-82». Der Lauf erzeugt keine .app, .dmg oder Signatur. Die gemeinsame Prüfsumme steht in [MatchReference.txt](../Assets/StreamingAssets/FootballLegacy/MatchReference.txt). Die Simulation mischt die Positionen, Geschwindigkeiten, Ausrichtungen, Bewegungsziele, Aktionen, Ballwerte und den Generatorzustand aller Schritte in vier fortlaufende 64-Bit-Werte und bildet über diese Werte und die vollständige Ereignisliste SHA-256.

**Mac-Prüflauf für Paket 3.** Die übermittelte Ausgabe zu `Simulation_net8.0_20261216100634.trx` bestätigt auf Apple Silicon mit macOS 26.6.2 und Unity 6000.7.0f1 alle 478 .NET- und zehn EditMode-Tests. Zusammen mit der Einrichtung dauerte der Lauf 66 Sekunden. Die 478 Testnamen einschliesslich aller 30 Szenen stimmen mit dem Linux-Lauf überein. QS-02 ist für die Referenzpartie belegt. Linux .NET, Mac .NET und Unity auf dem Mac lieferten denselben Verlauf und dieselbe Standardwelt.

```text
Partie 42 · 111590 Schritte · 28210 Ereignisse · 3:0 · E7313EF7EC22443D0A368914B561A47DCB1DBBF905CA2E8342F40A4C0FA18B55
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 478
     Bestanden: 478
 Gesamtzeit: 8.8332 Sekunden
Unity EditMode · Passed · 10 bestanden · 0 nicht bestanden
Match Unity · Startwert 42 · 3:0 · 402 ms · Verlauf E7313EF7EC22443D0A368914B561A47DCB1DBBF905CA2E8342F40A4C0FA18B55
```

**Sichtprüfung auf dem Mac · ME-82.** Der Screenshot zeigt das geöffnete «Match-Labor» mit 22 Spielern, Ball, Sichtfeld, Laufzielen, Deckung und Abseitslinien. Szene 02 «Ecke von links» mit Startwert 1 endet nach 8 Sekunden bei Schritt 160 mit 0:0. Der gewählte Spieler Heim Nr. 6 (ID 18) hat in diesem Schritt keine bewerteten Ballaktionen.

**Abgleich mit der Simulation.** Die Wiedergabe unter Linux bestätigt Spielstand, Schritt, Ballposition (66,5 / 37,2 m), Ballhöhe (0,11 m), Abseitslinien (97,2 und 46,0 m) sowie Position, Laufziel und Sichtwinkel (220°) von Heim Nr. 6. «Am Ball» wählt Gast Nr. 10 aus. Die Wiedergabe liefert für ihn acht bewertete Optionen, darunter «Pass in den Fuss» mit 64 und «Dribbling» mit 60 Punkten. Im Screenshot ist noch Heim Nr. 6 ausgewählt.

**Noch offen.** Der direkte [Terminalstart](../README.md#2d-debugger-im-unity-editor) ist anhand des Bildes nicht überprüfbar. Die statistische Abnahme mit mindestens 10 000 Spielen, die Taktiksuche und 200 menschliche Sichtproben je Build gehören zu Paket 4. Die Sichtprüfung des Debuggerfensters zählt separat.

## Paket 4 · Abnahme der Match-Engine

### Erste Prüfrunde vom 16. Dezember 2026 · gesperrt

**ME-07, ME-80 bis ME-83, QS-01 bis QS-03.** Die [Auswertung](Abnahme-E1/README.md) enthält die [Basis](Abnahme-E1/Basis.md), den [Kandidaten](Abnahme-E1/Kandidat.md) und den [Vergleich](Abnahme-E1/Vergleich.md). Die Basis erreicht 52/73 Prüfzeilen. Der Kandidat erreicht 66/73. Er verfehlt sechs Ziele. Die Sichtprüfung bleibt offen. Die Kriterien wurden weder gelockert noch über Builds gemittelt. Beide Stände bleiben auf den Prüfzweigen.

**Bestätigt.** Je Build 10 032 Ligaspiele in beiden Modi, 76 volle Serien, 500 weitere Stärkespiele, 30/30 Szenen mit insgesamt 3 000 Durchgängen, je 100 Messpaare für 51 Attribute und neun Anweisungen, 2 700 Taktikspiele und 100 zusätzliche Pressingpaare. Alle 10 032 Spielpaare je Build lieferten identische Verläufe und Resultate. Die unabhängige Nachrechnung aus den Rohdaten bestätigt die Matchstatistik. Die technische Wiedergabe erreichte je 200 vorab bestimmte Zielschritte. Die Zeile «10032/10032 Vollverläufe abweichend» im Protokoll vergleicht die neue Engine mit der bisherigen Version.

**Bekannte Mängel.** Der Kandidat verfehlt die Bereiche für Heimsiege (35,61 %), Remis (34,07 %), Passquote (76,12 %), Ecken (4,07 je Team) und die höchste Stärkeklasse (86,63 %). 628 von 912 Team-Saisons überschreiten bei mindestens einem Angriffsmuster 15 %. Die neun reproduzierten Tore des häufigsten Musters in der auffälligsten Team-Saison stehen in der [Anleitung für den Debugger](Abnahme-E1/README.md#angriffsmuster-reproduzieren).

**Offen.** Die menschliche Beurteilung der 200 Stellen pro Build, der neue Vergleich mit Unity auf dem Mac sowie der zeitgesteuerte Lauf auf dem Mac fehlen. Die manuell ausgelöste Linux-Prüfung endete regulär gesperrt mit Exit 2. Vor dem nächsten Abnahmeversuch sind die Ursachen der Grenzverletzungen zu korrigieren. Paket 5 wurde nicht begonnen.

```text
Bericht/report.md · 10032 Partien je Modus · 66/73 Kriterien erfüllt · gesperrt.
Build/Paket-4/Vergleich/comparison.md · 10032/10032 Vollverläufe abweichend · gesperrt.
Nacht · gesperrt · siehe Bericht/report.md · 2183 s
```

### Labor und Prüfplan

**QS-03.** [Nachtlauf und Zeitvorlage](NACHTLAUF.md) sind im Projekt verfügbar. Der Prüfplan beginnt bei Startwert 42 und umfasst 10 032 Ligaspiele je Modus, 30 Szenen mit je 100 Versuchen, die Stärkekurve, Wirkungsmessungen und die Suche über 27 Taktiken. Die macOS-Vorlage verwendet 03.30 Uhr Ortszeit. Kein Dienst wurde installiert oder aktiviert. Der automatisch gestartete Lauf auf dem Mac steht aus.

Der Diagnoselauf unter Linux mit dem unveränderten Ausgangsstand dauerte 69 Sekunden. Bash und ShellCheck meldeten keine Fehler. Eine Partie je Modus, je 100 Messpaare pro Merkmal und 200 noch offene Sichtproben ergaben wie vorgesehen Exit 2. Beim Wechsel der Daten und beim Import einer leeren Sichtprüfung brach das Labor mit Exit 1 ab.

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
     Passed: 478
 Total time: 51.0564 Seconds
Diagnose · Prüfsummen gültig, Wirkungstests vorhanden, 200 Sichtproben offen, Exit 2
```

### Neuer Prüfkandidat · noch ohne Freigabe

**ME-10 bis ME-16, ME-21, ME-22, ME-24 bis ME-26, ME-31 bis ME-33, ME-40 bis ME-42 und ME-52.** Die Spieler beachten beim Anspiel Sichtkontakt, den Bremsweg des Empfängers, den Zeitpunkt des Abspiels und die Stellung von Gegnern im Passweg. Die Ballannahme berücksichtigt den Anlauf, den Druck und die Zeit für das Ausstrecken des Beins. Schusswinkel, Körperdrehung und Reichweite wirken auf die Ausführung. Der Torhüter lenkt Abpraller von der Linie weg. Die Zweikampfentscheidung berücksichtigt unter anderem das Kontakttempo, den eigenen Strafraum und frühere Verwarnungen. Torergebnisse bleiben von der Ballbewegung abhängig. Der Stand liegt ausschliesslich auf dem Prüfzweig.

**ME-80 und ME-83.** Das Labor lehnt abweichende Stichprobengrössen im Vergleich ab und prüft vor dem Import der Sichtprüfung den Build und die Daten. Die [zusätzliche Pressingprüfung](MESSPROTOKOLL-E1.md#ergänzende-pressingprüfung-in-paket-4) misst die Höhe der Ballgewinne, das gegnerische Abseits und den Raum hinter der Abwehr. Alle bisherigen Kriterien bleiben erhalten.

**QS-01 und QS-02.** Die Vorprüfung mit festem Zeitabstand für den Schulterblick scheiterte bei `PlusFiveChangesTheRelatedDecisionMetric(Vision)`. Der Zeitpunkt hängt wieder von der Übersicht ab. Für den neuen Verlauf wurden zwei frische Partien im Einzel- und Schnelllauf mit Startwert 42 verglichen. Sie lieferten 111 390 identische Schritte gemäss Verlaufshash und 31 644 einzeln verglichene, identische Ereignisse. Erst danach wurde die Referenz für Unity aktualisiert. Der Nachweis auf dem Mac aus Paket 3 gilt nur für die bisherige Engine. Die Unity-CLI prüfte 233 Projektdateien mit null Fehlern und null Warnungen. Der Unity-Editor und sein Testlauf bleiben für die neue Engine auf dem Mac offen.

Linux x86_64, .NET SDK 8.0.428, Release, Ausgabe des Prüfskripts vor der Massensimulation

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111390 Schritte · 31644 Ereignisse · 2:0 · 1C749FEC3FC2ECEF844B776D946707554EAC569DFAD0AD6DED4F25419884F745
Test Run Successful.
Total tests: 537
     Passed: 537
 Total time: 37.7094 Seconds
```

### Zweite Prüfrunde · Spielverhalten und Regeltests

**ME-07, ME-10 bis ME-16, ME-21, ME-24, ME-26, ME-31 bis ME-33, ME-40 bis ME-42, ME-52, ME-63 und ME-80 bis ME-83.** Für den zweiten Kandidaten gelten weiterhin alle Grenzwerte. Die Spieler berücksichtigen bei Pässen die letzte eigene Beobachtung, die Bewegung zum Ball, das Passfenster und die Absicherung. Der Torwart sichert das Tor, wenn ein Verteidiger unmittelbar bedrängt wird. Die Richtung einer Parade folgt der tatsächlichen Flugbahn. Nach misslungener Ballkontrolle gilt die Reaktionszeit auch für einen Zweikampf. Die Entscheidung zur Schlussoffensive berücksichtigt Spielstand, Zeit und Vereinsphilosophie. Ein Ausgleich stellt die Grundordnung wieder her.

**F3 und F5.** Die gemessene Ausgangszone eines Angriffs teilt die gesamte Breite von 68 Metern in drei gleiche Abschnitte. Vorher waren es 23, 23 und 22 Meter. Die archivierten Ergebnisse der ersten Runde verwenden noch diese ungenaue Zuordnung. Unverändert bleiben die fünf Merkmale und die Prüfung jeder einzelnen Mannschaft und Saison gegen 15 %. Beim Strafstoss hatte ein alter Test immer die Innenseite erwartet. Er erlaubt jetzt ausschliesslich die drei in F5 festgelegten Schüsse mit dem Fuss. Neue Tests verlangen alle drei im Elfmeterschiessen und prüfen die konkrete Wahl nach Technik, Stellung, starkem Fuss und Anlauf. Die Vorgabe für verwandelte Strafstösse bleibt bei 74–80 %.

**QS-01 und QS-02.** Bei der Vorprüfung scheiterte nur der Abgleich mit dem bisherigen Referenzverlauf. Anschliessend wurden für den neuen Stand beide Modi ab Startwert 42 separat berechnet und alle Ereignisse, die Schrittzahl sowie die Verlaufsprüfsummen verglichen. Erst nach Übereinstimmung wurde die gemeinsame Referenz für Unity und .NET ersetzt. Die Projektprüfung der Unity-CLI ergab 233 Dateien, keine Fehler und keine Warnungen. Der Unity-Editor ist auf diesem Linux-Rechner nicht verfügbar.

Ausgabe von `bash scripts/test.sh` unter Linux x86_64, .NET SDK 8.0.428, Release

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110800 Schritte · 32211 Ereignisse · 2:0 · F0C7B52039784381DA7FCAD835CF1634989E29DA09839CECD51047120E3AF83F
Test Run Successful.
Total tests: 627
     Passed: 627
 Total time: 35.9196 Seconds
```

**Entwicklungsmessung vor der Abnahme.** In 1 056 Partien ab Startwert 42 mit vier parallelen Aufgaben erreichte der einzelne Rechenmodus 2,795 Tore je Partie, 78,67 % erfolgreiche Pässe, 4,51 Ecken und 1,62 Abseits je Team. Die 30 Szenen mit je 100 Versuchen bestanden. In 45 der 96 Team-Saisons überschritt mindestens ein Angriffsmuster die Grenze. Auch die Ergebnisanteile und die Torverteilung über die Halbzeiten sind vor der vollständigen Vergleichsserie noch unsicher. Der Kurzlauf zählt nicht als Freigabe.

### Zweite Prüfrunde · Ergebnis vom 16. Dezember 2026

**Gesperrt.** [Auswertung mit nachspielbaren Szenen](Abnahme-E1/Runde-2/README.md), [Kandidat](Abnahme-E1/Runde-2/Kandidat.md) und [Vergleich](Abnahme-E1/Runde-2/Vergleich.md). Auf `dfd1a24` bestehen 68 von 73 Prüfzeilen. Die 10 032 Partien je Modus liefern 28 129 Tore und keine Abweichung zwischen Voll- und Schnelllauf. Alle 30 Szenen mit je 100 Versuchen, 51 Attribute, neun Anweisungen, drei Pressingmessungen, 27 Taktiken und die Stärkekurve bestehen. Die erneute Testausführung vor dem Nachtlauf bestand 627/627 Tests in 25,4491 Sekunden. Der gesamte Lauf dauerte 1 668 Sekunden, Exit 2. Berichte und Rohdaten wurden unabhängig nachgerechnet.

**Vier verfehlte Grenzen.** Heimsiege 41,427 % statt mindestens 42 %, Tore nach der Pause 52,490 % statt mindestens 53 %, Schüsse aus dem Strafraum 54,984816 % statt mindestens 55 % und ein höchster Musteranteil von 42,857 % bei höchstens 15 %. Die Zahl der Mannschaften mit einer Überschreitung in ihrer jeweiligen Serie sank von 628 auf 378 von 912. Die neue Zoneneinteilung ist im Vergleich offengelegt. Die sechs wiederholten Treffer aus Serie 37 und die vier direkten Strafstösse aus Serie 47 wurden anhand der vollständigen Partiehashes und der Torlinienübertritte reproduziert.

**Offen.** 200 von 200 Zielschritten technisch erreicht, 0 von 200 Szenen menschlich beurteilt. Der Vergleich auf dem Mac mit der neuen Referenz und der zeitgesteuerte Nachtlauf stehen aus. Die Prüfung der Spielsituationen bleibt Teil von Paket 4. Die Karriere ist gesperrt. Kein Ausbau in den Paketen 5–11 und keine Übernahme des Prüfkandidaten.

### Dritte Prüfrunde · Spielzeit, Ballflug und Verhalten im Strafraum

**ME-03, ME-10 bis ME-15, ME-20, ME-27, ME-32, ME-33, ME-40, ME-41, ME-52 und ME-63.** Die taktische Uhr berücksichtigt die aktuelle Halbzeit einschliesslich Verlängerung. Nachspielzeit aus einem vorherigen Abschnitt verschiebt keine Trainerentscheidung oder Schlussoffensive. Bewegungs- und Sichtdaten behalten ihre durchgehende Zeitachse. Echte Verzögerungen während der Nachspielzeit werden nachgeholt. Bei hohem Tempo und wenig Zeitspiel dürfen die Spieler einen Einwurf, einen Abstoss oder einen indirekten Freistoss früher ausführen. Der Schütze muss am Ball sein und eine Anspielstation haben. Regelabstände und zusätzliche Wartezeiten für Auswechslungen bleiben erhalten. Die letzte gültige Anweisung gilt auch während einer Unterbrechung.

Bei hohen Pässen berücksichtigen die Spieler die Flughöhe und die Deckung am erreichbaren Ziel. Eine flache, schnell steigende Hereingabe lässt sich nicht aus einem Schritt Entfernung sofort kontrollieren. Körperabpraller bleiben möglich. Nervenstärke, Konzentration und die Nähe zur Tribüne beeinflussen die Reaktion auf ein lautes Publikum. Die Auswechselspieler absolvieren dieselbe Anreise wie die Startelf. Weitere Änderungen betreffen den Antritt bei Müdigkeit, den Abdruck des Torwarts gegen die Laufrichtung sowie die Wahl von Vollspann und Schlenzer bei kurzen Anläufen und gut ausgebildetem zweitem Fuss.

**QS-01, QS-02 und ME-81.** 47 zusätzliche Tests. Vor der jeweiligen Korrektur scheiterten 36 Fälle in den gezielten Testläufen. Beim ersten vollständigen Lauf blieb allein die bisherige Verlaufsreferenz rot. Für die neue Referenz stimmten beide Modi bei der Schrittzahl, der Verlaufsprüfsumme und allen 31 644 Ereignissen überein. Die Unity-CLI prüfte 233 Dateien ohne Fehler und Warnungen. Mac und persönliche Sichtprüfung sind auf Wunsch des Projektinhabers zurückgestellt.

Ausgabe von `bash scripts/test.sh` unter Linux x86_64, .NET SDK 8.0.428, Release

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111800 Schritte · 31644 Ereignisse · 4:0 · 4BD4BD4D52636ECE87E168059D9C0FCCB9A2C5E491AA3069A998B23D9D75F473
Test Run Successful.
Total tests: 674
     Passed: 674
 Total time: 35.9141 Seconds
```

**Entwicklungsmessung.** Im einzelnen Modus über 1 320 Partien ab Startwert 42 lagen Heimsiege bei 42,7 %, Treffer in der zweiten Halbzeit bei 53,4 % und Strafraumschüsse bei 55,9 %. 45 von 120 Team-Saisons überschritten die unveränderte 15-%-Grenze. Alle 30 Szenen mit je 100 Durchläufen bestanden. Diese Probe ist kein Abnahmenachweis.

### Dritte Prüfrunde · Zwischenstand 4C vom 16. Dezember 2026

**Abgebrochen.** [Bericht und Rohdatenvergleich](Abnahme-E1/Runde-3/README.md) zu `7a977c6`. Die beiden Modi lieferten je 28 336 Tore bei 10 032 Paarungen. Kein abweichendes Resultat und kein abweichender Verlauf. Heimsiege mit 42,255 %, Tore nach der Pause mit 53,328 % und Strafraumschüsse mit 55,766 % liegen im Zielbereich. Bei 307 von 912 Team-Saisons liegt mindestens ein Muster über 15 %. Das Maximum beträgt vier gleichartige Eckballtore aus zehn Saisontoren. Die vier Szenen wurden rekonstruiert. Vor allem schnelle zentrale Angriffe wiederholen sich zu oft.

Bei Startwert 141 erreichte der Schütze in der letzten Taktikvariante den Ball beim Anstoss nicht. Der Lauf wurde nach 1 773 Sekunden abgebrochen. Separate Nachmessungen mit denselben Eingaben und Assemblies bestätigten die Wirkungen der Attribute, Anweisungen und Pressingwerte. 70 von 73 Prüfzeilen erfüllt, eine verfehlt, Taktiksuche und Sichtprüfung offen. Der Abbruch bleibt im Bericht erhalten.

### Korrektur 4D · Anstoss und Eckbälle

**ME-03, ME-04, ME-14, ME-16, ME-50, ME-52 und ME-81.** Zwei Spieler im Zentrum bekamen beim Anstoss im 4-2-3-1 denselben Zielpunkt. Sie halten nun getrennte Positionen. Bei einer Blockade weicht der Schütze seitlich aus, bevor er den ruhenden Ball erreicht. Die Eckballformation spiegelt sich an der Längsachse. Die Verteidiger stehen zwischen Angreifer und Tor. Der Schütze schaut zum Flankenziel. Der am nächsten stehende Mitspieler ist als Empfänger vorgesehen. Der Ballflug bestimmt, wer die Flanke tatsächlich erreicht.

**25 neue Tests.** Neun Fälle zum Anstoss und Zugang zum Ball sowie 16 Fälle zu Eckbällen scheiterten jeweils vor der Korrektur. Beim ersten gemeinsamen Lauf scheiterten die bisherige Verlaufsreferenz und die Testvoraussetzung einer angebrochenen Minute zur Pause. Eine erfolgreich ausgeführte Auswechslung bewirkt nun den zusätzlichen Zeitversatz im Uhrentest. Die neue Referenz wurde nach Abgleich beider Modi mit 31 415 identischen Ereignissen übernommen. Die Unity-CLI prüfte 233 Dateien ohne Fehler und Warnungen. Auszug aus `bash scripts/test.sh` unter Linux x86_64 mit SDK 8.0.428

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 109800 Schritte · 31415 Ereignisse · 1:0 · B34438B0FB5541E841E7A2968E82A36B5682DF6ED0D49DC767D2C18165F2160F
Startwert 141 · Schritt 109920 · letzte Spielfortsetzung GoalKick bei 109286
Test Run Successful.
Total tests: 699
     Passed: 699
 Total time: 29.1326 Seconds
```

**Entwicklungsmessung.** Alle 30 Szenen mit jeweils 100 Durchläufen bestanden. In 396 vollständigen Partien ab Startwert 42 lagen 13 von 36 Team-Saisons über 15 %. Die Korrektur bleibt gesperrt. Die Zahlen von 4C sind kein Abnahmenachweis für 4D.

**Messung mit dem korrigierten Stand.** [Bericht und vier reproduzierte Tore](Abnahme-E1/Runde-3/Korrektur.md) und [Laborwerte](Abnahme-E1/Runde-3/Entwicklung.md). Die 396 Paarungen lieferten insgesamt 1 131 Tore pro Modus. Die Verläufe stimmten in allen Partien überein. Die letzte Taktikvariante lief vollständig durch. 27 Varianten mit je 100 Versuchen, höchste Siegquote 52 %. Die Prüfungen der 51 Attribute, neun Anweisungen und aller drei Pressingwerte bestanden. Die technischen Wiedergaben erreichten alle 200 Zielschritte. Im entpackten Quellstand bestanden erneut 699 von 699 Tests.

**Offen und zurückgestellt.** In Serie 3 erzielte Team 2 vier seiner 16 Tore nach demselben Muster. Das entspricht 25 % bei höchstens 15 %. Bei identischen ersten 396 Paarungen lag das Maximum in 4C bei 20,69 %. Im Kurzlauf verfehlen ausserdem rote Karten, Strafstosshäufigkeit und -verwertung, 0:0 und Kopfballtore die Vorgaben. Die 10 032 Paarungen der Vorversion gelten ausschliesslich für 4C. Eine vollständige Abnahme, die menschliche Beurteilung von 200 Szenen und der Mac-Nachweis stehen aus. Die Karriere bleibt gesperrt.

### Korrektur 4E · Ballannahme, zweite Bälle und Torwart

- **ME-10 bis ME-12, ME-14 bis ME-16, ME-20 bis ME-22.** In Partie 424 der [Version 4D](Abnahme-E1/Runde-3/Korrektur.md) verlor Spieler 221 nach einer kontrollierbaren Annahme den Anschluss an den Ball. Neue Tests stellen die Bewegungen beim Dribbling und vor dem Pass in den Lauf auch spiegelverkehrt nach. Beim Aufdrehen folgt der Spieler jetzt dem freien Ball innerhalb seiner Beschleunigungs- und Tempogrenzen. Die Druckberechnung berücksichtigt das Alter der letzten Beobachtung. Kurze Anspielstationen weichen der Deckung aus.
- **ME-24 bis ME-26, ME-40 bis ME-42.** Die Pause nach einem Zweikampf gilt für die Beteiligten. Auch ohne direkten Gegenspieler braucht der Kopfball Zeit zum Absprung. Bei einer verfehlten Flanke kann der Torhüter den Ball im selben Schritt nicht ein zweites Mal automatisch fangen. Fusskontakt und Handparade haben eigene Reichweiten.
- **QS-01 bis QS-03, ME-80 bis ME-83.** 45 zusätzliche Testfälle. Die Referenzpartie wurde in beiden Modi mit identischem Verlauf gemessen. Die strenge Prüfung der Unity-CLI für 6000.7.0f1 meldete bei 233 Dateien null Fehler und null Warnungen. Der Editorlauf auf dem Mac bleibt offen.

Ausgabe aus dem Release-Lauf von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110840 Schritte · 31115 Ereignisse · 2:0 · F08AE8F583305A28F4BDE7030D871141C9AF07DC5E1E5B61C28529163437FDBC
Test Run Successful.
Total tests: 744
     Passed: 744
 Total time: 27.1676 Seconds
```

**Messung 4E.** In der Entwicklungsmessung mit `81241bc` gab es 1 092 Tore, 396 gleiche Verläufe in beiden Modi, 30 bestandene Szenen mit je 100 Versuchen sowie 200 technische Wiedergaben. 6 von 36 Team-Saisons lagen über der Grenze für das häufigste Muster, der Höchstwert betrug 25 %. Eine gesonderte Rekonstruktion bestätigte alle 24 Tore aus den acht betroffenen Gruppen.

### Korrektur 4F · Reaktionszeit vor Kopfbällen

**ME-10, ME-11, ME-25, ME-42.** In 4E folgten bei 22 von 43 schnellen zentralen Kopfballtoren mit höchstens einem Pass der Ballgewinn und die gegnerische Klärung im Abstand von nur einem Schritt aufeinander. Zwei rekonstruierte Treffer zeigten Kopfballkontakte in 707 bzw. 756 mm Entfernung nach 50 bzw. 150 ms. Für hohe Zuspiele fehlte die Prüfung von Zeit und Sichtkontakt. Sie gilt nun auch ab 1,10 m Ballhöhe. Ein körpernaher Kontakt bleibt möglich.

**QS-01 bis QS-03.** 14 zusätzliche Fälle. Vor der Korrektur schlugen 8 der 20 gezielten Tests fehl. Danach bestanden alle 20. Der Test mit verfehlter Torwartparade trennt eine vorbereitete Flanke vom Überraschungsball. Die Referenz für .NET und Unity verwendet den neu gemessenen Verlauf aus beiden Modi. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111920 Schritte · 32018 Ereignisse · 4:0 · 93A2F0797DCB80B8650267914919C2C1515D3395CC400E4209EF626640862252
Test Run Successful.
Total tests: 758
     Passed: 758
 Total time: 1.2284 Minutes
```

**Entwicklungsmessung 4F mit `13273b1`.** Der [Vergleich 4D, 4E und 4F](Abnahme-E1/Runde-4/README.md) enthält die Einzelberichte und die [35 nachgespielten Tore aus neun auffälligen Mustergruppen](Abnahme-E1/Runde-4/Tore-4F.md). 396 Paarungen mit 1 114 Toren je Modus, null Abweichungen. Alle 30 Szenen mit je 100 Versuchen, 51 Attribute, neun Anweisungen und die drei Pressingwerte bestanden. Höchste Siegquote bei 27 Taktiken mit je 100 Partien war 52 %. Alle 200 technischen Wiedergaben erreichten ihren Zielschritt. Im frisch entpackten Projekt bestanden erneut 758 von 758 Tests.

**Offen.** 68 von 73 Prüfzeilen erfüllt. Sieben von 36 Team-Saisons liegen über der Grenze. Team 2 erzielte vier von 14 Toren nach demselben Eckballmuster. Ausserdem liegen 41,16 % Heimsiege und 34,09 % Auswärtssiege ausserhalb der Vorgaben. Die ersten drei Serien reichen für die Freigabe nicht aus. Die vollständige Prüfung, 200 menschliche Bewertungen und der Mac-Abgleich bleiben offen. Nächster Prüfpunkt ist die Deckungsübergabe bei Ecken, insbesondere bei Startwert 104. Die Karriere bleibt durch ME-07 gesperrt.

### Korrektur 4G · Sicht bei Standards, Deckung und Schussentscheidung

- **ME-10, ME-11, ME-50.** In 4F blickten bei 542 von 556 ausgeführten Ecken im ersten Schritt nach der Ausführung alle verteidigenden Feldspieler gleichzeitig vom Ball weg. Die vier Ausgangspartien 76, 94, 104 und 155 konnten mit unverändertem Verlauf reproduziert werden. Nach einer Unterbrechung beginnen die Spieler jetzt mit einem Blick in Körperrichtung. Nur Sichtbares wird neu erfasst.
- **ME-16.** Bei einer Hereingabe bleibt der Verteidiger in Tornähe und deckt die ballnahe Schulter des Angreifers. Ein abfangbarer Ball hat Vorrang. Eine Übergabe setzt voraus, dass der andere Feldspieler sichtbar, näher und torseitig ist und der Abstand in den nächsten vier Schritten klein bleibt.
- **ME-40 bis ME-42.** Bei einer kurzen Sichtlücke berücksichtigt der Torhüter die beobachtete Art und das Alter des Zuspiels sowie die geschätzte Flugbahn. Verdeckte Änderungen bleiben unbekannt.
- **ME-12.** Bei einem erkennbaren Block vergleicht der Schütze das Risiko der anderen sichtbaren Torecke mit der ursprünglichen Wahl. Ausführung und Streuung bleiben getrennt.
- **QS-01 bis QS-03.** 56 zusätzliche Testfälle. Die Partie mit Startwert 42 lieferte dieselben 32 343 Einzelereignisse in beiden Modi. Die strenge Prüfung der Unity-CLI meldete bei 233 Dateien null Fehler und null Warnungen. Der Mac-Editorlauf bleibt offen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111320 Schritte · 32343 Ereignisse · 2:1 · 5E918120597620C46B1D264D39DC24628E7BADA7B2A2D9B52F76904E93F16EAB
Test Run Successful.
Total tests: 814
     Passed: 814
 Total time: 1.0013 Minutes
```

**Entwicklungsmessung 4G mit `94283fc` · ME-80 bis ME-83.** 65 von 73 Kriterien erfüllt, sieben verfehlt, eines offen. In den [396 Paarungen](Abnahme-E1/Runde-5/Vergleich.md) ergaben Voll- und Schnelllauf dieselben 1 074 Tore und dieselben Verläufe. Alle 30 Szenen mit je 100 Versuchen, 51 Attribute, neun Anweisungen und drei Pressingwerte bestanden. Die erfolgreichste Taktik gewann 45 von 100 Partien. Im entpackten Projekt bestanden erneut 814 von 814 Tests.

In den 66 Partien mit Team 2 pro Version blickten bei 542 von 556 Ecken in 4F und bei keiner von 575 Ecken in 4G alle verteidigenden Feldspieler gleichzeitig weg. Der Kontrollversuch mit 264 identischen Ausgangslagen bestätigt die geänderte Sicht. Die Prüfung der Flankenziele wurde berichtigt. Das abgeschlossene Passereignis enthält den tatsächlichen Kontakt. Für die ursprüngliche Absicht zählt die Aufzeichnung bei der Ausführung. Der [Bericht für Team 2 aus 4F](Abnahme-E1/Runde-4/README.md) wurde nach erneuter Messung korrigiert.

**Weiterhin gesperrt.** In sieben von 36 Team-Saisons liegt mindestens ein Muster über 15 %. Das Maximum sinkt von 28,57 % auf 22,58 %. Fünf der sieben Fälle entstehen nach Ecken. Für alle [31 betroffenen Tore](Abnahme-E1/Runde-5/Tore-4G.md) liegen die Zielschritte vor. Bei Team 12 lag die Höhe nach den sieben Annahmen jeweils bei 110 mm. Für die Höhe vor der Ballberührung gilt die Nachmessung in 4H. Der nächste gegnerische Feldspieler war mindestens 1,655 m vom Ball entfernt. Die Entscheidung zum Abfangen während des Ballflugs ist noch zu prüfen.

Die Stichprobe verfehlt auch die Zielbereiche für Unentschieden, Auswärtssiege, torlose Partien, Häufigkeit und Verwertung von Strafstössen. Zusätzliche Serien können einzelne abgeschlossene Team-Saisons nicht korrigieren. Der vollständige Lauf mit mindestens 10 000 Partien je Modus und der Nachweis auf dem Mac stehen aus. Die 200 technischen Wiedergaben deckten 157 verschiedene Partien ab. Die menschliche Sichtprüfung ist noch vollständig offen.

### Korrektur 4H · Abfangläufe, Pressing und Kopfballabwehr

- **ME-10, ME-11, ME-16.** Die Abwehr berechnet den ersten erreichbaren Punkt einer Flanke aus der letzten Sichtung, mit Bodenaufprall, Platzbelag, Sprunghöhe, Beschleunigung und Bremsweg. Beim Abgeben der Aufgabe zählt die beobachtete Bewegung des Mitspielers. Bleibt die Suche erfolglos, gilt der letzte Punkt der Flugbahn als unerreichbar.
- **ME-10 und ME-26.** Bei zwei möglichen Zweikämpfern hängt die Reichweite zum Ball nicht mehr vom Abstand des zuerst geprüften Spielers zum Ballführenden ab. Während eines Schulterblicks muss ein Zugriff auch nach der vorher gesehenen Ballbewegung möglich sein.
- **ME-16, ME-50.** Bei der Kopfballabwehr nahe am eigenen Tor bestimmen die Rückwärtsbewegung und ein unmittelbar bedrohlicher, beobachteter Gegner die Wahl einer Notabwehr. Ein absichtlicher Kopfball über die eigene Torlinie zielt ausserhalb der Pfosten. Der tatsächliche Ballflug entscheidet über den Ausgang.
- **Korrektur zu 4G.** Bei den sieben Toren in Serie 1 von Team 12 erfasste die frühere Auswertung die Höhe erst nach der Annahme. Die nachgerechnete Höhe unmittelbar davor lag zwischen 439 und 1 352 mm. Alle sieben Bälle sprangen vorher einmal auf. Kontaktpositionen und Verlaufsprüfsummen stimmen überein.
- **QS-01 bis QS-03.** 70 zusätzliche Testfälle. Referenzspiel 42 mit 31 372 identischen Ereignissen in beiden Modi. Die strenge Unity-CLI-Prüfung umfasste 233 Dateien ohne Fehler oder Warnung. Der Editorlauf auf dem Mac bleibt offen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111760 Schritte · 31372 Ereignisse · 3:1 · 1015885AE9469C7D47CA884002608B7565254FD1ABEEB4E5688E37D478C6FD7E
Test Run Successful.
Total tests: 884
     Passed: 884
 Total time: 39.7496 Seconds
```

### Gemeinsame Flugberechnung in 4H · ME-10, ME-15, ME-16, ME-25 und ME-32

In der ersten Fassung `b227149` nutzte nur die Abwehr den neuen Abfanglauf. Mit 2,19 Toren je Partie und 13 von 36 Team-Saisons über der Mustergrenze verfehlte diese Fassung die Vorgaben. Ihre Taktiksuche wurde nach der Ligamessung abgebrochen. Eine zweite Fassung lässt nun Angriff und Abwehr die Erreichbarkeit derselben freien Flanke aus derselben Beobachtung berechnen. Bei einem weit vom Körper entfernten Kopfball sinkt die Möglichkeit, den Ball gezielt aufs Tor umzulenken. Die Kopfballtechnik beeinflusst diese Entscheidung.

Alle acht neuen Fälle scheiterten in der ersten Fassung. Nach der Korrektur bestanden die 40 gezielten Tests. Im Referenzspiel mit Startwert 42 stimmten die 32 100 Ereignisse und der Verlauf beider Modi überein. Die Unity-CLI meldete für 233 Dateien keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111320 Schritte · 32100 Ereignisse · 3:0 · B50540D4D439AC5A5E0826147C32C1B2A608AE68B6FDCBD86C69B7BBD291DCC2
Test Run Successful.
Total tests: 892
     Passed: 892
 Total time: 56.4565 Seconds
```

### Entwicklungsmessung 4H · ME-07, ME-80 bis ME-83

**[4H mit `7d909f2`](Abnahme-E1/Runde-6/README.md) bleibt gesperrt.** 63 von 73 Prüfzeilen erfüllt, 9 verfehlt, die menschliche Sichtprüfung offen. In den 396 Ligapartien ab Startwert 42 stimmen sämtliche Ergebnisse und Verläufe zwischen Voll- und Schnelllauf überein. 994 Tore, 3 161 Ecken, 500 separate Stärkespiele. Alle 30 Szenen bestanden mit je 100 sowie separat mit je 500 Durchläufen. Das Labor bestätigte die Wirkung aller 51 Attribute und neun Anweisungen in je 100 Versuchen. Die 100 Vergleichspaare erfüllten alle drei Pressingkriterien. Im Vergleich der 27 Taktiken mit je 100 Spielen lag die höchste Siegquote bei 48 %. Die Obergrenze liegt bei 60 %.

Bei der [Nachmessung der sieben Eckballtore aus 4G](Abnahme-E1/Runde-6/Flug-4G.md) lag die Höhe vor dem Kontakt zwischen 439 und 1 352 mm. In den Ligasaisons sinkt die Zahl der direkten Folgeecken nach einem Abwehrkopfball von 1 129 auf 689. Die Zahl der Ecken je Team liegt jetzt bei 3,99 und die Zahl der Tore je Partie bei 2,51. Beides ist zu wenig. Dazu verfehlen Heimsiege, Unentschieden, der Anteil der Schüsse aus dem Strafraum und beide Strafstosswerte die Zielbereiche.

In sechs von 36 Team-Saisons überschreiten sieben Muster die Grenze von 15 %. Die [21 Tore aus 19 Partien](Abnahme-E1/Runde-6/Tore-4H.md) sind in ME-82 reproduzierbar. Der Höchstwert steigt von 22,58 % auf 29,41 %. Bei vier der fünf Treffer von Team 5 im häufigsten Muster gewinnt das Team den Ball nach 0,15 bis 0,80 Sekunden zurück. Die nächste Untersuchung gilt der Reaktion nach einem abgefangenen Zuspiel.

Die 200 technischen Wiedergaben aus 157 verschiedenen Partien stimmen mit den Verläufen überein. Menschliche Bewertungen liegen keine vor. Für 4H entfiel der Lauf über mindestens 10 000 Partien, weil jede abgeschlossene Team-Saison die Mustergrenze einhalten muss. Der Mac-Nachweis und die Abnahme bleiben offen. Keine Übernahme, kein Beginn von Paket 5.

### Korrektur 4I · Wahrnehmung, Ballführung, Schuss und Parade

- **ME-03, ME-10, ME-11, ME-26.** Alle fälligen Entscheidungen sehen den Zustand zu Beginn desselben 50-ms-Schritts. Anschliessend bewegen sich die Spieler. Beim verdeckten Zweikampf gilt die aus der Antizipation abgeleitete Dauer der Vorhersage. Ein nur vermuteter Kontakt muss innerhalb von 320 mm zum tatsächlichen Ball liegen. Die 320 mm stammen aus der bestehenden Regel für körpernahe Fusskontakte.
- **ME-14, ME-21, ME-22.** Beim Vorlegen zählen der Vorsprung des Balls und der Druck bei einem gestreckten Kontakt. Eine hohe Verlagerung berücksichtigt den Lauf eines noch sichtbaren Empfängers bis zum Abspiel. Ein flacher Abschluss aus dem Spiel, dessen geplanter Weg von hinten durch das Standbein führen würde, braucht einen seitlichen Kontakt. Innerhalb der eigenen Standfläche ist direktes Schiessen möglich.
- **ME-30, ME-32, ME-50.** Die Torwartreichweite nutzt nur die Zeit bis zum Kontakt. Bei einem Linienübertritt fällt die verbleibende Zeit des Schritts weg. Der Vergleich von 2 640 gepaarten Strafstössen mit sonst unverändertem Stand ergab 1 848 gegenüber 2 040 Treffern bei identischen Schussarten und Anfangsimpulsen.
- **ME-04, ME-81.** 61 zusätzliche Testfälle. In der Vorprüfung wich ausschliesslich der bisherige Referenzverlauf ab. Die Einzel- und die Schnellberechnung des Startwerts 42 stimmten in allen 31 824 Ereignissen überein. Alle 30 Szenen bestanden mit jeweils 100 Durchläufen und separat mit 500 Durchläufen. Unity-CLI mit 233 Dateien ohne Fehler oder Warnungen, Editorprüfung auf dem Mac ausstehend.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110840 Schritte · 31824 Ereignisse · 0:1 · E2733063CABAD0393D1D44DDE16F0DE3B413665CC1DD5FB8B0D82AEFA170AE4D
Test Run Successful.
Total tests: 953
     Passed: 953
 Total time: 38.4657 Seconds
```

### Entwicklungsmessung 4I

**[4I](Abnahme-E1/Runde-7/README.md) bleibt gesperrt.** 60/73 erfüllt, zwölf verfehlt und die Sichtprüfung offen. 396 von 396 Paarungen liefern in beiden Modi und in der Nachrechnung identische Verläufe. 500 zusätzliche Stärkespiele, 2 700 Taktikspiele, 100 Pressingpaare, 51 Attribute und neun Anweisungen wurden getrennt ausgewertet. 200 technische Wiedergaben aus 157 Partien stimmen überein. Im entpackten Projekt bestanden 953/953 Tests in 51,5964 s.

In Szene 15 verliert der Angreifer bei 3/84 statt 82/87 anfänglichen Dribblings den Ball ohne Gegnernähe. In der Liga nehmen die Distanzschüsse nach Dribblings von 2 730 auf 4 078 zu. 894 Tore, 47,67 % Strafraumschüsse, 29,97 % aufs Tor. Sechs Team-Saisons überschreiten die 15-%-Grenze, maximal 25 %. Die [23 Tore](Abnahme-E1/Runde-7/Tore-4I.md) sind in ME-82 nachspielbar. Fehler bei Abprallern und bei der Einschätzung zurückfallender Verfolger sind in 4I noch offen.

### Korrektur 4J · Verfolger, Flugbahn und gehaltene Elfmeter

- **ME-10, ME-12.** Ein vorwärts dribbelnder Spieler schätzt für das Weiterlaufen ein, ob ein bekannter Gegner hinter ihm zurückfällt. Ausserhalb von 1,75 m begrenzen Reaktionszeit und verbleibende Vorausschau die Hochrechnung. Bei einem aufschliessenden Gegner, unmittelbarer Reichweite oder unbekannter Position entsteht kein Vorteil. Die Schussbewertung bleibt gleich.
- **ME-30, ME-31, ME-41.** Die Torwartprüfung durchläuft die Teilstrecken in zeitlicher Reihenfolge. Für die Fanghöhe und den Zeitpunkt zählen Ort und Geschwindigkeit vor dem jeweiligen Aufprall, Luftwiderstand und Effet. Die erste erfolgreiche Parade beendet den Flug. Ein Fehlschlag erhält die berechnete Endlage. Zweimal 10 000 isolierte Schritte über fünf Situationen mit je 8 000 Paraden ergaben denselben Prüfwert und jeweils null zusätzlich zugeteilte Bytes auf dem ausführenden Thread.
- **ME-50, ME-52.** Im Elfmeterschiessen beendet ein gefangener Ball den Versuch in Fanghöhe. Eine Abwehr mit Abpraller bleibt im Spiel.
- **ME-04, ME-81.** Zwölf neue Testfälle. Zunächst scheiterten sechs von zehn und anschliessend beide ergänzenden Tests. Danach bestanden 23/23 gezielte Tests. In der vollständigen Vorprüfung wich ausschliesslich die bisherige Verlaufsreferenz ab. Die Voll- und Schnellberechnung für Teams 1 und 2 lieferten bei Startwert 42 dieselben 31 703 Ereignisse.
- Die regulären Szenenreihen ab 42 und die Zusatzreihen ab 2242 bestanden mit je 100 bzw. 500 Versuchen alle 30 Vorgaben. Bei einer gesonderten Betrachtung der ersten 100 Versuche ab 2242 lag Szene 9 mit 2/100 unter der Mindestquote von 3 %. Das war schon bei 4I der Fall. Die 500er-Reihe enthält diese 100 Versuche und erreicht 25/500. Die Unity-CLI fand bei 233 Dateien keine Fehler oder Warnungen. Editorprüfung auf dem Mac ausstehend.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111760 Schritte · 31703 Ereignisse · 3:1 · 3C11A0C94A8FBECD55DD60817ED323A4A1D957C2C3EB77958AE08684716E2684
Test Run Successful.
Total tests: 965
     Passed: 965
 Total time: 1.1153 Minutes
```

### Entwicklungsmessung 4J

**[4J mit `82704d5`](Abnahme-E1/Runde-8/README.md) bleibt gesperrt.** 57/73 erfüllt, 15 verfehlt, menschliche Sichtprüfung offen. Aus dem entpackten Projekt bestanden 965/965 Tests in 50,4231 s. Bei 396 Ligapaarungen stimmen die Verläufe in beiden Modi und der Nachrechnung überein. 922 Tore, 48,25 % der Schüsse aus dem Strafraum und 30,24 % aufs Tor. Die Auswertung umfasst zusätzlich 500 Stärkespiele, 2 700 Taktikspiele und 100 Pressingpaare. 200 Zeitpunkte aus 157 Partien wurden technisch geprüft.

Zehn von 36 Team-Saisons überschreiten 15 %, maximal 3/11 oder 27,27 %. Bei acht von zwölf Überschreitungen sind direkte Freistösse oder Ecken beteiligt. Die [39 Tore aus 36 Partien](Abnahme-E1/Runde-8/Tore-4J.md) können in ME-82 verfolgt werden. Zwei Tore ohne zugeordneten Schuss und ein Kopfball unmittelbar vor dem Seitenwechsel führten zu Korrekturen der separaten Auswertung. Der Freigabelauf über mindestens 10 000 Partien bleibt ausstehend. Weitere Serien ändern die bereits feststehenden Überschreitungen nicht.

### Korrektur 4K · Freistossmauer, Flanken und Laufwege

- **ME-03, ME-16, ME-50.** Die Vierermauer steht senkrecht zur Verbindung zwischen Ball und Tormitte, mit 9,25 m Abstand entlang dieser Linie. Wer dort steht und den Schuss auf sich zufliegen sieht, hält die Position. Nach dem Vorbeiflug kann er sich lösen.
- **ME-10, ME-40, ME-42.** Bei tiefen Flanken auf das Tor schätzt der Torhüter den Schnittpunkt der Flugbahn mit seiner Position in Längsrichtung. Ein Feldspieler, der sich seit dem letzten Blick gedreht hat, sucht die Flanke zuerst anhand der zuletzt gesehenen Bewegung. Bleibt der Ball nach einer unbemerkten Ablenkung unsichtbar, prüft er beim nächsten Blick die andere Seite.
- **ME-12.** Vor einem Distanzschuss aus dem Dribbling berücksichtigt der Spieler den Gewinn an Torgefahr beim Weiterlaufen. Der Zielpunkt muss im Feld liegen, sichtbar und rechtzeitig erreichbar sein. Ein bekannter Gegner in Reichweite entlang des Wegs verhindert den Zuschlag. Weder Schussbewertung noch xG-Berechnung wurden geändert.
- **ME-04, ME-81.** 35 neue Testfälle. Vor der jeweiligen Korrektur scheiterten 6/10 zur Mauer, 14/21 zu Flanken und Laufwegen sowie 4/4 zu den Randfällen. Danach bestanden die gezielten Durchläufe mit 87/87, 260/260 und 264/264. In der Vorprüfung wich allein der frühere Referenzwert ab. Zwei Kontrollen für Startwert 42, Teams 1 und 2 ergaben in beiden Modi je 112 360 Schritte und 32 286 identische Ereignisse.
- Alle 30 Szenen bestanden ab Startwert 42 mit je 100 und ab 2242 mit je 500 Versuchen. Szene 9 erreichte 3/100 und 25/500. Die ersten 100 Versuche aus der 500er-Reihe verfehlten mit 2/100 die Mindestquote von 3 %. Die Unity-CLI prüfte 233 Dateien ohne Warnung oder Fehler. Der Editorlauf auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 112360 Schritte · 32286 Ereignisse · 5:0 · 7FC00570A20813E0338906E932A542BFCF12476DD2631ECFBCB2818580111423
Test Run Successful.
Total tests: 1000
     Passed: 1000
 Total time: 1.1838 Minutes
```

### Entwicklungsmessung 4K

**[4K mit `215ef13`](Abnahme-E1/Runde-9/README.md) bleibt gesperrt.** 56/73 erfüllt, 16 verfehlt, menschliche Sichtprüfung offen. Aus dem entpackten Projekt bestanden 1 000/1 000 Tests in 1,1656 Minuten. Die 396 Ligapaare stimmten in beiden Modi und der Nachrechnung überein. In der Stärkeprobe mit 500 Zusatzspielen erreichte die höchste Gruppe 103/112 Siege. Die 27 Taktiken spielten je 100 Partien. Bei 100 Pressingpaaren stiegen 3/3 Messwerte. Alle 51 Attribute und neun Anweisungen wirkten messbar. 200 Zielschritte aus 157 Spielen wurden technisch reproduziert.

Die Zahl der Tore stieg von 922 auf 991, der Anteil der Strafraumschüsse von 48,25 auf 50,04 %. Die Heimsiegquote sank von 43,18 auf 35,10 %. In sieben von 36 Team-Saisons liegen elf Muster über 15 %, höchstens 5/18 oder 27,78 %. [Alle 36 Tore aus 33 Partien](Abnahme-E1/Runde-9/Tore-4K.md) sind für ME-82 dokumentiert. Bei sieben der 14 auffälligen Kopfballtore nach Ecken verfolgten die ursprünglich gegenüber aufgestellten Verteidiger bis zum Schuss eine veraltete Position. Die [Gegenprobe](Abnahme-E1/Runde-9/README.md) über alle 396 Partien umfasst 725 direkte Kopfballversuche nach Ecken, davon 617 ohne Tor. Bei Zuordnung im Kopfballschritt und letzter Sichtung im ersten Schritt lag der Positionsfehler im Median bei 5,401 m, bei neuerer Sichtung bei 0,701 m. Die beobachteten Torquoten differierten um weniger als einen Prozentpunkt. Als Nächstes ist die Blickentscheidung beim Decken zu prüfen. Keine Änderung der Zielwerte. Der Freigabelauf über mindestens 10 000 Partien, die menschliche Sichtprüfung und die Messungen auf dem Mac bleiben offen.

### Korrektur 4L · Flanken, Pässe, Schusstempo und Strafstoss

- **ME-03, ME-10, ME-16, ME-50.** Bei einer gegnerischen Flanke kann der Verteidiger Ball und Gegenspieler im selben Sichtfeld behalten. Dafür schätzt er aus den letzten Beobachtungen beide Richtungen. Ballkontakt und ein fälliger Kontrollblick haben Vorrang. Eine neue Sichtung setzt weiterhin den normalen Sichttest voraus.
- **ME-12, ME-33.** Die fünf Passarten bewerten den Raum am geplanten Ziel. Das Risiko beim Abfangen bezieht sich auf denselben Punkt innerhalb des Spielfelds.
- **ME-14, ME-30, ME-32.** Ein Winkelfehler erhöht die Schussgeschwindigkeit nicht mehr. Beim Vollspann aus dem Spiel zählt der Anteil des Anlaufs in Schussrichtung. Das ist eine Modellentscheidung. Übersteigt der Verlust beim Ballkontakt die Schärfe, bleibt der horizontale Impuls bei null.
- **ME-52.** Mitspieler einschliesslich des eigenen Torhüters müssen vor dem Strafstoss hinter dem Punkt, ausserhalb des Strafraums und mindestens 9,15 m vom Ball entfernt stehen. Korrekte Positionen bleiben bestehen.
- **ME-04, ME-81.** 63 neue Testfälle. Vor der letzten Korrektur scheiterten vier von acht Randfällen. Danach bestanden 473 gezielte Tests. Der kombinierte Zwischenstand änderte den Referenzverlauf. Zwei Kontrollläufe für Startwert 42, Teams 1 und 2, bestätigten im endgültigen Stand je 111 760 Schritte und 32 632 identische Ereignisse in beiden Modi.
- Alle 30 Szenen bestanden ab 42 mit je 100 Versuchen und ab 2242 mit je 500 Versuchen, auch die Teilmenge der ersten 100 ab 2242. Szene 4 erreichte 14/100 und 86/500, Szene 9 erreichte 5/100 und 33/500. Die Unity-CLI prüfte 233 Dateien ohne Warnung oder Fehler. Der Editorlauf auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111760 Schritte · 32632 Ereignisse · 4:0 · 81783D4BB7C408F3552F8D16524AFE8E7BE0C1FE981066EC136A96AF1EE6CCE6
Test Run Successful.
Total tests: 1063
     Passed: 1063
 Total time: 1.1185 Minutes
```

### Entwicklungsmessung 4L

**[4L mit `011c179`](Abnahme-E1/Runde-10/README.md) bleibt gesperrt.** 61/73 Kriterien erfüllt, elf verfehlt, menschliche Sichtprüfung offen. Aus dem entpackten Projekt bestanden 1 063/1 063 Tests in 1,3539 Minuten. Die 396 Ligapaare stimmten in beiden Modi und bei der Nachrechnung überein. Die 500 zusätzlichen Stärkespiele ergaben zusammen mit der Liga 104/112 Siege in der höchsten Gruppe. In den beiden untersten Gruppen sinkt die Quote von 41,89 auf 40,34 %. Alle 51 Attribute und neun Anweisungen wirkten messbar. Aus 27 Taktiken mit je 100 Partien erreichte die stärkste 46 Siege. Bei 100 Pressingpaaren stiegen alle drei Messwerte. 200 Zielschritte aus 157 Spielen wurden technisch reproduziert.

Die Heimsiegquote steigt von 35,10 auf 41,16 %, die Zahl der Tore sinkt von 991 auf 924. Beim Strafstoss waren alle 1 397 Wartepositionen zulässig. In fünf von 36 Team-Saisons liegen sechs Muster über 15 %, höchstens 4/13 oder 30,77 %. Die [24 Treffer aus 22 Partien](Abnahme-E1/Runde-10/Tore-4L.md) sind im Debugger auffindbar. Bei 617 von 767 direkten Kopfballversuchen nach Ecken schloss der Spieler auf Angriffsplatz 6 ab. Die getrennte Eckprobe belegte in 1 920 Paaren einen Sprung in der ersten Laufentscheidung bei 26 m Ballabstand. Keine Grenzwerte wurden geändert. Der Freigabelauf über mindestens 10 000 Partien, die menschliche Beurteilung und die Messungen auf dem Mac bleiben offen.

**Separater Versuch zur 26-Meter-Grenze verworfen.** Vier neue Fälle reproduzierten den Temposprung. Die erste Änderung verletzte zwei bestehende Deckungstests. Die auf Angreifer beschränkte Variante bestand 193/193 gezielte Tests, 1 067/1 067 Tests der separaten Projektkopie und 30/30 Szenen. Sie reduzierte den Median der Tempodifferenz von 267 auf 0 mm je Schritt. Bei unveränderten 396 Ligapaarungen fielen jedoch 859 statt 924 Tore. Zehn statt fünf Team-Saisons lagen über 15 %. [Befund und Vergleich](Abnahme-E1/Runde-10/README.md) dokumentieren die Gründe gegen die Übernahme. Nächster Prüfpunkt ist die Wahl von Distanzschüssen trotz erreichbarer besserer Abschlussorte.

### Korrektur 4M · Dribbling, Torsicht, Vollspann und Vorteil

- **ME-03, ME-10 bis ME-13, ME-22.** Vor Distanzschüssen prüft der Ballführende den kürzesten zeitgleichen Abstand zu beobachteten Gegenspielern bis zur nächsten Entscheidung. Seitlich kreuzende Gegner auf gleicher Höhe zählen mit. In Zweikampfnähe entfällt der Bonus für Raumgewinn. Die Berechnung bleibt auf die bekannte Bewegung und die Vorausschau des Spielers beschränkt.
- **ME-10, ME-12, ME-13.** Liegen beide Schussziele beim Schulterblick ausser Sicht, sinkt die Bewertung des Distanzschusses um eine Spanne der bestehenden Bewertungsunsicherheit. Bei spätem Rückstand nimmt der Spieler das Risiko in Kauf. Das ist eine Modellentscheidung ohne zusätzlichen Zufallszug.
- **ME-14, ME-30, ME-32.** Für den Vollspann aus dem Spiel berücksichtigt die Höhenberechnung vor der Ausführungsstreuung die Schwerkraft und den Luftwiderstand in zwei Durchgängen. Bei 29 geraden Probeschüssen zwischen 14 und 28 m sank der Median des absoluten Höhenfehlers von 412 auf 21 mm. Das ist ein isolierter Flugtest.
- **ME-24, ME-26, ME-52.** Beim Halten zählt der Ort des festgehaltenen Spielers. Geht der Ball sofort ins Aus und erhält der Gegner die Spielfortsetzung, zählt der bis zum Aus gewonnene Raum für die Vorteilsregel. Ein Abschluss oder eine erkämpfte Ecke bleiben bestehen.
- **ME-04, ME-81.** 68 neue Testfälle. In den Einzelversuchen scheiterten anfangs sechs von zwölf Laufprüfungen, vier von acht Sichtprüfungen, sechs von sechs Schussprüfungen und 16 von 20 Prüfungen zu Halten und Vorteil. Acht von zwölf weiteren Grenzfällen deckten Fehler bei gleicher Höhe und beim Ausball auf. Abschliessend 561/561 gezielte Tests bestanden. Nur die bisherige Verlaufsreferenz wich im ersten Gesamtlauf des endgültigen Codes ab. Zwei unabhängige Aufrufe bestätigten den neuen Verlauf.
- Alle 30 Szenen bestanden ab 42 mit je 100 und ab 2242 mit je 500 Versuchen. Auch die ersten 100 ab 2242 bestanden, bei Szene 9 genau an der Untergrenze von 3/100. Die Unity-CLI prüfte 233 Dateien ohne Warnung oder Fehler. Die Messung auf dem Mac bleibt offen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110840 Schritte · 32685 Ereignisse · 2:0 · 5179B7324A48FAEC2A061352B3532477B11967D4A69E2B6920CCAA95D16B0475
Test Run Successful.
Total tests: 1131
     Passed: 1131
 Total time: 35.7058 Seconds
```

### Entwicklungsmessung 4M

**[4M mit `d8649eb`](Abnahme-E1/Runde-11/README.md) bleibt gesperrt.** 58/73 erfüllt, 14 verfehlt, menschliche Sichtprüfung offen. Der erneute Test aus dem entpackten Projekt bestand mit 1 131/1 131 Tests in 53,2108 Sekunden. Alle 396 Ligaverläufe stimmten in beiden Modi und in der unabhängigen Nachrechnung überein. Bei 500 weiteren Stärkespielen und der Liga ergab die höchste Gruppe 100/112 Siege. Alle 51 Attribute und neun Anweisungen wirkten messbar. Die beste von 27 Taktiken erreichte 50 Siege in 100 Spielen. 100 Pressingpaare erfüllten alle drei Vergleiche. 200 Zielschritte aus 157 Partien wurden technisch nachgespielt.

Die Tore stiegen von 924 auf 968, die Strafraumschüsse von 4 978 auf 5 115. Die Schüsse aufs Tor sanken von 3 032 auf 3 027. Die Heimsiegquote fiel auf 40,40 %. Sieben von 36 Team-Saisons enthalten neun Überschreitungen der Mustergrenze, höchstens 4/15 oder 26,67 %. Alle [33 Tore aus 31 Partien](Abnahme-E1/Runde-11/Tore-4M.md) sind für ME-82 dokumentiert. Da die Grenzverletzungen in den abgeschlossenen Serien bestehen bleiben, steht der Freigabelauf über mindestens 10 000 Ligapartien je Modus weiter aus. Menschliche Sichtprüfung und Mac-Nachweis fehlen.

**Zwei getrennte Versuche im Prüfarchiv.** 4M übersieht die erlaubte Handaufnahme des eigenen Torhüters nach einem Block. Die isolierte Änderung bestand 12/12 gezielte Tests und änderte vier der ersten 24 Verläufe. Beide untersuchten Tore bei 419 und 434 blieben bestehen. Die vollständige Prüfung der Torhüteränderung ist offen. Bei 9 073 Bodenduellen in 36 Partien von 4M gab es keine Grätsche. Der getrennte Versuch mit grösserer Reichweite bestand 96/96 gezielte Tests und 30/30 Szenen. Er wurde wegen 4,89 gelben Karten und nur 0,11 Strafstössen je Spiel verworfen. Beide Versuche sind vom gemessenen Projekt getrennt. Die Vorgaben bleiben unverändert.

### Korrektur 4N · Grätschen, Abpraller und Deckung

- **ME-26, ME-52.** Bei normaler Zweikampfhärte kann ein Feldspieler aus mehr als 1,25 m Entfernung grätschen, wenn Ball und Gegner sichtbar sind und Annäherung sowie Einsatz ausreichen. Kann er einen Schritt später beide im Stehen erreichen, läuft er mit. Dafür schreibt er die beiden Bewegungen getrennt fort. Im Strafraum und nach einer Verwarnung gelten weiterhin die bisherigen Abschläge. Die Risikoformel ist unverändert.
- **ME-31, ME-41, ME-52.** Nach einem körperlichen Block berücksichtigt die Simulation den Torhüter des betroffenen Strafraums. Der Zeitpunkt der Abwehr und das Ballalter begrenzen die Ausnahme auf den aktuellen Ballflug. Die erste Parade startet die Frist von fünf Schritten für die zweite Parade erneut. Tests prüfen auch flache Rückpässe und beabsichtigte Klärungen.
- **ME-10, ME-12, ME-13, ME-22.** Bei einer Ballannahme im Vorwärtslauf zählt die mögliche Verbesserung der Schussposition. Für die erste Vorlage muss der Ball im nächsten Schritt in 1,25 m Reichweite bleiben. Ein bekannter Gegner innerhalb von 3 m kann sie bedrohen. Diese Modellannahme verbindet die Reichweiten für Ballkontakt und Zweikampf. Die Kontrollen für eng gedeckte Spieler und Schüsse bei Rückstand bestanden unverändert.
- **ME-16.** Nach einem Schuss hält der bisherige Bewacher im eigenen Strafraum die lokale Deckung eines bekannten Angreifers, sofern er den Ball nicht selbst abfängt. Die Übergabe an einen besser stehenden Mitspieler bleibt möglich. Vier gespiegelte Fälle zeigten vorher die verfrühte Rückkehr in die Grundformation.
- **ME-04, ME-81.** 56 neue Tests. Zunächst scheiterten acht von 22 Prüfungen zu Grätschen und Handaufnahme. Die erste Torhüterkorrektur verfehlte beide Prüfungen zum Nachfassen. Beim Versuch zur Ballannahme scheiterten zunächst vier von 18 Prüfungen. Der erste Entwurf widersprach einem bestehenden Test für enge Deckung. Nach Korrektur bestanden 585/585 gezielte Prüfungen dieses Versuchs. Im kombinierten Stand bestanden 725/725 gezielte Tests. Vor der Erneuerung der Referenz wich im Gesamtlauf ausschliesslich der alte Verlauf ab. Zwei Kontrollläufe lieferten dieselbe neue Prüfsumme.
- Je 30/30 Szenen bestanden ab 42 mit 100 und ab 2242 mit 500 Versuchen, einschliesslich der ersten 100 ab 2242. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnung. Die Editor- und Gerätemessungen auf dem Mac bleiben offen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111320 Schritte · 31106 Ereignisse · 3:0 · 77487400D7B7F2FC2B8A6111B275F52F04B53320B76762EE5B198C969502771E
Test Run Successful.
Total tests: 1187
     Passed: 1187
 Total time: 36.9760 Seconds
```

### Entwicklungsmessung 4N · 16. Dezember 2026

**[4N mit `e58f265`](Abnahme-E1/Runde-12/README.md) bleibt gesperrt.** 59/73 Kriterien erfüllt, 13 verfehlt und die menschliche Sichtprüfung offen. Im frisch entpackten Projekt bestanden erneut 1 187/1 187 Tests in 1,3911 Minuten. Die drei Serien der ersten Schweizer Liga stimmen in allen 396 Verläufen zwischen beiden Modi und der separaten Nachrechnung überein. 500 zusätzliche Stärkespiele, 27 Taktiken mit je 100 Spielen, 100 Pressingpaare und je 100 Versuche für alle 51 Attribute und neun Anweisungen sind ausgewertet.

Die Strafraumschüsse erreichen 55,13 % und die Verwarnungen 3,79 je Partie. 6 896 Grätschen wurden in 101 867 räumlich auswertbaren Bodenduellen beobachtet, keine im Strafraum. Bei normaler Härte blieb dort der Einsatzwert unter der Grätschschwelle. Die Zahl der Tore sank von 968 auf 890. In elf von 36 Team-Saisons gab es 18 Überschreitungen der Mustergrenze, höchstens 3/12 oder 25 %. Alle [63 betroffenen Tore aus 50 Partien](Abnahme-E1/Runde-12/Tore-4N.md) sind mit Zielschritten für den Debugger dokumentiert.

**Getrennter Versuch zu ME-30 und ME-25.** Die Eckbälle von Verein 1 erreichen die Höhe von 1,68 m im freien Sinkflug bei 301 von 301 Hereingaben vor dem Ziel. In der isolierten Korrektur bestanden nach acht anfänglichen Fehlern 71 gezielte Tests, 1 701 Rasterpunkte und 30 Szenen. In 396 Paarungen je Modus stieg der Kopfballanteil an den Toren auf 27,27 % und der höchste Musteranteil auf 30 %. Die Variante gehört nur zum Prüfarchiv. Vor einer Übernahme sind die Abschlüsse am langen Pfosten, die Luftduelle und die Reaktion des Torhüters zu prüfen.

Die 200 technischen Wiedergaben aus 157 Partien stimmen mit der Simulation überein. Alle 200 menschlichen Bewertungen, der Freigabelauf mit mindestens 10 000 Ligapartien je Modus und der Nachweis auf dem Mac stehen aus. Zusätzliche Spiele beheben keine Verletzung der Mustergrenze in einer bereits abgeschlossenen Saison. ME-07 und ME-83 bleiben verbindlich.

### Korrektur 4O · Hohe Ecken und Kopfballspiel

- **ME-30 und ME-33.** Die Eckballflanke wird vor der Streuung mit der Schwerkraft und dem Luftwiderstand der Simulation bis zur Zielebene vorausberechnet. Die waagrechte Richtung und Stärke bleiben erhalten. Nur für Ecken entfällt die gemeinsame Obergrenze für den senkrechten Impuls von 590 mm je Schritt. Bei 1 701 ungestreuten Flügen erreichte der Ball die Zielebene vor dem ersten Aufprall in 1,634 bis 1,715 m Höhe. Das Ziel von 1,68 m lag jeweils innerhalb des Ballradius von 11 cm.
- **ME-25.** Vor der Auswahl des nächsten Spielers je Team wird geprüft, wer die Ballhöhe tatsächlich erreichen kann. Ein zu kleiner Verteidiger blockiert keinen sprungstärkeren Mitspieler mehr. Im isolierten Eckversuch aus 4N fehlte bei neun von 24 protokollierten Luftduellen nach Ecken von Verein 1 ein erreichbarer Gegner. Die neun Szenen wurden anhand beider Verlaufshashes überprüft.
- **ME-40 bis ME-42.** Ein Torhüter verfolgt hohe Hereingaben mit der Flugphysik bis auf Fanghöhe. Bei mehr als 14 Schritten Restflug oder unzureichender Antrittsstrecke sichert er den Winkel. Im früheren Eckversuch verwechselte er das Ende des Vorhersagefensters mit dem Fangpunkt. Bei Startwert 49 war der Ball dort noch 6,708 m hoch.
- **ME-32.** Bei einem gestreckten Kopfabschluss bleibt ein Teil der relativen Querbewegung und der senkrechten Ballbewegung erhalten. Die Wirkung setzt jenseits von 45 cm horizontalem Abstand ein und hängt von Abstand und Kopfballtechnik ab. Ein körpernaher Abschluss behält den bisherigen Impuls. Die Abstufung ist eine Modellannahme. Sie ändert weder Zahl noch Reihenfolge der Zufallsziehungen.
- **ME-04 und ME-81.** 36 neue Tests. Zuerst scheiterten 8 von 8 Eckballtests, 6 von 8 zur Auswahl im Luftduell, 8 von 8 zur Torwartposition und 10 von 12 zum Kopfballkontakt. Zusammen bestanden 799 gezielte Prüfungen. Im ersten Gesamtlauf wich allein die alte Referenz ab. Zwei unabhängige Durchläufe lieferten dieselbe neue Prüfsumme. Je 30 Szenen bestanden 100 Versuche ab 42 und 500 ab 2242, einschliesslich der ersten 100 der zweiten Reihe. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110920 Schritte · 32411 Ereignisse · 2:0 · C819AB66C493423EDE0D01F27317C3818F45317DAFE8887E24340600F5B833E7
Test Run Successful.
Total tests: 1223
     Passed: 1223
 Total time: 38.0114 Seconds
```

### Entwicklungsmessung 4O · 16. Dezember 2026

**[4O mit `09ce90d`](Abnahme-E1/Runde-13/README.md) bleibt gesperrt.** 63/73 Kriterien erfüllt, neun verfehlt, menschliche Sichtprüfung offen. Im entpackten Archiv bestanden erneut 1 223/1 223 .NET-Tests in 1,0961 Minuten. Bei 396 Partien je Modus gab es keine Abweichung zwischen Vollsimulation, Schnelllauf und der separaten Wiederholung. Von 27 Taktiken siegte die stärkste in 46 von 100 Partien. Die Prüfungen der 100 Pressingpaare, 51 Attribute und neun Anweisungen bestanden.

Vier Zielwerte kommen gegenüber 4N hinzu. 32,58 % Auswärtssiege, 32,27 % Schüsse aufs Tor, 77,65 % Strafstossverwertung und 105 Siege des stärkeren Teams in 112 Spielen bei über 35 Punkten Unterschied. Für die Stärkekurve wurden 500 zusätzliche Partien gespielt. Die Kopfballquote beträgt 17,83 %. Der Kandidat erzielt 886 Tore, davon 158 per Kopf. Das sind 2,24 Tore pro Partie bei 44 torlosen Spielen.

Die [50 betroffenen Tore aus 43 Spielen](Abnahme-E1/Runde-13/Tore-4O.md) verteilen sich auf 13 Überschreitungen in zwölf Team-Saisons, maximal 2/8 oder 25 %. 200 technische Wiedergaben aus 157 Partien stimmen überein. Die menschliche Beurteilung aller 200 Situationen, die Mac-Prüfung und der Freigabelauf mit mindestens 10 000 Ligapartien je Modus stehen weiter aus. Zusätzliche Serien ändern eine Verletzung der Mustergrenze in einer abgeschlossenen Saison nicht. ME-07 und ME-83 gelten weiter.

**Getrennte Versuche.** Mit gemeinsam begrenzter seitlicher und senkrechter Torwartreichweite fallen in den gleichen 396 Paarungen 971 Tore bei 26 torlosen Spielen. Die Schüsse aufs Tor sinken auf 31,49 %, die Ecken auf 4,06 je Team und Spiel. In einer getrennten Wiederholung mit Startwert 393 behält Spieler 327 bei einem aufgeschobenen Pass den Ball und spielt ab. In 4O verliert er die Kontrolle. Die Ligawirkung dieser zweiten Änderung ist offen. Beide Änderungen sind ausschliesslich im Prüfarchiv dokumentiert.

### Korrektur 4P · Diagonale Paraden, Distanzschüsse und Ballmitnahme

- **ME-41 und ME-42.** Über Schulterhöhe verbrauchen seitliche, senkrechte und vorwärts gerichtete Streckung dieselbe Sprungreichweite. Bei einem 2,25 m hohen Ball nach 24 Schritten erreicht der Torhüter des Prüfaufbaus seitlich 2,83 statt 3,32 m. Auf Schulterhöhe bleiben es 3,32 m. Die Grenzwerte gelten für diesen Torhüter unter den Bedingungen des Versuchs.
- **ME-14 und ME-32.** Für Fussschüsse aus dem Spiel gehen Abschluss und Weitschüsse zwischen 16 und 20 m gleitend in die Ausführungsstreuung ein. Der Zuschlag für die Distanz beginnt bei 18 m mit null. Bei einer Verschiebung des Schussorts von 18 auf 18,001 m änderte sich der horizontale Impuls zuvor um bis zu 752 mm je Schritt. In sechs Testreihen mit je 64 Startwerten bleiben nun beide Komponenten gleich.
- **ME-30 und ME-32.** Vor dem Schlenzer aus dem Spiel berechnet der Schütze Höhe und Vorhalt mit Schwerkraft, Widerstand und abnehmender Drehung. Derselbe freie Flug dient der Höhenberechnung von Eckbällen. In acht kontrollierten Schüssen sank der maximale Abstand zum Ziel bei vollständigem Linienübertritt von 945 auf 71 mm.
- **ME-14.** Der Anteil des Anlaufs in Schussrichtung verringert beim Vollspann und Schlenzer den Richtungs- und Höhenfehler. Querbewegung und Druck vermindern den Vorteil. Der Kontakt bestimmt weiterhin den Impuls. Die Gewichtung und das Intervall von 16 bis 20 m sind Modellannahmen.
- **ME-22.** Verschiebt der Spieler einen zugelaufenen Pass in den Fuss oder in den Lauf, verfolgt er den rollenden Ball weiter. Die vorhandene Frist zur Entscheidung begrenzt die Bewegung. Ein zu schneller Ball bleibt unerreichbar.
- **ME-04, ME-81 und QS-01.** 34 zusätzliche Tests. Vor der jeweiligen Korrektur scheiterten sechs Prüfungen zur Parade, vierzehn zum Schuss, zwei zur Ballmitnahme und vier zum Anlauf. Danach bestanden 494 gezielte Prüfungen. Im ersten Gesamtlauf wich nur die Referenz der Partie 42 ab. Zwei getrennte Durchläufe ergaben dieselbe neue Prüfsumme. Alle 30 Szenen bestanden 100 Versuche ab 42 und 500 ab 2242 sowie die ersten 100 Versuche der zweiten Reihe separat. Die Unity-CLI prüfte 233 Dateien ohne Warnung oder Fehler.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110280 Schritte · 31451 Ereignisse · 1:0 · 5FAC6CD2E31A90B535B33D9A44D1C1201ADBFC19E49487745459397F7DB54B90
Test Run Successful.
Total tests: 1257
     Passed: 1257
 Total time: 51.1518 Seconds
```

### Entwicklungsmessung 4P · 16. Dezember 2026

**[4P mit `700fbee`](Abnahme-E1/Runde-14/README.md) bleibt gesperrt.** 62 von 73 Kriterien erfüllt, zehn verfehlt und die Sichtprüfung offen. Gegenüber 4O liegt die Quote der Platzverweise neu im Zielbereich. Dafür liegen 28,28 % Remis und 54,9931 % Schüsse aus dem Strafraum ausserhalb der Grenzen. Im entpackten Projekt bestanden erneut 1 257 von 1 257 Tests in 1,4125 Minuten.

- **Hauptmessung.** 396 Spiele je Modus ab 42 mit identischen Ereignisverläufen und zusätzlicher Nachrechnung jeder Partie. 999 statt 886 Tore, davon 145 statt 95 nach Abschlüssen ausserhalb des Strafraums. 33,47 % der Schüsse gehen aufs Tor. 39 statt 44 Partien bleiben torlos. 27 Taktiken mit je 100 Spielen, 100 Pressingpaare, 51 Attribute und neun Anweisungen bestehen. 500 weitere Spiele zählen nur für die Stärkekurve.
- **Muster.** [Drei Kopfballtore aus zwei Partien](Abnahme-E1/Runde-14/Tore-4P.md) überschreiten in Serie 2 bei Verein 9 mit 3 von 14 Treffern die Grenze. In allen drei Fällen war der nächste gegnerische Feldspieler über einen Meter vom Ball entfernt. 5 350 Spielerpositionen, 611 Ballschritte und die zehn zugehörigen vollständigen Partien wurden überprüft.
- **Unabhängige Gegenprobe.** Je Stand und Modus 396 weitere Spiele ab 1042, getrennt ausgewertet. In 4P fallen 1 011 Tore gegenüber 874 in 4O. Sieben statt zwölf Team-Saisons überschreiten 15 %. [Alle 29 Tore dieser Gruppen](Abnahme-E1/Runde-14/Tore-Gegenprobe.md) sind abrufbar. Nur 43 von 70 Strafstössen werden verwandelt. Diese Stichprobe umfasst keine zusätzlichen Nachweise zu Taktik, Stärke oder Sichtprüfung.
- **Offen.** Alle 200 ausgewählten Zielschritte aus 157 Spielen technisch erreicht. 0 von 200 menschlich beurteilt. Der Lauf über mindestens 10 000 Partien je Modus, der Mac-Vergleich und die Leistungsprüfung bleiben offen. Weitere Spiele können die Überschreitung einer abgeschlossenen Saison nicht aufheben. Kein Wechsel in Paket 5.

### Korrektur 4Q · Zweikämpfe, hohe Flanken und Wahl der Torecke

- **ME-24, ME-26 und ME-52.** Verteidiger werden bereits vor dem eigenen Strafraum vorsichtiger. Die Übergangszone entspricht der Reichweite einer Grätsche von 1,52 m. Eine Verwarnung senkt das Risiko auch im Strafraum. Bei hohem Tempo bleibt ein Anteil für den Zusammenprall. Bei je 10 000 gleichen Zweikämpfen ergeben sich auf der Strafraumlinie und einen Millimeter ausserhalb je 197 Fouls. Zuvor waren es 133 und 462. Für den Strafstoss zählt weiterhin der Kontaktort.
- **ME-16 und ME-25.** Die Vorausschau für den ersten Kopfball verwendet dieselben 980 mm wie die Prüfung des Kontakts. Für eine Übergabe muss der nähere Mitspieler die Höhe des Balls zum errechneten Zeitpunkt erreichen. In den vier gespiegelten Situationen mit 84 mm fehlender Reichhöhe geht der Verteidiger selbst zum Ball.
- **ME-10 und ME-12.** Bei einem Abschluss kann der Spieler gegen die Laufrichtung eines sichtbar kreuzenden Torhüters oder Feldspielers zielen. Die erste Fassung bezog den vermuteten Block bereits in die Wahl der Aktion ein. In Szene 8 führten nur 114 von 500 Angriffen zu einem Schuss. Nach der Trennung von Entscheidung und Zielwahl sind es 165 von 500. Die acht isolierten Prüfungen zur Querbewegung ergeben je 16 statt 8 Schüsse in die freie Ecke bei 16 Versuchen. Sie prüfen die Zielwahl vor der Ausführung.
- **ME-04, ME-81 und QS-01.** 74 zusätzliche Testfälle, davon 30 für die zweite Szenenreihe. Vor der jeweiligen Korrektur scheiterten zwölf Prüfungen zum Zweikampf, acht zur Flanke, acht zur Querbewegung, vier zur Bewertung und eine zur Verteilung. Alle 30 Szenen bestehen 100 Versuche ab 42 und 500 ab 2242. Die ersten 100 ab 2242 bestehen auch separat. Die Grenzwerte sind unverändert. Im Gesamtlauf vor Aktualisierung der Referenz wich nur Partie 42 ab. Zwei Kontrollläufe ergaben dieselbe neue Prüfsumme. Die Unity-CLI meldete bei 233 Dateien weder Warnungen noch Fehler.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111800 Schritte · 33807 Ereignisse · 4:0 · 43FE15FBA50D3C4FF2EC3B741AE734105C9181D28EB169472D3B9A4517A06DC5
Test Run Successful.
Total tests: 1331
     Passed: 1331
 Total time: 1.1935 Minutes
```

### Entwicklungsmessung 4Q · 16. Dezember 2026

**[4Q mit `8bbee57`](Abnahme-E1/Runde-15/README.md) bleibt gesperrt.** 62 von 73 Kriterien erfüllt, zehn verfehlt und die menschliche Sichtprüfung offen. 25 % Remis und 7,58 % torlose Spiele liegen neu im Zielbereich. 35,86 % Auswärtssiege und 20,66 % Kopfballtore liegen neu darüber. Beim Commit und im entpackten Projekt bestanden nochmals je 1 331 Tests.

- **Hauptmessung.** 396 Ligapartien je Modus ab 42 und 396 separat nachgespielte Verläufe ohne Abweichung. 1 026 Tore, vier zu wenig für 2,6 pro Spiel. 85 Strafstösse nach Bodenzweikämpfen und vier nach weiteren Fouls. Die Stärkekurve mit 500 Zusatzpartien, 27 Taktiken zu je 100 Partien, 100 Pressingpaare, 51 Attribute und neun Anweisungen erfüllen die jeweiligen Kriterien.
- **Angriffsmuster.** Vier von 36 Team-Saisons über 15 %. [19 Tore aus 17 Partien](Abnahme-E1/Runde-15/Tore-4Q.md) wurden bis zur Torlinie geprüft. 196 identische Beobachtungen aus 4P führen in 4Q zu 71 statt 66 rechtzeitigen Kopfballprognosen. Bei den sechs auffälligen Eckballtoren von Team 12 stand jedes Mal ein Gegner in Kopfballreichweite. 13 498 Spielerpositionen und 1 476 Ballschritte aus 20 Partien geprüft.
- **Gegenprobe.** 396 weitere Ligapartien je Modus ab 1042, getrennt gerechnet. 983 statt 1 011 Tore in 4P, 94 von 110 Strafstössen verwandelt. Zehn von 36 Team-Saisons über 15 %. [37 Tore aus 33 Partien](Abnahme-E1/Runde-15/Tore-Gegenprobe.md) im Debugger abrufbar. Fünf der elf Überschreitungen betreffen Strafstösse mit der Innenseite.
- **Offen.** 200 von 200 Zielschritten aus 157 Partien technisch wiedergegeben, 0 von 200 durch Menschen beurteilt. Der nächste Versuch sollte die wiederkehrenden Kopfballtore trotz Luftduellen, die Treffsicherheit bei Strafstössen und die Ausbeute aus Distanzschüssen prüfen. Der Freigabelauf über mindestens 10 000 Partien je Modus, der Mac-Vergleich und die Leistungsmessungen stehen aus. Die bereits abgeschlossenen Saisons überschreiten die Mustergrenze. Kein Wechsel in Paket 5.

### Korrektur 4R · Effet beim Strafstoss, Absprung und Distanzschüsse

- **ME-14, ME-30 und ME-32.** Der Schütze berücksichtigt beim angeschnittenen Strafstoss den abklingenden Effet und den Luftwiderstand vor der Ausführungsstreuung. Bei einem kontrollierten Schlenzer auf 3 m neben die Tormitte sank die Abweichung am Tor von 191 auf 29 mm. Die drei Zufallsziehungen für Richtung, Schärfe und Höhe bleiben erhalten.
- **ME-25 und ME-32.** Nahe der maximalen Sprunghöhe bleibt beim Kopfball ein Teil des Quer- und Sinkimpulses erhalten. Die Prüfung verwendet dieselbe Reichweite wie das Luftduell. Der erste Versuch setzte die Flugzeit der Flanke vorzeitig auf null. Zwei gespiegelte Tests über den Spielschritt zeigten die identische Ablenkung bei früher und später Ankunft. Jetzt beginnt die neue Flugzeit erst nach dem Kopfball. Bei der Flanke in positiver Querrichtung sinkt der seitliche Impuls bei längerer Vorbereitung von 160 auf 134 mm pro Schritt.
- **ME-14 und ME-32.** Eine eigene flache Vorlage kann über bis zu fünf Schritte die Streuung von Richtung und Höhe bei Vollspann und Schlenzer senken. Der Effekt setzt zwischen 16 und 20 m fliessend ein. Technik, Differenz zum Balltempo, Reichweite und Druck begrenzen den Vorteil. Bei einem freien geraden Schuss aus 22 m sank die Summe der absoluten Höhenfehler über 128 gleiche Startwerte von 9 258 auf 4 550 mm pro Schritt, gemessen an der vertikalen Anfangsgeschwindigkeit. Kein Eingriff in Torentscheidung, Zielkorridore oder Musterzählung.
- **ME-04, ME-81 und QS-01.** 26 zusätzliche Tests. Vor den jeweiligen Korrekturen scheiterten zwei Prüfungen zum Strafstoss, acht zur Sprunghöhe, zwei zur Flugzeit und vier zum Distanzschuss. Alle 30 Laborszenen erfüllen ihre Vorgaben bei je 100 Versuchen ab 42 und 500 ab 2242 sowie in den ersten 100 ab 2242. Im ersten Gesamtlauf wich nur die bisherige Verlaufsreferenz ab. Zwei Kontrollläufe für Partie 42 ergaben dieselbe neue Prüfsumme. Die Unity-CLI prüfte 233 Dateien ohne Warnungen und Fehler.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111360 Schritte · 33437 Ereignisse · 3:0 · E67AB402B3C182A35EC2009612129439FC016A4915D24C48E67DECAA247E9469
Test Run Successful.
Total tests: 1357
     Passed: 1357
 Total time: 1.0029 Minutes
```

### Entwicklungsmessung 4R · 16. Dezember 2026

**[4R mit `2ca8738`](Abnahme-E1/Runde-16/README.md) bleibt gesperrt.** 64 von 73 Kriterien erfüllt, acht verfehlt, menschliche Sichtprüfung offen. Die 15-%-Grenze wurde in abgeschlossenen Saisons überschritten. Die Messung zählt nicht als Abnahme über mindestens 10 000 Partien. Paket 5 und die spielbare Karriere bleiben gemäss ME-07 und ME-83 gesperrt.

- **Hauptmessung ab 42.** 396 Ligaspiele in beiden Modi, 1 055 Tore, 2,664 je Partie, 190 Kopfballtore (18,01 %). 161 Heimsiege und 107 Remis, 4,237 Ecken je Team, 76 Strafstösse mit 54 Treffern sowie 54,617 % der Schüsse aus dem Strafraum verfehlen die Vorgaben. 119 Treffer aus 3 803 Schüssen ausserhalb des Strafraums ohne direkte Freistösse. 117 davon gehören zur Teilmenge mit separat berechnetem freien Ballflug.
- **Muster.** [47 Treffer aus 38 Spielen](Abnahme-E1/Runde-16/Tore-4R.md) betreffen 14 Gruppen in zehn von 36 Team-Saisons gegenüber vier betroffenen Team-Saisons in 4Q. Bei Team 8 erzielt Spieler 387 vier Eckballtore ohne Luftduell. Die vier Fälle wurden anhand der Positionen und Reichweiten aller aktiven gegnerischen Feldspieler geprüft.
- **Gegenprobe ab 1042.** Weitere 396 Spiele je Modus. 1 039 Tore, davon 205 Kopfbälle und 88 verwandelte Strafstösse bei 105 Versuchen. [32 Treffer aus 27 Spielen](Abnahme-E1/Runde-16/Tore-Gegenprobe.md) betreffen acht Gruppen in fünf von 36 Team-Saisons. Keine Zusammenlegung der Stichproben.
- **Nachweise.** Voll- und Schnelllauf stimmen in beiden Reihen in allen Verläufen überein. 200 automatische Wiedergaben in 157 verschiedenen Partien geprüft. Die menschliche Bewertung ist bei allen offen. Die Auswertung der Tore ohne zugeordneten Schuss berücksichtigt jetzt die Reihenfolge bei Auswechslungen im Torschritt. Der Git-Test und der Test aus dem entpackten Quellarchiv bestanden mit je 1 357 Tests. Kein Unity-Editor oder Mac-Lauf für 4R.
- **Nächste Untersuchung.** Verteidiger nach Ecken bei der Übergabe von Gegenspielern beobachten und die Ballgewinne vor wiederholten schnellen Vollspannschüssen auswerten. Szeneneingaben, Musterdefinition und Grenzwerte bleiben unverändert.

### Korrektur 4S · Übergabe von Flanken und Absicherung zentraler Konter

- **ME-10, ME-16, ME-20 und ME-25.** Der Verteidiger schätzt die Reichweite eines näheren Mitspielers bei einer Flanke mit derselben Bewegungsrechnung wie die eigene. Für die Position und Geschwindigkeit des Mitspielers zählt seine letzte Beobachtung. Im Versuch mit vier verbleibenden Schritten und 1 154 mm Abstand zum Kontaktpunkt erreichen die langsamen Spieler 1 050 bzw. 1 060 mm. Der erste Spieler behält den Abfanglauf bei. Bei 1 210 bzw. 1 250 mm überlässt er die Flanke dem Mitspieler.
- **ME-16.** Beim Decken einer Flanke zielen die Verteidiger auf die ballseitige Schulter in Kopfballreichweite. Ein Innenverteidiger kalkuliert den Lauf des Angreifers dabei einmal. In acht gespiegelten Szenen liegen die gewünschten Abstände zur fortgeschriebenen Position jetzt bei 684–975 mm gegenüber 1 209–2 122 mm. Die tatsächliche Bewegung unterliegt weiter Beschleunigung und Kontaktregeln.
- **ME-10 und ME-16.** Bei einem sichtbaren zentralen Dribbling zum eigenen Tor kann der nächste torseitige Feldspieler den Schussweg schliessen, wenn der Verfolger zurückliegt. Ein sichtbarer Mitspieler in Zweikampfentfernung oder eine eng bewachte zweite Spitze näher am Tor verhindern den zusätzlichen Lauf. Im gespiegelten Versuch liegt das Laufziel 6 m vor dem Angreifer in der Schussbahn. Der erste Versuch zur Eckendeckung löste auch beim Zurückkehren zur Linie gelegentlich einen Sprint aus. Zwei Tests belegen den Fehler. Bei stehendem Gegner bleibt das Tempo nach der Korrektur bei 145 mm pro Schritt.
- **ME-04, ME-81 und QS-01.** 26 neue Testfälle. Vor den Korrekturen scheiterten vier Prüfungen zur Übergabe, sechs zur Absicherung, acht zum Deckungsabstand und zwei zur Abwehrlinie. Alle 30 Szenen erfüllen die Grenzen bei je 100 Versuchen ab 42 und 500 ab 2242 sowie in den ersten 100 ab 2242. Vor der Aktualisierung der Verlaufsreferenz wich nur Partie 42 ab. Zwei Ausführungen bestätigten die neue Prüfsumme. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnung.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110840 Schritte · 32749 Ereignisse · 2:0 · E11DDCA5014A27FF0C3CB6D7BA393DE498361261A997D6503760925EA12FC6C1
Test Run Successful.
Total tests: 1383
     Passed: 1383
 Total time: 1.0619 Minutes
```

### Entwicklungsmessung 4S · 16. Dezember 2026

**[Stand 4S mit `0d5a44e`](Abnahme-E1/Runde-17/README.md) bleibt gesperrt.** 62 von 73 Kriterien sind erfüllt, zehn verfehlt und die menschliche Sichtprüfung ist offen. In abgeschlossenen Saisons überschreiten mehrere Angriffsmuster 15 %. Zusätzliche Spiele anderer Saisons können das nicht korrigieren. Die Abnahme über mindestens 10 000 Ligaspiele steht aus. ME-07 und ME-83 sperren Paket 5 und die spielbare Karriere.

- **Hauptmessung ab 42.** 396 Spiele je Modus, 939 Tore, 180 Heimsiege, 104 Remis und 112 Auswärtssiege. Die Ergebnisquoten und 71 verwandelte Strafstösse bei 91 Versuchen liegen im Ziel. 2,371 Tore pro Partie liegen unter der Vorgabe. [34 Treffer aus 28 Spielen](Abnahme-E1/Runde-17/Tore-4S.md) verteilen sich auf elf Gruppen in acht von 36 Team-Saisons über der Mustergrenze. Der grösste Anstieg der Siegquote beträgt mit 500 zusätzlichen Stärkepaarungen 28,144 Prozentpunkte.
- **Gegenprobe ab 1042.** Separate 396 Spiele je Modus, 977 Tore, davon 202 per Kopf. [31 Treffer aus 28 Spielen](Abnahme-E1/Runde-17/Tore-Gegenprobe.md) betreffen neun Gruppen in sieben von 36 Team-Saisons. Gegenüber 4R sind in der Hauptreihe zwei Team-Saisons weniger und in der Gegenprobe zwei mehr betroffen.
- **Abwehr und Abschlüsse.** 453 identische Stellungen mit je 1 260 Entscheidungen pro Build und Versuch. Mit den bisherigen Sichtungen stimmen in 4R alle 177 Konterentscheidungen für Ziel, Tempo und Deckung des Schützen mit der Partie überein. In zwölf der 18 auffälligen Eckballtore von 4S fehlt ein Feldspieler im Radius von 1 m. Zwischen 11 und 20 m vor dem Tor gibt es in der Mitte nach Dribblings 661 Schüsse weniger als in 4R. Diese beiden Situationen werden getrennt weiter untersucht.
- **Nachweise.** Alle 396 Verläufe je Reihe stimmen in Voll- und Schnelllauf überein. 200 technische Wiedergaben in 157 Partien überprüft, alle menschlichen Bewertungen offen. 27 Taktiken zu je 100 Partien, 100 Pressingpaare, 51 Attribute und neun Anweisungen bestanden. Kein Unity-Editor oder Mac-Lauf für 4S.

Ausgabe des Tests aus dem entpackten Quellarchiv und der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1383
     Passed: 1383
 Total time: 1.1859 Minutes
Bericht/report.md · 396 Partien je Modus · 62/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 468 s
```

### Korrektur 4T · Schuss nach einer Vorlage, Blick zur Flanke und Absicherung

- **ME-10 und ME-12.** Beim Dribbling in den letzten 32 m bewertet ein Spieler eine enge Schussbahn vom beobachteten Ballort. Der Ball muss vor oder neben dem Spieler in höchstens 1,25 m liegen. Beide anvisierten Torecken müssen sichtbar sein. Der Spieler berücksichtigt die frische Querbewegung des Gegners. In den vier gespiegelten Versuchen schiesst er nach einer seitlichen Vorlage von 96 cm in die freie Ecke. Zuvor hielt er in allen vier Fällen den Ball.
- **ME-10, ME-16 und ME-25.** Bei der Hereingabe behält ein laufender Verteidiger einen kürzlich in Deckungsnähe gesehenen Gegner im Blick, auch wenn dessen erwarteter Lauf knapp aus dem Nahbereich führt. Bei der nachgestellten Ecke aus 4S, Startwert 267, sieht der Verteidiger den Ball in Schritt 13 des Tests wieder. Vorher stammte die letzte Beobachtung noch aus Schritt 1. Eine verdeckte Ablenkung bleibt unbekannt.
- **ME-16 und ME-20.** Der absichernde Spieler prüft, ob er die Schussbahn mit seinem Antritt, Tempo und Bremsweg noch rechtzeitig erreichen kann. Wenn der erste Verfolger den Ballführenden voraussichtlich bis zur nächsten Vorlage stellen kann, bleibt der zweite Verteidiger bei seiner normalen Aufgabe. Bei 4 m seitlichem Abstand und zehn Schritten Zeit übernimmt der bereits einlaufende Spieler. Wer zunächst umkehren muss, bleibt in seiner Position.
- **ME-04, ME-81 und QS-01.** 24 neue Fälle. Vor der jeweiligen Korrektur scheiterten sechs Tests zum Abschluss, sechs zur Ballsichtung und zehn zur Absicherung. Für die Richtungswechsel wurde die Stellung des ersten Verfolgers im Test präzisiert, damit der zweite Verteidiger tatsächlich absichert. Die Endfassung der zehn Tests scheiterte am vorherigen Zwischenstand. Alle 30 Szenenreihen bestanden mit je 100 Startwerten ab 42, 500 ab 2242 und separat den ersten 100 ab 2242. Im vollständigen Vorlauf wich nur die Referenz für Partie 42 ab. Zwei übereinstimmende Läufe belegen die neue Prüfsumme. Die strikte Unity-Projektprüfung meldete bei 233 Dateien keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111800 Schritte · 32680 Ereignisse · 4:0 · 983F0042039D5D04FB24ECB75C4EDE80427B1D8588A86E1B5A9BA303D7282668
Test Run Successful.
Total tests: 1407
     Passed: 1407
 Total time: 54.7881 Seconds
```

### Entwicklungsmessung 4T · 16. Dezember 2026

**[Stand 4T mit `2089795`](Abnahme-E1/Runde-18/README.md) bleibt gesperrt.** 60 von 73 Kriterien sind erfüllt, zwölf verfehlt, die menschliche Sichtprüfung ist offen. Die Mustergrenze wurde in abgeschlossenen Saisons überschritten. Die Entwicklungsmessung zählt nicht als Freigabe über mindestens 10 000 Ligaspiele. ME-07 und ME-83 sperren die Übernahme und die spielbare Karriere.

- **Hauptmessung ab 42.** 396 Spiele pro Modus, 979 Tore, 164 Heimsiege, 95 Remis und 137 Auswärtssiege. 30 torlose Spiele, 544 Treffer nach der Pause und ein maximaler Anstieg der Siegquote um 18,944 Prozentpunkte mit 500 zusätzlichen Stärkespielen liegen wieder im Zielbereich. 2,472 Tore je Spiel sind zu wenig, 22,983 % Kopfballtore sind zu viel. [41 Treffer aus 38 Spielen](Abnahme-E1/Runde-18/Tore-4T.md) betreffen neun Gruppen in neun von 36 Team-Saisons. Drei direkte Freistösse mit dem Vollspann machen 37,5 % der acht Treffer von Team 2 in Serie 3 aus.
- **Gegenprobe ab 1042.** Separate 396 Spiele pro Modus, 1 003 Tore, davon 200 per Kopf. [40 Treffer aus 37 Spielen](Abnahme-E1/Runde-18/Tore-Gegenprobe.md) betreffen 15 Gruppen in zehn von 36 Team-Saisons. Ein Team erzielt sechs Tore aus sechs verschiedenen Mustern. Mit je 16,67 % überschreiten alle sechs die vereinbarte Grenze.
- **Einzelversuche.** Alle 1 131 Entscheidungen zur Absicherung stimmen in 4S mit Ziel, Tempo und Zuteilung der Partien überein. Davon ändern sich 159. Von 947 isolierten Entscheidungen nach Dribbling stimmen 934 mit dem ursprünglichen Verlauf überein. Nur diese gehen in den Vergleich der Aktionswahl ein. In den 396 Partien gibt es nach Dribbling im Zentrum zwischen 11 und 20 m 98 Schüsse mehr und 14 direkt zugeordnete Tore weniger. Bei 87 von 150 Kopfballtoren nach Ecken ist kein gegnerischer Feldspieler im Umkreis von 1 m.
- **Nachweise.** Alle Voll- und Schnellverläufe stimmen je Reihe überein. 200 technische Wiedergaben in 157 Partien geprüft, die menschliche Bewertung steht aus. 27 Taktiken zu je 100 Partien, 100 Pressingpaare, 51 Attribute und neun Anweisungen bestanden. Kein Unity-Editor- oder Mac-Lauf für 4T.

Ausgabe des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1407
     Passed: 1407
 Total time: 1.1668 Minutes
Bericht/report.md · 396 Partien je Modus · 60/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 506 s
```

### Korrektur 4U · Hohe Hereingaben und Stellung des Torhüters · 17. Dezember 2026

- **ME-20, ME-40 bis ME-42 und ME-50.** Bei hohen Flanken in den Torraum berechnet der Torhüter die erste für ihn erreichbare Stelle im Sinkflug. Er prüft die beobachtete Flugbahn über höchstens 46 Schritte mit seinem eigenen Antritt, Abbremsen, Wendekreis und seiner Sprungreichweite. Die Probe verändert weder die laufende Partie noch den Zufallszustand. Der reguläre Kontakt bestimmt anschliessend, ob er den Ball erreicht, fängt oder abwehrt. Bei der nachgestellten Ecke aus Partie 44 gelangt der Torhüter in vier Spiegelungen bis zum Kopfballzeitpunkt an den Ball. Zuvor zielte er zunächst 217 mm weiter zurück.
- **ME-10 und ME-40.** Beim hohen Abspiel von der Grundlinie weg hält der Torhüter zunächst seine Ausgangstiefe. Läuft er einer Flanke entgegen, kann er auf den zuletzt beobachteten Flug zurückblicken. Vier bestehende Tests zeigten eine unzulässige Änderung im Stand. Die Blickkorrektur gilt jetzt nur in Bewegung. Alle vier Tests blieben unverändert und sind grün.
- **ME-10 und ME-12.** Bei einem bereits gewählten Schuss im Strafraum vergleicht der Schütze die seitlichen Abstände beider Bahnen zum aktuell sichtbaren Torhüter. Bei 66 cm Versatz entscheidet er sich in jeder Spiegelung 16 von 16 Mal für die freiere Ecke, zuvor 8 von 16 Mal. Ein blockierter Weg, eine nicht beobachtete Stellung oder ein zu kleiner Unterschied rechtfertigen keinen Wechsel.
- **ME-04, ME-81 und QS-01.** 34 zusätzliche Testfälle. Im ersten Durchgang scheiterten vier zum Anlauf, zehn zur Ausgangslage und Sicht und sechs zur Schusswahl. Danach bestanden 99, 171 und 320 gezielte Tests mit Überschneidungen. Im vollständigen Vorlauf wich nur die Referenzpartie ab. Zwei unabhängige Ausführungen von Partie 42 mit Voll- und Schnelllauf stimmten in 110 920 Schritten und 32 382 Ereignissen überein. Alle 30 Szenen bestanden mit 100 Startwerten ab 42 und 500 ab 2242 sowie den ersten 100 dieser zweiten Reihe als Teilkontrolle. Die strikte Unity-Projektprüfung ergab keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110920 Schritte · 32382 Ereignisse · 2:0 · 622404A6379F44E028C240D1C785E2F919B1C927AC2A4BF5A7955F6A924055CB
Test Run Successful.
Total tests: 1441
     Passed: 1441
 Total time: 1.1215 Minutes
```

### Entwicklungsmessung 4U · 17. Dezember 2026

**[Kandidat 4U mit `0798e16`](Abnahme-E1/Runde-19/README.md) bleibt gesperrt.** 59 von 73 Kriterien sind erfüllt, 13 verfehlt und die menschliche Sichtprüfung ist offen. Die Vergleichsreihe 4T erreichte 60. Die bereits abgeschlossenen Saisons mit Überschreitungen der Mustergrenze verhindern eine Freigabe. Die volle Abnahme über mindestens 10 000 Spiele steht aus. ME-07 und ME-83 sperren die Übernahme und den Karriereausbau.

- **Hauptmessung ab 42.** 396 Spiele je Modus mit 909 Toren, davon 163 per Kopf. Der Kopfballanteil erreicht mit 17,93 % den Zielbereich. 2,295 Tore je Partie und 24,31 % Standardtore liegen unter der Vorgabe. Die [42 Treffer aus 36 Spielen](Abnahme-E1/Runde-19/Tore-4U.md) betreffen 15 Mustergruppen in elf von 36 Team-Saisons. Dazu kommen 500 getrennte Stärkespiele. In der höchsten Gruppe gewinnt das stärkere Team 99 von 112 Partien.
- **Gegenprobe ab 1042.** 396 weitere Spiele je Modus mit 912 Toren und 16,67 % Kopfballtoren. Die [48 Treffer aus 45 Spielen](Abnahme-E1/Runde-19/Tore-Gegenprobe.md) betreffen 14 Gruppen in elf Team-Saisons. Alle Ergebnisse und Verläufe der beiden Modi stimmen je Reihe überein.
- **Erste Kontakte.** Bei 702 von 825 Ecken mit erstem Kontakt im Torraum greift der Torhüter zuerst ein. In 185 Fällen befindet sich ein Angreifer im Umkreis von einem Meter. Die Reihenfolge von Parade und Kopfball innerhalb eines Schritts ist als Nächstes zu prüfen. Nach Ecken fallen insgesamt 96 statt 172 Tore. Die Zahl der Folgeecken sinkt von 1 076 auf 828.
- **Schusswahl.** Beim Vergleich mit dem zweiten Zwischenstand wechseln in 55 Partien die ersten abweichenden Schussziele die Seite. In 26 Paaren schliesst derselbe Spieler im gleichen Schritt innerhalb von zehn Schritten ab. Dabei fallen 13 statt zwei Tore. Die Schussart kann sich ebenfalls ändern.
- **Nachweise.** 200 technische Wiedergaben in 157 verschiedenen Partien mit 373 Toren stimmen überein. 27 Taktiken zu je 100 Partien, 100 Pressingpaare, 51 Attribute und neun Anweisungen geprüft. Der Editor- und Mac-Test steht aus.

Ausgaben des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1441
     Passed: 1441
 Total time: 1.5497 Minutes
Bericht/report.md · 396 Partien je Modus · 59/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 538 s
```

### Korrektur 4V · Kontakt bei Flanken, Lauf zum Strafraum und Schussschärfe · 17. Dezember 2026

- **ME-03, ME-25, ME-41 und ME-42.** Bei Flanken vergleichen Feldspieler und Torhüter ihren jeweils nächsten Punkt auf demselben Flugabschnitt. Vor der ersten erreichbaren Parade kann ein Feldspieler den Ball direkt im Flugweg köpfen. Er muss spielberechtigt sein, die Höhe ab 1,56 m erreichen und höchstens 32 cm vom Ball entfernt sein. Bei gleicher Zeit hat der Torhüter Vorrang. Das vorhandene Luftduell entscheidet bei zwei erreichbaren Köpfen. Der Vergleich braucht keine zusätzliche Zufallsziehung.
- **ME-10, ME-12 und ME-22.** Ein laufender Spieler bewertet den freien Weg bis zur nächsten Entscheidung auch auf den letzten Metern vor dem Strafraum. Er vergleicht den bisherigen Gewinn an Torgefahr mit dem Vorteil eines kürzeren Schusses aus verändertem Winkel. Nur der höhere Wert zählt. Bei 21 m Abstand und 80 cm Raumgewinn steigt die Bewertung des freien Dribblings im Test um zwei statt einen Punkt. Zwei bestehende Tests zeigten, dass sich der erste Kontakt dadurch zu leicht sichern liess. Für die erste Vorlage bleibt ein eigener Anstieg der Torgefahr erforderlich. Beide unveränderten Tests bestehen.
- **ME-14 und ME-32.** Eine eigene kontrollierte flache Vorlage verringert bei Vollspann und Schlenzer auch die Abweichung von der beabsichtigten Schärfe. Der Vorteil nimmt von 13,5 bis 17,5 m fliessend zu. Bei 128 identischen Startwerten und 15 m geradem Vollspann betrug die Summe der absoluten Geschwindigkeitsabweichungen ohne Vorbereitung 10 587 mm pro Schritt, nach zwei Schritten 9 761 und nach fünf Schritten 8 586. Im ersten Test hatten zwei Fälle bei 22 m bereits durch die Rundung bestanden. Der verschärfte Test verlangt im Mittel mehr als 1 mm Verbesserung je Versuch.
- **ME-04, ME-81 und QS-01.** 38 neue Testfälle. Zuerst scheiterten sechs zur Flugbahn, acht zum Lauf und acht zur Schärfe. Danach bestanden die gezielten Läufe mit 388, 385 und 380 Tests einschliesslich Überschneidungen. Im vollständigen Vorlauf wich nur die bisherige Verlaufsreferenz ab. Partie 42 ergab zweimal in Voll- und Schnelllauf 110 800 Schritte und 33 001 identische Ereignisse. Alle 30 Szenen bestanden mit je 100 Startwerten ab 42 und 500 ab 2242 sowie den ersten 100 der zweiten Reihe als Teilkontrolle. Die strikte Unity-Projektprüfung meldete keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110800 Schritte · 33001 Ereignisse · 0:1 · 4BA5FE083226788E81729C1C7768D2F5CA9D635B440715042064B5848F02E563
Test Run Successful.
Total tests: 1479
     Passed: 1479
 Total time: 59.6681 Seconds
```

### Entwicklungsmessung 4V · 17. Dezember 2026

**[Kandidat 4V mit `8048bb2`](Abnahme-E1/Runde-20/README.md) bleibt gesperrt.** 63 von 73 Kriterien sind erfüllt, 9 verfehlt und die menschliche Sichtprüfung ist offen. 4U erfüllte 59 Kriterien.

- **Hauptmessung ab 42.** 396 Spiele je Modus, 941 Tore, 53,65 % Strafraumabschlüsse. Heim-, Remis- und Auswärtssiegquoten liegen im Zielbereich. Die 2,376 Tore pro Partie und der Strafraumanteil sind zu tief. In zehn Team-Saisons überschreiten zwölf Gruppen die Grenze von 15 %. Zu [41 Toren aus 35 Partien](Abnahme-E1/Runde-20/Tore-4V.md) liegen die Eingaben für den Debugger vor.
- **Gegenprobe ab 1042.** 396 zusätzliche Partien je Modus, 985 Tore, 53,68 % Strafraumabschlüsse. [45 Tore aus 41 Partien](Abnahme-E1/Runde-20/Tore-Gegenprobe.md) gehören zu 14 Gruppen über 15 %. Bei Team 10 entstehen fünf von 17 Saisontoren nach demselben Eckballmuster. Beide Reihen stimmen zwischen Voll- und Schnelllauf in Ergebnissen und Verläufen überein.
- **Kontakt und Schärfe.** Beim isolierten Vergleich der Flanken ändern sieben von 396 Paarungen ihren Verlauf. Die erste Abweichung ist jeweils ein Kopfballkontakt vor dem Torhüter. Die abschliessende Schussänderung bringt in 388 vergleichbaren ersten Abweichungen elf statt sieben Tore. Über alle 396 Spiele hinweg sind es 79 Tore weniger als im zweiten Zwischenstand. Der weitere Verlauf bleibt zu untersuchen.
- **Freistösse.** In der Schusszone gab es 480 Schüsse bei 480 direkten Freistössen. Team 4 erzielte fünf von 20 Saisontoren mit demselben Vollspannmuster. Als Nächstes kurze Freistösse gegen die Mauer und sichtbare Passwege prüfen. Die E1-Regeln zur Mustergrenze bleiben unverändert.
- **Nachweise.** 1 479 Tests im Prüfbuild, beim Commit und aus dem Archiv bestanden. 27 Taktiken zu je 100 Partien, maximal 46 Siege. 51 Attribute, neun Anweisungen, 100 Pressingpaare, 500 Stärkespiele. 200 Zielschritte aus 157 verschiedenen Partien mit 361 Toren technisch wiedergegeben. Menschlich beurteilt sind 0 von 200. Die Abnahme über mindestens 10 000 Partien je Modus, Mac-Vergleich und Leistungsmessungen bleiben offen. Kein Wechsel in Paket 5.

Ausgaben des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1479
     Passed: 1479
 Total time: 1.1118 Minutes
Bericht/report.md · 396 Partien je Modus · 63/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 573 s
```

### Korrektur 4W · Freistosswahl, Flug über die Mauer und Schüsse im Lauf · 17. Dezember 2026

- **ME-10, ME-12, ME-50 und ME-52.** Der Schütze beurteilt in der bisherigen Schusszone vor dem direkten Freistoss sichtbare Passziele zwischen 2 und 18 m. Er berücksichtigt die beobachtete Abseitslinie, den erwarteten Passweg, die neue Entfernung und den Winkel zum Tor sowie sein Freistosskönnen. Bei einem riskanten Abspiel bleibt der direkte Versuch möglich. Die erste Korrektur überschätzte den Zugriff aus der Mauer. Nach der getrennten Bewertung von Abfangen und Anlaufen bestehen die gespiegelten Prüfungen zum freien, zugestellten und gerade noch erlaubten Zuspiel.
- **ME-30, ME-32 und ME-50.** Vor der Streuung prüft der Spieler, ob der reguläre Bogen eine beobachtete Mauer überquert. Bei Bedarf nimmt er Schärfe heraus und berechnet eine höhere Flugbahn mit Luftwiderstand und Schwerkraft. In beiden Richtungen stieg bei 16,5 m Abstand die Höhe an der Mauer von 1 845 auf 2 294 mm. Die Zielhöhe lag bei 2 063 mm. Der gleiche Test bei 24 m verlangt einen unveränderten Impuls. Der Schuss kann weiterhin misslingen.
- **ME-14 und ME-22.** Wenn der eigene flache Ball in Schussrichtung mitläuft, hilft die Ballannahme bei der Dosierung. Bei vollem Druck, einem fremden oder springenden Ball und stark gestrecktem Kontakt entfällt der Vorteil. Über 128 gleiche Startwerte betrug die Summe der absoluten seitlichen Geschwindigkeiten bei 10,5 m Entfernung 10 140 mm pro Schritt mit gerader Vorlage und 19 673 bei querlaufendem Ball. Zwei anfängliche Kontrollfälle erwarteten bei vollem Druck fälschlich einen Innenseitenschuss. Der korrigierte Test prüft den nach der bisherigen Regel gewählten Vollspann.
- **ME-04, ME-81 und QS-01.** 36 neue Testfälle. Vor den jeweiligen Korrekturen scheiterten zwölf Fälle zur Wahl, zehn zum Bogen und sechs zur Rollrichtung. Anschliessend bestanden 183, 196 und 474 gezielte Tests mit Überschneidungen. Im vollständigen Vorlauf wich nur die bisherige Referenz ab. Partie 42 ergab zweimal 109 800 Schritte und 32 490 identische Ereignisse in Voll- und Schnelllauf. Je 100 Versuche ab 42 und 500 ab 2242 sowie die ersten 100 der zweiten Reihe bestehen alle 30 Laborszenen. Die Unity-CLI meldete bei der strikten Projektprüfung keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 109800 Schritte · 32490 Ereignisse · 0:0 · D92E2B2F9691678C8F9AEF75D14BBAB7A06CAD130FD7468AAFBA224AAAA71896
Test Run Successful.
Total tests: 1515
     Passed: 1515
 Total time: 1.0423 Minutes
```

### Entwicklungsmessung 4W · 17. Dezember 2026

**[Kandidat 4W mit `e13d7f8`](Abnahme-E1/Runde-21/README.md) bleibt gesperrt.** 58 von 73 Kriterien sind erfüllt, 14 verfehlt und die menschliche Sichtprüfung ist offen. 4V erfüllte 63 Kriterien.

- **Hauptmessung ab 42.** 396 Partien je Modus, 932 Tore, 56,34 % Strafraumabschlüsse. Der Strafraumanteil liegt im Zielbereich. Die Torzahl sinkt auf 2,354 pro Partie. Alle drei Ergebnisquoten verfehlen die Vorgaben. Für [20 Tore aus 19 Partien](Abnahme-E1/Runde-21/Tore-4W.md) gibt es Eingaben für den 2D-Debugger. Team 5 erzielt vier von 19 Toren aus demselben Muster.
- **Gegenprobe ab 1042.** 396 weitere Partien je Modus mit 912 Toren und 56,22 % Strafraumabschlüssen. [40 Tore aus 34 Partien](Abnahme-E1/Runde-21/Tore-Gegenprobe.md) fallen in Gruppen über 15 %. Das Maximum bei Team 5 liegt bei fünf von 25 Toren. Voll- und Schnelllauf stimmen in beiden Reihen in Ergebnissen und Verläufen überein.
- **Freistösse.** 510 von 6 036 direkten Freistössen der Hauptmessung liegen in der bisherigen Schusszone. Die 425 gewählten Pässe kommen an, aber nur 177 bringen innerhalb von zehn Sekunden einen Schuss. Es fallen 13 Tore. Ein getrennter Versuch mit direkter Ausführung in denselben 425 Situationen ergibt 54 Tore im gleichen Zeitfenster, davon 53 direkt. Die Wiederholung aus dem Quellarchiv ist bytegleich. Der Versuch zählt separat. Als Nächstes die erreichbare Schussbahn über die Mauer und den Druck beim anschliessenden Abschluss in die Entscheidung einbeziehen.
- **Nachweise.** 1 515 Tests im Prüfbuild, beim Commit und aus dem Archiv bestanden. 30 von 30 Szenen bestanden. 27 Taktiken zu je 100 Partien, maximal 47 Siege. 51 Attribute, neun Anweisungen, 100 Pressingpaare, 500 Stärkespiele. Alle 200 Zielschritte aus 157 verschiedenen Partien mit 367 Toren technisch wiedergegeben. Die menschliche Prüfung von 200 Szenen, mindestens 10 000 Ligapartien je Modus, der Mac-Vergleich und die Leistungsmessung stehen aus. Kein Wechsel in Paket 5.

Ausgaben des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1515
     Passed: 1515
 Total time: 1.9421 Minutes
Bericht/report.md · 396 Partien je Modus · 58/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 599 s
```

### Korrektur 4X · Druck nach dem kurzen Freistoss und Schussbahn über die Mauer · 17. Dezember 2026

- **ME-10, ME-12 und ME-50.** Bei 425 kurzen Freistössen von 4W schloss der Empfänger in 99 Fällen als Erster ab. Bei weniger als drei Metern Abstand zum nächsten gegnerischen Feldspieler bei der Annahme geschah das sechsmal in 61 Fällen. Der Schütze schätzt jetzt aus beobachteter Position und Bewegung, wer den Empfänger bis zu dessen Abschluss erreichen kann. Dabei berücksichtigt er die Passdauer, die Ballannahme und den Richtungswechsel stehender Mauerspieler. Die Beurteilung der zweiten Schussposition gewichtet die Erschwernis eines weiteren Distanzschusses aus dem Spiel.
- **ME-30 und ME-50.** Für die Wahl zwischen Schuss und Pass verwendet der Schütze die Flugbahnberechnung der Ausführung. Gelingt der Bogen über die Mauer, zählen die benötigte Verringerung des Tempos und der verbleibende Raum unter der Latte. Die anschliessende Streuung bleibt unvorhersehbar.
- **ME-04, ME-81 und QS-01.** 16 neue Fälle scheiterten mit 4W. Die erste Änderung bestand sie, verletzte aber vier bestehende Prüfungen für Zuspiele auf gleicher Höhe mit der Abseitslinie. Vier weitere Tests unterscheiden einen freien Verteidiger von einem gleich weit entfernten Mauerspieler. Der erste Versuch berücksichtigte den Druck bei der Annahme doppelt. Nun zählt der höhere der beiden Risikoabzüge. 267 gezielte Tests bestanden. Alle 30 Szenen bestehen mit je 100 Versuchen ab 42 und mit je 500 ab 2242. Szene 21 ergibt 78 von 100 und 400 von 500 Schüssen aufs Tor. Die Referenzpartie 42 stimmt zweimal mit der unveränderten Referenz überein.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 109800 Schritte · 32490 Ereignisse · 0:0 · D92E2B2F9691678C8F9AEF75D14BBAB7A06CAD130FD7468AAFBA224AAAA71896
Test Run Successful.
Total tests: 1535
     Passed: 1535
 Total time: 1.0186 Minutes
```

### Entwicklungsmessung 4X · 17. Dezember 2026

**[Kandidat 4X mit `fba5399`](Abnahme-E1/Runde-22/README.md) bleibt gesperrt.** 59 von 73 Kriterien sind erfüllt, 13 verfehlt und die menschliche Sichtprüfung ist offen. 4W erfüllte 58 Kriterien.

- **Hauptmessung ab 42.** 396 Partien je Modus, 956 Tore, davon 50 nach direkten Freistössen. 11,062 Schüsse je Team und 55,87 % Strafraumabschlüsse. [31 Tore aus 26 Spielen](Abnahme-E1/Runde-22/Tore-4X.md) gehören zu 13 Gruppen über 15 %. Bei über 35 Punkten Abstand gewann der Favorit 100 von 112 Spielen. Gefordert sind mindestens 90 %.
- **Gegenprobe ab 1042.** 396 weitere Partien je Modus, 934 Tore, davon 43 nach direkten Freistössen. 55,26 % Strafraumabschlüsse. [46 Tore aus 38 Spielen](Abnahme-E1/Runde-22/Tore-Gegenprobe.md) aus 13 Gruppen über 15 %. Beide Reihen erreichen maximal 25 % und stimmen intern in Voll- und Schnelllauf überein.
- **Freistosswahl.** Bei 510 identischen Ausgangslagen erzielt 4X innerhalb von zehn Sekunden 39 statt 22 Treffer. Die neue Wahl verändert 100 von 396 Ligapartien. In der neuen Ligareihe bleiben 341 kurze Zuspiele aus der Schusszone. Es fallen danach zwölf Tore gegenüber 39 in der getrennten Schussprobe. Beide Vergleiche wurden aus dem entpackten Quellarchiv bytegleich wiederholt.
- **Bekannter Fehler.** Bei sechs Saisontoren verfehlt Team 2 die Mustergrenze trotz sechs verschiedener Muster. Bei einem dieser Tore ging eine Klärung direkt ins Tor. Die korrigierte Angriffstabelle nennt den letzten Impuls bei Schritt 27662. Die Simulation übernahm in 1 465 Fällen das Ziel des Abschirmens für eine erzwungene Klärung. Dieser Fehler betrifft 389 Partien und ist in 4X noch enthalten.
- **Nachweise.** 1 535 Tests im Prüfbuild, beim Commit und aus dem Archiv bestanden. Alle 30 Szenen bestanden. 27 Taktiken zu je 100 Partien, maximal 48 Siege. 51 Attribute, neun Anweisungen, 100 Pressingpaare, 500 Stärkespiele. 200 Zielschritte aus 157 verschiedenen Partien mit 372 Toren technisch wiedergegeben. Menschliche Sichtprüfung, mindestens 10 000 Ligapartien je Modus, Mac-Vergleich und Leistungsmessung offen.

Ausgaben des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1535
     Passed: 1535
 Total time: 2.6026 Minutes
Bericht/report.md · 396 Partien je Modus · 59/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 664 s
```

### Korrektur 4Y · Neuer Entscheid nach dem Abschirmen · 17. Dezember 2026

- **ME-10, ME-12 und ME-13.** Nach mehr als drei Sekunden Ballkontrolle konnte aus dem Abschirmen eine Klärung mit unverändertem Ziel an den eigenen Füssen werden. Jetzt beobachtet der Spieler die Situation neu und bewertet die verfügbaren Aktionen mit ihren eigenen Zielen. Bei abgelaufener Frist scheidet weiteres Abschirmen aus. Ist ein Ballkontakt vor dem nächsten geplanten Blick fällig, entscheidet der Spieler spätestens in diesem Schritt. Die Zeitgrenze und die Regeln für vom Torhüter gefangene Bälle bleiben bestehen.
- **ME-04, ME-81 und QS-01.** Acht neue Fälle scheitern am alten Stand. Die beiden konkreten Verläufe prüfen Spieler 24 in Schritt 32008 und Spieler 122 in Schritt 4047. Sechs gespiegelte Situationen prüfen drei Feldpositionen. Bei der ersten Testfassung für diese Situationen war der erwartete Schritt 61 zu früh. Nach dem Kontakt in Schritt 60 ist der nächste bei 68 fällig. Alle 65 gezielten Tests und alle 30 Szenen ab 42 mit je 100 sowie ab 2242 mit je 100 und 500 Versuchen bestehen.
- **QS-02.** Bei der Vorprüfung weicht ausschliesslich die gespeicherte Referenz ab. Zwei Berechnungen liefern für Startwert 42 mit den Teams 1 und 2 über 111 280 Schritte dieselben 32 675 Ereignisse im Voll- und Schnelllauf. Die gemeinsame Referenz für .NET und Unity wurde nach dem Abgleich aktualisiert. Der Vergleich mit dem Unity-Editor auf dem Mac ist offen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111280 Schritte · 32675 Ereignisse · 3:0 · B327C6EE458C9DDC6B4CD4DAFAEFD8C8AC109762D6F0F75E72B4CF0F8DAA12D5
Test Run Successful.
Total tests: 1543
     Passed: 1543
 Total time: 58.5761 Seconds
```

### Entwicklungsmessung 4Y · 17. Dezember 2026

**[Kandidat 4Y mit `498218e`](Abnahme-E1/Runde-23/README.md) bleibt gesperrt.** 63 von 73 Kriterien erfüllt, 9 verfehlt und eine menschliche Sichtprüfung offen. In 4X waren 59 Kriterien erfüllt.

- **Hauptreihe ab 42.** 396 Partien je Modus, 943 Tore, 173 Heimsiege, 94 Remis, 129 Auswärtssiege. Alle drei Ergebnisquoten und die Foulzahl liegen im Korridor. Favoriten mit mehr als 35 Punkten Vorsprung gewinnen 106 von 112 Partien. Es fallen 2,381 Tore je Spiel, davon 51,11 % nach der Pause. [31 Tore aus 26 Spielen](Abnahme-E1/Runde-23/Tore-4Y.md) gehören zu acht Gruppen über 15 %.
- **Gegenprobe ab 1042.** 396 weitere Partien je Modus, 979 Tore. 131 Auswärtssiege ergeben 33,081 % bei maximal 33 %. [41 Tore aus 35 Spielen](Abnahme-E1/Runde-23/Tore-Gegenprobe.md) gehören zu 13 Gruppen über 15 %. Der höchste Anteil liegt bei 30 %. Voll- und Schnelllauf stimmen in beiden Reihen überein.
- **Abschirmen.** 1 431 Wechsel aus laufendem Abschirmen, davon 822 zwischen regulären Blicken. Bei 31 098 Klärungen lag das Ziel nie genau am Spieler. Nach mehr als drei Sekunden Ballkontrolle gab es 29 Klärungen, keine mit Zielabstand unter 1,5 m. In 4X gingen 13 als Klärung erfasste Pässe direkt ins Tor, in 4Y keiner. Bei Wiederholung der 1 465 alten Ausgangslagen über höchstens zehn Sekunden erzielt das ballführende Team 42 statt 11 Tore und kassiert null statt vier Gegentore.
- **Offener Befund.** Team 5 erzielt in der zweiten Serie fünf von 15 Toren nach Ecken derselben Seite. Der Abstand zum nächsten gegnerischen Feldspieler wächst bei 40 von 474 Kopfballabschlüssen als erstem Kontakt nach einer Ecke von höchstens einem Meter mit direkter Zuordnung auf mehr als zwei Meter. Daraus fallen neun Tore. In Partie 249 fallen bei der ersten untersuchten Ecke zwei Kopfbälle in denselben Angriff. Die Kontrolle berücksichtigt den ersten Kontakt und den Torschützen getrennt.
- **Nachweise.** 1 543 Tests im Prüfbuild, beim Commit und aus dem Archiv bestanden. Alle 30 Szenen bestanden. 27 Taktiken mit je 100 Partien, maximal 46 Siege. 51 Attribute, neun Anweisungen, 100 Pressingpaare und 500 Stärkespiele. 200 Ziele aus 157 verschiedenen Partien mit 366 Toren technisch wiedergegeben. Menschliche Sichtprüfung, mindestens 10 000 Ligapartien je Modus, Mac-Vergleich und Leistungsmessung offen.

Ausgaben des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1543
     Passed: 1543
 Total time: 1.5633 Minutes
Bericht/report.md · 396 Partien je Modus · 63/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 658 s
```

### Korrektur 4Z · Mitlaufen bei Hereingaben · 17. Dezember 2026

- **ME-10, ME-16, ME-20, ME-25.** Bei 40 Kopfballabschlüssen aus 4Y war ein direkter Bewacher zuerst höchstens einen Meter entfernt. Beim Abschluss stand der nächste Feldspieler mehr als zwei Meter weg. In 29 dieser 40 Fälle betrug das geplante Tempo am engsten Kontakt weniger als 2,4 m/s. In Partie 249 senkt Spieler 482 sein Zieltempo in Schritt 98387 auf 52 mm je Schritt. Der gegnerische Spieler 229 bewegt sich zu diesem Zeitpunkt mit rund 189 mm je Schritt weiter.
- **Änderung.** Läuft ein Verteidiger bei einer Flanke mit seinem gerade gesehenen Gegenspieler innerhalb der Kopfballreichweite mit, berücksichtigt er dessen Tempo und den eigenen Bremsweg bis zur nächsten Entscheidung. Die Richtungen dürfen höchstens 45 Grad voneinander abweichen. Die Vorausschau bleibt durch die Antizipation begrenzt. Beim Richtungswechsel, bei grösserem Abstand oder einer älteren Sichtung bleibt das bisherige kurze Laufziel bestehen. Die Bremsgrenze ist für Lauf und Vorhersage gemeinsam definiert.
- **QS-01 und ME-81.** Zwölf der 18 neuen Tests scheiterten in 4Y. Bei acht gespiegelten Läufen mit 3,6 und 4,8 m/s sinkt der grösste Abstand von 1 429–1 493 auf 814–821 mm. Alle 435 gezielten Tests bestehen. Alle 30 Szenen bestehen ab 42 mit je 100 und ab 2242 mit je 100 und 500 Versuchen.
- **QS-02.** In der ersten Gesamtprüfung änderten sich die Referenzpartie und eine frühere Ballbesitzsituation. Bei Startwert 42 mit den Teams 12 und 1 war der Ball bei Schritt 32007 frei. Der Test stellt jetzt das Abschirmen mit den Positionen von Spieler 24, dem nahen Verteidiger 600 und dem Mitspieler 25 aus 4Y direkt nach. Mit dem fehlerhaften Code aus 4X beträgt der Zielabstand null. In 4Z folgt ein Pass in den Lauf. Die gemeinsame Referenz der Teams 1 und 2 wurde nach zwei übereinstimmenden Läufen mit je 111 880 Schritten und 32 333 Ereignissen aktualisiert. Der Vergleich mit dem Unity-Editor auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111880 Schritte · 32333 Ereignisse · 3:1 · D17EEB56C8D2ABF4D409EE1F17761AF78364584B1184E080A0DB8A7D40765974
Test Run Successful.
Total tests: 1561
     Passed: 1561
 Total time: 55.6096 Seconds
```

### Entwicklungsmessung 4Z · 17. Dezember 2026

**[Kandidat 4Z mit `1570cfb`](Abnahme-E1/Runde-24/README.md) bleibt gesperrt.** 66 von 73 Kriterien erfüllt, 6 verfehlt und eine menschliche Sichtprüfung offen. In 4Y waren 63 Kriterien erfüllt.

- **Hauptreihe ab 42.** 396 Partien je Modus, 989 Tore, 176 Heimsiege, 95 Remis, 125 Auswärtssiege. Der Anteil torloser Partien, die Tore nach der Pause und beide Strafstosswerte liegen jetzt im Korridor. Fouls je Team fallen knapp darunter. [41 Tore aus 35 Spielen](Abnahme-E1/Runde-24/Tore-4Z.md) gehören zu neun Gruppen über 15 %. Das häufigste Muster stellt fünf von zwölf Toren eines Teams.
- **Gegenprobe ab 1042.** 396 weitere Partien je Modus, 963 Tore. Die Kopfballquote fällt auf 12,98 %. [33 Tore aus 32 Spielen](Abnahme-E1/Runde-24/Tore-Gegenprobe.md) gehören zu acht Gruppen über 15 %. Der höchste Anteil liegt bei 23,53 %. Die beiden Reihen bleiben getrennt.
- **Deckung nach Ecken.** Bei 474 identischen Ecken mit ursprünglichem Kopfballabschluss sinkt die Zahl der Kopfballabschlüsse beim ersten Kontakt auf 455. Die Zahl der direkten Tore bleibt bei 77. Von 40 auffälligen Bewachern nutzen 13 den neuen Vorlauf für den untersuchten Angreifer. Die Wiederholung mit dem Quellarchiv bestätigt alle 40 Fälle.
- **Schusswahl.** In 132 Partien von Team 8 schiessen die Spieler 395 und 396 bei sämtlichen 1 012 Abschlüssen mit dem Fuss ohne direkten Standard und mehr als 13,5 m zum Ziel mit dem Vollspann. ME-32 als Nächstes anhand des Anlaufs, des Drucks und der Technik prüfen. Die Musterdefinition und das 15-%-Limit bleiben verbindlich.
- **Prüfungen.** 1 561 Tests im Prüfbuild, beim Commit und aus dem entpackten Archiv bestanden. Alle 30 Szenen bestehen. 500 Stärkespiele, 51 Attribute, neun Anweisungen, 100 Pressingpaare und 27 Taktiken mit je 100 Spielen, maximal 50 Siege. Alle 200 Zielschritte aus 157 Partien mit 410 Toren technisch reproduziert. ME-07 und ME-83 sperren die Übernahme.

Ausgaben des Archivtests und der Labormessung

```text
Test Run Successful.
Total tests: 1561
     Passed: 1561
 Total time: 36.4473 Seconds
Bericht/report.md · 396 Partien je Modus · 66/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 524 s
```

### Korrektur 4AA · Schusswahl aus dem Lauf · 17. Dezember 2026

- **ME-14 und ME-32.** Bei einem kontrollierten Anlauf im freien Spiel wechselte die Schussart in 4Z allein wegen des Zielabstands von 13 500 auf 13 501 mm. In beiden Spielrichtungen und bei Technik 8 und 12 stieg die Geschwindigkeit im Grenztest von 1 130 auf 1 480 mm pro Schritt.
- **Änderung.** Für eine platzierte Innenseite steigt der erforderliche Anlauf in Schussrichtung oberhalb von 13,5 m je zusätzlichem Meter um 0,4 m/s. Gleichzeitig schrumpft das Tempo, das der Spieler beim Platzieren noch kontrollieren kann. Die Entscheidung berücksichtigt Ausrichtung, Abschluss, Kraft, Druck und Schusswinkel. Die bisherigen Regeln für Schlenzer aus der Distanz, Kopfbälle und ruhende Bälle bleiben erhalten. Es gibt keine zusätzliche Zufallsziehung.
- **QS-01 und QS-02.** Zwölf der 14 neuen Tests scheiterten mit 4Z. In 4AA bleiben die vier Grenzfälle bei 1 130 mm pro Schritt. Zwei bisherige Prüfungen des rollenden Balls setzten bei 15,8 m zwingend Vollspann voraus. Die Kontrollreihe prüft nun bei diesem Abstand beide Schussarten mit unterschiedlicher Kraft in beiden Richtungen. Alle 252 gezielten Tests und alle 30 Szenen ab 42 mit je 100 sowie ab 2242 mit je 100 und 500 Versuchen bestehen.
- **ME-04.** Die einzige Abweichung der ersten Gesamtprüfung war die gemeinsame Referenzpartie. Vor dem Aktualisieren der Prüfsumme ergaben zwei getrennte Läufe mit Startwert 42 und den Teams 1 und 2 je 110 760 Schritte, 31 877 identische Ereignisse und ein 1 zu 1. Voll- und Schnelllauf stimmten überein. Der erneute Vergleich in Unity auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110760 Schritte · 31877 Ereignisse · 1:1 · 3D3CD5244EA385C55A1CA32376034A371A96E40E060D417C280FA37F7C1C0A42
Test Run Successful.
Total tests: 1577
     Passed: 1577
 Total time: 1.1840 Minutes
```

### Entwicklungsmessung 4AA · 17. Dezember 2026

- [Messbericht und Vergleich mit 4Z](Abnahme-E1/Runde-25/README.md) für `9eff818`. 65 Kriterien erfüllt, 7 verfehlt, die persönliche Sichtprüfung ist offen. Die beiden Reihen mit je 396 Partien ergeben 949 und 914 Tore. In beiden überschreiten 9 von 36 Team-Saisons die Mustergrenze. Das Maximum der Hauptmessung beträgt 4 von 10 Toren.
- Die Wahl der Innenseite über 13,5 m ist nun möglich. Die Gegenprobe der Szene 4 sinkt von 20 auf 9 Treffer in 100 Versuchen und unterschreitet die Vorgabe von 12. Der Schütze wählt in allen 700 untersuchten Versuchen die Innenseite. Bei den 66 einzeln geänderten Schüssen von Team 8 in der ersten Reihe fallen sieben bisherige Tore durch Paraden weg. Der Einfluss des sichtbaren Torwarts auf die Schussart bleibt zu klären.
- ME-07 und ME-83 bleiben gesperrt. Die technische Reproduktion aller 200 ausgewählten Partien stimmt überein. Die persönliche Sichtprüfung, 10 000 Partien und die Prüfung auf dem Mac stehen aus.

Auszug aus dem Archivtest und dem Match-Labor

```text
Test Run Successful.
Total tests: 1577
     Passed: 1577
 Total time: 1.7493 Minutes
Bericht/report.md · 396 Partien je Modus · 65/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 571 s
```

### Korrektur 4AB · Schusswahl bei gedecktem Ziel · 17. Dezember 2026

- **ME-10, ME-21 und ME-32.** Beim Anlauf im freien Spiel kann ein Feldspieler einen geplanten Schuss mit der Innenseite durch einen Vollspannstoss ersetzen. Dafür muss der Torhüter zwischen Ball und Tor auf der anvisierten Schussbahn in Sprungweite sein. Der Schütze nutzt ausschliesslich die gemeinsame letzte Sichtung von Ball und Torhüter. Die Wahl verbraucht keine weitere Zufallszahl. Flug und Parade bleiben unverändert.
- **QS-01 und QS-02.** In 4AA scheiterten sechs neue Fälle zur Schussbahn und die Gegenprobe von Szene 4 mit 9 Treffern aus 100 Versuchen. Die vollständige Szenenreihe ab Startwert 1042 gehört jetzt zu den automatischen Tests. In 4AB bestehen die 114 gezielten Prüfungen. Das Eins-gegen-eins erreicht ab 42, 1042 und 2242 jeweils 17 von 100, 18 von 100 und 105 von 500 Treffern. Alle 30 Szenen bestehen auch ab 2242 mit je 100 Versuchen.
- **ME-04.** Der Verlauf der Referenzpartie bleibt gegenüber 4AA unverändert. Zwei getrennte Läufe mit Startwert 42 und den Teams 1 und 2 ergaben 110 760 Schritte und 31 877 identische Ereignisse bei einem 1 zu 1. Die Ausführung in Unity auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110760 Schritte · 31877 Ereignisse · 1:1 · 3D3CD5244EA385C55A1CA32376034A371A96E40E060D417C280FA37F7C1C0A42
Test Run Successful.
Total tests: 1617
     Passed: 1617
 Total time: 1.0342 Minutes
```

### Entwicklungsmessung 4AB · 17. Dezember 2026

- [Messbericht, beide Vergleiche und Beispiele für den Debugger](Abnahme-E1/Runde-26/README.md) für `e2ee0b6`. 64 Kriterien erfüllt, 8 verfehlt, die persönliche Sichtprüfung ist offen. Die vollständige Testsuite besteht auch aus dem entpackten Archiv. Die strikte Unity-Projektprüfung umfasst 233 Dateien. Die Ausführung in Unity auf dem Mac steht aus.
- Das Eins-gegen-eins liegt ab 1042 wieder im Korridor. Bei unveränderter Vorgabe erreicht 4AB 18 statt 9 Treffer in 100 Versuchen. Das Ligaergebnis reicht für eine Übernahme weiterhin nicht. Die Hauptreihe ergibt 919 Tore in 396 Partien. 7 von 36 Team-Saisons überschreiten den zulässigen Musteranteil. Die gesonderte Gegenprobe ergibt 932 Tore.
- Team 3 erzielt in der zweiten Serie sechs Tore aus 168 Schüssen bei 17,488 erwarteten Toren. Alle sechs Muster sind verschieden und liegen jeweils bei 16,67 %. Die nächste Untersuchung muss klären, warum vor allem aussichtsreiche Schüsse dieses Teams so häufig abgewehrt werden. Eine Torwartberührung unmittelbar vor einem Tor ist im Ereignisprotokoll als Abwehr erfasst und darf beim Vergleich nicht als verhindertes Tor gezählt werden.
- ME-07 und ME-83 bleiben gesperrt. Die 200 technischen Wiedergaben sind reproduzierbar. Die persönliche Beurteilung und der Lauf über mindestens 10 000 Partien stehen aus. Abgeschlossene Saisons mit verletzter Mustergrenze verhindern bereits jetzt eine Freigabe.

Auszug aus dem Archivtest und dem Match-Labor

```text
Test Run Successful.
Total tests: 1617
     Passed: 1617
 Total time: 1.9330 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 632 s
```

### Absicherung der Abschirmszene in 4AC · 17. Dezember 2026

- **ME-04, ME-10, ME-12 und QS-01.** Die erste vollständige Prüfung ergibt 1 634 bestandene Tests und einen Fehler. Bei Startwert 89, Heim 3 und Gast 2, kommt es nach dem Schuss in Schritt 3181 zu einem anderen Verlauf. Torwart 109 berührt den Ball in 4AB bei 3192. In 4AC folgt bei 3195 die Spielfortsetzung ohne diese Parade. Der Test setzt den früheren Ballbesitz von Spieler 122 bei 4046 voraus. Bereits in 4AB dribbelte er dort, während die ursprüngliche Fehlerszene Abschirmen verlangte.
- Die Prüfung stellt jetzt die Positionen von Spieler 122, Ball und Torwart sowie Blickrichtung und altes Ziel aus 4X unmittelbar vor dem Kontakt nach. Die erneute Entscheidung und der Zielabstand über 1 500 mm sind weiterhin erforderlich. Neu werden auch die Ausgangsaktion, der erneute Blick und das Ausbleiben einer Klärung geprüft. Gegen die alte Simulationsdatei 4X scheitert die Prüfung mit `Clear` zum alten Ziel 95145/22801. Mit 4AB und 4AC besteht sie. Alle acht Abschirmtests bestehen in 4AC. Die Simulation der laufenden Messung bleibt bytegleich.

### Korrektur 4AC · Abtauchen bei flachen Schüssen und Fangen mit beiden Händen · 17. Dezember 2026

- **ME-31 und ME-41.** In 4AB erreichte ein Torwart im Grenztest nach 400 ms seitlich 2 827 mm, unabhängig davon, ob der Ball auf Kniehöhe oder am Boden war. An den Fingerspitzen konnte er 20 von 160 harten Schüssen festhalten. In der Hauptreihe von 4AB wurden 2 240 Torwartkontakte nach Schüssen mit den vollständigen Spielverläufen abgeglichen.
- **Modell.** Unter Kniehöhe kostet das Abtauchen einen Teil der verfügbaren Sprungzeit. Bei langer Flugzeit ist die volle seitliche Streckung weiterhin möglich. Bei Schüssen ausserhalb der Körperbreite bestimmen die Geschwindigkeit und der verbleibende Platz für die zweite Hand, wie sicher der Torwart fangen kann. Die Ablenkung folgt weiterhin dem physikalischen Kontakt. Passspiel, Flanken, Laufbewegung und Zufallsziehung bleiben bei dieser Entscheidung unverändert.
- **QS-01 und QS-02.** 16 der 18 neuen Fälle scheiterten mit der bisherigen Simulationsdatei. Zwei erste Testfälle im freien Spiel erreichten nach 450 ms bereits die maximale Streckung bei halber Kniehöhe. Der Vergleich dreier Höhen prüft deshalb 400 ms und kontrolliert die maximale Streckung bei langer Flugzeit separat. In 4AC betragen die Reichweiten im Grenztest 2 155, 2 635 und 2 827 mm. Bei 160 Schüssen mit 23 m/s werden mittig unverändert 108 und an den Fingerspitzen null gefangen. Alle 328 gezielten Tests bestehen.
- **ME-04.** Der Verlauf der Referenzpartie bleibt gegenüber 4AB unverändert. Zwei getrennte Läufe mit Startwert 42 und den Teams 1 und 2 ergaben 110 760 Schritte und 31 877 identische Ereignisse bei einem 1 zu 1. Die Ausführung in Unity auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 110760 Schritte · 31877 Ereignisse · 1:1 · 3D3CD5244EA385C55A1CA32376034A371A96E40E060D417C280FA37F7C1C0A42
Test Run Successful.
Total tests: 1635
     Passed: 1635
 Total time: 1.4731 Minutes
```

### Entwicklungsmessung 4AC · 17. Dezember 2026

- **ME-07 und ME-80 bis ME-83.** [Messung und Vergleich](Abnahme-E1/Runde-27/README.md) für `12e2e4c`. Das Labor meldet 64 erfüllte und 8 verfehlte Kriterien. Die menschliche Sichtprüfung ist offen. Die 200 technischen Wiedergaben stimmen überein. In beiden Startreihen sind alle 396 Partien je Modus identisch zwischen Voll- und Schnellsimulation. Die 30 Szenen bestehen auch bei den längeren Versuchsreihen.
- **ME-41.** Die Torquote steigt ab Startwert 42 von 2,321 auf 2,616. Ab 1042 bleibt sie mit 2,561 unter der Untergrenze von 2,6. In der Hauptreihe sinkt die Zahl der Ecken um 139. Die 145 Kopfballtore unter 1 036 Treffern ergeben 13,996139 % und verfehlen die 14 %. Bei Team 3 steigen die Tore in Serie zwei von sechs auf elf. Zweimal zwei Treffer aus dem gleichen Muster ergeben je 18,18 %. Insgesamt verfehlen elf der 36 Team-Saisons die Vorgabe.
- **Bekannter Fehler.** Das Labor erfasst nach jedem Torwartkontakt bei einem Schuss einen Schuss aufs Tor. Von 3 026 als aufs Tor gewerteten Schüssen würden 325 ohne Eingriff das Tor verfehlen und führten auch im Spiel zu keinem Tor. Die ausgewiesenen 32,88 % sind deshalb nicht belastbar. Die separate Diagnose scheitert bei einem von drei Schüssen auf beiden Ständen. Vor der nächsten Messung die Wertung in `Play.cs` mit einem Regressionstest absichern, einschliesslich Abprallern, die doch noch die Torlinie überqueren.
- **QS-01 und QS-02.** Das aus Git entpackte Projekt kompiliert unter Linux. Die Unity-CLI prüft 233 Dateien ohne Fehler oder Warnung. Unity-Editor, Mac und Leistungsnachweis bleiben offen. Die untersuchten Saisons verletzen die Mustergrenze bereits abschliessend. Die Hauptreihe wurde daher nicht auf 10 000 Partien verlängert. Paket 5 bleibt gesperrt.

Auszug aus dem Test des Quellarchivs und der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1635
     Passed: 1635
 Total time: 1.0110 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 609 s
```

### Korrektur 4AD · Schüsse aufs Tor und Paraden · 17. Dezember 2026

- **ME-03, ME-41 und SPI-17.** Der physische Kontakt bleibt im Verlauf. Für die Schussstatistik wird die Flugbahn ohne weitere Spieler ab dem Ende des Kontaktschritts mit Drall, Platzoberfläche, Boden und Torrahmen fortgesetzt. Bereits im selben Schritt erreichte Austritte werden direkt ausgewertet. Die Abwehr eines Fehlschusses gibt keine Parade und keinen Notenbonus. Geht der Schuss nach der Berührung ins Tor, zählt er genau einmal für den Schützen. Die Wertung des Torwartkontakts wird dann zurückgenommen.
- **ME-81.** Im Labor zählt die Parade nur mit erfolgreicher Wertung. In der Strafstossszene zählt ein unmittelbar ins Tor abgefälschter Abschluss. Ein Nachschuss gehört nicht mehr zu diesem Strafstoss. Alle Szenengrenzen bleiben unverändert.
- **QS-01.** Die erste Kopfballszene löste bei 1,70 m keine Kopfballaktion aus. Der Test stellt jetzt eine erreichbare Flanke auf Kopfhöhe her. Vor der Korrektur scheiterten mit der bereinigten Ausgangslage 13 der 22 gezielt geprüften Fälle. Danach bestehen alle 22. Die unabhängige Kontrolle mit Startwert 42, Heim 12 und Gast 1 meldet in 4AC eine und in 4AD null Abweichungen bei drei Schüssen.
- **ME-04 und QS-02.** In der separaten Referenzpartie mit Startwert 42, Heim 1 und Gast 2 bleiben Ergebnis, 110 760 Schritte und 31 877 Ereignisse erhalten. Die alte Prüfsumme wurde in einer Ereigniskopie allein durch Rücksetzen der Wertungen für Schuss 56554 und Kontakt 56576 wiederhergestellt. Die neue Referenz für Unity und .NET ist `5BFDAEBF67136BF3390F4180C76AB8F9DEDDC9A545005D35A1830C0E22A1C3BA`. Der Mac-Test steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Test Run Successful.
Total tests: 1653
     Passed: 1653
 Total time: 1.2673 Minutes
```

### Entwicklungsmessung 4AD · 17. Dezember 2026

- **ME-07 und ME-80 bis ME-83.** [Messung und Vergleich](Abnahme-E1/Runde-28/README.md) für `7b31b97`. 63 von 73 Kriterien erfüllt, neun verfehlt, persönliche Sichtung offen. Der Rückgang um ein Kriterium folgt aus der Korrektur. Die Schussquote der Hauptreihe sinkt von 32,88 auf 29,35 %, die der Gegenprobe auf 28,59 %. Die 30 Szenen bestehen mit je 100 Versuchen ab 42, 100 ab 2242 und 500 ab 2242. Die 200 technischen Wiedergaben stimmen mit den protokollierten Abläufen überein.
- **ME-04, ME-31, ME-41 und SPI-17.** Alle 325 in 4AC identifizierten Fehlschüsse werden richtig gewertet. 1 707 der 2 102 Torwartkontakte sind erfolgreiche Paraden. 70 Abschlüsse führen trotz Kontakt zu einem Tor. Auch in der Gegenprobe werden 316 Fehlschüsse aus der Wertung genommen. Bei allen 792 Partien konnten die alten Prüfsummen allein durch Wiederherstellen der früheren Erfolgsmerkmale in einer Ereigniskopie rekonstruiert werden. Die Ergebnisse und die physischen Abläufe sind unverändert.
- **Offen.** In der Hauptreihe fehlen bei gleich vielen Abschlüssen 244 Schüsse aufs Tor und 660 Ecken bis zur jeweiligen Untergrenze. Nur 639 von 3 371 Vollspannschüssen ausserhalb des Strafraums gehen aufs Tor. Die nächste Untersuchung betrifft die Zielwahl und Streuung. Von 2 904 Ecken folgen 778 auf eine vorangehende Ecke als letzte Spielfortsetzung. Elf von 36 Team-Saisons verletzen die Mustergrenze. Die Überschreitungen bleiben auch bei weiteren Partien bestehen. Die Reihe wurde deshalb nicht auf 10 000 Ligapartien verlängert. Paket 5 und die spielbare Karriere bleiben gesperrt.
- **QS-01 und QS-02.** Das entpackte Git-Archiv kompiliert unter Linux x64. Die Unity-CLI prüft 233 Dateien ohne Fehler und Warnungen. Der Editorlauf auf dem Mac und der Gerätenachweis stehen aus.

Auszug aus dem Test des Quellarchivs und der Labormessung

```text
Test Run Successful.
Total tests: 1653
     Passed: 1653
 Total time: 1.3218 Minutes
Bericht/report.md · 396 Partien je Modus · 63/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 518 s
```

### Korrektur 4AE · Richtung von Vollspannschüssen · 17. Dezember 2026

- **ME-14 und ME-32.** Die Ausgangsmessung bestätigt die Prüfsummen aller 396 Partien von 4AD. Alle 3 371 Vollspannschüsse ausserhalb des Strafraums zielten zwischen die Pfosten. 3 182 stammten aus dem offenen Spiel, 189 aus direkten Freistössen. Die bisherige Gleichverteilung der seitlichen Richtungsfehler ergibt bei Distanzschüssen viele grosse Abweichungen.
- Die neue Modellannahme für Vollspannschüsse von Feldspielern aus dem laufenden Spiel berücksichtigt, dass sich Abweichungen von Standbein und Treffpunkt ausgleichen können. Die Richtungsziehung bleibt bis 13,5 m unverändert. Bis 18 m geht sie in eine symmetrische Dreiecksverteilung über. Extreme bleiben erreichbar. Schärfe, Höhe, Zielwahl und Anzahl der Zufallsziehungen bleiben unverändert. Beide Versionen werden mit denselben Startwerten gemessen.
- **ME-04, QS-01 und QS-02.** Acht der 14 neuen Fälle scheiterten mit 4AD, danach bestanden alle 187 gezielt geprüften Fälle. Die Referenzpartie mit Startwert 42, Heim 1 und Gast 2 endet 2 zu 1. Zwei unabhängige Läufe vergleichen jeweils die 111 280 Schritte und 32 409 Ereignisse beider Modi. Die neue Prüfsumme ist `C0CD1CAC3020F917D24232F3BE5D142F2FDE2E20F955B14DD55B9664392C3D92`. Der Test im Unity-Editor auf dem Mac steht aus.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Test Run Successful.
Total tests: 1667
     Passed: 1667
 Total time: 1.3132 Minutes
```

### Entwicklungsmessung 4AE · 17. Dezember 2026

- **ME-07 und ME-80 bis ME-83.** [Messung und Vergleich](Abnahme-E1/Runde-29/README.md) von `1ce35c1` mit `7b31b97`. 65 von 73 Kriterien erfüllt. 396 Ligapartien ab Startwert 42 und 396 weitere ab 1042 zeigen in beiden Builds je null abweichende Ergebnisse oder Verläufe zwischen Voll- und Schnelllauf. Alle 30 Szenen bestehen bei 100 Versuchen ab 42, 1042 und 2242 sowie 500 ab 2242. Die 200 technischen Wiedergaben aus 157 Partien stimmen überein. Die persönliche Beurteilung der Plausibilität bleibt offen.
- **ME-14 und ME-32.** Beim ersten geänderten Schuss jeder Partie kommen 99 statt 75 Schüsse aufs Tor. 79 statt 60 werden pariert, 20 statt 15 gehen ins Tor. Die Quote über alle Abschlüsse der Hauptreihe steigt von 29,35 auf 32,45 %. Die Gegenprobe steigt von 28,59 auf 31,72 % und verfehlt die Untergrenze um 26 Schüsse aufs Tor. Bei Startwert 70, Heim 9, Gast 1 und Zielschritt 5039 zeigt der Debugger den Vollspannschuss von Spieler 24 bei 5119 und das Tor bei 5134.
- **Offen.** In der Hauptreihe verfehlen Ecken, Strafstösse, Tore nach der Pause, Standardtore, Kopfballtore und Angriffsmuster die Grenzwerte. Sechs von 36 Team-Saisons liegen über 15 %, in der Gegenprobe zwölf. Eine Verlängerung der Messung kann diese abgeschlossenen Saisons nicht ändern. Die Abnahme über 10 000 Ligapartien bleibt ausstehend. Als Nächstes die Absicherung und die verfügbaren Abspiele bei schnellen zentralen Ballgewinnen prüfen. Paket 5 und die spielbare Karriere bleiben gesperrt.
- **QS-01 und QS-02.** Das entpackte Git-Archiv kompiliert unter Linux x64. Die Unity-CLI prüft 233 Dateien ohne Fehler oder Warnungen. Die Editorprüfung und der Leistungsnachweis auf dem Mac stehen aus.

Auszug aus dem Test des Quellarchivs und der Labormessung

```text
Test Run Successful.
Total tests: 1667
     Passed: 1667
 Total time: 1.8136 Minutes
Bericht/report.md · 396 Partien je Modus · 65/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 571 s
```

### Korrektur 4AF · Blickrichtung beim Absichern · 17. Dezember 2026

- **ME-10, ME-11 und ME-16.** Die 20 schnellen zentralen Tore aus den zu häufigen Gruppen der Hauptreihe von 4AE wurden mit allen 19 Spielverläufen nachgeprüft. In der Partie mit Startwert 289 verliert der Innenverteidiger zu den Schritten 13697 und 13707 den zuvor erkannten Ballführer aus dem Blick. Beim Rückwärtslauf und Schulterblick bezieht ein Feldspieler jetzt den erwarteten Laufweg eines zentral auf das Tor zudribbelnden Gegners ein.
- Die Korrektur gilt nur für eine aktuelle gemeinsame Sichtung von Ball und Läufer, wenn der Verteidiger auf der Torseite steht und keinen anderen Spieler deckt. Sie verwendet die Gefahrenzone der bestehenden Absicherung und die Vorausschau von drei Schritten plus Antizipation. Ein verdeckter Richtungswechsel bleibt unerkannt. Körperstellung, geplante Rundblicke und Reaktionsregel bleiben erhalten. Neue Informationen können die nächste Reaktion verändern.
- **ME-04, QS-01 und QS-02.** Acht der zehn neuen Tests scheiterten vor der Änderung. Danach bestanden 710 gezielte Tests. In der Referenzpartie mit Startwert 42, Heim 1 und Gast 2 stimmt der Voll- mit dem Schnelllauf bei 110 400 Schritten und 31 311 Ereignissen überein. Zwei unabhängige Läufe bestätigen das 1 zu 0 und die Prüfsumme `F2144017CBD887A29C978B2F1056E8770C25B52BAB4C6A70761BB5EEC8DC16AF`. Die Unity-CLI prüft 233 Dateien ohne Fehler oder Warnungen. Die Editorprüfung auf dem Mac bleibt ausstehend.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Test Run Successful.
Total tests: 1677
     Passed: 1677
 Total time: 56.2981 Seconds
```

### Korrektur 4AG · Eigener Ballbesitz beendet die Absicherung · 17. Dezember 2026

- **ME-10, ME-12 und ME-16.** In der Einzelprüfung mit den 396 Ausgangspartien von 4AE betraf die erste Variante 4AF auch 22 Entscheidungen unmittelbar nach dem eigenen Ballgewinn. Bei sieben änderte sich die gewählte Aktion. Der Spieler kennt seinen eigenen Besitz und verwendet in diesem Fall wieder den regulären Blick. Die Regel bezieht keine Information über den aktuellen Ballbesitz anderer Spieler ein.
- **QS-01, QS-02 und ME-04.** Vier zusätzliche Tests für beide Spielrichtungen mit und ohne fälligen Rundblick scheiterten mit 4AF und bestehen nach der Korrektur. Alle 192 gezielt geprüften Fälle bestehen. Die Referenzpartie mit Startwert 42 und Team 1 gegen 2 bleibt gegenüber 4AF unverändert. Die Einzelvergleiche und die Ligareihen stehen getrennt von der Freigabe.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Test Run Successful.
Total tests: 1681
     Passed: 1681
 Total time: 2.9216 Minutes
```

### Entwicklungsmessung 4AF und 4AG · 17. Dezember 2026

- **ME-07 und ME-80 bis ME-83.** [Messung und drei Build-Vergleiche](Abnahme-E1/Runde-30/README.md) für `1ce35c1`, `fea552b` und `d03c7fd`. 4AE erfüllt 65, 4AF erfüllt 63 und 4AG erfüllt 64 von 73 Kriterien. Alle 30 Szenen bestehen in 4AG mit je 100 Versuchen ab den Startwerten 42, 1042 und 2242 sowie 500 ab 2242. Die 396 Ligapartien je Reihe und Modus stimmen zwischen Voll- und Schnelllauf bei Ergebnissen und Verlaufsprüfsummen überein. Alle 200 technischen Wiedergaben aus 157 Partien mit 416 Toren stimmen mit den protokollierten Verläufen überein. Die persönliche Sichtung steht aus.
- **ME-10, ME-11, ME-12 und ME-16.** Beim ersten geänderten Blick je Spiel sehen die Verteidiger Ball und Läufer gemeinsam in 382 von 396 Situationen. Mit 4AE gelang das in einer dieser Situationen. In 78 Fällen ändert sich die Deckungszuordnung. Der Vergleich enthält ausschliesslich Situationen mit verändertem Blick. Nach eigenem Ballgewinn entfällt die Korrektur. Auf den Ausgangsstellungen von 4AE stimmen alle weiteren 4 755 Datensätze mit dem ersten Versuch überein. Im Debugger mit Startwert 83, Heim 1, Gast 2 und Zielschritt 7723 deckt Heim Nr. 4 bei 7803 weiterhin Gast Nr. 11.
- **Offen.** Die Hauptreihe erreicht den Zielbereich für Kopfballtore und Tore nach der Pause. Sie verfehlt Tore je Partie, Remis, Ecken, Strafstösse und deren Verwertung, Standardtore und Angriffsmuster. Acht von 36 Team-Saisons überschreiten die Mustergrenze. Das Maximum liegt bei 30 %. In der Gegenprobe ab Startwert 1042 fallen 1 044 Tore. Zehn von 36 Team-Saisons überschreiten die Mustergrenze. Bei elf der 17 schnellen zentralen Tore aus auffälligen Gruppen der Hauptreihe stehen zwar Feldspieler näher an der Torlinie als der Ball, aber alle seitlich ausserhalb des erweiterten Schusswegs. Diese abgeschlossenen Saisons können durch zusätzliche Partien nicht geändert werden. Die Abnahme über mindestens 10 000 Ligapartien bleibt offen. Paket 5 und die spielbare Karriere bleiben durch ME-07 gesperrt.
- **QS-01 und QS-02.** Das entpackte Git-Archiv kompiliert unter Linux x64. Alle 1 681 Tests bestehen. Die Unity-CLI prüft 233 Dateien ohne Fehler und Warnungen. Die Prüfung der Darstellung im Editor und der Leistungsnachweis auf dem Mac stehen aus.

Auszug aus dem Test des Quellarchivs und der Labormessung

```text
Test Run Successful.
Total tests: 1681
     Passed: 1681
 Total time: 2.5845 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 805 s
```

### Korrektur 4AH · Absicherung im Spielaufbau · 17. Dezember 2026

- **ME-10, ME-11, ME-15 und ME-16.** Vor dem Eingriff wurden alle zentralen Ballverluste bis 32 m vor der eigenen Torlinie in zwei Reihen mit je 396 Ligaspielen von 4AG untersucht. In der Hauptreihe gibt es 7 734 solcher Ballverluste. Bis 16,5 m vor der Torlinie folgt bei freiem Schussweg in 176 von 306 Fällen ein Abschluss innerhalb von sieben Sekunden. Steht mindestens ein Feldspieler im erweiterten Schussweg, sind es 228 von 561. Die Gegenprobe liefert 163 von 280 und 225 von 535. Die Vergleiche beschreiben Zusammenhänge. Die Situationen unterscheiden sich auch in anderen Merkmalen.
- Der absichernde Innenverteidiger rückt im eigenen Spielaufbau hinter einem bedrängten Mitspieler ein. Der Verteidiger muss den Ball, den Mitspieler und den anlaufenden Gegner gerade sehen. Die Bewegungen beider Spieler müssen innerhalb der Vorausschau einen Zweikampf ermöglichen. Eine sichtbare Absicherung durch einen anderen Feldspieler hat Vorrang. Der Torhüter zählt dabei separat. Die Entscheidung verwendet weder das spätere Ergebnis des Zweikampfs noch die gemessenen Torquoten.
- **QS-01, QS-02 und ME-04.** Acht von 14 neuen Tests scheiterten vor der Korrektur. Anschliessend bestanden 161 gezielt ausgewählte Tests. Vier zusätzliche Grenzfälle zum relativen Tempo und zur Position vor dem eigenen Tor erhöhen diese Zahl auf 165. Die Referenzpartie von Heim 1 gegen Gast 2 mit Startwert 42 endet 2 zu 0. Voll- und Schnelllauf stimmen bei 110 880 Schritten und 33 030 Ereignissen überein. Beide Wiederholungen ergeben `0D39750BCE379B76D2BD3FCB7325481D6182868C393034009F6AEE58B2F391BF`. Die Unity-CLI meldet für 233 Dateien keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Test Run Successful.
Total tests: 1699
     Passed: 1699
 Total time: 1.1277 Minutes
```

### Korrektur 4AI · Reaktionszeit beim Abfangen von Schüssen · 17. Dezember 2026

- **ME-10, ME-11, ME-25 und ME-31.** Feldspieler konnten einen Schuss seitlich aus 74 cm Entfernung kontrollieren, selbst wenn er erst zwei Schritte unterwegs war oder ungesehen im Rücken vorbeiflog. Die bestehende Prüfung von Reaktionszeit und Sichtkontakt galt für Zuspiele und Klärungen. Sie gilt jetzt auch für die bewusste Ballannahme durch Feldspieler nach Schüssen. Körpernahe Kontakte, physische Blocks und die eigenständige Torwartreaktion bleiben erhalten.
- **QS-01, QS-02 und ME-04.** Im ersten Lauf scheiterten sechs der 14 neuen Tests, bei hohen Schüssen zwei weitere von vier. Nach der Korrektur bestehen alle 232 gezielt ausgeführten Tests. Der Voll- und Schnelllauf der Referenzpartie mit Startwert 42, Heim 1 und Gast 2 stimmen bei 111 480 Schritten und 31 736 Ereignissen überein. Das Spiel endet 3 zu 0. Zwei unabhängige Wiederholungen ergeben `F0C771C5496301054C8C8450892A0E00C9F2F867C71A0EE315B1AF5ED2379EFF`. Die Unity-CLI meldet für 233 Dateien keine Fehler oder Warnungen.

Ausgabe von `bash scripts/test.sh` unter Linux

```text
Test Run Successful.
Total tests: 1717
     Passed: 1717
 Total time: 2.5248 Minutes
```

### Entwicklungsmessung 4AH und 4AI · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Messung und drei Vergleiche](Abnahme-E1/Runde-31/README.md) für `d03c7fd`, `5cf08ed` und `7077b3a`. Der Ausgangsstand 4AG erfüllt 64 der 73 Kriterien, 4AH erfüllt 64 und 4AI erfüllt 66. Je Stand wurden zwei getrennte Reihen mit je 396 Ligaspielen in beiden Modi ausgewertet. Ergebnis und Verlaufsprüfsumme stimmen in jedem Spiel des jeweiligen Stands überein.
- **ME-15 und ME-16.** Bei den ersten geänderten Laufzielen je Partie kommen in der Projektion 125 statt 82 Verteidiger in den erweiterten Schussweg. Im vollständigen Spiel sinken die Gegentore nach zentralen Ballverlusten nur in der Gegenprobe. Eine dauerhafte Verbesserung der Abwehr ist damit offen.
- **ME-10, ME-11, ME-25, ME-31 und ME-82.** Bei 4AH erfüllten 225 von 527 zugelassenen flachen Schussannahmen die Sicht- und Reaktionsbedingungen für Zuspiele nicht. In 4AI sind es null von 348. In der Partie mit Startwert 105, Heim 3, Gast 8 und Zielschritt 302 nimmt Heim Nr. 4 den Schuss in Schritt 382 nicht mehr unrealistisch früh an.
- **ME-81, QS-01 und QS-02.** Im entpackten Git-Archiv von 4AI bestehen alle 1 717 Tests. Die Unity-CLI überprüft 233 Dateien ohne Warnung oder Fehler. Alle 30 obligatorischen Szenen bestehen. Auch die Kontrollreihen sind grün. 200 technische Wiedergaben stimmen mit der Aufzeichnung überein. Die persönliche Plausibilitätsprüfung und der Test auf dem Mac bleiben offen.
- **Freigabe ausstehend.** Die Hauptreihe verfehlt Heimsiege, Auswärtssiege, Ecken, Standardtore und die Mustergrenze. Bei neun von 36 Team-Saisons liegt ein Muster über 15 %. Der Höchstwert ist 3 von 11 Toren. Weitere Partien können eine abgeschlossene Team-Saison nicht verändern. Die vollständige Abnahme über mindestens 10 000 Ligapartien steht aus. Paket 5 und die spielbare Karriere bleiben gesperrt.

Auszug aus dem Test des Quellarchivs und der Entwicklungsmessung

```text
Test Run Successful.
Total tests: 1717
     Passed: 1717
 Total time: 2.1364 Minutes
Bericht/report.md · 396 Partien je Modus · 66/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 662 s
```

### Korrektur 4AJ · Kopfballablage im Angriffsdrittel · 17. Dezember 2026

- **ME-10, ME-12 und ME-25.** Bei einem Kopfball ohne direkten Abschluss zielten Angreifer immer zum Flügel. In 4AI folgten in zwei Reihen zu je 396 Spielen 3 313 und 3 425 Abstösse auf solche Klärungen. Bei einer erreichbaren Hereingabe kann der Spieler nun einen beobachteten Lauf anspielen. Die geschätzte Abseitslinie, Körperausrichtung, Abstand und Risiko im Passweg begrenzen die Auswahl. Bei einem direkten Abschluss oder einer Notabwehr vor dem eigenen Tor gilt die bisherige Entscheidung.
- **ME-14 und ME-30.** Ein Zuspiel per Kopf nutzt die Kopfballtechnik für Tempo und Streuung. Die Flugbahn beginnt am tatsächlichen Kontaktpunkt. Ob ein Mitspieler, Gegner oder niemand den Ball erreicht, bestimmt das anschliessende Spiel.
- **QS-01, QS-02 und ME-04.** Vor der Änderung scheiterten sechs von 17 gezielten Fällen. Danach bestehen zunächst 387 ausgewählte Tests und nach 14 weiteren Grenzfällen 401. Die beiden Ausführungsarten der Referenzpartie mit Startwert 42, Heim 1 und Gast 2 ergeben je 111 240 Schritte, dieselben 32 960 Ereignisse und 3:0. Die strenge Projektprüfung mit der Unity-CLI erfasst 233 Dateien ohne Befund.
- **ME-07, ME-80, ME-81 und ME-83.** Alle 30 Szenen bestehen mit je 100 Versuchen ab 42 und 2242 sowie 500 ab 2242. Der Vergleich mit 4AI läuft separat. Die Referenzprüfsumme kennzeichnet die Reproduzierbarkeit der neuen Version. Die Freigabe bleibt gesperrt.

### Entwicklungsmessung 4AJ · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Vergleich, Grundlinienkontakte und Kopfballablagen](Abnahme-E1/Runde-32/README.md) für `7077b3a` und `044c8b5`. In der Hauptreihe erreicht 4AJ 64 von 73 Kriterien, zuvor waren es 66. Die Übernahme und die spielbare Karriere bleiben gesperrt. Zwei Reihen mit je 396 Ligaspielen liefern zwischen Voll- und Schnelllauf keine Abweichung.
- **ME-12 und ME-25.** Beim ersten geänderten Kopfball je Spiel erreicht der Ball in der Hauptreihe 222 statt 42 Mitspieler bei 395 Vergleichen. In der Gegenprobe sind es 221 statt 30 bei 394 Vergleichen. Die Zahl der anschliessenden Abstösse sinkt, dafür nehmen die Einwürfe zu. In der ersten Reihe gehen 925 von 2 801 Ablagen direkt ins Seitenaus.
- **ME-81 und ME-82.** 30 von 30 Szenen und 1 748 von 1 748 Tests bestanden. 200 technische Wiedergaben stimmen überein. Fünf Beispiele wurden in beiden Versionen mit der Spielabfrage nachgestellt. Im Match-Labor führt Startwert 142 mit Heim 10, Gast 2 und Zielschritt 4293 zur Ablage von Gast Nr. 6 auf Nr. 11 in Schritt 4373.
- **Offen.** In drei Team-Saisons der Hauptreihe und neun der Gegenprobe überschreitet ein Muster die Grenze von 15 %. Die frühere Version lag bei neun bzw. sechs. Die nächste Untersuchung betrifft die Zielwahl und Flugbahn an der Seitenlinie sowie den Abschluss nach der Ecke. Die Abnahme über mindestens 10 000 Partien, die persönliche Sichtprüfung und der Test auf dem Mac stehen aus.

```text
Test Run Successful.
Total tests: 1748
     Passed: 1748
 Total time: 1.1640 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 623 s
```

### Korrektur 4AK · Ballannahme nach Einwürfen (ME-10, ME-12, ME-14, ME-25) · 17. Dezember 2026

- Im Stand 4AJ köpfte der Empfänger einen fallenden Einwurf selbst ohne Gegnerdruck oft direkt zum Einwerfer ins Seitenaus. Vier der ersten elf neuen Fälle schlugen auf 4AJ fehl.
- Ein Feldspieler der einwerfenden Mannschaft darf für einen Schritt warten, wenn er den Ball nach der Freigabe gesehen hat. Die Sicht darf höchstens 3 + Antizipation Schritte zurückliegen. Die bisherigen Flug- und Druckgrenzen für sinkende Verlagerungen gelten auch hier. Beim nächsten Schritt können alle Spieler erneut zum Ball.
- 389 gezielte Tests bestanden, danach 398 mit Grenzfällen zu Sicht, Abstand, Konkurrenz und Flanke. In der Referenzpartie mit Startwert 42 stimmen die beiden Modi über 109 800 Schritte und 32 391 Ereignisse überein. Die Referenz wurde nach Wiederholung aktualisiert. Die drei zusätzlichen Szenenreihen bestehen jeweils 30 von 30 Aufgaben.

### Entwicklungsmessung 4AK · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Einwürfe, Debugger-Beispiele und Vergleich](Abnahme-E1/Runde-33/README.md) von `044c8b5` und `8173424`. 4AK erfüllt 66 von 73 Kriterien, 4AJ erfüllte 64. Alle 792 Ligapartien der beiden Gruppen erreichen zwischen Voll- und Schnelllauf denselben Verlauf. Die Übernahme und die spielbare Karriere bleiben gesperrt.
- **ME-12 und ME-25.** Je 100 Einwürfe gehen 3,93 statt 6,18 und 3,78 statt 6,34 Rückgaben zum Einwerfer direkt ins Aus. Die Teams versuchen seltener eine solche Ablage. Von den versuchten Rückgaben scheitert ein grösserer Anteil. Die Zielwahl und die Schärfe bleiben zu prüfen.
- **ME-81 und ME-82.** Je 1 768 Tests beim Commit und im entpackten Quellarchiv, 30 von 30 Szenen und 200 technische Wiedergaben bestanden. Sechs Beispiele wurden in beiden Versionen nachgestellt. Im Match-Labor führt Startwert 183 mit Heim 10, Gast 5 und Zielschritt 2543 zur Brustannahme von Heim Nr. 7 in Schritt 2638.
- **Offen.** Acht Teamsaisons in der Hauptreihe und fünf in der Gegenprobe überschreiten 15 %. In beiden Gruppen fällt Team 9 mit schnellen zentralen Vollspannabschlüssen auf. Ecken und Standardtore bleiben in beiden Gruppen zu selten. Die Abnahme über mindestens 10 000 Ligapartien, die persönliche Sichtprüfung und der Mac-Test stehen aus.

```text
Test Run Successful.
Total tests: 1768
     Passed: 1768
 Total time: 1.2749 Minutes
Bericht/report.md · 396 Partien je Modus · 66/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 546 s
```

### Korrektur 4AL · Freilaufen nach dem Einwurf · 17. Dezember 2026

- **ME-10, ME-11 und ME-15.** In 4AK versucht der Einwerfer zunächst, seinen eigenen Wurf abzufangen. Bei Startwert 44, Heim 3 und Gast 10 wechselt die Laufrichtung noch vor der Rückgabe. Beim geringsten Abstand von 1,272 m in Schritt 5820 stammt die letzte Ballsichtung aus Schritt 5803.
- In 4AL merkt sich der Einwerfer Ort und Zeitpunkt seines Wurfs. Für höchstens eine Sekunde bietet er sich drei Meter innerhalb des Feldes auf Höhe des Abwurfs an. Erkennt er am Ball eine neue Aktion, Kontrolle, einen neuen Flug oder den Wechsel der angreifenden Seite, entscheidet er wieder regulär. Ein verdeckter Wechsel beeinflusst den Lauf erst nach einer neuen Sichtung. Eine neue Spielfortsetzung löscht die Erinnerung.
- Sechs von acht neuen Fällen zeigten den Fehler in 4AK. Nach der Korrektur bestehen 422 gezielte Tests und mit den zusätzlichen Grenzfällen 434. In der Referenzpartie mit Startwert 42, Heim 1 und Gast 2 stimmen beide Modi über 111 400 Schritte und 32 173 Ereignisse bei 3:0 überein. Die Referenz ist nach Wiederholung aktualisiert. Drei ergänzende Szenenreihen bestehen je 30 von 30 Aufgaben.

### Entwicklungsmessung 4AL · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Laufwege beim Einwurf und Abschlüsse nach zentralem Ballgewinn](Abnahme-E1/Runde-34/README.md) für `8173424` und `fcfd82f`. Der Kandidat erfüllt 64 von 73 Kriterien, zuvor 66. Keine Übernahme und kein Ausbau der Karriere. Die Hauptreihe und Gegenprobe umfassen 792 Ligapartien je Modus. Zwischen Voll- und Schnelllauf stimmt jeder Verlauf überein.
- **ME-10 und ME-15.** Der Anteil der Kopfballrückgaben, die den Einwerfer erreichen, steigt in der Hauptreihe von 42,09 % auf 90,75 % und in der Gegenprobe von 44,31 % auf 89,85 %. Die direkten Ausbälle gehen von 576 auf 36 und von 558 auf 40 zurück.
- **ME-81 und ME-82.** 1 788 Tests je vollständigem Lauf beim Commit und aus dem Quellarchiv, 30 von 30 Szenen und 200 technische Wiedergaben bestanden. Fünf Einwürfe wurden in beiden Versionen über die Spielabfrage verglichen. Bei Startwert 134, Heim 3, Gast 7, Zielschritt 3461 nimmt Heim Nr. 6 in Schritt 3566 die Rückgabe an.
- **Offen.** Je 17 torlose Spiele in beiden Gruppen. Bei 396 Spielen wären mindestens 24 nötig. In sieben bzw. acht Teamsaisons liegt ein Angriffsmuster über 15 %. Team 10 erzielt in der dritten Saison der Hauptreihe elf von 39 Toren nach schnellen zentralen Angriffen mit Vollspann. Nächster Prüfpunkt sind Schusswege und Abwehrpositionen bei diesen Abschlüssen. Die Abnahme über mindestens 10 000 Ligapartien, die persönliche Sichtung und die Prüfung auf dem Mac fehlen.

```text
Test Run Successful.
Total tests: 1788
     Passed: 1788
 Total time: 1.7660 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 608 s
```

### Korrektur 4AM · Stellung zum Ball beim Vollspann · 17. Dezember 2026

- **ME-14, ME-21, ME-22 und ME-32.** Vier der elf auffälligen Vollspanntore von Team 10 aus Serie 3 von 4AL kamen aus einer seitlichen Lage hinter dem Standbein. Für einen flachen Ball mehr als 11 cm hinter und mindestens 27 cm neben der Standachse greift der Feldspieler beim freien Abschluss zur Innenseite. Direkt hinter dem Standbein bleibt die seitliche Vorlage erhalten.
- Beim flachen Vollspann aus dem Spiel nimmt zwischen 45 cm und 1,25 m Abstand der zusätzliche Schlagimpuls gleichmässig ab. Der Anteil aus dem Anlauf bleibt erhalten. Die Wahl hängt weder vom Verein noch vom Ergebnis ab. Alle Grenzwerte der Abnahme bleiben bestehen.
- Sechs von acht neuen Tests schlugen in 4AL fehl. In 4AM bestehen alle 367 ausgewählten Tests. Die Referenzpartie mit Startwert 42, Heim 1 und Gast 2 endet in beiden Modi 1:1 mit 110 760 Schritten und 32 045 identischen Ereignissen. Zwei Durchläufe bestätigen die Referenz. Drei ergänzende Reihen bestehen je 30 von 30 Szenen.

### Entwicklungsmessung 4AM · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Schussvergleich und Ligamessung](Abnahme-E1/Runde-35/README.md) zu `fcfd82f` und `6bd9f73`. In der Hauptreihe sind 63 von 73 Kriterien erfüllt, zuvor 64. Die zweite Reihe ist eine gesonderte Gegenprobe. Alle 792 Ligapartien liefern in beiden Modi identische Verläufe. ME-07 und ME-83 bleiben wirksam.
- **ME-14, ME-21 und ME-32.** In 4AL gab es 2 051 flache Vollspannschüsse aus seitlicher Rücklage, in 4AM keinen. Im direkten Vergleich des ersten veränderten Abschlusses wechselt die Schussart in 228 Fällen zur Innenseite. Bei 564 Abschlüssen bleibt es beim Vollspann mit angepasstem Impuls. Die Trefferzahl an diesen 792 Stellen fällt von 48 auf 39. Die mittleren Torzahlen beider Ligareihen liegen mit 2,917 und 2,912 im Soll.
- **ME-81 und ME-82.** 1 796 Tests je vollständigem Lauf im Projekt, beim Commit und aus dem Archiv. Alle 30 Szenen bestehen auch die Gegenprobe. Die 200 technischen Wiedergaben und acht direkten Vergleiche über die Spielabfrage stimmen mit den Verläufen überein. Bei Startwert 76, Heim 2, Gast 10, Zielschritt 32444 lässt sich die Parade in Schritt 32538 nachspielen.
- **Offen.** Zehn bzw. sieben von je 36 Teamsaisons überschreiten die Mustergrenze. Team 2 ist in allen sechs Saisons betroffen. In [132 Partien mit diesem Team](Abnahme-E1/Runde-35/Aufbau.md) zeigt sich ein Rückstand beim Weg aus dem Angriffsdrittel in Tornähe. Nächster Prüfpunkt sind die sichtbaren Anspielstationen nach der Ballannahme. Die Abnahme über mindestens 10 000 Partien, die persönliche Sichtung und die Prüfung auf dem Mac stehen aus.

```text
Test Run Successful.
Total tests: 1796
     Passed: 1796
 Total time: 1.4842 Minutes
Bericht/report.md · 396 Partien je Modus · 63/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 560 s
```

### Korrektur 4AN · Erster Blick nach der Annahme · 17. Dezember 2026

- **ME-10, ME-12 und ME-15.** Beim ersten Entscheid nach der Ballannahme im Angriffsdrittel lagen in 4AM freie Anspielstationen häufig ausserhalb des Sichtfelds. Bei 468 Annahmen von Team 2 mit deutlich vom Tor abgewandtem Körper, kürzlich beobachtetem freiem Ball und mindestens einem freien Mitspieler vor dem Ball sah der Empfänger in 191 Fällen eine solche Option.
- Fehlt eine kürzlich beobachtete kurze Anspielstation vor dem Ball, nimmt ein Feldspieler bei neuer Ballkontrolle den nächsten Schulterblick vor, falls die Tormitte ausserhalb seines Sichtfelds liegt und er den freien Ball in den letzten 16 Schritten gesehen hat. Er blickt quer zur Körperachse in Richtung Tor. Eine ohnehin fällige Umschau bleibt erhalten. Der Blick hängt weder von unsichtbaren Spielern noch von der Mannschaft ab. Körperstellung, Laufwege und Passbewertung bleiben beim Blick selbst unverändert.
- Im ersten Testaufbau lag der ankommende Ball in der Kontrollszene mit Blick nach vorne hinter dem Spieler. Die korrigierte Kontrollszene legt den Ball ins Blickfeld. Auf 4AM scheiterten danach sechs von zehn neuen Fällen. Die erste Umsetzung bestand 294 ausgewählte Tests. In der Zusatzprüfung der Szene 9 ab 2242 führte sie jedoch nur in einem von 100 Versuchen zum Schuss. Die Ligamessung dieser Vorprobe wurde abgebrochen.
- Bei einem Doppelpass sah der Empfänger den Mitspieler unmittelbar vor dem Kontakt. Ein erneuter Schulterblick war unnötig. Zwei zusätzliche Tests zeigten den Fehler. 4AN erhält die Blickrichtung, wenn ein noch einschätzbarer Mitspieler mindestens 1,8 m weiter vorne und höchstens 18 m entfernt ist. Die Vorausschau endet nach drei Schritten zuzüglich Antizipation. Nach der Korrektur bestehen 298 gezielte Tests einschliesslich aller 14 neuen Fälle. Die Referenzpartie mit Startwert 42, Heim 1 und Gast 2 endet 2:1 und liefert in beiden Modi 111 360 Schritte und 33 374 identische Ereignisse. Eine Wiederholung bestätigt die Referenz.

### Entwicklungsmessung 4AN · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Schulterblick und Ligavergleich](Abnahme-E1/Runde-36/README.md) zu `6bd9f73` und `7543b77`. In der Hauptreihe sind 64 von 73 Kriterien erfüllt, zuvor 63. Die zweite Reihe ist eine gesonderte Gegenprobe. Alle 792 Ligapartien liefern in beiden Modi identische Verläufe. ME-07 und ME-83 bleiben wirksam.
- **ME-10, ME-12 und ME-15.** Der Empfänger schaut nach der Ballannahme über die Schulter, wenn ihm im Angriffsdrittel der Blick zum Tor und eine aktuelle kurze Anspielstation fehlen. In [27 direkt vergleichbaren Situationen](Abnahme-E1/Runde-36/Sicht.md) mit freier Option erkennt er diese 26-mal, zuvor elfmal. Acht von 72 Teamsaisons überschreiten die Mustergrenze, zuvor 17. Bei Team 2 ist es eine von sechs Saisons, zuvor alle sechs.
- **ME-81 und ME-82.** Je 1 810 Tests bestanden im Projekt, beim Commit und aus dem Archiv. Alle 30 Szenen bestehen auch die Gegenproben. Die 200 technischen Wiedergaben erreichen die vorgesehenen Schritte. Bei Startwert 43, Heim 2, Gast 11, Zielschritt 4197 lässt sich der Pass von Heim Nr. 8 auf Nr. 11 in Schritt 4290 nachspielen.
- **Offen.** 21,96 % bzw. 23,57 % der Tore fallen nach Standards. Das Ziel liegt bei 25–32 %. In 321 von 329 Abseitssituationen nach einer Klärung durch den Angriff im Anschluss an eine [Ecke](Abnahme-E1/Runde-36/Ecken.md) trifft es den Schützen selbst. Als Nächstes sind sein Laufweg und die Entscheidung bei der Weiterleitung zu prüfen. Die Abnahme über mindestens 10 000 Partien, die persönliche Sichtung und die Prüfung auf dem Mac stehen aus.

```text
Test Run Successful.
Total tests: 1810
     Passed: 1810
 Total time: 1.2351 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 532 s
```

### Korrektur 4AO · Rücklauf nach dem Eckball · 17. Dezember 2026

- **ME-15, ME-50 und ME-52.** In 4AN wurde nach 618 Klärungen der angreifenden Mannschaft im Anschluss an eine Ecke 321-mal der Eckschütze wegen Abseits zurückgepfiffen. In den drei nachgestellten Partien mit den Startwerten 59, 85 und 1105 stand er bei der Weiterleitung 5,417 m, 3,107 m und 4,574 m im Abseits. Vor der ersten Codeänderung scheiterten zwölf von 106 Eckballtests, darunter diese drei.
- Der Schütze läuft nach der Flanke diagonal von der Grundlinie weg und bietet sich am Flügel auf Höhe des Elfmeterpunkts an. Sein Ziel liegt 5,5 m innerhalb der Seitenlinie. Er verwendet seine letzte Beobachtung der eigenen Flanke und löst den Lauf beim ersten erkannten Wechsel oder spätestens beim ersten Entscheid nach drei Sekunden auf. Antritt, Richtungswechsel und Laufgeschwindigkeit unterliegen den bestehenden Grenzen. Die Entscheidung des Kopfspielers, die Ballphysik und die Abseitsregel bleiben unverändert.
- Nach der Änderung bestehen 491 gezielte Tests zu Ecken, Einwürfen, Abseits, Flanken und Kopfbällen einschliesslich aller 19 neuen Fälle. In den drei nachgestellten Partien steht der Schütze beim Kontakt des Mitspielers nicht mehr im Abseits. Die Referenz mit Startwert 42 und den Teams 1 und 2 endet 3:1. In beiden Modi stimmen alle 111 800 Schritte und 32 272 Ereignisse überein. Ein zweiter Lauf bestätigt die Referenz.

### Entwicklungsmessung 4AO · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Rücklauf und Ligavergleich](Abnahme-E1/Runde-37/README.md) zu `7543b77` und `ae9bc6f`. In der Hauptreihe sind wie zuvor 64 von 73 Kriterien erfüllt. Die unabhängige Gegenprobe wird getrennt beurteilt. Bei allen 792 Partien stimmen Voll- und Schnelllauf im Verlauf überein. Der Ausbau bleibt gesperrt.
- **ME-15, ME-50 und ME-52.** Bei [78 gleichen Klärungen](Abnahme-E1/Runde-37/Direkt.md) nach der jeweils ersten Ecke sank die Zahl direkter Pfiffe gegen den Schützen von 39 auf null. Bei 30 der 39 früheren Pfiffe kommt die Rückgabe nun an. In den gesamten Reihen mit je 618 solchen Klärungen sinkt die Zahl direkter Pfiffe von 321 auf sechs. Zwei weitere Pfiffe erfolgen nach einem späteren Pass. Die Abseitsregel und die Kopfballentscheidung bleiben unverändert.
- **ME-81 und ME-82.** Je 1 829 Tests bestanden im Projekt, beim Commit und aus dem Quellarchiv unter Linux. Alle 30 Szenen bestehen die Hauptreihe und die Gegenproben. Die 200 technischen Wiedergaben aus 157 verschiedenen Spielen stimmen mit dem Labor überein. Startwert 226, Heim 2, Gast 5, Zielschritt 9379 zeigt die Rückgabe an Heim Nr. 9 und das Tor von Nr. 7 in Schritt 9611.
- **Offen.** Die Anteile der Standardtore liegen bei 23,88 % und 22,02 %. Bei 15 von 72 Teamsaisons wird die Mustergrenze überschritten, zuvor bei acht. Bei den 30 direkt verglichenen erfolgreichen Rückgaben spielt der Schütze im Beobachtungsfenster 24-mal weiter. Alle 24 Abspiele sind Flanken, sechs erreichen einen Mitspieler. Als Nächstes sind die sichtbaren Alternativen und die Strafraumbesetzung bei diesen zweiten Flanken zu prüfen. Die Abnahme über mindestens 10 000 Ligapartien und die persönliche Sichtung stehen aus. Der nachfolgende Mac-Prüflauf ergänzt die technischen Nachweise.

```text
Test Run Successful.
Total tests: 1829
     Passed: 1829
 Total time: 1.7126 Minutes
Bericht/report.md · 396 Partien je Modus · 64/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 547 s
```

### Mac-Prüflauf 4AO · 17. Dezember 2026

Der Projektinhaber hat die Terminalausgabe von `bash scripts/build-mac.command --test` aus dem Projekt 4AO übermittelt. Auf Apple Silicon mit 16 GB RAM, macOS 26.6.2 und Unity 6000.7.0f1 dauerte der Lauf einschliesslich SDK-Einrichtung 81 Sekunden. Der .NET-Build meldete null Fehler und null Warnungen. Alle 1 829 .NET-Testnamen stimmen einschliesslich ihrer Häufigkeit mit dem Linux-Archivlauf überein. Alle zehn Unity-EditMode-Tests bestanden.

**QS-02.** Der Verlauf der Referenzpartie und die Prüfsumme der Standardwelt stimmen unter .NET auf dem Mac und unter Linux sowie in Unity auf dem Mac überein. Dieser Lauf erzeugt keine App und keine DMG. Die Geräteprüfung auf dem Referenzgerät mit 8 GB RAM gemäss QS-05 bleibt offen.

```text
Partie 42 · 111800 Schritte · 32272 Ereignisse · 3:1 · 249A30C0A6FF017CB5C69C44EAE62B9460E902BA91BBDCD302C8384D0FFEB290
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 1829
     Bestanden: 1829
 Gesamtzeit: 15.0184 Sekunden
Unity EditMode · Passed · 10 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 1548 ms · Speichern 349 ms · Laden 615 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Match Unity · Startwert 42 · 3:1 · 402 ms · Verlauf 249A30C0A6FF017CB5C69C44EAE62B9460E902BA91BBDCD302C8384D0FFEB290
```

Die beiden Meldungen «Fehler im Match-Labor» und der Bericht mit 5 von 43 Kriterien stammen aus den drei Fällen von [ReviewImportRequiresTheRecordedBuildAndData](../dotnet/Simulation.Tests/Lab/LabConsistencyTests.cs). Das Labor weist einen abweichenden Build und abweichende Daten zurück. Der dritte Fall importiert die Beobachtungen für eine einzelne Testpartie. Der separate Linux-Lauf dieser drei Tests reproduziert die drei Meldungen und besteht vollständig. Die [Entwicklungsmessung 4AO](Abnahme-E1/Runde-37/Kandidat.md) bleibt bei 64 von 73 erfüllten Kriterien.

### Korrektur 4AP · Lauf zum Flankenziel · 17. Dezember 2026

- **ME-10 und ME-12.** Acht von zehn neuen Tests scheiterten auf 4AO. Bei 6,8 m Abstand in Längsrichtung zum Flankenziel ergab dieselbe Szene für einen Lauf zum Ziel und für die Gegenrichtung jeweils 92 Punkte, in der anderen Spielrichtung jeweils 84. Der Passgeber schätzt nun aus den zuletzt gesehenen Orts- und Geschwindigkeitswerten den Weg bis zum Kopfball. Nach Reaktion und Bremsen rechnet er mit 5 m/s für die verbleibende Flugzeit. Fehlende Reichweite vermindert den Wert der Flanke. Die Wahl bleibt offen. Der Passgeber kennt weder die tatsächliche Sprintreserve noch ungesehene Richtungswechsel.
- **ME-15 und ME-52.** Bei Startwert 59 ändert sich bereits der Spielverlauf vor der ersten Ecke. Die drei bisherigen Abseitstests beginnen deshalb bei der Unterbrechung aus 4AO. Die Testumgebung setzt die beiden Uhren über Reflection und übernimmt den Zufallszustand sowie die Ermüdung der 22 Spieler. Zeitpunkt, Kopfspieler und Ballposition beim ersten Kopfball werden nun ebenfalls geprüft. 4AN scheitert an allen drei Fällen mit 5 417, 3 107 und 4 574 mm Abseits. 4AO und 4AP bestehen alle drei.
- Nach der Korrektur stehen in den beiden gespiegelten Szenen 92 gegen 76 und 84 gegen 68 Punkte. Alle 567 gezielt ausgewählten Tests bestehen. Die Referenzpartie mit Startwert 42 und den Teams 1 und 2 endet 3:1. Voll- und Schnelllauf stimmen in allen 111 760 Schritten und 32 566 Ereignissen überein. Eine zweite Ausführung bestätigt die Prüfsumme.
- Die beiden Rückpasstests verwenden die festen Startwerte 2 und 1. Sie prüfen jetzt beide Entscheidungsgrenzen ausdrücklich. In der ersten Szene bleibt der Fusspass bei 77 Punkten, während die Flanke je nach Laufrichtung 84 oder 68 erreicht. In der gespiegelten Szene lauten die Werte 74 gegenüber 88 oder 72. Mit der 4AO-Assembly scheitern weiterhin acht der zehn Fälle. Die 4AP-Assembly besteht alle zehn. Die Simulation ist für diesen Testschritt unverändert.

### Entwicklungsmessung 4AP · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Vergleich der Flankenwahl](Abnahme-E1/Runde-38/README.md) zwischen `ae9bc6f` und `3f97ab8`. Der Testschritt `e80ebbd` lässt die Simulation unverändert. In der Hauptreihe bestehen 64 von 73 Kriterien. Bei allen 792 Partien in zwei getrennten Reihen stimmen Voll- und Schnelllauf überein. Alle 27 Taktiken mit je 100 Spielen bleiben unter der Grenze von 60 Siegen. Der höchste Wert ist 50.
- **ME-10 und ME-12.** Der Anteil der Flanken, die den vorgesehenen Spieler erreichen, steigt von 22,56 auf 23,92 % und von 23,12 auf 24,24 %. Nach [30 gleichen Rückgaben](Abnahme-E1/Runde-38/Wahl.md) ändert sich die letzte Aktionswahl einmal. Die [erneuten Flanken nach Ecken](Abnahme-E1/Runde-38/Flanken.md) erreichen in der Hauptreihe häufiger und in der Gegenprobe seltener den vorgesehenen Spieler.
- **ME-81 und ME-82.** 1 839 Tests bestehen im Projekt, beim Commit und im entpackten Quellarchiv. Alle 30 Szenen treffen die Erwartungen in allen vier Reihen. Die 200 technischen Wiedergaben aus 157 verschiedenen Partien stimmen mit den aufgezeichneten Verläufen überein. [Partie 44](Abnahme-E1/Runde-38/Sicht.md) mit Heim 3 und Gast 10 zeigt in Schritt 7210 die geänderte Wahl, in Schritt 7226 die Annahme und in Schritt 7239 den Ballverlust.
- **Offen.** 15 von 72 Teamsaisons überschreiten die Mustergrenze. Die Standardanteile liegen bei 22,91 und 24,69 %. Die Abnahme über mindestens 10 000 Ligapartien, die persönliche Sichtung und die Mac-Prüfung für 4AP stehen aus. Als Nächstes sind bei den acht sichtbaren Rückpassoptionen aus 4AO Passweg und Gegnerzugriff zusammen zu prüfen. Die Karriere bleibt gesperrt.

```text
Partie 42 · 111760 Schritte · 32566 Ereignisse · 3:1 · 9AB342D0095791F1FBD38BDA7310C3E436B006DAF42F311C1D1910A713D469EB
Test Run Successful.
Total tests: 1839
     Passed: 1839
 Total time: 33.9721 Seconds
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AO und 4AP.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 8, 'erfüllt': 64, 'offen': 1}
4AP · 200 technische Wiedergaben, 157 verschiedene Partien, 425 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 432 500
Entwicklungsmessung · gesperrt · 588 s
```

### Mac-Prüflauf 4AP · 17. Dezember 2026

Der Projektinhaber hat den Lauf von `bash scripts/build-mac.command --test` mit Unity 6000.7.0f1 auf Apple Silicon, macOS 26.6.2 und 16 GB RAM übermittelt. Nach 82 Sekunden sind 1 839 .NET-Tests und zehn EditMode-Tests bestanden. Der Build meldet null Fehler und null Warnungen. Alle Testnamen einschliesslich ihrer Häufigkeiten stimmen mit dem Linux-Archivlauf überein. Die zwei Meldungen zu abweichenden Zusatznachweisen gehören zu den erwarteten Importtests.

**QS-02.** Die SHA-256-Werte der Referenzpartie und der Standardwelt stimmen unter .NET auf beiden Plattformen und in Unity auf dem Mac überein. Der Lauf erstellt keine App und keine DMG. Die [Abnahme 4AP](Abnahme-E1/Runde-38/README.md), die persönliche Sichtung und QS-05 auf dem Referenzgerät mit 8 GB bleiben offen.

```text
Partie 42 · 111760 Schritte · 32566 Ereignisse · 3:1 · 9AB342D0095791F1FBD38BDA7310C3E436B006DAF42F311C1D1910A713D469EB
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 1839
     Bestanden: 1839
 Gesamtzeit: 15.0082 Sekunden
Unity EditMode · Passed · 10 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 1160 ms · Speichern 350 ms · Laden 724 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Match Unity · Startwert 42 · 3:1 · 452 ms · Verlauf 9AB342D0095791F1FBD38BDA7310C3E436B006DAF42F311C1D1910A713D469EB
Tests abgeschlossen · Dauer 82 s
```

### Korrektur 4AQ · Rückpässe und Gegnerdruck · 17. Dezember 2026

- **ME-10, ME-11 und ME-12.** Auf 4AP scheiterten zwölf von 18 ausgewählten Tests. Für einen Fusspass oder Laufpass mit Ziel hinter dem Passgeber beginnt die Risikobewertung jetzt am beobachteten Ball. Sie berücksichtigt die noch erforderliche Zeit bis zur Abgabe, das gebremste oder fortgeschriebene Ziel und die nominelle Geschwindigkeit auf dem jeweiligen Rasen. Der Spieler rechnet die zuletzt beobachtete Gegnerbewegung über Annahme und Pass zusammen höchstens 14 Schritte weiter. Die tatsächliche Annahme bleibt offen.
- Bei der letzten Kontrolle vor dem Abspiel wird die Entfernung eines sichtbaren Gegners hinter dem Empfänger erst nach seiner Bewegung beurteilt. Dies gilt für beide Passrichtungen. Ein zusätzlicher Test zeigte im ersten Entwurf, dass die Prüfung des Torhüterzuspiels noch mit dem Feldspielertempo rechnete. Zwei der vier neuen Fälle scheiterten. Prüfung und Ausführung nutzen jetzt dieselbe Geschwindigkeitsformel. Die erste Messung wurde abgebrochen und der korrigierte Build neu gemessen.
- Alle 30 gezielt ausgewählten Fälle einschliesslich der 28 neuen Tests bestehen. Bei einer Bewegung in die Rückpassbahn sinkt die Wertung im ersten Test von 48 auf 31 Punkte. Bei einer Bewegung aus der Bahn steigt sie von 70 auf 74. Die Referenzpartie mit Startwert 42 und den Teams 1 und 2 endet 2:1. Voll- und Schnelllauf stimmen in allen 111 440 Schritten und 32 977 Ereignissen überein. Ein zweiter Lauf bestätigt die Referenz.

### Entwicklungsmessung 4AQ · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Rückpässe unter Gegnerdruck](Abnahme-E1/Runde-39/README.md) vergleicht `3f97ab8` und `a9ea6ef`. 64 von 73 Kriterien sind in der Hauptreihe erfüllt. Bei allen 792 Ligapartien der beiden getrennten Reihen stimmen Voll- und Schnelllauf überein. Der höchste Wert der 27 Taktiken liegt bei 49 Siegen aus 100 Partien.
- **ME-10 bis ME-12.** Bei [acht eingefrorenen Spielsituationen](Abnahme-E1/Runde-39/Rueckpass.md) ändern sich zwölf von 16 Bewertungen der Bodenpässe. Die acht Aktionsentscheide bleiben gleich. Im [Angriffsdrittel](Abnahme-E1/Runde-39/LigaPass.md) erreicht der Rückpass den vorgesehenen Spieler in 81,27 statt 80,30 % und 81,76 statt 80,86 % der Fälle. Bei weniger als 2,5 m zwischen Gegner und Zielpunkt sinkt die Quote in beiden Reihen. Nach erfolgreicher Annahme folgt etwas häufiger ein gegnerischer Ballgewinn.
- **ME-81 und ME-82.** 1 867 .NET-Tests bestehen im Projekt, beim Commit und aus dem entpackten Quellarchiv. Alle 30 Szenen treffen in vier Reihen die Erwartungen. Die 200 technischen Wiedergaben aus 157 Spielen stimmen überein. [Startwerte 61 und 53](Abnahme-E1/Runde-39/Sicht.md) zeigen eine gelungene und eine abgefangene Abgabe. Im Prüfarchiv lassen sich beide Abläufe schrittweise vergleichen.
- **Offen.** 17 von 72 Mannschaftssaisons überschreiten die Mustergrenze. Fouls und Ecken liegen in beiden Reihen unter der Vorgabe. Der Lauf über mindestens 10 000 Ligapartien und die persönliche Sichtung der 200 Szenen stehen aus. Als Nächstes die Beobachtung naher Gegner und die Ballannahme nach Rückpässen prüfen. Die Karriere bleibt gesperrt.

```text
Partie 42 · 111440 Schritte · 32977 Ereignisse · 2:1 · D5F3F88DCD06F541588A60BFB83315307E8D0AE55A5436A504B2D08DDAB3AC0D
Test Run Successful.
Total tests: 1867
     Passed: 1867
 Total time: 1.4337 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AP und 4AQ.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 8, 'erfüllt': 64, 'offen': 1}
4AQ · 200 technische Wiedergaben, 157 verschiedene Partien, 438 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 432 500
Entwicklungsmessung · gesperrt · 536 s
```

### Mac-Prüflauf 4AQ · 17. Dezember 2026

**QS-02.** Der übermittelte Testlauf für `898090d` mit Unity 6000.7.0f1 auf Apple Silicon, macOS 26.6.2 und 16 GB RAM dauerte 81 Sekunden. Der Build meldete null Fehler und null Warnungen. Die Namen und Häufigkeiten aller 1 867 .NET-Tests stimmen mit dem entpackten Linux-Archiv überein. Die SHA-256-Werte für Welt und Referenzpartie stimmen unter .NET auf beiden Plattformen und in Unity auf dem Mac überein.

Die beiden Fehlermeldungen beim Import von Zusatznachweisen gehören zu den bestandenen Gegenprüfungen mit abweichendem Build oder abweichenden Daten. Die Anzeige 5/43 gehört zur Testpartie des dritten Importfalls. Die [Entwicklungsmessung 4AQ](Abnahme-E1/Runde-39/README.md) bleibt bei 64 von 73 Kriterien. Die 16 GB RAM weichen vom Referenzgerät mit 8 GB ab. Der Leistungsnachweis nach QS-05 bleibt offen.

```text
SHA-256 Standardwelt 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Partie 42 · 111440 Schritte · 32977 Ereignisse · 2:1 · D5F3F88DCD06F541588A60BFB83315307E8D0AE55A5436A504B2D08DDAB3AC0D
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 1867
     Bestanden: 1867
 Gesamtzeit: 14.9178 Sekunden
Unity EditMode · Passed · 10 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 1033 ms · Speichern 350 ms · Laden 708 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Match Unity · Startwert 42 · 2:1 · 403 ms · Verlauf D5F3F88DCD06F541588A60BFB83315307E8D0AE55A5436A504B2D08DDAB3AC0D
Tests abgeschlossen · Dauer 81 s
```

### Korrektur 4AR · Ballannahme und Kontrollblick · 17. Dezember 2026

- **ME-10 bis ME-12.** Bei einem flachen Pass aus dem Sichtfeld prüft der Spieler am Anfang der Passbahn auch den letzten gesehenen Lauf eines Gegners. Die Erinnerung gilt höchstens 14 Schritte. Die Fortschreibung endet nach höchstens drei Schritten plus Antizipation. Bei Gefahr zieht der Spieler den Fuss zurück und prüft beim nächsten fälligen Blick die geplante Passrichtung. Der Blick erfolgt nur bei fortbestehendem Ballbesitz. Eine Spielunterbrechung löscht die Absicht.
- **ME-21, ME-22 und ME-24.** Für den ersten Kontakt schätzt der Empfänger die relative Ballbewegung über dieselben vier Schritte wie die gegnerische Bewegung. Ein Ball, der schon auf die geschützte Seite rollt, braucht weniger Schub. Rollt der Ball zum Gegner zurück, kann der Spieler ihn stärker abfangen. Die Ballphysik entscheidet weiterhin über den tatsächlichen Weg.
- **Regressionen.** Auf 4AQ scheiterten 15 von 23 neuen Tests. Im ersten Entwurf drehte sich der Spieler vor dem Blick und schaute erneut am Gegner vorbei. Danach zeigten zwei zusätzliche Fälle, dass ein sichtbarer und ein verdeckter Gegner je nach Reihenfolge einen anderen Blick auslösten. Die erste Messung wurde verworfen. Alle 39 gezielten Tests bestehen mit der Korrektur. In Partie 53 mit Heim 8 und Gast 7 hält Heim Nr. 8 den Pass in Schritt 197 zurück, sieht Gast Nr. 10 in Schritt 199 erneut und verliert den Ball in Schritt 206 im Zweikampf.
- **QS-02.** In der Referenzpartie mit Startwert 42 und den Teams 1 und 2 liefern Voll- und Schnelllauf in 112 880 Schritten dieselben 32 640 Ereignisse und ein 6:0. Die zweite Ausführung bestätigt die Prüfsumme.

### Entwicklungsmessung 4AR · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** [Ballannahme und Kontrollblick](Abnahme-E1/Runde-40/README.md) vergleicht `a9ea6ef` und `4552986`. Die Hauptreihe erreicht 63 statt 64 von 73 Kriterien. Remis und torlose Partien erreichen die Vorgabe neu. Heimsiege und beide Strafstosswerte verfehlen sie neu. Voll- und Schnelllauf stimmen für alle 792 Ligapartien der beiden getrennten Reihen überein. Unter 27 Taktiken liegt die höchste Siegquote bei 53 %.
- **ME-10 bis ME-12, ME-21, ME-22 und ME-24.** [24 Paarungen](Abnahme-E1/Runde-40/Annahme.md) zeigen 22 erste Abweichungen bei der Ballmitnahme und zwei zurückgehaltene Pässe. Bei [Rückpässen im Angriffsdrittel](Abnahme-E1/Runde-40/LigaPass.md) mit weniger als 2,5 m Gegnerabstand am Ziel erreicht ein kleinerer Anteil den vorgesehenen Spieler. Bezogen auf angenommene Zuspiele dieser Gruppe sinkt der Anteil gegnerischer Ballgewinne von 26,15 auf 25,49 % und von 26,16 auf 24,86 %. Über alle Abstände steigt er leicht.
- **ME-81 und ME-82.** Im Projekt, beim Commit und im entpackten Archiv bestehen jeweils 1 906 .NET-Tests. Alle 30 Szenen bestehen in vier Reihen. 200 technische Wiedergaben aus 157 verschiedenen Partien stimmen überein. Die Aufzeichnung zu Startwert 53 lässt sich im Prüfarchiv schrittweise vergleichen. Die Projektanleitung enthält den Startbefehl für das sichtbare Match-Labor und einen separaten Szenentest.
- **Offen.** 10 statt 17 von 72 Mannschaftssaisons liegen über der Mustergrenze. Der Abnahmelauf mit mindestens 10 000 Ligapartien und die persönliche Sichtung der 200 Szenen stehen aus. Als Nächstes Entstehung und Ausführung von Standards prüfen, insbesondere direkte Freistösse bei Team 2. Die Karriere bleibt gesperrt.

```text
Partie 42 · 112880 Schritte · 32640 Ereignisse · 6:0 · 86E921483F3091FADC9F2BF45B71F35BBDB5F8DDCEC115B7DC4A853854E360E1
Test Run Successful.
Total tests: 1906
     Passed: 1906
 Total time: 1.4634 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AQ und 4AR.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 9, 'erfüllt': 63, 'offen': 1}
4AR · 200 technische Wiedergaben, 157 verschiedene Partien, 459 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 432 500
Entwicklungsmessung · gesperrt · 530 s
```

### Mac-Prüflauf 4AR · 17. Dezember 2026

**QS-02.** Auf dem Mac des Projektinhabers bestand 4AR (`18402f1`) alle 1 906 .NET-Tests und zehn Unity-EditMode-Tests in insgesamt 66 Sekunden. Der Build mit macOS 26.6.2 auf Apple Silicon meldete null Fehler und null Warnungen. Namen und Häufigkeiten der .NET-Testfälle stimmen mit dem Lauf aus dem entpackten Linux-Archiv überein. Die Standardwelt und die Referenzpartie liefern unter .NET auf beiden Plattformen und unter Unity 6000.7.0f1 auf dem Mac dieselben SHA-256-Werte.

Die beiden Meldungen «Fehler im Match-Labor» bestätigen die erwartete Ablehnung eines abweichenden Builds und abweichender Daten. Die Anzeige 5/43 stammt aus der einzelnen Testpartie des dritten [Importtests](../dotnet/Simulation.Tests/Lab/LabConsistencyTests.cs). Alle drei Fälle bestanden. Die [Entwicklungsmessung 4AR](Abnahme-E1/Runde-40/README.md) bleibt bei 63 von 73 Kriterien. Für QS-05 steht die Messung auf dem Referenzgerät mit 8 GB RAM aus. Der getestete Mac hat 16 GB RAM.

```text
SHA-256 Standardwelt 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Partie 42 · 112880 Schritte · 32640 Ereignisse · 6:0 · 86E921483F3091FADC9F2BF45B71F35BBDB5F8DDCEC115B7DC4A853854E360E1
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 1906
     Bestanden: 1906
 Gesamtzeit: 14.6478 Sekunden
Unity EditMode · Passed · 10 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 954 ms · Speichern 300 ms · Laden 558 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Match Unity · Startwert 42 · 6:0 · 402 ms · Verlauf 86E921483F3091FADC9F2BF45B71F35BBDB5F8DDCEC115B7DC4A853854E360E1
Tests abgeschlossen · Dauer 66 s
```

### Korrektur 4AS · Freistoss, Torwart und Auslinie · 17. Dezember 2026

- **ME-82.** Der Projektinhaber hat in 4AR eine Partie im Match-Labor gespielt. Startwert, Paarung, Ergebnis und Bewertung wurden nicht angegeben. Diese Rückmeldung belegt die Nutzung des Labors. Die vorgeschriebenen 200 Sichtproben je Build sind weiterhin offen.
- **ME-30, ME-32 und ME-50.** Bei angeschnittenen direkten Freistössen berechnet der Schütze den seitlichen Vorhalt mit dem abnehmenden Drall bis zum vollständigen Torlinienübertritt. Die Höhe richtet sich weiterhin nach der Mauer. Die Streuung wird erst nach der Berechnung angewendet. Bei zehn Zielvorgaben in beiden Richtungen sinkt der grösste seitliche Fehler bei sauberem Kontakt von 563 auf 28 mm.
- **ME-40, ME-41 und ME-50.** Bei einem schrägen Schuss kann der kürzeste Abstand zum Torwart ausserhalb seiner Reichweite liegen. Falls dieser Zugriff misslingt, wird die seitliche Reichweite beim Durchgang durch die Torwartebene geprüft. Der zweite Prüfpunkt muss im selben Flugabschnitt liegen. Für beide Punkte gelten die tatsächliche Ballhöhe, die verfügbare Sprungzeit und das Ende des Flugabschnitts. Die Prüfung erzeugt keinen zweiten Zufallsversuch.
- **ME-01, ME-31 und ME-52.** Bei einem freien Ball prüft die Simulation auch langsame Kontakte vor dem Aus. Sie berücksichtigt jede Teilstrecke bis zum Boden, zum Rahmen oder zur Linie. Ein Kontakt mit einem Verteidiger kann den Ball im Feld halten oder ihn über die Grundlinie ablenken. Erst der tatsächliche Übertritt bestimmt die Spielfortsetzung.
- **Regressionen.** Auf 4AR scheiterten sieben von 14 Freistosstests, acht von 14 Torwarttests und 14 von 24 Tests zum Aus. In 4AS bestehen alle 52 Fälle gemeinsam. Die Referenz mit Startwert 42 und den Teams 1 und 2 endet in beiden Modi 0:0 nach 109 800 Schritten mit 32 082 identischen Ereignissen. Der erste Unterschied zu 4AR ist die Parade des Gasttorwarts in Schritt 1771. Vier Schritte später folgt eine Ecke.

### Entwicklungsmessung 4AS · 17. Dezember 2026

- **ME-07, ME-80 und ME-83.** Der [Vergleich von Freistössen, Paraden und Ausbällen](Abnahme-E1/Runde-41/README.md) stellt `4552986` und `64680c7` gegenüber. Die Hauptreihe erfüllt 64 statt 63 von 73 Kriterien. Heimsiege und Strafstossverwertung liegen neu im Zielbereich, die Remisquote fällt darunter. Die höchste Siegquote der 27 Taktiken beträgt 46 %. In den beiden getrennten Reihen zu je 396 Ligapartien stimmen Voll- und Schnelllauf für alle 792 Begegnungen überein.
- **ME-30, ME-32 und ME-50.** In 20 Versuchen bei sauberer Ausführung sinkt die mittlere seitliche Abweichung geschlenzter Freistösse von 226,4 auf 11,8 mm. [Team 2](Abnahme-E1/Runde-41/Standards.md) trifft in der Hauptreihe direkt mit drei von 14 Freistossschüssen, alle mit Vollspann. In der Gegenprobe trifft es mit keinem von 15.
- **ME-01, ME-31, ME-40, ME-41 und ME-52.** Bei schrägen Schüssen wird die Reichweite des Torwarts an einem zweiten Punkt geprüft. Auch langsame Bälle können vor der Auslinie noch abprallen. In elf von [24 Paarungen](Abnahme-E1/Runde-41/Paarungen.md) weichen die Verläufe erstmals bei einem Torwartkontakt ab. Neunmal folgt eine Ecke. Die übrigen 13 Partien verlaufen gleich.
- **ME-81, ME-82 und QS-02.** In drei Läufen einschliesslich des entpackten Projekts bestehen jeweils 1 958 .NET-Tests, davon 52 neue Fälle. Alle 30 Szenen bestehen in vier Reihen. 200 technische Wiedergaben aus 157 verschiedenen Partien stimmen überein. Das Prüfarchiv enthält zwei Aufzeichnungen im Browser. Die Projektanleitung nennt die Eingaben für eine ganze Partie, eine Parade zur Ecke und einen Strafstoss mit Nachschuss.
- **Offen.** 14 statt zehn von 72 Mannschaftssaisons überschreiten die Mustergrenze von 15 %. In beiden Reihen bleiben Ecken, Fouls und Standardtoranteil unter dem Mindestwert. Der vollständige Abnahmelauf über mindestens 10 000 Ligapartien und die persönliche Sichtung stehen aus. Als Nächstes Fouls, Vorteil und Unterbrüche am Strafraum untersuchen. Die Karriere bleibt gesperrt.

```text
Partie 42 · 109800 Schritte · 32082 Ereignisse · 0:0 · 804CC800CEBE6EF8FC5E08E3D2F08C637C089FC8BA24EA039A6997E80D34ED62
Test Run Successful.
Total tests: 1958
     Passed: 1958
 Total time: 1.3588 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AR und 4AS.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 8, 'erfüllt': 64, 'offen': 1}
4AS · 200 technische Wiedergaben, 157 verschiedene Partien, 412 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 431 500
Entwicklungsmessung · gesperrt · 572 s
```

### Mac-Prüflauf 4AS · 17. Dezember 2026

- **QS-02.** Auf dem Mac des Projektinhabers bestanden in 4AS (`ec7e669`) alle 1 958 .NET-Tests und zehn Unity-EditMode-Tests. Der Prüflauf unter macOS 26.6.2 auf Apple Silicon mit 16 GB RAM dauerte 72 Sekunden. Der Build meldete null Fehler und null Warnungen. Die Namen und Häufigkeiten der Testfälle stimmen mit dem entpackten Archiv unter Linux überein. Für die Standardwelt und die Referenzpartie bestätigen .NET auf beiden Systemen und Unity 6000.7.0f1 auf dem Mac die gleichen SHA-256-Prüfsummen.
- **ME-82.** Der Projektinhaber hat zusätzlich die Partie im Match-Labor gespielt. Eine Bewertung der 200 zufälligen Szenen liegt damit noch nicht vor. Die [Entwicklungsmessung](Abnahme-E1/Runde-41/README.md) bleibt bei 64 von 73 Kriterien. Die beiden Fehlermeldungen beim Import sowie der absichtlich unvollständige Lauf mit 5 von 43 Kriterien gehören zu drei bestandenen [Gegenprüfungen](../dotnet/Simulation.Tests/Lab/LabConsistencyTests.cs).

```text
SHA-256 Standardwelt 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Partie 42 · 109800 Schritte · 32082 Ereignisse · 0:0 · 804CC800CEBE6EF8FC5E08E3D2F08C637C089FC8BA24EA039A6997E80D34ED62
Der Testlauf war erfolgreich.
Gesamtzahl Tests: 1958
     Bestanden: 1958
 Gesamtzeit: 14.7781 Sekunden
Unity EditMode · Passed · 10 bestanden · 0 nicht bestanden
Standardwelt Unity · Aufbau 1004 ms · Speichern 350 ms · Laden 650 ms · 3917730 Bytes · SHA-256 252BCFF20D88CD0F30191FA58BFB21D35287E0335E4AC9A356EA32771C33523E
Match Unity · Startwert 42 · 0:0 · 351 ms · Verlauf 804CC800CEBE6EF8FC5E08E3D2F08C637C089FC8BA24EA039A6997E80D34ED62
Tests abgeschlossen · Dauer 72 s
```

### Korrektur 4AT · Zweikämpfe, Strafraumlinie und Vorteil · 17. Dezember 2026

- **ME-26.** Für das zusätzliche Risiko bei einer bevorstehenden Kollision zählt die Zeit bis zur ersten Berührung zweier Körper mit je 300 mm Radius. Die Vorhersage betrachtet wie bisher vier Schritte. Bei seitlichem Vorbeilaufen entfällt der Zuschlag, wenn sich die Bewegungsbahnen relativ zueinander verfehlen. Im ersten von vier Vergleichsfällen liefern 10 000 Versuche mit derselben Zufallsfolge 355 statt 320 Fouls beim frontalen Aufeinanderzulaufen und unverändert 320 bei kreuzenden Bewegungen.
- **ME-26, ME-50 und ME-52.** Beim ausgestreckten Bein gilt der zugewandte Rand des gefoulten Spielers als Kontaktort. Die Strafraumlinie gehört zum Strafraum. Für Spielfortsetzung, Notbremse und Rückpfiff gilt derselbe Ort. Beim Halten zählt weiterhin der festgehaltene Spieler, beim Handspiel der Ball. Die Abgrenzung des Nahkontakts bei 760 mm ist eine Modellannahme aus dem Zweikampfmodell. An dieser Grenze wechselt der berechnete Kontaktort sprunghaft.
- **ME-52.** Ein gespielter Pass gilt erst bei regelkonformer Ballannahme als kontrollierter Raumgewinn. Ein abgefangenes Zuspiel, ein Pass ins Abseits oder ein Ausball für den Gegner können einen Rückpfiff auslösen. Die Frist bleibt bei 50 Schritten. Der Raumgewinn muss mehr als fünf Meter betragen. Ein Schuss verbraucht den Vorteil sofort. Bei einem Folgefoul der verteidigenden Mannschaft kann ein günstigerer Freistoss bestehen bleiben. Ein Strafstoss hat Vorrang, die Sanktionen bleiben für beide Vergehen wirksam.
- **Tests.** Auf 4AS scheiterten 22 von 26 neuen Fällen zu Zweikämpfen und Kontaktort sowie 18 von 30 Fällen zum Vorteil. 4AT besteht alle 56 Fälle. Der Kopfballtest prüft die Entscheidungsfolge bei direkter Ballannahme des Torwarts im selben Schritt. Die Referenz mit Startwert 42, Heim 1 und Gast 2 endet 2:0 nach 110 800 Schritten. Voll- und Schnelllauf stimmen in 32 395 Ereignissen und in ihrer Prüfsumme überein.

### Entwicklungsmessung 4AT · 17. Dezember 2026

- **ME-80 und ME-83.** [Vergleich von 4AS und 4AT](Abnahme-E1/Runde-42/README.md) mit `64680c7` und `baa807b` bei gleichen Eingaben. 4AT erreicht 65 von 73 Kriterien nach 64 in 4AS. Im Prüfbau, beim Commit und aus dem entpackten Projekt bestehen jeweils 2 014 .NET-Tests. Die statische Unity-Prüfung von 233 Dateien meldet keine Fehler. Der Test auf dem Mac steht für diese Fassung aus.
- **ME-26, ME-50 und ME-52.** Die [Foulauswertung](Abnahme-E1/Runde-42/Fouls.md) findet 1 560 lokal übereinstimmende Zweikämpfe. Bei 21 abgefangenen ersten Pässen über fünf Meter vor dem ursprünglichen Foulort pfeift 4AT alle 21 im Moment des Abfangens zurück. Ein Kontakt führt neu zum Strafstoss, zwei zum direkten Freistoss.
- **ME-81 und ME-82.** Je 30 von 30 Szenen bestanden bei 42, 1042 und 2242. Alle 792 Ligapartien in zwei separaten Reihen haben identische Verläufe im Voll- und Schnelllauf. Die 200 technisch geprüften Szenen aus 157 verschiedenen Partien müssen persönlich gesichtet werden. [Einstiege für das Match-Labor](Abnahme-E1/Runde-42/README.md) zeigen die Strafraumlinie, zwei Rückpfiffe und die Tore der beiden Referenzpartien mit Startwert 42.
- **ME-07.** Die Hauptreihe mit 396 Partien erfüllt die beiden Grenzwerte für Fouls und Strafstosshäufigkeit. Verfehlt sind sechs sportliche Zielwerte und der Mindestumfang. Bei den [Standards](Abnahme-E1/Runde-42/Standards.md) liegen 80,39 % bzw. 70,09 % verwandelte Strafstösse ausserhalb von 74 bis 80 %. In 16 von 72 Mannschaftssaisons wiederholt sich das häufigste Tormuster öfter als erlaubt. Die Gegenprobe unterschreitet zusätzlich die Untergrenzen für Tore je Partie und den Anteil torloser Spiele. Paket 5 bleibt gesperrt.
- **Nächster Schritt 4AU.** Schusswahl und Torwartreaktion bei Strafstössen vergleichen, anschliessend Entstehung und Verwertung der Ecken sowie wiederkehrende Abschlusswege aus dem offenen Spiel untersuchen.

```text
Partie 42 · 110800 Schritte · 32395 Ereignisse · 2:0 · 31DEE52F971F14A5B5EFE4F83E9A565A92A95F8914359B8519B7EDBA065BF544
Test Run Successful.
Total tests: 2014
     Passed: 2014
 Total time: 1.4855 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AS und 4AT.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 7, 'erfüllt': 65, 'offen': 1}
4AT · 200 technische Wiedergaben, 157 verschiedene Partien, 395 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 87 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 81 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 431 500
Entwicklungsmessung · gesperrt · 604 s
```

### Korrektur 4AU · Strafstösse, Ecken und Schusswahl · 18. Dezember 2026

- **ME-40, ME-41 und ME-52.** Bei Strafstössen im Spiel und im Elfmeterschiessen beobachtet der Torwart ab dem Schuss den Ball. Die vorhandene Reaktionszeit aus Wahrnehmung, Reflexen und Müdigkeit bestimmt den nächsten Blick und den frühestmöglichen Abdruck. Für den ersten Schritt projiziert der Torwart die neu beobachtete Flugrichtung auf die Linie. Er kennt das Ziel des Schützen nicht. Die anschliessende Parade prüft den tatsächlichen Flug einschliesslich Effet und Abprallern. Im Elfmeterschiessen zählt die Bewegung ausserhalb der Spielzeit nicht zur Laufleistung und Belastung der Partie.
- **ME-32 und ME-50.** Der Schütze wählt bei beiden Arten von Strafstössen denselben Sicherheitsabstand. Vom angestrebten seitlichen Abstand zur Tormitte zieht er ein Drittel der Grundstreuung auf elf Meter ab. Diese Annahme verändert das Ziel vor der Ausführung. Die Verwertung bleibt offen. Im freien Spiel berücksichtigt die Schusswahl beim gemeinsamen Blick auf Ball und Torwart auch dessen Bewegung in Längsrichtung über vier Schritte bis höchstens zur Torlinie.
- **ME-33 und ME-50.** Bei Ecken wird der seitliche Vorhalt bei unbesetzter Spur an der nächsten besetzten Spurgrenze gespiegelt, höchstens bis zum Mitspieler. Nur für den Eckschützen sichtbare aktive Feldspieler im Strafraum kommen in Frage. Fehlt ein solcher Spieler, bleibt das ursprüngliche Ziel ohne festgelegten Empfänger bestehen. Die seitlichen Spuren ergeben sich aus dem bestehenden Abstand von 5,50 m.
- **Tests.** Auf dem unveränderten 4AT-Stand scheiterten 17 von 21 neuen Strafstossfällen, 22 von 26 Eckballfällen und 12 von 14 Fällen zur Schusswahl. 4AU besteht alle 61 neuen Fälle zusammen. Die Referenzpartie mit Startwert 42, Heim 1 und Gast 2 endet 4:0 nach 111 800 Schritten. Voll- und Schnelllauf liefern dieselben 33 478 Ereignisse und dieselbe Prüfsumme. Ein Mac-Prüflauf für 4AT liegt nicht vor.

### Entwicklungsmessung 4AU · 18. Dezember 2026

- **ME-80 und ME-83.** [Vergleich 4AT mit 4AU](Abnahme-E1/Runde-43/README.md) mit `baa807b` und `9dec2cd` bei gleichen Eingaben. Die Hauptreihe erfüllt 63 von 73 Kriterien nach 65 in 4AT. Im Prüfbau, beim Commit und aus dem entpackten Projekt bestehen je 2 075 .NET-Tests mit identischen Namen und Häufigkeiten. Der Build meldet keine Fehler und keine Warnungen. Die statische Prüfung von 233 Dateien findet keine Auffälligkeiten. Ein echter Mac-Lauf für 4AU steht aus.
- **ME-32, ME-40, ME-41 und ME-52.** Bei 67 von 84 auswertbaren Schüssen aufs Tor in der Hauptreihe beginnt der Torwart seinen ersten seitlichen Schritt mindestens 50 ms vor dem Eintreffen des Balls. In 4AT waren es 5 von 96. Die [Ligareihen](Abnahme-E1/Runde-43/Standards.md) ergeben 66 von 90 und 91 von 128 direkt verwandelte Strafstösse. Beide Reihen liegen unter 74 %. In der [Zusatzprobe](Abnahme-E1/Runde-43/Serientest.md) treffen bei gleicher Ausgangslage 10 000 von 13 200 Strafstössen. Diese Versuche zählen nicht zur Abnahme.
- **ME-33 und ME-50.** In der [Eckprobe](Abnahme-E1/Runde-43/Eckprobe.md) ändern sich 792 von 2 376 Zielen. 194 statt 200 der geänderten Flanken erreichen Mitspieler. Die Anpassung verbessert den seitlichen Zielabstand. Für eine bessere Verwertung gibt es noch keinen sicheren Nachweis.
- **ME-81 und ME-82.** Alle 30 Szenen bestehen ab 42, 1042 und 2242. In 792 Ligapartien zweier separater Reihen stimmen Voll- und Schnelllauf beim kompletten Verlauf überein. Die 200 technischen Wiedergaben umfassen 157 verschiedene Partien mit 401 Toren. Die persönliche Sichtung bleibt offen.
- **ME-07.** Unentschieden, Auswärtssiege, Eckballzahl, Strafstosshäufigkeit, Anteil der Tore nach der Pause, Standardtore, Strafstossverwertung, Tormuster und der Mindestumfang verfehlen das Ziel. Bei den Tormustern liegen 13 von 72 Mannschaftssaisons über 15 %, zuvor 16. Die Gegenprobe verfehlt zusätzlich den Mindestwert für Tore je Spiel. Paket 5 bleibt gesperrt.
- **Nächster Schritt 4AV.** Flugzeit und erreichbare Kopfballhöhe bei Ecken mit Laufwegen und Deckung abgleichen. Entstehung der Ecken und wiederkehrende Abschlusswege prüfen.

```text
Partie 42 · 111800 Schritte · 33478 Ereignisse · 4:0 · E2B38C08D0871FDD18BFEA8EA121A5AE5EE421E1AB456F849F58872BD8A2B1B9
Test Run Successful.
Total tests: 2075
     Passed: 2075
 Total time: 1.8286 Minutes
Ligapartien 396 je Modus · identische Verläufe. 500 identische Paarungen für den Stärketest in 4AT und 4AU.
27 Taktiken à 100 Spiele, 100 Pressingpaare, 51 Attribute, 9 Anweisungen. Sichtprüfung offen.
Prüfzeilen {'verfehlt': 9, 'erfüllt': 63, 'offen': 1}
4AU · 200 technische Wiedergaben, 157 verschiedene Partien, 401 Tore, 0 abweichende Verläufe.
Szenen 42 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 70 78 85 100
Kontrollgruppe 2242 100 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 61 77 79 100
Zusatz 2242 500 bestanden 30 von 30. Erfolge in 13, 21, 23, 26 328 383 427 500
Entwicklungsmessung · gesperrt · 558 s
```

### Mac-Prüfung 4AU · 18. Dezember 2026

- **QS-02 und ME-82.** Auf dem Mac mit Apple Silicon und 16 GiB RAM bestehen 2 075 von 2 075 .NET-Tests in 15,1514 s und 10 von 10 Unity-Tests in EditMode mit 6000.7.0f1. Gesamtdauer 71 s. Der Abgleich mit dem Linux-Archiv ergibt identische Testnamen und Häufigkeiten. Die Prüfsummen von Standardwelt und Partie stimmen zwischen .NET und Unity überein.
- **Rückmeldung aus dem Match-Labor.** Das von Hand beobachtete 4:0 stimmt mit der Referenzpartie überein. Die persönliche Bewertung der 200 ausgelosten Szenen der Abnahme ist weiterhin offen.

### Korrektur 4AV · Flugbahn und Laufziel bei Ecken · 18. Dezember 2026

- **ME-10, ME-11, ME-25, ME-30, ME-33 und ME-50.** Bei einem Eckball verändern Winkelabweichungen die Richtung des Ballimpulses. Der Betrag ergibt sich aus der kalkulierten Flugbahn und der Kraftstreuung. Bei 41,498 m Distanz schwankte der Betrag in den drei isolierten Höhenversuchen bisher zwischen 1 336 und 1 383 mm pro Schritt. Nun beträgt er dreimal 1 359 mm pro Schritt.
- Bei einer auf den Angreifer zufliegenden Flanke im gegnerischen Strafraum berücksichtigt er den erreichbaren Kontaktpunkt bereits aus mindestens 26 m Entfernung. Die Projektion nutzt die letzte Beobachtung mit Schätzfehler. In den vier Spiegelungen sinkt der Abstand des Laufziels zum erreichbaren Kontaktpunkt von 16 976–24 858 auf 530–652 mm.
- **Regression.** Die acht ersten zusätzlichen Tests scheiterten auf 4AU. Drei historische Rücklaufproben verwenden ihre ursprünglichen Ballimpulse, Kontaktzeiten und Abseitslinien, damit geänderte Kopfballduelle den Test des Eckschützen nicht verdecken. Zusätzlich wird der erste Kopfballrückpass je Mannschaft und Eckseite aus der festen Eckenreihe mit allen 22 Spielern geprüft. 19 von 19 gezielten und 2 091 von 2 091 .NET-Tests bestehen. Die statische Unity-Prüfung meldet bei 233 Dateien keine Befunde.
- **Messung.** 2 376 gleiche Ecken ergeben 656 angekommene Flanken, 425 Abschlüsse, 403 Kopfballabschlüsse und 64 Tore. Im Vergleichsstand 4AU waren es 557, 380, 356 und 66. Mehr Kontakte und Abschlüsse belegen hier keine höhere Torausbeute. Die Referenzpartie 42 mit Heim 1 und Gast 2 endet 3:0. Die beiden Ausführungen stimmen in 111 240 Schritten und 33 022 Ereignissen überein.

### Entwicklungsmessung 4AV · 18. Dezember 2026

- **ME-80, ME-81 und ME-83.** Die [Messung zu 4AV](Abnahme-E1/Runde-44/README.md) mit 396 Spielen pro Modus, 500 Stärkespielen und 30 Szenen zu je 100 Versuchen ergibt 65 erfüllte, drei verfehlte und fünf offene Kriterien. Keine Abweichung zwischen Voll- und Schnelllauf. Die 51 Attribute und neun Anweisungen bestehen. Pressingpaare, Taktiksuche und persönliche Sichtung sind in dieser Zwischenmessung offen.
- **ME-07.** Bei 21,88 % Standardtoren und fünf Mannschaftssaisons über der Mustergrenze liegt keine Freigabe vor. Die auffälligste Wiederholung sind zwei gleichartige Strafstosstore unter neun Treffern. Die 396 festgelegten Partien bleiben eine Entwicklungsmessung. Als Nächstes folgen die Abwehrkontakte in 4AW und der Lauf mit 10 032 Partien je Modus.

### Korrektur 4AW · Abpraller und Kopfball im Rücken · 18. Dezember 2026

- **ME-25, ME-30, ME-31 und ME-52.** Nach einer verpassten Annahme kann ein langsamer Ball bereits vor dem letzten Schritt zur Linie am Körper abprallen. Die Kollisionsprüfung folgt den tatsächlichen Teilstrecken des Balls, auch vor einem Aufsprung. Ohne Kontakt bleiben Geschwindigkeit, Effet und Schwerkraft des Schritts erhalten. Eine Direktklärung setzt das Ballalter auf null. Die frühere Flugstrecke kann danach keinen zweiten Kontakt auslösen. Zwei gespiegelte Fälle scheiterten bei der ersten Fassung und bestehen mit dieser Sicherung.
- **ME-10, ME-11 und ME-25.** Ein hoher geklärter Ball im Rücken erlaubt ohne neue Beobachtung keinen gezielten Kopfball. Entscheidend bleibt die Berührung mit dem Körper. Der isolierte Ausschnitt aus 4AU mit Startwert 1160 und Schritt 90 031 führte bei 451 mm Abstand in beiden Richtungen zu einem Abschluss. Nun fliegt der Ball vorbei. Vier getrennte Fälle mit Berührung ergeben einen Abpraller. Die tatsächliche Sichtung der Flugbahn lässt die Kopfballentscheidung weiter zu.
- **ME-25 und ME-33.** Auch eine schnelle Kopfballverlängerung oder eine abgefälschte Klärung zum eigenen Tor kann ein bedrängter oder rückwärts laufender Verteidiger seitlich am Pfosten vorbeiköpfen. Die bisherigen Grenzen für Entfernung und seitlichen Abstand gelten weiterhin. Die Flugrichtung ist massgebend. Erst der tatsächliche Linienübertritt löst eine Ecke aus.
- **Messung.** Auf dem Stand 4AV scheiterten 16 der 32 neuen Prüffälle. 4AW besteht alle 129 gezielten Prüfungen einschliesslich dreier Reihen mit je 30 Szenen sowie insgesamt 2 123 .NET-Tests. 233 Dateien bestehen die statische Unity-Prüfung. Die 2 376 kontrollierten Ecken ergeben 656 angekommene Flanken, 424 Abschlüsse, 403 Kopfballabschlüsse und 63 Tore.
- **QS-02.** Die beiden Ausführungen des Referenzspiels mit Heim 1 und Gast 2, Startwert 42, stimmen in allen 112 720 Schritten und 33 633 Ereignissen überein. Beim Stand von 6:0 entsteht das fünfte Tor durch eine abgelenkte Flanke. Die Startstärken sind 128 und 91. Das Einzelspiel ersetzt keine Liga- oder Sichtprüfung.

### Laborwerkzeug 4AW · 200 persönliche Sichtproben · 18. Dezember 2026

- **ME-80 und ME-82.** Das [Werkzeug zur Sichtprüfung](../tools/MatchReview/README.md) erzeugt eine eigenständige HTML-Datei mit den 200 unverändert ausgelosten Stellen. Der Exporter stellt jede betroffene Partie nach, kontrolliert den gesamten Verlauf und liest die Zustände um den Zielschritt über öffentliche Abfragen. Laufziele, Deckung, Abseitslinien, Ballspur und Nahansicht helfen bei der Prüfung. Erweiterte Entscheidungswerte und Sichtfelder bleiben im Unity-Debugger.
- **Persönliche Entscheidung.** Alle Urteile sind anfangs offen. Ein Zwischenstand lässt sich lokal sichern und für denselben Lauf wieder laden. Der Export der endgültigen Datei verlangt 200 Urteile. Das Labor übernimmt sie nur in eine neue Kopie des passenden Protokolls. Es findet keine automatische Bewertung statt.
- **Technische Prüfung.** An der 4AU-Stichprobe stimmen 157 vollständige Partien und 32 200 Zustände mit 708 400 Spielerpositionen überein. Der Export mit öffentlichen Abfragen erzeugt dieselbe Datei wie die Kontrollmessung. Sechs beschädigte Vorlagen und der Import einer leeren Sichtung werden abgewiesen. Der Chromium-Test unter Linux kontrolliert alle 200 Zielschritte und vier Fenstergrössen ohne externe Anfrage oder JavaScript-Fehler. 15 fehlerhafte Dateien, die letzten beiden Zustände beim Export und die Grenze von vier unplausiblen Szenen wurden ausschliesslich mit synthetischen Daten geprüft. Der Mac- und Safari-Test für 4AW steht aus.

### Auswertung 4AW · 18. Dezember 2026

- **ME-80, ME-81 und ME-83.** [Bericht mit allen Kriterien](Abnahme-E1/Runde-45/README.md) über 10 032 Paarungen der ersten Schweizer Liga und 500 separate Stärkespiele. Keine Abweichung bei Ergebnis oder Verlauf der 10 032 Paare. 30 Szenen zu je 100 Versuchen bestanden. Geprüft wurden 51 Attribute, neun Anweisungen, 100 Pressingpaare und 27 Taktiken zu je 100 Partien. Die höchste Siegquote beträgt 58 %.
- **ME-07.** 69 von 73 Kriterien erfüllt, 3 verfehlt und 1 offen. 33,24 % Auswärtssiege, 23,58 % Standardtore und bis zu 36,36 % für ein Muster. 185 von 912 Mannschaftssaisons verfehlen die Mustergrenze. Das Maximum stammt aus vier Kopfballtoren nach Ecken von Verein 2 in Saison 62. Die vier Tore wurden mit Prüfung der ursprünglichen Verläufe nachgespielt.
- **ME-82 und QS-02.** Die 200 gezogenen Szenen aus 196 Partien stehen im Prüfarchiv bereit. Der Export und der Browserdurchlauf bestätigen die Zuordnung. Alle persönlichen Urteile und der Mac-Test dieses Stands sind offen. Der letzte Mac-Nachweis betrifft 4AU.
- **Nachprüfung.** Bei [214 Treffern nach zentralem Ballgewinn](Abnahme-E1/Runde-45/Mitte.md) in 192 erneut berechneten Partien stimmen die Verlaufsprüfsummen beider Modi. 151 Ballgewinne liegen höchstens 20 m vor der gegnerischen Torlinie. 87 Abschlüsse fallen binnen einer Sekunde ohne eigenen Pass. Die nächste technische Prüfung betrifft den Ballverlust vor der eigenen Abwehr und die sichtbaren Alternativen beim anschliessenden Abschluss.
- **Versuch 4AX.** Der getrennte Zweig `e1/paket-4ax-fluegel` erreicht in 1 056 kontrollierten Freistössen 848 statt 601 eigene Ballkontakte. 2 138 .NET-Tests bestanden. In drei Saisons überschreiten sechs Mannschaftssaisons die Grenze, bei höchstens 25 %. Die Freistossänderung wurde nicht übernommen.

Auszug aus dem .NET-Lauf im entpackten Quellarchiv und dem getrennten Referenzlauf unter Linux.

```text
Test Run Successful.
Total tests: 2123
     Passed: 2123
 Total time: 59.5294 Seconds

Startwert 42 · 112720 Schritte · 33633 identische Ereignisse · 6:0 · Voll- und Schnelllauf
4269335CC2DE836AC933F03088826333FB5484A03F60ED2282F2C97B2F35AA9D
```

### 4AY · Erster Kontakt bei der Abwehr eines Zuspiels · 18. Dezember 2026

- **ME-10 bis ME-12, ME-21, ME-26 und ME-33.** In 192 nachgespielten Partien aus 4AW stimmen die gespeicherten Verläufe für alle 214 untersuchten Treffer. 110 folgen auf einen direkt gewonnenen Zweikampf. 88 Verteidiger verlieren den Ball vor dem frühesten zulässigen zweiten Kontakt. 67 dieser Verluste entstehen im eigenen Strafraum.
- **Korrektur.** Bei einem gegnerischen Zuspiel unter 1,10 m Höhe kann der Feldspieler im eigenen Strafraum mit dem ersten Kontakt zur Seite klären. Er muss die aktuelle Flugbahn und den Gegner in Zweikampfreichweite rechtzeitig gesehen haben. Reaktionszeit und Antizipation begrenzen die Schätzung. Hohe Bälle, Schüsse, Mitspielerzuspiele und Torhüter behalten die bisherige Behandlung. Den Impuls berechnet dieselbe Ballphysik wie bei anderen Klärungen.
- **Nachspiel.** Bei Startwert 984 mit Heim 4 und Gast 12 ab Zielschritt 107859 fängt Spieler 590 in Schritt 107913 den Steilpass ab. In 4AW erfolgte die Balleroberung des Gegners drei Schritte später und in 107955 das Tor. In 4AY klärt Spieler 590 im selben Schritt wie die Annahme. In 107938 erreicht der Ball Mitspieler 593. Das Ergebnis dieser Partie ist kein Zielwert.
- **Technik.** Von 22 neuen Prüfungen scheiterten 16 vor der Änderung. Alle 22 und alle 2 145 .NET-Tests bestehen. Statische Unity-Prüfung mit 233 Dateien ohne Befund. Referenz 42 mit Heim 1 gegen Gast 2 wie in 4AW bei 6:0, 112 720 Schritten und 33 633 Ereignissen. Ausführung im Mac-Editor und persönliche Sichtung offen.

### 4AZ · Position und Anspiel bei Freistössen · 18. Dezember 2026

- **Kontrolle 4AY.** Drei Saisons ab Startwert 42 ergeben je 396 identische Verläufe in beiden Modi, 30 bestandene Szenen und 500 gesonderte Stärkespiele. Gegen den gleichen Ausschnitt von 4AW ändern sich 174 Verläufe. 8 statt 10 der 36 Mannschaftssaisons überschreiten die Mustergrenze. Der höchste Anteil liegt bei 3 von 17 Toren. 62 von 73 Prüfzeilen sind erfüllt, sechs verfehlt und fünf offen.
- **ME-10, ME-12, ME-15, ME-33, ME-50 und ME-52.** Einen indirekten Freistoss im gegnerischen Torraum verlegt der Schiedsrichter auf die parallele Torraumlinie. Gegner laufen vor einem regulären defensiven Freistoss aus dem Strafraum. Beim Aufbau aus dem eigenen Strafraum und bei direkten Freistössen 28 bis 40 m vor der gegnerischen Torlinie bewertet der Schütze beobachtete Anspielstationen, die Abseitslinie und das Risiko im Passweg. Bei der offensiven Variante bietet sich ein Mittelfeldspieler seitlich an.
- **Kontrollversuch mit 4AY und 4AZ.** Bei 192 defensiven Freistössen sinken Gegner im Strafraum bei Abgabe von 192 Fällen auf null und gegnerische Ballgewinne dort binnen zwei Sekunden von 40 auf null. Bei 384 offensiven Freistössen stehen die Empfänger in null statt 112 Fällen im Abseits. 54 statt vier Angriffe führen innerhalb von zehn Sekunden zu einem Schuss, beide Stände erzielen je zwei Tore. Die Wiederholung liefert identische Tabellen. Der Versuch zählt getrennt von der Liga.
- **Technik.** 40 der 48 neuen Tests scheiterten vor der jeweiligen Änderung. 148 gezielte und alle 2 193 .NET-Tests bestanden. 233 Dateien statisch ohne Unity-Befund geprüft. Startwert 42 mit Heim 1 und Gast 2 ergibt 1:1 in 110 760 Schritten mit 32 384 Ereignissen. Mac und Sichtprüfung offen.

### 4BA · Position nach einer Formationsänderung · 18. Dezember 2026

- **Kontrolle 4AZ.** [4AY](Abnahme-E1/Runde-47/README.md) und [4AZ](Abnahme-E1/Runde-48/README.md) vergleichen dieselben drei vollständigen Saisons. In 4AZ bestehen alle 30 Szenenreihen. Alle 396 Spiele sind zwischen den Modi identisch. 64 von 73 Kriterien sind erfüllt. 24,23 % Standardtore, 71,17 % verwandelte Strafstösse und maximal 20 % je Muster liegen ausserhalb der Zielbereiche. Sechs von 36 Mannschaftssaisons überschreiten 15 %.
- **ME-71.** Die Trainer-KI beurteilt einen möglichen Ersatzspieler anhand der Position in der aktuellen Formation. Bei Wechseln nach einer Umstellung konnte die Stammposition des ausgewechselten Spielers bisher auf eine andere Aufgabe verweisen. Fähigkeiten, Kondition, bereits eingesetzte Spieler und Ausschluss des Torhüters gehen unverändert in die Wahl ein.
- **Gegenversuch.** Die ersten zwölf Ligaspiele zeigen in beiden Versionen fünf Wechsel auf Positionen, die von der Stammposition des ausgewechselten Spielers abweichen. Bei vier dieser fünf ist die Aufgabe in 4BA die natürliche Position des Ersatzspielers, zuvor bei keinem. Im fünften Fall steigt die Eignung von «Unfamiliar» auf «Competent». Vier der zwölf Partien ändern ihren Verlauf. Beide Modi stimmen in allen zwölf Spielen je Fassung samt Einzelereignissen überein.
- **Technik.** Alle sechs neuen Prüfungen zeigten vor der Korrektur den Fehler. Danach bestehen 34 gezielte und 2 199 .NET-Tests der vollständigen Suite. Die statische Unity-Prüfung über 233 Dateien bleibt ohne Befund. Der Referenzlauf mit Startwert 42 bleibt bei 1:1 und 32 384 Ereignissen. Mac und Sichtung sind offen.

### 4BB · Direkte Eigentore und Startzustand im Labor · 18. Dezember 2026

- **Kontrolle 4BA.** In den [drei Saisons](Abnahme-E1/Runde-49/README.md) bleiben vier von 36 Mannschaftssaisons über der Mustergrenze. Sechs waren es in 4AZ. Die Höchstquote bleibt bei 20 %. Die beiden weiteren verfehlten Kennzahlen sind Standardtore mit 23,43 % und verwandelte Strafstösse mit 72,64 %.
- **ME-50 und ME-52.** Nach direktem Übertritt ins eigene Tor ohne weitere Berührung gibt es bei den geprüften Spielfortsetzungen eine Ecke für den Gegner. Ein kontrolliertes Eigentor nach einem eigenen Freistoss zählt nicht als gegnerisches Standardtor. Eine Ablenkung ohne Wechsel der Ballkontrolle erhält die Zuordnung zum angreifenden Team. Sieben von 14 neuen Tests scheiterten vor der Korrektur.
- **ME-81.** Das Labor setzt beim Start das Drittel anhand der Ballposition und bei vorgegebener Flugbahn die zuletzt spielende Seite anhand des letzten Kontakts. Sechs von sieben neuen Tests wiesen den Fehler nach. Im isolierten Vergleich auf Basis von 4AY mit Startwert 42 waren vor der Änderung 25 der 30 Startdrittel falsch, danach keines. In 3 380 Schritten mit 936 Ereignissen stimmen sämtliche Verläufe und Szenenergebnisse überein. Der Originalkatalog enthält keinen Gastpass im Flug. Dafür gibt es zwei eigene Gegenproben. Szenenvorgaben und F3 sind unverändert.
- **Technik.** 2 220 .NET-Tests bestanden. Statische Unity-Prüfung mit 233 Dateien ohne Befund. Startwert 42 mit Heim 1 und Gast 2 bleibt bei 1:1 mit 110 760 Schritten und 32 384 Ereignissen. Die Mac-Prüfung und die persönliche Sichtung stehen aus.

### 4BC · Spezialisten für ruhende Bälle · 18. Dezember 2026

- **Kontrolle 4BB.** [Die Laborkorrekturen](Abnahme-E1/Runde-50/README.md) verändern in den ersten 396 Ligaspielen gegenüber 4BA keinen einzigen Verlauf. Alle 30 Szenen mit je 100 Versuchen bestehen. Die vier bereits abgeschlossenen Mannschaftssaisons über 15 % sperren den Stand weiterhin.
- **ME-15, ME-50 und ME-71.** Bei Strafstössen, Eckbällen und direkten Freistössen aus dem bisherigen Schussbereich hat die Fähigkeit für diesen Standard Vorrang vor der Nähe zum Ball. Bei Gleichstand für eine Ecke bleiben die fünf zum Kopfball aufrückenden Spieler nach Möglichkeit im Strafraum. Ansonsten entscheidet bei gleicher Eignung der kürzere Weg. Die Schützen müssen den Ball auf dem Platz erreichen. Ein bereits vorgegebener Schütze bleibt gesetzt.
- **Vorversuch mit 4BA.** In 44 von 48 Eckballsituationen, 16 von 24 direkten Freistössen und sechs von 24 Strafstössen steht ein besserer Spezialist zur Verfügung. Der Versuch umfasst die zwölf Laborvereine mit gespiegelten Ausgangslagen. Alle Alternativen erreichen den Ort innerhalb der bestehenden Vorbereitungszeit. Eine bessere Torquote lässt sich daraus nicht ableiten.
- **Gegenprobe.** Die Messdateien von 4BA und 4BC bestätigen je 96 von 96 erwarteten Ausführungen einschliesslich Schütze, Ankunft und Strafraumbesetzung. 68 Schützen ändern sich, 66 davon haben einen höheren Wert für den Standard. Bei direkten Freistössen entstehen 18 Schüsse und sechs Pässe statt 24 Schüssen.
- **Technik.** Zehn von 14 neuen Tests schlugen vorher fehl. Alle 14 und die vollständige Suite mit 2 234 .NET-Tests bestehen. Statische Unity-Prüfung von 233 Dateien ohne Befund. Startwert 42 mit Heim 1 und Gast 2 ergibt 2:2 in 111 840 Schritten mit 32 703 identischen Ereignissen in beiden Modi. Die Auswertung der Ligamessung folgt im nächsten Abschnitt. Mac und persönliche Sichtprüfung sind offen.

### 4BC · Vollständige Nachmessung und Einzelversuche bis 4BL · 18. Dezember 2026

- **ME-01 bis ME-05, ME-07 und ME-80 bis ME-83.** [Der vollständige Abnahmebericht](Abnahme-E1/Runde-51/README.md) vergleicht die gleichen 10 032 Ligaspiele je Modus mit 4AW. Alle Verläufe stimmen zwischen den Modi überein. 69 von 73 Prüfzeilen erfüllt. Alle 30 Szenen, 51 Attribute, neun Anweisungen und drei Pressingprüfungen bestehen. Das Maximum der 27 Taktiken liegt bei 58 Siegen in 100 Spielen.
- **Gesperrt.** 22,33 % Unentschieden bei geforderten 23–27 % und 34,12 % Auswärtssiege bei geforderten 28–33 %. Die Standardtore erreichen mit 26,10 % den Zielbereich. [143 von 912 Mannschaftssaisons](Abnahme-E1/Runde-51/Kontrolle.md) überschreiten 15 %. Das Maximum von 37,5 % stammt aus sechs von 16 Toren nach Ecken. Alle [sechs Tore](Abnahme-E1/Runde-51/Beispiele.md) sind reproduziert. Bei [vier direkten Strafstosstoren aus elf Treffern](Abnahme-E1/Runde-51/Strafstoesse.md) ist eine Überschreitung bei unveränderten Torzahlen selbst mit drei verschiedenen Fusstechniken unvermeidlich.
- **Getrennte Versuche.** [4BD bis 4BL](Abnahme-E1/Runde-51/Varianten.md) prüfen Flankensicherung, kurze Ecken, Torhüterreaktion und -blick sowie die Blockade kurzer Zuspiele. Nur 4BG bleibt während der ersten Saison innerhalb der Mustergrenze. [Der erweiterte Lauf](Abnahme-E1/Runde-51/Drei-Saisons.md) enthält zwei Überschreitungen. 4BL ergibt bei 132 Partien je Modus 3,652 Tore pro Partie und ein Team über 15 %. Die Referenz 42 mit Heim 1 und Gast 2 endet in 4BL mit 9:0. Keine Variante ist übernommen.
- **Reproduzierbarkeit.** Aus den entpackten Quellarchiven bestehen 2 234 Tests für 4BC und 2 322 für 4BL. Die statische Unity-Prüfung erfasst jeweils 233 Dateien ohne Befund. Der Offline-Player zu 4BC zeigt 200 Ausschnitte mit 32 200 Schritten, geprüft in vier Fenstergrössen. Null persönliche Bewertungen. Die Übersicht der 912 Mannschaftssaisons wurde mit beiden vollständigen Datensätzen bei zwei Fensterbreiten geprüft. Ausgeführt unter Linux. Die Mac-Prüfung auf dem Gerät steht aus.
- **Offen.** Die verbindliche Mustergrenze gilt bereits in Kapitel 11.9. Die gezielte Variation wiederkehrender Angriffe ist in ME-19 der Etappe E2 zugeordnet. Der Prüfplan, alle Schwellenwerte und die Startwerte bleiben unverändert. Kein Beginn von Paket 5.

### 4BM · ME-19 im freien Spiel, bei Ecken und Strafstössen · 18. Dezember 2026

- **Freigabe des Umfangs.** Der Projektinhaber hat die Angriffsvariation aus ME-19 für Paket 4 freigegeben. Spieler merken sich eigene ausgeführte Pässe und Abschlüsse, unabhängig vom Erfolg. Bei vergleichbarer Lage erhalten aktuell sichtbare freie Passwege einen Vorteil. Ein freier Lauf nach länger vorbereitetem Zuspiel kann früher bedient werden. Bei gleichwertiger freier Schussbahn kommt die andere Torecke in Frage. Der Schütze einer Ecke sucht die kurze Ablage, wenn sein vorheriges Ziel zugestellt ist. Geübte Strafstossschützen können bei geradem Anlauf und ausreichendem Abstand zum Pfosten einen Schlenzer ansetzen.
- **Prüfungen.** Sechs von 16 neuen Prüfungen zum freien Spiel, acht von zehn zu Strafstössen und 24 von 34 zu Ecken scheiterten vorab. Zwei weitere Eckballtests prüfen die frische Beobachtung. Nach der Integration bestehen alle 2 296 .NET-Tests. Die statische Unity-Prüfung erfasst 235 Dateien ohne Befund. Die Referenz 42 mit Heim 1 und Gast 2 ergibt 3:1, 111 920 Schritte und 32 337 identische Ereignisse.
- **Erste Saison.** 132 Spiele je Modus mit identischen Verläufen, alle 30 Szenenreihen bestanden. 386 Tore, zwei von zwölf Mannschaften über 15 %. Bei Team 3 sind drei von 19 Treffern direkte Kopfballtore nach Ecken derselben Seite. Team 4 erzielt vier von 25 Toren aus schnellen zentralen Angriffen mit Vollspann. Das Maximum sinkt für diese Saison von 22,22 % bei 4BC auf 16,00 %. Bereits diese Saison schliesst eine Freigabe aus.
- **Wirkung und Grenzen.** Die [zwölf festgelegten Partien](Abnahme-E1/Runde-52/Aktionen.md) enthalten 30 kurze unter 100 Ecken gegenüber null von 81 auf 4BC. Gleiche Passart und Zielzone sinken von 23,00 auf 22,61 %. Die mittlere Zeit bis zum Pass bleibt gerundet bei 1,19 Sekunden. Diese Diagnose misst keine Abnahme. Der Mac-Test und die persönliche Sichtprüfung bleiben offen.

### 4BN · Eckball nach einem Vorstoss und platzierter Schuss nach dem Dribbling · 18. Dezember 2026

- **Ausgangspunkt.** Im zusätzlichen Lauf mit 4BM über 396 Spiele je Modus überschreiten vier der 36 Mannschaftssaisons die Grenze. Das Maximum liegt bei 5 von 27 Toren. Alle vier zentralen Vollspanntore von Team 4 in der ersten Saison und beide Spiele mit den drei gleichartigen Eckballtoren von Team 3 liessen sich mit identischen Prüfsummen nachspielen.
- **Änderung.** Ohne vorherige eigene Flanke kann ein bereits aufgerückter Spieler bei neutraler Passvorgabe kurz anbieten. Der Schütze sucht ihn bei enger Deckung der sichtbaren zentralen Abnehmer und freier Passbahn. Im freien Spiel berücksichtigt der Schütze bei offenem Torwinkel für die Innenseite den kontrollierten Vorwärtslauf der eigenen Vorlage. Den Abstand zur beobachteten Reichweite des Torhüters prüft er einschliesslich Ballradius und Schussungenauigkeit.
- **Tests.** Vorab scheiterten sechs von elf neuen Eckballtests und vier von acht Abschlusstests. Beide Gruppen bestehen mit den Änderungen. Im ersten Kompilierlauf des kombinierten Entwurfs kollidierten zwei lokale Namen. Nach der Korrektur bestehen 2 315 von 2 315 .NET-Tests, die statische Unity-Prüfung meldet bei 235 Dateien keinen Fehler und keine Warnung. Referenz 42 mit Heim 1 und Gast 2 endet 3:1 mit 111 920 Schritten und 32 337 übereinstimmenden Ereignissen.
- **Erste Saison.** 132 Spiele pro Modus mit identischen Verläufen, 356 Tore und 30 bestandene Szenenreihen. Team 2 mit vier Mustern zu je 2 von 13 Toren und Team 5 mit einem Muster zu 4 von 26 liegen bei je 15,38 %. Im [Vergleich der zwölf Partien](Abnahme-E1/Runde-53/Aktionen.md) gibt es 30 kurze von 85 Ecken. Bei der Passart in derselben Zielzone sinkt die Wiederholungsquote gegenüber 4BC von 23,00 auf 22,79 %. Die erste Saison verletzt F3. Vollständige Messung, persönliche Sichtprüfung und Mac-Prüfung stehen zu diesem Zeitpunkt noch aus.

### 4BO · Tatsächliche Richtung des Zuspiels · 18. Dezember 2026

- **Fehler.** Ein entgegenkommender Mitspieler stand beim Blick noch vor dem Ballführenden. Sein vorausberechneter Annahmeort lag bereits hinter ihm. Trotzdem erhielt der Pass einen Vorteil für einen neuen Vorwärtsweg. Die Auswahl prüft jetzt für Fuss- und Laufpass jeweils den eigenen berechneten Zielpunkt mit demselben Mindestvorsprung von 1,8 m wie die Erinnerung an gespielte Bälle.
- **Prüfung.** Vor der Korrektur scheiterten vier der sechs neuen Tests. Danach bestanden alle 22 Prüfungen der Angriffsvariation und 2 321 von 2 321 .NET-Tests. Statische Unity-Prüfung ohne Befund bei 235 Dateien. Die Referenz 42, Heim 1, Gast 2 endet 3:1 nach 111 800 Schritten und 32 227 identischen Ereignissen.
- **Erste Saison.** 132 Spiele je Modus, 350 Tore, alle Verläufe identisch und 30 Szenenreihen bestanden. Zwei Teams über 15 %. Höchster Wert bei Team 3 mit 4 von 19 Toren nach schnellen zentralen Angriffen mit Schlenzer, also 21,05 %. Der Fehler ist behoben. Die Häufung in dieser Saison ist gestiegen. Keine Freigabe, keine persönliche Sichtprüfung, kein Mac-Lauf.

### 4BP · Eigener Rückpass und Blick vor dem Distanzschuss · 18. Dezember 2026

- **Befund.** Die zwölf betroffenen Tore in der ersten Saison von 4BN stammen aus neun Partien. Der Nachlauf stimmt mit beiden Verlaufsprüfsummen überein. Zwei gleich gewertete Abschlüsse von Team 5 in Partie 146 erfolgten nach einem Schulterblick ohne erneute Sicht auf das Tor. In Spiel 69 holte sich der Absender den noch wegrollenden Ball auf 885 mm Distanz zurück.
- **Korrektur.** Bei einem flach wegrollenden Zuspiel braucht der Passgeber wieder einen körpernahen Kontakt oder muss den Ball einholen. Ein eigener Abschluss nach einem Dribbling kann nach dem Schulterblick eine weitere Vorlage bis zum nächsten Entscheid auslösen. Erkennbare Zweikampfgefahr, kurze Distanz und die Dringlichkeit bei spätem Rückstand lassen direkte Schüsse zu. Der Ball bleibt während der Vorlage frei angreifbar.
- **Tests.** Vorab scheiterten vier Rückpassfälle und zwei Prüfungen zum Schulterblick. Danach bestanden alle 23 gezielten und alle 2 344 .NET-Tests. Die separat nachgestellte Situation 69/98889 ergibt mit der isolierten Passkorrektur freien Ballbesitz bei unveränderten Positionen. Die statische Unity-Prüfung erfasst 235 Dateien ohne Befund. Referenzspiel 42 mit Heim 1 und Gast 2 endet 5:0 nach 112 320 Schritten und 32 021 übereinstimmenden Ereignissen.
- **Erste Saison.** 352 Tore in 132 Spielen je Modus, identische Verläufe und alle 30 Szenenreihen im Ziel. Zwei Mannschaften übersteigen 15 %. Team 9 erzielt 3 von 19 Treffern mit demselben Muster und erreicht damit 15,79 %. Damit bleibt ME-07 aktiv. Keine persönliche Sichtprüfung und kein Mac-Test für diesen Stand.

### Vollständige Prüfungen von 4BN und 4BP · 18. Dezember 2026

- **Umfang.** Pro Stand 10 032 Partien je Modus in 76 vollständigen Saisons, unveränderte Eingaben ab Startwert 42 und 500 separate Stärkespiele. Die kurzen Reihen sind darin enthalten. Die Zahlen von 4BM und 4BO werden nicht hinzugerechnet.
- **[4BN](Abnahme-E1/Runde-53/README.md).** 68 von 73 Prüfzeilen erfüllt. 28 667 Tore, 125 von 912 Mannschaftssaisons über 15 %. Der Höchstwert ist 4 von 14. Unentschieden, Auswärtssiege und torlose Spiele verfehlen ebenfalls die Vorgaben. Die persönliche Prüfung ist offen.
- **[4BP](Abnahme-E1/Runde-55/README.md).** 67 von 73 Prüfzeilen erfüllt, fünf verfehlt und eine offen. 28 823 Tore und kein abweichender Verlauf zwischen den Modi. 113 von 912 Mannschaftssaisons über 15 %. Das Maximum sind 6 von 20 Toren, also 30 %. Ausserdem verfehlen 22,61 % Unentschieden, 33,78 % Auswärtssiege, 4,462 Ecken pro Mannschaft und 5,92 % torlose Partien ihre Korridore. In der [Kurzreihe](Abnahme-E1/Runde-55/Drei.md) von 396 Partien je Modus waren es 1 073 Tore und fünf von 36 Mannschaftssaisons über der Grenze.
- **Wirkung.** In den zwölf festgelegten Paarungen pro Stand sinkt die Anzahl der [Selbstannahmen frei wegrollender Bälle ausserhalb des Fussraums](Abnahme-E1/Runde-55/Blick.md) von 227 in 4BO auf null in 4BP. Bei den Distanzschüssen aus eigenem Dribbling sind beide Torecken noch 11 von 82 Mal ausser Sicht, vorher 31 von 70. Die Referenz, 2 344 .NET-Tests und die statische Unity-Prüfung bestehen auch in einer frisch entpackten Kopie.
- **Einzelprüfung.** Bei der Nachprüfung von 4BP musste der Export den Wechsel des Schützen im Torschritt 85244 der Partie 131 berücksichtigen. Die Zuordnung wurde am Wechselereignis verifiziert. Für [zehn direkte Strafstosstore](Abnahme-E1/Runde-55/Strafstoesse.md) wurden beide Verläufe und die physischen Linienübertritte nachgespielt. Team 3 in Saison 27 erzielt 13 Tore, vier davon vom Punkt. Trotz aller drei Fusstechniken muss sich ein Muster bei diesen Torzahlen wiederholen.
- **Offen.** Je Stand 200 ausgewählte Szenen mit je 161 Zuständen und null persönlichen Bewertungen. Die Wiedergabe wurde technisch geprüft. Mac-Editor, EditMode-Tests auf Apple Silicon und persönliche Sichtprüfung fehlen. Die Berechnung der Muster und die Grenzwerte bleiben unverändert. Paket 5 bleibt gesperrt.

### 4BQ · Überzahl, Seitenwechsel und Tempo aus ME-18 · 18. Dezember 2026

- **Umfang und Sicht.** Im Umkreis von 15 m zählen nur frisch beobachtete, nach der geschätzten Abseitslinie anspielbare Feldspieler als Hilfe. Bekannte Gegner bleiben ein Risiko. Eine freie diagonale Anspielstation im Zweigegen-eins gewinnt an Wert. Ein besetzter Flügel kann eine hohe Verlagerung auf die freie Gegenseite auslösen. Die Bewertung berücksichtigt den vorhergesagten Annahmeort.
- **Tempo.** Der Test misst das tatsächliche Passereignis in beiden Richtungen. Der freie Vorwärtspass kam bei Überzahl nach 29 statt 44 Schritten. Beim Querpass in Unterzahl ohne Druck waren es 54 statt 44 Schritte. Bei direktem Druck entfällt die zusätzliche Wartezeit. Eine veraltete Sichtung, erkennbares Abseits und die Anweisung zum Zeitspiel verhindern die Beschleunigung.
- **Tests.** Zuerst scheiterten alle sechs neuen Fälle. Nach zwei Korrekturen am Versuchsaufbau für Sicht und Reaktionszeit und vier zusätzlichen Schutzfällen bestanden 10/10. Die statische Projektprüfung erfasste 237 Dateien ohne Befund. Referenz 42 mit den Teams 1 und 2 ergab bei zwei Durchläufen je Modus 4:0, 111 840 Schritte und 33 366 identische Ereignisse.
- **Messung.** 2354/2354 .NET-Tests bestanden in 50,1949 s. Über die ersten zwölf Ligapartien stieg die Anzahl erfolgreicher Seitenwechsel von 127 auf 385 bei 15 900 bzw. 15 827 Pässen aus dem Spiel. Die Erfolgsquote der hohen Verlagerungen betrug 69,68 % bzw. 69,50 %. Die Abgrenzungen stehen im [Messprotokoll](MESSPROTOKOLL-E1.md).
- **Sperre.** Schon in den ersten 132 Partien je Modus mit 369 Toren und identischen Verläufen liegt Team 10 mit 5 von 33 Toren bei 15,1515 %. Die fünf Abschlüsse aus vier Partien wurden nachgespielt. Das feste Musterkriterium schliesst 4BQ aus. Der Diagnoselauf ersetzt keine Abnahme. Als Nächstes folgen die separat reproduzierten Fehler bei Körperkontakt und Torwartparaden. Paket 5 bleibt gesperrt.

### 4BR · Ballkontakt vor der Parade und an der Linie · 18. Dezember 2026

- **ME-01, ME-30, ME-31, ME-41.** Eine langsame Hereingabe konnte nach verpasster Kontrolle auf 1,27 m bzw. 1,61 m Höhe durch einen Körper gehen. Jetzt gilt auch dort die tatsächliche Berührung. Eine bewusst vorbereitete Brustannahme bleibt möglich. Bei schnellen Bällen werden die Teilstrecken bis zum Boden, zum Rahmen und zu den Handschuhen in ihrer Reihenfolge geprüft.
- **Grenzfälle.** Beim diagonalen Schuss lag der berechnete Torwartkontakt in vier Spiegelungen bei 105 111 mm. Obwohl der Ball mit 658 mm je Schritt zurückflog, folgte eine Ecke. Der Kontakt liegt nun spätestens bei 105 110 mm und innerhalb der tatsächlichen Dauer der jeweiligen Flugstrecke. Die Regeln für Tore und Ecken blieben unverändert.
- **Schusswertung.** Nach einem Streifkontakt prüft das Labor die abgelenkte Flugbahn bei der ersten Torwartberührung. Eine Abwehr eines Balls neben das Tor bleibt im Verlauf sichtbar. Nur ein verhinderter Treffer ist eine Parade. Die Gegentests ohne Eingriff decken Treffer und Eckball ab.
- **Tests.** Zuerst 12 von 17 Kontaktfällen rot, danach 17 grün. Vier weitere rote Fälle bei extrem kurzen Strecken und zwei bei Paraden nach dem Block reproduziert. Nach der Korrektur 25/25 gezielte Tests bestanden. Die beiden Testläufe der Referenzpartie 42 mit den Teams 1 und 2 ergeben weiterhin je Modus 4:0, 111 840 Schritte und 33 366 Ereignisse. Statische Projektprüfung ohne Befund.
- **Messung und Grenze.** 2379/2379 .NET-Tests grün in 40,1138 s. Gegenüber 4BQ änderten sich 27 von 132 Verläufen. Beide Modi ergaben 346 Tore bei identischen Verläufen. Zwei Mannschaften überschritten 15 %, das Maximum hatte Team 10 mit 5 von 30 Toren. Kein Freigabelauf. Als Nächstes die Sicht auf den Verfolger vor dem Abspiel prüfen.

### 4BS · Druck beim Abspiel aus eigener Sicht · 18. Dezember 2026

- **ME-10, ME-11, ME-18.** Der Ballführer konnte das Abspiel wegen eines ungesehenen Gegners im Rücken beschleunigen und beim frontalen Pressing den Moment der grössten Annäherung übersehen. Die Vorbereitung verwendet die sichtbare Nähe oder höchstens 14 Schritte alte Beobachtungen. Die Vorausschau auf den defensiven Pass sucht den kürzesten Abstand im Zeitfenster. Die körperliche Ausführung bleibt dem tatsächlichen Gegnerdruck und der Geräuschkulisse ausgesetzt.
- **Fehlversuche.** Auf neutralem Platz waren zuerst 6/8 Fälle rot. Der erste Entwurf übersah einen sichtbaren Gegner vor einem verzögerten Pass, der zweite verwarf die Erinnerung an einen Gegner am Sichtfeldrand zu früh. In Partie 53 unterschied sich bereits das Abspiel bei Schritt 69. Die Versuche mit 2385/2387 bzw. 2386/2387 Tests wurden verworfen. Die bisherigen Szenentests blieben unverändert. Die neue Randprobe setzt bei beiden Spielern die Übersicht auf 10, weil die Beobachtung den Sichtwinkel aus diesem Attribut berechnet.
- **Ergebnis.** Alle 30 gezielten Fälle und alle 2389 .NET-Tests bestanden in der korrigierten Version. Gesamttest in 43,2306 s. 237 Dateien ohne statischen Befund. Zweimal je Modus Referenz 42 mit Team 1 und 2, 2:1 bei 111 360 Schritten und 33 592 identischen Ereignissen. In 132 Partien pro Modus dieselben Verläufe und je 350 Tore. Team 5 überschreitet mit 4 von 24 Treffern die Mustergrenze. Der gesamte Lauf über 76 Saisons dient der Messung des Umfangs und der übrigen Kriterien. ME-07 bleibt gesperrt.

### Gesamtmessung 4BS · 18. Dezember 2026

- **[4BS im Labor](Abnahme-E1/Runde-58/README.md).** Code `3f289b2`, 69/73 Prüfzeilen erfüllt, drei verfehlt, eine offen. Je Modus 10 032 Ligaspiele mit 26 522 Toren und identischen Verläufen. 30/30 Szenen, 51/51 Attributreihen und 9/9 Anweisungen bestanden. Die höchste Siegquote unter 27 Taktiken beträgt genau 60 %. Alle 2389 Tests bestanden auch im entpackten Archiv.
- **Offen.** 10,848 Schüsse und 4,383 Ecken je Team. Das häufigste Muster erreicht 5 von 15 Toren bei Team 3 in Saison 48. 127 von 912 Mannschaftssaisons liegen über 15 %. Die 200 Ausschnitte sind ohne Abweichung rekonstruiert, 0/200 bewertet. Das Ergebnis ist ausschliesslich der Fassung 4BS zugeordnet.

### 4BT · Handbesitz und Höhe des ersten Abprallers · 18. Dezember 2026

- **Reproduktion in 4BS.** Team 5 eroberte den Ball vor allen vier gleich klassifizierten Treffern im gegnerischen Strafraum. Alle vier vollständigen Wiederholungen bestätigen beide gespeicherten Verläufe. Im Spiel 56 läuft die Spitze nach dem erkennbaren Fang bis auf 600 mm an den Torhüter heran. Auf die Abgabe folgen mehrere schnelle Kontakte. Bei einem der Kontakte zählt die Breite des Oberkörpers bereits bei 448 mm Höhe. Im Spiel 160 verfehlt ein Rückpass unter Druck den vorgesehenen Empfänger. Für diesen Fehlpass ist kein eigener Regelverstoss nachgewiesen.
- **ME-10, ME-16, ME-31, ME-41.** Bei gesehenem Handbesitz kehrt der Gegenspieler in die Deckung zurück. Für Ballführung am Fuss und für unkontrollierte Bälle gilt weiter das normale Pressing. Die Bewegung bleibt träge. Im isolierten Zweiervergleich steigt der kleinste Abstand von 600 auf 2541 mm. Es gibt keine vorgeschriebene Mindestdistanz und keinen neuen Pfiff. Beim Abpraller gilt die erste Stelle, an der sowohl der Abstand als auch die Höhe zur jeweiligen Körperzone passen. Beim nachgestellten Kontakt sind es 490 mm.
- **Messung.** Erst 6/14 neue Tests zum Fang rot, danach 14 grün. Weitere 11/14 Tests zur Höhe zunächst rot. Danach 28/28 gezielte und 2417/2417 .NET-Tests grün, Gesamtzeit 1,3699 Minuten. Statische Prüfung aller 237 Dateien ohne Befund. Die Referenzpartie mit Startwert 42 und den Teams 1 und 2 ergab zweimal je Modus 6:2 bei 113 840 Schritten und 32 493 identischen Ereignissen. In der ersten Ligasaison 331 Tore in beiden Modi. Team 9 übersteigt mit 4 von 25 Treffern die 15-%-Grenze. Der vollständige Vergleich dient der Ursachenprüfung. Keine Freigabe.

### Gesamtmessung 4BT · 18. Dezember 2026

- **[4BT im Labor](Abnahme-E1/Runde-59/README.md).** Code `a218224`. 69/73 Prüfzeilen erfüllt, drei verfehlt und eine offen. In 10 032 Ligaspielen je Modus 26 413 Tore, alle Verläufe identisch. Die 132 Spiele des ersten Laufs mit drei Threads entsprechen den ersten 132 des vollständigen Laufs mit vier Threads. Alle 30 Szenen, die Stärkereihen, 51 Attribute, neun Anweisungen, die Pressingvergleiche und die Taktiksuche bestanden. 2417/2417 Tests auch beim Commit und im entpackten Quellarchiv.
- **Grenzen.** 10,840 Schüsse und 4,397 Ecken je Mannschaft statt mindestens 11 bzw. 4,5. 126 von 912 Mannschaftssaisons überschreiten die zulässigen 15 %. Maximum 5/18 bei Team 4 in Saison 74. Team 2 erzielt in Saison 2 und 28 je [sechs verschiedene Tore](Abnahme-E1/Runde-59/Einzeltore.md). Allein ein Treffer je Kombination zählt dann 16,67 %. Bei den übrigen 124 Fällen treten die [Wiederholungen](Abnahme-E1/Runde-59/Spielgrenzen.md) 91-mal nur zwischen Spielen und 33-mal mindestens einmal innerhalb eines Spiels auf. Alle Fälle bleiben enthalten.
- **Noch ausstehend.** Persönliche Prüfung 0/200. Die 200 Ausschnitte wurden aus 196 Partien ohne Abweichung rekonstruiert. Unity-EditMode und der Vergleich auf dem Mac sind für diese Version offen. Weitere Arbeiten müssen auf dem Platz ansetzen. Die Abnahmegrenzen, der Spielplan und die Startwerte bleiben fest. Kein Beginn von Paket 5.

### 4BU · Linie und Körperstellung · 18. Dezember 2026

- **ME-01, ME-12, ME-21, ME-30.** Bei zeitgleichem Aufsprung gilt ein vollständig übergetretener Ball als draussen. Der Schütze berücksichtigt die Drehung zur Tormitte. Die Bewertung des Abschirmens bleibt unabhängig davon. Die [Nachspiele](Abnahme-E1/Runde-60/README.md) zeigen den fehlenden Treffer auf beiden Seiten und die getrennten Drehkosten.
- **Prüfung.** Der Zwischenstand verfehlte bei 2434/2435 Tests die Distanzschussszene mit Startwert 1042. Nach separaten Gegenproben zum Abschirmen 137/137 gezielte Prüfungen und 2437/2437 Tests insgesamt. Alle 30 Szenen unverändert. Fünf vollständige Nachspiele je Modus stimmen in jedem Ereignis überein. Die Referenzpartie 42 mit Heim 1 und Gast 2 endet 6:2.
- **[Erste zwei Saisons](Abnahme-E1/Runde-60/Liga.md).** 264 Spiele je Modus, je 687 Tore. Die erste Saison blieb mit höchstens 14,29 % unter der Grenze. Die zweite verfehlte sie bei zwei Mannschaften, maximal 5 von 23 Toren nach direkten Freistössen. Keine Freigabe. Nächste Prüfung im Labor ist das Freilaufen im Rückraum bei gedeckter Spitze.

### 4BV · Spielmacher am Strafraumrand · 18. Dezember 2026

- **ME-10, ME-15, ME-19.** Bei sichtbarer Deckung der Spitze kann ein Spielmacher oder Zehner die Anspielstation im freien Rückraum besetzen. [Fünf der ersten 132 Spiele](Abnahme-E1/Runde-61/Laufziele.md) änderten sich, alle zehn Nachspiele sind bestätigt. Die erste Saison hat einen Schuss und sieben Ecken mehr als 4BU.
- **Prüfung.** Anfangs sechs von zwölf Fällen rot. Anschliessend alle zwölf und 2449/2449 Tests bestanden. In [264 Spielen pro Modus](Abnahme-E1/Runde-61/Liga.md) 679 Tore in beiden Reihen ohne Verlaufsunterschied. In Saison 2 erzielt Team 4 vier von 24 Treffern mit demselben Muster. 16,67 % sperren 4BV. Bei der Freistossszene 233 ist die Regel für den Abstand zur Mauer zu prüfen.

### 4BW · Freistossmauer · 18. Dezember 2026

- **ME-50, ME-52.** Die Mannschaften planen den Mindestabstand der Angreifer zur Mauer ein. Unmittelbar vor der Ausführung zählen die tatsächlichen Positionen. Acht von 14 Tests deckten die Lücke auf. Alle 14 und insgesamt 2463/2463 Tests bestanden. Im [Nachspiel mit Startwert 233](Abnahme-E1/Runde-62/README.md) 2,038 m statt 0,707 m Abstand. Das Tor bleibt bestehen.
- **ME-18, ME-19.** Auf den ersten beiden Spieltagen 348 erfolgreiche Seitenwechsel gegenüber 127 in 4BP. In 132 Partien je Modus je 340 Treffer bei identischen Verläufen, 11,2273 Schüsse und 4,4356 Ecken je Team und Spiel. Alle 30 Szenen mit je 100 Versuchen bestanden. [Vier von 26 Toren](Abnahme-E1/Runde-62/Beispiele.md) in drei Spielen ergeben 15,3846 % für Team 9. F3 schliesst den Stand bereits nach der ersten Saison aus. Kein weiterer Gesamtlauf für diese Fassung.
- **Archiv und Sichtung.** Der Stand mit Code-Commit `61eb9fc` bestand alle 2463 Tests im Projekt, beim Commit und im entpackten Projekt. Die Vorschau von 4BW enthält 200 Ausschnitte aus 103 Spielen. Alle 32 200 Zustände und 708 400 Spielerpositionen wurden abgeglichen. Die Vorschau ist keine Abnahmeprüfung.
- **Offen.** Die Messung bleibt bei unabhängigen Partieeingaben. Eine Übernahme früherer Aktionen aus anderen Spieltagen würde das Laborprotokoll erweitern. Keine Änderung an den Grenzen oder am Umfang der Muster. Persönliche Bewertungen, Unity-EditMode und Gerätevergleich für 4BW ausstehend. Kein Beginn von Paket 5.

### 4BX · Erinnerung an das vorige Spiel · 18. Dezember 2026

- **ME-04, ME-19, ME-80 bis ME-83.** Personen- und vereinsgebundene Pass- und Schusserinnerung, verknüpfte Spieltage und geprüfter Aufzeichnungsexport mit Wiedergabe im Editor. Alle 132 isolierten Spiele wie in 4BW. Mit Erinnerung ändern sich 99 der 126 Partien nach dem Auftakt.
- **Abnahme.** [Erste Saison](Abnahme-E1/Runde-63/README.md) mit 346 Toren je Modus. Alle Verläufe identisch zwischen den Modi. Vier Teams über der Grenze, höchster Anteil 5/16. Elf Partien mit den ausgewählten Toren einzeln geprüft. 2480/2480 .NET-Tests und 30/30 Szenenreihen bestanden. 200 unbewertete Sichtproben. Unity-Editor auf dem Mac offen.
- **Nächste Untersuchung.** Der Abwehrspieler berücksichtigt einen anlaufenden sichtbaren Gegner beim Abfangen eines flachen Passes erst bei bestehender Zweikampfreichweite. In vier nachgespielten Fällen von 4BT wäre die Gefahr bereits während der Annahme absehbar.

### 4BY · Ballannahme unter Druck · 18. Dezember 2026

- **ME-10, ME-12, ME-22, ME-26.** Die Abwehr kann innerhalb der ersten 0,2 Sekunden der Annahme einen erkennbaren Zugriff voraussehen. [Spiel 129 aus 4BX](Abnahme-E1/Runde-64/README.md) bei identischen Eingaben in beiden Modi nachgespielt. Die Klärung ins Seitenaus verhindert den direkten Ballverlust und den anschliessenden Treffer.
- **ME-19, ME-80, ME-83.** 2500/2500 Tests und alle Szenenreihen bestanden. In 132 Partien je Modus 350 Tore, 11,2538 Schüsse und 4,2955 Ecken je Mannschaft und Partie. Zwei Mannschaften über der Grenze, Maximum 4/17. Keine Freigabe. Als Nächstes passive Körperkontakte beim Dribbling nach Zweikämpfen prüfen.

### 4BZ · Passive Körperkontakte · 18. Dezember 2026

- **ME-22, ME-24, ME-26, ME-31.** Die [isolierte Situation aus Spiel 45](Abnahme-E1/Runde-65/README.md) liefert für freie und kontrollierte Bälle denselben Kontakt bei 270 mm. Kein zweites Tackling. 2522/2522 Tests und 30/30 Szenenreihen bestanden.
- **ME-19, ME-80, ME-83.** 314 Tore in 132 Partien je Modus. Je Mannschaft und Partie 10,7235 Schüsse und 4,4205 Ecken. Zwei Teams über der Mustergrenze. Vier Kopfballtore nach Ecke bei Team 12 in vier Partien. In 4CA die frühere Anspielstation bei der ersten Ecke prüfen.

### 4CA · Eckballerinnerung · 18. Dezember 2026

- **ME-04, ME-19, ME-50, ME-80 bis ME-83.** Bei der ersten Ecke zählt auch das eigene letzte Flankenziel im vorherigen Spiel. 264 gespeicherte Vereinszustände durch Wiederholung und Vergleich mit der Abgabe geprüft. Kurze erste Ecken ab Spieltag zwei in 115 von 239 Fällen gegenüber 48 von 238 in 4BZ. Die unabhängige Nachzählung hat 13 eigene Python-Tests.
- **Abnahme.** [132 Partien je Modus](Abnahme-E1/Runde-66/README.md), 335 Tore und gleiche Verläufe zwischen beiden Modi. Team 9 mit 4/22 und Team 6 mit 7/40 über der Grenze. 2536/2536 .NET-Tests und 30/30 Szenenreihen bestanden. 200 offene Ausschnitte technisch geprüft. 0 persönliche Bewertungen. Die bisherige vollständige Messung gehört zu 4BT. Der aktuelle Stand bleibt gesperrt.

### 4CB · Zu weite Vorlage und Vergleich der Erinnerung · 18. Dezember 2026

- **Annahme und Wahrnehmung.** Vier von acht neuen Tests zeigen den Fehler in 4CA. In Spiel 47 kann der Verteidiger den Ball jetzt bei Schritt 30780 am Fuss kontrollieren. 265/265 gezielte Tests und 2544/2544 .NET-Tests bestanden. 239 Dateien statisch geprüft. Unity-Editor offen.
- **ME-19, ME-80, ME-83.** [Erste Saison](Abnahme-E1/Runde-67/README.md) mit 365 Toren, drei Mannschaften über 15 %. Höchstwert bei Team 10 mit 6 von 25. 30/30 Szenenreihen bestanden, 200 technisch geprüfte Ausschnitte ohne Wertung. In Partie 117 den Zeitpunkt der Klärung nach der Annahme untersuchen.
- **Getrennte Diagnose.** Im [Paarvergleich](Abnahme-E1/Runde-67/Paarprobe.md) über 396 Spiele pro Reihe und Modus stimmen die ersten sechs Begegnungen jeder Saison überein. In den weiteren 378 Partien ändern sich 352 Verläufe. Sechs von 36 Mannschaftssaisons mit Erinnerung und sieben ohne Erinnerung überschreiten die Grenze. Kein Nachweis für eine systematische Verbesserung.

### 4CC · Klärung nach dem ersten Blick · 18. Dezember 2026

- **ME-10 bis ME-12.** Bei neu sichtbarem Druck im eigenen Strafraum kann ein Feldspieler das Klären ab dem ersten Blick nach der Ballannahme vorbereiten. Fünf frühe Klärungen in zwölf nachgespielten Partien. 14/14 gezielte Tests, 2558/2558 .NET-Tests und statische Prüfung von 239 Dateien bestanden.
- **ME-19, ME-80 bis ME-83.** [Saison 1](Abnahme-E1/Runde-68/README.md) mit 365 Toren und 132 identischen Verläufen in beiden Modi. 30 Szenenreihen bestanden. 11,0758 Schüsse und 4,4167 Ecken je Team. Team 2 über 15 % mit drei von 18 Treffern. 200 technische Ausschnitte ohne persönliche Bewertung. Bei der Ballannahme im eigenen Strafraum den erwarteten Druck auf ein Dribbling prüfen.

### 4CD · Druck während der Ballannahme · 18. Dezember 2026

- **ME-10 bis ME-12, ME-19.** Eigene Ballannahme und sichtbaren Anlauf bis zur nächsten möglichen Berührung einschätzen. In zwölf vollständig wiederholten Ligaspielen ergab die Vorausschau bei 96 von 558 Beobachtungen eine Annäherung. 16/16 gezielte und 2574/2574 gesamte .NET-Tests bestanden. Unity statisch geprüft, Mac-Editor offen.
- **ME-80 bis ME-83.** [Erster Ausschluss](Abnahme-E1/Runde-69/README.md) bei 132 Spielen mit 350 Toren und drei Mannschaften über der Grenze. Alle elf betroffenen Treffer in zehn Spielen nachgestellt. 30 Szenenreihen bestanden. Beim ersten Browsertest blieb die Deckungslinie in einer engen Gruppe unsichtbar. Persönliche Bewertungen 0/200.
- **Zusatzdiagnose.** [396 Spiele je Modus](Abnahme-E1/Runde-69/Verlauf.md), 1045 Tore, keine Abweichung der Voll- und Schnellverläufe. Sechs von 36 Mannschaftssaisons über 15 %, Höchstwert 4/20. 10,7652 Schüsse und 4,3649 Ecken je Team und Spiel. Der Ausschluss bleibt bestehen.

### 4CD · Enge Deckung im Offline-Player · 18. Dezember 2026

- In Spiel 116 bei Schritt 104702 verschwanden alle fünf Deckungslinien hinter den Trikots. Ein isoliertes Testpaar im Abstand von 778 mm zeigte denselben Fehler. Die Anzeige fasst enge Paare jetzt mit einem gemeinsamen Umriss ein. Der Browsertest wählt Szenen anhand ihres Listenindex, damit bei dreistelligen Nummern die sichtbare Nummer und der interne Index nicht verwechselt werden.
- Getestet in Chromium mit vier Fenstergrössen, der Gesamtansicht und zwei Spielerauswahlen. Die Wiedergabe der 200 Zielschritte gelang ohne externe Anfragen und JavaScript-Fehler. 32 200 Zustände und 708 400 Spielerpositionen geprüft. Persönliche Bewertungen bleiben 0/200. Die neue Anzeige ändert keine Messwerte.
- Der Probelauf für die Nachtprüfung bestätigte die Prüfsummen, 51 Attribut- und neun Anweisungsreihen sowie die erwartete Sperre bei unvollständigem Nachweis. Es wurde kein Dienst installiert.

### 4CE · Gemeinsame Einsätze, Doppelpässe und Übergaben · 19. Dezember 2026

[ME-17 und Prüfdaten](Abnahme-E1/Runde-70/README.md) umfassen die Einsatzuhr, Teamwork, Formationspraxis, Laufwege, Rückspiel und Übergabe. 2630/2630 .NET- und 20/20 Python-Tests bestanden. Die 132 unabhängigen Kontrollspiele bleiben unverändert. In der ersten Saison steigen kurze Rückspiele mit mindestens drei Metern Gewinn von 6124 auf 7352. Bei 396 Partien je Modus stimmen alle Verläufe überein. 1107 Tore, 11,1629 Schüsse und 4,4217 Ecken je Team und Partie. Die ersten zwei Saisons halten F3 ein. Saison 3 mit 7/32 und 2/12 schliesst 4CE aus. Alle neun Tore sind nachspielbar. Eigene Wahrnehmung des Zuspiels und Zeit bis zur Rückgabe bleiben offen. 0/200 persönliche Sichturteile.

### 4CF · Wahrnehmung und Zeitpunkt der Rückgabe · 19. Dezember 2026

[4CF](Abnahme-E1/Runde-71/README.md) verlangt einen erkannten Passgeber und prüft vor der frühen Ablage die beobachtete Laufbahn. 2648/2648 Tests bestanden. In 132 Spielen je Modus stimmen alle Verläufe überein. 7633 kurze Rückspiele mit mindestens drei Metern Raumgewinn, zuvor 7352. 367 Tore, F3 mit 3/14 und 2/13 verfehlt. 200 Szenen technisch geprüft, 0 persönliche Urteile. Die [Serienkontrolle](Abnahme-E1/Runde-71/Verlauf.md) ergibt 7/36 Überschreitungen und 1062 Tore in 396 Spielen je Modus. 26 Aufzeichnungen belegen die Überschreitungen. Die seitliche Reichweite der zweiten Hand bei Torwartparaden bleibt zu korrigieren.

### 4CG · Fangen am Rand der Sprungreichweite · 19. Dezember 2026

[4CG](Abnahme-E1/Runde-72/README.md) ermittelt den verfügbaren Platz für die zweite Hand bei derselben Tiefe und Höhe wie beim ersten Kontakt. 2660/2660 .NET-Tests. In 132 Spielen je Modus erreichen 11,5189 Schüsse und 4,5152 Ecken die Zielbereiche. 451 statt 429 Ecken nach Torwartabwehr. 341 Tore und 4/12 Mannschaften über 15 %. Die 13 auffälligen Treffer sind nachspielbar. 0/200 persönliche Urteile. Die Gefahr beim Herausdribbeln vor dem eigenen Tor ist noch offen.

### 4CH · Zweikampfgefahr vor dem eigenen Tor · 19. Dezember 2026

[4CH](Abnahme-E1/Runde-73/README.md) prüft die Gefahr beim Herausdribbeln bis zum nächsten Blick. 2664/2664 .NET-Tests und alle 30 Szenenreihen bestanden. In 132 Spielen je Modus fallen 332 Tore. 4/12 Teams über 15 %, maximal 2/10. 0/200 persönliche Urteile. In Partie 158 verdrängt die neue Bewertung einen ausführbaren Laufpass. Alle sechs veränderten Verläufe sind beim Nachspielen reproduzierbar.

### 4CI · Sofortiges Abspiel und Grenzen der Schusswahl · 19. Dezember 2026

[4CI](Abnahme-E1/Runde-74/README.md) erhält den sofort spielbaren Laufpass von Spieler 541 und korrigiert die Entscheidung aus 4CH. 2666/2666 .NET- und 27/27 Python-Tests bestanden. Die 132 Ligaergebnisse einschliesslich aller Verläufe und Vereinszustände entsprechen wieder 4CG. Vier Teams bleiben über der Grenze, 0/200 persönliche Sichturteile. Im letzten Gesamtlauf hätten bei festem Torverlauf selbst frei wählbare Fussabschlüsse 23 der 126 Überschreitungen nicht auflösen können. Die zwei direkt verwandelten Flanken nach Einwürfen von 4CF sind separat nachzuprüfen.

### 4CJ · Laufziel und Blick bei flachen Hereingaben · 19. Dezember 2026

[4CJ](Abnahme-E1/Runde-75/README.md) prüft die Ankunft am Torwart und verfolgt eine bekannte, aufs Tor laufende Flanke. Die historischen Gegenproben sind getrennt von der Ligamessung dokumentiert. 2684/2684 .NET-Tests, 27/27 Python-Tests, 30/30 Szenenreihen zu je 100 Versuchen. 396 Verläufe je Modus identisch, 1041 Tore, 11,1465 Schüsse und 4,4937 Ecken je Mannschaft und Spiel. 55/73 Kriterien erfüllt. 6/36 Mannschaftssaisons über 15 %, maximal 5/17. 21 wiederholbare Partien. Tore ohne Schuss nach Einwürfen sinken gegenüber 4CF von 10 auf 4. [Vier Kopfballtore nach Ecken](Abnahme-E1/Runde-75/Ecken.md) bleiben bei festem Verlauf auch durch andere Fussabschlüsse nicht vermeidbar. Neue Standardvarianten nach ME-51 liegen ausserhalb der aktuellen Freigabe. Keine persönliche Bewertung und kein Mac-Test für 4CJ.

## Stand der Arbeitspakete

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | Abgenommen | Keiner |
| 2 Simulationskern | Abgenommen | Keiner |
| 3 Match-Engine und Labor | Prüfkandidat erstellt, Sichtprüfung bestätigt | Freigabe der Engine in Paket 4 |
| 4 Engine-Abnahme | Gesperrt · 4CJ | [4CJ in Saison 1 ausgeschlossen](Abnahme-E1/Runde-75/README.md). 2684/2684 .NET-Tests. Letzter Gesamtlauf [4BT mit 69/73](Abnahme-E1/Runde-59/README.md). 4CJ mit 6 von 36 Mannschaftssaisons über 15 %. 0/200 persönliche Bewertungen. |
| 5 Schnellsimulation | Durch ME-07 gesperrt | Einbindung des geprüften Rechenkerns und laufender statistischer Abgleich |
| 6 Saisonbetrieb | Offen | Liga, Pokal, Kalender und Saisonwechsel |
| 7 Vereinsführung | Offen | Regeltests für alle E1-Vereinsfunktionen |
| 8 Oberfläche | Offen | Karriere, Vereinsführung und Spieltag in 2D und Text |
| 9 Konto und Cloud | Offen | Backend- und Integrationstests, Konflikte, Datenschutz und Offlinebetrieb |
| 10 Mac-Auslieferung | Offen | Installation und Prüfung der unsignierten, versionierten .dmg |
| 11 Etappenfreigabe | Offen | Drei automatische Saisons am Stück, eine volle manuelle Saison, Engine-Abnahme und Gerätebudgets |

## Bekannte Mängel und Hindernisse

Für die weitere Arbeit sind folgende Punkte offen.

- **F8–F11** betreffen Wettbewerbsregeln, Vereinsführung, Oberfläche und Kontodienste. Der [Fragenkatalog](PLAN-E1.md#offene-fragen) nennt die ausstehenden Entscheide.
- **F12** betrifft die Testumgebung. Der aktuelle Arbeitsbereich läuft unter Linux x86_64 und hat keinen direkten Zugriff auf den vorgesehenen Mac. Die Unity-CLI meldet hier keinen installierten Editor. Das Mac-Werkzeug `hdiutil` fehlt. Für QS-05 fehlt weiterhin das Referenzgerät mit 8 GB RAM.

Das .NET SDK 8.0.428, die NuGet-Testabhängigkeiten, ShellCheck und die Unity-CLI 1.3.0 liegen im ignorierten Verzeichnis `.local-tools/` dieses Arbeitsbereichs. In der Linux-Umgebung wurden keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
