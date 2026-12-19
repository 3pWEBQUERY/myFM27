# 4BI · Kurze Zuspiele

Die Grundlage ist 382414ba6e33b63692f126d03cdb0b72cbd35fe1 (4BC). In der ersten Schweizer Saison verfehlen Mannschaft 3 mit drei von 16 Toren und Mannschaft 9 mit drei von 15 Toren F3 jeweils durch schnelle zentrale Abschlüsse. Die sechs nachgerechneten Partien 75, 110, 131, 141, 151 und 155 stimmen mit den in beiden Modi gespeicherten Prüfsummen überein. Vor jedem dieser sechs Ballverluste des Gegners erfolgte ein Pass in den Lauf. Drei Pässe wurden abgefangen, zwei Empfänger verloren den Ball nach vier Schritten im Zweikampf und ein weiterer verlor ihn nach 20 Schritten. Nur zwei Pässe hatten bei der Abgabe ein Ziel näher als 2,5 m.

- Bei Startwert 141, Heim 9, Gast 3, Schritt 52404 liegen zwischen dem Ball und dem Passziel 1 713 mm. Der sichtbare Gegenspieler 122 befindet sich 987 mm vom Ziel entfernt und läuft darauf zu. Die Prüfung der Passbahn war bei dieser Distanz ausgeschaltet. Spieler 441 nahm den Ball in Schritt 52408 an, der Gegner eroberte ihn in Schritt 52412.
- Bei Startwert 151, Heim 9, Gast 7, Schritt 87828 liegt das Ziel 1 040 mm entfernt. Der spätere Balleroberer 449 ist ausser Sicht und wurde vor 19 Schritten zuletzt beobachtet. Seine momentane Position darf die Abgabe nicht verhindern.

Der Patch prüft vor der Abgabe kurze Ablagen in den Fuss und in den Lauf. Er vergleicht pro geschätztem Flugschritt die erwartete Ballposition mit dem Lauf sichtbarer Gegner anhand der bestehenden Reichweite im Stand. Die Spieler haben sich im Abspielschritt bereits bewegt. Die bestehende Entscheidungsfrist bleibt erhalten. Ein Ziel direkt unter dem Ball bleibt ohne Prüfung. Die Regeln für Pässe ab 2,5 m, die Messdefinition, die Szenen und sämtliche Grenzwerte bleiben unverändert.

Im ersten Testlauf scheiterten acht von 14 neuen Tests. Nach der Korrektur bestanden alle 87 ausgewählten Tests einschliesslich der 14 neuen. Die Tests prüfen beide Richtungen, kurzfristig gedeckte und freie Anspielstationen, Gegner ausser Sicht, Nullabstand und den Spielfortgang. Die Kontrolle betrifft einzelne Situationen. Sie ersetzt keine Saisonmessung.

Die Gegenprobe in den beiden vollständigen Spielsituationen zeigt bereits frühere Änderungen. Vor dem ersten abweichenden kurzen Abspiel stimmen die Verlaufsprüfsummen jeweils überein.

| Startwert | Schritt | Spieler | Zielentfernung | Vorher | Mit Korrektur |
| --- | ---: | ---: | ---: | --- | --- |
| 141 | 43 972 | 125 | 1 658 mm | Pass in den Fuss | Wartet drei Schritte bis zum nächsten Blick |
| 151 | 4 586 | 428 | 1 120 mm | Pass in den Lauf | Wartet zwei Schritte bis zum nächsten Blick |

Deshalb können die Situationen in Schritt 52 404 bzw. 87 828 nur anhand ihrer gespeicherten Ausgangslage isoliert verglichen werden. Eine Aussage über die Verhinderung bestimmter späterer Treffer ist daraus nicht ableitbar. In den Dateien Ausloeser-Vorher.log und Ausloeser-Nachher.log stehen je Zeile Startwert, Schritt, Prüfsumme vor dem Schritt, Spieler, Aktion, Ballort, Ziel, Länge, nächster Blick, nächste mögliche Abgabe und neue Ereignisse.
