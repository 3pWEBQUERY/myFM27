# Football Legacy – Schreibe Fussball Geschichte

Fussball-Manager für macOS. Verbindliche Spezifikation ist [docs/PRD.md](docs/PRD.md). Antworte auf Deutsch in Schweizer Schreibweise mit «ss» und Schweizer Anführungszeichen. Führe die Dokumentation in derselben Sprache.

## Auftrag und Freigaben

- Bearbeite ausschliesslich E1 «Spielbarer Kern» gemäss Kapitel 28 und allen E1-Anteilen in Kapitel 5–27. Bei gemischten Etappen gilt nur der E1-Anteil. Der Projektinhaber hat ME-19 sowie Überzahl, Seitenwechsel und Tempowechsel aus ME-18 der Etappe E2 für die Abnahme in Paket 4 freigegeben. Ab 4BX ist auch eine spielübergreifende taktische Erinnerung für ME-19 freigegeben. Ab 4CE ist ME-17 für die Abstimmung von Laufwegen, Doppelpässen und Übergaben freigegeben. Keine weiteren Funktionen aus E2–E5 vorziehen.
- Lies vor Beginn [Plan](docs/PLAN-E1.md), [Status](docs/STATUS.md) und die zugehörigen PRD-Abschnitte. Der Plan ordnet die Anforderungen den Paketen zu. Der Status dokumentiert den tatsächlich erreichten Stand.
- Schritt 0 umfasst nur Lesen, Planen, Projektregeln, Status und offene Fragen. Danach anhalten und auf das ausdrückliche «OK» warten. Kein Implementierungscode vor diesem OK.
- Bei Widersprüchen und Blockaden anhalten und eine präzise Frage stellen. Keine Annahme als Entscheidung ausgeben, keine Sperre umgehen. Klärungen in Plan und Status nachführen.
- Vor jeder kostenpflichtigen, kontobezogenen oder nicht rückgängig zu machenden Handlung sowie vor Dateiänderungen ausserhalb des Projektordners separat fragen. Das gilt auch für Railway-Ressourcen, Anmeldungen, Signierung, Notarisierung, Veröffentlichungen und Änderungen in macOS-Systemordnern. Eine Paketfreigabe erteilt dafür keine pauschale Erlaubnis.
- Keine Geheimnisse im Repository, in Testausgaben oder in der Dokumentation. Zugangsdaten für Entwicklung, Dienste und Builds ausschliesslich über Umgebungsvariablen beziehen. Die Spielanmeldung gemäss KTO-02 im macOS-Schlüsselbund sichern.

## Reihenfolge und Abnahme

1. **Projektgerüst** mit Unity, Assemblies, Testprojekten, Git und Build-Skript für .app und .dmg.
2. **Simulationskern** mit Zufallsgenerator, Datenmodell, Welt- und Namensgenerator, Ausschlussliste sowie Speichern und Laden.
3. **Match-Engine und Labor** mit allen E1-Regeln aus Kapitel 11, Massensimulation, 30 Szenentests, 2D-Debugger und Build-Vergleich. Den Rechenkern der Schnellsimulation gemäss ME-02 bereits hier entwickeln und testen.
4. **Abnahme der Match-Engine** nach Kapitel 11.9 und 27 über mindestens 10 000 Partien einschliesslich Vergleich von Voll- und Schnellsimulation. ME-07 sperrt den weiteren Ausbau bis zum vollständigen Bestehen.
5. **Schnellsimulation** mit dem abgenommenen Rechenkern für fremde Partien einbinden und laufend statistisch an die Vollsimulation angleichen.
6. **Saisonbetrieb** mit Spielplan, Liga, Pokal, Tabelle, Kalender, Tagesfortschritt, Auf- und Abstieg sowie Saisonwechsel.
7. **Vereinsführung** mit Kader, 16 Rollen, Taktik, Training, Medizin, Transfers, Verträgen, Finanzen, Nachwuchs, Stab, Scouting, Vorstand und Trainerstufe.
8. **Oberfläche in Unity** mit Karrierestart, Trainer-Editor, Vereinsansichten, Spieltag, 2D, Text, Eingriffen sowie Dark und Light Mode.
9. **Konto und Cloud-Spielstand** mit Backend-Tests, Anbindung in Unity und Konflikterkennung.
10. **Mac-Auslieferung** mit Symbol, Menüleiste und interner, unsignierter .dmg gemäss MAC-07 und Kapitel 28. Die automatische lokale App-Signatur durch Unity auf dem Mac des Projektinhabers ist ausdrücklich freigegeben. Developer-ID-Signierung und Notarisierung gehören zu E5.
11. **Etappenfreigabe** mit drei automatischen Saisons am Stück, einer vollen Saison von Hand, Engine-Nachweis und allen E1-Leistungsbudgets auf dem MacBook Air M1 mit 8 GB bei mittlerer Datenbank.

