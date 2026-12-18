# Ausschlussliste für E1

Die Regeln WELT-03, WELT-15 und QS-06 verwenden dieselbe [Ausschlussliste](../Assets/StreamingAssets/FootballLegacy/Excluded.txt). Sie enthält pro Zeile ausschliesslich einen SHA-256-Fingerabdruck. Die Daten dienen der Prüfung erzeugter Namen. Der Namensgenerator erhält daraus keine Vor- oder Nachnamen, Vereinsnamen oder sonstigen Textbausteine.

## Bestand reproduzieren

Aus dem Projektordner mit Python 3.9 oder neuer ausführen. Das [Werkzeug](../scripts/build-exclusions.py) benötigt nur die Standardbibliothek.

```sh
python3 -B scripts/build-exclusions.py --check
```

Beim ersten Lauf lädt das Werkzeug 28 Textdateien über HTTPS von `raw.githubusercontent.com` nach `.local-tools/exclusions/`. Weitere Läufe verwenden die lokalen Kopien. Die Prüfsumme über die in Pfadreihenfolge verketteten SHA-256-Digests der Dateien muss mit `SOURCE_SHA256` im Werkzeug übereinstimmen. Hinzu kommt die eingecheckte [kuratierte Ergänzung](data/curated.sha256), deren eigene Prüfsumme `CURATED_SHA256` das Werkzeug vor dem Laden der Quellen prüft. Bei Abweichungen bleibt die bestehende Liste unverändert. Die Option `--check` vergleicht das Ergebnis bytegenau mit der eingecheckten Datei. Zum Spielen ist kein Abruf nötig.

Zum Neuerstellen und anschliessenden Prüfen dienen diese Befehle.

```sh
python3 -B scripts/build-exclusions.py
python3 -B scripts/build-exclusions.py --check
```

Der Grundbestand mit 17 671 Fingerabdrücken und die 308 kuratierten Ergänzungen ergeben **17 979 eindeutige Fingerabdrücke** vor allfälligen lokalen Zusätzen. Die fertige Datei hat 1 168 635 Bytes und die SHA-256-Prüfsumme `11fc770c97f3f7d2e597f6ea0d505b296fb7ff4203afd601254302f9d411d58d`. Ein Erstlauf mit leerem Cache und ausschliesslich dem Werkzeug und der kuratierten Datei als lokalen Eingaben erzeugte dieselbe Ausgabe.

## Grundbestand aus OpenFootball

Alle drei Quellen veröffentlichen ihre Daten unter [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). Die Links verweisen auf die verwendeten Fassungen.

