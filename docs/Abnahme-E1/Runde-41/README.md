# Paket 4 · Runde 41 · Freistösse, Paraden und Ausbälle

[4AR](Basis.md) · [4AS](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Standards](Standards.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**4AS erfüllt 64 von 73 Kriterien der Hauptreihe, eines mehr als 4AR.** Die Heimsiegquote und die Verwertung der Strafstösse liegen wieder im Zielbereich. Die Remisquote fällt unter den Zielbereich. In beiden Reihen gibt es mehr Ecken. Ihr Mittel bleibt unter 4,5 pro Mannschaft. Die Freigabe für die Karriere bleibt gesperrt.

## Zwei Partien mit Startwert 42

Im Unity-Editor unter «Football Legacy → ME-82» die Ausgangslage «Ganze Partie» wählen. Startwert, Vereins-IDs und Zielschritt eingeben. Mit «Neu starten» zum Zielschritt springen und «Abspielen» oder «Einzelschritt» wählen. Das separate Prüfarchiv enthält `Parade-4AS.html` und `Freistoss-4AS.html` zum schrittweisen Vergleich beider Versionen im Browser.

### Heim 1 gegen Gast 2 · Die erste Parade

**Zielschritt 1683.** Heim Nr. 10 schiesst in Schritt 1763. Bis einschliesslich Schritt 1770 stimmen die fortlaufenden Prüfsummen der beiden Simulationen überein. In 4AS erreicht der Gasttorwart die Kugel in Schritt 1771 auf einer Höhe von 877 mm, 2,143 m seitlich von seiner Mitte. Vier Schritte später gibt es eine Ecke. In 4AR überquert der Ball in Schritt 1773 die Torlinie zum 1:0.

Die Referenzpartie endet in 4AS 0:0, in 4AR 6:0. Ab der Parade unterscheiden sich die weiteren Spielverläufe. Aus den Endständen lässt sich nicht folgern, dass der Torwart sechs identische Schüsse gehalten hat. In den [ersten 24 Ligapaarungen](Paarungen.md) bleiben 13 Verläufe vollständig gleich. In elf Fällen ist ein Torwartkontakt der erste Unterschied. In neun dieser Fälle folgt als nächstes Ereignis eine Ecke.

### Heim 12 gegen Gast 1 · Alle Tore des 3:4

Die erste Paarung der Schweizer Liga hat denselben Startwert wie die Referenz, aber andere Mannschaften. Jeder Einstieg liegt vier Sekunden vor dem Abschluss. Der Gast gleicht spät zum 3:3 aus und gewinnt durch einen Kopfball nach Einwurf.

| Spielstand | Zielschritt | Abschluss | Tor | Schütze | Schussart |
| --- | ---: | ---: | ---: | --- | --- |
| 0:1 | 23085 | 23165 | 23175 | Gast Nr. 11 | Innenseite |
| 1:1 | 29202 | 29282 | 29286 | Heim Nr. 10 | Innenseite |
| 2:1 | 34666 | 34746 | 34751 | Heim Nr. 10 | Schlenzer |
| 3:1 | 46914 | 46994 | 47006 | Heim Nr. 11 | Innenseite |
| 3:2 | 49762 | 49842 | 49848 | Gast Nr. 11 | Innenseite |
| 3:3 | 98343 | 98423 | 98440 | Gast Nr. 25 | Innenseite |
| 3:4 | 102546 | 102626 | 102640 | Gast Nr. 25 | Kopfball |

## Was sich in der Simulation ändert

- **ME-30, ME-32 und ME-50.** Der Freistossschütze schätzt bei einem Schlenzer den seitlichen Versatz mit demselben abnehmenden Drall und Luftwiderstand wie beim Ballflug. Er berücksichtigt die Strecke bis zum vollständigen Übertritt. Die Mauer bestimmt weiterhin die geplante Höhe. Ausführungsfehler folgen erst nach der Planung.
- **ME-40 und ME-41.** Bei einem schrägen Schuss ist der Punkt mit kleinstem Abstand zum Torwart nicht immer der beste Kontaktpunkt. Wenn die erste Prüfung scheitert, prüft der Torwart die Stelle, an der der Ball seine Ebene durchquert. Die tatsächliche Flugzeit bis dorthin, seine seitliche Reichweite und die Ballhöhe entscheiden über den Zugriff. Die Prüfung endet am Aufprall oder am Aus. Es gibt nur einen Zufallsversuch für die Art der Parade.
- **ME-01, ME-31 und ME-52.** Bei einem freien Ball prüft die Simulation auch langsame Körperkontakte auf der letzten Strecke vor einem Linienübertritt. Für die Teilstrecken vor und nach Boden- oder Rahmenkontakt zählt jeweils der zugehörige Impuls. Ein Streifkontakt am Schienbein kann zu einer Ecke führen. Ein frontaler Abpraller kann im Feld bleiben.
- **Modellgrenzen.** Die Parade prüft bis zu zwei Punkte je Flugabschnitt. Weitere mögliche Schnittpunkte mit der Reichweite des Torwarts sucht sie nicht. Bei gleichzeitiger Möglichkeit einer Parade und eines Körperblocks bleibt die bisherige Reihenfolge mit Vorrang der Parade bestehen.

### Isolierter Freistossversuch

Zehn Schusspositionen in beiden Spielrichtungen mit festgelegtem sauberem Kontakt, ohne Mauer und Torwart. Die mittlere absolute seitliche Abweichung zum Ziel sinkt von 226,4 auf 11,8 mm. In 4AR liegen sechs von 20 Schüssen höchstens einen Ballradius neben dem Ziel, in 4AS alle 20. Versuch 09 zeigt den grössten Unterschied mit 563 und 28 mm. In beiden Versionen überqueren alle 20 Schüsse die Linie im Tor. Die bessere Genauigkeit in diesem Versuch ist keine Aussage über die Torquote der Liga.

## Ligavergleich · Kapitel 11.9 und 27

| Messgrösse | 4AR ab 42 | 4AS ab 42 | 4AR ab 1042 | 4AS ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 165 / 94 / 137 | 171 / 87 / 138 | 168 / 97 / 131 | 159 / 100 / 137 |
| Tore | 1145 | 1064 | 1170 | 1116 |
| Tore je Spiel | 2,891 | 2,687 | 2,955 | 2,818 |
| Torlose Spiele | 24 | 28 | 27 | 29 |
| Schüsse je Mannschaft | 12,003 | 12,042 | 11,822 | 11,890 |
| Schüsse aufs Tor | 33,49 % | 33,75 % | 33,72 % | 34,13 % |
| Passquote | 79,55 % | 79,49 % | 79,46 % | 79,42 % |
| Fouls je Mannschaft | 9,989 | 9,923 | 9,899 | 9,923 |
| Ecken je Mannschaft | 4,170 | 4,451 | 4,135 | 4,434 |
| Tore nach Standards | 234 | 227 | 265 | 271 |
| Anteil nach Standards | 20,44 % | 21,33 % | 22,65 % | 24,28 % |
| Kopfballanteil | 14,76 % | 15,13 % | 15,56 % | 17,38 % |
| Verwandelte / geschossene Strafstösse | 77 / 94 | 74 / 93 | 96 / 122 | 89 / 111 |
| Team-Saisons über 15 % von je 36 | 5 | 7 | 5 | 7 |
| Gruppen über 15 % / Tore daraus | 5 / 17 | 9 / 34 | 8 / 26 | 10 / 31 |
| Höchster Anteil | 2 von 8 (25,00 %) | 4 von 19 (21,05 %) | 4 von 21 (19,05 %) | 2 von 11 (18,18 %) |

Ab Startwert 42 ändern sich gegenüber 4AR 189 von 396 Spielverläufen und 156 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AR 199 von 396 Spielverläufen und 150 Endresultate.

Die beiden unabhängigen Reihen umfassen pro Version je drei Saisons. In 404 von 792 Paarungen bleibt der gesamte Verlauf zwischen 4AR und 4AS gleich. In 388 Paarungen ändert er sich, davon in 306 auch der Endstand. In jeder Version liefern Voll- und Schnelllauf für jede einzelne Paarung denselben Verlauf.

In der Hauptreihe entstehen 3 525 Ecken, in der Gegenprobe 3 512. Für 4,5 je Team wären bei 396 Partien mindestens 3 564 nötig. In beiden Reihen liegen die Fouls mit je 7 859 unter den erforderlichen 7 920. Die Verwertung der Strafstösse trifft mit 74 von 93 in der Hauptreihe den Zielbereich. In der Gegenprobe liegen 89 von 111 mit 80,18 % knapp über der Grenze. Die ungerundeten Werte sind massgebend.

Der Anteil der Standardtore steigt in beiden Reihen. In der Hauptreihe sinken gleichzeitig die Zahl der Standardtore von 234 auf 227 und die Gesamtzahl der Treffer von 1 145 auf 1 064. Die höhere Quote allein belegt dort keine bessere Verwertung. Die [Auswertung der Standards](Standards.md) trennt direkte Schüsse, weitere Abschlüsse, Torwartkontakte und die ausführende Mannschaft.

### Was hinter den Standardtoren steckt

- **Ecken.** Bei 1 170 der 3 525 zugesprochenen Ecken ist die letzte protokollierte Ballaktion eine Parade. Bei weiteren 273 ist es ein anderer Torwartkontakt. Auf die Ausführung folgen 115 eigene Tore, in der Gegenprobe 152. Das Protokoll zeigt die letzte erfasste Aktion. Eine weitere physische Berührung ist möglich.
- **Freistösse bei Team 2.** Die Mannschaft trifft in der Hauptreihe direkt mit drei von 14 Schüssen, in 4AR mit sechs von 16. In der Gegenprobe bleibt sie in beiden Versionen bei null von 15. Sämtliche direkten Abschlüsse von Team 2 in der Hauptreihe erfolgen mit Vollspann. Die neue Berechnung für Schlenzer erklärt den Unterschied daher nicht unmittelbar. Bei allen drei Treffern liegt der Ball im Messschritt nahe dem Torwart über dessen maximaler Reichhöhe. Ein einzelner Messpunkt im Abstand von 50 ms reicht für die Beurteilung der gesamten Flugbahn nicht aus.
- **Strafstoss mit Nachschuss.** In «Ganze Partie» mit Startwert **59**, Heim **8**, Gast **9** und Zielschritt **17255** schiesst Heim Nr. 11 in Schritt 17335. Der Torwart wehrt in 17344 ab. Derselbe Schütze trifft in 17380. Damit erklärt sich der Unterschied zwischen 74 direkt verwandelten Strafstössen und 75 Toren nach Strafstössen.

![Tore des häufigsten Musters und sämtliche Saisontore je Mannschaft](Tormuster.svg)

Die höchsten Anteile wiederkehrender Muster sinken in beiden Reihen. Gleichzeitig überschreiten 14 statt 10 von 72 Mannschaftssaisons die Grenze von 15 %. Sieben halten sie neu ein, elf überschreiten sie neu und drei bleiben darüber. Die [34 Tore in der Hauptreihe](Tore-4AS.md) und die [31 Tore der Gegenprobe](Tore-Gegenprobe.md) sind mit Zielschritten einzeln nachspielbar. Die [Gruppenauswertung](Torgruppen.md) ordnet die Häufungen ein. Weitere Saisons können bereits abgeschlossene Mannschaftssaisons nicht nachträglich korrigieren.

## Tests und Nachweise

- Auf 4AR scheiterten sieben von 14 Freistosstests, acht von 14 Torwarttests und 14 von 24 Tests zur Auslinie. Auf 4AS bestehen alle 52 neuen Fälle gemeinsam. Die Namen und Häufigkeiten aller 1 958 .NET-Tests stimmen im Arbeitsverzeichnis, beim Commit und im entpackten Quellarchiv überein.
- **ME-80, ME-81 und ME-83.** Alle 30 Szenen bestehen mit je 100 Versuchen ab 42, 1042 und 2242 sowie mit je 500 ab 2242. Die 500 schliessen die ersten 100 derselben Reihe ein. Die Strafstossszene ergibt hier 431 statt 432 Treffer aus 500 Versuchen. Geprüft sind auch 500 Stärkespiele, 100 Pressingpaare, 51 Attribute, neun Anweisungen und 27 Taktiken zu je 100 Partien. Die höchste Siegquote beträgt 46 %.
- **ME-82.** 200 technische Wiedergaben aus 157 verschiedenen Partien mit 412 Toren stimmen mit den Laborverläufen überein. Die persönliche Sichtung bleibt offen. Der Projektinhaber hat eine Partie in 4AR gespielt. Ohne die konkrete Paarung und Einzelbewertungen lässt sich daraus keine Sichtprobe für 4AS ableiten.
- **QS-02.** Beide Ausführungsmodi der Referenz liefern 109 800 Schritte, 32 082 identische Ereignisse und dieselbe SHA-256-Prüfsumme. Das statisch geprüfte Projekt umfasst 233 von der Unity-CLI kontrollierte Dateien. Unter Unity 6000.7.0f1 auf dem Mac bestanden in 4AS alle zehn EditMode-Tests. Zusammen mit den 1 958 bestandenen .NET-Tests dauerte der Prüflauf 72 Sekunden. Der Projektinhaber hat auch in 4AS im Labor gespielt. Die persönliche Stichprobe mit 200 bewerteten Szenen bleibt offen. Der Mac bestätigte 4AR mit 1 906 .NET- und zehn EditMode-Tests in 66 Sekunden.
- Das Prüfarchiv enthält die Originalprotokolle, DLLs, Einzelmessungen und Skripte für die Wiederholung. Die Laborberichte geben die Werte unverändert wieder.

## Nächste Prüfung

Die Entstehung von Fouls am Strafraum und die Entscheidung zwischen Weiterspielen, Vorteil und Unterbruch untersuchen. Dafür tatsächliche Kontaktorte, Ballbesitz, Ballberührung und Folgesituationen auf beiden Seiten vergleichen. Die 15-%-Grenze bleibt für jede Mannschaftssaison verbindlich. ME-07 und ME-83 sperren die Übernahme bis zum bestandenen Lauf über mindestens 10 000 Ligapartien und zur abgeschlossenen persönlichen Sichtprüfung.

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
