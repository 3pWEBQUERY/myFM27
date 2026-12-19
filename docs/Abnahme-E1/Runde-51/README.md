# 4BC · Abnahme der Match-Engine und Versuche bis 4BL

**Die Abnahme ist gesperrt.** Der vollständige Vergleich zwischen 4AW und 4BC umfasst je 10 032 Ligapartien in jedem Modus. 4BD bis 4BL sind getrennte Entwicklungsversuche. Keiner darf gemäss ME-07 und ME-83 in den freigegebenen Stand übernommen werden. Paket 5 bleibt offen.

## Was sich gegenüber 4AW geändert hat

| Stand | Geprüfte Änderung | .NET-Tests bestanden |
| --- | --- | ---: |
| [4AY](../Runde-47/README.md) | Ein bedrängter Verteidiger kann einen beobachteten flachen Pass im eigenen Strafraum beim ersten Kontakt klären. | 2 145 |
| [4AZ](../Runde-48/README.md) | Freistossort, Mindestabstände im Strafraum und Wahl der Anspielstation vor der Mauer | 2 193 |
| [4BA](../Runde-49/README.md) | Die Besetzung nach dem Formationswechsel bestimmt die Position für die Einwechslung. | 2 199 |
| [4BB](../Runde-50/README.md) | Eigentore nach Standards sowie Seite und Ausgangsdrittel in vorbereiteten Szenen | 2 220 |
| 4BC | Spezialisten für Ecken, Strafstösse und direkte Freistösse in Schussdistanz | 2 234 |

4AX war ein verworfener Versuch und gehört nicht zu dieser Reihe. Der [Vergleich der ersten drei Saisons und beider Vollmessungen](Reihen.md) verwendet dieselben Paarungen und dieselben Startwerte. Die Laborwahl eines Spezialisten in 4BC wurde für alle zwölf Mannschaften getrennt geprüft. Bei 96 vorgegebenen Situationen stimmen Ausführung und Erreichbarkeit mit der vorab festgelegten Erwartung überein. Gegenüber 4BA wechseln 68 Schützen. In 66 Fällen hat der neue Schütze den höheren Wert für den Standard.

## Freigabe nach Kapitel 11.9 und 27

Die [vollständige Messung](Messung.md) enthält alle 73 Prüfzeilen. Der [Build-Vergleich](Vergleich.md) und die [unabhängige Kontrolle der Ligadaten](Kontrolle.md) ergänzen den Bericht. Die Wertung erfolgt ohne Rundung.

| Kennzahl | Ziel | 4AW | 4BC |
| --- | ---: | ---: | ---: |
| Tore je Partie | 2,6–3,0 | 2,735 | 2,885 |
| Unentschieden | 23–27 % | 23,11 % | 22,33 % |
| Auswärtssiege | 28–33 % | 33,24 % | 34,12 % |
| Standardtore einschliesslich Strafstösse | 25–32 % | 23,58 % | 26,10 % |
| Verwandelte Strafstösse | 74–80 % | 77,40 % | 78,84 % |
| Mannschaftssaisons über der Mustergrenze | 0 von 912 | 185 | 143 |
| Höchster Anteil | höchstens 15 % | 36,36 % | 37,50 % |

**69 von 73 Prüfzeilen sind erfüllt.** Drei sind verfehlt, die Sichtprüfung ist offen. In allen 10 032 Ligapartien stimmen beide Modi überein. Die 500 zusätzlichen Stärkespiele werden separat gewertet. Alle 30 Szenenreihen, 51 Attribute, neun Anweisungen und die drei Pressingvergleiche bestehen. Die höchste Siegquote aus 27 Taktiken mit je 100 Partien beträgt 58 %. Das Labor misst 2 734 Sekunden für die gesamte Reihe einschliesslich Zusatzprüfungen und Vergleich auf dem Linux-Rechner.

## Warum die Musterprüfung scheitert

Von den 143 betroffenen Mannschaftssaisons enthalten 74 mindestens ein überhöhtes Muster aus dem freien Spiel und 53 mindestens eines aus Ecken. 24 weisen ein solches Muster nach einem Strafstoss oder Nachschuss auf. Diese Gruppen können sich überschneiden. Die 42 Fälle weniger als in 4AW sind eine Verbesserung. Der höchste Einzelanteil ist gestiegen.

- **Ecke.** In Saison 45 erzielt Team 3 sechs von 16 Treffern nach schnellen Kopfballabschlüssen von derselben Eckseite. Bei 16 Toren sind je Muster höchstens zwei Treffer zulässig. Die [Nachspiele der höchsten und der ersten Überschreitung](Beispiele.md) enthalten Zielschritte und Koordinaten. Die [Eckanalyse](Ecken.md) prüft zusätzlich sechs Treffer von Team 10 aus der ersten Saison.
- **Strafstoss.** In Saison 7 erzielt Team 2 elf Tore, davon vier direkt vom Punkt. Selbst wenn alle drei E1-Fusstechniken zum Einsatz kämen, träte mindestens eine zweimal auf. Zwei von elf sind bereits 18,18 %. Die [Wiederholung aller 22 Partien](Strafstoesse.md) bestätigt den Fall.
- **Folgerung.** Bei gleichbleibendem Aufbau und gleichbleibenden Torzahlen reichen in 14 Mannschaftssaisons weder die freie Wahl der Eckseite noch eine ideale Verteilung der drei Fusstechniken in den untersuchten Gruppen aus. Die [Berechnung](Grenzen.md) grenzt diese Aussage ein. Ein geänderter Spielverlauf kann die Torzahlen ändern. Die Messung beweist keine allgemeine Unmöglichkeit.

