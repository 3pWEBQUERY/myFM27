# 4AW · Abnahme über 76 Saisons

**18. Dezember 2026 · gesperrt.** 69 von 73 Kriterien erfüllt, 3 verfehlt und 1 offen. Alle 10 032 Ligaspiele ergeben in beiden Modi den gleichen Spielstand und Verlauf. Alle 30 Szenen bestehen. ME-07 und ME-83 sperren die Übernahme.

[Laborbericht](Messung.md) · [Kontrolle der Muster](Kontrolle.md) · [Vergleich mit 4C](Vergleich.md) · [Drei Saisons ab 4AU](Drei-Saisons.md) · [Prüfverfahren](../../MESSPROTOKOLL-E1.md)

## Ergebnisse der Liga

Die erste Schweizer Liga mit zwölf Vereinen spielt 76 vollständige Hin- und Rückrunden ab Startwert 42. Je Modus fallen 27 442 Tore. In 4 379 Partien siegt das Heimteam, 2 318 enden unentschieden und 3 335 gewinnt das Auswärtsteam.

| Kriterium | Messung | Vorgabe |
| --- | ---: | ---: |
| Auswärtssiege | 33,24362 % | 28–33 % |
| Tore nach Standards | 6 471 von 27 442 · 23,58064 % | 25–32 % |
| Höchster Anteil eines Musters | 4 von 11 · 36,36364 % | ≤ 15 % |

Alle Vergleiche verwenden die ungerundeten Werte. Die ersten drei Saisons hatten 26,69 % Standardtore und 32,07 % Auswärtssiege. Beide Werte liegen nach 76 Saisons ausserhalb des Zielbereichs. Deshalb zählen die kurzen Reihen nur als Entwicklungsmessungen. Die vollständigen Abnahmekriterien mit allen Einzelwerten stehen im Laborbericht.

## Was die Mannschaften wiederholen

In 185 von 912 Mannschaftssaisons kommt mindestens ein Muster zu häufig vor. Im früheren vollständigen Lauf 4C mit demselben Spielplan waren es 307. Zwischen den beiden Messungen liegen viele Änderungen. Der Unterschied lässt sich keiner einzelnen Korrektur zuschreiben. In keiner der 912 Saisons erzielte eine Mannschaft weniger als sieben Tore.

| Ursprung der zu häufigen Muster innerhalb einer Mannschaftssaison | 4C | 4AW |
| --- | ---: | ---: |
| Nur aus dem Spiel ohne Standard | 230 | 99 |
| Nur aus Ecken | 42 | 48 |
| Nur aus Strafstössen | 8 | 16 |
| Nur aus direkten Freistössen | 0 | 4 |
| Mehrere Ursprünge | 27 | 18 |
| Insgesamt | 307 | 185 |

In 116 der 185 Fälle ist mindestens ein Muster ohne Standard beteiligt. Am häufigsten ist ein schneller Angriff aus dem mittleren Drittel der Platzbreite mit null oder einem Pass und einem Abschluss mit der Innenseite. Er liegt in 50 Mannschaftssaisons über der Grenze.

Die [Nachprüfung aller 214 Treffer](Mitte.md) führt zum Ballgewinn vor dem Schuss. Bei 151 Treffern gewinnt die Mannschaft den Ball höchstens 20 m vor der gegnerischen Torlinie. 140 Treffer fallen ohne eigenen Pass nach der Balleroberung. Bei 87 dieser Treffer schiesst der Spieler innerhalb einer Sekunde. Als Nächstes ist zu prüfen, wie der Ball in diesen Situationen verloren geht und welche Alternativen der Angreifer tatsächlich sieht. Ein Eingriff anhand der bisherigen Torzahl oder der Testgrenze würde den Spielverlauf verfälschen.

## Der höchste Anteil im Match-Labor

Verein 2 erzielt in Saison 62 elf Tore. Vier sind schnelle Kopfballtore nach Eckbällen von derselben Spielfeldseite. Drei verschiedene Spieler köpfen ein. Gemäss F3 zählt das Muster `Corner/direkt/0/schnell/Header`. Die Identität des Spielers und die genaue Höhe des Kopfballs sind keine Trennmerkmale. Bei elf Toren wäre pro Muster höchstens ein Tor zulässig.

Diese drei Partien wurden erneut bis zum Abpfiff berechnet und mit den gespeicherten Verlaufsprüfsummen verglichen. Bei Startwert 8095 fallen zwei der vier Tore. Im Labor «Ganze Partie» wählen. Die Zielschritte liegen vier Sekunden vor der Ecke.

| Startwert | Heim | Gast | Zielschritt | Ecke | Kopfball | Linienübertritt | Spieler-ID |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 8095 | 2 | 11 | 31071 | 31151 | 31189 | 31203 | 69 |
| 8095 | 2 | 11 | 65113 | 65193 | 65233 | 65249 | 72 |
| 8151 | 7 | 2 | 63855 | 63935 | 63973 | 63984 | 69 |
| 8161 | 11 | 2 | 43608 | 43688 | 43735 | 43747 | 78 |

## Ballkontakt und Sicht

