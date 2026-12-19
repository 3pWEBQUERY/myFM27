# Angriffsmuster je Mannschaftssaison

Das Werkzeug prüft die Daten einer oder mehrerer vollständiger Laborsaisons. Es liest `run.json` und `report.json` aus einem Ordner. Benötigt wird Python ab 3.10 ohne weitere Pakete. Der Aufruf schreibt den Befund auf die Standardausgabe.

```bash
python3 -IB tools/MatchReview/Muster/TestRisiko.py
python3 -IB tools/MatchReview/Muster/Risiko.py Build/Serie
```

Die Nachzählung vergleicht Anzahl und Reihenfolge der Ligapartien, Tore, Muster, Modusdaten und das F3-Ergebnis mit dem Bericht. Für Serien ab 4BX prüft sie ausserdem die Kette der taktischen Erinnerung. Erst danach untersucht eine separate Modellrechnung, wie viele Mannschaftssaisons bei zufälliger Neuverteilung der Tore desselben Vereins auf seine Saisons über 15 % liegen würden. Bei einer einzelnen Saison gibt es keine andere Verteilung.

Die Simulation erhält keine Rückmeldung aus der Auswertung. Das Werkzeug kann die beobachtete Häufung einordnen. Es ersetzt weder die Engine-Abnahme noch die Wiederholung der Partien. Bei unvollständigen oder widersprüchlichen Daten endet der Aufruf mit Status 2.

## Grenzen einer anderen Schusswahl

Für n Saisontore sind pro Muster höchstens k = ⌊3n/20⌋ Treffer zulässig. Die Zusatzrechnung hält die ersten vier Merkmale jedes Treffers fest. Pro Gruppe sind damit insgesamt 3k Fussabschlüsse möglich. Kopfbälle und Tore ohne zugeordneten Schuss behalten jeweils das Limit k. Das Werkzeug summiert die überzähligen Treffer und zählt die betroffenen Mannschaftssaisons einmal. Bei n = 0 bleibt der Wert undefiniert.

Das ist eine optimistische Untergrenze bei unveränderten Toren. Die Rechnung ersetzt keine Spielsituation und erzeugt keine Schussvorgaben. Die offizielle Prüfung verwendet weiterhin alle fünf Merkmale der tatsächlich erzielten Tore.
