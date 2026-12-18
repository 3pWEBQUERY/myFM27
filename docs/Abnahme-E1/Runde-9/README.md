# 4K · Freistossmauer, Flanken und Abschlussposition

**Paket 4 bleibt gesperrt.** 56/73 erfüllt, 16 verfehlt, menschliche Sichtprüfung offen. In 4J waren 57 Kriterien erfüllt. Die Tore je Partie und die Strafraumquote kommen den Zielwerten näher. Die Heimsiegquote sinkt um 8,08 Prozentpunkte. Sieben abgeschlossene Team-Saisons überschreiten die Mustergrenze von 15 %. Auch ein längerer Lauf könnte diese Verstösse in denselben Serien nicht rückgängig machen.

[4J](Basis.md) · [4K](Kandidat.md) · [Vergleich](Vergleich.md) · [36 Tore im Debugger](Tore-4K.md)

## Die entscheidende Ecke im 2D-Debugger

Unter «Football Legacy → ME-82» die ganze Partie mit **Startwert 335**, Heim-ID 10, Gast-ID 11 und Zielschritt 88 782 starten. Der Zielschritt liegt vier Sekunden vor der Ausführung. Heimspieler 493 steht als Angreifer auf Platz 6 der internen Aufstellung. Ihm gegenüber steht Verteidiger 534 auf Platz 1. Die Plätze sind ab null gezählt und unterscheiden sich von den Rückennummern.

| Schritt | Beobachtung |
|---:|---|
| 88 862 | Team 10 führt die Ecke aus. |
| 88 863 | Der Verteidiger sieht den Angreifer bei 8,00 / 45,00 m. Beide setzen sich in Bewegung. |
| 88 874 | Er übernimmt die Deckung und richtet sein Laufziel weiterhin an dieser letzten Beobachtung aus. |
| 88 885 | Er sieht die Flanke erneut. Die gespeicherte Position des Angreifers liegt schon 4,607 m neben dessen tatsächlichem Ort. |
| 88 896 | Beim Kopfball liegt die gespeicherte Position 7,298 m daneben. Der Verteidiger ist 6,116 m vom Ball entfernt, der nächste verteidigende Feldspieler 4,847 m. |
| 88 908 | Der Ball überquert die Torlinie. |

Bei neun der 14 Kopfballtore aus auffälligen Eckballmustern hat der anfangs gegenüber aufgestellte Verteidiger den Schützen beim Abschluss als Deckungsziel. In sieben dieser neun Fälle hat er ihn seit dem ersten Schritt nach dem Eckball nicht mehr gesehen. Alle sieben betreffen Spieler 493. Die Protokolle vergleichen die letzte geschätzte Position vor der Bewegung mit der tatsächlichen Position nach dem jeweiligen Schritt. Die Auswahl umfasst nur die Treffer der betroffenen Muster.

Team 10 erzielt in Serie 3 fünf von 18 Toren nach derselben Eckballvariante. Bei je 46 ausgeführten Ecken pro Seite kommen alle fünf von einer Seite, vier durch 493. Über alle drei Serien erzielt das Team sieben Kopfballtore aus 174 Ecken der Zone 0 und acht aus 147 Ecken der Zone 2. Spieler 493 erzielt zwölf dieser 15 Tore. Die Daten belegen keine dauerhaft bevorzugte Seite. Die Nachprüfung umfasst alle 66 Spiele von Team 10 und sieben weitere Partien von Team 2 mit Kopfballtoren nach Ecken.

### Gegenprobe mit den Abschlüssen ohne Tor

Aus 3 503 ausgeführten Ecken entstanden 725 direkte Kopfballversuche der Angreifer, davon 108 Tore und 617 Versuche ohne Treffer. Die Gegenprobe umfasst alle zwölf Vereine. Unmittelbar vor dem Kopfball mussten letzte Berührung, Ballaktion und Flugdauer noch zur ursprünglichen Hereingabe passen. Der weiter gefasste Musterbericht zählt 111 Kopfballtore nach Ecken. Die drei zusätzlichen Treffer betreffen die Startwerte 157, 187 und 354. Darunter ist einer der 14 auffälligen Treffer, bei Startwert 157 in Schritt 17 400.

Die Tabelle erfasst nur Versuche, bei denen der anfangs gegenüber aufgestellte Verteidiger den Schützen im Kopfballschritt als Deckungsziel führte und ihn mindestens einmal nach der Ausführung gesehen hatte. 276 der 725 Versuche erfüllen diese Auswahl nicht. «Fehler» ist der Median des Abstands zwischen der geschätzten und der tatsächlichen Position des Angreifers.

