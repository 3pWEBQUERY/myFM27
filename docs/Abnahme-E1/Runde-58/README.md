# 4BS · Druck auf den Passgeber

**69 von 73 Prüfzeilen erfüllt.** In 10 032 Ligapartien in jedem Modus fielen jeweils 26 522 Tore. Voll- und Schnelllauf stimmen in allen Verläufen überein. Zu wenige Schüsse und Ecken sowie die Musterhäufigkeit sperren den Stand. Die persönliche Sichtprüfung ist offen.

| Prüfgrösse | 4BP | 4BS | Ziel |
| --- | ---: | ---: | ---: |
| Schüsse je Team | 11,802 | 10,848 | 11–14 |
| Ecken je Team | 4,462 | 4,383 | 4,5–5,5 |
| Remis | 22,61 % | 24,79 % | 23–27 % |
| Auswärtssiege | 33,78 % | 32,66 % | 28–33 % |
| Torlose Partien | 5,92 % | 7,48 % | 6–9 % |
| Höchster Anteil eines Musters | 30 % | 33,33 % | höchstens 15 % |
| Mannschaftssaisons über 15 % | 113 | 127 | 0 |

Den höchsten Anteil erreichte Team 3 in Saison 48 mit 5 von 15 Toren aus derselben Kombination. An allen 912 Mannschaftssaisons wurde die Grenze einzeln geprüft. Bei unveränderter Torfolge würde selbst freie Wahl des Abschlusses das Problem in mindestens vier Mannschaftssaisons nicht lösen. Bei festgehaltener Kontakthöhe sind es mindestens 23. Diese Rechnungen sind getrennte Untergrenzen für genau diesen Lauf.

## Vom Zweikampf zum Pass

In [4BQ](../Runde-56/README.md) und [4BR](../Runde-57/README.md) konnte ein nie gesehener Verfolger durch seine räumliche Nähe ein früheres Abspiel auslösen. Jetzt zählt bei der Vorbereitung die Sicht des Passgebers. Er berücksichtigt den nächsten Punkt eines bekannten Pressinglaufs und die zuletzt wahrgenommene Bewegung am Blickfeldrand. Bei der Schuss- und Passgenauigkeit wirken der tatsächliche Druck und die Kulisse weiterhin. Der Entwicklungstest für den Schulterblick in Partie 53 bleibt unverändert.

Die [Nachspiele der ersten zwölf Partien](Aktionen.md) ergaben 332 erfolgreiche Seitenwechsel gegenüber 127 in 4BP. Die mittlere Zeit bis zum Aufbaupass bei lokaler Überzahl stieg von 1,156 auf 1,317 s. Diese Werte beschreiben die veränderten Verläufe. Sie lassen die Wirkung eines einzelnen Entscheids offen.

## Vier Tore aus der ersten Saison

Alle [vier auffälligen Tore von Team 5](VierTore.md) begannen mit einer Eroberung im Strafraum. Die Schussdistanzen reichten von 3,179 bis 14,471 m. Das Messverfahren zählt alle vier zur selben Kombination. [Labor-Einstiege](Tore.md), [Analyse der Klärung](Klaerung.md) und [Nachspiel des Rückpasses](Rueckpass.md) zeigen die Unterschiede. Die Einstiege gelten ausschliesslich für die Version 4BS mit Code-Commit `3f289b2`.

## Nachweise

- [Laborbericht](Labor.md) und [Vergleich mit 4BP](Vergleich.md) mit allen Zielkorridoren.
- [Unabhängige Nachzählung](Kontrolle.md), [Torpaare](Paare.md), [Untergrenzen bei freier Technikwahl](Technik.md) und [Nachspiele des Gesamtlaufs](Beispiele.md).
- 2389/2389 .NET-Tests im Projekt, beim Commit und im entpackten Quellarchiv bestanden. Die technische Kontrolle der Sichtproben erfasste 32 200 Zustände aus 196 Spielen. Keine persönliche Bewertung wurde eingetragen.
