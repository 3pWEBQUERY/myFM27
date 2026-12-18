# 4J · Parade, Abpraller und Laufentscheidung

**Die Match-Engine bleibt gesperrt.** 4J erfüllt 57 von 73 Prüfzeilen, 15 sind verfehlt, die menschliche Sichtprüfung ist offen. In 4I waren 60 erfüllt. In 396 Ligapartien steigen die Tore von 894 auf 922. Zugleich überschreiten zehn statt sechs Team-Saisons die Grenze von 15 % für wiederkehrende Angriffsmuster. ME-07 und ME-83 sperren die Freigabe und den Ausbau zur Karriere.

[4I](Basis.md) · [4J](Kandidat.md) · [Vergleich](Vergleich.md) · [Alle 39 betroffenen Tore in ME-82](Tore-4J.md)

## Was sich im Spiel ändert

Die Korrektur `82704d5` betrifft ME-10, ME-12, ME-30, ME-31, ME-41, ME-50 und ME-52. Die Tests und die Referenzpartie stehen im [Status](../../STATUS.md).

- Der Torhüter prüft die Flugabschnitte bis zum ersten erreichbaren Kontakt. So kann er den ankommenden Ball vor einem Pfostentreffer erreichen, ohne einen später nach aussen springenden Ball rückwirkend zu fangen. Bei einem waagrechten Schuss lag die berechnete Fanghöhe vor der Korrektur bei 807 statt 800 mm. Die neue Berechnung verwendet die Bewegung bis zum Kontakt und ergibt 800 mm.
- Beim Elfmeterschiessen beendet eine sichere Parade den Versuch im Schritt des Fangens. Ein abgewehrter, weiter fliegender Ball bleibt im Spiel.
- Beim Weiterdribbeln schätzt der Angreifer, ob ein bekannter Verfolger zurückfällt. Im isolierten Vergleich bei Startwert 44, Team 3 gegen 10, entscheidet Spieler 502 in Schritt 28 203 aus 26,794 m Torlinienabstand. Trotz gleicher Positionen und Geschwindigkeiten steigt die Bewertung für den Lauf von 35 auf 43 Punkte, jene des Schusses bleibt bei 38. Er schiesst elf Schritte später. Dieser Einzelfall stammt aus der isolierten Korrektur vor den weiteren Änderungen am Torwart.

## Drei Serien im Vergleich

Zwölf Vereine der obersten Schweizer Liga spielen je Serie 132 Paarungen. Startwerte 42 bis 437, Vereinszuordnung und Spieldaten sind für alle drei Fassungen identisch. Im Zwischenstand waren die Verfolger und die Abpraller korrigiert. Danach folgten die geraden Flugbahnen und der Abschluss eines gehaltenen Elfmeters. Die Taktiksuche des Zwischenstands wurde nach der Ligamessung und den Stärkespielen gestoppt. In die Bewertung von 4J fliessen ausschliesslich die Ergebnisse der letzten Fassung ein.

| Beobachtung | 4I | Zwischenstand | 4J |
|---|---:|---:|---:|
| Tore | 894 | 892 | 922 |
| Tore je Partie | 2,258 | 2,253 | 2,328 |
| Schüsse | 9 956 | 9 940 | 10 015 |
| Aus dem Strafraum | 4 746 | 4 675 | 4 832 |
| Anteil aus dem Strafraum | 47,67 % | 47,03 % | 48,25 % |
| Schüsse aufs Tor | 2 984 | 2 983 | 3 029 |
| Verwertete Strafstösse | 50/64 | 55/69 | 65/89 |
| Ecken | 3 515 | 3 344 | 3 389 |
| Team-Saisons über 15 % | 6 | 10 | 10 |
| Höchster Musteranteil | 25,00 % | 23,81 % | 27,27 % |

Mit 43,18 % liegen die Heimsiege im Zielbereich. Die Unentschieden liegen mit 28,54 % darüber. Die Strafraumquote bleibt unter den geforderten 55–65 %. In der stärksten Gruppe gewinnen die Favoriten 97 von 112 Begegnungen, gefordert sind mindestens 90 %. Die [Einzelwerte](Kandidat.md) zeigen auch die Abweichungen bei Fouls, Karten, Standards und Torverteilung.

