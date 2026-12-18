# 4Q · Zweikämpfe, Flanken und Wahl der Torecke

**62 von 73 Kriterien sind erfüllt, zehn verfehlt und die menschliche Sichtprüfung ist offen.** Die Engine bleibt gesperrt. Gegenüber 4P liegt die Zahl der erfüllten Kriterien gleichauf. Die Remisquote von 25 % und der Anteil torloser Spiele von 7,58 % erreichen jetzt den Zielbereich. Dafür liegen 35,86 % Auswärtssiege und 20,66 % Kopfballtore über der jeweiligen Obergrenze.

4Q liegt mit `8bbee57` auf dem Entwicklungszweig. Die automatische Kontrolle des Unity-Projekts meldete bei 233 Dateien weder Warnungen noch Fehler. Auf Linux bestanden beim Prüfbuild, beim Commit und aus dem entpackten Projekt jeweils alle 1 331 .NET-Tests. Die 30 Szenen bestanden beide Testreihen. Dazu kommen 500 Spiele für die Stärkekurve, 27 Taktiken mit je 100 Partien, 100 Pressingpaare sowie die Prüfungen für alle 51 Attribute und neun Anweisungen. Die erfolgreichste Taktik gewann 51 von 100 Partien. Die Obergrenze liegt bei 60.

