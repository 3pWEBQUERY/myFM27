# 4Z · Deckung bei Flanken

**66 von 73 Kriterien erfüllt, 6 verfehlt, eine Sichtprüfung offen.** Gegenüber 4Y steigt die Zahl der erfüllten Kriterien von 63 auf 66. Die Verteidiger bleiben in den gezielten Lauftests näher beim Angreifer. In den 474 wiederholten Ecken gibt es weniger direkte Kopfballabschlüsse und gleich viele Tore. **Paket 4 bleibt gesperrt.** Es gelten die unveränderten [Messregeln](../../MESSPROTOKOLL-E1.md).

[Stand 4Y](Basis.md) · [Stand 4Z](Kandidat.md) · [Build-Vergleich](Vergleich.md) · [41 Tore der Hauptmessung](Tore-4Z.md) · [33 Tore der Gegenprobe](Tore-Gegenprobe.md)

## Drei Partien zum Nachspielen

Im Unity-Editor «Football Legacy → ME-82» öffnen. Die ganze Partie wählen, die Werte eintragen und «Neu starten» drücken. Ab dem Zielschritt mit «Einzelschritt» oder «Abspielen» fortfahren. Ein Schritt entspricht 50 ms. Die Beispiele gelten für das unveränderte Projekt 4Z.

| Startwert | Heim-ID | Gast-ID | Zielschritt | Beobachtung |
| ---: | ---: | ---: | ---: | --- |
| 84 | 8 | 12 | 61999 | Bei 62079 tritt Spieler 607 die Ecke. Bei 62087 ist Verteidiger 377 nur 947 mm von Spieler 602 entfernt. Als 602 bei 62123 zum Tor köpft, sind ihm fünf Bewacher zugeteilt. Der nächste steht 2 667 mm entfernt. |
| 94 | 2 | 5 | 40426 | Der Angriff beginnt bei 40506. Nach einem Pass in den Fuss und einem Steilpass trifft Spieler 77 mit Vollspann bei 40667. Ab Zielschritt 59350 beginnt bei 59430 ein zweiter Torangriff desselben Musters mit zwei Pässen in den Fuss. |
| 206 | 4 | 8 | 87981 | Spieler 395 schiesst bei 88136 mit Vollspann, der Ball ist bei 88158 im Tor. Zielschritt 103000 führt zum zweiten Tor desselben Schützen nach demselben Muster. |

Die fünf Zielschritte und die anschliessenden Abschlüsse wurden im .NET-Labor einzeln nachgespielt. Alle fünf Endprüfsummen stimmen mit dem jeweiligen vollständigen Spiel überein. Die Ausgabe steht in `Sprung/Beispiele.log` im Berichtsarchiv.

## Warum die Deckung abreisst

In 4Y lag der Zielpunkt für einen Verteidiger während einer Flanke vier Schritte vor der gesehenen Position des Angreifers, mit einem Versatz zur tor- und ballseitigen Schulter. Wenn der Spieler erst nach neun Schritten erneut hinsieht, kann er am alten Ziel bereits bremsen, während der Angreifer weiterläuft.

4Z berücksichtigt das zuletzt gesehene Lauftempo, die Reaktionszeit und den eigenen Bremsweg. Das gilt bei einer frischen Sichtung, höchstens 980 mm Entfernung und Laufrichtungen, die höchstens 45 Grad auseinanderliegen. Der Vorlauf ist durch die Antizipation begrenzt. Das Tempo bleibt innerhalb der individuellen Höchstgeschwindigkeit. Die Bewegung verwendet dieselben Grenzen für Beschleunigung und Abbremsen wie zuvor. Die Entscheidung erhält keine Information über ungesehene Richtungswechsel.

In acht gespiegelten Tests mit 3,6 und 4,8 m/s betrug der grösste Abstand bis zum nächsten Blick zuvor 1 429 bis 1 493 mm. In 4Z sind es 814 bis 821 mm. Die Grenze für das Kopfballduell beträgt 980 mm.

## Was bei derselben Ecke passiert

Die Hauptreihe von 4Y enthielt 474 Ecken, bei denen die erste Berührung ein Kopfballabschluss war. Für jede dieser Ecken liefen zwei Kopien der Partie zunächst mit der bisherigen Regel. Bis einschliesslich des Eckstosses stimmten alle 474 Zwischenprüfsummen überein. Erst ab dem Folgeschritt war die neue Regel im zweiten Durchlauf aktiv. Alle 396 alten Partien wurden zusätzlich bis zum Schluss mit den ursprünglichen Prüfsummen abgeglichen.

