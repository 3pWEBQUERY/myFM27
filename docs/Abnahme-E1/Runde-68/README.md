# 4CC · Klärung nach dem ersten Blick

**Ein Verein überschreitet die Mustergrenze.** [Team 2](Liga.md) erzielt drei seiner 18 Treffer nach schnellen, direkten Angriffen durch die Mitte mit Abschluss per Innenseite. Ein Treffer folgt auf einen Steilpass und zwei auf eine Balleroberung. Im Match-Labor [Spiel 142](Spiel-142.flrp) bei Schritt 97045 starten. Spieler 78 gewinnt den Ball bei Schritt 97152 und trifft bei 97178. Die [drei Torfolgen](Beispiele.md) lassen sich mit der jeweiligen Aufzeichnung wiederholen.

## Anlass und Regel

In [Spiel 117 von 4CB](../Runde-67/Spiel-117.flrp) nimmt Verteidiger 221 den Ball nach einem Block bei Schritt 90263 an. Seine letzte Beobachtung des Angreifers ist 34 Schritte alt. Bei 90264 sieht er diesen in rund 60 cm Abstand und entscheidet sich zur Klärung. Die Wartezeit blieb bei 90274. In 90271 gewann der Angreifer den Ball.

Ab dem ersten Blick nach der Annahme gilt im eigenen Strafraum die gleiche Vorbereitungsdauer wie bei einer bereits vorab erkannten Gefahr. Für diese zweite Gelegenheit müssen Ball und Gegner gerade beobachtet sein. Bei Ballannahme 14 dauert die Vorbereitung sechs Schritte. Wenn der Spieler bereits vorbereitet war, bleibt seine bisherige Möglichkeit bestehen. Eine spätere Passentscheidung oder ein Ballbesitzwechsel übernimmt keine frühere Frist. Zweikämpfe und die tatsächliche Reichweite am Ball haben Vorrang.

## Messung

In den ersten zwölf Spielen bestätigten die Nachspiele beide Verlaufsprüfsummen. Sechsmal bereitete ein Spieler eine frühere Klärung vor, fünfmal spielte er sie zum geplanten Zeitpunkt. Die letzte Spalte zeigt den ursprünglichen frühesten zweiten Kontakt derselben Ballannahme.

| Startwert | Spieler | Annahme | Klärung | Bisherige Frist |
| ---: | ---: | ---: | ---: | ---: |
| 43 | 61 | 71248 | 71255 | 71259 |
| 44 | 113 | 77264 | 77272 | 77276 |
| 45 | 430 | 43334 | 43341 | 43345 |
| 47 | 272 | 84870 | 84877 | 84881 |
| 50 | 537 | 86815 | 86823 | 86827 |

- Die zwei gespiegelten Fehlerfälle zeigten vor der Änderung Schritt 11 anstelle von 7. 14/14 gezielte Tests und 2558/2558 gesamte .NET-Tests bestanden. Die Unity-CLI prüfte 239 Dateien ohne Fehler und Warnungen. Ein Test auf dem Mac steht aus.
- 365 Tore in 132 Partien je Modus. 127 Verläufe gegenüber 4CB verändert. 30/30 Szenenreihen mit je 100 Versuchen bestanden. Nur Szene 29 verändert sich von 49 auf 48 Abschlüsse. 52/73 Prüfzeilen erfüllt. 11,0758 Schüsse und 4,4167 Ecken je Team und Partie. [Unabhängige Nachzählung](Muster.md).
- [373 erfolgreiche Seitenwechsel](Aktionen.md) in den [ersten zwölf Partien](Varianten.md) gegenüber 127 in 4BP. 200 Sichtproben aus 103 Spielen mit 32 200 Zuständen technisch geprüft. Die persönliche Bewertung steht aus.

## Weshalb eine Änderung der Schussart allein nicht genügt

Für diese Rechnung bleiben die Torzahlen, die ersten vier Merkmale des Musters sowie Kopfballtore und Tore ohne zugeordnete Schusstechnik fest. Teilt man gedanklich jede Gruppe von m Fusstreffern optimal unter drei Techniken auf, bleibt die grösste Untergruppe mindestens so gross wie m/3, aufgerundet. Selbst wenn jede der drei Techniken bei jedem dieser Abschlüsse physisch möglich wäre, blieben in 4BT mindestens 23 von 912 Mannschaftssaisons über 15 %. In [4CB](../Runde-67/Serie/run.json) bleibt mindestens eine von 36. Team 2 erzielt in Saison 3 bei 13 Toren zwei identische Eckballkopfbälle. Das entspricht 15,38 %.

Dies ist eine rechnerische Untergrenze bei konstanten Toren. Sie sagt kein Ergebnis einer anderen Simulation voraus. Die Simulation hat keinen Zugriff auf diese Rechnung.
