# 4BN · Team 5 und Team 2 in der ersten Laborsaison

**Die 15-%-Grenze ist verfehlt.** Team 5 erreicht 4 von 26 Toren und Team 2 in vier Gruppen je 2 von 13 Toren. Alle fünf Anteile sind exakt 2/13, rund 15,384615 %. Die zwölf Tore unterscheiden sich in ihrem Verlauf. Am ähnlichsten sind die beiden Kopfballtore von Team 2 nach einer kurzen Ecke aus Zone 2. Auch dort unterscheiden sich alle drei beteiligten Spieler und die Abschlusspositionen.

Die unveränderte F3-Auswertung berücksichtigt die Spielfortsetzung am Beginn des Angriffs, die Zahl der gespielten Pässe, die Startzone, die Dauer bis zum Tor und die Abschlussart. «Direkt» umfasst null oder einen Pass und «kurz» zwei bis vier Pässe. Ein misslungener Pass zählt als Versuch. Für die Dauer «schnell» muss der Ball vor Ablauf von sieben Sekunden im Tor sein. Für «mittel» gilt eine Dauer von mindestens sieben und weniger als 18 Sekunden. Die Tore bleiben auch bei unterschiedlichen Laufwegen in ihrer ursprünglichen Gruppe.

## Wiederholung im Unity-Labor

Im Projekt mit dem Simulationsstand 4BN unter «Football Legacy → ME-82» als Ausgangslage «Ganze Partie» wählen. Startwert, Heim-ID, Gast-ID und Zielschritt aus der Tabelle eingeben und «Neu starten» wählen. Die Suche hält zwei Sekunden vor Beginn des Angriffs an. Für die Optionen den Schützen anhand seiner Rückennummer auswählen. «Abspielen» zeigt den Verlauf. Mit einem erneuten Sprung auf den Entscheidungsschritt und «Einzelschritt» lässt sich der Abschluss verfolgen. Bei einem direkten Kopfball erfolgt die Entscheidung beim Ballkontakt.

Die IDs in der Spalte «Schütze» sind Personen-IDs. «Nr.» ist die im Debugger sichtbare Rückennummer. «Beginn» bezeichnet die Ausführung der Ecke oder den Besitzwechsel. Das Ergebnis gilt unmittelbar nach dem Tor, aus Sicht der Heimmannschaft.

|Team|Startwert|Heim-ID|Gast-ID|Zielschritt|Beginn|Entscheidung|Schuss|Tor|Schütze|Nr.|Ergebnis|
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
|5|87|5|11|108322|108362|108415|108419|108431|235|25|2–1|
|5|94|2|5|3937|3977|4063|4064|4082|237|11|0–1|
|5|146|5|9|40009|40049|40100|40101|40113|237|11|1–0|
|5|146|5|9|109193|109233|109327|109328|109354|235|25|2–2|
|2|43|2|11|59215|59255|59315|59315|59323|78|10|1–1|
|2|94|2|5|22181|22221|22285|22285|22304|72|9|1–1|
|2|69|8|2|98819|98859|98926|98926|98948|69|8|3–2|
|2|121|2|4|71853|71893|71956|71956|71964|78|10|2–1|
|2|121|2|4|12692|12732|12916|12916|12924|77|11|1–0|
|2|170|9|2|74488|74528|74757|74769|74777|78|10|0–1|
|2|149|2|1|40851|40891|40963|40975|40982|78|10|1–0|
|2|155|2|3|19458|19498|19607|19619|19627|77|11|1–0|

## Team 5

Die vier Angriffe beginnen mit Ballgewinn im mittleren Streifen und enden mit einem Vollspannschuss. Die Entfernungen geben den geraden Weg vom Ball zum gewählten Ziel beim Schlag an. Der Wert des Abschlusses wird mit der zweitbesten Option im letzten Entscheid verglichen.

|Startwert|Tatsächlicher Angriff|Dauer|Abschluss|Wertung|
|---|---|---:|---:|---|
|87|235 fängt den Laufpass von 541 ab und zieht aus dem Halbraum nach innen.|3,45 s|12,057 m|60 gegen 37 für Dribbling|
|94|236 fängt den Laufpass von 57 ab. Pass in den Fuss von 237. Torwart 56 berührt den Schuss und kann ihn nicht abwehren.|5,25 s|19,948 m|35 gegen 28 für Dribbling|
|146, erstes Tor|237 fängt die Verlagerung von 443 ab und läuft ohne Zuspiel Richtung Tor.|3,20 s|16,859 m|47 gegen 27 für Dribbling|
|146, zweites Tor|231 gewinnt den Ball und spielt steil auf 235. Der dreht um und dribbelt bis zum Distanzschuss.|6,05 s|21,376 m|44 gegen 32 für Dribbling|

## Team 2

