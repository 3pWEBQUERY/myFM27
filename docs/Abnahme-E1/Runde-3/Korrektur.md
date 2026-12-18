# Paket 4 · Korrektur 4D

**Der Anstoss funktioniert wieder. Die Karriere bleibt gesperrt.** Der angehaltene [Lauf mit 4C](README.md) und diese Entwicklungsmessung mit `18db5fd` haben unterschiedliche Simulationsversionen. Die 10 032 Paarungen von 4C zählen ausschliesslich für 4C. Die [Messwerte von 4D](Entwicklung.md) stammen aus 396 Paarungen mit identischen Eingaben in beiden Modi. Die vollständige Abnahme von 4D ist zurückgestellt.

## Ablauf und Korrekturen

Im letzten Spiel der Taktiksuche stand der Anstossschütze in 4C zwischen zwei Spielern des 4-2-3-1. Beim Zurückziehen auf die eigene Seite hatten beide dasselbe Ziel erhalten. Die Zeit für die Vorbereitung war verstrichen, die Ausführung blieb blockiert. Bei der Reproduktion mit Startwert 141 erreichte die Partie nach 145 000 Schritten immer noch keinen Schlusspfiff.

Jetzt haben der offensive Mittelfeldspieler und die Spitze getrennte Anstosspositionen. Ein blockierter Schütze kann am Gegner vorbeilaufen. Er muss den Ball mit den normalen Bewegungsschritten erreichen. Nur für die Fehlersuche wurde die Berechnung auf 145 000 Schritte begrenzt. Am Spielende, an der Zeitrechnung und an der Torwertung gibt es dafür keine Ausnahme. Die zuvor blockierte Partie erreicht mit 4D den Schlusspfiff bei Schritt 109 920.

Die Deckung bei Eckbällen richtet sich nach der Position des Gegenspielers. Auf der anderen Spielfeldseite spiegeln sich Laufwege und Flankenziel. Der Schütze richtet sich zur Flanke aus. Der nächste aktive Feldspieler seiner Mannschaft am Ziel gilt als vorgesehener Empfänger. Der tatsächliche Ballkontakt folgt weiterhin aus dem Ballflug.

## Gleiche Eingaben über drei Serien

Die ersten 396 Begegnungen beider Stände haben dieselben 12 Mannschaften, Startwerte 42 bis 437, Aufstellungen und Spielregeln. Pro Serie spielt jede Mannschaft 22 Partien. Die [Messmethode](../../MESSPROTOKOLL-E1.md) und alle Grenzwerte blieben unverändert. Die Tabelle bezieht sich nur auf diese drei Serien. Die vollständigen 76 Serien von 4C stehen im eigenen Bericht.

| Kennzahl | 4C | 4D |
| --- | ---: | ---: |
| Tore je Modus | 1 038 | 1 131 |
| Unterschiede zwischen Voll- und Schnelllauf | 0 | 0 |
| Ecken insgesamt | 3 684 | 3 976 |
| Tore mit Eckball als Ausgangspunkt des Musters | 198 | 224 |
| Team-Saisons über der Mustergrenze | 15 von 36 | 13 von 36 |
| Höchster Musteranteil | 6 von 29 (20,69 %) | 4 von 16 (25 %) |
| Schnelle zentrale Treffer mit zugeordnetem Abschluss | 257 | 292 |
| Davon nach gegnerischer Ballkontrolle unter einer Sekunde | 154 | 180 |

Die Zahl der betroffenen Team-Saisons sank in dieser Stichprobe um zwei. Der höchste Einzelanteil stieg. Eine Verallgemeinerung auf alle 76 Serien ist daraus nicht möglich. Die bereits beobachteten Überschreitungen bleiben bei einer Fortsetzung mit unveränderter Engine und identischen Eingaben bestehen, denn die 15-%-Grenze gilt pro Team in jeder einzelnen Saison. ME-07 und ME-83 sperren entsprechend den weiteren Ausbau und die Übernahme.

Neben der zu kleinen Stichprobe und den Angriffsmustern verfehlt der Kurzlauf fünf statistische Ziele. Es gab 0,141 rote Karten und 0,230 Strafstösse pro Partie, 4,040 % torlose Partien, 80,220 % verwandelte Strafstösse und 20,071 % Kopfballtore. Das sind Messungen der drei Serien. Für die Freigabe wären mindestens 10 000 Paarungen auf dem betreffenden Stand erforderlich.

## Die vier wiederholten Treffer nachspielen

