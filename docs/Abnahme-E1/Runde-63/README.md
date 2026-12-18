# 4BX · Erinnerung aus dem letzten Ligaspiel

**In der ersten Saison ausgeschlossen.** Alle 30 Szenenreihen mit je 100 Versuchen bestanden. Voll- und Schnelllauf liefern bei allen 132 Paarungen identische Verläufe, Ergebnisse und Folgeerinnerungen. Beide Modi zählen 346 Tore. Die [Nachzählung](Liga.md) weist vier Mannschaften über 15 % aus. Team 4 erzielt fünf seiner 16 Tore nach demselben Muster. Der letzte vollständige Serienlauf bleibt [4BT](../Runde-59/README.md).

## Was der Spieler weiss

Der letzte eigene Vorwärtspass und der letzte eigene Fussabschluss aus dem offenen Spiel hinterlassen je eine räumliche Erinnerung. Der Spieler kennt den Abspielort und die seitliche Zielposition. Beim Pass merkt er sich auch, ob er den Ball vorher mindestens eine Sekunde kontrollierte. Die Wahl erfolgt weiter unter Sicht, Druck und Risiko. Wenn die kurzfristige Erinnerung in der Partie keinen vergleichbaren Kontakt enthält, kann die Aktion aus dem vorigen Spiel im Umkreis von zwölf Metern den Ausschlag geben. Das gilt auch beim Wechsel der Angriffsrichtung.

Der Zustand gehört der Person beim selben Verein und wird bei jedem Spiel vollständig ersetzt. Die neue Partie erbt weder Resultate noch Erfolg, Musterzähler oder Gegnerpositionen. Nur tatsächliche Einsätze hinterlassen neue Kontakte. Die Mannschaften starten jede Laborsaison ohne Erinnerung.

## Nachweise

- [Kontrolle](Kontrolle.txt) mit identischen Paarungen ab 42. Alle 132 unabhängigen Spiele stimmen mit 4BW überein. 99 der 126 Partien ab Spieltag zwei verändern sich durch die Eingabe. Es gibt bei 4BX mehr Überschreitungen als bei 4BW. Die einzelne Saison belegt keine generelle Verbesserung der Verteilung.
- Die [elf nachgespielten Partien](Beispiele.md) enthalten die Tore der ersten betroffenen Mannschaft sowie des höchsten Anteils. In Unity unter «Football Legacy → ME-82» die passende Datei «Spiel-STARTWERT.flrp» über «Aufzeichnung öffnen …» laden. Für das dritte Tor dieses Typs von Team 4 die Datei «Spiel-154.flrp» wählen, Zielschritt 67420 eingeben und «Neu starten» drücken. Die Wiedergabe ist an die Engine dieser Runde gebunden. Eine Eingabe von Startwert und Vereinen allein genügt nur ohne Vorgeschichte.
- Die neu exportierten 200 Ausschnitte aus 103 Partien enthalten 32 200 Zustände und 708 400 Spielerpositionen. Keine technischen Abweichungen. Es liegen keine persönlichen Bewertungen vor.
- .NET Release unter Linux, 2480 von 2480 Tests bestanden. Die statische Unity-Projektprüfung für 6000.7.0f1 erfasst 239 Dateien ohne Fehler oder Warnungen. Der reale EditMode-Test und die Sichtprüfung auf dem Mac stehen aus.
- SHA-256 der Simulation `6B93DDD1F278E3BED4E88EB01BA31E4D8A19B0A522730E3A7C8EA849AC8A5DCA`
- SHA-256 des Serienlaufs `FF3D9C22746A844280FFA41A0F074289D306E78974D4064FAB17845742BBEDD2`

## Messung wiederholen

Im Projektordner mit .NET SDK 8 aufrufen. Der Status 2 beim Messen bedeutet, dass der Bericht gesperrt ist. Ein neuer Lauf braucht einen leeren Zielordner. Für die isolierte Kontrolle am Ende des ersten Befehls `--independent` ergänzen und einen anderen Ordner wählen.

```bash
dotnet run -c Release --project tools/MatchLab -- run Build/Serie-4BX 42 132 100 4
dotnet run -c Release --project tools/MatchLab -- replay Build/Serie-4BX 112 Build/Spiel-154.flrp
```

Der Export prüft den gespeicherten Verlauf, die Tore und den Folgezustand vor dem Schreiben der Datei. Das Labor zählt die Spiele ab null. Der Vergleich zweier unterschiedlicher Serienprotokolle dient der Diagnose.
