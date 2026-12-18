# Welche Änderungen der Abschlusswahl würden allein nicht ausreichen?

Laborlauf `FAAE1DF94319A429FE464062F752F2AF3A733BAB2091BADD0DED5B0D80AA4F57`

912 Mannschaftssaisons, davon 125 über der Grenze, 0 mit einem bis sechs Toren und 0 ohne Tor. Die Auswertung nach F3 bleibt unverändert. Bei N Toren darf jedes Muster höchstens ⌊0,15 × N⌋ Mal vorkommen. Bei einem bis sechs Toren ist die Grenze zwangsläufig verletzt. Bei sieben bis dreizehn Toren müssen sämtliche Tore verschiedene Muster haben.

## Prüfung mit unveränderten Torzahlen und unverändertem Aufbau

Für jede Gruppe bleiben die Zahl der Tore pro Mannschaft und Saison und die Gesamtzahl der Tore in der Gruppe fest. Bei den Eckbällen ist nur die Seite frei. Bei den zentralen Fusstreffern ist nur die Technik frei. Vollspann, Innenseite und Schlenzer sind die drei E1-Fusstechniken. Für k mögliche Arten ist die Grenze innerhalb der Gruppe selbst bei idealer Verteilung unerreichbar, sobald ihre Torzahl grösser als k × ⌊0,15 × N⌋ ist. Die Aussagen betreffen nur diese isolierten Änderungen. Ein neuer Spielverlauf kann auch die Torzahlen und den Aufbau verändern.

| Gruppe | Tore | Arten | Tatsächlich über 15 % | Selbst bei idealer Verteilung über 15 % |
| --- | ---: | ---: | ---: | ---: |
| Schneller direkter Kopfball nach Ecke | 2 029 | 2 | 25 | 5 |
| Ohne Standard, Mitte, 0–1 Pässe, unter 7 s | 3 158 | 3 | 49 | 0 |
| Ohne Standard, Mitte, 2–4 Pässe, 7 bis unter 18 s | 2 842 | 3 | 31 | 1 |

Diese drei Gruppen sind in 104 verschiedenen Mannschaftssaisons auffällig. In 6 davon reichen die genannten isolierten Änderungen rechnerisch nicht aus. Jede Mannschaftssaison zählt für diese beiden Zahlen einmal.

| Erstes Beispiel pro Gruppe | Saison | Verein | Alle Tore | Tore der Gruppe | Kapazität der Gruppe |
| --- | ---: | ---: | ---: | ---: | ---: |
| Schneller direkter Kopfball nach Ecke | 14 | 3 | 19 | 5 | 4 |
| Ohne Standard, Mitte, 2–4 Pässe, 7 bis unter 18 s | 32 | 2 | 12 | 5 | 3 |

## Vergleichsrechnung für direkte Strafstosstore

Ein verwandelter Strafstoss vom Punkt startet zentral, ohne Pass und mit schnellem Abschluss. Nur die drei Fusstechniken unterscheiden diese direkten Tore im Muster. Hier werden die direkt verwandelten Strafstösse aus «penaltyGoals» gezählt. Nachschüsse bleiben aus dieser Vergleichsrechnung ausgeschlossen. Für die eigentliche Abnahme gelten sämtliche Tore.

Bei 2 192 direkt verwandelten Strafstössen und unveränderten Torzahlen je Mannschaft können in 99 Mannschaftssaisons allein direkte Strafstosstore die Grenze verletzen. In 1 davon ist dies bei diesen Torzahlen selbst mit allen drei Techniken unvermeidbar.

Ein Gedankenversuch nimmt an, dass die Technik jedes verwandelten Strafstosses unabhängig und mit gleichen Chancen für alle drei Techniken zugeordnet wird. Für m Treffer, k Techniken und Obergrenze r sei A(m,k,r) die Zahl zulässiger geordneter Zuordnungen. Die Zerlegung nach der Anzahl j für die erste Technik liefert die Summe von binom(m,j) × A(m−j,k−1,r) über j von 0 bis min(m,r). Der Anteil zulässiger Zuordnungen beträgt A(m,3,r) / 3ᵐ. Das Skript rechnet mit Brüchen, prüft kleine Fälle durch vollständiges Aufzählen und rundet nur die Ausgabe.

In diesem Modell überschreiten im Mittel **11,89** Mannschaftssaisons allein durch solche Treffer die Grenze.
Die Wahrscheinlichkeit für keine solche Überschreitung im Gedankenversuch beträgt **0**.

Diese Modellrechnung setzt unabhängige Zuordnungen und identische Chancen voraus. Sie ist keine Prognose für eine neue Simulation. Eine garantierte Freigabe lässt sich daraus ebenso wenig ableiten wie eine generelle Unmöglichkeit. Die Berechnung greift weder in die Spiellogik noch in die Bewertung ein.
