# 4BK · Blick im Stand nach einer erfolgreichen Ballbeobachtung über die Schulter

`Blick.patch` gilt relativ zum Kandidaten 4BH. Er ändert die Blickwahl in `PitchVision.cs` und ergänzt `KeeperStandingLookTests.cs`. Der Patch wurde auf einer separaten Kopie von 4BH mit `git apply --check --whitespace=error-all` geprüft und angewandt. Die Dateien stimmen byteweise mit den geprüften Dateien überein.

## Befund

Der Bericht zu den 132 Partien enthält 472 Tore, 3115 Abschlüsse und 1040 Schüsse aufs Tor. Er enthält keine Parameter der Blickrichtung. Für die Untersuchung wurde jede 17. Partie ab dem ersten Spiel nachgespielt. Die acht Startwerte 42, 59, 76, 93, 110, 127, 144 und 161 stimmen alle in der Prüfsumme ihres Spielverlaufs mit 4BH überein.

Von 30 Toren der Stichprobe fallen 14 nach einem zunächst ungesehenen Schuss. Verfolgt man diese bis zum ersten verpassten Blick nach der letzten Sicht zurück, fällt bei zehn die bisherige Blickrichtung ohne fälligen Rundblick auf die Körperachse zurück. In sechs dieser Fälle steht der Torhüter dabei still. Jedes Mal hatte er zuvor über die Schulter erfolgreich den Ball beobachtet. Der alte Blick hätte am ersten verpassten Entscheid den tatsächlichen Ball noch erfasst. Eine geringere Torzahl lässt sich aus diesem Sichtvergleich allein nicht ableiten.

## Korrektur und Grenzen

Nur ein Torhüter im Stand kann nach einem erfolgreichen Schulterblick die bisherige Blickrichtung behalten. Dafür muss der erinnerte gegnerische Ball noch vor ihm erwartet werden, nach der bisherigen Blickrichtung im Sichtfeld liegen und beim Zurückdrehen zur Körperachse verloren gehen. Die Prognose nutzt die vorhandene Gedächtnisdauer und den bisherigen, begrenzten Vorhersagehorizont. Eine anstehende Suche, Eigenbesitz, erneute Bewegung und ein zurückgesetztes Gedächtnis beenden die Sonderbehandlung. Die Blickwahl bleibt von einer ungesehenen Richtungsänderung unabhängig. Der mathematische Sichtfeldtest gilt unverändert. Der Patch verändert weder Aktivreichweite noch Grenzwerte oder Bewertung.

## Vergleich

- In der isolierten Situation von Startwert 127 (Schritte 4346 und 4361) bleibt der Blick bei −948/−318, während der Körper unverändert nach +333/−943 ausgerichtet ist. Bei gleichem Standort wird die gegnerische Ballführung erkannt. Bei Startwert 59 (104640 und 104656) bleibt eine über die Schulter gesehene Flanke im Blick. Beide Situationen werden auch seitenverkehrt geprüft.
- Im tatsächlichen Nachlauf von Startwert 127 (Heim 5, Gast 3) bis 4372 unterscheiden sich die erfassten Daten von Torhüter 109 erstmals bei Schritt 76 im Stand mit dem Ball im Mittelfeld. Bei Schritt 4361 ist seine Position daher bereits verschieden. Spieler 237 schiesst in beiden Läufen ab 89832/36309 mm. In 4BH bleibt der Schuss acht Schritte ungesehen und führt in 4372 zum Tor. Mit dem Patch ist der Schuss ab der Abgabe sichtbar und der Torhüter hält ihn in 4369. Die Protokolle stehen in `Probe/Alt.log` und `Probe/Neu.log`.
- Vorher bestehen 2 der 8 neuen Fälle. Nach der Korrektur bestehen 8 von 8 neuen und 428 von 428 gezielt ausgewählten bestehenden Prüfungen. Siehe `Rot.log`, `Gruen.log`, `Regression.log` und `Regression.filter`. Es gab keine weitere Saisonmessung.
