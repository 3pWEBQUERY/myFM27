# 4BP · Was sich auf dem Platz geändert hat

**Die Abnahme bleibt gesperrt. 67 von 73 Prüfzeilen sind erfüllt, fünf verfehlt und eine offen.** Über 10 032 Ligaspiele je Modus gibt es 28 823 Tore. Keine Partie weicht zwischen Voll- und Schnellsimulation ab. 113 von 912 Mannschaftssaisons verfehlen die 15-%-Grenze. Bei 4BC waren es 143, bei [4BN](../Runde-53/README.md) 125. Die Grenzwerte und die Einteilung der Angriffe sind unverändert.

## Was sich messen lässt

| Prüfgrösse | Ziel | 4BC | 4BN | 4BP |
| --- | ---: | ---: | ---: | ---: |
| Tore pro Partie | 2,6–3,0 | 2,885 | 2,858 | 2,873 |
| Unentschieden | 23–27 % | 22,33 % | 22,83 % | 22,61 % |
| Auswärtssiege | 28–33 % | 34,12 % | 33,44 % | 33,78 % |
| Ecken pro Team | 4,5–5,5 | 4,713 | 4,600 | 4,462 |
| Torlose Spiele | 6–9 % | 6,05 % | 5,88 % | 5,92 % |
| Höchster Musteranteil | höchstens 15 % | 37,50 % | 28,57 % | 30,00 % |
| Mannschaftssaisons über 15 % | 0 | 143 | 125 | 113 |

Im Vergleich zu 4BC sinkt der Anteil gleicher Muster bei zwei Toren desselben Teams in derselben Partie von 2,506 auf 1,990 %. In verschiedenen Spielen derselben Saison sinkt er von 2,392 auf 2,027 %. In 85 der 113 auffälligen Mannschaftssaisons entsteht jedes Tor eines überhöhten Musters in einer anderen Partie. Die geringere Wiederholung im Durchschnitt reicht für die Prüfung jedes einzelnen Vereins nicht aus.

Die [einzeln nachgezählten Fälle](Paare.md) zeigen unterschiedliche Effekte. Die Zahl überhöhter Muster nach Ecken mit höchstens einem Pass fällt von 55 auf 14. Zwei weitere Muster entstehen nach Ecken mit zwei bis vier Pässen. Im freien Spiel steigt die Zahl von 81 auf 89. Ein Team kann mehrere überhöhte Muster in derselben Saison haben.

## Warum die Wahl der Technik allein nicht ausreicht

In Saison 17 erzielt Team 2 sechs von 20 Toren durch direkte Strafstösse mit der Innenseite. Fünf davon schiesst Spieler 59, einen Spieler 73. Drei Treffer pro Muster wären zulässig. Das ergibt den höchsten Anteil des Laufs.

In Saison 27 verwandelt Team 3 vier Strafstösse bei nur 13 Saisontoren. Ein Vollspann, eine Innenseite und zwei Schlenzer sind durch [neun vollständige Nachspiele der beiden Fälle](Strafstoesse.md) belegt. Bei 13 Toren ist genau ein Tor je Muster erlaubt. Die drei Fusstechniken können vier direkte Strafstosstore bei unverändertem Aufbau und unveränderter Torzahl deshalb nicht auf vier Muster verteilen. Die Stellung von Torhüter und Schütze, der genaue Einschlagort und die ausführende Person gehören nicht zur Definition von F3. Das ist eine Grenze für diese konkrete Saison, kein Beweis gegen jeden möglichen künftigen Spielverlauf.

[Zielschritte für den höchsten und den ersten Fall](Voll.md) · [Weitere rechnerische Grenzen](Grenzen.md)

## Änderungen seit 4BC

