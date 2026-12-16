# Paket 4 · Was die Verteidiger bei Eckbällen sehen

**4G bleibt gesperrt.** In der Stichprobe sehen nach der Ausführung jeder Ecke alle verteidigenden Feldspieler den Ball. Trotzdem entfallen bei Team 12 sieben von 31 Saisontoren auf dieselbe Variante. Das sind 22,58 %. Die Obergrenze beträgt 15 % für jede einzelne Mannschaft und Saison.

[Messung 4F](Basis.md) · [Messung 4G](Kandidat.md) · [Direkter Vergleich](Vergleich.md) · [Alle 31 betroffenen Tore im Debugger](Tore-4G.md)

## Fehler und Korrektur

[Die vier Tore von Team 2 in 4F](../Runde-4/README.md) liessen sich mit den Startwerten 76, 94, 104 und 155 reproduzieren. Bei der Spielfortsetzung war der nächste Schulterblick schon überfällig. Dadurch wandten sich alle 40 beobachteten Feldspieler im ersten Schritt nach der Ecke gleichzeitig ab. Die Auswertung aller 66 Partien von Team 2 in drei Serien erfasst beide Mannschaften und nur tatsächlich ausgeführte Ecken. Für jede Partie stimmt die Prüfsumme des gesamten Verlaufs mit dem jeweiligen Laborlauf überein.

| Im ersten Rechenschritt nach der Ecke | 4F | 4G |
| --- | ---: | ---: |
| Ausgeführte Ecken | 556 | 575 |
| Alle Feldspieler der Abwehr blicken weg und kennen die Ballposition nicht | 542 | 0 |
| Alle Feldspieler der Abwehr sehen den Ball | 0 | 575 |
| Mindestens ein Angreifer wird im Strafraum aus höchstens 2 m gedeckt | 4 | 575 |
| Einzelne Beobachtungen mit Sicht auf den Ball | 14 von 5 544 | 5 720 von 5 720 |

Nach der Unterbrechung beginnt die Wahrnehmung nun in Körperrichtung. Der Verteidiger kann ein erreichbares Zuspiel abfangen. Bei der Deckung schützt er den Weg zum Tor und berücksichtigt die Seite der Hereingabe. Er übergibt seinen Gegenspieler nur an einen sichtbaren, näheren Mitspieler auf der Torseite, der auch nach vier weiteren Schritten voraussichtlich noch in Reichweite bleibt. Beim Torhüter basiert die kurze Fortschreibung einer verdeckten Flugbahn auf der letzten Beobachtung. Ist der Schussweg blockiert, berücksichtigt der Schütze auch die andere sichtbare Torecke.

**Kontrollversuch mit gleichen Ausgangslagen.** Da sich die realen Spielverläufe ändern, wurden zusätzlich für alle 66 Paarungen beide Angriffsrichtungen und Eckfahnen geprüft. Bei 264 von 264 Paaren stimmten Aufstellung, Startwert und Ballimpuls überein. In 4F sahen 0 von 2 640 Feldspielern und 0 von 264 Torhütern den Ball im ersten Schritt. In 4G sahen ihn alle. Es gab 1 056 Fälle von enger Deckung im Strafraum statt zuvor null. Diese isolierten Versuche zählen ausschliesslich für die erste Reaktion.

## Vergleich über drei vollständige Serien

Beide Builds verwenden die [festgelegte Messmethode](../../MESSPROTOKOLL-E1.md), dieselben Spieldaten und die Startwerte 42 bis 437. Die erste Schweizer Liga umfasst zwölf Mannschaften mit je 22 Spielen pro Serie. Die Zahlen gelten pro Modus. Für Grenzwerte zählen die ungerundeten Werte.

| Messgrösse | 4F · 13273b1 | 4G · 94283fc | Ziel |
| --- | ---: | ---: | ---: |
| Ligapartien je Modus | 396 | 396 | ≥ 10 000 |
| Tore | 1 114 | 1 074 | |
| Tore pro Partie | 2,813 | 2,712 | 2,6–3,0 |
| Heimsiege | 41,16 % | 43,94 % | 42–46 % |
| Unentschieden | 24,75 % | 28,28 % | 23–27 % |
| Auswärtssiege | 34,09 % | 27,78 % | 28–33 % |
| Partien ohne Tore | 6,57 % | 9,09 % | 6–9 % |
| Strafstösse pro Partie | 0,250 | 0,230 | 0,25–0,35 |
| Verwandelte Strafstösse | 74,75 % | 71,43 % | 74–80 % |
| Standardtore | 28,46 % | 30,82 % | 25–32 % |
| Kopfballtore | 15,35 % | 17,41 % | 14–20 % |
| Team-Saisons über 15 % | 7 von 36 | 7 von 36 | 0 |
| Betroffene Mustergruppen | 9 | 7 | 0 |
| Höchster Anteil eines Musters | 28,57 % | 22,58 % | ≤ 15 % |
| Abweichende Verläufe zwischen den Modi | 0 | 0 | 0 |

Zwischen den Builds änderten sich alle 396 Verläufe. Mehrere Regeln wurden gemeinsam korrigiert. Aus dem Vergleich der Tore allein lässt sich die Wirkung einer einzelnen Änderung nicht bestimmen. Der höchste Musteranteil ist gesunken, gleichzeitig verfehlt 4G mehr statistische Vorgaben. Bei keinem Team beruhen die Überschreitungen auf einer Saison mit weniger als sieben Treffern.

## Woran es bei Team 12 noch scheitert

