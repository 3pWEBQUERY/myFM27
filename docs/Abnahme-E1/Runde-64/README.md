# 4BY · Den anlaufenden Gegner beim ersten Ballkontakt erkennen

**In der ersten Saison ausgeschlossen.** 350 Tore bei 132 Partien je Modus. Ergebnisse, Verläufe und Folgeerinnerungen stimmen überein. [Zwei Mannschaften](Liga.md) überschreiten die Mustergrenze. Team 4 erzielt vier von 17 Toren mit demselben schnellen Vollspannabschluss. [Vier Aufzeichnungen](Beispiele.md) gehören dazu. In Spiel 121 beginnt der Ausschnitt mit dem dritten dieser Treffer bei Schritt 58682.

## Isolierte Wiederholung von Spiel 129 aus 4BX

Beide Engines laden dieselbe [Aufzeichnung](../Runde-63/Spiel-129.flrp) samt Erinnerung von 4BX. Die Begegnung ist eine Gegenprobe. Im regulären Lauf 4BY kann die Erinnerung durch frühere Partien bereits abweichen.

| Schritt | Beobachtung |
| ---: | --- |
| 94133 | Spieler 326 sieht den anlaufenden Gegner 23 und den Laufpass. |
| 94134 | Ballannahme. Aus der letzten Beobachtung beträgt der geschätzte Abstand 1238 mm. Mit der beobachteten relativen Bewegung sinkt er zwei Schritte später auf 1044 mm. |
| 94137 | In 4BX hat 23 den Zweikampf gewonnen. In 4BY hat 326 beim ersten Kontakt zur Seite geklärt. |
| 94164 | 4BX verzeichnet ein Tor durch 23. In 4BY gibt es diesen Schuss nicht. |
| 94169 | In 4BY folgt die Spielfortsetzung an der Seitenlinie. |

Beide Partien enden 0:1. Das konkrete Tor entfällt. Die Voll- und Schnellläufe stimmen pro Fassung überein. 4BX liefert 32 010 Ereignisse, 4BY 30 649. Die maximale Vorschau beträgt vier feste Schritte der Ballannahme, begrenzt durch Antizipation und Alter der Sichtung. Ein abgewandter Gegner ausserhalb der Reichweite löst durch seine verborgene Bewegung keine Klärung aus.

## Messungen

14 der 20 neuen Tests zeigten den Fehler. Nach der Korrektur 51/51 gezielte Tests, 2500/2500 .NET-Tests und alle 30 Szenenreihen zu je 100 Versuchen bestanden. Die statische Unity-Prüfung meldet für 239 Dateien keine Fehler oder Warnungen. Die persönlichen Sichtproben und der Mac-Editor sind offen.

Gegenüber 4BX ändern sich 106 von 132 Verläufen. In den ersten zwölf Partien ergaben sich [335 gelungene Seitenwechsel](Aktionen.md) gegenüber [359 in 4BX](../Runde-63/Aktionen.md) und 127 im Vergleichsstand 4BP. Die [Stichprobe zu ME-19](Varianten.md) umfasst Pässe, Schüsse und Ecken mit denselben Paarungen und Startwerten.

- SHA-256 der Simulation `F500F4F3D2A9AFDB23F52F04D28419D2E72E2C3B7CAE60C90376243A15D0CAC5`
- SHA-256 des Laufs `57C082515206D7B2C82A763F0D853252EF6DB42B138E99A79308B32F83E8B1F4`
