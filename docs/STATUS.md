# Football Legacy – Status E1 «Spielbarer Kern»

**Paket 1 ist freigegeben und in Arbeit.** Die Abnahme steht aus. Paket 2 hat nicht begonnen.

## Erledigt

- Die hochgeladene Fassung «Football Legacy – PRD Mac (Gesamtumfang).md» vom 15. Dezember 2026 wurde unverändert als [PRD.md](PRD.md) abgelegt. Alle 30 Kapitel einschliesslich Anhang wurden gelesen.
- Der [Plan für E1](PLAN-E1.md) ordnet die Anforderungen elf Paketen zu und nennt die jeweiligen Abnahmekriterien.
- [CLAUDE.md](../CLAUDE.md) enthält die Projektregeln und die geplante Ordnerstruktur. Das lokale Git-Repository liegt in `Football-Legacy/`. Es wurde kein bestehender Projektordner vorgefunden.

## Bestätigte Entscheide

- **F1** ist geklärt. Der Rechenkern der Schnellsimulation entsteht in Paket 3 für den vollständigen Vergleich in Paket 4. Paket 5 integriert ihn für fremde Partien. ME-07 gilt weiterhin.
- **F2** ist geklärt. E1 liefert eine interne, unsignierte .dmg ohne Notarisierung.
- **F12** ist teilweise geklärt. Der Mac des Projektinhabers ist für Builds und Messungen vorgesehen. Zugriff und Geräteprüfung stehen aus.

## Nachweise aus Schritt 0

| Dokumentprüfung | Ergebnis |
| --- | --- |
| Original und Arbeitskopie | Bytegleich, je 103 620 Bytes |
| E1-IDs aus Kapitel 5–27 | 134 von 134 als Hauptzeile zugeordnet, keine fehlenden, doppelten oder zusätzlichen IDs |
| E1-Zeilen ohne ID | 4 von 4 berücksichtigt, Karriere und Schnellstart in Paket 8, Ligen und nationale Pokale in Paket 6 |
| Vorgaben im Abnahmeplan | 12 Match-Zielkorridore aus Kapitel 27, 15 Kriterien aus Kapitel 11.9, 9 E1-Leistungsbudgets aus Kapitel 24 |

Die Zahlen belegen die Vollständigkeit der Planung. Die technischen Nachweise folgen je Paket.

## Paket 1 · Projektgerüst

**QS-01 · .NET unter Linux x86_64.** Die Simulation kompiliert aus denselben C#-Quellen für .NET Standard 2.1 und die Unity-Assembly mit `noEngineReferences`. Die .NET-Tests laufen ausserhalb von Unity. Der lokale Git-Hook führt sie bei Änderungen an Simulation und Testprojekten vor dem Commit aus. Der Unity-Import ist noch ausstehend.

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

Geprüft wurden die Assembly-Grenze, ausgewählte verbotene Quellen für Zufall und Zeit sowie die Trennung von Befehlen und Abfragen. Es gibt noch keine Spielregeln, simulierten Partien oder Leistungsmessungen auf dem Mac.

## Offen

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | In Arbeit | Unity-Projekt, Unity-Prüfungen und Mac-Build per Einzelbefehl |
| 2 Simulationskern | Offen | Reproduzierbare Welt, Datenprüfung, Speichern und Laden |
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

Das .NET SDK 8.0.428, die NuGet-Testabhängigkeiten und die Unity-CLI 1.3.0 liegen im ignorierten Verzeichnis `.local-tools/` dieses Arbeitsbereichs. Es wurden keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