In Serie 3 erzielte Team 2 vier seiner 16 Tore nach schnellen zentralen Ballgewinnen und einem platzierten Schuss mit höchstens einem Pass. Zulässig wären bei 16 Toren zwei Treffer pro Muster. Für jede der drei Partien wurden die vollständige Verlaufsprüfsumme, alle vier Ballgewinne, die Passzahl, die Abschlüsse und der Übertritt des Balls über die Torlinie geprüft.

Im [Match-Labor](../../../README.md) die ganze Partie wählen. Der Zielschritt liegt jeweils fünf Sekunden vor dem Ballgewinn. Bei Startwert 424 gibt es zwei verschiedene Zielschritte.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Ballgewinn | Letzte Aktion davor | Pässe | Schuss | Tor |
| ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| 307 | 2 | 11 | 70036 | 70136 | Pass | 1 | 70181 | 70188 |
| 326 | 2 | 6 | 72216 | 72316 | Zweikampf | 0 | 72337 | 72348 |
| 424 | 5 | 2 | 51782 | 51882 | Ballgewinn | 0 | 51899 | 51904 |
| 424 | 5 | 2 | 63783 | 63883 | Ballgewinn | 0 | 63896 | 63910 |

In der Partie mit Startwert 424 hatte der Gegner den Ball erst 16 bzw. 13 Schritte zuvor gewonnen. Bei 20 Schritten pro Sekunde sind das 0,80 bzw. 0,65 Sekunden. Für die weitere Fehlersuche sind die Ballannahmen und das Verhalten unter Druck unmittelbar vor diesen Ballverlusten besonders relevant. Die Messung allein erklärt die Ursache noch nicht. Die vier Fälle zählen nicht zur zufälligen Sichtstichprobe.

## Automatische Nachweise

Alle 25 neuen Fälle reproduzierten vor ihrer jeweiligen Korrektur einen Fehler. Die Tests für die .NET- und Unity-Referenz verwenden denselben Verlauf mit Startwert 42. Unter Linux stimmten die beiden Berechnungsmodi in 109 800 Schritten und allen 31 415 Ereignissen überein. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnungen. Ein Unity-Editorlauf auf dem Mac und die persönliche Beurteilung der 200 zufälligen Sichtproben sind zurückgestellt. Der Mac-Build wurde nicht ausgeführt.

Die folgende Ausgabe stammt aus `bash scripts/test.sh` mit .NET 8.0.428 unter Linux x86_64. Im Labor folgten 396 Ligapaarungen, 30 festgelegte Szenen zu je 100 Versuchen und 500 gesonderte Stärkespiele.

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 109800 Schritte · 31415 Ereignisse · 1:0 · B34438B0FB5541E841E7A2968E82A36B5682DF6ED0D49DC767D2C18165F2160F
Startwert 141 · Schritt 109920 · letzte Spielfortsetzung GoalKick bei 109286
Test Run Successful.
Total tests: 699
     Passed: 699
 Total time: 29.1326 Seconds
Taktik 2/75/75 · 52/100 Siege
Bericht/report.md · 396 Partien je Modus · 65/73 Kriterien erfüllt · gesperrt.
dotnet FootballLegacy.MatchLab.dll report Bericht
Bericht/report.md · 396 Partien je Modus · 65/73 Kriterien erfüllt · gesperrt.
Entwicklungsmessung · gesperrt · 362 s
```

Alle 27 Taktikvarianten liefen über je 100 Partien bis zum Ende. Die höchste Siegquote beträgt 52 % bei höchstens 60 %. Alle 51 Attribute und neun Anweisungen zeigten die geforderte Wirkung. Bei 100 Pressingpaaren stiegen alle drei Messgrössen wie gefordert. Der Laborbericht zeigt 65 erfüllte, 7 verfehlte und eine offene Prüfzeile. Er bezieht sich auf eine kleinere Stichprobe als der Abnahmelauf.

Nach dem Entpacken des Quellstands in einen eigenen Projektordner bestanden erneut alle 699 Tests in 37,9688 Sekunden. Die 396 Ligapartien wurden zusätzlich anhand ihrer Einzelereignisse nachgespielt. Die technische Wiedergabe erreichte die 200 Zielschritte aus 157 verschiedenen Partien. Spielstand, Ballposition und -höhe, Ballbesitz und beide Abseitslinien stimmten mit der schrittweisen Berechnung überein. In diesen Partien wurden 450 Tore auf vollständigen Torlinienübertritt geprüft. Die menschliche Bewertung bleibt offen.

Das Archiv `Football-Legacy-E1-Paket-4D-Pruefberichte.zip` enthält die Testprotokolle, die drei getrennten Messdatensätze, die unbewerteten Sichtstichproben und die Programme zur Nachrechnung. `LESEN.md` im Archiv beschreibt die Zuordnung.