Von den 5 183 Abschlüssen ausserhalb des Strafraums führen 118 zu Toren. Die vor dem Schuss berechnete Schätzung summiert sich auf 403,808 erwartete Tore. Im Strafraum stehen 751 Tore einer Schätzung von 666,372 gegenüber. Der Durchschnitt von 0,107 erwarteten Toren je Schuss erfüllt den Zielkorridor, verschleiert aber die gegenläufigen Abweichungen. Ob dies vor allem an der Schätzung, der Schussauswahl oder der Ausführung liegt, ist offen. Die Schätzung beeinflusst keine Torentscheidung.

## Wiederholte Angriffe

Von den zwölf Überschreitungen entfallen vier auf direkte Freistösse, vier auf Ecken und vier auf laufendes Spiel. Acht der zehn betroffenen Team-Saisons enden mit höchstens 19 Toren. Team 2 erzielt in Serie 3 drei von elf Toren nach zwei bis vier Pässen aus der Mitte, mit mittlerer Angriffsdauer und Abschluss mit der Innenseite. Die [Startwerte 358, 385 und 392](Tore-4J.md) führen im Debugger zu diesen drei Angriffen. Das [Prüfverfahren](../../MESSPROTOKOLL-E1.md) bleibt unverändert.

In 4J entstehen 869 Tore aus zugeordneten Schüssen. Die übrigen 53 Tore aus 47 Partien wurden separat nachgespielt. 31 haben als letzte Ballaktion eine Klärung, 20 eine Flanke, eines ein Halten und eines einen Pass in den Lauf. Bei 13 dieser 53 Treffer stammt die letzte Berührung vom anderen Team. Die Positionsdaten zeigen in allen 53 Fällen, dass die Ballmitte mehr als 110 mm hinter der Torlinie lag. Das ist ein technischer Nachweis des Übertritts. Ob die Szene fussballerisch plausibel aussieht, bleibt zu beurteilen.

Zwei Fehler der separaten Nachrechnung wurden korrigiert. Tore ohne Schuss erhalten keinen Schusszeitpunkt aus einer früheren Aktion. Beim letzten Kopfball vor der Pause in Partie 407 gilt die Richtung vor dem Seitenwechsel. Die unabhängige Auswertung findet damit wie die Engine 15 von 27 Schüssen im Strafraum. Die Spielverläufe und Zielwerte blieben dabei unverändert.

## Prüfung

```text
Test Run Successful.
Total tests: 965
     Passed: 965
 Total time: 50.4231 Seconds
Bericht/report.md · 396 Partien je Modus · 57/73 Kriterien erfüllt · gesperrt.
```

- Voll- und Schnelllauf sowie die erneute Berechnung der Verläufe stimmen bei 396 von 396 Ligapartien überein. Die zusätzliche Stärkeprüfung umfasst 500 weitere Partien.
- 30/30 Szenen bestanden bei je 100 Versuchen ab 42, ebenso bei je 500 ab 2242. Betrachtet man ab 2242 nur die ersten 100, erreicht Szene 9 wie schon bei 4I lediglich 2/100 bei einer Mindestquote von 3 %. Regulär waren es 3/100, in der ganzen Zusatzreihe 25/500.
- 51/51 Attribute und 9/9 Anweisungen sind messbar. 3/3 Pressingwerte erreichen die Vorgabe bei 100 Spielpaaren. Bei den 27 Taktiken zu je 100 Partien gewinnt die erfolgreichste 45 %.
- 200 Zielschritte aus 157 Partien wurden technisch reproduziert. Die Beurteilung der 200 Szenen durch einen Menschen, die Prüfung im Unity-Editor auf dem Mac und der Freigabelauf über mindestens 10 000 Partien je Fassung stehen aus.

Die zehn abgeschlossenen Team-Saisons über 15 % bleiben auch bei zusätzlichen Partien verfehlt. Deshalb folgt auf diesen Entwicklungsstand kein Freigabelauf. Für die nächste Korrektur sind die direkten Freistösse und die Kopfballtore nach Ecken besonders relevant. Zusammen verursachen sie acht von zwölf Überschreitungen.
