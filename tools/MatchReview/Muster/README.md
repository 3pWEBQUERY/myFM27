# Angriffsmuster je Mannschaftssaison

Das Werkzeug prüft die Daten einer oder mehrerer vollständiger Laborsaisons. Es liest `run.json` und `report.json` aus einem Ordner. Benötigt wird Python ab 3.10 ohne weitere Pakete. Der Aufruf schreibt den Befund auf die Standardausgabe.

```bash
python3 -IB tools/MatchReview/Muster/TestRisiko.py
python3 -IB tools/MatchReview/Muster/Risiko.py Build/Serie
```

Die Nachzählung vergleicht Anzahl und Reihenfolge der Ligapartien, Tore, Muster, Modusdaten und das F3-Ergebnis mit dem Bericht. Für Serien ab 4BX prüft sie ausserdem die Kette der taktischen Erinnerung. Erst danach untersucht eine separate Modellrechnung, wie viele Mannschaftssaisons bei zufälliger Neuverteilung der Tore desselben Vereins auf seine Saisons über 15 % liegen würden. Bei einer einzelnen Saison gibt es keine andere Verteilung.

Die Simulation erhält keine Rückmeldung aus der Auswertung. Das Werkzeug kann die beobachtete Häufung einordnen. Es ersetzt weder die Engine-Abnahme noch die Wiederholung der Partien. Bei unvollständigen oder widersprüchlichen Daten endet der Aufruf mit Status 2.