| Letzte Sichtung | Versuche | Tore | Torquote | Luftduelle | Fehler |
|---|---:|---:|---:|---:|---:|
| Erster Schritt nach Ausführung | 196 | 32 | 16,33 % | 19 | 5,401 m |
| Später | 253 | 39 | 15,42 % | 37 | 0,701 m |

Der Positionsfehler unterscheidet sich deutlich, die Torquoten um weniger als einen Prozentpunkt. Von den 196 Fällen mit alter Sichtung betreffen 194 den Angriffsplatz 6. Spieler 493 erzielt dabei sieben Tore aus 16 Versuchen. Andere Schützen auf demselben Platz erzielen 25 aus 178. Die Gruppe von Spieler 493 ist klein und wurde aufgrund der auffälligen Tore untersucht. Aus diesen Daten lässt sich keine allgemeine Torwirkung einer Blickkorrektur ableiten. Für den nächsten Regeltest ist entscheidend, ob ein Verteidiger beim Lauf zur Flanke nach seinem Gegenspieler schaut, ohne dessen ungesehene Position zu kennen.

## Drei Ligaserien im Vergleich

Je Fassung spielten zwölf fiktive Schweizer Erstligisten dreimal eine vollständige Hin- und Rückrunde. Für jedes Spiel blieben Paarung, Startwert und Spieldaten gleich. Der Zwischenstand enthält die ersten kombinierten Korrekturen. Danach wurden Laufziele hinter der Torlinie ausgeschlossen und ein zweiter Suchblick nach ungesehenen Ablenkungen ergänzt. Die Taktiksuche des Zwischenstands wurde nach der Liga- und Stärkeprobe beendet. Ausschliesslich die Endfassung `215ef13` zählt für 4K.

| Messgrösse | 4J | Zwischenstand | 4K |
|---|---:|---:|---:|
| Tore | 922 | 945 | 991 |
| Tore je Partie | 2,328 | 2,386 | 2,503 |
| Heimsiege | 43,18 % | 36,36 % | 35,10 % |
| Schüsse | 10 015 | 10 044 | 10 152 |
| Aus dem Strafraum | 4 832 | 5 038 | 5 080 |
| Anteil aus dem Strafraum | 48,25 % | 50,16 % | 50,04 % |
| Schüsse aufs Tor | 3 029 | 3 059 | 3 202 |
| Verwertete Strafstösse | 65/89 | 40/60 | 54/65 |
| Ecken | 3 389 | 3 484 | 3 536 |
| Team-Saisons über 15 % | 10 | 7 | 7 |
| Höchster Musteranteil | 27,27 % | 21,05 % | 27,78 % |

Elf Muster überschreiten die Grenze in sieben Team-Saisons. Vier betreffen Ecken, drei direkte Freistösse, eines einen Strafstoss und drei das laufende Spiel. Sämtliche [36 Treffer aus 33 Partien](Tore-4K.md) sind mit Startwert und Zielschritt dokumentiert. Die [Messmethode](../../MESSPROTOKOLL-E1.md) und die Grenzwerte sind unverändert.

Die Heimmannschaften gewinnen 139 statt 171 Partien. 84 frühere Heimsiege entfallen und 52 kommen hinzu. Zu Hause liegen die erwarteten Tore in allen drei Serien höher. Von den Schüssen aufs Tor führen 457/1 664 zu einem Heimtor und 480/1 538 zu einem Auswärtstor. Hinzu kommen je 27 Treffer ohne zugeordneten Schuss. Die Heimteams gewinnen 18 statt 42 Partien mit mindestens drei Toren Vorsprung. Welcher Anteil der Verschiebung auf eine einzelne Regel entfällt, bleibt offen.

## Wirkung der Korrekturen