Für Builds und Messungen ist der Mac des Projektinhabers vorgesehen. Gerätekonfiguration prüfen und dokumentieren. Bei abweichender Hardware bleibt der Referenznachweis nach QS-05 offen.

Ein Zeitplan ersetzt keine bestandene Abnahme. Kein automatischer Wechsel zum nächsten Paket oder in eine spätere Etappe.

## Ablauf je Arbeitspaket

1. Beschreibe knapp das Ergebnis und nenne die betroffenen PRD-IDs.
2. Entwickle die Simulation mit Tests. Jede Simulationsregel braucht einen Test. Bei einem Fehler zuerst einen fehlschlagenden Test schreiben, der ihn reproduziert, dann korrigieren. Kompilieren, testen und messen.
3. Baue erst danach die zugehörige Oberfläche auf den geprüften Befehlen und Abfragen. Prüfe auch die Integration.
4. Schliesse jeden Implementierungsschritt mit erfolgreicher Kompilierung, grünen Tests und gemessenem Ergebnis ab. Zeige die echten Ausgaben der Testläufe. Dokumentiere Messbedingungen und Abweichungen. Keine Attrappen, leeren Methoden, Platzhalter für spätere Arbeit oder erfundenen Ergebnisse.
5. Pflege [docs/STATUS.md](docs/STATUS.md) mit Erledigtem, Offenem, bekannten Mängeln und Nachweisen. Halte Unfertiges dort fest. Erstelle pro abgeschlossenem Arbeitsschritt einen lokalen Git-Commit.
6. Berichte in fünf Zeilen. Erste Zeile «Gebaut», zweite «Getestet» mit Zahlen, dritte «Nicht erreicht», vierte «Offene Fragen», fünfte «Nächstes Paket». Innerhalb von Paket 4 sind weitere Versuche bis zur Abnahme freigegeben. Am Paketende anhalten und auf «weiter» warten. Die technischen Abnahmebedingungen bleiben verbindlich.

## Technische Grenzen

- **Unity.** Unity 6.7 (LTS), Universal Render Pipeline, C# und UI Toolkit. Ziel ist Apple Silicon ab macOS 12 Monterey. Pakete nur mit Unity oder der Unity-CLI verwalten. `Packages/manifest.json` niemals von Hand ändern.
- **Trennung.** Eigene Simulations-Assembly mit `noEngineReferences` in der `.asmdef`. Keine Referenz auf UnityEngine oder Backend. Dieselben C#-Quellen müssen mit `dotnet test` ausserhalb von Unity prüfbar sein. Die Oberfläche liest nur über Abfragen und ändert nur über Befehle. Nur die Unity-Schicht kommuniziert mit dem Backend.
- **Darstellung.** Keine Spiellogik in MonoBehaviours. Pro Datei genau ein MonoBehaviour, sofern die Datei ein solches enthält. Datei und Klasse tragen denselben Namen. 2D und Text zeigen dieselbe Partie.
- **Determinismus.** Eigener Zufallsgenerator mit Startwert, feste Rechenschritte, keine Systemzeit, kein `System.Random` in der Simulation. Gleicher Startwert und gleiche Eingaben führen auf jedem Gerät zur exakt gleichen Partie. Matchaufzeichnung über Startwert und Eingaben. Keine Ergebnisvorgaben oder verdeckten KI-Vorteile.
- **Daten und Leistung.** Kompakte Daten und stabile Kennnummern. Weltgenerierung, Tagesfortschritt und Schnellsimulation laufen auf Hintergrund-Threads. Der Hauptthread dient der Darstellung. Generierungsparameter, Wettbewerbsformate, Regeln, Rollen, Trainingseinheiten und Texte liegen als Daten vor.
- **Spielstand.** Binär, versioniert, komprimiert, mit Prüfsumme und Migration beim Laden. In eine temporäre Datei schreiben und erst anschliessend austauschen. Lokal vollständig ohne Konto spielbar.
- **Backend.** TypeScript-API auf Railway, Postgres für Konten und Metadaten, Objektablage für Spielstände, Transaktions-E-Mails. Anmeldung per E-Mail und Passwort. Passwörter mit Argon2id hashen. Kurzlebige Zugriffstoken und Erneuerungstoken, TLS, Anfrage- und Grössenbegrenzung verwenden. Schweizer DSG und DSGVO beachten, EU-Server vorsehen.
- **Git.** Vom ersten Schritt an verwenden. Nur zugehörige Änderungen aufnehmen. `Library/`, `Temp/` und `Build/` nie einchecken. Die Git-Ausschlüsse gehören zum Projektgerüst in Paket 1.

