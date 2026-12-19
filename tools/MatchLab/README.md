# Match-Labor für E1

Das .NET-8-Programm liest die Simulationsdaten aus `Assets/StreamingAssets/FootballLegacy`. Die Befehle laufen im Projektordner. Die Beispiele setzen einen Release-Build der Lösung voraus. Die Arbeitsdaten bleiben unter `Build/`.

## Kurzer Funktionslauf

```sh
dotnet run --no-build -c Release --project tools/MatchLab -- run Build/Labor/Kurz 123 2 1 1
dotnet run --no-build -c Release --project tools/MatchLab -- effects Build/Labor/Kurz 100
dotnet run --no-build -c Release --project tools/MatchLab -- report Build/Labor/Kurz
dotnet run --no-build -c Release --project tools/MatchLab -- probes 100
```

`run` erwartet einen leeren oder neuen Ordner, den ersten Startwert und die Zahl der Ligaspiele. Optional folgen die Wiederholungen je Szene (Standard 100) und die Zahl paralleler Aufgaben (Standard verfügbare Prozessoren). Der Schalter `--strength` am Ende ergänzt schon bei einem kleinen Lauf bis zu 500 weitere Partien. Ab 10 000 Ligaspielen erfolgt das automatisch. `probes` dient der Wirkungsdiagnose ohne die vollständige Taktiksuche und erzeugt keinen Abnahmenachweis.

`effects <Laufordner> [Durchgänge]` misst ausschliesslich die 51 Attribut- und neun Anweisungswirkungen. Die Zahl der Durchgänge beträgt mindestens 100 und im Standardfall 100. Die Messung ergänzt oder ersetzt diese beiden Gruppen in `evidence.json`, übernimmt vorhandene Sichtprüfungen und Taktikmessungen und aktualisiert den Bericht. Ohne vorherige Taktiksuche bleibt deren Nachweis offen.

Die Berichts- und Messbefehle melden bei offenen oder verfehlten Kriterien den Exitcode 2. Beim kurzen Lauf ist diese Sperre zu erwarten. Der Exitcode 1 signalisiert einen Fehler. Der Exitcode 0 bedeutet, dass die ausgewerteten Kriterien bestanden sind. Bei `probes` und `--help` bestätigt er nur die Ausführung.

## Taktische Erinnerung in Ligareihen

Seit 4BX beginnt jede Laborsaison mit leerer Erinnerung für alle zwölf Vereine. Die sechs Paarungen eines Spieltags können parallel laufen. Erst danach übernimmt jeder Verein seine eigene Erinnerung in den nächsten Spieltag, auch bei wechselndem Heimrecht. Die 133. Partie beginnt wieder mit leeren Zuständen. Zusätzliche Stärkespiele, Szenen und Einzelversuche bleiben unabhängig.

In `run.json` kennzeichnet `tacticalMemory` den Lauf. Für jede Partie enthält `history` die Zustände beider Vereine vor und nach dem Spiel. Eine SHA-256-Prüfsumme bindet sie an die Paarung, den Startwert und beide Verlaufsprüfsummen. Beim Laden prüft das Labor auch die Vereinszuordnung und den lückenlosen Übergang zwischen Spieltagen. Ältere Laufdateien ohne diese Felder bleiben als unabhängige Partien lesbar.

Für Sichtproben ab dem zweiten Spieltag gehören beide Ausgangszustände zu den Eingaben. Der [Sichtungsexport](../MatchReview/README.md) stellt diese aus der Laufdatei wieder her und prüft die Folgezustände, die Tore und den Verlauf. Eine im Debugger allein mit Startwert und Vereins-IDs neu erstellte Partie kann anders verlaufen.

Mit `replay` lässt sich eine einzelne Partie für den Debugger exportieren. Der Index beginnt bei null. Hier ist Partie 6 die erste des zweiten Spieltags. Mit `--independent` erhält man die Kontrollreihe ohne taktische Erinnerung.

```sh
dotnet run --no-build -c Release --project tools/MatchLab -- run Build/Labor/Serie 123 7 1 2
dotnet run --no-build -c Release --project tools/MatchLab -- replay Build/Labor/Serie 6 Build/Labor/Spiel-6.flrp
dotnet run --no-build -c Release --project tools/MatchLab -- run Build/Labor/Einzel 123 7 1 2 --independent
dotnet run --no-build -c Release --project tools/MatchLab -- compare Build/Labor/Einzel Build/Labor/Serie Build/Labor/Diagnose
```

## Abnahmelauf je Build in Paket 4

Die folgenden Beispiele verwenden 10 032 Ligaspiele für genau 76 volle Saisons. Dieselben Parameter für beide Builds wählen und für jeden Build einen eigenen Ordner verwenden.

```sh
dotnet run --no-build -c Release --project tools/MatchLab -- run Build/Labor/A 123 10032 100 4
dotnet run --no-build -c Release --project tools/MatchLab -- experiments Build/Labor/A 100 4
```