4AV erhält den Impuls der Eckballflanke und lässt den Angreifer den erreichbaren Kontaktpunkt früher anlaufen. 4AW verfolgt eine Kollision über die tatsächlich zurückgelegten Strecken des Balls. Eine Klärung beginnt eine neue Flugbahn. Ein geklärter Ball im Rücken erlaubt ohne erneute Beobachtung keinen gezielten Kopfball. Ein körperlicher Kontakt ist weiterhin möglich. Der Verteidiger kann einen gefährlichen zweiten Ball am Pfosten vorbei abwehren. Die Ecke entsteht erst beim Übertritt der Linie.

In der [Eckballprobe mit 2 376 identischen Ausgangslagen](../Runde-44/README.md) sind «Flug» und «Lauf» zwei getrennte Versuche auf Grundlage von 4AU. 4AV enthält beide Änderungen. Die Spalten zählen je Ecke höchstens ein entsprechendes Ereignis.

| Version | Angekommen | Abschlüsse | Davon mit dem Kopf | Tore |
| --- | ---: | ---: | ---: | ---: |
| 4AU | 557 | 380 | 356 | 66 |
| Flug | 615 | 420 | 393 | 64 |
| Lauf | 621 | 380 | 361 | 72 |
| 4AV | 656 | 425 | 403 | 64 |
| 4AW | 656 | 424 | 403 | 63 |

## Alle Tore im Match-Labor

«Ganze Partie» mit Startwert 42, Heim 1 und Gast 2 wählen. Jeweils den Zielschritt eingeben und neu starten. Bei 0 beginnt das ganze Spiel. Vier Sekunden entsprechen 80 Schritten. Die Spalte «Tor» bezeichnet den vollständigen Übertritt des Balls über die Linie.

| Stand | Zielschritt | Abschluss | Tor | Art |
| --- | ---: | ---: | ---: | --- |
| 1:0 | 4512 | 4592 | 4601 | Kopfball nach Ecke |
| 2:0 | 24628 | 24708 | 24714 | Innenseite |
| 3:0 | 42388 | 42468 | 42474 | Innenseite nach Einwurf |
| 4:0 | 49771 | 49851 | 49858 | Innenseite |
| 5:0 | 69296 | – | 69376 | Ablenkung |
| 6:0 | 87781 | 87861 | 87872 | Innenseite |

Die technische Referenz ist das Duell mit den Startstärken 128 und 91. 4AU endete auf dem Mac mit 4:0. 4AV endet in der lokalen Nachrechnung 3:0, 4AW mit 6:0. Der fünfte Treffer ist eine Ablenkung. Die erste Ligapaarung desselben Startwerts mit Heim 12 und Gast 1 endet in 4AW mit 0:1. Das Tor fällt in Schritt 106202.

## Zusatzprüfungen und Sichtung

Die 500 zusätzlichen Stärkespiele zählen ausschliesslich für den Stärkevergleich. Die Siegquote steigt von 34,42 % auf 93,32 %. Das Labor hat 51 Attribute und neun Anweisungen, 100 Paare mit geändertem Pressing und 27 Taktiken mit je 100 Partien gemessen. Die höchste Siegquote einer Taktik beträgt 58 %. Die 30 festgelegten Szenen wurden je 100 Mal ausgeführt. Die isolierte Wiederholung der ersten drei Saisons mit einem Thread stimmt in allen 396 Partien und allen 30 Szenen mit dem Vier-Thread-Lauf überein.

Die [persönliche Sichtprüfung](../../../tools/MatchReview/README.md) ist offen. Das getrennte Prüfarchiv enthält «Sichtung.html». Für die 200 Positionen aus 196 Partien stimmen alle Verlaufsprüfsummen. 32 200 Zustände mit 708 400 Spielerpositionen sind in der Offline-Datei gespeichert. Der Chromium-Test auf vier Fenstergrössen bestätigt die 200 Zielschritte, die Bedienelemente und null externe Anfragen. Alle Urteile der Originalstichprobe sind leer. Die Prüfung von Import, Rücknahme und Grenzwerten verwendet künstliche Daten.

16 der 32 neuen Tests scheiterten vor der Korrektur. 2 123 .NET-Tests bestehen unter Linux im entpackten Quellarchiv. Die statische Unity-Prüfung umfasst 233 Dateien. Für den Mac steht die Ausführung in Unity aus. Die folgenden Zeilen stammen aus dem Archivtest und der Referenzsimulation.

```text
Test Run Successful.
Total tests: 2123
     Passed: 2123
 Total time: 59.5294 Seconds

Startwert 42 · 112720 Schritte · 33633 identische Ereignisse · 6:0 · Voll- und Schnelllauf
4269335CC2DE836AC933F03088826333FB5484A03F60ED2282F2C97B2F35AA9D
```

## Getrennter Versuch 4AX

4AX prüft bei seitlichen direkten Freistössen Sicht, Abseits und Laufweg vor dem Zuspiel. Von 1 056 Versuchen erreichen 848 statt 601 den eigenen Spieler. 146 statt 48 Angriffe führen zu einem Abschluss. Beide Versionen erzielen 13 Tore. Der separate Vergleich mit 396 Partien je Modus hat 118 abweichende Verläufe zwischen den Builds. Die höchste Musterquote steigt in diesen drei Saisons von 21,05 % auf 25 %. 4AX bleibt ein eigener Zweig ohne Übernahme. Für seine Testergebnisse gelten ausschliesslich die 4AX-Messungen.