## Welt und Sprache

- Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich und Niederlande mit je zwei Ligastufen und einem nationalen Pokal.
- Ausschliesslich erfundene Personen, Vereine, Wettbewerbe, Kürzel, Wappen, Trikots, Stadien und Sponsoren. Geografische Länder- und Ortsnamen sind zulässig. Keine echten Gesichter oder Marken nachbilden. Ausschlussliste im Generator und Inhaltsprüfung im Daten-Build einsetzen.
- In E1 kein Bildpaket und kein Audiopaket. Wappen, Trikots und einfache Porträts kommen aus einem 2D-Baukasten. Die Reichweite der Personenporträts ist im Plan als Frage erfasst.
- Alle Oberflächentexte und Nachrichten in Sprachdateien mit übersetzbaren Vorlagen und Platzhaltern. Deutsch zuerst, in E1 ausschliesslich Deutsch. Regionale Zahlen-, Datums- und Währungsformate beachten.

## Ordnerstruktur

Die Struktur enthält bestehende und geplante Ordner. Lege einen Pfad erst im zugehörigen Paket mit echten Inhalten an.

```text
Football-Legacy/
├── CLAUDE.md
├── docs/
│   ├── PRD.md                  Verbindliche Spezifikation
│   ├── NAMEN.md               Herkunft und Prüfung der Sperrliste
│   ├── MESSPROTOKOLL-E1.md   Festgelegte Messverfahren und E1-Auswahl
│   ├── SZENEN-E1.md           30 Prüfungen für ME-81
│   ├── PLAN-E1.md              Pakete, IDs, Abnahme und Fragen
│   └── STATUS.md               Stand und Nachweise
├── Assets/
│   ├── StreamingAssets/FootballLegacy/  Welt, Matchregeln, Szenen und Labortexte
│   └── FootballLegacy/
│       ├── Simulation/         Reines C# mit eigener .asmdef
│       ├── Client/             Unity-Anbindung, Befehle, Abfragen und Cloud
│       ├── UI/                 UI Toolkit und Matchdarstellung
│       ├── Data/               Weitere Regeln, Rollen und Trainingsdaten
│       ├── Localization/       Sprachdateien und Textvorlagen
│       ├── Editor/             Unity-Build und Laborwerkzeuge
│       └── Tests/              Unity-spezifische Prüfungen
├── Packages/                   Durch Unity verwaltet
├── ProjectSettings/            Unity-Projekteinstellungen
├── dotnet/
│   ├── Simulation/             .NET-Projekt für dieselben C#-Quellen
│   └── Simulation.Tests/       Regel-, Determinismus- und Spielstandtests
├── tools/
│   └── MatchLab/               Massensimulation, Szenen und Build-Vergleich
├── backend/                    TypeScript-API, Datenbankmigrationen und Tests
├── scripts/                    Build- und Prüfbefehle
└── Build/                      Lokale .app und .dmg, von Git ausgeschlossen
```
