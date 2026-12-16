# Football Legacy – Status E1 «Spielbarer Kern»

**Schritt 0 ist abgeschlossen. Paket 1 wartet auf das OK.** Keines der elf Arbeitspakete wurde begonnen oder abgenommen. Die E1-Freigabe steht aus.

## Erledigt

- Die hochgeladene Fassung «Football Legacy – PRD Mac (Gesamtumfang).md» vom 15. Dezember 2026 wurde unverändert als [PRD.md](PRD.md) abgelegt. Alle 30 Kapitel einschliesslich Anhang wurden gelesen.
- Der [Plan für E1](PLAN-E1.md) ordnet die Anforderungen elf Paketen zu und nennt die jeweiligen Abnahmekriterien. Die [offenen Fragen](PLAN-E1.md#offene-fragen) sind als F1–F12 erfasst.
- [CLAUDE.md](../CLAUDE.md) enthält die Projektregeln und die geplante Ordnerstruktur. Das lokale Git-Repository liegt in `Football-Legacy/`. Es wurde kein bestehender Projektordner vorgefunden.

## Nachweise aus Schritt 0

| Dokumentprüfung | Ergebnis |
| --- | --- |
| Original und Arbeitskopie | Bytegleich, je 103 620 Bytes |
| E1-IDs aus Kapitel 5–27 | 134 von 134 als Hauptzeile zugeordnet, keine fehlenden, doppelten oder zusätzlichen IDs |
| E1-Zeilen ohne ID | 4 von 4 berücksichtigt, Karriere und Schnellstart in Paket 8, Ligen und nationale Pokale in Paket 6 |
| Vorgaben im Abnahmeplan | 12 Match-Zielkorridore aus Kapitel 27, 15 Kriterien aus Kapitel 11.9, 9 E1-Leistungsbudgets aus Kapitel 24 |

Die Zahlen belegen die Vollständigkeit der Planung. Es gibt noch keine kompilierbare Anwendung, keine ausgeführten Spieltests, keine simulierten Partien, keine Messwerte vom Mac und keine .dmg.

## Offen

| Paket | Stand | Ausstehender Nachweis |
| --- | --- | --- |
| 1 Projektgerüst | Wartet auf OK | Unity- und .NET-Build, Tests und Mac-Build per Einzelbefehl |
| 2 Simulationskern | Offen | Reproduzierbare Welt, Datenprüfung, Speichern und Laden |
| 3 Match-Engine und Labor | Offen | Vollsimulation, 30 Szenentests, 2D-Debugger, Geräte- und Build-Vergleich |
| 4 Engine-Abnahme | Offen | Mindestens 10 000 Partien, alle Grenzwerte und Sichtprüfung von 200 Szenen |
| 5 Schnellsimulation | Durch ME-07 gesperrt | Statistischer Vergleich und Einbindung gemäss Entscheid F1 |
| 6 Saisonbetrieb | Offen | Liga, Pokal, Kalender und Saisonwechsel |
| 7 Vereinsführung | Offen | Regeltests für alle E1-Vereinsfunktionen |
| 8 Oberfläche | Offen | Karriere, Vereinsführung und Spieltag in 2D und Text |
| 9 Konto und Cloud | Offen | Backend- und Integrationstests, Konflikte, Datenschutz und Offlinebetrieb |
| 10 Mac-Auslieferung | Offen | Installation und Prüfung der versionierten .dmg |
| 11 Etappenfreigabe | Offen | Drei automatische Saisons am Stück, eine volle manuelle Saison, Engine-Abnahme und Gerätebudgets |

## Bekannte Mängel und Hindernisse

Es gibt noch keine Implementierung, an der sich Spielfehler beurteilen liessen. Für die weitere Arbeit sind folgende Punkte offen.

- **F1 und F3** betreffen die Abnahme vor Verfügbarkeit der Schnellsimulation und des Saisonbetriebs. Es gibt keine Freigabe für eine verkürzte Prüfung.
- **F2** betrifft die Abweichung zwischen Signierung im Auftrag und der unsignierten internen E1-.dmg nach MAC-07 und Kapitel 28.
- **F4–F11** betreffen Datenbasis, Grenzen der E1-Funktionen, Messverfahren, Wettbewerbsregeln, Vereinsführung und Kontodienste. Der [Fragenkatalog](PLAN-E1.md#offene-fragen) nennt die ausstehenden Entscheide.
- **F12** betrifft die Testumgebung. Der aktuelle Arbeitsbereich läuft unter Linux x86_64. Unity, Unity Hub, `dotnet` und `hdiutil` waren bei der Prüfung nicht im Suchpfad. Ein Mac für den Build und das Referenzgerät für QS-05 sind hier bisher nicht verfügbar.

Es wurden keine Pakete installiert, keine Konten verwendet, keine kostenpflichtigen Ressourcen angelegt und keine Builds signiert oder veröffentlicht.