- **ME-03, ME-16, ME-50.** Die Mauer richtet sich an der Verbindung zur Tormitte aus und hält bei einem erkennbar anfliegenden Schuss die Position. In 4J lag bei 449 von 479 direkten Freistossschüssen nach 0,30 s mindestens einer der aktiven Abwehrplätze 1 bis 4 mehr als 30 cm von seinem Startort entfernt. In 4K sind es 0 von 471. Die mittlere Projektion der Startorte auf die Verbindung zur Tormitte sinkt von 9,631 auf 9,248 m. Direkt aus diesen Schüssen entstehen 31 statt 45 Tore. Die Ortsmessung allein belegt keinen einzelnen Block.
- **ME-10, ME-40, ME-42.** Feldspieler berücksichtigen beim Suchen der Flanke eine zwischenzeitliche Körperdrehung. Der Torhüter schätzt bei tiefen Flanken den Schnittpunkt mit seiner Position in Längsrichtung. Von 54 Toren ohne zugeordneten Schuss haben zehn eine Flanke als letzte Ballaktion, zuvor 20 von 53. Weitere 36 folgen auf eine Klärung. Alle 54 Torlinienübertritte aus 49 Partien wurden anhand des Verlaufs geprüft. Bei 13 kam die letzte Berührung vom gegnerischen Team.
- **ME-12.** Beim Vorwärtsdribbling zählt der mögliche Gewinn an Torgefahr bis zur nächsten Entscheidung. Im isolierten Versuch bei Startwert 63 entscheidet Spieler 25 im Schritt 32 617 bei gleicher Schussbewertung von 45 nun für den Lauf mit 47 Punkten. Elf Schritte später schiesst er aus 17,833 statt 19,825 m. Der Versuch betrachtet allein diese Änderung vor der Kombination mit den übrigen Korrekturen.

### Wo Abschlüsse verloren gehen

Über alle Schüsse liegt der Mittelwert bei 0,106 erwarteten Toren je Abschluss. Ausserhalb des Strafraums fallen bei 393,263 erwarteten Toren nur 93 Tore. Im Strafraum stehen 844 Treffer einer Schätzung von 683,270 gegenüber. Die Schätzung steuert die Torwertung nicht.

Für eine Zusatzprüfung wurde der nach dem Schussschritt noch fliegende Ball mit derselben Physik auf trockenem Platz weitergerechnet. Pfosten, Latte, Aufsetzer und Drehung wirken weiter. Weitere Spieler und spätere Unterbrechungen entfallen. Die Tabelle schliesst direkte Freistösse und Strafstösse aus. Die letzten vier Spalten beziehen sich jeweils nur auf die nachrechenbaren Fälle.

| Ort | Schüsse | Nachgerechnet | Ohne weitere Spieler ins Tor | Tatsächlich aufs Tor | Tore | xG |
|---|---:|---:|---:|---:|---:|---:|
| Ausserhalb | 4 601 | 4 487 | 715 | 790 | 61 | 346,486 |
| Im Strafraum | 5 015 | 4 863 | 1 816 | 2 007 | 782 | 611,571 |

Bei 3 273 der 4 487 nachgerechneten Abschlüsse von ausserhalb endet die Bahn seitlich des Tors hinter der Grundlinie. 354 weitere enden zwischen den Pfosten über der Latte. Sofortige Kontakte und Unterbrechungen können die Aufnahme eines Schusses in die Zusatzprüfung verhindern. Eine Parade kann auch einen vorbeifliegenden Ball betreffen. Eine Ablenkung kann eine ursprünglich ungenaue Flugbahn zum Tor führen. Die Zahlen liefern einen Ansatz zur Prüfung der seitlichen Streuung, ohne die Ursache eindeutig zu bestimmen.

## Prüfprotokoll

```text
Test Run Successful.
Total tests: 1000
     Passed: 1000
 Total time: 1.1656 Minutes
Bericht/report.md · 396 Partien je Modus · 56/73 Kriterien erfüllt · gesperrt.
```

- Der Testlauf stammt aus dem entpackten Quellarchiv unter Linux. Die Unity-CLI prüfte 233 Dateien ohne Warnung oder Fehler. Der [Status](../../STATUS.md) dokumentiert die weiteren Läufe und die neue Referenzpartie.
- Bei 396/396 Paarungen stimmen beide Modi und die separate Nachrechnung überein. Zusätzlich liefen 500 Stärkespiele. Die höchste Gruppe erreicht jetzt 103 Siege aus 112 Partien oder 91,96 %. Die Siegquoten steigen in allen fünf Gruppen.
- Alle 30 regulären Szenen ab 42 mit je 100 Versuchen und alle 30 Zusatzreihen ab 2242 mit je 500 Versuchen bestehen. Die ersten 100 der Zusatzreihe verfehlen in Szene 9 mit 2/100 die Mindestquote von 3 %. Die komplette Reihe erreicht 25/500.
- 51/51 Attribute und 9/9 Anweisungen wirken messbar. Bei 100 Pressingpaaren steigen 3/3 Messwerte. Die beste der 27 Taktiken mit je 100 Partien erreicht 46 % Siege.
- 200 Zielschritte aus 157 Partien wurden technisch reproduziert. Die menschliche Sichtprüfung, die Nachweise auf dem Mac und ein vollständiger Freigabelauf über mindestens 10 000 Partien je Fassung stehen aus. ME-07 und ME-83 sperren den weiteren Ausbau.
