# 4BN · Eckvarianten und platzierte Schüsse

**68 von 73 Prüfzeilen sind erfüllt.** Die Quoten für Unentschieden, Auswärtssiege, torlose Spiele und die Musterhäufigkeit verfehlen ihre Vorgaben. Die persönliche Sichtung steht aus. Der Entwicklungsstand [4BP](../Runde-55/README.md) enthält zwei weitere Korrekturschritte.

## Änderung gegenüber 4BM

Ein bereits aufgerückter Spieler der Absicherung kann am ballnahen Flügel eine kurze Ecke anbieten. Voraussetzung ist seine Position beim Aus. Beim neutralen Passplan entscheidet der Schütze anhand der sichtbaren Deckung im Zentrum und der Passbahn zum Flügel. Bei einem freien Abnehmer im Zentrum bleibt die Flanke vorrangig.

Ein Schütze kann die Bewegung seiner eigenen flachen Vorlage für eine platzierte Innenseite nutzen. Seine Entscheidung berücksichtigt, wie weit der zuletzt gemeinsam mit dem Ball beobachtete Torwart die Schussbahn abdecken kann. Der freie Raum muss für Ballradius und den erwarteten Richtungsfehler ausreichen. Der Abschluss braucht weiterhin einen passenden Anlauf. Schuss, Flug und Parade werden vollständig berechnet.

## Wirkung über 76 Saisons

Im Vergleich mit [4BC](../Runde-51/README.md) ändert sich der Verlauf von 10 021 der 10 032 Ligaspiele. Spieldaten, Paarungen und Startwerte sind identisch. Die Überschreitungen sinken von 143 auf 125 der 912 Mannschaftssaisons. In 93 dieser 125 Fälle verteilen sich die Treffer jedes auffälligen Musters auf verschiedene Partien. Der [Paarvergleich](Paare.md) zählt auch Wiederholungen unterhalb der Grenze.

Die Zahl der überhöhten Muster nach direkten Ecken sinkt von 55 auf 26. Vier weitere fallen nach Ecken mit zwei bis vier Pässen auf. Im freien Spiel steigt die Zahl von 81 auf 90. Eine Mannschaft kann mehrere auffällige Muster haben. Im höchsten Fall erzielt Team 3 in Saison 69 vier von 14 Toren mit direkten Kopfbällen nach Ecken derselben Seite. Alle vier fallen in verschiedenen Spielen.

[Nachgezählte Messwerte](Kontrolle.md) · [Vollständiger Laborbericht](Labor.md) · [Höchster und erster Fall im Labor](Beispiele.md) · [Zwölf nachgespielte Tore in der ersten Saison](Kontext.md) · [Aktionsvergleich](Aktionen.md) · [Grenzen der isolierten Abschlusswahl](Grenzen.md)

## Reproduzierbarkeit

Code `998b8fac23e184b5473aff0390829af1e2eaa0d0`. 2 315 .NET-Tests bestehen auch aus dem entpackten Archiv. 30 Szenenreihen zu 100 Versuchen sind erfüllt. Voll- und Schnellsimulation ergeben identische 28 667 Tore und sämtliche Verlaufshashes stimmen überein. Die 200 Stichproben aus 196 nachgespielten Partien umfassen 32 200 Zustände. Die technische Prüfung enthält keine persönlichen Einzelurteile. Die Prüfung der Unity-Projektdateien ersetzt keinen Lauf des Mac-Editors.