| Beobachtung bei den ausgewählten 474 Ecken | 4Y | Mit neuer Regel ab der Ecke |
| --- | ---: | ---: |
| Kopfballabschlüsse beim ersten Kontakt | 474 | 455 |
| Tore unmittelbar aus diesen Kopfballabschlüssen | 77 | 77 |
| Kopfballabschlüsse in den 40 auffälligen Situationen | 40 | 40 |
| Tore aus diesen 40 Abschlüssen | 9 | 10 |

Fünf frühere Tore entfielen, fünf kamen hinzu. Bei 453 Ecken köpfte derselbe Spieler im selben Schritt. Nur dafür ist der Abstand im Moment des Kopfballs direkt vergleichbar. In 41 Fällen stand der nächste gegnerische Feldspieler näher, in 382 gleich weit und in 30 weiter entfernt. Die Zahl der Abstände über zwei Meter sank von 59 auf 55. Die 474 Ausgangslagen wurden anhand der Kopfballabschlüsse von 4Y ausgewählt. Neue Kopfballchancen nach anderen Ecken sind nur in der vollständigen Messreihe enthalten.

### 40 Fälle mit verlorenem Anschluss

In diesen Fällen deckte der nächste gegnerische Feldspieler den Angreifer in 4Y zunächst aus höchstens einem Meter Entfernung. Beim Kopfball waren alle gegnerischen Feldspieler mehr als zwei Meter entfernt. Die neue Messung verfolgt in jedem Fall genau den Bewacher mit dem geringsten Abstand während dieser Deckung. Eine Wiederholung aus dem Quellarchiv bestätigte die 40 Vergleiche aus 38 Partien.

| Entscheidung dieses Bewachers für den untersuchten Angreifer | Fälle |
| --- | ---: |
| Neuer Vorlauf mindestens einmal benutzt | 13 |
| Bei frischer Sichtung mit dieser Zuordnung stets weiter als 980 mm entfernt | 14 |
| Nah genug, aber stillstehend oder Laufrichtung ausserhalb des Bereichs | 8 |
| Keine frische Sichtung mit dieser Zuordnung | 5 |

In 39 Fällen köpfte derselbe Spieler zum selben Zeitpunkt. Viermal lag dann der nächste Gegner höchstens zwei Meter entfernt. Sechsmal waren die beiden untersuchten Spieler nur zwischen den Entscheidungen des Bewachers innerhalb von 980 mm. Der Befund rechtfertigt keine automatische Kenntnis eines verdeckten Gegenspielers.

**Beispiel aus dem Paarvergleich.** Bei Startwert 249 in 4Y beginnt die Ecke in Schritt 98374. Verteidiger 482 sieht Spieler 229 bei 98387 und verwendet im Versuch elf Schritte Vorlauf. Bei 98399 ist die letzte Sichtung zwölf Schritte alt. Beim Kopfball in Schritt 98407 sinkt der Abstand von 3 007 auf 1 701 mm. Der Angreifer trifft in beiden Varianten. Diese Ausgangslage gehört zum Verlauf von 4Y und lässt sich mit dem Paarvergleich im Berichtsarchiv nachstellen. Für den normalen Debugger in 4Z gelten die Beispiele oben.

## Zwei vollständige Spielreihen

| Kennzahl | 4Y ab 42 | 4Z ab 42 | 4Y ab 1042 | 4Z ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Tore | 943 | 989 | 979 | 963 |
| Tore je Partie | 2,381 | 2,497 | 2,472 | 2,432 |
| Heimsiege / Remis / Auswärtssiege | 173 / 94 / 129 | 176 / 95 / 125 | 168 / 97 / 131 | 181 / 83 / 132 |
| Torlose Partien | 39 | 27 | 40 | 40 |
| Schüsse / davon aufs Tor | 9 140 / 2 926 | 9 247 / 3 029 | 9 035 / 3 015 | 9 072 / 3 011 |
| Schüsse im Strafraum | 5 060 (55,36 %) | 5 201 (56,25 %) | 5 114 (56,60 %) | 5 149 (56,76 %) |
| Kopfballtore | 137 (14,53 %) | 173 (17,49 %) | 171 (17,47 %) | 125 (12,98 %) |
| Ecken | 3 028 | 3 117 | 3 164 | 3 096 |
| Standardtore inkl. Strafstössen | 208 | 232 | 220 | 196 |
| Tore nach Ecken / direkten Freistössen | 92 / 46 | 110 / 43 | 111 / 33 | 79 / 36 |
| Verwandelte / ausgeführte Strafstösse | 70 / 86 | 78 / 102 | 76 / 93 | 81 / 103 |
| Fouls | 7 963 | 7 883 | 7 935 | 8 057 |
| Team-Saisons über 15 % von 36 | 8 | 8 | 9 | 7 |
| Muster über 15 % / Tore daraus | 8 / 31 | 9 / 41 | 13 / 41 | 8 / 33 |
| Grösster Anteil eines Musters | 33,33 % | 41,67 % | 30,00 % | 23,53 % |