1. `run.json` enthält Paarungen, Startwerte, Verläufe als SHA-256-Werte, Zähler beider Teams, Szenenverteilungen, zusätzliche Stärkespiele und Zeiten. Die SHA-256-Werte der Simulationsassembly und der Eingabedateien kennzeichnen den Build und die Daten. Die Referenzprüfsumme und die Übersetzungen des Debuggers sind keine Eingaben der Simulation.
2. `experiments` prüft den aktuellen Build und die Daten gegen den Lauf. Es erfasst die Wirkungen von 51 Attributen und neun Anweisungen sowie die Siege für 27 Taktiken. Daneben misst es den Einfluss des Pressings auf Ballgewinnhöhe, gegnerisches Abseits und den Raum hinter der Abwehr in 100 weiteren Paaren. Bei älteren Läufen ergänzt `pressing <Laufordner> 100 4` ausschliesslich diese Prüfung. Es gelten die [vorab festgelegten Messverfahren](../../docs/MESSPROTOKOLL-E1.md). Die Ergebnisse in `evidence.json` sind über `runSha256` an die unveränderte Datei `run.json` gebunden.
3. `review.md` nennt 200 zufällig gezogene Spielstellen mit Startwert, Heim- und Gastverein sowie Tick. Die Stellen mit dem Sichtungsexport oder der zugehörigen Aufzeichnung im Debugger einzeln prüfen. Jeweils im zugehörigen Eintrag in `review.json` nur `plausible` setzen. Für plausibles Verhalten `true`, für unplausibles `false` und bei fehlender Beobachtung weiterhin `null` verwenden. Der Import verlangt die vollständige Stichprobe. Pro Build sind höchstens vier unplausible Stellen erlaubt.
4. `review` prüft die lokale Simulationsassembly und die Eingabedaten gegen den Lauf und übernimmt die Beobachtungen in `evidence.json`. `report` erstellt aus den Rohdaten und den verfügbaren Nachweisen jederzeit erneut `report.md` und `report.json`.

```sh
dotnet run --no-build -c Release --project tools/MatchLab -- review Build/Labor/A
dotnet run --no-build -c Release --project tools/MatchLab -- report Build/Labor/A
```

Für Build B alle Schritte unter `Build/Labor/B` mit der zweiten Simulationsassembly wiederholen. Anschliessend die Läufe vergleichen.

```sh
dotnet run --no-build -c Release --project tools/MatchLab -- compare Build/Labor/A Build/Labor/B Build/Labor/Vergleich
```

`comparison.md` und `comparison.json` enthalten Differenzen des Kandidaten zur Basis. Eingabedaten, Paarungen, Startwerte und Szenenvorgaben müssen übereinstimmen. Gemeinsame Attribut-, Anweisungs-, Taktik- und Pressingreihen müssen dieselben Versuchszahlen aufweisen. Für ME-83 müssen beide Builds demselben Messprotokoll folgen und die Kriterien separat erfüllen. Bei einem Wechsel zwischen unabhängigen und zusammenhängenden Partien liefert der Vergleich weiterhin alle Messdifferenzen und bleibt als Diagnose gesperrt. Für QS-02 denselben Build auf zwei Geräten mit identischen Eingaben ausführen und mit `compare` die Zahl abweichender Verläufe prüfen. Für diesen Gerätevergleich sind null Abweichungen erforderlich, auch bei den taktischen Start- und Folgezuständen. Zwei Läufe derselben Assembly bleiben für ME-83 gesperrt. Die Dokumentation der Geräte und die Entscheidung über ME-07 erfolgen separat.

## Messverfahren

- Die zwölf Erstligavereine der Schweiz spielen in 22 Runden gegen jeden Gegner zu Hause und auswärts. Jede Paarung erhält ihren Startwert aus erstem Startwert plus Spielindex. Voll- und Schnelllauf starten getrennt mit identischen Eingaben. Beide Verläufe und alle übernommenen Folgezustände müssen übereinstimmen. Der Bericht prüft auch die Abstände der Torwerte und der drei Ergebnisquoten.
- Die Quoten rechnen mit den summierten Zählern und Nennern aller Partien. Ein fehlender Nenner bleibt offen. Die Stärkekurve zählt Siege der stärkeren Mannschaft unter allen Partien der jeweiligen Gruppe einschliesslich Unentschieden. Die zusätzlichen Stärkespiele verwenden fünf Gruppen und wechselndes Heimrecht. Nur die Stärkekurve enthält diese zusätzlichen Spiele.
- Für jedes Team und jede vollständige Saison zählt das häufigste Angriffsmuster. Das Maximum entscheidet. Ein bis sechs Tore verletzen die Grenze von 15 % zwangsläufig. Bei null Toren bleibt der Nachweis offen. Die Zahl der Restspiele einer angefangenen Saison steht im Bericht.
- Jede der [30 Szenen](../../docs/SZENEN-E1.md) hat eine eigene Verteilung. Die Prüfung verlangt mindestens 100 Versuche je Szene. Für die Nachstellung nennt der Bericht den ersten Treffer und den ersten Fehlversuch, sofern sie vorkamen.
- Alle Zielgrenzen werden vor der Rundung geprüft. Die Abweichung ist innerhalb des Korridors null, darunter negativ und darüber positiv. Offene Nachweise verhindern eine Freigabe.