| Quelle | Commit | Lizenz |
| --- | --- | --- |
| [Vereine und Stadien](https://github.com/openfootball/clubs/tree/ae3800227c449447b3a337fc0aac79a8f02f4c8b/europe) | `ae3800227c449447b3a337fc0aac79a8f02f4c8b` | [CC0](https://github.com/openfootball/clubs/blob/ae3800227c449447b3a337fc0aac79a8f02f4c8b/LICENSE.md) |
| [Spieler](https://github.com/openfootball/players/tree/125d20f7cc06cac7e758b40df535a7695632680a/europe) | `125d20f7cc06cac7e758b40df535a7695632680a` | [CC0](https://github.com/openfootball/players/blob/125d20f7cc06cac7e758b40df535a7695632680a/LICENSE.md) |
| [Wettbewerbe](https://github.com/openfootball/leagues/tree/500b3eb4958e57849f93f816261149e0286e25c4/europe) | `500b3eb4958e57849f93f816261149e0286e25c4` | [CC0](https://github.com/openfootball/leagues/blob/500b3eb4958e57849f93f816261149e0286e25c4/LICENSE.md) |

Für die Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich und die Niederlande stammen je eine Vereins-, Stadion- und Spielerdatei aus den jeweiligen Länderordnern. Hinzu kommen die europäische Wettbewerbsdatei und die drei separaten Wettbewerbsdateien für Österreich, Deutschland und England. Das Werkzeug liest auch ausdrücklich verzeichnete Namensvarianten, Stadionverweise und als Sponsoren markierte Namen. Bei Spielern wird nur das Namensfeld verarbeitet.

| Kategorie | Verschiedene Fingerabdrücke je Kategorie |
| --- | ---: |
| Spieler | 13 077 |
| Vereine und Varianten | 3 468 |
| Wettbewerbe und Varianten | 724 |
| Stadien und Varianten | 324 |
| Markierte Sponsoren | 79 |

Ein Eintrag erscheint in zwei Kategorien. Gleiche Fingerabdrücke stehen nur einmal in der sortierten Ausgabedatei. Alle 17 982 aus OpenFootball eingelesenen Bezeichnungen wurden mit der kompilierten C#-Methode [NameBlocklist.Fingerprint](../Assets/FootballLegacy/Simulation/NameBlocklist.cs) verglichen. Es gab keine Abweichung.

## Kuratierte Ergänzung

Für die Ergänzung wurden aus den [strukturierten CC0-Daten von Wikidata](https://www.wikidata.org/wiki/Wikidata:Data_access) gezielt international ausgezeichnete Spieler, Torschützen grosser Turniere, bekannte Trainer, Vereine sowie nationale und internationale Wettbewerbe ausgewählt. Berücksichtigt wurden mehrsprachige Bezeichnungen, Geburtsnamen, Namen in der Originalsprache und offizielle Vereinsnamen, soweit vorhanden. Die Auswahl schliesst auch für die Startländer relevante Personen und Vereine aus anderen Nationen ein.

| Kategorie | Ausgewählte Einträge | Zusätzliche Schreibweisen nach Abgleich |
| --- | ---: | ---: |
| Spieler und Trainer | 101 | 191 |
| Vereine | 27 | 75 |
| Wettbewerbe | 14 | 42 |

Die Auswahl umfasst 142 Einträge. 49 bereits im Grundbestand erfasste Varianten wurden verworfen. Im Repository stehen für die Ergänzung ausschliesslich die sortierten Fingerabdrücke. Ihr SHA-256-Dateiwert lautet `d26a41dae4037cda4d2daab040f962f01c8b72fb2bad817f6768a061d1b0313d`. Die Reproduktion verwendet diesen festgehaltenen Bestand und benötigt keine erneute Wikidata-Abfrage.

Bei Änderungen der Quellen zuerst neue Einträge gegen den Grundbestand prüfen. Das Werkzeug lehnt Überschneidungen, unsortierte Einträge und Duplikate in der kuratierten Datei ab. Änderungen am kuratierten Bestand erfordern eine aktualisierte Prüfsumme im Werkzeug und eine erneute Prüfung der Gesamtliste.

## Grenzen und lokale Ergänzungen

Der Abgleich zerlegt Unicode-Zeichen mit NFD, berücksichtigt Buchstaben und Dezimalziffern, vereinheitlicht die Grossschreibung und behandelt das scharfe S als SS. Aus den UTF-8-Bytes entsteht ein SHA-256-Wert mit 64 grossgeschriebenen Hexadezimalzeichen. Geprüft werden vollständige Kombinationen. Ähnliche Schreibweisen ohne eigenen Eintrag können durchkommen.

Die Namensdaten enthalten seit F13 je Sprachraum 48 fertige Spitznamen für Vereine, zusammen 288. Der Namensgenerator entfernt gesperrte Spitznamen beim Laden. Ein Test verlangt, dass keiner der 288 Einträge gesperrt ist und alle verschieden sind. Die Ausschlussliste hat aber keine eigene Quelle für Spitznamen realer Vereine. Die Einträge sind erfunden und wurden von Hand auf bekannte Spitznamen durchgesehen.

Die Quellen sind Momentaufnahmen. Vor allem Stadien, Sponsoren, Personen ausserhalb der Spielerkader und neue Namen sind lückenhaft. Ein bestandener Prüflauf bestätigt die Abdeckung der hinterlegten Liste. Vor einer Weitergabe sind aktuelle Quellen und gemeldete Treffer zu prüfen.

Zusätzliche Bezeichnungen ausschliesslich unter `.local-tools/exclusions/local/` in UTF-8-Dateien mit Endung `.txt` ablegen. Pro Zeile einen vollständigen Namen eintragen. Leerzeilen und Zeilen mit führendem `#` bleiben unberücksichtigt. Danach neu erzeugen und prüfen. Für eine identische Wiederholung müssen dieselben Ergänzungen vorliegen.

Der gesamte Ordner `.local-tools/` ist von Git ausgeschlossen. Keine Rohdaten oder lokalen Ergänzungslisten ins Repository oder in die App übernehmen. Hashes lassen sich durch Ausprobieren bekannter Namen zuordnen. Daher nur freigegebene öffentliche Namen verwenden.