- [4BM](../Runde-52/README.md) setzt ME-19 für eigene Pässe, den Abspielzeitpunkt, die Wahl der Torecke, Eckbälle und Strafstösse um. Die Erinnerung gilt innerhalb der Partie und wertet weder Tore noch die Statistik des Labors aus.
- [4BN](../Runde-53/README.md) berücksichtigt den aufgerückten Flügelspieler und den mitrollenden Ball bei einer offenen Torecke.
- [4BO](../Runde-54/README.md) prüft die Vorwärtsrichtung am berechneten Annahmepunkt des jeweiligen Zuspiels.
- In 4BP kann der Passgeber einen flach wegrollenden Ball erst wieder kontrollieren, wenn er ihn einholt oder dieser im Fussraum liegt. Bei einem unbehelligten Distanzschuss aus dem eigenen Dribbling nach einem Schulterblick kann der Angreifer den Ball bis zum nächsten Blick vorlegen. Die weitere Flugbahn bleibt offen. Der Gegner kann die Vorlage abfangen.

Die [zusätzliche Kontrolle](Blick.md) vergleicht die festgelegten zwölf Partien von 4BO und 4BP. Die Zahl der Selbstannahmen frei wegrollender Zuspiele ausserhalb von 320 mm fällt von 227 auf null. Bei Abschlüssen nach eigenem Dribbling aus mehr als 13,5 m bleibt die Sicht auf beide Torecken in 11 von 82 Fällen verdeckt, zuvor in 31 von 70. Alle elf Fälle betreffen einen späten Rückstand oder einen nahenden Gegner. Der [Vergleich mit 4BC](Aktionen.md) zeigt auch Nachteile. Die Wiederholung derselben Abschlusstechnik und Zielseite steigt in diesen zwölf Partien von 18,01 auf 21,90 %.

## Im Labor nachspielen

Die [erste Saison](Saisonvergleich.md) und die [ersten drei Saisons](Drei.md) gehören zu den 76 vollständigen Saisons. Sie werden nicht doppelt gezählt. Auch die 500 Stärkespiele und die Experimente zählen getrennt. Die [acht auffälligen Tore der ersten Saison](Beispiele.md) sind über ihre Startwerte und Zielschritte im Unity-Editor erreichbar.

Ein Beispiel ist Startwert 131 mit Heim-ID 9, Gast-ID 10 und Zielschritt 85113. Spieler 448 schiesst in Schritt 85233 und trifft in Schritt 85244. Im selben Rechenschritt ersetzt ihn 447. Der Export der Beispiele ermittelt den Torschützen deshalb aus der Besetzung unmittelbar vor dem Übertritt und verifiziert zusätzlich den Wechsel im Spielprotokoll. Der erste Exportversuch brach an dieser Stelle ab. Die Simulation und ihre Prüfsummen blieben gleich.

## Prüfumfang

Code `ec56e04d297e9d9eaa993cf15825baef456b631c`. 2 344 von 2 344 .NET-Tests bestehen im Projekt, beim Commit und in der entpackten Projektkopie. Die statische Prüfung von 235 Unity-Dateien ist ohne Befund. Die Referenz mit Startwert 42, Heim 1 und Gast 2 endet 5:0 nach 112 320 Schritten und 32 021 identischen Ereignissen. Die zugehörige SHA-256-Kennung lautet `9B7EADDA2F2B9DD9F50CEF91ACBCD353438FE6756973CBFC4E8289B8DAE3FEC3`.

Die 30 Szenenreihen mit je 100 Startwerten, alle 51 Attributreihen und alle neun Anweisungen erfüllen ihre Vorgaben. Die höchste Siegquote in der Suche über 27 Taktiken liegt bei 55 von 100 Spielen. Die drei Pressingprüfungen über 100 Paare sind erfüllt. Im Vergleich zu 4BC unterscheiden sich die Verläufe aller 10 032 Ligapartien. Paarungen, Startwerte und Spieldaten sind gleich geblieben.

Die 200 Stichproben aus 196 Partien enthalten 32 200 Zustände. Sämtliche persönlichen Bewertungen stehen aus. Die Linux-Umgebung liefert keine Aussage zum Unity-Editor auf Apple Silicon. ME-07 und ME-83 bleiben aktiv. Paket 5 und die Karriere sind nicht freigegeben.

[Vollständige Prüftabelle](Labor.md) · [Unabhängige Nachzählung](Kontrolle.md) · [Grenzen in den ersten drei Saisons](Grenzen-Drei.md) · [Verbindliches Prüfverfahren](../../MESSPROTOKOLL-E1.md)