Fünf der sieben Überschreitungen in 4G folgen auf Ecken. Die übrigen zwei entstehen bei schnellen zentralen Angriffen aus dem laufenden Spiel. Die grösste Überschreitung betrifft Serie 1. Team 12 führte dort 136 Ecken aus. Bei 37 folgte ein Abschluss. In 17 Fällen schoss der ursprünglich anvisierte Spieler und in 36 Fällen der tatsächliche Empfänger. In 4F waren es fünf und 20 von 25 Abschlüssen nach 124 Ecken.

**Korrektur der Messung.** Bei Ballkontakt überschreibt die Engine im Passereignis den geplanten Zielpunkt und Empfänger mit den tatsächlichen Werten. Beim ersten Auslesen nach dem Kontakt lagen 71 von 136 Zielen ausserhalb der bei der Ausführung möglichen Angaben. Die erneute Messung liest die Zielangabe direkt bei der Ausführung und die Kontaktangabe gesondert. Alle 136 Ziele in 4G und alle 124 Ziele in 4F liegen jetzt im erwarteten Bereich. Auch für [Team 2 in 4F](../Runde-4/README.md) wurden alle 200 Ecken neu ausgewertet. Die Ergebnisse, Torzeitpunkte und Verlaufsprüfsummen sind unverändert.

Bei der häufigsten Variante folgt auf die Ecke aus Zone 2 nach einem Pass ein Innenseitenschuss. Die letzte Spalte misst den Abstand des Balls zum nächsten gegnerischen Feldspieler bei der Annahme. Der Torhüter ist dabei ausgeschlossen. Zwischen Annahme und Schuss liegen 10 bis 14 Rechenschritte von je 50 ms.

| Startwert | Zielschritt | Eckschütze | Geplant | Empfänger und Torschütze | Annahme | Abstand bei Annahme |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 42 | 108239 | 597 | 602 | 602 | 108358 | 2,969 m |
| 48 | 14653 | 607 | 602 | 608 | 14784 | 2,906 m |
| 54 | 105012 | 602 | 606 | 606 | 105135 | 2,436 m |
| 114 | 92621 | 606 | 602 | 604 | 92751 | 2,121 m |
| 126 | 105480 | 597 | 602 | 602 | 105599 | 1,655 m |
| 138 | 22615 | 602 | 607 | 607 | 22734 | 2,680 m |
| 150 | 32135 | 602 | 607 | 607 | 32257 | 2,695 m |

Fünf verschiedene Spieler erzielen diese sieben Treffer. Bei jeder Ausführung steht der nächste Verteidiger 1,15 m vom späteren Torschützen entfernt. Im ersten Schritt ist dem Angreifer mindestens ein Verteidiger zugeordnet. **Berichtigung in 4H.** Unmittelbar vor dem Kontakt liegt die Höhe der sieben Bälle zwischen 439 und 1 352 mm. Alle sieben springen vorher einmal auf. Der zunächst gemessene Wert von 110 mm beschreibt den Zustand unmittelbar nach der Annahme. Der Abstand zum nächsten gegnerischen Feldspieler überschreitet dann bereits die 1,50 m, innerhalb derer die Engine überhaupt einen Kontakt prüft. Das erklärt, warum in diesem Schritt kein Feldspieler eingriff. Als Nächstes ist zu prüfen, wann auf dem Weg von der Ausführung zur Annahme ein Abfanglauf möglich war.

## Prüfstand

**65 von 73 Kriterien erfüllt, sieben verfehlt, eines offen.** 4F erfüllte 68 von 73. Bei 4G endeten 174 Partien mit Heimsieg, 112 unentschieden und 110 mit Auswärtssieg. Je ein Kriterium verfehlen die Anzahl Ligapartien, die Unentschieden, die Auswärtssiege, die torlosen Spiele, die Anzahl und Verwertung der Strafstösse sowie die Musterhäufigkeit.

Die 30 Szenen bestanden mit je 100 Wiederholungen. Die 51 Attributprüfungen, neun Anweisungen und drei Pressingwerte bestanden ebenfalls. Die erfolgreichste von 27 Taktiken gewann 45 von 100 Partien. 500 zusätzliche Stärkespiele, 100 Pressingpaare und die Taktikspiele zählen jeweils nur für die eigene Prüfung.

Die 31 Tore über der Mustergrenze stammen aus 30 Partien. Separat erreichten alle 200 automatischen Wiedergaben den vorgegebenen Schritt. Sie betreffen 157 unterschiedliche Partien mit 438 Toren. Die menschliche Beurteilung aller 200 Szenen bleibt offen. Zulässig sind höchstens vier unplausible Szenen.

Die ersten drei vollständigen Serien verfehlen die Mustergrenze bereits für einzelne Teams. Weitere Serien mit demselben Build und denselben Starteingaben können diese Überschreitungen nicht ausgleichen. Der vollständige Lauf mit mindestens 10 000 Ligapartien je Modus steht für den nächsten geeigneten Kandidaten aus. Die Prüfung im Unity-Editor und der Gerätenachweis auf dem Mac sind ebenfalls offen. ME-07 und ME-83 sperren die Übernahme.

## Testausgabe

Auszug aus dem Release-Lauf unter Linux mit `bash scripts/test.sh` für 4G

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Partie 42 · 111320 Schritte · 32343 Ereignisse · 2:1 · 5E918120597620C46B1D264D39DC24628E7BADA7B2A2D9B52F76904E93F16EAB
Test Run Successful.
Total tests: 814
     Passed: 814
 Total time: 1.0013 Minutes
```

Die 56 zusätzlichen Tests prüfen die Sicht nach Unterbrechungen, die Deckung, die Einschätzung des Torhüters und die Wahl der Schussseite. Im frisch entpackten Quellstand bestanden wieder 814 Tests in 50,0054 Sekunden. Die Unity-CLI prüfte 233 Dateien ohne Fehler oder Warnung.
