## Erste ausgeführte Ecke je Partie · ME-15, ME-50 und ME-52

Die Spielabfrage liefert pro Partie die 80 Schritte vor der ersten Ausführung, den Schlag selbst und den Weg des Schützen bis zur ersten protokollierten Ballaktion. Die beiden Versionen verwenden dieselben Paarungen. Je Paar stimmen die SHA-256-Prüfsumme des Vorlaufs, die Ausführungszeit, der Schütze, sein Standort, der Start- und der Zielort der Flanke sowie alle übrigen abgefragten Daten im Moment der Ausführung überein.

Erfasst werden Berührung, Pass, Schuss, Ballgewinn oder Tor vor dem nächsten Unterbruch und innert 200 Schritten. Eine Ablenkung ohne eigenes Ereignis kann fehlen. Der Kontakt des Mitspielers zählt nur, wenn er die erste dieser Aktionen ausführt. Für den Vergleich müssen Zeitpunkt, Person und Ballort übereinstimmen. Die Wegmessung endet beim früheren der beiden Folgekontakte oder am Ende des Beobachtungsfensters. Alle Angaben in Metern sind auf volle Millimeter gerundet.

| Messgrösse | Ab 42 | Ab 1042 |
| --- | ---: | ---: |
| Paarungen mit gemeinsamer Ausgangslage | 396 | 396 |
| Bei Ausführung auch die Daten des Schützen identisch | 396 | 396 |
| Abweichende Position oder anderes Laufziel vor oder beim ersten Kontakt | 396 | 396 |
| Davon bereits im ersten Schritt nach dem Schlag | 396 | 396 |
| Davon gleicher erster Kontakt nach Schritt, Person und Ballort | 395 | 394 |
| Davon erster Kontakt durch Mitspieler | 104 | 121 |
| Davon in beiden Versionen eine Klärung | 38 | 40 |
| Bei Klärung gleiche Abseitslinie | 38 | 40 |
| Bei Klärung alle abgefragten Daten ausser Schütze identisch | 37 | 36 |
| Mitspieler am Ball · Schütze in beiden Versionen in Abseitsposition | 1 | 1 |
| Mitspieler am Ball · nur in 4AN in Abseitsposition | 96 | 104 |
| Mitspieler am Ball · nur in 4AO in Abseitsposition | 0 | 0 |
| Klärung · Schütze in beiden Versionen in Abseitsposition | 0 | 0 |
| Klärung · nur in 4AN in Abseitsposition | 37 | 35 |
| Klärung · nur in 4AO in Abseitsposition | 0 | 0 |
| Direkter Abseitspfiff gegen den Schützen in beiden Versionen | 0 | 0 |
| Pfiff nur in 4AN | 18 | 21 |
| Pfiff nur in 4AO | 0 | 0 |
| Pfiff in 4AN und direkter Kontakt des Schützen in 4AO | 14 | 16 |

### Stellung des Schützen bei der Klärung

Die Abseitslinie ergibt sich aus Ballort im Moment des Kontakts, Position des zweitletzten aktiven Gegenspielers und Mittellinie. Positive Werte bedeuten, dass der Schütze näher zur gegnerischen Grundlinie steht. Das allein löst keinen Pfiff aus. Ein direkter Pfiff zählt nur bei einem protokollierten Abseits gegen den Schützen nach der Klärung und vor der nächsten Ballaktion oder Unterbrechung.

| Messgrösse | 4AN ab 42 | 4AO ab 42 | 4AN ab 1042 | 4AO ab 1042 |
| --- | ---: | ---: | ---: | ---: |
| Klärungen mit gleichem Kontakt | 38 | 38 | 40 | 40 |
| Abstand des Schützen zur Grundlinie · Median | 1,125 m | 9,846 m | 1,078 m | 9,486 m |
| Abstand seines Laufziels zur Grundlinie · Median | 6,741 m | 11,000 m | 7,108 m | 11,000 m |
| Abstand des Schützen zur nahen Seitenlinie · Median | 5,736 m | 4,916 m | 5,338 m | 4,735 m |
| Vorsprung zur Abseitslinie · Median | 4,514 m | -3,685 m | 4,676 m | -3,512 m |
| Jenseits der Abseitslinie | 37 | 0 | 35 | 0 |
| Abseitspfiff gegen den Schützen direkt danach | 18 | 0 | 21 | 0 |
| Nächster protokollierter Ballkontakt durch den Schützen | 0 | 15 | 2 | 17 |

### Beispiele für den 2D-Debugger · ME-82

Die ganze Partie mit den angegebenen Kennungen und dem Zielschritt starten. Laufziel und Abseitslinie einblenden. Die drei Startwerte 59, 85 und 1105 stammen aus den automatisierten Tests zur Rückgabe.

| Startwert | Heim | Gast | Zielschritt | Schütze | Ecke | Weiterleitung | Vorsprung 4AN | Vorsprung 4AO | Folge 4AN | Folge 4AO |
| ---: | ---: | ---: | ---: | --- | ---: | --- | ---: | ---: | --- | --- |
| 59 | 8 | 9 | 19876 | Heim Nr. 10 | 19956 | Nr. 7 in 19996 | 5,417 m | -2,818 m | Abseits Schütze 20031 | Kontakt Schütze 20054 |
| 85 | 7 | 9 | 5249 | Gast Nr. 11 | 5329 | Nr. 9 in 5370 | 3,107 m | -5,757 m | Abseits Schütze 5410 | Kontakt Schütze 5419 |
| 1105 | 3 | 8 | 7982 | Gast Nr. 10 | 8062 | Nr. 9 in 8103 | 4,574 m | -3,909 m | Abseits Schütze 8146 | Abstoss 8159 |

| Startwert | Version | Standort bei Weiterleitung in m (X / Y) | Laufziel in m (X / Y) | Ball in m (X / Y) | Abseitslinie in m (X) |
| ---: | --- | --- | --- | --- | ---: |
| 59 | 4AN | 104,053 / 4,727 | 98,408 / 28,900 | 98,636 / 31,907 | 98,636 |
| 59 | 4AO | 95,818 / 4,575 | 94,000 / 5,500 | 98,636 / 31,907 | 98,636 |
| 85 | 4AN | 0,957 / 6,043 | 4,604 / 28,900 | 6,333 / 33,221 | 4,064 |
| 85 | 4AO | 9,821 / 4,902 | 11,000 / 5,500 | 6,333 / 33,221 | 4,064 |
| 1105 | 4AN | 0,982 / 61,922 | 5,906 / 39,100 | 5,722 / 35,008 | 5,556 |
| 1105 | 4AO | 9,465 / 63,282 | 11,000 / 62,500 | 5,722 / 35,008 | 5,556 |

Die Stichprobe umfasst höchstens eine Ecke pro Partie. Sie isoliert die erste Veränderung und wird den Ligapartien nicht zusätzlich zugerechnet.
