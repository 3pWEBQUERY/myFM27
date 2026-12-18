# Paket 4 · Runde 43 · Strafstösse, Ecken und Schusswahl

[4AT](Basis.md) · [4AU](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Standards](Standards.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**4AU erfüllt 63 von 73 Kriterien in der Hauptreihe. 4AT erfüllte 65.** Der Torwart bewegt sich bei einem Strafstoss deutlich früher zur Seite. Weniger Mannschaften wiederholen dasselbe Tormuster zu oft. Die Hauptreihe unterschreitet neu die Grenzen für die Strafstosshäufigkeit und den Toranteil in der zweiten Halbzeit. Der vollständige Abnahmelauf und die persönliche Sichtung stehen aus. ME-07 und ME-83 sperren die Übernahme.

## Direkt im Labor nachspielen

«Ganze Partie» wählen, Startwert, Heim- und Gast-ID sowie Zielschritt eintragen. «Neu starten» hält die Simulation am Zielschritt an. «Abspielen» lässt sie weiterlaufen. Die vier aufgezeichneten Vergleiche im separaten Prüfarchiv lassen sich in `Match-Labor-4AU.html` auch ohne Unity abspielen.

| Startwert | Heim | Gast | Zielschritt | Beobachtung |
| ---: | ---: | ---: | ---: | --- |
| 275 | 11 | 1 | 7547 | Parade statt Tor |
| 1278 | 5 | 9 | 4271 | Strafstoss mit anderer Schussart |
| 411 | 4 | 10 | 12117 | Schlenzer vom Punkt |
| 44 | 3 | 10 | 75425 | Ecke und Annahme am Boden |
| 56 | 5 | 1 | 13662 | Vollspann aus dem offenen Spiel |
| 1159 | 6 | 1 | 40877 | Parade und Nachschuss durch einen Mitspieler |

**Startwert 275.** Die aufgezeichneten Spielzustände und Ereignisse stimmen bis Schritt 7626 überein. Heim Nr. 10 schiesst in Schritt 7627 mit der Innenseite. In 4AU liegt sein Ziel 1,900 m seitlich der Tormitte, in 4AT waren es 1,828 m. Der Gasttorwart beginnt bei 7634 mit der Seitwärtsbewegung. Bei 7637 hat er sich um 150 mm auf der Linie verschoben und wehrt ab. In 4AT war er im selben Schritt 800 mm vor der Linie, aber nur 18 mm seitlich versetzt. Der Ball ging ins Tor. Die ganze Partie endet in 4AU 2:1, in 4AT 3:2. Auch die Schussbahn unterscheidet sich.

**Startwert 44.** Bei identischem Verlauf bis Schritt 75504 führt Heim Nr. 25 die Ecke aus. Der seitliche Abstand des Ziels zur Spur von Nr. 9 sinkt von 4,386 auf 1,114 m. In beiden Varianten erreicht Nr. 11 die Flanke nach 2,50 Sekunden in Schritt 75555. In 4AT köpft er den Ball auf 1,20 m Höhe ins Tor. In 4AU nimmt er am Boden an. Gast Nr. 23 erobert in Schritt 75603 den Ball und klärt bei 75609. Das Spiel endet 2:3 nach 3:1 in 4AT.

**Startwert 56.** Gast Nr. 11 schiesst in Schritt 13742 beim ersten abweichenden Spielzustand mit dem Vollspann, zuvor mit der Innenseite. Beide Schüsse führen zum Abstoss. Der [Vergleich von 24 Paarungen](Paarungen.md) zeigt die erste Abweichung und den zugehörigen Einstieg.

### Startwert 42 · Heim 12 gegen Gast 1

Das Ligaspiel endet 0:2. Die beiden Tore der Gäste bleiben gegenüber 4AT gleich. Erst die Ecke in Schritt 84133 unterscheidet die Verläufe. Wer bei 84053 einsteigt, sieht vier Sekunden später die geänderte Hereingabe. In 4AT fiel nach dieser Ecke der Anschlusstreffer und später noch der Ausgleich zum 2:2.

| Spielstand | Zielschritt | Abschluss | Tor | Schütze | Schussart |
| --- | ---: | ---: | ---: | --- | --- |
| 0:1 | 30823 | 30903 | 30908 | Gast Nr. 10 | Innenseite |
| 0:2 | 37066 | 37146 | 37151 | Gast Nr. 10 | Innenseite |

### Startwert 42 · Heim 1 gegen Gast 2

Dies ist die technische Referenz. Die erste Abweichung liegt bei der Ecke in Schritt 2266. Das Spiel endet 4:0 nach 2:0 in 4AT.

| Spielstand | Zielschritt | Abschluss | Tor | Schütze | Schussart |
| --- | ---: | ---: | ---: | --- | --- |
| 1:0 | 2470 | 2550 | 2551 | Heim Nr. 10 | Innenseite |
| 2:0 | 13349 | 13429 | 13440 | Heim Nr. 11 | Innenseite |
| 3:0 | 85458 | 85538 | 85545 | Heim Nr. 25 | Innenseite |
| 4:0 | 101292 | 101372 | 101388 | Heim Nr. 9 | Kopfball |

## Torwart und Schütze am Strafstosspunkt

**ME-40, ME-41 und ME-52.** Bisher blieb der Torwart im Elfmeterschiessen an seinem Platz. Im laufenden Spiel lief er oft vorwärts, während die erneute Beobachtung zu spät kam. Jetzt beginnen beide Spielformen mit einer eigenen Sichtung nach dem Schuss. Die bestehende Reaktionszeit aus Wahrnehmung, Müdigkeit und Reflexen bestimmt den frühesten Abdruck. Sobald der Torwart den Ball wieder sieht, schätzt er den Schnittpunkt anhand der gerade beobachteten Geschwindigkeit. Er kennt das Ziel des Schützen nicht. Diese Schätzung ist geradlinig. Für die Parade gilt der tatsächliche Flug mit Effet, Reibung und Abprallern. Die Bewegung im Elfmeterschiessen bleibt ausserhalb der Laufleistung und Belastung der Partie.

![Erster seitlicher Schritt des Torwarts](Fussarbeit.svg)

Vor dem Eintreffen des Balls bleibt dem Torwart bei 67 von 84 auswertbaren Schüssen der Hauptreihe mindestens ein Schritt nach dem seitlichen Antritt. In 4AT waren es 5 von 96. Die Gegenprobe ergibt 99 von 120 gegenüber 6 von 100. [Die Auswertung der Standards](Standards.md) trennt die Bewegung des Körpers von der Reichweite bei einer Parade. Beim Seitenwechsel in Startwert 1218 ist die Position nach dem Tor bereits diejenige für den Wiederanpfiff. Dieser Treffer zählt zur Verwertung, für die Bewegung ist er in beiden Versionen nicht auswertbar.

**ME-32 und ME-50.** Vom angestrebten seitlichen Zielabstand von 1,20 bis 3,20 m zieht der Schütze ein Drittel der aus seinem Strafstosswert abgeleiteten Grundstreuung auf elf Meter ab. Das ist eine Modellannahme. Die Streuung beim Kontakt und die Schusswahl bleiben davon getrennt. Vollspann wird öfter für zentralere Ziele gewählt. Alle 58 Vollspannschüsse der beiden Ligareihen gehen aufs Tor, 29 treffen. Bei Schüssen mit der Innenseite treffen 95 von 121. Die Schussarten werden unter unterschiedlichen Bedingungen eingesetzt.

In der Liga treffen 66 von 90 Schützen in der Hauptreihe und 91 von 128 in der Gegenprobe. Beide Quoten liegen unter 74 %. In der Gegenprobe entsteht ein weiteres Standardtor aus einem Nachschuss. Bei Startwert 1159 hält der Torwart in Schritt 40965. Ein Mitspieler des Schützen trifft in Schritt 41082. Dieser Treffer erhöht die Standardtore, die direkte Verwertung bleibt bei 91.

### Gleiche Ausgangslagen für zwölf Teams

Die [Zusatzprobe mit 13 200 Strafstössen je Fassung](Serientest.md) ergibt 79,12 % in 4AT und 75,76 % in 4AU. Für die 132 möglichen Paarungen treten je 100 Mal die besten Strafstossschützen nach Attribut aus der Startelf an. Die Spielsituation stammt aus Szene 23. Die Ligapartien enthalten auch andere Spieler, Müdigkeit und wechselnde Spielsituationen.

Bei der zusätzlichen Prüfung mit gleichen Ballimpulsen aus 4AU lässt die neue Abwehr 621 Tore weniger zu. Bei identischer Abwehr in 4AU führen die neuen statt der alten Schussimpulse zu 197 Treffern mehr. Diese Versuche dienen der Ursachenanalyse. Sie zählen ausschliesslich im [separaten Bericht](Serientest.md).

## Ecken und freie Abschlüsse

**ME-33 und ME-50.** Wenn der Schütze selbst einen Platz im Strafraum freilässt, kann seine vorgesehene Spur unbesetzt sein. Die Ausführung berücksichtigt sichtbare aktive Mitspieler im Strafraum. Der seitliche Vorhalt wird dann an der nächsten besetzten Spurgrenze gespiegelt und beim Mitspieler begrenzt. Ohne sichtbaren Abnehmer bleibt das ursprüngliche Ziel erhalten. Eine freie Anspielbahn oder ein gewonnener Luftzweikampf ist damit nicht gesichert.

Die [2 376 Eckballpaare](Eckprobe.md) haben dieselbe Vorbereitung. Bei den 792 veränderten Zielen sinkt der mittlere Querabstand zum nächsten Mitspieler von 4,239 auf 1,261 m. Dabei erreichen 194 statt 200 Flanken einen Mitspieler. Die Zahl der Kopfballabschlüsse sinkt von 125 auf 114. 19 statt 17 Tore sind angesichts der kleinen Zahl kein verlässlicher Beleg für eine höhere Verwertung.

**ME-10 und ME-32.** Im offenen Spiel zählt bei gleichzeitiger Sichtung von Ball und Torwart auch dessen beobachtete Längsbewegung über vier Schritte. Sie ändert die geschätzte Flugzeit und den Schnittpunkt der Schussbahn. Die Schätzung endet an der Torlinie. Bei den 61 getesteten Querabständen wählt der Schütze bei herauslaufendem, stehendem und zurückweichendem Torwart 40, 44 und 48 Mal Vollspann. Zuvor waren es jeweils 44.

## Ligavergleich

Die erste Schweizer Liga umfasst zwölf Vereine. Jede Reihe besteht aus drei vollständigen Saisons. 4AT (`baa807b`) und 4AU (`9dec2cd`) verwenden pro Paarung identische Eingaben und dieselben Daten. Die Gegenprobe ab 1042 bleibt von der Hauptreihe getrennt.

| Messgrösse | 4AT ab 42 | 4AU ab 42 | 4AT ab 1042 | 4AU ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 171 / 83 / 142 | 170 / 87 / 139 | 174 / 86 / 136 | 170 / 87 / 139 |
| Tore | 1042 | 1030 | 1007 | 1009 |
| Tore je Spiel | 2,631 | 2,601 | 2,543 | 2,548 |
| Torlose Spiele | 25 | 28 | 22 | 31 |
| Schüsse je Mannschaft | 11,668 | 11,870 | 11,956 | 12,033 |
| Schüsse aufs Tor | 33,31 % | 33,04 % | 33,49 % | 33,53 % |
| Passquote | 79,55 % | 79,54 % | 79,46 % | 79,50 % |
| Fouls je Mannschaft | 10,152 | 10,106 | 10,105 | 10,071 |
| Ecken je Mannschaft | 4,231 | 4,297 | 4,442 | 4,439 |
| Tore nach Standards | 250 | 220 | 214 | 235 |
| Anteil nach Standards | 23,99 % | 21,36 % | 21,25 % | 23,29 % |
| Kopfballanteil | 16,89 % | 16,80 % | 16,98 % | 14,67 % |
| Verwandelte / geschossene Strafstösse | 82 / 102 | 66 / 90 | 75 / 107 | 91 / 128 |
| Team-Saisons über 15 % von je 36 | 7 | 5 | 9 | 8 |
| Gruppen über 15 % / Tore daraus | 8 / 31 | 5 / 15 | 9 / 33 | 14 / 43 |
| Höchster Anteil | 6 von 26 (23,08 %) | 2 von 9 (22,22 %) | 5 von 24 (20,83 %) | 3 von 12 (25,00 %) |

Ab Startwert 42 ändern sich gegenüber 4AT 319 von 396 Spielverläufen und 252 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AT 323 von 396 Spielverläufen und 253 Endresultate.

In 4AU sind die Verläufe von Voll- und Schnelllauf bei allen 792 Ligapartien identisch. Gegenüber 4AT ändern sich 642 Verläufe und 505 Endresultate. Die Verteilung von Siegen und Remis ist in beiden 4AU-Reihen zufällig gleich, die Spiele unterscheiden sich. Die Gegenprobe verfehlt mit 2,548 Toren je Spiel zusätzlich den unteren Grenzwert. Sie liegt bei den Strafstössen je Spiel und den Toren in der zweiten Hälfte im Zielbereich.

### Wiederkehrende Tormuster

![Häufigstes Tormuster je Mannschaft und Saison](Tormuster.svg)

13 von 72 Mannschaftssaisons überschreiten die Grenze von 15 %, in 4AT waren es 16. Elf zuvor auffällige Mannschaftssaisons halten die Grenze neu ein, acht überschreiten sie neu und fünf bleiben darüber. Die Höchstwerte steigen in der Gegenprobe auf 25 %. Die [15 Tore der Hauptreihe](Tore-4AU.md) und [43 Tore der Gegenprobe](Tore-Gegenprobe.md) lassen sich im Editor nachspielen. Alle fünf auffälligen Gruppen der Hauptreihe betreffen die Innenseite. Die [Auswertung nach Aufbau und Schussart](Torgruppen.md) trennt die Wiederholung der Spielzüge von der Art des Abschlusses. Die 15-Prozent-Grenze gilt für jede Mannschaft und Saison separat.

## Tests, Freigabe und offene Arbeit

- Auf 4AT scheiterten 17 von 21 neuen Fällen zu Strafstössen, 22 von 26 zu Ecken und 12 von 14 zur Schusswahl. 4AU besteht alle 61. Der Prüfbau, der Git-Prüflauf und die Prüfung des entpackten Projekts bestanden jeweils mit 2 075 .NET-Tests unter Linux. Die statische Unity-Prüfung erfasste 233 Dateien. Die Mac-Prüfung für 4AU steht aus.
- **ME-80, ME-81 und ME-83.** Zusätzlich zur Liga wurden 500 Stärkepartien, 100 Pressingpaare, 51 Attribute, neun Anweisungen und 27 Taktiken mit je 100 Partien geprüft. Die höchste Siegquote beträgt 47 %. Alle 30 Szenen bestehen ab 42, 1042 und 2242. Die 500 Versuche ab 2242 umfassen die ersten 100 der Kontrollgruppe.
- **ME-82.** Bei der technischen Wiedergabe der 200 ausgewählten Szenen aus 157 verschiedenen Partien mit 401 Toren weicht kein Verlauf ab. Die persönliche Sichtung bleibt offen. Die Offline-Übersicht enthält die beiden Messreihen und vier Vergleiche.
- **ME-07.** Verfehlt sind die Mindestzahl an Spielen, Unentschieden, Auswärtssiege, Ecken, Strafstosshäufigkeit, Anteil der Tore nach der Pause, Standardtore, Strafstossverwertung und Tormuster. Der vollständige Lauf über mindestens 10 000 Partien und die Sichtprüfung stehen aus.
- **4AV.** Die Eckballbeispiele zeigen, dass grössere Nähe zum Mitspieler allein nicht genügt. Als Nächstes die Flugzeit bis zur besetzten Zone, Laufwege, Deckung und erreichbare Kopfballhöhe gemeinsam untersuchen. Schüsse nach kurzen und direkten Angriffen sowie die Entstehung der Ecken separat prüfen. Keine Quoten vorgeben und keine Grenzwerte ändern.

### Auszug aus den Originalprotokollen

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