Der unveränderte [Prüfbeschluss F3](../../MESSPROTOKOLL-E1.md) gilt für jede einzelne Mannschaft und Saison. Es gibt keine Ausnahmen für Standards. Die Engine liest für ihre Entscheidungen weder die bisherigen Musteranteile noch die Sollwerte. Die spezifische Vermeidung wiederkehrender Angriffsmuster gehört laut ME-19 zu E2.

## Getrennte Versuche nach dem Stand 4BC

In den [ersten 132 Spielen](Varianten.md) treten dieselben zwölf Teams gegeneinander an. Alle Varianten bestehen die 30 vorab definierten Szenen mit je 100 Versuchen. Die Verläufe beider Modi stimmen pro Variante überein. Die Stichproben liefern keine Freigabe. Ein einmal überschrittener Anteil in einer abgeschlossenen Saison bleibt beim Verlängern derselben Reihe erhalten.

| Stand | Basis und Änderung | .NET-Tests bestanden |
| --- | --- | ---: |
| 4BD | 4BC mit früherer Absicherung erreichbarer Flanken durch Verteidiger ohne direkten Gegenspieler | 2 246 |
| 4BE | 4BC mit kurzen Ecken bei freier sichtbarer Anspielstation und passender Taktik | 2 256 |
| 4BF | 4BC mit aktiver Torwartreaktion ab der ersten Sicht auf den Schuss | 2 260 |
| 4BG | Gemeinsamer Versuch aus 4BD, 4BE und 4BF | 2 294 |
| 4BH | 4BF mit [Blick beim Zurücklaufen](Torwart.md) | 2 266 |
| 4BI | 4BC mit [Blockadeprüfung bei Pässen unter 2,5 Metern](Kurzpass.md) | 2 248 |
| 4BJ | 4BG mit den zusätzlichen Korrekturen aus 4BH und 4BI | 2 314 |
| 4BK | 4BH mit [Blick im Stand](Blick.md) | 2 274 |
| 4BL | 4BJ mit der Korrektur aus 4BK | 2 322 |

Nur 4BG bleibt in der ersten Saison bei allen zwölf Mannschaften unter der Grenze. Der [erweiterte Lauf](Drei-Saisons.md) mit 396 Ligapartien pro Modus und 500 zusätzlichen Stärkespielen ergibt zwei Überschreitungen in 36 Mannschaftssaisons. Das Maximum liegt bei 19,05 %. Mit 3,783 Toren je Partie fällt zudem die Torquote zu hoch aus.

4BL erreicht in der ersten Saison 3,652 Tore je Spiel, darunter 23,44 % Standardtore. Team 2 erzielt drei von 16 Toren mit demselben Muster. Die [drei betroffenen Abschlüsse](Versuch-4BL.md) lassen sich mit dem separaten Quellarchiv 4BL nachspielen. Ein zwischenzeitlicher Block beim zweiten Treffer ändert die vorab festgelegte Kategorie nicht.

## Im Match-Labor nachspielen

In «Ganze Partie» Startwert 42, Heim-ID 1 und Gast-ID 2 verwenden. Für das ganze Spiel ist der Zielschritt 0. Die Tabelle beginnt jeweils sechs Sekunden vor dem Übertritt.

| Stand | Ergebnis | Zielschritt | Torschritt | Spieler-ID |
| --- | --- | ---: | ---: | ---: |
| 4BC | 1:0 | 29244 | 29364 | 25 |
| 4BC | 1:1 | 34215 | 34335 | 78 |
| 4BC | 1:2 | 84227 | 84347 | 78 |
| 4BC | 2:2 nach Ecke | 96685 | 96805 | 15 |
| 4BL | 1:0 | 18939 | 19059 | 24 |
| 4BL | 4:0 nach direktem Freistoss | 54783 | 54903 | 16 |

Die Referenz von 4BC hat 111 840 Schritte und 32 703 Ereignisse. 4BL endet 9:0 nach 114 280 Schritten und 31 828 Ereignissen. Startwert 42 allein bestimmt keine Paarung. Das erste Ligaspiel im Labor verwendet Heim 12 und Gast 1.

## Prüfnachweise und Grenzen

Die vollständigen Testausgaben, die Originaldaten, die Vergleichsprogramme sowie die Änderungen der Versuche gegenüber 4BC liegen im Prüfarchiv. «Pruefung.html» zeigt den Vergleich der zwei vollständigen Messungen. «Sichtung.html» enthält 200 Stichproben von 4BC ohne Bewertung. Alle 200 Zielschritte und vier Fenstergrössen wurden im Browser geprüft. Die persönliche Sichtung bleibt offen. Die statische Unity-Prüfung erfasste 233 Dateien ohne Befund. Die Messungen stammen aus Linux mit .NET 8. Der Mac-Test mit dem Unity-Editor steht für die neuen Stände aus.