[Basis 4P](Basis.md) · [Kandidat 4Q](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [19 Tore der Hauptmessung](Tore-4Q.md) · [37 Tore der Gegenprobe](Tore-Gegenprobe.md) · [Status](../../STATUS.md)

## Was hält die Freigabe auf?

Schon die ersten drei vollständig gespielten Saisons enthalten vier Team-Saisons mit mehr als 15 % Toren aus demselben Muster. Diese vier Fälle betreffen Team 2 zweimal sowie die Teams 4 und 12 je einmal. Bei Team 2 in der ersten Serie reichen schon zwei gleiche Tore für eine Überschreitung. Von den zwölf Toren fallen drei nach einem zentralen direkten Freistoss mit Vollspann und zwei aus schnellen zentralen Angriffen mit Vollspann. Team 4 erzielt sechs von 30 Toren nach schnellen zentralen Angriffen mit Vollspann. Team 12 erzielt sechs von 31 Toren nach Ecken von derselben Seite.

### Zwei getrennte Stichproben

In der ersten Schweizer Liga mit zwölf fiktiven Mannschaften werden je Stichprobe drei Serien mit je 132 Paarungen gespielt. Jeder Verein spielt je Serie elfmal zu Hause und elfmal auswärts. In jeder Zeile stimmen Vollsimulation und schneller Labordurchlauf in allen 396 Verläufen überein. Für denselben Startwert verwenden 4P und 4Q dieselben Eingaben. Zwischen den Ständen ändern sich alle 396 Verläufe der Hauptmessung.

| Messung | Tore | Tore pro Spiel | Heim / Remis / Gast | Torlos | Strafstösse verwandelt | Team-Saisons über 15 % |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 4P ab 42 | 999 | 2,523 | 155 / 112 / 129 | 39 | 60 von 77 | 1 von 36 |
| 4Q ab 42 | 1 026 | 2,591 | 155 / 99 / 142 | 30 | 68 von 89 | 4 von 36 |
| 4P ab 1042 | 1 011 | 2,553 | 162 / 110 / 124 | 35 | 43 von 70 | 7 von 36 |
| 4Q ab 1042 | 983 | 2,482 | 157 / 94 / 145 | 28 | 94 von 110 | 10 von 36 |

Die Zielspanne von 2,6 bis 3,0 verlangt bei 396 Spielen mindestens 1 030 Tore. In der Hauptmessung fehlen vier, in der Gegenprobe 47. Bei den Strafstössen ergibt die Hauptmessung 76,40 % verwandelte Versuche und die Gegenprobe 85,45 %. Nur die Hauptmessung liegt dabei im Zielbereich von 74 bis 80 %. In der Gegenprobe liegen dafür die Häufigkeit der Strafstösse mit 0,278 und die Fouls pro Team mit 10,024 im Ziel.

Die Gegenprobe enthält elf Überschreitungen in zehn Team-Saisons. Fünf Gruppen mit insgesamt 16 Treffern sind Strafstösse mit der Innenseite. Alle fünf Team-Saisons mit sieben bis dreizehn Toren verletzen die Grenze, ebenso fünf mit mehr Toren. Keine Mannschaft blieb über eine Serie ohne Tor. [Alle 37 Treffer](Tore-Gegenprobe.md) stammen aus 33 Spielen. Die Gegenprobe zählt separat und enthält keine weiteren Taktik- oder Stärkenachweise.

## Was die Änderungen bewirken

| Stand mit denselben 396 Paarungen | Tore | Torlose Partien | Strafstösse | Davon verwandelt | Team-Saisons über 15 % |
| --- | ---: | ---: | ---: | ---: | ---: |
| 4P | 999 | 39 | 77 | 60 | 1 |
| Geänderte Zweikämpfe | 1 006 | 31 | 109 | 88 | 7 |
| Zusätzlich neue Flankenprognose | 1 021 | 31 | 90 | 68 | 4 |
| Verworfene Bewertung von Querbewegungen | 946 | 38 | 79 | 58 | 6 |
| 4Q mit Querbewegung bei der Zielwahl | 1 026 | 30 | 89 | 68 | 4 |

Jede Zeile verwendet die Startwerte 42 bis 437 mit drei vollständigen Hin- und Rückrunden der ersten Schweizer Liga. Die Zeilen zeigen Entwicklungsversuche. Ein einziger geänderter Kontakt kann den weiteren Verlauf der Partie verändern. Deshalb gibt es für die einzelnen Regeln zusätzliche kontrollierte Versuche.

### Dem Gegner ausweichen, wenn er eine Ecke zuläuft

Nach ME-10 und ME-12 darf der Schütze nur sichtbare Bewegungen berücksichtigen. In acht Versuchsreihen stand der Torhüter oder ein Feldspieler zunächst zentral und lief quer zur Schussrichtung. Bei 16 Startwerten je Reihe wählte der Spieler zuvor achtmal, jetzt sechzehnmal die offene Ecke. In den gespiegelten Gegenversuchen ohne Sichtkontakt beeinflusste die verborgene Laufrichtung die Entscheidung nicht. Die Streuung des ausgeführten Schusses bleibt bestehen.

Die erste Fassung berücksichtigte die erwartete Querbewegung schon bei der Wahl zwischen Schuss, Pass und Dribbling. Szene 8 aus dem Halbraum bestand mit 27 von 100 Abschlüssen ab Startwert 42, verfehlte aber mit 114 von 500 ab 2242 das Minimum von 25 %. Deshalb wurde diese Fassung verworfen. In 4Q wird die Querbewegung erst beim Zielen berücksichtigt. Dafür gelten als Modellannahmen eine Schussgeschwindigkeit von 25 m/s und höchstens vier Schritte Vorausschau bis zum ersten möglichen Richtungswechsel. Die Zeit endet, sobald der Ball die Reichweite des Blocks von 270 mm erreicht.

| Szene 8 | 4P | Verworfener Versuch | 4Q | Minimum |
| --- | ---: | ---: | ---: | ---: |
| 100 Versuche ab 42 | 36 | 27 | 36 | 25 |
| 100 Versuche ab 2242 | 41 | 27 | 41 | 25 |
| 500 Versuche ab 2242 | 165 | 114 | 165 | 125 |

Die ersten 100 Versuche ab 2242 sind in der Reihe mit 500 enthalten. Alle 30 Szenen werden jetzt auch in der grossen Reihe bei jedem vollständigen .NET-Test geprüft. Die Eingabedaten und Grenzen bleiben unverändert.

### Wo der Verteidiger den Ball erreichen kann

Für ME-16 und ME-25 prüft die Vorausschau einen ersten Kopfball bis 980 mm Abstand. Bisher rechnete sie mit 800 mm, während die Kontaktprüfung bereits 980 mm erlaubte. Bei 970 mm Abstand plant der Verteidiger den Kontakt im ersten statt im zweiten Schritt. Bei 1 080 mm bleibt es beim zweiten. Er überlässt den Ball nur einem näheren Mitspieler, der auch die erwartete Höhe erreichen kann.

In den 22 Partien von Team 9 aus Serie 2 in 4P gab es 13 erste Kopfabschlüsse nach Ecken. Die 13 Kopfabschlüsse verteilten sich auf zehn Partien, die bis zum Abpfiff nachgespielt wurden. Für die Prüfung der Prognose bekamen beide Berechnungen dieselben 196 Beobachtungen aus 4P. Dabei bleiben Position, Geschwindigkeit, Müdigkeit, Sprintreserve, Fähigkeiten sowie Zeitpunkt und Zustand der letzten Ballsichtung gleich.

- 4Q prognostiziert zwölf Kontakte früher und vier erstmals. In 71 statt 66 Beobachtungen reicht die Zeit rechnerisch bis zum ersten Kopfball. Ein einzelner Spieler kann im selben Angriff mehrfach entscheiden. Der erste berechnete Ballschritt liegt noch im Schritt der Entscheidung.
- Bei den drei beanstandeten Toren mit Startwerten 263 und 295 bleiben es sechs, fünf und vier rechtzeitige Prognosen. Die isolierte Rechnung entscheidet weder über den tatsächlichen Laufweg noch über den Gewinner des Luftduells.
- In den neu ausgespielten 22 Partien von Team 9 in 4Q fallen 21 statt 14 Tore. Das häufigste Muster besteht nun aus drei Kopfballtoren nach Ecken von der Gegenseite. Sein Anteil beträgt 14,29 %. Das zuvor auffällige Eckballmuster kommt noch bei 2 von 21 Toren vor.

### Die sechs Eckballtore von Team 12

In Serie 3 erzielte Team 12 in 4Q sechs seiner 31 Tore mit dem Muster `Corner/direkt/2/schnell/Header`. Zulässig sind bei 31 Toren höchstens vier. Die sechs Tore stammen von drei Spielern. Der Spieler mit der Kennnummer 607 traf dreimal, 608 zweimal und 600 einmal.

| Ecken von Team 12 von der Seite mit Querkoordinate 68 m | 4P | 4Q |
| --- | ---: | ---: |
| Ausgeführt | 35 | 56 |
| Erste Kopfabschlüsse | 6 | 19 |
| Davon in einem Luftduell | 1 | 12 |
| Davon aufs Tor, bezogen auf alle ersten Kopfabschlüsse | 2 | 12 |
| Tore | 0 | 6 |

In den 20 Partien mit ersten Kopfabschlüssen wurden 13 498 Feldspielerpositionen und 1 476 Ballschritte geprüft. Bei jedem der sechs Tore fand ein Luftduell statt. Der nächste gegnerische Feldspieler stand 306 bis 971 mm vom Ball entfernt. Seine Reichhöhe lag jeweils 27 bis 550 mm über der Ballhöhe. Zweimal berührte der Torwart den Ball nach dem Kopfball noch. Beim letzten dieser beiden Treffer prallte der Ball zusätzlich am Pfosten ab.

**Im Debugger nachspielen.** Für den letzten Fall in «Football Legacy → ME-82» eine ganze Partie mit Startwert 402, Heim-ID 12, Gast-ID 6 und Zielschritt 20 373 laden. Es folgen die Ecke bei Schritt 20 453, der Kopfball bei 20 502, die Parade bei 20 512 und der Pfostenkontakt mit Tor bei 20 519. [Alle 19 Tore aus der Hauptmessung](Tore-4Q.md) sind dort mit den jeweiligen Eingaben aufgeführt.

### Zweikämpfe an der Strafraumlinie

Bei ME-24, ME-26 und ME-52 wird die Vorsicht des Verteidigers über die letzten 1,52 m vor der Strafraumgrenze abgestuft. Das entspricht der maximalen Reichweite einer Grätsche. Die Verwarnung beeinflusst den Einsatz und das Risiko auch im Strafraum. Bei weniger als vier Schritten bis zu einem möglichen Zusammenprall steigt das Risiko mit der Annäherungsgeschwindigkeit. Die Übergangszone, der Zeitraum und die Gewichtung sind Modellannahmen. Ob der Schiedsrichter einen Strafstoss gibt, entscheidet weiterhin der Kontaktort einschliesslich der Linie.

| Kontrollversuch mit jeweils 10 000 Zweikämpfen | Fouls in 4P | Fouls in 4Q |
| --- | ---: | ---: |
| Auf der Linie | 133 | 197 |
| 1 mm ausserhalb | 462 | 197 |
| 1,80 m ausserhalb | 462 | 496 |
| Im Strafraum, 400 mm Annäherung pro Schritt, ohne Verwarnung | 197 | 337 |
| Gleiche Bewegung mit Verwarnung | 197 | 192 |

In den ersten drei Zeilen beträgt die Annäherung 280 mm je Schritt. Alle sechs gespiegelten Reihen an der Stirnseite und an beiden Seitenlinien ergeben dieselben Zählungen.

Für beide Stände wurden alle 396 Ligapartien separat nachgespielt. Die Zuordnung zur Zone verwendet den Standort des Verteidigers beim protokollierten Zweikampf. Für jeden Startwert stimmen die Summen der Fouls und Strafstösse mit den Spielberichten überein.

| Standort oder Art | Zweikämpfe 4P | Fouls 4P | Zweikämpfe 4Q | Fouls 4Q |
| --- | ---: | ---: | ---: | ---: |
| Im eigenen Strafraum | 4 141 | 77 | 4 069 | 85 |
| Bis 1,52 m ausserhalb | 958 | 70 | 939 | 42 |
| Weiter entfernt | 98 682 | 7 717 | 98 440 | 7 637 |
| Foul ohne protokollierten Bodenzweikampf | – | 6 | – | 9 |

85 der 89 Strafstösse in 4Q folgen einem Bodenzweikampf. Vier folgen einem anderen Foul. Von 113 Zweikämpfen bereits verwarnter Verteidiger im eigenen Strafraum führte keiner zum Foul. Die kleine Zahl reicht nicht aus, um das Risiko auf null zu schätzen. Im kontrollierten Versuch bleibt es messbar.

## Was noch fehlt

- **Tore und Schüsse.** Von den 1 026 Toren in 4Q stammen 768 aus Strafraumschüssen ohne Strafstoss, 68 aus Strafstössen, 83 aus Abschlüssen ausserhalb ohne direkten Freistoss und 51 aus direkten Freistössen. 56 Treffer haben keinen zugeordneten Schuss. Alle 56 Torlinienübertritte wurden wiedergegeben. Bei 20 dieser Treffer war die letzte Aktion eine Flanke, in 4P waren es acht. Zwei davon fallen in derselben Partie mit Startwert 72, Heim-ID 6 und Gast-ID 12 bei den Schritten 55 928 und 65 070. Für die Wiedergabe jeweils 100 Schritte vorher beginnen.
- **Treffer nach Entfernung.** Die Hauptmessung liefert nur 83 Tore aus 3 744 Distanzabschlüssen ohne direkten Freistoss bei 289,036 erwarteten Toren. Innerhalb des Strafraums ohne Strafstoss sind es 768 bei 655,615 erwarteten Toren. Die mittlere Zahl erwarteter Tore pro Schuss liegt im Ziel. Die Unterschiede nach Entfernung verdienen eine getrennte Prüfung von Schussausführung, Torwartverhalten und Chancenbewertung.
- **Sichtprüfung.** Alle 200 ausgelosten Zielschritte aus 157 unterschiedlichen Spielen wurden technisch erreicht. 0 von 200 wurden durch einen Menschen bewertet. Die beiden Listen auffälliger Tore sind davon getrennt.
- **Freigabe.** Die Grenzüberschreitungen betreffen abgeschlossene Saisons. Weitere Saisons können diese Ergebnisse nicht aufheben. Die Abnahme über mindestens 10 000 Ligapartien je Modus sowie der Gerätevergleich und die Leistungsprüfung auf dem Mac stehen aus. Keine Übernahme nach ME-83 und kein Wechsel in Paket 5 nach ME-07.
