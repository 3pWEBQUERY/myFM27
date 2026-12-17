# Paket 4 · Runde 33 · Ballannahme nach Einwürfen

[4AJ](Basis.md) · [4AK](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [Messverfahren](../../MESSPROTOKOLL-E1.md)

**Keine Freigabe.** 4AK erreicht 66 von 73 Kriterien, zuvor waren es 64. In beiden Ligareihen führen weniger Rückgaben nach Einwürfen direkt ins Aus. Die verbleibenden Rückgaben scheitern weiterhin oft. Ecken, Standardtore und die Verteilung der Angriffsmuster liegen in beiden Reihen ausserhalb der Vorgaben. ME-07 sperrt die Karriere und ME-83 die Übernahme.

## Zwei Einwürfe im 2D-Debugger · ME-82

Im Unity-Editor unter «Football Legacy → ME-82» die ganze Partie auswählen. Startwert, Heim-ID, Gast-ID und Zielschritt übernehmen und «Neu starten» wählen. Der Zielschritt liegt vier Sekunden vor dem Abwurf. Den Empfänger auswählen und vor dem ersten Kontakt auf Einzelschritte wechseln. Der Debugger zeigt nach der Annahme den bereits kontrollierten Ball. Die Höhen in der Tabelle geben den freien Flug unmittelbar vor dem Kontakt wieder.

**Startwert 183, Heim 10, Gast 5, Zielschritt 2543.** Heim Nr. 9 wirft in Schritt 2623 auf Nr. 7. In 4AJ köpft Nr. 7 in Schritt 2636 auf den einlaufenden Nr. 9 zurück. Das Ziel liegt 2,16 m innerhalb des Feldes. Der kleinste horizontale Abstand zu Nr. 9 beträgt 1,095 m. Der Ball ist dann 28,6 cm hoch. In Schritt 2654 ist der ganze Ball im Aus. In 4AK wartet Nr. 7 zweimal 50 Millisekunden. Nach der Annahme in Schritt 2638 kommt sein Team in Schritt 2706 per Kopf zum Abschluss. Der Torhüter wehrt ab, in Schritt 2751 erhält das Heimteam eine Ecke.

**Startwert 76, Heim 2, Gast 10, Zielschritt 3992.** Heim Nr. 7 lässt den Ball von 1,936 m auf 1,546 m sinken. Nach der Annahme folgt in Schritt 4156 ein platzierter Schuss. In Schritt 4167 überquert der Ball die Torlinie. Der Angriff nach Einwurf zählt gemäss Messprotokoll nicht zu den Standardtoren. Bei Startwert 42 führt eine Brustannahme zum Ballverlust.

Die Auswahl zeigt unterschiedliche Folgen. Alle sechs Beispiele wurden mit beiden Bibliotheken über die Spielabfrage nachgestellt. Bis zum Schritt vor dem alten Kopfball stimmen die aufgezeichneten Felder überein. Im Kopfballschritt liegen Spieler und Ball am selben Ort. Danach bleibt der Ball in 4AK bis zur Annahme frei. Das vollständige Spiel erreicht bei jedem Beispiel den zuvor gemessenen Verlauf seiner Version.

| Startwert | Heim | Gast | Zielschritt | Abwurf | Empfänger | 4AJ · Kopfball | 4AK · Annahme | Folge 4AJ | Folge 4AK |
| ---: | ---: | ---: | ---: | ---: | --- | --- | --- | --- | --- |
| 183 | 10 | 5 | 2543 | 2623 | Heim Nr. 7 | 2636 · 1,905 m | 2638 · 1,527 m | Einwurf | Abschluss |
| 130 | 8 | 11 | 1691 | 1771 | Heim Nr. 7 | 1785 · 1,765 m | 1786 · 1,556 m | Einwurf | Zeitfenster endet |
| 148 | 3 | 11 | 8793 | 8873 | Heim Nr. 7 | 8886 · 1,926 m | 8888 · 1,536 m | Einwurf | Abstoss |
| 76 | 2 | 10 | 3992 | 4072 | Heim Nr. 7 | 4085 · 1,936 m | 4087 · 1,546 m | Ballverlust | Tor |
| 149 | 2 | 1 | 4966 | 5046 | Gast Nr. 7 | 5059 · 1,967 m | 5062 · 1,346 m | Abstoss | Abschluss |
| 42 | 12 | 1 | 11022 | 11102 | Heim Nr. 7 | 11115 · 1,856 m | 11117 · 1,466 m | Abstoss | Ballverlust |

Bei den folgenden Rückgaben in 4AJ sind die Positionen als Abstand zur näheren Seitenlinie in Metern angegeben. Der kleinste waagrechte Abstand zwischen Einwerfer und Ball wird nach dem Kopfball bis zum letzten Schritt vor dem Aus gemessen. Negative Linienabstände bedeuten, dass die Ballmitte die Linie bereits überschritten hat.

| Startwert | Einwerfer Nr. | Einwerfer beim Kopfball | Ziel der Ablage | Kleinster Abstand | Schritt | Ballhöhe | Einwerfer im letzten Schritt | Ballmitte im letzten Schritt | Aus in Schritt |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 183 | 9 | 1,218 | 2,160 | 1,095 | 2646 | 0,286 | 2,240 | -0,096 | 2654 |
| 130 | 9 | 1,278 | 2,407 | 1,066 | 1798 | 0,155 | 2,076 | 0,054 | 1806 |
| 148 | 6 | 1,024 | 2,376 | 0,838 | 8898 | 0,219 | 2,005 | -0,104 | 8907 |

## Entscheidung vor dem Kopfball · ME-10, ME-12 und ME-25

In 4AJ durften Spieler eine sinkende Verlagerung oder eine Klärung abwarten. Bei einer vergleichbaren Flugbahn nach einem Einwurf mussten sie direkt zum Kopfball gehen. Bei Startwert 44, Heim 3 und Gast 10 köpfte Heim Nr. 6 in Schritt 4280 zum Einwerfer zurück und der Ball flog in Schritt 4302 ins Seitenaus. Diese Stelle gilt nur für 4AJ. In 4AK zweigt die Partie bereits früher ab.

4AK lässt einen Feldspieler der einwerfenden Mannschaft vor der ersten Berührung jeweils einen Rechenschritt warten. Dafür gelten alle folgenden Bedingungen.

- Er hat den Ball nach dem Abwurf selbst gesehen. Die letzte Sichtung liegt höchstens drei Schritte plus den Wert für Antizipation zurück.
- Der Ball fällt aus mindestens 1,56 m, und die aktuelle Höhe plus vertikaler Schritt beträgt mindestens 1,10 m. Das horizontale Tempo liegt unter 750 mm je Schritt und der Gegnerdruck unter 60.
- Aus der aktuellen Bewegung von Spieler und Ball ergibt sich für den nächsten Schritt ein Abstand unter 80 cm.

Die Entscheidung reserviert den Ball für niemanden. Reichweite und Gegner werden bei jedem Schritt neu geprüft. Die bisherigen Regeln für Ballannahme, Luftduell und Streuung bleiben bestehen. Die Berechnung kennt weder Spielstatistiken noch Abnahmeziele.

## Vergleich der Kontakte · ME-80 und ME-83

Pro Stand wurden zwei getrennte Gruppen mit je 396 Ligapartien erneut Schritt für Schritt simuliert. Jede Gruppe umfasst drei vollständige Schweizer Ligasaisons mit zwölf Teams. Alle 1 584 Wiederholungen stimmen in ihrer Verlaufsprüfsumme mit der jeweiligen Voll- und Schnellsimulation überein. Die Wiederholungen erhöhen die Stichprobe nicht.

Je ausgeführtem Einwurf erfassen wir Abwurf, beabsichtigten Empfänger und tatsächlichen Passausgang. Für die direkte Folgeaktion wird der Ball mit der unveränderten Physik bis zum Kontakt verfolgt. Nur bei übereinstimmendem Endpunkt und passendem Spieler zählen wir den Kontakt als direkt. Eine Ballkontrolle ab 1,10 m vor der Berührung wird als Brustannahme gezählt. Als Rückgabe ins Seitenaus gilt eine direkte Kopfballablage zum Einwerfer, deren Ballmitte am Passende mehr als elf Zentimeter ausserhalb der Seitenlinie liegt.

Folgeaktionen werden ab Abwurf bis vor Schritt 140 beobachtet. Ein Ballgewinn, eine weitere Spielfortsetzung, ein Tor oder das Ende des Spielabschnitts beenden das Zeitfenster. Für Ecken gilt das eigene Fenster von höchstens 200 Schritten. Die Zahl der zugesprochenen Ecken kann von den ausgeführten Ecken abweichen. Der Pfiff zur Pause oder zum Spielende kann dazwischenliegen.

Für den Paarvergleich zählt nur der erste unterschiedliche Empfang je Partie. Schritt, Seite, Einwerfer, Anfangsposition, Geschwindigkeit und Zielspieler des Einwurfs müssen in beiden Versionen übereinstimmen. Spätere Angriffe in derselben Partie können sich bereits im Aufbau unterscheiden. Die Zahlen für alle Einwürfe beschreiben deshalb beide Spielverläufe als Ganzes.

| Messgrösse | 4AJ ab 42 | 4AK ab 42 | 4AJ ab 1042 | 4AK ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Ausgeführte Einwürfe | 14919 | 14644 | 14864 | 14746 |
| Beim eigenen Team angekommen | 14038 | 13816 | 14000 | 13897 |
| Beim ursprünglich angespielten Spieler angekommen | 13586 | 13365 | 13575 | 13461 |
| Direkte Klärung | 10970 | 5235 | 10808 | 5379 |
| Direkte Ablage | 2617 | 1578 | 2722 | 1620 |
| Ablage zurück zum Einwerfer beabsichtigt | 2565 | 1504 | 2667 | 1555 |
| Davon direkt ins Seitenaus | 922 | 576 | 942 | 558 |
| Anteil an allen versuchten Rückgaben | 35,95 % | 38,30 % | 35,32 % | 35,88 % |
| Solche Ausbälle je 100 Einwürfe | 6,18 | 3,93 | 6,34 | 3,78 |
| Direkte Brustannahme | 192 | 6731 | 208 | 6637 |
| Direkte Annahme unter 1,10 m | 259 | 272 | 262 | 261 |
| Direkter Abschluss | 0 | 0 | 0 | 0 |
| Übrige und verfehlte Anspiele | 881 | 828 | 864 | 849 |
| Weiterer Einwurf innert sieben Sekunden | 1059 | 880 | 1085 | 882 |
| Abstoss innert sieben Sekunden | 1853 | 1039 | 1882 | 1064 |
| Abschluss des eigenen Teams innert sieben Sekunden | 136 | 284 | 136 | 295 |
| Tor des eigenen Teams innert sieben Sekunden | 19 | 50 | 13 | 46 |
| Abstösse | 7759 | 7049 | 7777 | 6963 |
| Nach Kopfballklärung des Angriffs | 2118 | 1197 | 2110 | 1201 |
| Kopfballklärungen und Ablagen im Angriffsdrittel | 8111 | 5327 | 8186 | 5250 |
| Davon Ablagen | 2801 | 1800 | 2941 | 1832 |
| Beim Mitspieler angekommen | 1604 | 827 | 1675 | 878 |
| Davon beim vorgesehenen Mitspieler | 1591 | 818 | 1659 | 871 |
| Ablage mit Folgeabschluss | 135 | 92 | 132 | 80 |
| Ablage mit anschliessendem Tor | 27 | 11 | 18 | 12 |
| Ablage mit anschliessender Ecke | 28 | 20 | 17 | 12 |
| Ecken | 3217 | 3381 | 3209 | 3329 |
| Nach letztem Kontakt des Torwarts | 1328 | 1404 | 1316 | 1296 |
| Nach Kopfballklärung | 787 | 800 | 801 | 847 |
| Nach flacher Klärung | 541 | 612 | 534 | 643 |
| Nach Block | 318 | 322 | 321 | 310 |
| Übrige Kontakte vor Ecken | 243 | 243 | 237 | 233 |
| Ecken ausgeführt | 3191 | 3347 | 3184 | 3285 |
| Davon bei einem Mitspieler angekommen | 870 | 974 | 877 | 899 |
| Ecken mit Abschluss | 535 | 599 | 534 | 584 |
| Erster Abschluss per Kopf | 505 | 560 | 512 | 549 |
| Davon aufs Tor | 261 | 283 | 258 | 260 |
| Tore nach Ecken | 108 | 135 | 92 | 143 |
| Davon per Kopf | 94 | 123 | 82 | 130 |
| Tore nach direkten Freistössen | 32 | 54 | 52 | 46 |
| Tore nach indirekten Freistössen | 1 | 0 | 0 | 1 |
| Tore nach Elfmetern samt Nachschüssen | 92 | 95 | 86 | 86 |

### Erster abweichender Empfang je Partie

| Messgrösse | ab 42 | ab 1042 |
| --- | ---: | ---: |
| Identischer Abwurf mit geänderter Annahme | 396 | 396 |
| Zunächst anderer Abwurf | 0 | 0 |
| Kein Unterschied bis zum Ende der kürzeren Reihe | 0 | 0 |
| 4AJ direkte Klärung | 311 | 298 |
| 4AJ direkte Ablage | 85 | 98 |
| 4AK Brustannahme | 228 | 217 |
| 4AK anderer Empfänger oder Ballverlust | 0 | 0 |
| 4AJ Rückgabe ins Aus | 35 | 36 |
| Davon in 4AK Brustannahme | 19 | 17 |
| Davon in 4AK erneut direkt ins Seitenaus | 8 | 9 |
| 4AK Rückgabe ins Aus insgesamt | 17 | 20 |
| 4AK zuvor erfolgreiche Ablage durch Brustannahme ersetzt | 23 | 37 |
| 4AJ Folgeabschluss | 1 | 1 |
| 4AK Folgeabschluss | 11 | 15 |
| 4AJ Tor | 1 | 0 |
| 4AK Tor | 1 | 3 |

### Warum weniger Bälle direkt ins Aus gehen

Die Spieler versuchen erheblich weniger Rückgaben per Kopf. In der ersten Gruppe gehen bei 100 Einwürfen noch 3,93 dieser Rückgaben direkt ins Aus, zuvor 6,18. In der Gegenprobe sinkt die Zahl von 6,34 auf 3,78. **Die verbliebenen Rückgaben selbst scheitern häufiger.** Bezogen auf die tatsächlich versuchten Rückgaben steigt der Anteil der direkten Ausbälle von 35,95 auf 38,30 % und von 35,32 auf 35,88 %. Die Schärfe und die Zielwahl der Rückgabe bleiben zu prüfen.

Beim ersten geänderten Empfang einer Partie erreicht in beiden Gruppen jeweils der gleiche Spieler den Ball. In 228 bzw. 217 Partien nimmt er ihn neu mit der Brust an. Dabei entfallen auch 23 bzw. 37 zuvor erfolgreiche Ablagen. In der Hauptreihe folgen elf statt eines Abschlusses, aber je nur ein Tor. In der Gegenprobe folgen 15 statt eines Abschlusses und drei statt null Tore. Ein Tor nach Einwurf zählt bei der Laborprüfung nicht zu den Standardtoren.

## Liga und Abnahmegrenzen · Kapitel 11.9 und 27

| Messgrösse | 4AJ ab 42 | 4AK ab 42 | 4AJ ab 1042 | 4AK ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Heimsiege / Remis / Auswärtssiege | 175 / 88 / 133 | 176 / 92 / 128 | 174 / 99 / 123 | 178 / 78 / 140 |
| Tore | 1144 | 1178 | 1075 | 1181 |
| Tore je Spiel | 2,889 | 2,975 | 2,715 | 2,982 |
| Torlose Spiele | 25 | 23 | 25 | 25 |
| Schüsse je Mannschaft | 11,609 | 11,999 | 11,475 | 11,691 |
| Schüsse aufs Tor | 33,80 % | 33,08 % | 33,07 % | 32,96 % |
| Passquote | 78,93 % | 79,41 % | 78,96 % | 79,35 % |
| Fouls je Mannschaft | 10,306 | 10,481 | 10,242 | 10,485 |
| Ecken je Mannschaft | 4,062 | 4,269 | 4,052 | 4,203 |
| Tore nach Standards | 233 | 284 | 230 | 276 |
| Anteil nach Standards | 20,37 % | 24,11 % | 21,40 % | 23,37 % |
| Kopfballanteil | 14,86 % | 16,38 % | 14,23 % | 15,92 % |
| Verwandelte / geschossene Strafstösse | 92 / 113 | 95 / 120 | 86 / 106 | 86 / 104 |
| Team-Saisons über 15 % von je 36 | 3 | 8 | 9 | 5 |
| Gruppen über 15 % / Tore daraus | 3 / 13 | 10 / 46 | 10 / 39 | 7 / 22 |
| Höchster Anteil | 4 von 14 (28,57 %) | 6 von 23 (26,09 %) | 4 von 20 (20,00 %) | 1 von 3 (33,33 %) |

Ab Startwert 42 ändern sich gegenüber 4AJ 396 von 396 Spielverläufen und 370 Endresultate.

Ab Startwert 1042 ändern sich gegenüber 4AJ 396 von 396 Spielverläufen und 360 Endresultate.

In der Hauptreihe erreichen alle drei Ergebnisquoten die Zielbereiche. In der Gegenprobe verfehlen die Remis mit 19,70 % und Auswärtssiege mit 35,35 % ihre Zielbereiche. Auch die Strafstossverwertung liegt dort mit 82,69 % über 80 %. Die Torquote liegt in beiden Gruppen nahe der Obergrenze von drei Toren pro Spiel.

- **Ecken.** Mindestens 3 564 Ecken wären bei 792 Mannschaftseinsätzen für den unteren Wert von 4,5 erforderlich. Es fehlen 183 bzw. 235. Die flachen Klärungen vor einer Ecke nehmen in beiden Reihen zu. Die Zahl der letzten Torwartkontakte vor einer Ecke steigt nur in der Hauptreihe.
- **Standardtore.** Bei gleicher Gesamtzahl an Toren wären für 25 % mindestens 295 bzw. 296 nötig. Gemessen sind 284 und 276. Von den 135 bzw. 143 Toren nach Ecken fallen 123 bzw. 130 per Kopf. Der Anteil der Standardtore bleibt unter der Vorgabe und einige Kopfballmuster liegen schon über der erlaubten Grenze.
- **Spielverlauf.** 23 der 396 Spiele in der Hauptreihe enden torlos. Mindestens 24 wären für 6 % erforderlich. Der Anteil der Tore nach der Pause liegt mit 57,98 % knapp über 57 % und in der Gegenprobe mit 52,75 % knapp unter 53 %.
- **Angriffsmuster.** Acht bzw. fünf von jeweils 36 Teamsaisons liegen über 15 %. Für die Hauptreihe sind [46 Treffer aus 39 Partien](Tore-4AK.md) einzeln nachspielbar. Die [Gegenprobe](Tore-Gegenprobe.md) enthält 22 Treffer aus 18 Partien. In der ersten Saison der Gegenprobe erzielt Team 2 drei Tore aus drei unterschiedlichen Angriffsmustern. Jedes erreicht 33,33 %. Zusätzliche Saisons können diesen abgeschlossenen Befund nicht mehr verändern.

### Welche Spieler die wiederkehrenden Angriffe abschliessen

Team 9 fällt in beiden Gruppen mit schnellen zentralen Angriffen mit höchstens einem Pass und Vollspannabschluss auf. In der zweiten Saison der Hauptreihe erzielt Spieler 449 alle vier betroffenen Tore seines Teams. In der dritten Saison der Gegenprobe erzielt er sechs von sieben. Die vier Kopfballgruppen nach Ecken verteilen sich jeweils auf drei oder vier Schützen. Die Schussentfernung misst den Abstand vom Ball beim Abschluss zur Mitte der später überquerten Torlinie. Die Nummern der Schützen sind interne Spieler-IDs. Bei gleicher Trefferzahl werden mehrere IDs genannt.

### Serie ab Startwert 42

| Saison | Team | Muster | Tore / Saisontore | Schützen | Häufigster Schütze · Treffer | Schussentfernung in m |
| ---: | ---: | --- | ---: | ---: | --- | ---: |
| 1 | 1 | `Corner/direkt/0/schnell/Header` | 8 / 47 | 4 | 19 · 4 | 5,6–12,2 |
| 1 | 3 | `Penalty/direkt/1/schnell/Placed` | 3 / 16 | 1 | 122 · 3 | 11,0–11,0 |
| 1 | 11 | `None/direkt/1/schnell/Curled` | 6 / 23 | 3 | 555 · 4 | 8,8–21,3 |
| 2 | 4 | `Corner/direkt/2/schnell/Header` | 6 / 32 | 4 | 183 · 3 | 3,8–12,3 |
| 2 | 4 | `None/kurz/1/mittel/Power` | 5 / 32 | 2 | 183 · 3 | 14,0–19,6 |
| 2 | 5 | `None/kurz/1/mittel/Placed` | 5 / 30 | 3 | 235, 236 · 2 | 1,6–15,5 |
| 2 | 9 | `None/direkt/1/schnell/Power` | 4 / 26 | 1 | 449 · 4 | 9,5–17,3 |
| 3 | 2 | `None/direkt/1/schnell/Placed` | 2 / 13 | 2 | 77, 78 · 1 | 10,4–10,6 |
| 3 | 2 | `None/kurz/1/mittel/Placed` | 2 / 13 | 1 | 77 · 2 | 7,1–14,9 |
| 3 | 9 | `Corner/direkt/0/schnell/Header` | 5 / 27 | 3 | 443 · 3 | 7,6–11,5 |

### Serie ab Startwert 1042

| Saison | Team | Muster | Tore / Saisontore | Schützen | Häufigster Schütze · Treffer | Schussentfernung in m |
| ---: | ---: | --- | ---: | ---: | --- | ---: |
| 1 | 2 | `None/direkt/1/schnell/Power` | 1 / 3 | 1 | 77 · 1 | 18,5–18,5 |
| 1 | 2 | `None/kurz/1/mittel/Placed` | 1 / 3 | 1 | 78 · 1 | 9,4–9,4 |
| 1 | 2 | `None/kurz/1/schnell/Placed` | 1 / 3 | 1 | 78 · 1 | 4,0–4,0 |
| 2 | 2 | `None/direkt/1/schnell/Power` | 3 / 18 | 2 | 77 · 2 | 13,0–16,5 |
| 2 | 10 | `None/direkt/1/schnell/Power` | 4 / 26 | 3 | 501 · 2 | 14,2–17,0 |
| 3 | 9 | `None/direkt/1/schnell/Power` | 7 / 30 | 2 | 449 · 6 | 9,5–20,0 |
| 3 | 10 | `Corner/direkt/2/schnell/Header` | 5 / 28 | 3 | 493, 494 · 2 | 6,9–13,5 |

### Häufigkeiten in allen 396 Partien je Reihe

| In 4AK beanstandetes Muster | 4AJ ab 42 | 4AK ab 42 | 4AJ ab 1042 | 4AK ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| `Corner/direkt/0/schnell/Header` | 54 | 58 | 40 | 65 |
| `Corner/direkt/2/schnell/Header` | 39 | 63 | 40 | 63 |
| `None/direkt/1/schnell/Curled` | 23 | 44 | 28 | 33 |
| `None/direkt/1/schnell/Placed` | 47 | 59 | 46 | 54 |
| `None/direkt/1/schnell/Power` | 87 | 74 | 63 | 81 |
| `None/kurz/1/mittel/Placed` | 55 | 63 | 58 | 48 |
| `None/kurz/1/mittel/Power` | 41 | 49 | 59 | 50 |
| `None/kurz/1/schnell/Placed` | 16 | 16 | 15 | 13 |
| `Penalty/direkt/1/schnell/Placed` | 46 | 46 | 41 | 43 |

## Technische Prüfungen und offene Abnahme

- **ME-04, QS-01 und QS-02.** Die beiden Simulationsstände sind `044c8b5` und `8173424`. Vor der Änderung scheiterten vier von elf neuen Fällen. Danach bestanden 389 gezielte Tests und nach neun weiteren Grenzfällen 398. Der vollständige Testlauf besteht beim Commit und beim entpackten Quellarchiv mit je 1 768 Tests. Die strenge Prüfung des Unity-Projekts für 6000.7.0f1 erfasst 233 Dateien ohne Fehler, Warnungen oder ungeprüfte Dateien. Die Prüfungen liefen auf Linux x64.
- **Reproduzierbarkeit.** Die Referenzpartie mit Startwert 42, Heim 1, Gast 2 endet in beiden Modi 0:0 bei 109 800 Schritten und 32 391 identischen Ereignissen. Die Ligapartie mit demselben Startwert hat andere Mannschaften. Alle 792 Spielverläufe in 4AK stimmen zwischen Voll- und Schnelllauf überein.
- **ME-81.** Alle 30 Szenen bestehen bei je 100 Versuchen ab den Startwerten 42, 1042 und 2242 sowie 500 Versuchen ab 2242. Die letzte Reihe enthält die 100 Versuche ab 2242. Die Hauptreihe umfasst zusätzlich 500 Stärkevergleiche, 27 Taktiken zu je 100 Spielen, 100 Pressingpaare sowie die Prüfungen der 51 Attribute und neun Anweisungen. Diese Experimente zählen nicht als Ligaspiele.
- **ME-07 und ME-83.** Die 200 technischen Wiedergaben aus 157 verschiedenen Partien erreichen die vorgesehenen Schritte mit unverändertem Verlauf. Die persönliche Beurteilung der Plausibilität bleibt offen. Die Messung über mindestens 10 000 Ligapartien bleibt der Endabnahme vorbehalten. In beiden vorliegenden Reihen scheitern bereits abgeschlossene Saisons an der Mustergrenze. Kein Grenzwert und keine Musterdefinition wurden verändert. Die Prüfung im Unity-Editor auf dem Mac steht aus.

**Nächster Prüfpunkt.** Bei den verbleibenden Rückgaben an der Seitenlinie den beobachteten Laufweg, den tatsächlichen Abstand zum Ball und die Schärfe der Ablage zusammen prüfen. Bei Team 9 die Position der Abwehr nach zentralen Ballgewinnen und die Wahl des Abschlusses von Spieler 449 untersuchen. Es gibt keine Vorgabe für die Wahl eines bestimmten Schützen oder einer Schussart.