Die erste Messung endete ohne Bericht. Nach Prüfung aller Eingaben lief die Hauptmessung mit denselben Startwerten und denselben Binärdateien vollständig durch. Ausschliesslich dieser abgeschlossene Lauf zählt. Beide Reihen umfassen je drei volle Serien à 132 Partien der obersten Schweizer Liga. Bei identischen Eingaben zwischen 4Y und 4Z änderten sich in beiden Reihen sämtliche 396 Verläufe. Innerhalb jeder Version stimmen Voll- und Schnelllauf in beiden Reihen überein.

In der Hauptreihe liegen die Zahl der Strafstösse, die Verwertungsquote, der Anteil torloser Partien und der Anteil der Tore nach der Pause jetzt im Zielbereich. Die Foulzahl fällt knapp unter die Vorgabe. In der Gegenprobe verfehlen zusätzlich zu den wiederholt zu niedrigen Tor-, Eckball- und Standardwerten die Quoten für Unentschieden, Auswärtssiege, torlose Partien und Kopfballtore ihre Korridore.

**Ecken im regulären Verlauf.** In 4Z wurden von 3 117 zugesprochenen Ecken 3 087 ausgeführt. Aus 506 Kopfballabschlüssen beim Erstkontakt entstanden 95 Tore gegenüber 77 aus 474 in 4Y. Die Zahl der Fälle mit verlorenem Anschluss sank von 40 auf 30, darunter sieben Tore. Bei 156 der 506 Abschlüsse waren dem Kopfspieler mindestens zwei Verteidiger zugeordnet. Beim Beispiel mit Startwert 84 waren es fünf. Eine eingetragene Zuordnung sagt noch nichts darüber aus, ob ein Verteidiger tatsächlich nah genug für das Duell ist.

## Warum sich manche Torangriffe wiederholen

**Team 2, erste Serie.** Fünf von zwölf Treffern beginnen in der Mitte, enthalten zwei bis vier Pässe, dauern mindestens sieben und weniger als 18 Sekunden und enden mit Vollspann. Die fünf tatsächlichen Passfolgen sind unterschiedlich. Die vorab definierte Messung zählt sie alle zur selben Gruppe. Damit ist die Grenze von 15 % für diese abgeschlossene Serie bereits überschritten. Weitere Serien können diese Überschreitung nicht rückgängig machen.

**Team 8, zweite Serie.** Spieler 395 erzielt neun von 39 Toren mit Vollspann nach einem schnellen Angriff aus der Mitte. Sechs davon fallen ohne Pass, drei nach einem Pass. Bei sieben der neun Schüsse liegt der anvisierte Punkt mehr als 13,5 Meter vom Ball entfernt. Alle neun Angriffe beginnen mit einem Ballgewinn.

Eine zusätzliche Aufzeichnung erfasst alle 820 Abschlüsse von Team 8 in der Hauptreihe und alle 841 in der Gegenprobe. Die Prüfsummen aller 132 betroffenen Partien entsprechen dem unveränderten Labor. Die folgende Tabelle betrachtet die beiden häufigsten Schützen mit dem Fuss ohne direkten Standard. Die Distanz wird vor dem Kontakt vom Ball zum Zielpunkt gemessen.

| Spieler | Technik | Reihe | Bis 13,5 m, davon Vollspann | Über 13,5 m, davon Vollspann | Davon aufs Tor | Davon Tore |
| ---: | ---: | --- | ---: | ---: | ---: | ---: |
| 395 | 8 | Ab 42 | 39 von 84 | 315 von 315 | 65 | 18 |
| 395 | 8 | Ab 1042 | 29 von 81 | 311 von 311 | 58 | 8 |
| 396 | 12 | Ab 42 | 1 von 80 | 181 von 181 | 46 | 13 |
| 396 | 12 | Ab 1042 | 2 von 78 | 205 von 205 | 57 | 7 |