|Gruppe|Erster Treffer|Zweiter Treffer|
|---|---|---|
|Corner/kurz/2/schnell/Header|43 · 61 spielt kurz auf 57. Dessen Flanke köpft 78 nach 3,40 s aus 6,423 m ein.|94 · 64 spielt auf 71. Die Flanke erreicht 72 nach einem längeren Flug. Tor nach 4,15 s aus 10,442 m.|
|Corner/kurz/0/schnell/Header|69 · 61 spielt auf 58. Nach einem misslungenen Rückpass erreicht 58 den Ball wieder und flankt. 69 köpft aus spitzem Winkel ein. Drei Passversuche und 4,45 s.|121 · 64 auf 57, direkte Flanke auf 78, zentraler Kopfball. Zwei Passversuche und 3,55 s.|
|None/kurz/1/mittel/Placed|121 · 77 gewinnt den Zweikampf gegen 165. Vier Pässe zwischen 77 und 78. 77 schliesst ab, 160 lenkt ab. Tor nach 9,60 s.|170 · 77 gewinnt gegen 441. Über 69 und 73 zu 78. Nach drei Pässen und einem langen Lauf trifft 78 nach 12,45 s.|
|Corner/kurz/2/schnell/Placed|149 · 64 auf 57, Flanke zu 78. Der kontrolliert den Ball vor dem Innenseitenschuss. Tor nach 4,55 s.|155 · 64 auf 57, Rückpass in den Lauf von 64, Flanke auf 71, Zuspiel zu 77 und Innenseitenschuss. Tor nach 6,45 s.|

## Was bei der Entscheidung auffällt

**Schulterblick beim Abschluss.** In drei der acht Fusstore lagen bei der letzten Bewertung beide Torecken ausserhalb des Sichtfelds. Beim Schuss blieb das Ziel ausserhalb des gespeicherten Blickwinkels. Der Körper zeigte dagegen zum Tor. Der Torhüter war aus der vorherigen Beobachtung bekannt. Die Tabelle zeigt Richtungsvektoren in Tausendsteln und die Zeit seit dem letzten Sichtkontakt zum Torwart beim Schlag.

|Startwert und Schuss|Körper|Blick|Letzte Sichtung des Torwarts|Alter|
|---|---|---|---:|---:|
|146 · 40101|959 / 282|−957 / −287|40085|0,80 s|
|146 · 109328|−996 / 78|980 / 195|109315|0,65 s|
|121 · 12916|870 / −492|−970 / 240|12890|1,30 s|

Bei 146 fällt die Entscheidung jeweils 50 ms vor dem Kontakt. Der erste Schuss folgt bei Gleichstand aus dem Lauf. Beim zweiten Schuss liegt Team 5 kurz vor Schluss zurück. Bei 121 wechselt 77 im Schritt des Schusses von y = 36,6 m auf y = 31,4 m, während er sich umblickt. Der letzte Blick auf beide Ecken liegt 26 Schritte zurück.

Das ist ein konkreter Ansatzpunkt zur Sichtprüfung. Die Simulation akzeptiert eine zum Tor geöffnete Körperstellung in `Motion.OpenForShot`. In `DecideOnBall` beeinflusst der fehlende Blick auf beide Ecken den Schusswert ab mehr als 18 m, sofern kein später Rückstand zur Eile drängt. Eine bekannte Torposition erlaubt grundsätzlich einen Schuss aus der Erinnerung. Aus diesen Szenen lässt sich weder ein Zugriff auf unbeobachtete Gegenspieler noch ein Verstoss gegen eine festgelegte maximale Blickdauer ableiten. Bei 69 erfolgt auch der Kopfball mit einem ausserhalb des letzten Blickwinkels liegenden Ziel. Die Ausführung eines Kopfballs beim Empfang hat eine eigene Entscheidungsregel.

**Rückpass bei 69.** 58 entscheidet sich in Schritt 98874 für den freien 61, der die erste Ecke getreten hat. Beim Abspiel in Schritt 98885 ist 61 noch der vorgesehene Empfänger. 61 läuft von der Torauslinie weg. Der Ball bewegt sich in dieser Richtung nur um rund 1 cm pro Schritt, 61 dagegen um rund 30 cm. In Schritt 98889 erreicht 58 den eigenen Pass nach 1,52 m erneut. Der Ball ist 0,885 m von ihm und 2,088 m von 61 entfernt. Bereits einen Schritt vorher wächst der Abstand zum Passgeber von 0,548 auf 0,723 m. Bei Ballalter fünf darf der Passgeber wieder in die Auswahl zur Annahme gelangen. In der Ereignisliste steht der tatsächliche nächste Kontakt, weshalb die ID 58 dort zweimal auftaucht. Der Pass ist korrekt als fehlgeschlagen gewertet. Offen bleibt, ob der Abspieler diesen noch von ihm wegrollenden Ball absichtlich kontrollieren würde. Ein gezielter Szenentest könnte einen frei rollenden Rückpass und einen vom Gegner abgefälschten Ball vergleichen.

**Adressaten der Flanken.** Bei 94 und 149 gilt die Flanke bei der Entscheidung jeweils 77. Tatsächlich geht 72 in 94 zum Kopfball und 78 in 149 zur Ballannahme. Bei 43 und 121 wird 78 gezielt angespielt. Die verschiedenen Abschlüsse sind aus der Bewegung des Balls und dem tatsächlichen nächsten Kontakt erklärbar.

**Grenzen der Prüfung.** Es wurden gezielt zwölf erfolgreiche Angriffe ausgewählt. Damit lässt sich keine Quote unplausibler Szenen schätzen. Die Stichprobe ersetzt weder die 200 zufälligen Sichtprüfungen noch die Abnahme über 10 000 Partien. F3 und die Freigabe bleiben unverändert.
