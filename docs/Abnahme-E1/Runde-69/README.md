# 4CD · Der Lauf des Gegners bei der Ballannahme

**Die Abnahme bleibt gesperrt.** In der ersten Saison fallen 350 Tore in 132 Spielen je Modus. 51 von 73 Prüfzeilen sind erfüllt. Für drei Vereine zählen schnelle direkte Angriffe durch die Mitte zu häufig. Alle [elf Treffer aus zehn Spielen](Beispiele.md) sind als Aufzeichnungen enthalten. Die Verläufe, Ereignisse und Tormuster stimmen beim Nachspielen in beiden Modi überein.

| Verein | Häufigstes Muster | Anteil | Tor über der Grenze | Einstieg im Labor |
| --- | --- | ---: | --- | ---: |
| 11 | Schlenzer | 4/22 = 18,18 % | [Spiel 153](Spiel-153.flrp) | 42704 |
| 9 | Innenseite | 4/24 = 16,67 % | [Spiel 156](Spiel-156.flrp) | 86561 |
| 2 | Innenseite | 3/19 = 15,79 % | [Spiel 104](Spiel-104.flrp) | 45720 |

Im Unity-Match-Labor «Aufzeichnung öffnen …» wählen, den Zielschritt setzen und «Neu starten» anklicken. In Spiel 153 erobert Spieler 554 bei Schritt 42806 den Ball. Er schliesst bei 42824 ab. Der Ball überquert die Torlinie bei Schritt 42847. In Spiel 43 geht dem Schlenzer von Spieler 555 ein Flachpass von 547 voraus. Nach F3 zählen Aufbau mit null oder einem Pass, das Ausgangsdrittel, die Dauer, die Standardart und die Schussart. Die beiden Tore gehören deshalb derselben Gruppe an.

## Was sich geändert hat

In [Spiel 117 von 4CB](../Runde-67/Spiel-117.flrp) nahm Spieler 218 den Ball bei Schritt 2390 an. Bei seinem ersten Blick lief der Gegner aus mehr als vier Metern auf ihn zu. Der Verteidiger plante ein Dribbling. Trotz des näher rückenden Gegners führte er es bei 2402 aus und verlor den Ball in 2405.

Bei der Wahl zwischen Dribbling und Klärung berücksichtigt der Feldspieler jetzt den erwarteten Druck während der verbleibenden Ballannahme im eigenen Strafraum. Nur im aktuellen Blick sichtbare Gegenspieler zählen. Die Vorschau rechnet mit der Ballphysik des Platzes und endet spätestens beim zweiten möglichen Kontakt oder am Horizont der Antizipation. Dieser Entscheid kennt weder den späteren Ausgang noch den tatsächlichen Lauf eines verdeckten Spielers.

| Isolierte Szene, Seite 0 | Klären | Dribbling |
| --- | ---: | ---: |
| Gegner läuft auf den Ball zu | 27 | 24 |
| Gegner läuft weg | 9 | 33 |

Die Zahlen sind Bewertungen der Optionen. In den [ersten zwölf nachgespielten Partien](Varianten.md) wurden 558 erste Beobachtungen bei Annahmen im Strafraum geprüft. Bei 96 davon ergab die Vorschau eine Annäherung. Gewählt wurden 32 Klärungen, 24 Pässe in den Fuss, 39 Laufpässe und ein Steilpass. Daraus lässt sich nicht ablesen, wie viele Entscheidungen sich ohne Vorschau geändert hätten.

## Prüfung und zusätzliche Saisons

- Sechs von zehn neuen Tests schlugen zunächst fehl. Nach Ergänzung der Tests für Platz, vorangehendes Dribbling und alte Sichtungen bestanden 16/16 sowie insgesamt 2574/2574 .NET-Tests. 13/13 unabhängige Tests der Musterzählung bestanden.
- [Ligaserie](Liga.md) mit 130 geänderten Verläufen gegenüber 4CC. Alle 30 Szenenreihen mit 100 Versuchen je Szene bestanden. 342 gelungene [Seitenwechsel](Aktionen.md) auf den ersten beiden Spieltagen gegenüber 127 in 4BP.
- Die Referenzpartie 1 gegen 2 bei Startwert 42 endet 5:0. 112 200 Schritte und 33 851 identische Ereignisse in beiden Modi. 239 Dateien statisch ohne Fehler und Warnungen mit der Unity-CLI geprüft. Die Ausführung im Mac-Editor steht aus.
- Der getrennte [Vergleich mit 4CB](Verlauf.md) bestätigt den Ausschluss. In beiden Fassungen überschreiten sechs von 36 Mannschaftssaisons die Grenze. Die Höchstquote sinkt von 24 auf 20 %. Die Mittelwerte für Schüsse und Ecken sinken ebenfalls und liegen unter den Zielwerten. Weder die [erste Saison](Muster.md) noch [alle drei zusammen](Serie-Muster.md) können die vollständige Abnahme ersetzen.
- Ohne Annahme über die Häufigkeit bestimmter Spielzüge gilt bei 7–13 Toren pro Saison bereits das zweite Vorkommen eines Musters als Überschreitung. Bei 1–6 Toren kann ein Verein die Vorgabe rechnerisch nie erfüllen. Im [letzten vollständigen Lauf](../Runde-59/Einzeltore.md) betraf dies zwei Mannschaftssaisons. Bei 4CD gibt es unter den drei Saisons keinen solchen Fall. Die beobachteten sechs Überschreitungen stammen aus wiederholten Mustern.

## Sichtung

Spiel 116 im dritten Ausschnitt des Offline-Players beginnt bei Schritt 104702. Alle fünf Abstände in der Deckung liegen zwischen 778 und 1430 mm. Die frühere Anzeige zeichnete Linien unter den Trikots. Beim Einschalten der Deckung blieb das Bild deshalb identisch. Der gemeinsame Umriss zeigt jetzt auch enge Paare. Die übrigen Deckungslinien bleiben gestrichelt.

Die offline geprüften 200 Ausschnitte sind an den Lauf der ersten Saison gebunden und haben keine Bewertungen. Die [Anleitung](../../../tools/MatchReview/Fenster/Anleitung.md) beschreibt die Bedienung. Persönliche Urteile zu diesem ausgeschlossenen Stand können nicht für eine spätere Abnahme verwendet werden.