**Nächster Test zu ME-32.** Die Auswahl in `Kicking.Shot` gibt bei mehr als 13,5 m für Spieler mit Technik unter 13 vorzeitig Vollspann zurück. Bei allen 1 012 untersuchten Distanzschüssen dieser beiden Spieler galt die Regel. Anlauf, Körperstellung und Druck können die Wahl in diesem Zweig nicht mehr beeinflussen. In der Gegenprobe überschreitet Team 8 trotzdem keine Mustergrenze. Der nächste Vergleich soll dieselben Spielsituationen auf beiden Seiten der Distanzgrenze untersuchen und die Qualität der Abschlüsse einbeziehen. Die Beobachtung allein beweist keine Ursache für sämtliche Musterüberschreitungen.

## Was der Freigabe fehlt

| Kriterium der Hauptmessung | Messwert | Vorgabe |
| --- | ---: | ---: |
| Partien der obersten Liga | 396 | ≥ 10000 |
| Tore je Partie | 2,497475 | 2,6–3 |
| Fouls je Team | 9,953283 | 10–13 |
| Ecken je Team | 3,935606 | 4,5–5,5 |
| Standardtore inkl. Strafstösse | 23,458038 % | 25–32 % |
| Häufigstes Muster je Team und Saison | 41,666667 % | 0–15 % |

Die menschliche Sichtprüfung ist ausserdem offen. In der Hauptreihe wurden 200 zufällig ausgewählte Zielschritte aus 157 verschiedenen Partien mit insgesamt 410 Toren technisch reproduziert. Die Sichtprüfung darf höchstens vier unplausible Szenen ergeben. Die 500 Stärkespiele, die Gegenprobe und die Taktikläufe werden nicht auf die geforderten 10 000 Ligapartien je Modus angerechnet. ME-07 und ME-83 sperren die Übernahme, bis sämtliche Vorgaben erfüllt sind.

## Nachweise

- **ME-04, ME-10, ME-16, ME-20, ME-25 und QS-01.** Zwölf der 18 neuen Tests scheiterten auf dem alten Stand. Alle 435 gezielten Tests bestanden nach der Änderung. Der Prüfbuild, die Prüfung beim Commit und der Test des entpackten Quellarchivs bestanden jeweils mit 1 561 Tests.
- **QS-02.** Bei der ersten Gesamtprüfung scheiterten zwei Tests. Die neue Referenzpartie mit Startwert 42 und den Teams 1 und 2 ergab zweimal unabhängig 111 880 Schritte und 32 333 identische Ereignisse bei 3 zu 1. Beim Laborspiel mit Startwert 42 und den Teams 12 und 1 lag der Ball bei Schritt 32007 jetzt frei. Der Test zur Ballabgabe nach dem Abschirmen stellt deshalb die vorherige Lage mit Spielern 24, 25 und 600 gezielt her. Er scheitert mit der fehlerhaften Ballabgabe aus 4X und besteht in 4Z. Alle acht gezielten Tests zum Abschirmen bestehen.
- **ME-80 und ME-81.** Alle 30 Szenen bestanden mit je 100 Versuchen ab 42 und ab 1042. Ab Startwert 2242 bestanden alle 30 sowohl bei 100 als auch bei 500 Versuchen. Die ersten 100 Versuche sind in den 500 enthalten. Die Siegquoten der stärkeren Mannschaft steigen in allen fünf Stärkeklassen an. Bei mehr als 35 Punkten Unterschied gewinnt sie 107 von 112 Partien.
- **ME-05 und Kapitel 11.9.** Alle 51 Attribute, neun Anweisungen und 100 Pressingpaare bestehen ihre Prüfungen. Bei stärkerem Pressing steigt die mittlere Ballgewinnhöhe von 42,31 auf 47,20 m. Die Gegner stehen 2,32 statt 1,67 Mal je Spiel im Abseits. Hinter der Abwehr bleiben 32,78 statt 28,70 m. Die beste der 27 Taktiken gewinnt 50 von 100 Partien. Zulässig sind bis zu 60 Siege.
- **ME-82 und ME-83.** Die Messung und die technische Wiedergabe erfolgten unter Linux x64 mit .NET 8. Die strikte Unity-Projektprüfung für 6000.7.0f1 meldete bei 233 Dateien null Fehler und null Warnungen. Die Prüfung in Unity auf dem Mac, der Gerätevergleich und die Leistungsbudgets bleiben offen. Die separaten Prüfberichte enthalten die Originalausgaben sowie `LESEN.md` und `Pruefen.sh` zur Kontrolle.
