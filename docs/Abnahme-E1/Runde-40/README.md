# Paket 4 · Runde 40 · Ballannahme und Kontrollblick

[4AQ](Basis.md) · [4AR](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**4AR erfüllt 63 von 73 Kriterien der Hauptreihe, 4AQ erfüllte 64. Die Karriere bleibt gesperrt.** In beiden Ligareihen überschreiten weniger Teams die Grenze für wiederkehrende Tormuster. In der Hauptreihe treffen Remis und torlose Partien jetzt die Vorgaben. Die Heimsiege und beide Werte für Strafstösse verfehlen sie neu.

## Eine Spielsituation im Match-Labor nachspielen

Im Unity-Editor unter «Football Legacy → ME-82» die Ausgangslage «Ganze Partie» wählen. **Startwert 53, Heim-ID 8, Gast-ID 7, Zielschritt 185** eintragen und «Neu starten» wählen. Heim Nr. 8 auswählen, das Sichtfeld einschalten und mit «Einzelschritt» vorgehen. Im separaten Prüfarchiv lässt sich die Aufzeichnung `Blick-4AR.html` auch offline öffnen.

| Schritt | Beobachtung |
| ---: | --- |
| 184 | Heim Nr. 8 sieht Gast Nr. 10 vor dem geplanten Zuspiel zum letzten Mal. |
| 197 | In 4AQ fängt Gast Nr. 10 das Zuspiel ab. In 4AR erinnert sich Heim Nr. 8 an den Laufweg und hält den Ball. |
| 199 | Heim Nr. 8 blickt in die geplante Passrichtung und sieht Gast Nr. 10 wieder. |
| 206 | Gast Nr. 10 gewinnt den Zweikampf. Der Besitzwechsel erfolgt 0,45 Sekunden später als in 4AQ. |

Der Kontrollblick verhindert in dieser Szene das abgefangene Zuspiel. Der Gegner gewinnt den Ball trotzdem. Die [ersten 24 Paarungen](Annahme.md) zeigen zwei zurückgezogene Zuspiele und 22 Unterschiede bei der ersten Ballmitnahme. Bei 15 dieser 22 Kontakte hatte der Spieler den Ball gerade erobert. In 19 Fällen behält er ihn in beiden Versionen vier Schritte lang. Danach ist der Abstand zum nächsten Gegner in zwölf Fällen grösser und in sieben kleiner.

## Was sich in der Simulation ändert

- **ME-10 bis ME-12.** Bei einem Ziel ausserhalb des Sichtfelds berücksichtigt der Ballführende den zuletzt beobachteten Lauf eines verdeckten Gegners. Die Beobachtung bleibt höchstens 14 Schritte gültig. Der Spieler rechnet die Bewegung höchstens drei Schritte plus Antizipation weiter. Die vermutete Gefahr muss auf den ersten 2,5 m der Passbahn und weniger als 1,12 m seitlich davon liegen. Eine inzwischen einsehbare freie Stelle widerlegt die frühere Beobachtung.
- Bei Gefahr wartet der Spieler mit dem Abspiel. Beim nächsten fälligen Blick prüft er die geplante Richtung, sofern er noch am Ball ist. Ein Unterbruch löscht die Absicht. Ein zweiter sichtbarer Gegner darf das Ergebnis dieser Prüfung nicht von der Reihenfolge der Spieler abhängig machen.
- **ME-21, ME-22 und ME-24.** Beim ersten Kontakt schätzt der Spieler die Bewegung des Balls relativ zum eigenen Lauf über vier Schritte. Bewegt sich der Ball bereits vom Gegner weg, braucht er weniger Schub. Rollt er zum Gegner, kann der Empfänger stärker abbremsen. Es gelten die bisherigen Grenzen für Ballkontrolle und die unveränderte Torlinienprüfung.

## Rückpässe im Angriffsdrittel

| Beobachtung | 4AQ ab 42 | 4AR ab 42 | 4AQ ab 1042 | 4AR ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Rückpässe in den Fuss oder Lauf | 17 482 | 17 669 | 17 795 | 17 738 |
| Vorgesehener Mitspieler erreicht | 81,27 % | 81,88 % | 81,76 % | 81,77 % |
| Vorgesehener Mitspieler erreicht bei weniger als 2,5 m Gegnerabstand | 52,04 % | 50,75 % | 49,85 % | 48,89 % |
| Gegnerischer Ballgewinn nach Annahme | 14,00 % | 14,30 % | 13,95 % | 14,05 % |
| Dasselbe bei weniger als 2,5 m Gegnerabstand | 26,15 % | 25,49 % | 26,16 % | 24,86 % |
| Dasselbe bei mindestens 2,5 m Gegnerabstand | 13,68 % | 14,03 % | 13,64 % | 13,79 % |

In beiden Reihen kommt bei engem Gegnerabstand ein kleinerer Anteil der Pässe beim vorgesehenen Empfänger an. Bei den Pässen dieser Gruppe, die ein Mitspieler annimmt, erobert der Gegner den Ball anschliessend etwas seltener. Über alle Abstände hinweg steigt der Anteil gegnerischer Ballgewinne nach der Annahme leicht.

Der Abstand zum Zielpunkt wird bei der Abgabe gemessen. Die nächste protokollierte Aktion muss innerhalb von zehn Sekunden ab der Abgabe erfolgen. Die [Auswertung der Rückpässe](LigaPass.md) enthält die Bezugsgrössen und die Messregeln. Alle 792 neuen Wiederholungen stimmen mit ihren Laborprüfsummen überein. Die Daten des Vorgängers wurden unverändert übernommen. Weil sich die Verläufe der beiden Versionen bei jeder Paarung unterscheiden, erlauben die Häufigkeiten allein keinen Rückschluss auf eine einzelne Ursache.

## Ligavergleich · Kapitel 11.9 und 27

| Messgrösse | 4AQ ab 42 | 4AR ab 42 | 4AQ ab 1042 | 4AR ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 173 / 89 / 134 | 165 / 94 / 137 | 160 / 103 / 133 | 168 / 97 / 131 |
| Tore | 1080 | 1145 | 1138 | 1170 |
| Tore je Spiel | 2,727 | 2,891 | 2,874 | 2,955 |
| Torlose Spiele | 19 | 24 | 30 | 27 |
| Schüsse je Mannschaft | 11,699 | 12,003 | 11,907 | 11,822 |
| Schüsse aufs Tor | 32,84 % | 33,49 % | 34,10 % | 33,72 % |
| Passquote | 79,49 % | 79,55 % | 79,35 % | 79,46 % |
| Fouls je Mannschaft | 9,725 | 9,989 | 9,949 | 9,899 |
| Ecken je Mannschaft | 4,109 | 4,170 | 4,331 | 4,135 |
| Tore nach Standards | 252 | 234 | 264 | 265 |
| Anteil nach Standards | 23,33 % | 20,44 % | 23,20 % | 22,65 % |
| Kopfballanteil | 17,78 % | 14,76 % | 19,07 % | 15,56 % |
| Verwandelte / geschossene Strafstösse | 83 / 108 | 77 / 94 | 82 / 104 | 96 / 122 |
| Team-Saisons über 15 % von je 36 | 8 | 5 | 9 | 5 |
| Gruppen über 15 % / Tore daraus | 13 / 56 | 5 / 17 | 9 / 38 | 8 / 26 |
| Höchster Anteil | 4 von 13 (30,77 %) | 2 von 8 (25,00 %) | 4 von 18 (22,22 %) | 4 von 21 (19,05 %) |

Ab Startwert 42 ändern sich gegenüber 4AQ 396 von 396 Spielverläufen und 368 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AQ 396 von 396 Spielverläufen und 368 Endresultate.

Die Hauptreihe verfehlt die Heimsiegquote mit 41,67 % und die Auswärtssiegquote mit 34,60 %. Die 9,988636 Fouls je Mannschaft liegen unter zehn. Dazu kommen 4,17 Ecken je Team, 0,237 Strafstösse je Partie, 77 Treffer aus 94 Strafstössen und 20,44 % Standardtore. In der Gegenprobe bleiben Fouls, Ecken und Standardtore ebenfalls unter der Vorgabe. Die Grenzwerte und das Messverfahren sind unverändert.

![Häufigstes Tormuster und alle Treffer für jede der 72 Mannschaftssaisons](Tormuster.svg)

Von 72 Mannschaftssaisons liegen 47 in beiden Versionen im Zielbereich. 15 erreichen ihn neu, acht verfehlen ihn neu und zwei bleiben über 15 %. In der Hauptreihe trifft Team 2 bei direkten Freistössen mit dem Vollspann. In der zweiten Saison entstehen so zwei von acht Toren, in der dritten drei von zwölf. Beide Anteile liegen bei 25 %.

Die [17 Treffer ab 42](Tore-4AR.md) und [26 Treffer ab 1042](Tore-Gegenprobe.md) sind mit Zielschritten dokumentiert. Die [Gruppenauswertung](Torgruppen.md) untersucht den Einfluss der Schussart. Weitere Partien ändern die Überschreitung einer abgeschlossenen Saison nicht. Die beiden Entwicklungsreihen ersetzen den Abnahmelauf über mindestens 10 000 Ligapartien nicht.

## Sechs Tore der Mac-Referenz im Labor ansehen

«Ganze Partie» mit **Startwert 42, Heim-ID 1 und Gast-ID 2** wählen. Den gewünschten Zielschritt aus der Tabelle eingeben, «Neu starten» und dann «Abspielen» drücken. Jeder Einstieg liegt vier Sekunden vor dem Abschluss. In der ersten Ligapartie mit Startwert 42 spielen dagegen Heim 12 und Gast 1.

| Stand | Zielschritt | Abschluss | Torlinie überquert | Heim-Nr. | Abschlussart |
| --- | ---: | ---: | ---: | ---: | --- |
| 1:0 | 1683 | 1763 | 1773 | 10 | Vollspann aus dem Spiel |
| 2:0 | 10986 | 11066 | 11071 | 11 | Innenseite aus dem Spiel |
| 3:0 | 52933 | 53013 | 53020 | 10 | Innenseite nach Einwurf |
| 4:0 | 70682 | 70762 | 70771 | 10 | Innenseite nach Einwurf |
| 5:0 | 98437 | 98517 | 98529 | 25 | Innenseite aus dem Spiel |
| 6:0 | 111784 | 111864 | 111878 | 21 | Kopfball nach Ecke |

Voll- und Schnelllauf ergeben dasselbe 6:0 mit 112 880 Schritten, 32 640 Ereignissen und identischem Verlauf. Jeder Treffer wurde dem zugehörigen Schuss und einem vollständigen Übertritt über die Torlinie zugeordnet. Das 6:0 gilt für diese einzelne Referenzpartie.

## Tests und Nachweise

- Auf 4AQ scheiterten 15 von 23 neuen Prüfungen. Im ersten Entwurf schaute der Spieler in einem Fall nach der Körperdrehung auf die falsche Seite. In der erweiterten Reihe scheiterten zwei Fälle mit gleichzeitig sichtbaren und verdeckten Gegnern. Die erste Messung wurde verworfen. Nach der Korrektur bestehen alle 39 gezielten Prüfungen.
- Im Projekt, beim Commit und im entpackten Archiv bestehen je 1 906 .NET-Tests unter Linux x64. Mit der ursprünglichen Git-Versionsangabe ist der Neubau der Simulation bytegleich. Die statische Unity-Prüfung für 6000.7.0f1 erfasste 233 Dateien ohne Fehler, Warnungen oder ungeprüfte Dateien.
- **ME-80, ME-81 und ME-83.** Voll- und Schnelllauf stimmen in beiden Ligareihen überein. Alle 30 Szenen bestehen bei je 100 Versuchen ab 42, 1042 und 2242 sowie bei 500 ab 2242. Die letzten 500 enthalten die ersten 100 ab 2242. Hinzu kommen 500 Stärkespiele, 100 Pressingpaare, 51 Attribute, neun Anweisungen und 27 Taktiken mit je 100 Partien. Der höchste Wert liegt bei 53 Siegen aus 100 Spielen.
- **ME-82.** Alle 200 Zielschritte aus 157 verschiedenen Partien mit 459 Toren wurden technisch reproduziert. Die persönliche Sichtung bleibt offen. Der interaktive Vergleich zeigt je Version 86 Schritte in Partie 53 und wurde bei neun Fensterbreiten geprüft.
- **QS-02.** Für 4AQ bestätigte der Mac 1 867 .NET- und zehn Unity-Tests in 81 Sekunden. In 4AR bestanden auf dem Mac alle 1 906 .NET-Tests und zehn Unity-EditMode-Tests in 66 Sekunden. Die Prüfsummen für Standardwelt und Referenzpartie stimmen mit den Linux-Ergebnissen überein. Die Befehle für den Mac sind in der Projektanleitung aufgeführt. Unter Linux wurden die Startargumente und die Konsolentests geprüft.

## Nächste Prüfung

Die Häufigkeit und Ausführung der Standards getrennt prüfen. Bei den direkten Freistössen von Team 2 die Ausgangslage, die Entscheidung für den Schuss und die Torwartreaktion vergleichen. Zusätzlich untersuchen, welche Situationen vor fehlenden Ecken und Strafstössen auftreten. ME-07 und ME-83 bleiben bindend.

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
