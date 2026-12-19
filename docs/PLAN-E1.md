# Football Legacy – E1 «Spielbarer Kern»

**Arbeitsplan · Pakete 1 und 2 abgenommen.** Grundlage ist die [PRD vom 15. Dezember 2026](PRD.md), insbesondere Kapitel 28 und die E1-Anteile der Kapitel 5–27. Die Paketfolge stammt aus dem Auftrag. Alle Abnahmekriterien sind Sollwerte. Der [Status](STATUS.md) führt die tatsächlich erbrachten Nachweise.

**Ziel** ist eine lokal spielbare Mac-Karriere über drei fehlerfreie Saisons am Stück in acht Nationen mit zwei Ligastufen und je einem Pokal. Konto und Cloud sind optional für den Spieler. Die Freigabe verlangt zusätzlich die abgenommene Match-Engine, die Messungen auf dem Referenzgerät und eine von Hand gespielte Saison.

**Bestätigte Entscheide.** Der Rechenkern der Schnellsimulation entsteht in Paket 3 für die Abnahme in Paket 4. Paket 5 integriert ihn für fremde Partien. E1 liefert eine interne, unsignierte .dmg. Die lokale App-Signatur durch Unity ist erlaubt. [F1 bis F7 und F13](#bestätigte-entscheide) sind geklärt. Umfang und Messverfahren der Engine stehen im [Messprotokoll](VORSCHLAG-ENGINE-E1.md). Der Mac des Projektinhabers hat den Build für Paket 1 und alle 141 Tests für Paket 2 erfolgreich ausgeführt. Für Paket 11 bleibt der Nachweis auf dem Referenzgerät offen (F12).

## Weg durch die elf Arbeitspakete

| Paket | Federführende E1-IDs | Entscheidender Nachweis |
| --- | ---: | --- |
| [1 Projektgerüst](#1-projektgerüst) | 3 | Unity und eigenständige .NET-Tests laufen, der Mac-Build ist automatisiert. |
| [2 Simulationskern](#2-simulationskern) | 15 | Reproduzierbare Welt, geprüfte Daten, sicherer lokaler Spielstand. |
| [3 Match-Engine und Labor](#3-match-engine-und-labor) | 39 | Voll- und Schnellsimulation im Labor, Gerätevergleich, 30 Szenentests und Build-Vergleich. |
| [4 Abnahme der Match-Engine](#4-abnahme-der-match-engine) | 2 | Alle Ziele aus 11.9 und 27 einschliesslich des Vergleichs beider Simulationen sind belegt. |
| [5 Schnellsimulation](#5-schnellsimulation) | 1 | Die Einbindung für fremde Partien hält beide Abweichungsgrenzen ein. |
| [6 Saisonbetrieb](#6-saisonbetrieb) | 4 | Ein vollständiger Saisonwechsel mit Liga und Pokal pro Nation gelingt. |
| [7 Vereinsführung](#7-vereinsführung) | 36 | Entscheidungen wirken über die Saison auf Kader, Verein und Trainer. |
| [8 Oberfläche in Unity](#8-oberfläche-in-unity) | 22 | Eine Karriere lässt sich über die deutsche Oberfläche spielen. |
| [9 Konto und Cloud-Spielstand](#9-konto-und-cloud-spielstand) | 6 | Offlinebetrieb, Kontofunktionen, Versionsabruf und Konfliktwahl funktionieren. |
| [10 Mac-Auslieferung](#10-mac-auslieferung) | 5 | Die unsignierte, versionierte .dmg lässt sich auf Apple Silicon installieren und prüfen. |
| [11 Etappenfreigabe](#11-etappenfreigabe) | 1 | Drei Saisons automatisch, eine volle von Hand, neun Leistungsbudgets. |
| **Total** | **134** | **Je ID eine Hauptzeile. Querverweise zeigen Folgeprüfungen.** |

Vier E1-Zeilen haben keine ID. «Karriere» und «Schnellstart» aus Kapitel 6 gehören zu Paket 8, «Ligen» und «Nationale Pokale» aus Kapitel 17 zu Paket 6. WELT-10 bezeichnet E3 und nennt die acht E1-Nationen als Hinweis. Kapitel 21 und 26 enthalten keine eigenen E1-IDs. Die Architektur aus Kapitel 24 gilt paketübergreifend. Die Ziele Z-03, Z-05 und Z-07 leiten die Prüfung von Inhalten, Leistung und Simulation.

Bei gestaffelten IDs gilt nur der bezeichnete E1-Anteil. Wo «Kern», «Basis» oder «einfach» keine eindeutige Teilmenge vorgibt, benennt der Plan die Funktion und verweist auf die offenen Fragen. Weder spätere Ausbaustufen noch ungeklärte Teilmengen gelten damit als freigegeben.

**Arbeitsweise für jedes Paket** gemäss [Projektregeln](../CLAUDE.md). Vorab Umfang und IDs nennen. Regeln zusammen mit Tests entwickeln, kompilieren, prüfen und messen. Dann die zugehörige Oberfläche auf den getesteten Abfragen und Befehlen aufbauen. Echte Ausgaben und Messbedingungen festhalten, Status aktualisieren und je abgeschlossenem Schritt lokal committen. Nach dem Fünfzeilenbericht auf «weiter» warten. ME-07 bleibt zusätzlich verbindlich.

## 1 Projektgerüst

**Grundlage** sind Kapitel 3, 24, 25 und 27. Das lokale Git-Repository beginnt in Schritt 0. In diesem Paket folgen die Unity-Projektstruktur, Ausschlüsse für generierte Verzeichnisse, Assemblies, Testprojekte und das Build-Skript.

| ID | Ergebnis und Prüfung |
| --- | --- |
| MAC-01 | Unity 6.7 (LTS), URP, C# und UI Toolkit für macOS ab 12 Monterey. Die Architektur des App-Bundles ist Apple Silicon. |
| MAC-07 | Ein Befehl baut auf dem Mac des Projektinhabers die .app und daraus die versionierte, unsignierte .dmg. Nur Unitys automatische lokale Signatur der .app ist freigegeben (F2). Den fertigen Lieferumfang prüft Paket 10. |
| QS-01 | Bei jeder Simulationsänderung läuft `dotnet test` ausserhalb von Unity. Ab dem jeweiligen Paket umfasst die Suite Spielregeln, Spielpläne, Tabellen, Verträge, Transfers sowie Speichern und Laden. |

**Abnahme.** Das Unity-Projekt kompiliert. Dieselbe Simulationsquelle kompiliert und läuft in einem eigenständigen .NET-Testprojekt. Die eigene `.asmdef` setzt `noEngineReferences` und die Simulation hat keinerlei Referenzen auf UnityEngine, UI oder Backend. Der Abhängigkeitstest, die echten Testausgaben sowie der Mac-Build mit nachvollziehbaren Artefakten und Laufzeiten liegen vor. Ein fehlender Mac-Build bleibt offen.

## 2 Simulationskern

**Grundlage** sind Kapitel 3, 5, 7, 22, 24, 27, 28 und 30. Nur die im Auftrag vor der Engine vorgesehenen Grundlagen entstehen hier. Der Spielbetrieb folgt in Paket 6, die Vereinsentscheidungen in Paket 7.

| ID | Ergebnis und Prüfung |
| --- | --- |
| WELT-01 | Derselbe Startwert erzeugt identische Nationen, Ligen, Vereine, Stadien, Spieler, Stabsmitglieder, Berater, Schiedsrichter und Journalisten mit stabilen Kennnummern. Namen, Vereinsidentität, Kader und freie Personen haben nach F13 je einen eigenen Zufallsstrom. |
| WELT-02 | «Standardwelt» liefert allen dieselbe Welt. «Neue Welt» erhält einmalig einen neuen Startwert von aussen. Beide lassen sich mit ihrem gespeicherten Startwert wiederherstellen. |
| WELT-03 | Je Sprachraum entstehen Namen für Personen, Orte, Vereine, Stadien und Wettbewerbe. Jede Kombination durchläuft die Ausschlussliste. Treffer werden verworfen und neu erzeugt. |
| WELT-04 | Jeder Verein hat Gründungsjahr, Farben, Baukastenwappen, Trikotsatz, Spitznamen, Rivalen, Fanbasis und Philosophie. Nach F13 sind Spitznamen und Farbpaare je Nation eindeutig und Vereine am selben Ort Rivalen. |
| WELT-05 | Verteilungen von Spielstärke, Finanzkraft und Infrastruktur sind pro Nation und Ligastufe auswertbar und auf Glaubwürdigkeit zu prüfen. Siehe F4. Nach F13 folgt die Stärke der bestätigten Alterskurve, das Mittel jedes Kaders bleibt auf dem Wert des Vereins. |
| WELT-13 | Formen, Muster und Farbregeln erzeugen Wappen und Trikots in 2D. Ihre Zuordnung zum Verein bleibt nach dem Laden erhalten. |
| WELT-15 | Der Daten-Build weist reale Namen, doppelte Vereinsnamen innerhalb einer Nation und unvollständige Kader zurück. |
| SPI-01 | 38 sichtbare Feldattribute auf der Skala 1–20 gemäss Anhang, aufgeteilt in 14 technische, 14 mentale und 10 körperliche. Torhüter haben 13 eigene sowie die mentalen und körperlichen Feldattribute. |
| SPI-02 | Verborgen bleiben Konstanz, wichtige Spiele, Verletzungsanfälligkeit, Vielseitigkeit, Anpassungsfähigkeit, Ehrgeiz, Loyalität, Professionalität, Druckresistenz, Sportlichkeit, Temperament und Streitlust. |
| SPI-03 | Aktuelle Stärke und Potenzial liegen intern bei 1–200. Abfragen für Spieler zeigen ausschliesslich die Schätzung des Stabs mit Unsicherheitsbereich. |
| SPI-04 | Je vier Eignungsstufen für die 14 Feldpositionen gemäss Anhang, dazu die Torhüterposition. Paket 7 prüft Umschulung durch Training und Einsätze. |
| SPI-06 | Starker Fuss, Fähigkeit mit dem schwachen Fuss, Körpergrösse, Gewicht und Sprungreichweite bleiben personenbezogen erhalten. |
| SPI-09 | Kondition, Spielpraxis, mehrwöchige Müdigkeit, Verletzungsrisiko, Moral und Form der letzten zehn Spiele werden geführt und in Paketen 3, 6 und 7 fortgeschrieben. |
| KTO-06 | Lokal stehen tägliche, wöchentliche und monatliche Autosaves nach Spielzeit mit rollierenden Sicherungen zur Verfügung. Kalenderanbindung in Paket 6, Auswahl in Paket 8 und Cloud-Anbindung in Paket 9. |
| QS-06 | Der Inhaltscheck prüft die Ausschlussliste, vollständige Kader und gültige Wettbewerbsformate. Negativtests belegen, dass er jede dieser Fehlerklassen erkennt und die Daten zurückweist. |

**Weltumfang.** Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich und Niederlande ergeben 16 Ligastufen und acht nationale Pokale. Die mittlere Datenbank umfasst nach Kapitel 5 ungefähr 80 000 Personen. Gemäss F4 haben die Vereine je 25 Profis und 20 Reservespieler. Die [Weltdaten](../Assets/StreamingAssets/FootballLegacy/World.txt) verteilen 288 Vereine auf 16 Ligen mit je 12–24 Teilnehmern.

**Technik ohne eigene ID.** Eigener Zufallsgenerator mit Startwert und speicherbarem Zustand, feste Rechenschritte, keine Systemzeit und kein `System.Random`. Kompakte Daten im Speicher, Zugriff über Kennnummern. Das E1-Modell umfasst Nation, Wettbewerb, Saison, Verein, Mannschaft, Person, Vertrag, Transfer, Partie, Spielereignis, Nachricht, Trainerprofil und die für E1 erforderlichen historischen Daten. Personen- und Vereinskennnummern bleiben dauerhaft stabil. Der Weltgenerator läuft auf Hintergrund-Threads. Generierungsregeln und Inhalte liegen als Daten vor.

**Abnahme.** Identische Startwerte liefern identische Weltzustände. Der Inhaltsbericht weist acht Nationen, vollständige Kader, gültige Formate und null beanstandete Namen aus. Der binäre, versionierte, komprimierte Spielstand enthält eine Prüfsumme. Schreiben erfolgt in eine temporäre Datei mit anschliessendem Austausch. Prüfen, dass Laden und Weiterspielen denselben Verlauf ergeben, beschädigte Stände erkannt werden und ein Schreibabbruch den letzten gültigen Stand erhält. Migration älterer Formate beim Laden vorsehen und bei Formatwechsel prüfen. Die releaseübergreifende Garantie beginnt laut QS-04 erst ab E2. Erzeugungszeit, Ladezeit und Dateigrösse messen.

## 3 Match-Engine und Labor

**Grundlage** sind Kapitel 7, 9, 11, 19, 24, 27 und 30. Die Vollsimulation berechnet 22 eigenständig wahrnehmende Spieler und den Ball. Die Engine benötigt vor Paket 7 definierte Rollen, Regeln und Anweisungen als Testeingaben. Sie sind mit V1 bis V11 im [Messprotokoll](VORSCHLAG-ENGINE-E1.md) festgelegt. Der 2D-Debugger dient dem Labor. Die Matchansicht für Spieler folgt in Paket 8.

### Spielablauf und Entscheidungen

| ID | Ergebnis und Prüfung |
| --- | --- |
| ME-01 | Ein Tor setzt einen simulierten Übertritt des Balls über die Torlinie voraus. Kein vorab gewürfeltes Resultat, Drehbuch oder versteckter Ausgleich. Das gilt nach V12 für die Vollsimulation. Auch die Schnellsimulation zieht nach V13 keinen Endstand. |
| ME-03 | 105 × 68 m Spielfeld, Bewegung und Ball mit 20 Schritten je Spielsekunde. Spieler entscheiden individuell nach Ablauf ihrer Reaktionszeit. |
| ME-04 | Startwert und identische Eingaben reproduzieren jede Szene geräteübergreifend exakt. Die Matchaufzeichnung speichert Startwert und Eingaben statt Positions- oder Videodaten, Zielgrösse wenige Kilobyte je Partie. |
| ME-05 | Jede Attributwirkung des E1-Kerns aus den 38 Feld- und 13 Torhüterattributen ist dokumentiert, einer Kennzahl zugeordnet und getestet. Nach V11 wirken in E1 47 der 51 Attribute in der Partie. Die vier übrigen weist der Bericht als wirkungslos aus. |
| ME-10 | Einfaches Sichtfeld mit Umblicken. Spieler kennen nur Gesehenes. Übersicht und Antizipation beeinflussen Häufigkeit und Einschätzung von Spielern im Rücken. |
| ME-11 | Konzentration, Antizipation, Müdigkeit und Überraschung bestimmen die Reaktionszeit. |
| ME-12 | Pass in den Fuss, Pass in den Lauf, Steilpass, Verlagerung, Flanke, Dribbling, Abschluss, Halten und Klären werden nach Torgefahr und Ballverlustrisiko bewertet. |
| ME-13 | Bewertung im Kern abhängig von Rolle, Anweisungen, Mentalität, Spielstand, Minute und Persönlichkeit mit Flair, Mut, Entschlossenheit und Teamwork. Nach V6 wirken die zwölf verborgenen Eigenschaften in E1 noch nicht in der Partie. |
| ME-14 | Richtung und Schärfe streuen abhängig von Attribut, Druck, Körperstellung, Lauftempo, schwachem Fuss, Platz, Wetter und Müdigkeit. Die E1-Ballphysik schliesst Wind aus. |
| ME-15 | Angriff ohne Ball im E1-Kern. Nach V5 sind es Tiefenlauf, Entgegenkommen, Freilaufen, Hinterlaufen, Einrücken und das Besetzen der Strafraumzonen. Der Lauf des dritten Mannes folgt in E2. |
| ME-16 | Verteidigung ohne Ball im E1-Kern. Nach V5 sind es Verschieben, Herausrücken, Absichern, Laufverfolgung, Halten der Abseitslinie und ein einfacher Deckungsschatten. Übergeben und Übernehmen folgen in E2. |

### Bewegung, Ball und Torhüter

| ID | Ergebnis und Prüfung |
| --- | --- |
| ME-20 | Masse, Beschleunigung, Höchsttempo, Abbremsen und tempoabhängiger Wendekreis begrenzen Bewegungen. Kein Gleiten oder Springen zwischen Positionen. |
| ME-21 | Mit dem Rücken zum Tor ist Aufdrehen nötig. Annahme in offener Stellung hängt vom Können ab. |
| ME-22 | Der Ball löst sich mit jeder Berührung vom Fuss. Tempo, Dribbling und Ballannahme beeinflussen Abstand und Kontrolle. |
| ME-24 | Einfache Körperkontakte bei Schulterduell, Abschirmen, Rempeln und Halten hängen von Kraft, Balance, Timing und Stellung ab. |
| ME-25 | Sprungreichweite, Absprungzeitpunkt, Stellung und Mut bestimmen Luftduelle. |
| ME-26 | Zeitpunkt und Winkel im Zweikampf erlauben sauberen Ballgewinn, Ablenkung, Foul, taktisches Foul und riskante Grätsche. |
| ME-27 | Sprintreserve mit individueller Sprint-Erholung und Ausdauer über 90 Minuten sind getrennt. Müdigkeit senkt Tempo, Technik und Entscheidungsqualität. |
| ME-29 | Laufstrecken pro Mannschaft sind erfasst. Die Abnahme prüft 105–116 km. |
| ME-30 | Dreidimensionale Ballphysik mit Schwerkraft, Luftwiderstand, Effet, Aufsprung und Rollreibung auf nassem, trockenem und schlechtem Rasen. Kein Wind in E1. |
| ME-31 | Abpraller an Pfosten, Latte, Körperteilen und Torhütern werden physikalisch berechnet. Ablenkungen und Eigentore ergeben sich aus dem Ballverlauf. |
| ME-32 | Vier Schussarten nach Lage und Können aus Vollspann, Innenseite, Schlenzer, Volley, Dropkick, Heber, Kopfball und Direktabnahme. Nach V2 sind es Vollspann, Innenseite, Kopfball und Volley. Kopfballziel in Paket 4. |
| ME-33 | Passarten im Kern aus flachem, halbhohem und hohem Pass, Chip, Steil- und Diagonalball, scharfer oder weicher Flanke, Rück- und Direktpass. Nach V3 sind es flach, hoch, Steilpass, weiche Flanke, Rückpass und Direktpass. |
| ME-40 | Winkel und Abstand zum Ball steuern das Stellungsspiel des Torhüters. Fehlstellungen sind möglich und sichtbar. |
| ME-41 | Reaktionszeit, Sprungreichweite und Grösse prägen die Parade. Der Torhüter fängt, faustet oder wehrt zur Seite ab. Abpraller bleiben spielbar. |
| ME-42 | Einfache Strafraumbeherrschung bei Flanken und Ecken, Herauslaufen und Eins-gegen-eins. |

### Regeln, Gegner und Daten

| ID | Ergebnis und Prüfung |
| --- | --- |
| ME-50 | Anstoss, Abstoss, Einwurf, Ecke, direkter und indirekter Freistoss, Strafstoss und Schiedsrichterball werden physikalisch ausgespielt. |
| ME-52 | Regelkern aus aktivem und passivem Abseits, Vorteil, Notbremse, Handspiel, Rückpass, Zeitspiel, Karten und Sperren, Wechselfenstern, tatsächlichen Unterbrechungen für Nachspielzeit, Verlängerung und Elfmeterschiessen. Die E1-Auswahl steht in V7. Handspiel, Karten wegen Zeitspiels und Abseits ohne Ballberührung folgen in E2. Sperren sowie die endgültigen Wechsel- und Bankregeln hängen an F8. |
| ME-63 | Einfacher Heimvorteil entsteht aus Publikum, Reise, Platzgewöhnung und Einfluss auf den Schiedsrichter. Ein fixer Bonus ist ausgeschlossen. |
| ME-71 | Einfache Reaktionen der KI-Trainer nach eigener Handschrift bei Wechseln, Umstellung, Mentalität, Zeitspiel und Schlussoffensive. Formationen und Regeln nach V9 und V10. |
| ME-73 | Für menschlich und automatisch geführte Mannschaften gelten dieselben Regeln, Attribute und Informationen. |
| DAT-01 | Für jeden Pass, Schuss, Zweikampf, Ballgewinn und Lauf sind Ort, Zeit, Spieler und Ergebnis bis zur Szene nachvollziehbar. Das gilt nach V12 für voll simulierte Partien. Die Daten schneller Partien nennt V14. |
| DAT-02 | Kennzahlen aus Ereignissen ableiten. Nach V8 liefert E1 erwartete Tore, Schussqualität, Pässe nach Länge, Ballgewinne nach Spielfelddrittel und Pressingintensität. Erwartete Vorlagen, progressive Pässe und Läufe, Feldvorteil und Torhüterleistung über Erwartung folgen in E2. |
| QS-02 | Auf verschiedenen Geräten dieselbe Partie mit gleichen Startwerten und Eingaben ausführen und den vollständigen Verlauf auf Gleichheit prüfen. |
| QS-09 | Vergleich unter gleichen Bedingungen schliesst verdeckte KI-Vorteile aus, auch in Paket 7. Die PRD erwähnt offene Schwierigkeitsregler, START-09 weist sie E2 zu (F9). |

### Labor

**Rechenkern der Schnellsimulation (ME-02, F1).** Bereits in Paket 3 den deterministischen Rechenkern mit Tests entwickeln und im Labor zusammen mit der Vollsimulation ausführen. Für vergleichbare Eingaben Tore je Spiel und Siegquote beider Verfahren sowie ihre absoluten Abweichungen ausweisen. Die Hauptzeile für ME-02 steht bei der Einbindung in [Paket 5](#5-schnellsimulation).

| ID | Ergebnis und Prüfung |
| --- | --- |
| ME-80 | Massensimulation ohne Darstellung mit automatischem Bericht über Soll, Ist und Abweichung für alle Zielwerte. Sichtprüfung gesondert nachweisen. |
| ME-81 | 30 festgelegte Szenen mit erwarteten Ergebnisverteilungen, darunter Konter zwei gegen eins, Ecke, Pressingfalle und Eins-gegen-eins vor dem Tor. Katalog und Zielkorridore stehen in V25. |
| ME-82 | Der 2D-Debugger zeigt Sichtfelder, bewertete Optionen, Laufziele, Deckungszuordnungen und Abseitslinie. Nach V24 entsteht er als eigenständige HTML-Datei aus den Simulationsdaten und nicht als Werkzeug im Unity-Editor. |
| ME-83 | Zwei Builds mit denselben Startwerten vergleichen. Änderungen an der Engine erst übernehmen, wenn alle Szenentests und Zielwerte bestehen. |

**Abnahme.** Engine und Labor kompilieren. Jede Regel besitzt einen aussagekräftigen Test. Für den Kandidaten liegen tatsächliche Szenenverteilungen, Wiederholungs- und Gerätevergleich, Sichtprüfung des Debuggers, Massensimulationsbericht und Build-Vergleich vor. Paket 4 entscheidet über die Freigabe dieses Builds. Ein funktionierendes Labor allein hebt die Sperre nicht auf.

## 4 Abnahme der Match-Engine

| ID | Ergebnis und Prüfung |
| --- | --- |
| ME-07 | Erst nach dokumentiertem Bestehen der kompletten E1-Abnahme darf der weitere Ausbau beginnen. Bei einem fehlenden oder verfehlten Ziel anhalten, Fehler reproduzieren, korrigieren und erneut prüfen. |
| QS-03 | Nächtlicher Balancing-Lauf der Match-Engine mit Bericht gegen die Korridore aus Kapitel 27. Für E1 ist die Match-Engine Gegenstand dieses Laufs. |

Die folgenden Tabellen sind das **Abnahmeprotokoll für mindestens 10 000 simulierte Partien einer obersten Liga je geprüftem Build**. Quelle sind Kapitel 27 und 11.9. Build, Eingaben, Startwerte, Stichprobengrösse, Istwerte und Abweichungen im Bericht festhalten. Kein Ausmitteln über verschiedene Builds. Die 30 Szenentests, die zufällige Sichtstichprobe und die Massensimulation sind getrennte Nachweise. Nach V16 ist die oberste Liga von England in der Standardwelt massgebend, mit 27 Laborsaisons und 10 260 Partien. Definitionen, Stichproben und Entscheidungsregeln stehen in V15 bis V27 im [Messprotokoll](VORSCHLAG-ENGINE-E1.md).

### Alle zwölf Match-Zielkorridore aus Kapitel 27

| Kennzahl | Zulässiger Wert |
| --- | --- |
| Tore je Spiel | 2,6–3,0 |
| Heimsieg / Unentschieden / Auswärtssieg | 42–46 % / 23–27 % / 28–33 % |
| Schüsse je Team | 11–14 |
| Anteil Schüsse aufs Tor | 32–38 % |
| Passquote | 78–86 % |
| Fouls je Team | 10–13 |
| Gelbe Karten je Spiel | 3,5–4,5 |
| Rote Karten je Spiel | 0,15–0,25 |
| Ecken je Team | 4,5–5,5 |
| Strafstösse je Spiel | 0,25–0,35 |
| Abseits je Team | 1,5–2,5 |
| Abweichung Schnell- zu Vollsimulation bei Toren je Spiel | höchstens 0,05 |

### Alle 15 Kriterien aus Kapitel 11.9

| Prüfung | Bestehensgrenze |
| --- | --- |
| Torlose Partien | 6–9 % |
| Tore in der zweiten Halbzeit | 53–57 % |
| Schüsse aus dem Strafraum | 55–65 % |
| Erwartete Tore je Schuss | 0,09–0,12 |
| Tore nach Standards einschliesslich Strafstössen | 25–32 % |
| Verwandelte Strafstösse | 74–80 % |
| Kopfballtore | 14–20 % |
| Laufleistung je Mannschaft | 105–116 km |
| Siegquote der stärkeren Mannschaft | Stetig steigend mit der Stärkedifferenz, ohne Sprünge und ohne Obergrenze unter 90 %. |
| Attributwirkung | Erhöhung jedes Attributs um 5 Punkte verändert messbar die zugehörige Kennzahl und keine sachfremde. |
| Taktikwirkung | Jede Anweisung verändert nachweislich das zugehörige Verhalten. Bei höherem Pressing etwa Ballgewinne weiter vorn, mehr gegnerisches Abseits und mehr Raum hinter der Abwehr prüfen. |
| Keine Übertaktik | Die automatische Suche findet keine Taktik mit mehr als 60 % Siegen gegen gleich starke, ausgewogen eingestellte Gegner. |
| Sichtprüfung je Build | 200 zufällige Szenen, höchstens 2 % unplausibel, also höchstens 4 von 200. Unter anderem Stillstand bei freiem Ball, Durchlaufen von Gegnern und ausbleibende Torhüterreaktion prüfen. |
| Angriffsmuster | Kein Muster liefert mehr als 15 % aller Tore einer Mannschaft über eine Saison. |
| Vollsimulation gegen Schnellsimulation | Absolute Abweichung höchstens 0,05 Tore je Spiel und höchstens 1 Prozentpunkt bei der Siegquote. |

**Abnahme.** Alle Zeilen müssen bestehen. Den Vergleich mit dem Rechenkern aus Paket 3 bereits hier über mindestens 10 000 Partien durchführen. Derselbe Bericht kann den Vergleich in beiden Tabellen belegen. Nach V23 vergleicht dieser Nachweis 41 040 Partien der Vollsimulation mit 410 400 Partien der Schnellsimulation. Die Angriffsmuster misst V26 über alle 27 Laborsaisons. Nach V33 rechnen die statistischen Läufe unter Linux. Der Mac bestätigt die Gleichheit mit den Prüfsummen von 200 Partien und misst die Leistungsbudgets. Die 30-Saisons-Korridore aus Kapitel 27 sind laut Kapitel 28 das Freigabekriterium von E3.

## 5 Schnellsimulation

| ID | Ergebnis und Prüfung |
| --- | --- |
| ME-02 | Vollsimulation, 2D, Text, Highlights und Wiederholungen lesen dasselbe Matchmodell aus Paket 3. Den in Paket 4 geprüften Rechenkern auf Hintergrund-Threads für fremde Partien einbinden. Aufstellung, Tore, Karten und Noten sind gemäss Glossar enthalten. Laufend gegen die Vollsimulation abgleichen. |

**Abnahme.** Nach der Einbindung den Vergleich über mindestens 10 000 Partien wiederholen. Die absoluten Differenzen betragen höchstens 0,05 Tore pro Spiel und 1 Prozentpunkt Siegquote. Determinismus und Laufzeit messen. Die gemeinsame Datengrundlage der Ansichten in Paket 8 nachweisen. Der Zeitrahmen für alle Ligen wird mit dem Spielplan in Paket 6 und auf dem Zielgerät in Paket 11 geprüft. Paket 5 beginnt erst nach bestandener Abnahme in Paket 4 und dem «weiter» des Projektinhabers.

## 6 Saisonbetrieb

**Ohne ID in Kapitel 17.** Ligen spielen Hin- und Rückrunde mit Auf- und Abstieg zwischen zwei Stufen. Pro Nation gibt es einen nationalen K.-o.-Pokal. Der Wettbewerb ist als Datensatz aus Format und Regeln beschrieben. Reserve- und Jugendwettbewerbe gehören nicht zu E1.

| ID | Ergebnis und Prüfung |
| --- | --- |
| WET-01 | Regelkern je Wettbewerb für Punkte, Tabellenkriterien, Kader, Bank, Wechsel und Sperren mit ME-52 abstimmen. Zu klärende Grenzen der Registrierung und K.-o.-Entscheidung siehe F8. |
| WET-03 | Einfache Generierung von Ligaspielplan und Pokalterminen. Termine, Pausen, Nachholspiele und Stadionbelegung nach dem festgelegten E1-Regelsatz prüfen. |
| WET-05 | Einfache Preisgelder, Fernsehgelder und Koeffizienten je Wettbewerb. Die fälligen Beträge gehen in die Finanzen aus Paket 7 ein. |
| WET-10 | Kalender für Tage, Wochen und Monate führt Spiele, Training, Fristen, Verträge, Auslosungen und Transferfenster. Paket 7 liefert die Vereinsereignisse, Paket 8 die Ansichten. |

**Abnahme nach Kapiteln 17, 24 und 28.** Tagesfortschritt auf Hintergrund-Threads ausführen. Je Liga trifft jedes Paar einmal zu Hause und einmal auswärts aufeinander. Prüfen, dass Spieltermine kollisionsfrei sind, Resultate die Tabelle regelkonform ändern, Gleichstände entschieden werden und je Nation ein Pokalsieger feststeht. Auf- und Abstieg, Saisonwechsel, neuer Spielplan und Autosaves funktionieren auch über Speichern und Laden hinweg. Für spielfreien Tag und Spieltag aller Ligen Zeiten getrennt erfassen.

## 7 Vereinsführung

Dieses Paket liefert die Regeln, Befehle und Abfragen. Paket 8 prüft die sichtbaren Arbeitsabläufe mit denselben Daten. Die spielentscheidenden Voreinstellungen müssen mit dem geprüften Engine-Build übereinstimmen. Änderungen an der Engine unterliegen erneut ME-83 und Paket 4.

### Kader, Spielerdaten und Nachwuchs

| ID | Ergebnis und Prüfung |
| --- | --- |
| KAD-02 | Spieler zwischen erster Mannschaft und Reserve verschieben. Die Zuordnung bleibt eindeutig. |
| KAD-04 | Rückennummern, Kapitän, Vizekapitän und geordnete Nachfolge festlegen. Die Rangliste wird in Paket 8 per Drag-and-drop bedient. |
| KAD-08 | Einfache Mannschaftsstimmung aus Ergebnissen, Spielzeit, Verträgen, Trainerbeziehung und Gruppenklima im vereinbarten E1-Umfang. |
| SPI-11 | Grundmodell einer individuellen Wachstumskurve. Wirkung von Training, Einsatzzeit, Verletzungen und Persönlichkeit im festgelegten Umfang prüfen. Vollständige Kurven und Mentoring sind späteren Etappen zugeordnet. |
| SPI-12 | Je nach Typ beginnen körperliche Einbussen zwischen 29 und 33. Mentale Werte können bis ins hohe Fussballalter steigen. |
| SPI-16 | Marktwert reagiert auf Stärke, Potenzial, Alter, Vertrag, Ruf, Liga und Form. Die Bewertung weicht je Verein leicht ab. |
| SPI-17 | Basisstatistik je Saison und über die Karriere aus den Ereignissen von Kapitel 19 aufbauen. Saisonwechsel und Laden erhalten die Summen. |
| WELT-08 | Generierter Nachwuchs ersetzt Abgänge durch Karriereende. Talentdichte hängt von Nation, Verein und Akademie ab. |
| JUG-01 | Einfacher Jahrgang je Verein und Jahr mit Vorschau drei Monate zuvor. Akademiestufe, Nachwuchsleitung, Nation, Region und deterministischer Zufall sind als Einflussgrössen benannt. Siehe F9. |

### Taktik, Training, Medizin und Stab

| ID | Ergebnis und Prüfung |
| --- | --- |
| TAK-01 | Eine Formation mit frei verschiebbaren Positionen auf dem Raster. Das Taktikbrett in Paket 8 ändert die Formation über Befehle. |
| TAK-02 | 30 Standardformationen als Vorlagen. Eigene Formationen lassen sich speichern und wieder aufrufen. |
| TAK-03 | Insgesamt 16 Rollen aus dem Anhang, den passenden Positionen zugeordnet, ohne getrennte Rollenpläne nach Ballbesitz. Nach V1 sind es elf Rollen mit Ball und fünf gegen den Ball, die sich aus der Linie ergeben. |
| TAK-04 | Kernanweisungen mit Ball aus Mentalität, Tempo, Passlänge, Breite, Aufbau durch Zentrum oder über Flügel, Risiko, Flankenart, Abschlussverhalten und Zeitspiel. |
| TAK-05 | Kernanweisungen gegen den Ball aus Pressinghöhe und -intensität, Abwehrhöhe, Kompaktheit, Härte, Abseitsfalle, Auslösern und Lenken nach innen oder aussen. |
| TAK-19 | Einfache KI-Trainerprofile mit bevorzugter Formation, Risikoneigung, Wechselverhalten und Reaktion auf den Verlauf gemäss ME-71. |
| TRA-01 | Wochenplan mit bis zu drei Einheiten am Tag und acht Einheitentypen. Belegung und Belastungsfolgen prüfen. |
| TRA-03 | Training an den Co-Trainer delegieren und Schwerpunkt vorgeben. Der Wochenplan folgt der Zuständigkeit. |
| MED-01 | 20 Verletzungsarten mit Schweregrad, Spanne der Ausfallzeit und Rückfallrisiko. Prüfen, wann ein Spieler wieder verfügbar ist. |
| STB-01 | Co-Trainer, Scout und Arzt verfügen über Werte für Coaching, Mental, Wissen und Medizin auf der Skala 1–20 sowie verborgene Eigenschaften wie die Spieler. |
| STB-04 | Einfache Zuordnung der Aufgaben an Trainer oder Stabsrolle. Die Übersicht in Paket 8 zeigt die tatsächlich wirksame Zuständigkeit. |

### Scouting, Transfers und Verträge

| ID | Ergebnis und Prüfung |
| --- | --- |
| SCO-01 | Wissensstand 0–100 %. Beobachtung verengt die sichtbaren Attributspannen fremder Spieler. |
| SCO-09 | Basissuche mit kombinierbaren Filtern über alle bekannten Spieler. Unentdeckte Spieler bleiben unsichtbar. |
| TRF-01 | Nationale Transferfenster mit eigenen Daten. Vertragslose können jederzeit unterschreiben. Die Registrierung richtet sich nach dem Wettbewerb. |
| TRF-02 | Kauf und ablösefreie Verpflichtung mit gültigem Vereins- und Vertragswechsel. |
| TRF-06 | KI-Vereine berücksichtigen ihre einfache Transferphilosophie, Kaderbedarf und verfügbares Budget. |
| TRF-08 | Transferliste, Leihliste, Versand von Angeboten an Vereine, Preisschild und Unverkäuflichkeit. Die Begrenzung der Leihliste ist in F8 offen. |
| VTR-01 | Einfache Verträge führen Laufzeit und Grundgehalt. |
| VTR-05 | Gehaltsstruktur und Gehaltsbudget werden geprüft. Eine Überschreitung erfordert die Zustimmung des Vorstands. |
| VTR-06 | Die Vertragsübersicht warnt 18, 12 und 6 Monate vor Ablauf. |

### Vorstand, Finanzen und Trainerstufe

| ID | Ergebnis und Prüfung |
| --- | --- |
| VOR-01 | Ein Saisonziel je Wettbewerb wird festgelegt und ausgewertet. |
| VOR-02 | Vorstands- und Fanvertrauen getrennt führen. Einfacher Monatsbericht zu Ergebnissen, Transfers, Finanzen, Taktik und Kaderführung. |
| FIN-01 | Kerneinnahmen verbuchen. Kapitel 16 nennt Zuschauer, Dauerkarten, Fernsehgelder, Prämien, Sponsoren, Fanartikel, Transfers und Ausbildungsentschädigung. Teilmenge siehe F10. |
| FIN-02 | Kernausgaben verbuchen. Kapitel 16 nennt Gehälter, Prämien, Ablösen und Raten, Beraterhonorare, Stab, Scouting, Akademie, Unterhalt, Schuldendienst und Steuern. Teilmenge siehe F10. |
| FIN-03 | Verhältnis von Transfer- zu Gehaltsbudget verschieben. Der Vorstand bestimmt den verfügbaren Anteil an Verkaufserlösen. |
| LEG-01 | Trainerstufe 1–100 und Erfahrungspunkte aus Siegen, Zielerreichung, Spielerentwicklung, Transferbilanz und Titeln. |
| LEG-14 | Keine täglichen Pflichtaufgaben, ablaufenden Belohnungen oder Käufe mit Spielwirkung. |

**Abnahme nach Kapiteln 5, 7–10 und 12–20.** Regeltests belegen eine gültige Aufstellung und Umschulung, alle 16 Rollen, 30 Formationsvorlagen, acht Einheitentypen und 20 Verletzungsarten. Training ist manuell und delegiert wirksam. Verletzung, Erholung, Alterung, Jahrgang und Stimmung verändern den Zustand nachvollziehbar. Erfolgreiche und abgelehnte Käufe und ablösefreie Verpflichtungen innerhalb und ausserhalb der Fenster prüfen. Kader, Verträge, Geldflüsse, Budgets und Warnungen bleiben konsistent. Monats- und Saisonabschluss aktualisieren Ziele, Vertrauen, Basisstatistik und Trainerstufe. Die Fairnessprüfung gilt auch für KI-Vereine.

## 8 Oberfläche in Unity

**Spielarten ohne ID aus Kapitel 6.** «Karriere» erlaubt freie Vereinswahl und ein offenes Ende. «Schnellstart» reduziert Aufgaben durch Übernahme von Training, Scouting und Medien durch den Stab (F9). Beide Wege führen durch Weltwahl, Trainer-Erstellung, Spielart, Vereinswahl und Einstieg.

### Karriere und Bedienung

| ID | Ergebnis und Prüfung |
| --- | --- |
| START-01 | 2D-Trainer-Editor mit Name, Geburtsdatum, Nationalität, Sprachen und Baukasten für Kopf, Frisur, Bart, Brille, Körperbau und Kleidung am Spielfeldrand. |
| START-02 | Trainerprofil mit Coaching für Angriff, Verteidigung, Taktik, Technik, Fitness, Torhüter und Jugend. Mental umfasst Motivation, Disziplin, Menschenführung und Anpassung. Wissen umfasst Spieler- und Potenzialbeurteilung, Verhandlung und Medien. |
| START-03 | Ehemaliger Profi, Halbprofi, Amateur oder Quereinsteiger bestimmen Startpunkte, Ruf und erste Lizenz. |
| START-06 | Vereinswahl mit Karte, Filter und Kurzporträt zu Ruf, Finanzen, Kaderstärke, Vorstandserwartung und Schwierigkeit. |
| START-08 | In der ersten Woche stellt der Stab Kader, Stärken, Lücken und nächste Aufgaben vor. Die Einführung ist jederzeit abschaltbar. |
| KAD-01 | Kaderübersicht mit frei wählbaren Spalten, gespeicherten Ansichten, Filtern und direktem Vergleich zweier Spieler. |
| MED-N01 | Ein Postfachbereich für die E1-Nachrichten. |
| MED-N12 | Übersetzbare Textvorlagen mit Platzhaltern für alle Nachrichten. |
| UI-01 | Dark und Light Mode manuell oder gemäss System, Akzent aus den Vereinsfarben mit geprüftem Kontrast. |
| UI-02 | Ab 1280 × 800 frei skalierbar, mit Vollbild, Retina und angepassten Layouts für breite Bildschirme. |
| UI-04 | Zurück und Vor führen zuverlässig durch die besuchten Ansichten. |
| UI-05 | Tabellen unterstützen Spaltenwahl, Sortierung, Filter, gespeicherte Ansichten und Mehrfachauswahl. |
| UI-10 | Geführte erste Woche und kontextbezogene Tipps, je Bereich abschaltbar. |
| UI-11 | Bei Ladezeiten über einer Sekunde erscheinen Fortschritt und Beschreibung der laufenden Berechnung. |
| UI-12 | Alle Oberflächentexte in Sprachdateien, Deutsch in Schweizer Schreibweise. Zahlen, Daten und Währungen folgen der Region. Die Währung ist wählbar. |

**Navigation gemäss Kapitel 23 und Auftrag.** Seitenleiste zu den tatsächlich verfügbaren E1-Bereichen. Kopfleiste mit Verein, Datum, nächstem Termin, Kontostand und «Fortfahren». Die globale Suche UI-03 gehört zu E2. Die Zentrale zeigt nächsten Gegner, Tabelle, offene Entscheidungen, Kaderzustand, Finanzen und Schlagzeilen. Von dort sind Postfach, Kader, Taktikbrett, Training, Kalender mit Tages-, Wochen- und Monatsansicht, Spielplan, Tabelle, Transfers mit Spielersuche, Verträge und Finanzen erreichbar. Auch Zuständigkeiten, Jahrgang, Vorstands- und Fanvertrauen, Trainerstufe sowie lokales Speichern und Laden müssen bedienbar sein.

### Spieltag

| ID | Ergebnis und Prüfung |
| --- | --- |
| MD-01 | 2D-Draufsicht mit Spielerscheiben in Vereinsfarben, Rückennummern, Blickrichtung und Ballschatten als Höhenhinweis. |
| MD-04 | Textansicht mit Kommentarzeilen und Spielfeldgrafik für die Ballposition. |
| MD-05 | Während des Spiels zwischen ganzem Spiel, erweiterten Highlights, Schlüsselszenen und nur Ergebnis wechseln. |
| MD-06 | Je fünf Geschwindigkeitsstufen getrennt für Spiel und Wiederholung. Pause ist jederzeit möglich. |
| MD-09 | Während des Spiels wechseln und Taktik ändern. Die Befehle wirken in der Simulation und erscheinen im wiederholbaren Eingabeverlauf. |
| MD-12 | Basis-Spielbericht aus Noten, Statistik, Verlauf der erwarteten Tore, Schlüsselszenen und Stabsanalyse im freigegebenen E1-Umfang (F10). |
| MD-13 | Kommentar als Text in Sprachdateien. Keine Sprachausgabe. |

**Abnahme.** Beide Karrierewege und den ersten Spieltag durchspielen. Welt, Trainer und Verein bleiben nach dem Laden gleich. Die Arbeitsabläufe aus Paket 7 lassen sich ohne direkte Zustandsänderung durch die UI durchführen, einschliesslich Kapitänsrangliste per Drag-and-drop und delegiertem Training. Zwischen den Ansichten wechseln und nach Eingriffen Spielstand, Ballposition, Ereignisse und Bericht vergleichen. Beide Farbschemata, Mindestgrösse, breite Fenster, Vollbild, Retina, Ladeanzeige und Sprachdateien prüfen. In E1 gibt es weder Bild- noch Audiopaket. Wappen und einfache Porträts kommen gemäss Auftrag aus dem Baukasten (F9).

## 9 Konto und Cloud-Spielstand

**Grundlage** sind Kapitel 22, 24 und 29. Zuerst TypeScript-API und Backend-Tests, danach Anbindung in Unity. Nur die Unity-Schicht spricht mit der API. Railway ist für API, Postgres mit Konten und Metadaten sowie Objektablage für Spielstände vorgesehen. Ein Transaktions-E-Mail-Dienst ist noch zu wählen (F11).

| ID | Ergebnis und Prüfung |
| --- | --- |
| KTO-01 | Registrierung und Anmeldung mit E-Mail und Passwort, Bestätigung der Adresse per Link und Zurücksetzen des Passworts per E-Mail. |
| KTO-02 | Anmeldung im macOS-Schlüsselbund speichern. Abmelden und Konto löschen sind im Spiel möglich. |
| KTO-03 | Die komplette Karriere ist ohne Konto offline spielbar. Lokale Spielstände können später einem Konto zugeordnet werden. |
| KTO-04 | Nach jedem Speichern im Hintergrund hochladen. Zehn Plätze pro Konto, pro Platz die letzten fünf Versionen. Liste, Upload, Download, Versionsabruf und Löschen prüfen. |
| KTO-05 | Bei konkurrierenden Ständen zweier Geräte zwischen lokal und Cloud wählen. Beide Optionen mit Datum, Verein und Saison anzeigen. |
| KTO-12 | Schweizer DSG und DSGVO berücksichtigen. Datensparsamkeit, Auskunft, Löschung und Serverstandorte in der EU nachweisen. |

**Abnahme.** API und Client kompilieren. Nachweise für Argon2id, kurzlebige Zugriffstoken mit Erneuerungstoken, TLS, Anfragebegrenzung, Grössenlimit und Trennung der Kontodaten vorlegen. Anmelde-, Bestätigungs-, Rücksetz-, Erneuerungs- und Löschpfade mit Fehlerfällen testen. Automatische und manuelle Spielstände synchronisieren, Platzlimit und Versionswechsel prüfen, nach Offline-Spiel zuordnen und beide Konfliktentscheidungen auf zwei Geräten testen. Die Prüfsumme bleibt gültig. Reale Kontoaktionen, E-Mails, Railway-Ressourcen und Ausgaben benötigen vorher eine ausdrückliche Freigabe.

## 10 Mac-Auslieferung

| ID | Ergebnis und Prüfung |
| --- | --- |
| MAC-03 | Versionsnummer im Dateinamen der .dmg. Das Fenster enthält Hintergrund, App-Symbol und Verknüpfung zum Programme-Ordner. |
| MAC-04 | Name «Football Legacy», App-Symbol in allen Grössen, eindeutige Bundle-Kennung sowie Versions- und Buildnummer. |
| MAC-05 | Spielstände, Einstellungen und gegebenenfalls Pakete unter `~/Library/Application Support/Football Legacy`. Ein Menübefehl öffnet den Ordner im Finder. |
| MAC-06 | Übliche Menüleistenbefehle, ⌘Q, ⌘W, Vollbild, mehrere Bildschirme und Ruhezustand funktionieren ohne Datenverlust. |
| MAC-10 | Löschen der App deinstalliert sie. Spielstände bleiben bis zur ausdrücklichen Löschung erhalten. |

**Abnahme nach Kapiteln 24, 25 und 28.** Mit MAC-01 und MAC-07 per Einzelbefehl die .app und die versionierte .dmg erzeugen. Auf Apple Silicon ab macOS 12 das Öffnen, Kopieren in den Programme-Ordner, Starten nach lokaler Freigabe, Menüverhalten, Ruhezustand und den Erhalt der Daten bei Deinstallation prüfen. Mindestziele sind M1, 8 GB RAM, 6 GB Speicherplatz und 1280 × 800. Für Zugriffe mit Änderungen ausserhalb des Projektordners sowie Löschvorgänge zuvor die Erlaubnis einholen.

**Entscheid F2.** Die E1-.dmg bleibt intern und unsigniert. Die Developer-ID-Signierung und Notarisierung gehören gemäss MAC-02 zu E5. Die E1-Abnahme erfolgt auf dem eigenen Mac nach lokaler Freigabe. Eine externe Weitergabe oder Veröffentlichung ist nicht freigegeben.

## 11 Etappenfreigabe

| ID | Ergebnis und Prüfung |
| --- | --- |
| QS-05 | Auf einem MacBook Air M1 mit 8 GB und mittlerer Datenbank die neun für E1 geltenden Budgets aus Kapitel 24 messen. Gerät, macOS-Version, Build, Datenbankgrösse, Messweg und Istwerte protokollieren. |

| Vorgang | Ziel auf dem Referenzgerät |
| --- | --- |
| Start bis Hauptmenü | höchstens 8 s |
| Neue Welt erzeugen | höchstens 45 s |
| Spielstand laden | höchstens 15 s |
| Tag ohne Spiele verarbeiten | höchstens 0,3 s |
| Spieltag aller Ligen in Schnellsimulation | höchstens 1,5 s |
| Eine Vollsimulation ohne Darstellung | höchstens 2 s |
| Bildrate in 2D und in der Oberfläche | 60 Bilder/s in beiden Ansichten |
| Arbeitsspeicher | höchstens 2,5 GB |
| Spielstand komprimiert | höchstens 60 MB |

**Abnahme nach Kapitel 28 und Auftrag.**

1. Auf dem auszuliefernden Stand die vollständige Testsuite, Inhaltsprüfung und Match-Abnahme aus Paket 4 einschliesslich Schnellvergleich mit echten Berichten nachweisen.
2. Eine Karriere automatisch drei Saisons am Stück ohne Fehler spielen. Abschlüsse, Saisonwechsel und Zustand der Karriere dokumentieren.
3. Die .dmg auf dem Mac prüfen und gemäss Kapitel 28 zusätzlich eine volle Saison von Hand spielen. Verlauf und allfällige Fehler getrennt vom automatischen Lauf festhalten.
4. Alle neun Budgets auf dem Referenzgerät nachweisen. Messungen auf anderen Geräten als solche kennzeichnen.
5. Freigabe nur mit spielbarer .dmg, bestandener Engine-Abnahme, fehlerfreiem Saisonlauf, manueller Prüfung und eingehaltenen Budgets. Fehlende Nachweise in [STATUS.md](STATUS.md) offenlassen. Mit E1 endet dieser Auftrag.

## Bestätigte Entscheide

**F1 · Reihenfolge der Abnahme.** Nach den technischen Vorarbeiten in Paket 1 und 2 entsteht der Rechenkern der Schnellsimulation in Paket 3. Die vollständige Abnahme in Paket 4 umfasst den Vergleich mit der Vollsimulation. ME-07 bleibt verbindlich. Paket 5 übernimmt die Einbindung und laufende Angleichung.

**F2 · Signierung.** Für die Pakete 1 und 10 gilt die interne, unsignierte .dmg nach MAC-07 und Kapitel 28. Der Projektinhaber hat [Unitys automatische lokale Signatur der .app](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/apple-mac/macos-delivery/macos-building-notarization/macoscodesigning) ausdrücklich erlaubt. Developer-ID, Apple-Kontozugriff und Notarisierung bleiben ausgeschlossen.

**F3 · Angriffsmuster.** Bestätigt am 18. Dezember 2026 mit V26 und V27. Ein Muster verbindet Entstehung, letzte Aktion, Seite und Abschluss eines Tors. Paket 4 misst den Anteil je Mannschaft über alle 27 Laborsaisons, dort gilt die Grenze von 15 %. Eine einzelne Saison verletzt das Kriterium nur, wenn die untere Grenze des 95-%-Vertrauensbereichs über 15 % liegt. Die 30-Saisons-Korridore gehören zu E3.

**F4 · Datenbasis.** Bestätigt sind 80 000 Personen in der mittleren Welt, 12–24 Vereine je Liga nach Nation, 25 Profis und 20 Reservespieler pro Verein. Dazu kommen freie Spieler, Stab, Berater, Schiedsrichter und Journalisten. Stärke, Finanzkraft und Infrastruktur beider Stufen sollen sich überlappen. Der normalisierte Namensabgleich nutzt öffentliche Fussballdaten und kuratierte Ergänzungen. Im Spiel stehen nur die Prüfsummen der [Ausschlussliste](NAMEN.md). Die konkreten Modellwerte und Messungen stehen im [Status](STATUS.md).

**F5 · Umfang der Engine.** Bestätigt am 18. Dezember 2026 mit V1 bis V11. Es gelten 16 Rollen, vier Schussarten, sechs Passarten, zehn Teamanweisungen, die Bewegungen ohne Ball, der Regelkern ohne Handspiel, fünf Kennzahlengruppen, sechs Formationen als Testeingaben und eine einfache Handschrift der KI-Trainer nach Vereinsphilosophie. In der E1-Partie wirken 47 der 51 Attribute. Führungsqualität und Kommunikation folgen in E2, Grundfitness und Robustheit in Paket 7.

**F6 · Fremde Partien.** Bestätigt am 18. Dezember 2026 mit V12 bis V14. Linienübertritt und vollständige Ereignisdaten gelten für die Vollsimulation. Voll simuliert werden alle Partien des eigenen Vereins, auch bei der Wahl «nur Ergebnis», und alle Partien im Labor. Die Schnellsimulation berechnet fremde Partien als Folge von Angriffsphasen und zieht nie einen Endstand. V14 nennt die Daten, die für SPI-17 erhalten bleiben.

**F7 · Messverfahren.** Bestätigt am 18. Dezember 2026 mit V15 bis V25. Die Engine rechnet nur mit Ganzzahlen und Festkommazahlen. Abnahmeliga ist die oberste Liga von England in der Standardwelt. Das [Messprotokoll](VORSCHLAG-ENGINE-E1.md) legt Stichproben, Zählwerte, die Bezugstabelle der erwarteten Tore, Stärkekurve, Attribut- und Taktikwirkung, Taktiksuche, den Vergleich beider Simulationen, die Sichtprüfung und die 30 Szenen fest. Zielwerte mit der Kennzeichnung E sind eigene Festlegungen ohne Datengrundlage und seit der Bestätigung eingefroren.

**F13 · Startwelt.** Bestätigt am 18. Dezember 2026 mit V28 bis V32. Stärke und Alter werden gekoppelt, Spitznamen und Farbpaare sind je Nation eindeutig, Vereine am selben Ort werden Rivalen und die Welt entsteht aus getrennten Zufallsströmen. V28 enthielt einen Widerspruch zwischen Regel und Rechenbeispiel. Auf Rückfrage gilt der Abschlag von 2 Punkten je Jahr ab 32 Jahren, also 12 Punkte bei 37 Jahren. Die Änderung ist mit dem Quellstand `52a496f` umgesetzt und unter Linux mit 178 .NET-Tests geprüft. Die neue Standardwelt hat die Prüfsumme `F9C4DD0E26BA07FA93FBDE7F47AD04343D3FE62E0E426312985D1157965E459F`. Der Mac- und Unity-Lauf steht aus. Regeln, Messwerte und Folgen stehen im [Status](STATUS.md#startwelt-nach-f13).

**Bestätigte Abweichungen von den Projektregeln.** Nach V24 entsteht der 2D-Debugger des Labors als eigenständige HTML-Datei statt als Werkzeug im Unity-Editor. Nach V33 rechnen die statistischen Läufe der Engine-Abnahme unter Linux. Der Mac bestätigt die Gleichheit mit den Prüfsummen von 200 Partien und misst alle Leistungsbudgets. Beides hat der Projektinhaber am 18. Dezember 2026 ausdrücklich bestätigt.

## Offene Fragen

Die Nummern F1–F13 bezeichnen Planungsfragen, keine zusätzlichen PRD-IDs. Ein OK zum Beginn ersetzt keine Freigabe für Konten, Kosten, Signaturen oder Änderungen ausserhalb des Projekts.

### Engine vor den Paketen 3 und 4

F3, F5, F6, F7 und F13 sind seit dem 18. Dezember 2026 [entschieden](#bestätigte-entscheide). Vor Paket 3 ist keine Frage mehr offen. Der Projektinhaber hat Paket 3 am 18. Dezember 2026 mit «direkt weiter» gestartet.

**F14 · Korrektur der Engine vor der Abnahme.** Paket 3 ist seit dem 19. Dezember 2026 gebaut. Das Labor zeigt, dass der Kandidat die Abnahme nicht besteht: 10 von 21 Zielwerten und 3 von 30 Szenen in einer Laborsaison, dazu eine sprunghafte Wirkung von Stärke und Formation. Die Einzelheiten stehen im [Status](STATUS.md#schritt-39--labor). Offen ist die Einordnung der Korrektur. Variante A: Paket 4 beginnt mit der Korrektur und dem Einstellen der Engine, baut die fehlenden Messwerkzeuge zu V20, V21, V22, V24 und V26 und rechnet die Abnahme erst für den korrigierten Stand. Variante B: Die Korrektur ist Nacharbeit von Paket 3, und Paket 4 beginnt erst mit einem Kandidaten, der eine Laborsaison besteht. In beiden Varianten gilt ME-83: Jede Änderung wird mit dem Build-Vergleich gemessen. Die Zielwerte bleiben unverändert.

### Saison, Verein und Oberfläche vor den Paketen 6 bis 8

**F8 · Wettbewerb und Transfermarkt.** Welche Tabellenkriterien, Auf- und Abstiegsplätze, Pokalentscheide, Terminregeln, Geldbeträge, Koeffizienten, Sperren, Wechsel- und Registrierungsregeln sowie Transferfenster gelten je Nation? Welche Stufen aus Kapitel 13 gelten angesichts der späteren Detailfunktionen KAD-03 und TRF-12? Soll TRF-08 die Leihliste als Status führen, obwohl TRF-02 und TRF-09 Leihgeschäfte erst in E2 vorsehen?

**F9 · Grenzen zwischen den Etappen.** Welche Medienaufgaben übernimmt der Stab im Schnellstart vor MED-N04 und welcher Wert ersetzt die Nachwuchsleitung bei JUG-01, solange STB-01 nur drei Rollen vorsieht? Gilt QS-09 in E1 als Fairnessprüfung ohne die Regler aus START-09? Sind neben dem 2D-Trainer aus START-01 einfache statische Baukastenporträts für Spieler und Stab gewünscht, obwohl WELT-14 und BILD-04 erst E2 nennen?

**F10 · Vereinsdaten und Grundmodelle.** Welche 30 Formationsvorlagen, acht Trainingsarten und 20 Verletzungsarten gelten? Welche Effekte, Kennzahlen und Buchungsarten bilden den E1-Umfang für SPI-11, SPI-17, KAD-08, FIN-01, FIN-02 und MD-12? Wie werden Trainerstartwerte, Erfahrungspunkte und Stufengrenzen bestimmt?

### Konto und Prüfung auf dem Mac

**F11 · Dienste und Grenzwerte.** Welcher Transaktions-E-Mail-Dienst soll Bestätigung und Passwortreset übernehmen (Kapitel 29)? Welche EU-Standorte, Tokenlaufzeiten, Anfragelimits und Uploadgrenzen gelten? Das Leistungsbudget von 60 MB beschreibt die komprimierte Datei und legt die Servergrenze nicht ausdrücklich fest.

**F12 · Testumgebung.** Der [Mac-Prüflauf](STATUS.md) für Paket 2 bestätigt Apple Silicon und 16 GB RAM. Das genaue Chipmodell geht aus der Ausgabe nicht hervor. Welches MacBook Air M1 mit 8 GB steht für QS-05 in Paket 11 zur Verfügung? Welche zweite Umgebung dient dem Gerätevergleich nach QS-02 und wer übernimmt die volle manuelle Saison nach Kapitel 28?

Verkaufspreis und Nutzungsrechte am Audiopaket bleiben gemäss Kapitel 29 offen. Sie betreffen keine E1-Abnahme.
