# Football Legacy – PRD Mac (Gesamtumfang)

Dec 15, 2026 · @Alexander

## 1. Zusammenfassung und Vision

Football Legacy ist ein Fussball-Manager für den Mac, der als .dmg installiert wird, vollständig mit fiktiven Vereinen, Spielern und Wettbewerben arbeitet und den Funktionsumfang von Football Manager 27 sowie des Manager-Karrieremodus von EA SPORTS FC 27 abdeckt und übertrifft.

Höchste Priorität hat die Match-Engine: Sie soll glaubwürdiger sein als die von FM26 und FM27 und wird in jeder Etappe vor allen anderen Bereichen fertiggestellt und abgenommen (Kapitel 11).

Untertitel des Spiels: «Schreibe Fussball Geschichte». Der Spieler übernimmt als Trainer einen Verein, führt Kader, Taktik, Training, Transfers, Nachwuchs, Stab und Finanzen und erlebt jede Partie in einer 2D- oder 3D-Matchansicht. Über viele Saisons entsteht ein Vermächtnis: Titel, Rekorde, Vereinslegenden und eine eigene Trainerlaufbahn.

**Die drei Versprechen an den Spieler**

1. **Tiefe ohne Leerlauf.** Jede Funktion eines grossen Fussball-Managers ist vorhanden, aber jede Woche im Spiel bringt eine echte Entscheidung statt Klickarbeit.
2. **Eine lebendige, fiktive Fussballwelt.** Alle Länder, alle Ligen, alle Namen sind erfunden und trotzdem glaubwürdig. Keine Lizenzlücken, keine falschen Namen, keine Rechtsrisiken.
3. **Ein Vermächtnis, das bleibt.** Fortschritt, Erfolge und Vereinsgeschichte werden sichtbar festgehalten und über das Konto gesichert.

**Wo Football Legacy über die Vorbilder hinausgeht**

- Vollständige Welt aus einem Guss statt Flickenteppich aus lizenzierten und unlizenzierten Ligen.
- 2D und 3D gleichwertig ab Version 1.0, dazu eine reine Daten- und Textansicht.
- Legacy-System mit Trainerlaufbahn, Vereinsmuseum, Dynastie-Wertung und teilbaren Herausforderungen.
- Erklärende Oberfläche: Jede Zahl lässt sich aufklappen und zeigt, woraus sie entsteht.
- Stadion- und Vereinsausbau als eigener, sichtbarer Spielbereich.
- Cloud-Spielstand und Konto von Anfang an, Online-Karriere mit Freunden.

## 2. Ziele, Nicht-Ziele, Erfolgskriterien

Ziel ist ein vollwertiger Fussball-Manager auf dem Mac, der in jedem Hauptbereich mindestens den Umfang von FM27 erreicht und in sechs benannten Bereichen klar darüber liegt.

**Produktziele**

| ID | Ziel | Messbar an |
| --- | --- | --- |
| Z-01 | Funktionsparität mit FM27 in allen Hauptbereichen | Abgleichstabelle in Kapitel 4 ist zu 100 % mit «vorhanden» belegt |
| Z-02 | Mehrwert gegenüber FM27 und FC 27 | Alle Zeilen «Football Legacy geht weiter» in Kapitel 4 umgesetzt |
| Z-03 | Ausschliesslich fiktive Inhalte | Kein realer Vereins-, Spieler-, Wettbewerbs- oder Sponsorenname im Auslieferungszustand; automatische Prüfung im Daten-Build |
| Z-04 | Installierbar als .dmg | Signierte und notarisierte .dmg, Start ohne Sicherheitswarnung auf einem frischen Mac |
| Z-05 | Flüssiger Spielfluss | Leistungsbudgets aus Kapitel 24 eingehalten |
| Z-06 | Langzeitmotivation | Karriere über 30 Saisons ohne Abstürze, Datenfehler oder kippende Spielbalance |
| Z-07 | Glaubwürdige Simulation | Statistische Zielwerte aus Kapitel 27 eingehalten |

**Nicht-Ziele**

- Keine realen Lizenzen, keine realen Namen, keine Nachbildung realer Gesichter, Wappen oder Trikots.
- Kein direkt gesteuertes Fussballspiel. Der Spieler coacht, er steuert keine Spielfiguren mit dem Controller.
- Kein Pay-to-win, keine Kartenpakete, keine käuflichen Spielvorteile.
- Windows, iOS und Konsolen sind nicht Teil dieser PRD. Windows folgt nach Abschluss der Mac-Version aus derselben Codebasis. Für iOS besteht eine eigene PRD.
- Keine vom Spiel mitgelieferten Echtnamen-Pakete.

**Erfolgskriterien für Version 1.0**

| Kriterium | Zielwert |
| --- | --- |
| Absturzfreie Sitzungen | mindestens 99,5 % |
| Tagesfortschritt bei mittlerer Datenbank | höchstens 1,5 Sekunden pro Spieltag ohne eigenes Spiel |
| Laden eines Spielstands | höchstens 15 Sekunden bei mittlerer Datenbank |
| Erste Partie nach Neustart einer Karriere | innerhalb von 10 Minuten erreichbar, mit geführtem Einstieg |
| Anteil Testspieler, die eine volle Saison abschliessen | mindestens 60 % |

## 3. Grundsatzentscheide und Rahmenbedingungen

Die folgenden Entscheide sind gesetzt und gelten für alle Kapitel.

| Thema | Festlegung |
| --- | --- |
| Name | Football Legacy – Schreibe Fussball Geschichte |
| Plattform | macOS zuerst, Auslieferung als .dmg. Windows erst nach Abschluss der Mac-Version |
| Engine | Unity 6.7, eine Codebasis für Mac und später Windows |
| Inhalte | Alle Länder mit fiktiven Ligen, Vereinen und Spielern, im Aufbau an echte Fussballstrukturen angelehnt |
| Matchdarstellung | 2D-Draufsicht zuerst, 3D-Ansicht danach auf denselben Simulationsdaten |
| Konto | Anmeldung per E-Mail, Cloud-Spielstand von Anfang an |
| Hosting | Railway für API, Datenbank und Dateiablage |
| Optik | Dark und Light Mode, professionelle, ruhige Oberfläche |
| Trainer | Trainer-Erstellung mit Editor für Aussehen und Profil |
| Spielgefühl | Umfang und Detailtiefe eines grossen Fussball-Managers, ergänzt um Gamification |
| Sprache | Deutsch (Schweizer Schreibweise) als Leitsprache, Englisch zum Release, weitere Sprachen danach |
| Priorität | Die Match-Engine hat Vorrang vor allen anderen Bereichen (Kapitel 11) |
| 3D-Inhalte | Eigene Modelle aus Blender |
| Zeitplan | Kein Zeitplan; eine Etappe endet, wenn ihr Freigabekriterium erfüllt ist |

**Rechtliche Leitplanken**

- Länder- und Ortsnamen sind geografische Angaben und dürfen verwendet werden. Vereinsnamen, Wappen, Trikots, Stadionnamen, Wettbewerbsnamen, Sponsoren und Personen sind immer erfunden.
- Der Namensgenerator prüft jede erzeugte Kombination gegen eine interne Ausschlussliste realer Vereine und bekannter Personen. Treffer werden verworfen und neu erzeugt.
- Spielerbilder, Wappen und Stadionbilder sind KI-erzeugte, erfundene Motive oder entstehen aus einem Baukasten. Es gibt keine Nachbildung realer Personen.
- Verbands- und Wettbewerbskürzel realer Organisationen werden nicht verwendet. Kontinentale und weltweite Wettbewerbe tragen eigene Namen.

**Annahmen dieser PRD**

- Entwicklung durch eine Einzelperson mit KI-Unterstützung. Deshalb ist der Gesamtumfang in Etappen geschnitten (Kapitel 28), jede Etappe ist für sich spielbar.
- Die Simulation ist reines C# ohne Engine-Abhängigkeit. Sie läuft dadurch ohne Unity in automatischen Tests und später unverändert auf weiteren Plattformen.

## 4. Messlatte: Abgleich mit FM27 und FC 27

Football Legacy übernimmt jede hier aufgeführte Funktion der Vorbilder und setzt in jeder Zeile einen eigenen Schritt darüber. Der Stand der Vorbilder stammt aus den offiziellen Feature-Seiten, abgerufen am 15.12.2026.

| Bereich | Stand der Vorbilder | Football Legacy geht weiter | Quelle |
| --- | --- | --- | --- |
| Taktik am Spielfeldrand | Anpassungen während des Spiels direkt von der Seitenlinie, auf Team- und Spielerebene; die Bank meldet Umstellungen des Gegners | Zusätzlich vorbereitete Wenn-dann-Regeln (z. B. «bei Rückstand ab 70. Minute») und gespeicherte Spielpläne je Gegnertyp | [FM27 Taktik](https://www.footballmanager.com/de/fm27/features/fm27-taktische-anpassungen-und-verbesserungen-bei-der-match-engine) |
| Strafraumverhalten | Anweisungen für Angreifer: spät einlaufen oder Abwehrlinie angreifen, Zielzone wählbar | Laufwege im Taktikbrett einzeichnen, pro Standardsituation und pro Angriffsseite | [FM27 Taktik](https://www.footballmanager.com/de/fm27/features/fm27-taktische-anpassungen-und-verbesserungen-bei-der-match-engine) |
| Zurufe und Ansprachen | Zurufe wirken auf die Psyche, abhängig von Persönlichkeit und Spielsituation | Wirkungsvorschau je nach Kenntnis des Spielers; Ansprachen lernen aus früheren Reaktionen | [FM27 Taktik](https://www.footballmanager.com/de/fm27/features/fm27-taktische-anpassungen-und-verbesserungen-bei-der-match-engine) |
| Bewegung in der Match-Engine | Neue Dribbling-Aktionen, Tempo und Beschleunigung anhand von Trackingdaten, Ausdauer wirkt stärker | Deterministische Positionssimulation, identisch in 2D, 3D und Textansicht; jede Szene exakt wiederholbar | [FM27 Taktik](https://www.footballmanager.com/de/fm27/features/fm27-taktische-anpassungen-und-verbesserungen-bei-der-match-engine) |
| 2D-Ansicht | Überarbeitete 2D-Darstellung mit kleineren Scheiben und klarerem Ball | Taktische Ebenen live einblendbar: Formation, Passlinien, Pressingzonen, Abseitslinie | [FM27 2D und Editor](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt) |
| Spieldaten | Heatmaps, Spielzonen, Passkarten, genauere Dezimalwerte, Passlängen getrennt | Jede Kennzahl aufklappbar mit Herleitung und Ligavergleich | [FM27 2D und Editor](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt) |
| Pokalauslosungen | Moderierte Ziehung mit Tempo-Optionen | Alle Auslosungen der Welt, auch Ligaphasen kontinentaler Wettbewerbe, mit Setztöpfen | [FM27 Spielwelt](https://www.footballmanager.com/de/fm27/features/tiefere-fussballwelt-mehr-immersion-fm27) |
| Deadline Day | Eigener Ablauf für den letzten Transfertag; in FC 27 auf 20 Stunden erweitert | Stundenticker mit parallelen Verhandlungen, Medizincheck und Registrierungsfrist | [FM27 Spielwelt](https://www.footballmanager.com/de/fm27/features/tiefere-fussballwelt-mehr-immersion-fm27), [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive) |
| Transferverhandlung | Verhandlung in Stufen mit Spannungsanzeige; Klauseln für Rückkauf, Weiterverkauf, Vorkauf, Raten, Tausch; Beraterangebote im ganzen Fenster | Verhandlungsprotokoll, Beraterbeziehungen über Jahre, Paketgeschäfte mit mehreren Spielern | [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive), [FM27 Spielwelt](https://www.footballmanager.com/de/fm27/features/tiefere-fussballwelt-mehr-immersion-fm27) |
| Dynamische Spielerstärke | Gesamtwert schwankt nach Form, Moral und Fitness | Tagesform als sichtbares Band je Attributgruppe statt einer einzigen Zahl | [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive) |
| Scouting | Vier Berichtsstufen; Weiterverkaufsklauseln im Bericht; Talente direkt aus Wettbewerbsansichten vormerken | Wissensstand mit Unsicherheitsbereich je Attribut, Scouting-Netz auf der Weltkarte | [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive), [FM27 Spielwelt](https://www.footballmanager.com/de/fm27/features/tiefere-fussballwelt-mehr-immersion-fm27) |
| Nachwuchs | Sechs Wachstumsprofile, bis zu sieben Positionen pro Spieler | Wachstumskurven plus Persönlichkeit, Mentoring und Akademieführung mit Jugendturnieren | [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive) |
| Trainerstab | Zwölf Trainer in vier Bereichen, die Potenzial unterschiedlich genau einschätzen | Vollständiger Stab mit 20 Rollen und Genauigkeitsmodell (Kapitel 15) | [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive) |
| Regeln und Sanktionen | Ligareformen, einstellbare Abseitsregel, Kaderkostenregeln; Punktabzüge bei Finanzfehlern | Regelwerk je Wettbewerb frei einstellbar, Finanzregeln mit abgestuften Sanktionen | [FM27 2D und Editor](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt), [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive) |
| Frauenfussball | Frauenwettbewerbe mit eigenen Regeln im Spiel | Fiktive Frauenligen in allen voll spielbaren Nationen, gemeinsame Welt; als erste Erweiterung nach Version 1.0 | [FM27 2D und Editor](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt) |
| Nachrichten und Spielfluss | Neuer Newsbereich, «Fortfahren» mit drei Voreinstellungen und eigener Einstellung | Zusätzlich Wochenplan mit Delegation: Der Spieler legt fest, was ihn unterbrechen darf | [FM27 Spielwelt](https://www.footballmanager.com/de/fm27/features/tiefere-fussballwelt-mehr-immersion-fm27) |
| Editor | In-Game-Editor mit neuer Oberfläche | Ein- und ausschaltbarer Editor im Lieferumfang, eigene Spielerbilder, Wappen und Stadionbilder, mitgeliefertes fiktives Bildpaket | [FM27 2D und Editor](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt) |
| Szenarien | Eigene Herausforderungen erstellen und per Code teilen | Herausforderungen mit Teilen-Code, Bestenlisten und Legacy-Punkten | [FC 27 Karriere](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive) |
| Komfort | Bis zu drei Statusmarkierungen je Spieler, Beste Elf, Ratschläge des Stabs mit Schnelllinks | Alles enthalten; Ratschläge nennen zusätzlich ihre Datengrundlage | [FM27 2D und Editor](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt) |
| Plattformen | PC und Mac, Konsole, Mobil | Mac als .dmg, danach Windows | [FM27 Ankündigung](https://www.footballmanager.com/de/node/1106) |

Alle weiteren Kernfunktionen eines grossen Fussball-Managers, die in den Feature-Seiten nicht eigens genannt sind (Kaderdynamik, Trainingsplanung, Medizin, Vorstand, Nationalteams, Daten-Hub), sind in den Kapiteln 5 bis 23 vollständig spezifiziert.

## 5. Spielwelt und Datenbank

Die Welt umfasst alle 211 Fussballnationen mit erfundenen Ligen, Vereinen und Personen und wird aus einem Startwert vollständig erzeugt. Die Spalte «Etappe» verweist in allen folgenden Kapiteln auf den Release-Plan in Kapitel 28.

**Aufbau der Welt**

| Stufe | Umfang | Simulation |
| --- | --- | --- |
| Voll spielbar | 60 Nationen mit je 2 bis 6 Ligastufen, Pokalen, Reserven und Nachwuchs | Jede Partie mit Aufstellung, Ereignissen und Statistik |
| Ansicht | Weitere Ligen dieser Nationen unterhalb der spielbaren Stufen | Ergebnisse und Tabellen, Spieler mit Kurzprofil |
| Hintergrund | Übrige 151 Nationen | Nationalteam, Spielerpool, Vereine als Transferpartner mit Kurzsimulation |

**Voll spielbare Nationen (60)**

E1 startet mit Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich und den Niederlanden; die übrigen folgen in E3. Die Auswahl lässt sich später über den Welt-Editor ändern.

| Kontinent | Nationen |
| --- | --- |
| Europa (30) | Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich, Niederlande, Portugal, Belgien, Schottland, Türkei, Griechenland, Dänemark, Schweden, Norwegen, Polen, Tschechien, Kroatien, Serbien, Ukraine, Rumänien, Ungarn, Irland, Wales, Nordirland, Finnland, Bulgarien, Slowakei, Slowenien |
| Südamerika (10) | Argentinien, Brasilien, Uruguay, Kolumbien, Chile, Peru, Ecuador, Paraguay, Bolivien, Venezuela |
| Nord- und Mittelamerika (5) | USA, Mexiko, Kanada, Costa Rica, Honduras |
| Asien und Australien (8) | Japan, Südkorea, China, Australien, Saudi-Arabien, Katar, Indien, Indonesien |
| Afrika (6) | Ägypten, Marokko, Südafrika, Nigeria, Tunesien, Algerien |
| Ozeanien (1) | Neuseeland |

**Datenbankgrössen beim Karrierestart**

| Grösse | Personen in der Welt | Gedacht für |
| --- | --- | --- |
| Klein | ca. 25 000 | Schnelles Spiel, ältere Macs |
| Mittel | ca. 80 000 | Standard |
| Gross | ca. 200 000 | Maximale Transfer- und Scoutingtiefe |
| Individuell | frei gewählt nach Nationen und Ligen | Kenner |

**Anforderungen**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| WELT-01 | Weltgenerator erzeugt aus einem Startwert reproduzierbar Nationen, Ligen, Vereine, Stadien, Spieler, Stab, Berater, Schiedsrichter und Journalisten | E1 |
| WELT-02 | Zwei Startarten: «Standardwelt» (für alle gleich, vergleichbar) und «Neue Welt» (zufälliger Startwert, einmalig) | E1 |
| WELT-03 | Namensgenerator je Sprachraum für Personen, Orte, Vereine, Stadien und Wettbewerbe; Ausschlussliste realer Namen | E1 |
| WELT-04 | Vereinsidentität wird erzeugt: Gründungsjahr, Farben, Wappen aus Baukasten, Trikotsatz, Spitzname, Rivalen, Fanbasis, Vereinsphilosophie | E1 |
| WELT-05 | Spielstärke, Finanzkraft und Infrastruktur folgen einer glaubwürdigen Verteilung je Nation und Ligastufe | E1 |
| WELT-06 | Jede Person hat Nationalität, Zweitnationalität, Sprachen, Geburtsort und Karriereverlauf vor Spielstart | E2 |
| WELT-07 | Welt entwickelt sich: Nationenwertung, Ligastärke, Vereinsruf und Finanzen verändern sich über Jahrzehnte | E2 |
| WELT-08 | Generierte Nachwuchsspieler ersetzen abtretende Spieler; Talentdichte hängt von Nation, Verein und Akademie ab | E1 |
| WELT-09 | Vereinsgeschichte wird fortgeschrieben: Titel, Rekorde, Legenden, höchste Siege, Zuschauerrekorde | E2 |
| WELT-10 | 60 Nationen voll spielbar, 151 Nationen im Hintergrund | E3 (E1 startet mit 8 Nationen) |
| WELT-11 | Frauenfussball als Teil derselben Welt mit eigenen Ligen, Vereinsabteilungen und Transfermarkt | nach 1.0 |
| WELT-12 | Ligen lassen sich während der Karriere zu- und abschalten | E3 |
| WELT-13 | Wappen- und Trikotgenerator mit Formen, Mustern und Farbregeln; Ergebnis je Verein dauerhaft gespeichert | E1 (2D), E4 (3D-Trikots) |
| WELT-14 | Gesichtergenerator (Baukasten) für alle Personen ohne Bild aus dem Bildpaket, Alterung über die Jahre | E2 (2D-Porträt), E4 (3D) |
| WELT-15 | Automatische Prüfung im Daten-Build: kein realer Name, keine doppelten Vereinsnamen pro Nation, alle Kader vollständig | E1 |

## 6. Karrierestart und Managerprofil

Eine neue Karriere ist in fünf Schritten angelegt: Welt wählen, Trainer erstellen, Spielart wählen, Verein wählen, Einstieg.

**Spielarten**

| Spielart | Beschreibung | Etappe |
| --- | --- | --- |
| Karriere | Freie Vereinswahl, offenes Ende | E1 |
| Vom Amateur zum Weltklub | Start ohne Lizenz und Ruf bei einem Verein der untersten Stufe | E2 |
| Arbeitslos starten | Bewerbungen und Vorstellungsgespräche, bis ein Verein zusagt | E2 |
| Eigener Verein | Verein mit Name, Farben, Wappen, Stadion und Startkader neu gründen und in die unterste Liga einsetzen | E3 |
| Sportdirektor | Kader und Transfers führen, ein KI-Trainer stellt auf und coacht | E5 |
| Herausforderung | Vorgegebene Ausgangslage mit Ziel und Frist (Kapitel 20) | E3 |
| Schnellstart | Reduzierte Aufgaben, Stab übernimmt Training, Scouting und Medien | E1 |
| Online-Karriere | Mehrere menschliche Trainer in derselben Welt (Kapitel 22) | E5 |

**Anforderungen**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| START-01 | Trainer-Editor: Name, Geburtsdatum, Nationalität, Sprachen, Aussehen aus Baukasten (Kopf, Frisur, Bart, Brille, Körperbau, Kleidung am Spielfeldrand) | E1 (2D), E4 (3D) |
| START-02 | Trainerprofil mit Werten in drei Gruppen: Coaching (Angriff, Verteidigung, Taktik, Technik, Fitness, Torhüter, Jugend), Mental (Motivation, Disziplin, Menschenführung, Anpassung), Wissen (Spielerbeurteilung, Potenzialbeurteilung, Verhandlung, Medien) | E1 |
| START-03 | Herkunft wählbar: ehemaliger Profi, Halbprofi, Amateur, Quereinsteiger. Die Wahl bestimmt Startpunkte, Ruf und erste Lizenz | E1 |
| START-04 | Trainerlizenzen in sechs Stufen; Kurse kosten Zeit und Geld, der Verein kann sie bezahlen | E2 |
| START-05 | Trainerstil als Auswahl von bis zu drei Merkmalen (z. B. «Förderer junger Spieler», «Taktiker», «Motivator»), die Reaktionen von Spielern, Vorstand und Medien prägen | E2 |
| START-06 | Vereinsauswahl mit Karte, Filter und Kurzporträt: Ruf, Finanzen, Kaderstärke, Erwartung des Vorstands, Schwierigkeitseinschätzung | E1 |
| START-07 | Antrittsgespräch mit dem Vorstand: Saisonziel, Spielphilosophie und Budgetverteilung werden verhandelt | E2 |
| START-08 | Geführter Einstieg in der ersten Woche: Stab stellt Kader, Stärken, Lücken und nächste Aufgaben vor. Jederzeit abschaltbar | E1 |
| START-09 | Schwierigkeit in einzelnen Reglern: Transferhärte, Verletzungshäufigkeit, Geduld des Vorstands, Attributsichtbarkeit | E2 |
| START-10 | Jobmarkt während der Karriere: Angebote, Bewerbungen, Vorstellungsgespräche, Kündigung, Entlassung mit Abfindung | E2 |
| START-11 | Parallele Tätigkeit als Vereins- und Nationaltrainer | E3 |
| START-12 | Trainerwerte entwickeln sich durch Erfahrung, Lizenzen und Entscheidungen im Legacy-System | E2 |

## 7. Spielermodell

Jeder Spieler besteht aus sichtbaren Attributen (Skala 1 bis 20), verborgenen Eigenschaften, einer Persönlichkeit, einem körperlichen Zustand und einer Laufbahn. Die vollständige Attributliste steht im Anhang.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| SPI-01 | 38 sichtbare Feldspieler-Attribute in den Gruppen Technik, Mental und Physis; 13 eigene Torhüter-Attribute | E1 |
| SPI-02 | Verborgene Eigenschaften: Konstanz, Wichtige Spiele, Verletzungsanfälligkeit, Vielseitigkeit, Anpassungsfähigkeit, Ehrgeiz, Loyalität, Professionalität, Druckresistenz, Sportlichkeit, Temperament, Streitlust | E1 |
| SPI-03 | Aktuelle Stärke und Potenzial als interne Werte (1 bis 200). Dem Spieler werden sie nur als Einschätzung des Stabs mit Unsicherheitsbereich gezeigt | E1 |
| SPI-04 | Positionseignung auf 14 Feldpositionen in vier Stufen; Umschulung durch Training und Einsätze | E1 |
| SPI-05 | Rolleneignung getrennt für «mit Ball» und «gegen den Ball» | E2 |
| SPI-06 | Starker Fuss und Fähigkeit des schwachen Fusses, Körpergrösse, Gewicht, Sprungreichweite | E1 |
| SPI-07 | Besondere Spielweisen (z. B. «zieht nach innen», «spielt riskante Pässe», «geht selten ins Dribbling»), erlernbar und abtrainierbar | E2 |
| SPI-08 | Persönlichkeitstyp wird aus den verborgenen Eigenschaften abgeleitet und als Begriff angezeigt (z. B. «Musterprofi», «Führungsspieler», «Eigenbrötler») | E2 |
| SPI-09 | Zustand: Kondition, Spielpraxis, Müdigkeit über Wochen, Verletzungsrisiko, Moral, Form der letzten zehn Spiele | E1 |
| SPI-10 | Tagesform als sichtbares Band je Attributgruppe, gespeist aus Form, Moral, Spielpraxis und Müdigkeit | E2 |
| SPI-11 | Entwicklung nach individueller Wachstumskurve (acht Kurventypen von «Frühstarter» bis «Spätzünder»), beeinflusst durch Training, Einsatzzeit, Mentoring, Verletzungen und Persönlichkeit | E1 (Grundmodell), E2 (vollständig) |
| SPI-12 | Alterung: körperliche Attribute fallen je nach Typ ab 29 bis 33, mentale steigen bis ins hohe Fussballalter | E1 |
| SPI-13 | Laufbahn nach der Karriere: Rücktritt, Wechsel in Trainer-, Scout- oder Funktionärsrolle | E3 |
| SPI-14 | Beziehungen: Freundschaften, Rivalitäten, Lieblingsvereine, Lieblingstrainer, Landsleute-Effekt | E2 |
| SPI-15 | Sprache und Eingewöhnung nach Auslandswechsel mit Einfluss auf Leistung und Moral | E2 |
| SPI-16 | Marktwert aus Stärke, Potenzial, Alter, Vertrag, Ruf, Liga und Form; je Verein leicht abweichend bewertet | E1 |
| SPI-17 | Vollständige Statistik je Saison und Karriere, inklusive Daten aus Kapitel 19 | E1 (Basis), E3 (vollständig) |
| SPI-18 | Spielerprofil zeigt Karriereverlauf, Verletzungshistorie, Auszeichnungen, Vertragsverlauf und Scoutingstand | E2 |
| SPI-19 | Bis zu drei frei wählbare Statusmarkierungen je Spieler (z. B. «Sprachkurs», «Führungstraining», «für Reserve verfügbar») | E2 |
| SPI-20 | Jede Bewertung ist aufklappbar und zeigt, welche Attribute und Zustände sie bestimmen | E2 |

## 8. Kader und Mannschaftsführung

Der Kader ist ein soziales Gefüge: Stimmung, Hierarchie und Versprechen wirken direkt auf Leistung und Transferwünsche.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| KAD-01 | Kaderübersicht mit frei wählbaren Spalten, gespeicherten Ansichten, Filtern und Vergleich zweier Spieler | E1 |
| KAD-02 | Teams je Verein: erste Mannschaft, Reserve, Altersstufen U21, U19, U17; Spieler zwischen Teams verschieben | E1 (erste Mannschaft, Reserve), E2 |
| KAD-03 | Kaderregeln je Wettbewerb: Kadergrösse, einheimisch ausgebildete Spieler, Ausländerplätze, Altersgrenzen, Registrierung | E2 |
| KAD-04 | Rückennummern, Kapitän und Vizekapitän, Kapitänsrangliste per Drag-and-drop | E1 |
| KAD-05 | Spielzeitstatus je Spieler (Schlüsselspieler bis Perspektivspieler) als Vertragsbestandteil mit Folgen bei Nichteinhaltung | E2 |
| KAD-06 | Hierarchie: Führungsgruppe, einflussreiche Spieler, Mitläufer. Einfluss wächst mit Vereinszugehörigkeit, Alter, Leistung und Persönlichkeit | E2 |
| KAD-07 | Soziale Gruppen nach Sprache, Alter, Herkunft und gemeinsamer Zeit; Neuzugänge müssen Anschluss finden | E2 |
| KAD-08 | Mannschaftsstimmung als Summe aus Ergebnissen, Spielzeit, Verträgen, Trainerbeziehung und Gruppenklima | E1 (einfach), E2 |
| KAD-09 | Einzelgespräche: Lob, Kritik, Spielzeit, Vertrag, Wechselwunsch, Form, Verhalten. Reaktion hängt von Persönlichkeit und Vertrauen ab | E2 |
| KAD-10 | Versprechen mit Frist (Spielzeit, Verstärkung, neuer Vertrag, Freigabe). Gebrochene Versprechen senken Vertrauen im ganzen Kader | E2 |
| KAD-11 | Mannschaftssitzungen und Ansprachen vor dem Spiel, in der Pause und nach dem Spiel, mit Ton und Adressat | E2 |
| KAD-12 | Verhaltenskodex und Sanktionen: Verwarnung, Geldstrafe, Suspendierung, Versetzung in die Reserve | E2 |
| KAD-13 | Mentoring: erfahrene Spieler prägen Persönlichkeit und Spielweisen junger Spieler in Kleingruppen | E2 |
| KAD-14 | Kaderplaner über drei Saisons: Positionstiefe, auslaufende Verträge, Nachfolger, Altersstruktur | E2 |
| KAD-15 | Beste Elf der Saison und der Vereinsgeschichte | E2 |
| KAD-16 | Belastungssteuerung: Warnung bei Überlastung, Rotationsvorschlag des Stabs mit Begründung | E2 |
| KAD-17 | Unzufriedenheit eskaliert in Stufen: Gespräch, öffentliche Aussage, Wechselwunsch, Trainingsstreik. Jede Stufe ist umkehrbar | E2 |

## 9. Taktik

Die Taktik wird in zwei getrennten Zuständen geplant, «mit Ball» und «gegen den Ball», und lässt sich während des Spiels vom Spielfeldrand aus anpassen.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| TAK-01 | Taktikbrett mit frei verschiebbaren Positionen auf einem Raster; eigene Formation je Zustand (mit Ball, gegen den Ball) | E1 (eine Formation), E2 |
| TAK-02 | 30 Standardformationen als Vorlage, eigene Formationen speicherbar | E1 |
| TAK-03 | Rollen je Position, getrennt für beide Zustände; mindestens 45 Rollen (Liste im Anhang) | E1 (16 Rollen), E2 |
| TAK-04 | Teamanweisungen mit Ball: Mentalität, Tempo, Passlänge, Breite, Spielaufbau über Zentrum oder Flügel, Risiko, Flankenart, Abschlussverhalten, Zeitspiel | E1 (Kern), E2 |
| TAK-05 | Teamanweisungen gegen den Ball: Pressinghöhe, Pressingintensität, Höhe der Abwehrlinie, Kompaktheit, Zweikampfhärte, Abseitsfalle, Pressingauslöser, Lenken nach innen oder aussen | E1 (Kern), E2 |
| TAK-06 | Umschaltverhalten: Gegenpressing oder Rückzug nach Ballverlust, Konter oder Ballsicherung nach Ballgewinn, Abwurfziele des Torhüters | E2 |
| TAK-07 | Spieleranweisungen je Rolle, einschliesslich Strafraumverhalten: spät einlaufen oder Linie angreifen, Zielzone kurzer Pfosten, Mitte, langer Pfosten | E2 |
| TAK-08 | Laufwege im Taktikbrett einzeichnen (Hinterlaufen, Einrücken, Tiefenlauf), je Angriffsseite | E3 |
| TAK-09 | Standardsituationen-Editor: Ecken, Freistösse, Einwürfe, Anstoss, offensiv und defensiv, mit Positionen, Laufwegen und Schützen | E2 |
| TAK-10 | Gegneranweisungen je Gegenspieler oder Position: eng decken, auf schwachen Fuss lenken, hart angehen, pressen | E2 |
| TAK-11 | Drei aktive Taktiken gleichzeitig trainierbar, mit Vertrautheit je Taktik und je Spieler | E2 |
| TAK-12 | Vertrautheit in sieben Bereichen (Formation, Rolle, Tempo, Pressing, Breite, Passspiel, Standardsituationen) wirkt auf die Ausführung | E2 |
| TAK-13 | Anpassungen vom Spielfeldrand ohne Wechsel in den Taktikbildschirm, auf Team- und Spielerebene; bleiben aktiv bis zur Rücknahme | E2 |
| TAK-14 | Wenn-dann-Regeln: vorbereitete Reaktionen auf Spielstand, Minute, Platzverweis oder gegnerische Umstellung; im Spiel einzeln bestätigbar oder automatisch | E3 |
| TAK-15 | Spielpläne je Gegnertyp speichern (z. B. «gegen tief stehend», «gegen Pressingteam») und vor dem Spiel zuweisen | E3 |
| TAK-16 | Taktikanalyse vor dem Spiel: erwartete Aufstellung des Gegners, Stärken, Schwächen, Empfehlung des Stabs mit Datengrundlage | E2 |
| TAK-17 | Taktik-Simulator: Testspiel der eigenen Taktik gegen eine frei wählbare Gegnertaktik, ohne Folgen für die Karriere | E3 |
| TAK-18 | Jede Anweisung zeigt ihre Wirkung im Brett als Vorschau (Positionen, Abstände, Laufwege) | E2 |
| TAK-19 | KI-Trainer mit eigener Handschrift: bevorzugte Formationen, Risikoneigung, Wechselverhalten, Reaktion auf Spielverlauf | E1 (einfach), E2 |
| TAK-20 | Taktiken exportieren, importieren und per Code teilen | E3 |

## 10. Training, Entwicklung und Medizin

Training wird als Wochenplan aus Einheiten geführt und entscheidet über Entwicklung, Taktikvertrautheit, Frische und Verletzungsrisiko.

**Training**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| TRA-01 | Wochenkalender mit bis zu drei Einheiten pro Tag; 40 Einheitentypen in den Bereichen Allgemein, Angriff, Verteidigung, Technik, Taktik, Physis, Standards, Torhüter, Regeneration, Teambuilding | E1 (8 Typen), E2 |
| TRA-02 | Vorlagen für Wochentypen (ein Spiel, zwei Spiele, Vorbereitung, Winterpause) und eigene Vorlagen | E2 |
| TRA-03 | Delegation an den Co-Trainer mit einstellbarem Schwerpunkt | E1 |
| TRA-04 | Individualtraining: Zielposition, Zielrolle, Attributschwerpunkt, Spielweise erlernen oder ablegen, schwacher Fuss | E2 |
| TRA-05 | Trainingsgruppen und Mentoring-Gruppen | E2 |
| TRA-06 | Intensität je Spieler automatisch nach Zustand oder von Hand; Ruhetage | E2 |
| TRA-07 | Trainingsleistung je Spieler als Note pro Woche, sichtbar in Kader und Profil | E2 |
| TRA-08 | Spielvorbereitung als Einheiten: Gegneranalyse, Standards, taktische Schwerpunkte mit Bonus im nächsten Spiel | E2 |
| TRA-09 | Saisonvorbereitung: Testspiele planen, Trainingslager buchen (Ort, Dauer, Kosten, Wirkung auf Fitness und Zusammenhalt) | E2 |
| TRA-10 | Qualität des Trainings hängt von Stabwerten, Arbeitsbelastung der Trainer und Infrastruktur ab; als Sterne je Bereich angezeigt | E2 |
| TRA-11 | Trainingsplan und Spielvorbereitung lassen sich direkt aus Nachrichten heraus ändern | E2 |
| TRA-12 | Entwicklungsbericht je Spieler: Veränderung der Attribute über 3, 6 und 12 Monate mit Ursachen | E2 |

**Medizin und Belastung**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| MED-01 | Verletzungsmodell mit 120 Verletzungsarten, Schweregrad, Ausfallzeit als Spanne, Rückfallrisiko | E1 (20 Arten), E2 |
| MED-02 | Behandlungswahl: konservativ, Operation, Spezialist, Fitspritzen mit Risiko | E2 |
| MED-03 | Aufbautraining nach Verletzung in Stufen bis zur vollen Belastung | E2 |
| MED-04 | Medizinzentrum: Risikobewertung je Spieler aus Belastung, Müdigkeit, Alter, Vorgeschichte und Platzzustand | E2 |
| MED-05 | Sportwissenschaft senkt Risiko und beschleunigt Erholung, abhängig von Stab und Einrichtung | E2 |
| MED-06 | Belastung durch Reisen, Länderspiele und Spieldichte wird berücksichtigt | E3 |
| MED-07 | Krankheiten, Formtiefs und private Ereignisse als seltene Ereignisse mit Gesprächsoption | E3 |

## 11. Spieltag und Match-Engine

Die Match-Engine ist das Herzstück von Football Legacy und hat Vorrang vor jedem anderen Bereich. Jede Partie entsteht vollständig aus einer physikalischen Positionssimulation mit 22 eigenständig wahrnehmenden und entscheidenden Spielern, ohne vorbestimmte Ergebnisse. 2D-, 3D- und Textansicht zeigen dieselben Simulationsdaten.

Der Massstab ist eine Simulation, die glaubwürdiger wirkt als die Match-Engines von FM26 und FM27. «So real wie möglich» ist kein Gefühl, sondern über die Abnahme in 11.9 und die Zielkorridore in Kapitel 27 messbar festgelegt.

### 11.1 Grundsätze

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-01 | Keine Ergebnisvorgabe: Resultate werden nie gewürfelt, es gibt kein Drehbuch und keinen versteckten Ausgleich zugunsten oder zulasten einer Mannschaft. Ein Tor fällt nur, wenn der Ball in der Simulation die Linie überquert | E1 |
| ME-02 | Ein einziges Modell für 2D, 3D, Text, Highlights und Wiederholungen. Die Schnellsimulation für fremde Partien wird laufend statistisch an die Vollsimulation angeglichen | E1 |
| ME-03 | Feld von 105 × 68 Metern; Bewegung und Ball werden 20-mal pro Sekunde Spielzeit berechnet. Jeder Spieler entscheidet neu, sobald seine Reaktionszeit abgelaufen ist | E1 |
| ME-04 | Deterministisch: gleicher Startwert und gleiche Eingaben ergeben auf jedem Gerät exakt dieselbe Partie. Jede Szene ist wiederholbar, ohne Videodaten zu speichern | E1 |
| ME-05 | Jedes der 38 Feldspieler- und 13 Torhüter-Attribute hat eine dokumentierte und getestete Wirkung; kein Attribut ist Zierde | E1 (Kern), E2 |
| ME-06 | Erklärbar: Im Analysemodus zeigt jede Szene, welche Optionen ein Spieler sah, wie er sie bewertete und warum die Ausführung gelang oder misslang | E2 |
| ME-07 | Vorrang: Kein anderer Bereich des Spiels wird ausgebaut, solange die Match-Engine ihre Abnahme für die laufende Etappe nicht besteht | E1 |

### 11.2 Wahrnehmung und Entscheidung

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-10 | Sichtfeld und Umblicken: Ein Spieler kennt nur, was er gesehen hat. Übersicht und Antizipation bestimmen, wie oft er sich umsieht und wie gut er Mit- und Gegenspieler im Rücken einschätzt | E1 (einfach), E2 |
| ME-11 | Reaktionszeit je Spieler aus Konzentration, Antizipation, Müdigkeit und Überraschung | E1 |
| ME-12 | Optionen am Ball: Pass in den Fuss, Pass in den Lauf, Steilpass, Verlagerung, Flanke, Dribbling, Abschluss, Ball halten, Klären. Jede Option wird nach Gewinn an Torgefahr und Risiko des Ballverlusts bewertet | E1 |
| ME-13 | Die Bewertung hängt von Rolle, Anweisungen, Mentalität, Spielstand, Minute und Persönlichkeit ab (Flair, Mut, Entschlossenheit, Teamwork) | E1 (Kern), E2 |
| ME-14 | Ausführungsfehler als Streuung von Richtung und Schärfe, abhängig von Attribut, Gegnerdruck, Körperstellung, Lauftempo, schwachem Fuss, Platz, Wetter und Müdigkeit | E1 |
| ME-15 | Bewegung ohne Ball im Angriff: Tiefenlauf, Entgegenkommen, Freilaufen, Hinterlaufen, Einrücken, Lauf des dritten Mannes, Besetzen der Strafraumzonen | E1 (Kern), E2 |
| ME-16 | Verteidigen ohne Ball: Deckungsschatten, Verschieben, Übergeben und Übernehmen, Herausrücken, Absichern, Verfolgen von Läufen, Abseitslinie halten | E1 (Kern), E2 |
| ME-17 | Abstimmung: Teamwork, gemeinsame Einsätze und Taktikvertrautheit verbessern Laufwege, Doppelpässe und Übergaben; neue Mannschaften spielen sichtbar unrunder | E2 |
| ME-18 | Spielverständnis der Mannschaft: Überzahl erkennen, Seite wechseln, Tempo drosseln oder anziehen, Führung verwalten, bei Rückstand Risiko erhöhen | E2 |
| ME-19 | Keine sich wiederholenden Muster: Angriffe unterscheiden sich in Aufbau, Tempo und Abschluss; der Test auf Musterhäufigkeit ist Teil der Abnahme | E2 |

### 11.3 Bewegung und Körper

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-20 | Bewegungsmodell mit Masse, Beschleunigung, Höchsttempo, Abbremsen und tempoabhängigem Wendekreis; kein Gleiten, kein Springen zwischen Positionen | E1 |
| ME-21 | Körperstellung zählt: Wer mit dem Rücken zum Tor steht, muss erst aufdrehen; Annahme in die offene Stellung ist eine Fähigkeit | E1 |
| ME-22 | Ballführung in einzelnen Berührungen: Der Ball löst sich bei jedem Kontakt vom Fuss, Abstand und Kontrolle hängen von Tempo, Dribbling und Ballannahme ab | E1 |
| ME-23 | Finten und Tempowechsel im Dribbling, abhängig von Flair, Beweglichkeit und Balance | E2 |
| ME-24 | Körperkontakt: Schulterduell, Abschirmen, Rempeln, Halten; entschieden durch Kraft, Balance, Timing und Stellung | E1 (einfach), E2 |
| ME-25 | Luftduelle aus Sprungreichweite, Absprungzeitpunkt, Stellung und Mut | E1 |
| ME-26 | Zweikämpfe mit Zeitpunkt und Winkel: sauberer Ballgewinn, abgefälschter Ball, Foul, taktisches Foul, Grätsche mit Risiko | E1 |
| ME-27 | Kondition in zwei Speichern: Sprintreserve, die sich je nach Sprint-Erholung füllt, und Ausdauer über 90 Minuten. Müdigkeit senkt Tempo, Technik und Entscheidungsqualität | E1 |
| ME-28 | Verletzungen entstehen aus der Szene: Zweikampf, Sprint unter Ermüdung, Landung, Zusammenprall | E2 |
| ME-29 | Laufdaten liegen im realistischen Bereich (Abnahme 11.9) | E1 |

### 11.4 Ball

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-30 | Dreidimensionale Ballphysik mit Schwerkraft, Luftwiderstand, Effet, Aufsprung und Rollreibung; nasser, trockener und schlechter Rasen verhalten sich verschieden; Wind wirkt auf hohe Bälle | E1 (ohne Wind), E2 |
| ME-31 | Abpraller von Pfosten, Latte, Körperteilen und Torhüter werden physikalisch berechnet; abgefälschte Schüsse und Eigentore entstehen daraus | E1 |
| ME-32 | Schussarten: Vollspann, Innenseite, Schlenzer, Volley, Dropkick, Heber, Kopfball, Direktabnahme; Wahl nach Lage und Können | E1 (4 Arten), E2 |
| ME-33 | Passarten: flach, halbhoch, hoch, Chip, Steilpass, Diagonalball, Flanke scharf oder weich, Rückpass, Direktpass | E1 (Kern), E2 |

### 11.5 Torhüter

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-40 | Stellungsspiel nach Winkel und Abstand zum Ball; Fehlstellungen sind möglich und sichtbar | E1 |
| ME-41 | Paraden aus Reaktionszeit, Sprungreichweite und Körpergrösse; Entscheidung zwischen Fangen, Fausten und Abwehren zur Seite; Abpraller bleiben im Spiel | E1 |
| ME-42 | Strafraumbeherrschung bei Flanken und Ecken, Herauslaufen, Eins-gegen-eins | E1 (einfach), E2 |
| ME-43 | Mitspielen: Rückpässe verarbeiten, Aufbau unter Druck, Abwurf und Abschlag als Konterauslöser | E2 |
| ME-44 | Torhüterfehler kommen in realistischer Häufigkeit vor und hängen von Attributen, Druck und Sicht ab | E2 |

### 11.6 Standards, Regeln, Schiedsrichter

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-50 | Alle Standards werden physikalisch ausgespielt: Anstoss, Abstoss, Einwurf, Ecke, direkter und indirekter Freistoss, Strafstoss, Schiedsrichterball | E1 |
| ME-51 | Varianten aus dem Standards-Editor (Kapitel 9) mit Mauer, Deckungsart, Laufwegen und Schützen | E2 |
| ME-52 | Vollständiges Regelwerk: Abseits mit aktiver und passiver Stellung, Vorteil, Notbremse, Handspiel, Rückpassregel, Zeitspiel, Karten und Sperren, Wechselfenster, Nachspielzeit aus den tatsächlichen Unterbrechungen, Verlängerung, Elfmeterschiessen | E1 (Kern), E2 |
| ME-53 | Schiedsrichter und Assistenten stehen auf dem Feld und sehen nur, was ihre Position zulässt; Fehlentscheide entstehen daraus und nicht aus Zufall | E2 |
| ME-54 | Eigene Linie je Schiedsrichter: Strenge, Vorteilsauslegung, Kartenneigung; Videobeweis je Wettbewerb mit Überprüfung und Korrektur | E2 |

### 11.7 Psychologie und Umfeld

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-60 | Selbstvertrauen, Nervosität und Frust je Spieler verändern sich durch Ereignisse der Partie und wirken auf Entscheidungen und Ausführung | E2 |
| ME-61 | Schwung entsteht aus dem Spiel selbst (Tor, vergebene Grosschance, Platzverweis, Publikum) und wird nie als Bonus verteilt | E2 |
| ME-62 | Druck in grossen Spielen, im Abstiegskampf und im Elfmeterschiessen, abhängig von Nervenstärke und Erfahrung | E2 |
| ME-63 | Heimvorteil entsteht aus Publikum, Reise, Platzgewöhnung und Wirkung auf den Schiedsrichter, nicht aus einem festen Zuschlag | E1 (einfach), E2 |
| ME-64 | Wetter und Platz: Regen, Schnee, Hitze, Wind, Rasenqualität und Platzgrösse wirken auf Ball, Kondition und Spielweise | E2 |
| ME-65 | Ansprachen und Zurufe wirken über die Psyche des einzelnen Spielers (Kapitel 8 und 9) | E2 |

### 11.8 Gegnerische Trainer

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-70 | KI-Trainer bereiten sich auf den Gegner vor: Aufstellung, Deckung von Schlüsselspielern, Anpassung an die bevorzugte Taktik des Spielers | E2 |
| ME-71 | Reaktionen im Spiel nach eigener Handschrift: Wechsel, Umstellung, Mentalität, Zeitspiel, Schlussoffensive | E1 (einfach), E2 |
| ME-72 | KI-Trainer lernen über eine Saison, womit der Spieler Erfolg hat, und stellen sich darauf ein | E3 |
| ME-73 | Keine verdeckten Vorteile: KI-Mannschaften spielen mit denselben Regeln, Attributen und Informationen | E1 |

### 11.9 Abnahme der Match-Engine

Ein Build besteht die Abnahme nur, wenn alle Zielkorridore aus Kapitel 27 und alle folgenden Kriterien über mindestens 10 000 simulierte Partien erfüllt sind.

| Kriterium | Zielwert |
| --- | --- |
| Anteil torloser Partien | 6 bis 9 % |
| Anteil der Tore in der zweiten Halbzeit | 53 bis 57 % |
| Anteil der Schüsse aus dem Strafraum | 55 bis 65 % |
| Erwartete Tore je Schuss | 0,09 bis 0,12 |
| Anteil der Tore nach Standards (inklusive Strafstösse) | 25 bis 32 % |
| Verwandelte Strafstösse | 74 bis 80 % |
| Anteil der Kopfballtore | 14 bis 20 % |
| Laufleistung je Mannschaft | 105 bis 116 km |
| Stärkere Mannschaft gewinnt | Siegquote steigt stetig mit dem Stärkeunterschied, ohne Sprünge und ohne Obergrenze unter 90 % |
| Attributwirkung | Jedes Attribut verändert bei +5 Punkten messbar die zugehörige Kennzahl und keine sachfremde |
| Taktikwirkung | Jede Anweisung verändert messbar das zugehörige Verhalten (z. B. höheres Pressing: Ballgewinne weiter vorn, mehr Abseits des Gegners, mehr Raum hinter der Abwehr) |
| Keine Übertaktik | Eine automatische Suche findet keine Taktik, die gegen gleich starke, ausgewogen eingestellte Gegner mehr als 60 % der Partien gewinnt |
| Sichtprüfung | Von 200 zufälligen Szenen je Build zeigen höchstens 2 % unplausibles Verhalten (Spieler bleibt bei freiem Ball stehen, läuft durch Gegner, Torhüter reagiert nicht) |
| Musterhäufigkeit | Kein Angriffsmuster macht mehr als 15 % aller Tore einer Mannschaft über eine Saison aus |
| Vollsimulation gegen Schnellsimulation | Abweichung bei Toren pro Spiel höchstens 0,05, bei der Siegquote höchstens 1 Prozentpunkt |

### 11.10 Match-Engine-Labor

| ID | Anforderung | Etappe |
| --- | --- | --- |
| ME-80 | Massensimulation ohne Darstellung mit automatischem Bericht gegen alle Zielwerte | E1 |
| ME-81 | Szenentests: festgelegte Ausgangslagen (Konter zwei gegen eins, Ecke, Pressingfalle, Eins-gegen-eins vor dem Tor) mit erwarteter Verteilung der Ausgänge | E1 (30 Szenen), E2 (150 Szenen) |
| ME-82 | Sichtbarer Debugger in 2D: Sichtfelder, bewertete Optionen, Laufziele, Deckungszuordnung, Abseitslinie | E1 |
| ME-83 | Vergleich zweier Builds mit denselben Startwerten; jede Änderung an der Engine muss alle Szenentests und Zielwerte bestehen, bevor sie übernommen wird | E1 |
| ME-84 | Das Labor steht dem Spieler als Taktik-Simulator zur Verfügung (Kapitel 9, TAK-17) | E3 |

11.11 **Darstellung und Bedienung**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| MD-01 | 2D-Draufsicht mit Spielerscheiben in Vereinsfarben, Rückennummer, Blickrichtung, Ballschatten für die Höhe | E1 |
| MD-02 | Einblendbare Taktikebenen in 2D: Formation, Passlinien, Pressingzonen, Abseitslinie, Laufwege | E2 |
| MD-03 | 3D-Ansicht mit animierten Spielern, Stadion, Publikum, Wetter, Tageszeit und mehreren Kameras | E4 |
| MD-04 | Textansicht mit Kommentarzeilen und Spielfeldgrafik für Ballposition | E1 |
| MD-05 | Umfang der Darstellung: ganzes Spiel, erweiterte Highlights, Schlüsselszenen, nur Ergebnis; während des Spiels umschaltbar | E1 |
| MD-06 | Geschwindigkeit in fünf Stufen, getrennt für Spiel und Wiederholung; Pause jederzeit | E1 |
| MD-07 | Spieltag-Oberfläche aus austauschbaren Kacheln: Statistik, Noten, Kondition, Heatmap, Passnetz, andere Spiele, Tabelle live | E2 |
| MD-08 | Bank-Feed: Hinweise des Stabs zu Umstellungen des Gegners, müden Spielern, taktischen Problemen, jeweils mit Schnellaktion | E2 |
| MD-09 | Eingriffe im Spiel: Wechsel, Positions- und Rollentausch, Anpassungen vom Spielfeldrand, Zurufe, Wenn-dann-Regeln, kompletter Taktikwechsel | E1 (Wechsel, Taktik), E2 |
| MD-10 | Ansprachen vor dem Spiel, in der Pause und danach mit sichtbarer Reaktion je Spieler | E2 |
| MD-11 | Sofortige Highlights nach Abpfiff, Tore aller Partien des Spieltags abrufbar | E2 |
| MD-12 | Spielbericht: Noten, Statistik, erwartete Tore im Verlauf, Schlüsselszenen, Analyse des Stabs | E1 (Basis), E2 |
| MD-13 | Kommentar als Text; gesprochener Kommentar auf Deutsch und Englisch | E1 (Text), E5 (Sprache) |
| MD-14 | Atmosphäre: Fangesänge, Trommeln, Torjubel, Reaktionen des Publikums und hörbare Trainerzurufe aus dem Audio-Paket (Kapitel 23); Choreografien in der 3D-Ansicht | E2 (Klang), E4 (Choreografien) |
| MD-15 | Vergangene Partien vollständig erneut ansehen und analysieren | E2 |

## 12. Scouting und Rekrutierung

Wissen über fremde Spieler ist unvollständig und muss erarbeitet werden: Jeder Bericht zeigt Attribute als Bereich, der mit jeder Beobachtung enger wird.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| SCO-01 | Wissensstand je Spieler von 0 bis 100 %; Attribute erscheinen als Spanne (z. B. 12 bis 16), die sich mit Beobachtung verengt | E1 (einfach), E2 |
| SCO-02 | Scoutingaufträge nach Region, Wettbewerb, Verein, Spieler, Position, Alter, Rolle, Budget und Vertragslage | E2 |
| SCO-03 | Rekrutierungsschwerpunkte: Der Spieler beschreibt das gesuchte Profil, der Stab liefert laufend Kandidaten mit Passung in Prozent | E2 |
| SCO-04 | Scoutbericht in vier Teilen: taktische Passung, Entwicklung, finanzielle Einschätzung, Persönlichkeit und Umfeld; Klauseln des aktuellen Vertrags sichtbar | E2 |
| SCO-05 | Qualität der Berichte hängt von den Werten des Scouts, seiner Kenntnis der Region und der Beobachtungsdauer ab; Fehleinschätzungen sind möglich | E2 |
| SCO-06 | Wissensnetz des Vereins: Kenntnis je Nation aus Stab, Partnervereinen und Spielern; als Weltkarte dargestellt | E3 |
| SCO-07 | Scoutingbudget und Reichweite (regional, national, kontinental, weltweit) als Vorstandsentscheid | E2 |
| SCO-08 | Datenscouting: Suche über Leistungsdaten mit eigenen Filtern und gespeicherten Abfragen | E3 |
| SCO-09 | Spielersuche über die ganze bekannte Welt mit kombinierbaren Filtern; unbekannte Spieler erscheinen erst nach Entdeckung | E1 (Basis), E2 |
| SCO-10 | Merklisten mit Notizen, Prioritäten und Benachrichtigungen bei Vertragsende, Transferlistung oder Preisänderung | E2 |
| SCO-11 | Talente direkt aus Wettbewerbs-, Statistik- und Spielberichtsansichten vormerken | E2 |
| SCO-12 | Beraterangebote während des gesamten Transferfensters im Rekrutierungsbereich | E2 |
| SCO-13 | Probetraining und Testspieler | E3 |
| SCO-14 | Gegnerscouting: Bericht zum nächsten Gegner mit Aufstellung, Mustern und Schlüsselspielern | E2 |
| SCO-15 | Rangliste der grössten Talente der Welt je Jahrgang, jährlich neu, mit Nachrichtenbeitrag | E3 |
| SCO-16 | Rekrutierungssitzung mit dem Stab zu Beginn jedes Transferfensters: Bedarf, Kandidaten, Budget | E2 |

## 13. Transfers und Verträge

Transfers laufen in Stufen ab: Interesse, Anfrage, Ablöseverhandlung, Vertragsverhandlung, Medizincheck, Registrierung. Jede Stufe kann scheitern.

**Transfermarkt**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| TRF-01 | Transferfenster je Nation mit eigenen Daten; Vertragslose jederzeit verpflichtbar, Registrierung nach Wettbewerbsregeln | E1 |
| TRF-02 | Angebotsarten: Kauf, Leihe, Leihe mit Kaufoption oder Kaufpflicht, Tausch, Paketgeschäft mit mehreren Spielern, ablösefreie Verpflichtung, Vorvertrag sechs Monate vor Vertragsende | E1 (Kauf, ablösefrei), E2 |
| TRF-03 | Ablösebestandteile: Sofortzahlung, Raten, Bonus nach Einsätzen, Toren, Länderspielen, Titeln, Aufstieg; Weiterverkaufsbeteiligung, Rückkaufrecht, Vorkaufsrecht, Freundschaftsspiel | E2 |
| TRF-04 | Verhandlung in Runden mit Spannungsanzeige: Die Gegenseite zeigt Geduld und Schmerzgrenze nur ungefähr; Abbruch jederzeit | E2 |
| TRF-05 | Parallele Verhandlungen mit mehreren Vereinen; Bietergefechte mit Frist | E2 |
| TRF-06 | KI-Vereine mit Transferphilosophie (Talente entwickeln, fertige Spieler, Verkaufsverein), Kaderplanung und Budgetdisziplin | E1 (einfach), E2 |
| TRF-07 | Rivalitäten, Spielerwunsch, Spielzeitaussicht und Ruf beeinflussen Zu- und Absagen | E2 |
| TRF-08 | Transferliste, Leihliste, Angebote an Vereine verschicken, Preisschild setzen, Spieler als unverkäuflich markieren | E1 |
| TRF-09 | Leihmanagement: Vereinbarte Spielzeit, Rückrufklausel, Gehaltsanteil, monatlicher Leihbericht | E2 |
| TRF-10 | Deadline Day als Stundenticker über die letzten 24 Stunden mit Gerüchten, Beraterangeboten, Medizincheck und Registrierungsfrist | E3 |
| TRF-11 | Transferzentrale: laufende Verhandlungen, Gerüchte, abgeschlossene Wechsel der Welt, eigene Transferhistorie mit Bilanz | E2 |
| TRF-12 | Medizincheck kann Risiken aufdecken; Nachverhandlung oder Rücktritt möglich | E2 |
| TRF-13 | Arbeitsbewilligungen und Ausländerregeln je Nation als einstellbares Regelwerk | E3 |
| TRF-14 | Sportdirektor kann Verhandlungen ganz oder teilweise übernehmen, mit Vorgaben zu Preis und Gehalt | E2 |
| TRF-15 | Vorstellung von Neuzugängen mit Pressetermin und Fanreaktion | E3 |
| TRF-16 | Vertragslose Spieler senken Forderungen mit der Zeit und beenden nach langer Vereinslosigkeit die Karriere | E2 |

**Verträge**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| VTR-01 | Vertragsbestandteile: Laufzeit, Grundgehalt, Handgeld, Beraterhonorar, Spielzeitstatus, Prämien (Einsatz, Tor, Vorlage, Zu-null-Spiel, Titel), Gehaltsanpassung bei Auf- und Abstieg | E1 (Laufzeit, Gehalt), E2 |
| VTR-02 | Klauseln: Ausstiegsklausel (allgemein, für Auslandsvereine, bei Abstieg), Verlängerungsoption, automatische Verlängerung nach Einsätzen, jährliche Erhöhung, Bestverdienerklausel | E2 |
| VTR-03 | Berater mit Persönlichkeit, Honorarforderung und Beziehung zum Verein, die über Jahre wächst oder leidet | E2 |
| VTR-04 | Verhandlung mit Spieler und Berater in Runden; Forderungen hängen von Marktwert, Konkurrenzangeboten, Ruf und Versprechen ab | E2 |
| VTR-05 | Gehaltsstruktur und Gehaltsbudget; Überschreitung nur mit Zustimmung des Vorstands | E1 |
| VTR-06 | Vertragsübersicht mit Warnungen bei Auslaufen in 18, 12 und 6 Monaten | E1 |
| VTR-07 | Jugend-, Halbprofi- und Profiverträge mit unterschiedlichen Regeln | E2 |
| VTR-08 | Vertragsauflösung, Abfindung und Karriereende auf Wunsch des Spielers | E2 |
| VTR-09 | Verträge für alle Stabsrollen und für den Trainer selbst | E2 |

## 14. Nachwuchs und Akademie

Die Akademie ist ein eigener Spielbereich mit jährlichem Jahrgang, Altersmannschaften und sichtbarem Weg vom Talent zum Profi.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| JUG-01 | Jährlicher Jahrgang je Verein mit Vorschau drei Monate vorher; Qualität aus Akademiestufe, Nachwuchsleiter, Nation, Region und Zufall | E1 (einfach), E2 |
| JUG-02 | Acht Wachstumskurven und bis zu sieben spielbare Positionen je Talent | E2 |
| JUG-03 | Altersmannschaften U17, U19, U21 mit eigenen Ligen, Trainern und Spielbetrieb | E2 |
| JUG-04 | Akademiestufen 1 bis 10 für Ausbildung, Einrichtungen und Rekrutierungsgebiet; Ausbau als Vorstandsentscheid mit Kosten und Bauzeit | E2 |
| JUG-05 | Nachwuchsscouting in der Region und über Partnervereine | E3 |
| JUG-06 | Entwicklungsplan je Talent: Zielposition, Zielrolle, Mentor, Leihstrategie, Meilensteine | E2 |
| JUG-07 | Potenzialeinschätzung durch Trainer mit unterschiedlicher Genauigkeit; Einschätzungen können sich widersprechen | E2 |
| JUG-08 | Jugendturniere mit eigener Trophäe und Nachwuchs-Europapokal | E3 |
| JUG-09 | Einheimisch ausgebildete Spieler zählen für Kaderregeln und Fanbindung | E2 |
| JUG-10 | Ausbildungsentschädigung und Solidaritätsbeitrag bei späteren Transfers | E3 |
| JUG-11 | Partnervereine: Leihpartner, Ausbildungspartner, Vorkaufsrechte, Wissensaustausch | E3 |
| JUG-12 | Eigengewächse werden in der Vereinsgeschichte geführt (Debüt, Einsätze, Verkaufserlös) | E2 |

## 15. Mitarbeiterstab

Der Stab umfasst 20 Rollen mit eigenen Attributen, Verträgen und Persönlichkeit; jede Aufgabe des Trainers lässt sich an eine Rolle delegieren.

| Nr. | Rolle | Aufgabe im Spiel |
| --- | --- | --- |
| 1 | Co-Trainer | Ratschläge, Vertretung, Trainingsleitung, Ansprachen |
| 2 | Trainer Angriff | Trainingsqualität Angriff |
| 3 | Trainer Verteidigung | Trainingsqualität Verteidigung |
| 4 | Trainer Technik | Trainingsqualität Technik, Individualtraining |
| 5 | Trainer Taktik | Taktikvertrautheit, Spielvorbereitung |
| 6 | Torhütertrainer | Torhütertraining |
| 7 | Fitnesstrainer | Physis, Belastungssteuerung |
| 8 | Standardtrainer | Standardsituationen, Vorschläge für Varianten |
| 9 | Sportdirektor | Transfers, Verträge, Kaderplanung |
| 10 | Technischer Direktor | Stabsplanung, Leihspieler, Partnervereine |
| 11 | Chefscout | Scoutingplanung, Berichtsqualität |
| 12 | Scout | Beobachtung von Spielern und Gegnern |
| 13 | Leistungsanalyst | Spiel- und Trainingsanalyse, Daten-Hub |
| 14 | Rekrutierungsanalyst | Datenscouting, Kandidatenlisten |
| 15 | Mannschaftsarzt | Diagnosen, Behandlungswahl, Risikobewertung |
| 16 | Physiotherapeut | Erholung, Aufbautraining |
| 17 | Sportwissenschaftler | Verletzungsvorbeugung, Belastungsdaten |
| 18 | Nachwuchsleiter | Jahrgang, Akademie, Persönlichkeit der Talente |
| 19 | Nachwuchstrainer | Altersmannschaften |
| 20 | Sportpsychologe | Moral, Druckresistenz, Konfliktlösung |

| ID | Anforderung | Etappe |
| --- | --- | --- |
| STB-01 | Stabsattribute in den Gruppen Coaching, Mental, Wissen und Medizin auf der Skala 1 bis 20; verborgene Eigenschaften wie bei Spielern | E1 (Co-Trainer, Scout, Arzt), E2 |
| STB-02 | Stabssuche, Stellenausschreibung, Vertragsverhandlung, Abwerbung durch andere Vereine | E2 |
| STB-03 | Anzahl Stellen je Rolle als Vorstandsentscheid | E2 |
| STB-04 | Verantwortlichkeiten-Übersicht: je Aufgabe festlegen, wer sie erledigt (Trainer oder Stabsrolle) | E1 (einfach), E2 |
| STB-05 | Ratschläge des Stabs täglich und im Spiel, immer mit Datengrundlage und Schnelllink zur Umsetzung; Qualität hängt von den Werten ab | E2 |
| STB-06 | Stabssitzungen: wöchentlich kurz, zu Transferfenstern und Saisonende ausführlich | E2 |
| STB-07 | Stab entwickelt sich, absolviert Lizenzen und Fortbildungen und kann selbst Cheftrainer werden | E3 |
| STB-08 | Trainerbaum: Ehemalige Assistenten des Spielers machen Karriere und bleiben in der Legacy-Übersicht sichtbar | E3 |

## 16. Verein, Vorstand, Finanzen

Der Verein ist ein Unternehmen mit Vorstand, Budget, Infrastruktur und Fans; der Trainer führt ihn innerhalb der Grenzen, die der Vorstand setzt.

**Vorstand und Vereinsführung**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| VOR-01 | Vereinsvision: Saisonziel je Wettbewerb, Fünfjahresplan, Vereinskultur (z. B. «eigene Jugend einsetzen», «attraktiver Fussball») | E1 (Saisonziel), E2 |
| VOR-02 | Vertrauen des Vorstands und der Fans als getrennte Werte mit monatlichem Bericht in den Bereichen Ergebnisse, Transfers, Finanzen, Taktik, Kaderführung | E1 (einfach), E2 |
| VOR-03 | Anträge an den Vorstand: Budget, Stabsstellen, Akademie, Trainingsgelände, Stadion, Partnervereine, Scoutingreichweite, Trainerkurse | E2 |
| VOR-04 | Vorstandssitzungen bei kritischer Lage mit Ultimatum und Zielvorgabe | E2 |
| VOR-05 | Vereinsübernahmen und neue Eigentümer mit veränderter Finanzkraft und Erwartung | E3 |
| VOR-06 | Präsidenten mit Persönlichkeit: Geduld, Einmischung, Ehrgeiz, Sparsamkeit | E2 |

**Finanzen**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| FIN-01 | Einnahmen: Zuschauer, Dauerkarten, Fernsehgelder, Prämien, Sponsoren, Fanartikel, Transfers, Ausbildungsentschädigung | E1 (Kern), E2 |
| FIN-02 | Ausgaben: Gehälter, Prämien, Ablösen und Raten, Beraterhonorare, Stab, Scouting, Akademie, Unterhalt, Schuldendienst, Steuern | E1 (Kern), E2 |
| FIN-03 | Transferbudget und Gehaltsbudget mit verschiebbarem Verhältnis; Anteil aus Verkäufen als Vorstandsregel | E1 |
| FIN-04 | Finanzübersicht mit Monatsverlauf, Saisonvergleich und Prognose über drei Jahre | E2 |
| FIN-05 | Sponsorenverträge (Trikot, Stadion, Ausrüster) mit Laufzeit und erfundenen Marken | E2 |
| FIN-06 | Kredite, Schulden und Zahlungspläne | E2 |
| FIN-07 | Finanzregeln je Wettbewerb: Kaderkostenquote, Verlustgrenze, Gehaltsobergrenze; Sanktionen in Stufen von Verwarnung über Transfersperre bis Punktabzug | E3 |
| FIN-08 | Insolvenz und Zwangsverwaltung mit Punktabzug und Verkaufszwang | E3 |
| FIN-09 | Eintrittspreise und Dauerkartenpreise einstellbar, Wirkung auf Auslastung und Fanstimmung | E3 |

**Infrastruktur und Fans**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| INF-01 | Stadion mit Kapazität, Zustand, Rasenqualität, Überdachung; Ausbau, Sanierung und Neubau mit Bauzeit und Finanzierung | E2 (Werte), E4 (sichtbarer Ausbau) |
| INF-02 | Stadion-Baukasten: Tribünen, Ecken, Dach, Flutlicht, Anzeigetafel; das Ergebnis ist in der 3D-Ansicht sichtbar | E4 |
| INF-03 | Trainingsgelände und Akademie in zehn Stufen | E2 |
| INF-04 | Medizin- und Datenabteilung als ausbaubare Einrichtungen | E3 |
| INF-05 | Fanbasis mit Grösse, Treue, Erwartung und Gruppen (Traditionsfans, Erfolgsfans, Familien); Reaktionen auf Transfers, Spielstil und Preise | E3 |
| INF-06 | Vereinsmuseum: Trophäen, Rekorde, Legenden, historische Tabellen, Trikots früherer Saisons | E2 (Liste), E4 (begehbar in 3D) |
| INF-07 | Rivalitäten entstehen und verblassen aus Spielgeschichte, Region und Transfers | E3 |

## 17. Wettbewerbe, Regeln, Kalender

Jeder Wettbewerb ist als Datensatz aus Format und Regeln beschrieben; neue Formate entstehen ohne Programmänderung.

**Wettbewerbsarten (alle mit erfundenen Namen)**

| Art | Umfang | Etappe |
| --- | --- | --- |
| Ligen | Rundenturnier mit 2 bis 4 Durchgängen, Meister- und Abstiegsrunde, Playoffs, Relegation, Punkteteilung, Apertura/Clausura | E1 (Hin- und Rückrunde, Auf- und Abstieg), E3 |
| Nationale Pokale | K.-o.-System mit Setzliste, Hin- und Rückspiel, Wiederholungsspiel, Ligapokal, Supercup | E1 (ein Pokal je Nation), E2 |
| Kontinentale Vereinswettbewerbe | Drei Stufen je Kontinent mit Qualifikation, Ligaphase im Schweizer System, K.-o.-Runde; Koeffizienten für Startplätze | E3 |
| Weltweite Vereinswettbewerbe | Klub-Weltturnier | E3 |
| Nationalteams | Weltturnier, Kontinentalturniere, Nationenliga, Qualifikationen, Freundschaftsspiele, Olympisches Turnier | E3 |
| Nachwuchs und Reserve | U-Ligen, Reserveligen, Jugendpokale, Nachwuchs-Kontinentalwettbewerb | E2 (Ligen), E3 |
| Frauenwettbewerbe | Ligen, Pokale, kontinentale und weltweite Turniere | nach 1.0 |
| Freundschaftsspiele | Testspiele, Einladungsturniere, Jubiläumsspiele | E2 |

**Anforderungen**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| WET-01 | Regelwerk je Wettbewerb: Punkte, Tabellenkriterien, Kadergrösse, Bankgrösse, Wechselkontingent, Sperren, Videobeweis, Auswärtstorregel, Ausländerregeln, Altersgrenzen, Finanzregeln | E1 (Kern), E3 |
| WET-02 | Abseitsvariante je Wettbewerb einstellbar | E3 |
| WET-03 | Spielplangenerator mit Fernsehterminen, Derbyschutz, Pausen für Länderspiele, Winterpause, Nachholspielen und Stadionbelegung | E1 (einfach), E3 |
| WET-04 | Moderierte Auslosungen für alle K.-o.-Wettbewerbe und Ligaphasen: einzeln ziehen, alle ziehen, Tempo wählen | E3 |
| WET-05 | Preisgelder, Fernsehgelder und Koeffizienten je Wettbewerb | E1 (einfach), E3 |
| WET-06 | Auszeichnungen: Spieler des Monats und der Saison, Torschützenkönig, Trainer des Jahres, Welttalent, Mannschaft der Woche und der Saison | E2 |
| WET-07 | Wettbewerbs-Zentrale: alle aktiven Wettbewerbe mit Tabelle, Spielplan, Statistik, Historie und Rekorden | E2 |
| WET-08 | Ligareformen: Wettbewerbe können während einer Karriere Format, Grösse und Regeln ändern | E5 |
| WET-09 | Nationalteam-Führung: Kaderberufung, Lehrgänge, Turnierkader, Abstellungen und Konflikte mit Vereinen | E3 |
| WET-10 | Kalender mit Tages-, Wochen- und Monatsansicht: Spiele, Training, Fristen, Verträge, Auslosungen, Fenster | E1 |
| WET-11 | «Fortfahren» mit vier Voreinstellungen (Geradlinig, Ausgewogen, Umfassend, Angepasst) steuert, welche Ereignisse den Zeitlauf anhalten | E2 |
| WET-12 | Ferienfunktion: Zeit bis zu einem Datum oder Ereignis vorspulen, der Stab entscheidet nach Vorgaben | E2 |

## 18. Medien, Fans, Erzählung

Nachrichten, Pressearbeit und Fanreaktionen erzählen die Geschichte der Karriere und wirken auf Moral, Vertrauen und Marktwerte zurück.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| MED-N01 | Postfach mit zwei Bereichen: «Für dich» (eigener Verein, Entscheidungen) und «Fussballwelt» (Transfers, Ergebnisse, Trainerwechsel) | E1 (ein Bereich), E2 |
| MED-N02 | Nachrichten sind Arbeitsflächen: Vertrag, Training, Angebot oder Aufstellung lassen sich direkt aus der Nachricht bearbeiten | E2 |
| MED-N03 | Textgenerator mit Bausteinen und Tonlagen; Artikel beziehen sich auf Tabellenlage, Serien, Rekorde, Rivalitäten und frühere Aussagen | E2 |
| MED-N04 | Pressekonferenzen vor und nach Spielen, bei Transfers und Krisen; Antworten wirken auf Spieler, Gegner, Fans und Vorstand; delegierbar | E2 |
| MED-N05 | Journalisten mit Haltung zum Trainer und Gedächtnis für frühere Antworten | E3 |
| MED-N06 | Soziale Medien als Stimmungsbild der Fans mit erfundenen Konten | E3 |
| MED-N07 | Gerüchteküche: Transfergerüchte mit unterschiedlicher Verlässlichkeit je Quelle | E2 |
| MED-N08 | Saisonrückblick als Magazin: Verlauf, Schlüsselspiele, Statistiken, Transfers, Zitate | E3 |
| MED-N09 | Ereignisgeschichten mit Entscheidung: Streit im Kader, Angebot aus dem Ausland, Sponsor springt ab, Talent mit Heimweh | E3 |
| MED-N10 | Psychospiele zwischen Trainern vor grossen Partien | E3 |
| MED-N11 | Monats-, Scouting-, Fitness-, Verletzungs- und Entwicklungsberichte als zusammengefasste Nachrichten mit einstellbarer Häufigkeit | E2 |
| MED-N12 | Alle Texte liegen als übersetzbare Vorlagen mit Platzhaltern vor | E1 |

## 19. Daten-Hub und Analyse

Der Daten-Hub macht jede Partie und jede Saison auswertbar; alle Kennzahlen entstehen aus den Ereignissen der Match-Engine und sind bis zur einzelnen Szene zurückverfolgbar.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| DAT-01 | Ereignisdaten je Partie: jeder Pass, Schuss, Zweikampf, Ballgewinn, Lauf mit Ort, Zeit, Spieler und Ergebnis | E1 |
| DAT-02 | Kennzahlen: erwartete Tore und Vorlagen, Schussqualität, Pässe nach Länge (kurz, mittel, lang), progressive Pässe und Läufe, Pressingintensität, Ballgewinne nach Zone, Feldvorteil, Torhüterleistung über Erwartung | E1 (Kern), E2 |
| DAT-03 | Darstellungen: Heatmap, Passnetz, Schusskarte, Spielzonen, Ballgewinn-Karte, Durchschnittspositionen, Verlauf der erwarteten Tore | E2 |
| DAT-04 | Werte pro 90 Minuten mit einer Nachkommastelle, Vergleich mit Liga, Position und Rolle als Perzentil | E2 |
| DAT-05 | Teambericht: Spielstil-Profil im Ligavergleich, Stärken, Schwächen, Entwicklung über die Saison | E2 |
| DAT-06 | Spielervergleich als Netzdiagramm und Tabelle, auch gegen Transferkandidaten | E2 |
| DAT-07 | Eigene Auswertungen: Kennzahl, Filter und Darstellung frei kombinieren, speichern und anheften | E3 |
| DAT-08 | Fragen an den Analysten: Der Spieler wählt eine Frage (z. B. «Warum kassieren wir Tore nach Flanken?») und erhält eine Auswertung mit Szenenliste | E3 |
| DAT-09 | Jede Kennzahl ist aufklappbar: Definition, Berechnung, zugrunde liegende Szenen | E2 |
| DAT-10 | Sprung von jeder Kennzahl zur Szene in der 2D- oder 3D-Wiederholung | E2 |
| DAT-11 | Export von Tabellen als CSV | E3 |
| DAT-12 | Historische Daten bleiben über die gesamte Karriere abrufbar; ältere Saisons werden verdichtet gespeichert | E3 |

## 20. Gamification und Legacy-System

Das Legacy-System macht aus einzelnen Saisons eine Laufbahn: Es belohnt gute Entscheidungen mit Fortschritt, Auszeichnungen und bleibender Vereinsgeschichte, ohne Spielvorteile zu verkaufen.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| LEG-01 | Trainerstufe 1 bis 100 mit Erfahrungspunkten aus Siegen, Zielerreichung, Spielerentwicklung, Transferbilanz und Titeln | E1 (Stufe, Punkte), E2 |
| LEG-02 | Trainerbaum mit drei Ästen (Taktiker, Förderer, Manager): Punkte schalten Verbesserungen der Trainerwerte und Komfortfunktionen frei, keine Verfälschung der Match-Engine | E2 |
| LEG-03 | 200 Erfolge in fünf Seltenheitsstufen, sichtbar im Profil und über das Konto gesichert | E2 (60 Erfolge), E5 |
| LEG-04 | Saisonaufgaben vom Vorstand, von Fans und vom Spieler selbst gewählt (z. B. «drei Eigengewächse mit 15 Einsätzen») | E2 |
| LEG-05 | Dynastie-Wertung je Vereinära aus Titeln, Dauer, Spielstil, Nachwuchsarbeit und Finanzen | E3 |
| LEG-06 | Ruhmeshalle der Karriere: Stationen, Titel, Rekorde, beste Elf aller Zeiten, entdeckte Talente, Trainerbaum | E2 |
| LEG-07 | Vereinslegenden: Spieler werden nach Einsätzen, Titeln und Bedeutung zu Ikonen, erhalten Abschiedsspiel, Trikotnummer-Sperre und Platz im Museum | E3 |
| LEG-08 | Herausforderungen mit festgelegter Ausgangslage, Ziel und Frist (z. B. «Abstieg in zehn Spielen verhindern»), bewertet mit Medaillen | E3 |
| LEG-09 | Herausforderungs-Editor mit Teilen-Code und Bestenliste je Herausforderung | E5 |
| LEG-10 | Wochenrückblick: drei beste Entscheidungen und eine verpasste Chance der Woche | E3 |
| LEG-11 | Meilenstein-Momente mit eigener Inszenierung: erster Sieg, erster Titel, Aufstieg, 100. Spiel, Rekordtransfer | E2 (Bild und Text), E4 (3D-Szene) |
| LEG-12 | Bestenlisten über das Konto: Dynastie-Wertung in der Standardwelt, Herausforderungen, längste Serie | E5 |
| LEG-13 | Sammelalbum der Karriere: Saisonposter, Mannschaftsfotos, Trophäenbilder als exportierbare Grafiken | E4 |
| LEG-14 | Kein Zeitdruck von aussen: keine täglichen Pflichtaufgaben, keine ablaufenden Belohnungen, keine Käufe mit Spielwirkung | E1 |

## 21. Editor, eigene Bilder und Bildpaket

Football Legacy enthält einen Editor, der je Spielstand ein- und ausgeschaltet wird, den Funktionsumfang des In-Game-Editors von Football Manager 26 vollständig abdeckt und zusätzlich eigene Spielerbilder, Wappen, Trikots und Stadionbilder aufnimmt. Ab E2 liefert das Spiel ein eigenes, fiktives Bildpaket mit.

### 21.1 Ein- und Ausschalten

| ID | Anforderung | Etappe |
| --- | --- | --- |
| EDI-01 | Schalter «Editor» beim Karrierestart und jederzeit in den Einstellungen des Spielstands; Standard ist aus | E3 |
| EDI-02 | Ausgeschaltet zeigt das Spiel keine Bearbeiten-Schaltflächen und keine Editor-Einträge im Kontextmenü | E3 |
| EDI-03 | Eingeschaltet erscheint auf jedem Profil (Spieler, Stab, Verein, Stadion, Wettbewerb, Nation) oben rechts «Bearbeiten»; das Rechtsklick-Menü erhält die Schnellaktionen aus 21.2 | E3 |
| EDI-04 | Sichtbare Anzeige in der Kopfleiste, solange der Editor eingeschaltet ist; Tastenkürzel zum Umschalten | E3 |
| EDI-05 | Eine Karriere gilt erst ab der ersten inhaltlichen Änderung als «bearbeitet». Sie zählt dann nicht mehr für Bestenlisten; die Markierung bleibt nach dem Ausschalten bestehen | E3 |
| EDI-06 | Eigene Bilder sind rein optisch und markieren die Karriere nicht | E2 |
| EDI-07 | Änderungsprotokoll: jede Änderung mit Datum, Objekt, Feld, altem und neuem Wert; einzeln rückgängig zu machen | E3 |
| EDI-08 | In einer Online-Karriere schaltet nur der Gastgeber den Editor; alle Teilnehmer sehen das Protokoll | E5 |

### 21.2 Funktionsumfang nach Vorbild des FM26-Editors

Der Editor arbeitet im laufenden Spielstand. Das Bearbeiten-Fenster eines Spielers ist wie im Vorbild in vier Bereiche gegliedert: Allgemein, Attribute, Persönliche Daten, Vertrag. Bekannte Funktionen des Vorbilds laut [Operation Sports](https://www.operationsports.com/football-manager-26-best-uses-for-the-in-game-editor) und [Gamepressure](https://www.gamepressure.com/newsroom/how-to-use-fm26-in-game-editor-to-edit-players/z888bf) sind in der Tabelle enthalten.

| Objekt | Bearbeitbare Felder | Schnellaktionen im Rechtsklick-Menü |
| --- | --- | --- |
| Spieler | Name, Geburtsdatum, Nationalitäten, Grösse, Gewicht, starker Fuss, Positionen und Rollen; alle sichtbaren und verborgenen Attribute; aktuelle Stärke und Potenzial; Persönlichkeit und Spielweisen; Moral, Kondition, Spielpraxis, Taktikvertrautheit; Ruf und Marktwert; Beziehungen; Rückennummer; Vertrag mit Verein, Laufzeit, Gehalt, Klauseln und Spielzeitstatus | Attribute einfrieren, Vertrag auflösen, zu anderem Verein versetzen, künftigen Transfer festlegen, Verletzungen heilen, Sperren aufheben, Unzufriedenheit entfernen, Registrierung wiederherstellen, Karriere beenden, Bild zuweisen |
| Stab | Persönliche Daten, alle Attribute, Rolle, Lizenzen, Ruf, Vertrag | Versetzen, Vertrag auflösen, Bild zuweisen |
| Eigener Trainer | Werte, Lizenz, Ruf, Aussehen, Bild |  |
| Verein | Name, Kurzname, Spitzname, Farben, Wappen, Trikots; Ruf; Status (Profi, Halbprofi, Amateur); Kontostand, Transferbudget, Gehaltsbudget, Gehaltsobergrenze, Schulden, Sponsoren; Stufen von Stadion, Trainingsgelände und Akademie; Rivalen, Partnervereine; Präsident und Vertrauen des Vorstands; Ligazugehörigkeit ab nächster Saison | Alle Verletzungen heilen, alle Sperren aufheben, Moral des Kaders setzen, Kader-Registrierung wiederherstellen |
| Stadion | Name, Kapazität, Zustand, Rasenqualität, Bild |  |
| Wettbewerb | Name, Kürzel, Logo, Farben, Ruf, Preisgelder; Regeln ab nächster Saison |  |
| Nation | Ruf, Nationenwertung, Nachwuchsbewertung |  |

| ID | Anforderung | Etappe |
| --- | --- | --- |
| EDI-10 | Alle Felder und Schnellaktionen der Tabelle | E3 |
| EDI-11 | Mehrfachauswahl in Tabellen: dieselbe Änderung auf alle gewählten Personen anwenden | E3 |
| EDI-12 | Testkader: Spieler vorübergehend hinzufügen und alle Änderungen eines Zeitraums gesammelt zurücknehmen | E3 |
| EDI-13 | Hinweis und Wertebereich an jedem Feld; ungültige Eingaben werden abgelehnt, nicht stillschweigend korrigiert | E3 |
| EDI-14 | Änderungen wirken sofort und überall im Spiel (Finanzen, Vorstand, Registrierung, Match-Engine) | E3 |
| EDI-15 | Abnahme: Die Feldliste wird vor der Umsetzung Feld für Feld mit dem Original-Editor von FM26 abgeglichen; fehlende Funktionen werden ergänzt | E3 |

### 21.3 Eigene Bilder und Grafiken

Eigene Bilder lassen sich direkt im Spiel zuweisen oder als Paket importieren; sie ersetzen das mitgelieferte Bild des jeweiligen Objekts.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| GRA-01 | Bildarten: Spielerbild, Stabbild, Trainerbild, Vereinswappen, Trikots (Heim, Auswärts, Ausweich), Stadionbild, Wettbewerbslogo, Sponsorlogo, Hintergrundbild | E2 (Spieler, Wappen), E3 |
| GRA-02 | Zuweisen per Drag-and-drop einer Datei auf das Profil oder über «Bild zuweisen»; Vorschau mit wählbarem Ausschnitt | E2 |
| GRA-03 | Formate PNG, JPG und WebP; Transparenz bleibt erhalten; automatische Skalierung auf die Zielgrössen | E2 |
| GRA-04 | Ordner je Bildart unter \~/Library/Application Support/Football Legacy/Grafiken; eine Datei mit der Kennnummer des Objekts als Namen wird automatisch zugeordnet | E2 |
| GRA-05 | Paketimport aus Ordner oder ZIP mit Prüfbericht: zugeordnet, nicht zugeordnet, falsches Format | E2 |
| GRA-06 | Mehrere Pakete mit Rangfolge; jedes Paket einzeln ein- und ausschaltbar; Änderungen wirken ohne Neustart | E2 |
| GRA-07 | Bilder zurücksetzen: einzelnes Objekt, ganzes Paket oder alles | E2 |
| GRA-08 | Eigene Bilder bleiben auf dem Mac. Der Cloud-Spielstand speichert nur die Zuordnung, nicht die Bilddateien | E2 |
| GRA-09 | Grafikpakete funktionieren unabhängig vom Editor-Schalter | E2 |
| GRA-10 | Hinweis beim ersten Import: Für Inhalte und Rechte eigener Bilder ist der Spieler verantwortlich | E2 |

### 21.4 Mitgeliefertes fiktives Bildpaket

Das Bildpaket enthält ausschliesslich erfundene Motive, erzeugt mit Higgsfield und dem Modell Nano Banana 3. Spielerbilder, Wappen und Logos sind freigestellt (transparenter Hintergrund). Die Mengen sind bestätigt.

| Inhalt | E2 | E3 | Vorgabe |
| --- | --- | --- | --- |
| Spielerbilder | 3 000 | 15 000 | Kopfbild frontal wie bei Sammelbildern: nur Kopf mit Halsansatz, Gesicht füllt das Bild, kein Trikot, keine Vereinsmerkmale, transparenter Hintergrund, 512 × 512 |
| Stab- und Trainerbilder | 300 | 1 500 | wie Spielerbilder |
| Vereinswappen | alle Vereine der 8 Startnationen (ca. 300) | alle Vereine der voll spielbaren Ligen (ca. 3 200) | transparenter Hintergrund, 512 × 512, aus Vereinsfarben und Namen abgeleitet |
| Wettbewerbslogos | ca. 30 | ca. 400 | transparenter Hintergrund, 512 × 512 |
| Stadionbilder | keine | Stadien der obersten zwei Stufen (ca. 1 500) | 1920 × 1080, passend zu Kapazität, Bauart und Region |

| ID | Anforderung | Etappe |
| --- | --- | --- |
| BILD-01 | Erzeugung mit Higgsfield, Modell Nano Banana 3, Ausgabe als PNG mit transparentem Hintergrund; feste Prompt-Vorlage je Bildart für einen einheitlichen Stil | E2 |
| BILD-02 | Jedes Spielerbild trägt Merkmale als Metadaten: Altersband, Erscheinungsbild, Haar, Bart | E2 |
| BILD-03 | Der Weltgenerator weist Bilder passend zu Alter und Merkmalen zu; kein Bild kommt in einer Liga doppelt vor | E2 |
| BILD-04 | Personen ohne Paketbild erhalten ein Porträt aus dem Baukasten (Kapitel 5) | E2 |
| BILD-05 | Eigener Bildvorrat für Nachwuchsjahrgänge, damit neue Spieler über viele Saisons Bilder erhalten | E2 |
| BILD-06 | Alterung: je Gesicht bis zu drei Altersstufen, erzeugt mit dem ersten Bild als Referenz | E3 |
| BILD-07 | Prüfung vor Aufnahme: Format, Transparenz und Ausschnitt automatisch; Sichtprüfung auf Bildfehler, Schrift, Marken und Ähnlichkeit mit realen Personen oder Wappen | E2 |
| BILD-08 | Keine Prompts mit realen Namen, Vereinen oder Marken | E2 |
| BILD-09 | Trikots entstehen weiterhin aus dem Baukasten, damit sie exakt zu den Vereinsfarben passen | E2 |
| BILD-10 | Das Paket nutzt dasselbe Format wie eigene Pakete; eigene Bilder haben Vorrang | E2 |
| BILD-11 | Auslieferung als WebP mit Transparenz. Das E2-Paket liegt der .dmg bei, das E3-Paket wird im Spiel nachgeladen und ist höchstens 1,5 GB gross | E2, E3 |
| BILD-12 | Das Paket ist abschaltbar; ohne Paket zeigt das Spiel Baukasten-Porträts und erzeugte Wappen | E2 |

### 21.5 Welt-Editor und Datenpakete

| ID | Anforderung | Etappe |
| --- | --- | --- |
| MOD-01 | Welt-Editor vor Karrierestart: Nationen, Ligen, Vereine, Personen, Stadien, Wettbewerbsformate und Regeln bearbeiten, neu anlegen, als Datenpaket speichern | E5 |
| MOD-02 | Datenpakete als offenes, dokumentiertes Format (JSON plus Bilder), Import mit Prüfung und Vorschau | E5 |
| MOD-03 | Wappen- und Trikot-Editor im Spiel auf Basis des Baukastens | E3 |
| MOD-04 | Eigene Ansichten, Filter, Taktiken, Trainingspläne und Scoutingfilter exportieren und importieren | E3 |
| MOD-05 | Paketverzeichnis über das Konto | nach 1.0 |

Das Spiel liefert ausschliesslich erfundene Inhalte aus. Für eigene Bilder und für Pakete Dritter sind deren Ersteller verantwortlich; das Spiel bewirbt und verteilt keine Pakete mit realen Namen, Gesichtern oder Marken.

## 22. Konto, Cloud und Online

Das Spiel ist vollständig offline spielbar; das Konto sichert Spielstände, Fortschritt und Erfolge in der Cloud und öffnet die Online-Funktionen.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| KTO-01 | Registrierung und Anmeldung per E-Mail und Passwort, Bestätigung der Adresse per Link, Passwort zurücksetzen per E-Mail | E1 |
| KTO-02 | Anmeldung bleibt auf dem Gerät gespeichert (Schlüsselbund von macOS); Abmelden und Konto löschen im Spiel | E1 |
| KTO-03 | Spielen ohne Konto ist möglich; lokale Spielstände lassen sich später einem Konto zuordnen | E1 |
| KTO-04 | Cloud-Spielstand: Hochladen nach jedem Speichern im Hintergrund, zehn Plätze je Konto, Versionen der letzten fünf Stände je Platz | E1 |
| KTO-05 | Konflikterkennung bei zwei Geräten: Auswahl zwischen lokalem und Cloud-Stand mit Datum, Verein und Saison | E1 |
| KTO-06 | Automatisches Speichern wählbar (täglich, wöchentlich, monatlich im Spiel) mit rollierenden Sicherungen | E1 |
| KTO-07 | Profil mit Trainerstufe, Erfolgen, Ruhmeshalle; Synchronisation über das Konto | E2 |
| KTO-08 | Teilen-Codes für Taktiken, Herausforderungen und Welt-Startwerte | E3 |
| KTO-09 | Bestenlisten mit serverseitiger Plausibilitätsprüfung | E5 |
| KTO-10 | Online-Karriere: bis zu acht Trainer in einer Welt, ein Gastgeber, Spieltage gemeinsam, Transfers zwischen Menschen mit Fristen; Zeitlauf nach Abstimmung oder Timer | E5 |
| KTO-11 | Asynchroner Modus der Online-Karriere: Jeder erledigt seine Woche, der Server führt den Spieltag aus, wenn alle bereit sind oder die Frist abläuft | nach 1.0 |
| KTO-12 | Datenschutz nach Schweizer DSG und DSGVO: Datensparsamkeit, Auskunft, Löschung, Server in der EU | E1 |
| KTO-13 | Freiwillige, abschaltbare Nutzungsstatistik und Absturzberichte ohne personenbezogene Inhalte | E2 |
| KTO-14 | Update-Prüfung beim Start mit Änderungsliste; Download der neuen Version aus dem Spiel | E5 |

## 23. Oberfläche, Bedienung, Audio

Die Oberfläche folgt einem Grundsatz: Jede Ansicht beantwortet zuerst die wichtigste Frage und lässt die Tiefe mit einem Klick aufklappen.

**Aufbau**

- Seitenleiste mit den Bereichen Zentrale, Postfach, Kader, Taktik, Training, Spielplan, Wettbewerbe, Scouting, Transfers, Nachwuchs, Stab, Verein, Finanzen, Daten-Hub, Legacy.
- Kopfleiste mit Verein, Datum, nächstem Termin, Kontostand, Suche und der Schaltfläche «Fortfahren».
- Zentrale als Startseite aus Kacheln: nächster Gegner, Tabelle, offene Entscheidungen, Kaderzustand, Finanzen, Schlagzeilen.

**Anforderungen**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| UI-01 | Dark und Light Mode, umschaltbar oder nach Systemeinstellung; Akzentfarbe aus den Vereinsfarben mit geprüftem Kontrast | E1 |
| UI-02 | Fenster frei skalierbar ab 1280 × 800, Vollbild, Retina-Auflösung, adaptive Layouts für breite Bildschirme | E1 |
| UI-03 | Globale Suche nach Spielern, Vereinen, Wettbewerben, Stab und Funktionen (Tastenkürzel ⌘K) | E2 |
| UI-04 | Zurück, Vor und Verlauf wie im Browser; Lesezeichen für beliebige Ansichten | E1 (Zurück, Vor), E2 |
| UI-05 | Tabellen mit wählbaren Spalten, Sortierung, Filter, gespeicherten Ansichten und Mehrfachauswahl | E1 |
| UI-06 | Kacheln in Zentrale und Spieltag austauschbar und in der Grösse änderbar | E2 |
| UI-07 | Aufklappbare Erklärung an jeder Zahl und jedem Fachbegriff; Glossar im Spiel | E2 |
| UI-08 | Tastaturbedienung für alle Hauptwege, anpassbare Kürzel, Leertaste für «Fortfahren» | E2 |
| UI-09 | Barrierefreiheit: Schriftgrösse in vier Stufen, Farbenblind-Paletten, reduzierte Bewegung, VoiceOver-Beschriftungen für Hauptansichten | E2 (Schrift, Farben), E5 |
| UI-10 | Einstieg und Hilfe: geführte erste Woche, kontextbezogene Tipps, abschaltbar je Bereich | E1 |
| UI-11 | Ladezeiten über einer Sekunde zeigen Fortschritt und was gerade berechnet wird | E1 |
| UI-12 | Sprachen Deutsch und Englisch zum Release; alle Texte in Sprachdateien, Zahlen-, Datums- und Währungsformate je Region, Währung wählbar | E1 (Deutsch), E5 (Englisch) |
| UI-13 | Bildschirmfotos und Grafik-Export für Tabellen, Taktiken und Saisonposter | E3 |
| UI-14 | Wettbewerbsabhängige Hintergründe und Farbwelten in Wettbewerbs- und Spieltagansichten | E3 |

**Audio**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| AUD-01 | Oberflächenklänge, dezent und abschaltbar | E2 |
| AUD-02 | Stadionklang, der auf Spielgeschehen, Zuschauerzahl und Bedeutung der Partie reagiert | E2 (Grundklang), E4 |
| AUD-03 | Eigens komponierte Musik für Menü, Transferphase, Auslosungen und Meilenstein-Momente | E4 |
| AUD-04 | Gesprochener Kommentar auf Deutsch und Englisch aus Bausteinen | E5 |
| AUD-05 | Getrennte Lautstärkeregler für Musik, Stadion, Kommentar, Trainerzurufe und Oberfläche | E2 |

**Audio-Paket: Fangesänge, Publikum und Trainerzurufe**

Das Spiel liefert ein eigenes, fiktives Audio-Paket mit, erzeugt mit Higgsfield: Fangesänge als Musik mit eigenen Texten, Publikumsreaktionen als Klangeffekte, Trainerzurufe als Sprachausgabe. Die Mengen sind bestätigt.

| Inhalt | E2 | E4 | Vorgabe |
| --- | --- | --- | --- |
| Fangesänge | 40 | 200 | Erfundene Melodien und Texte je Sprachraum, ohne Vereinsnamen, als Schleife abspielbar; Stimmungen Anfeuerung, Führung, Rückstand, Derby, Feier |
| Torjubel | 12 | 40 | Stufen von verhalten bis ekstatisch, getrennt für Heimkurve und Gästeblock |
| Publikumsreaktionen | 30 | 120 | Raunen bei Chancen, Stöhnen bei Fehlschüssen, Pfiffe, Applaus, Aufschrei bei Fouls, Unruhe, Stille nach Gegentor |
| Trommeln und Klatschrhythmen | 10 | 40 | Als Schleife, im Tempo an die Fangesänge anpassbar |
| Trainerzurufe | 60 je Sprache, 4 Stimmen | 150 je Sprache, 8 Stimmen | Deutsch und Englisch; ein Zuruf je Anweisung und Tonlage (fordernd, beruhigend, lobend, wütend) |
| Spielfeldklänge | 20 | 60 | Schiedsrichterpfiff, Schuss, Pfosten, Netz, Zweikampf, Rufe der Spieler |

| ID | Anforderung | Etappe |
| --- | --- | --- |
| AUD-06 | Erzeugung mit Higgsfield: Fangesänge über Musikgenerierung mit eigenen Texten, Reaktionen und Spielfeldklänge über Klangeffekt-Generierung, Trainerzurufe über Sprachsynthese; feste Vorlage je Klangart für einen einheitlichen Stadionklang | E2 |
| AUD-07 | Torjubel richtet sich nach der Lage: lauter und länger bei vollem Stadion, Derby, Finale, spätem Siegtor oder Ausgleich; kürzer beim fünften Tor eines klaren Spiels | E2 |
| AUD-08 | Heim- und Gästetor klingen verschieden: Bei einem Gästetor jubelt nur der Gästeblock, die Heimfans verstummen oder pfeifen | E2 |
| AUD-09 | Stadionklang aus Schichten: Grundrauschen, Gesänge, Trommeln, Reaktionen. Die Mischung folgt dem Spielgeschehen (Druckphase, Chance, Tor, Rückstand, Schlussphase) und der Zuschauerzahl | E2 (Grundmischung), E4 |
| AUD-10 | Jeder Verein erhält beim Weltaufbau drei bis fünf eigene Fangesänge aus dem Vorrat, in der Sprache seiner Nation; dadurch klingt jedes Stadion wiedererkennbar | E2 |
| AUD-11 | Fanstimmung wirkt auf den Klang: Unzufriedene Fans pfeifen die eigene Mannschaft aus, nach Siegesserien wird schon vor dem Anpfiff gesungen | E4 |
| AUD-12 | Trainerzurufe sind hörbar, sobald der Spieler einen Zuruf oder eine Anpassung vom Spielfeldrand auslöst (Kapitel 9 und 11); die Stimme wird im Trainer-Editor gewählt | E2 |
| AUD-13 | Rufe des gegnerischen Trainers und der Bank als leiser Hintergrund | E4 |
| AUD-14 | Keine realen Fangesänge, Melodien, Hymnen, Vereins- oder Spielernamen; Hörprüfung jeder Datei vor Aufnahme | E2 |
| AUD-15 | Eigene Audiodateien je Verein zuweisbar (Fangesänge, Torhymne), mit demselben Paketformat und derselben Verantwortung wie eigene Bilder (Kapitel 21.3) | E3 |
| AUD-16 | Eigener Lautstärkeregler für Trainerzurufe; das Audio-Paket ist abschaltbar | E2 |

## 24. Technische Architektur

Das Spiel besteht aus einer engine-unabhängigen Simulation in reinem C#, einer Unity-Schicht für Darstellung und Bedienung und einem kleinen Backend auf Railway für Konto und Cloud.

*Diagram: Die Simulation kennt weder Unity noch das Backend (Architektur · drei Schichten und Backend)*

Die Unity-Schicht sendet Befehle an die Simulation und liest über Abfragen; nur sie spricht mit dem Backend.

**Technische Festlegungen**

| Bereich | Festlegung |
| --- | --- |
| Engine | Unity 6.7 (LTS) mit Universal Render Pipeline, C# |
| Oberfläche | UI Toolkit; Ansichten lesen ausschliesslich über Abfragen aus der Simulation und ändern sie ausschliesslich über Befehle |
| Simulation | Eigene Assembly ohne Bezug auf UnityEngine; deterministisch durch eigenen Zufallsgenerator und feste Rechenschritte; ausserhalb von Unity mit .NET testbar |
| Nebenläufigkeit | Tagesfortschritt, Schnellsimulation und Weltgenerator laufen auf Hintergrund-Threads; der Hauptthread zeichnet nur |
| Datenhaltung im Spiel | Kompakte Datenstrukturen im Arbeitsspeicher, Zugriff über Kennnummern statt Objektverweise |
| Spielstand | Binäres, versioniertes Format mit Kompression und Prüfsumme; Migration älterer Stände beim Laden; Schreiben zuerst in eine temporäre Datei, dann Austausch |
| Matchaufzeichnung | Startwert plus Eingaben des Spielers statt Positionsdaten; dadurch wenige Kilobyte je Partie |
| Inhalte | Weltgenerator, Wettbewerbsformate, Regeln, Rollen, Einheiten und Texte liegen als Daten vor, nicht als Programmcode |
| Backend | API-Dienst in TypeScript auf Railway, Postgres für Konten und Metadaten, Objektablage für Spielstände, Transaktions-E-Mail-Dienst |
| Sicherheit | Passwörter mit Argon2id gehasht, kurzlebige Zugriffstoken mit Erneuerungstoken, TLS, Anfragebegrenzung, Grössenlimit je Spielstand |
| Auslieferung | App für Apple Silicon (Intel ist in Unity 6.7 als veraltet markiert), signiert und notarisiert, verpackt als .dmg (Kapitel 25) |
| 3D-Inhalte | Eigene Spielermodelle, Animationen, Stadien und Requisiten aus Blender |

**Leistungsbudgets (Referenzgerät: MacBook Air M1 mit 8 GB, mittlere Datenbank)**

| Vorgang | Zielwert |
| --- | --- |
| Start bis Hauptmenü | höchstens 8 Sekunden |
| Neue Welt erzeugen | höchstens 45 Sekunden |
| Spielstand laden | höchstens 15 Sekunden |
| Tag ohne Spiele verarbeiten | höchstens 0,3 Sekunden |
| Spieltag aller Ligen in Schnellsimulation | höchstens 1,5 Sekunden |
| Eine Partie in Vollsimulation ohne Darstellung | höchstens 2 Sekunden |
| Bildrate in 2D und in der Oberfläche | 60 Bilder pro Sekunde |
| Bildrate in 3D bei mittlerer Qualität | 60 Bilder pro Sekunde |
| Arbeitsspeicher | höchstens 2,5 GB |
| Spielstand komprimiert | höchstens 60 MB |

**Kernobjekte des Datenmodells**

Nation, Wettbewerb, Saison, Verein, Mannschaft, Person (Spieler, Stab, Berater, Schiedsrichter, Journalist), Vertrag, Transfer, Partie, Spielereignis, Nachricht, Trainerprofil, Vereinsgeschichte. Jede Person und jeder Verein trägt eine dauerhafte Kennnummer, die über Spielstände, Datenpakete und Teilen-Codes hinweg gleich bleibt.

**Schnittstellen des Backends**

| Bereich | Funktionen |
| --- | --- |
| Konto | Registrieren, Adresse bestätigen, Anmelden, Token erneuern, Passwort zurücksetzen, Konto löschen |
| Spielstände | Liste, Hochladen, Herunterladen, Versionen, Löschen |
| Profil | Trainerstufe, Erfolge, Ruhmeshalle abgleichen |
| Teilen | Code erzeugen und einlösen für Taktik, Herausforderung, Welt-Startwert |
| Bestenlisten | Ergebnis melden mit Prüfung, Ranglisten abrufen |
| Online-Karriere | Lobby, Welt-Zustand, Zugabgabe, Spieltag-Ausführung |

## 25. Mac-Auslieferung als .dmg

Das Spiel wird als signierte und notarisierte .dmg ausgeliefert: öffnen, App in den Programme-Ordner ziehen, starten, ohne Sicherheitswarnung.

| ID | Anforderung | Etappe |
| --- | --- | --- |
| MAC-01 | Apple Silicon als Zielarchitektur; Intel nur, solange Unity 6.7 es noch unterstützt (dort als veraltet markiert) | E1 (Apple Silicon), E5 |
| MAC-02 | Signierung mit Developer-ID-Zertifikat, Hardened Runtime, Notarisierung bei Apple, Ticket an App und .dmg geheftet. Die Mitgliedschaft im Apple Developer Program ist vorhanden | E5 (interne Builds davor unsigniert) |
| MAC-03 | .dmg mit Fensterhintergrund, App-Symbol und Verknüpfung zum Programme-Ordner; Dateiname mit Versionsnummer | E1 |
| MAC-04 | App-Symbol in allen Grössen, Name «Football Legacy», eindeutige Bundle-Kennung, Versions- und Buildnummer | E1 |
| MAC-05 | Spielstände, Einstellungen und Pakete unter \~/Library/Application Support/Football Legacy; über das Menü im Finder zu öffnen | E1 |
| MAC-06 | Mac-Verhalten: Menüleiste mit üblichen Befehlen, ⌘Q, ⌘W, Vollbild, mehrere Bildschirme, Ruhezustand ohne Datenverlust | E1 |
| MAC-07 | Automatisierter Build: ein Befehl erzeugt App, signiert, notarisiert und baut die .dmg | E1 (ohne Signatur), E5 |
| MAC-08 | Update-Prüfung beim Start; neue .dmg wird heruntergeladen und geprüft, Spielstände bleiben erhalten | E5 |
| MAC-09 | Absturzberichte mit Zustimmung des Spielers | E2 |
| MAC-10 | Deinstallation durch Löschen der App; Spielstände bleiben, bis der Spieler sie löscht | E1 |

**Systemanforderungen (Zielwerte)**

|  | Minimum | Empfohlen |
| --- | --- | --- |
| Prozessor | Apple M1 oder Intel Core i5 ab 2018 | Apple M2 oder neuer |
| Arbeitsspeicher | 8 GB | 16 GB |
| Speicherplatz | 6 GB | 10 GB |
| Bildschirm | 1280 × 800 | 1920 × 1080 oder höher |
| macOS | macOS 12 Monterey (Mindestversion von Unity 6.7) | aktuelle Version |

Unsignierte Entwicklungs-Builds der Etappen E1 bis E4 starten auf dem eigenen Mac nach einmaliger Freigabe in den Systemeinstellungen. Für die Weitergabe an Testspieler ist die Notarisierung nötig.

## 26. Geschäftsmodell

Festgelegt ist ein einmaliger Kaufpreis ohne Zusatzkäufe, verkauft über Kanäle, die ohne aktiven Vertrieb funktionieren.

| Baustein | Festlegung | Begründung |
| --- | --- | --- |
| Preismodell | Einmalkauf, alle Inhalte enthalten | Passt zum Genre und zum Versprechen «kein Pay-to-win» |
| Demo | Kostenlose, spielbare Demo: eine halbe Saison, Spielstand wird in die Vollversion übernommen | Senkt die Kaufhürde ohne Verkaufsgespräch |
| Vertrieb Mac | Eigene Website mit .dmg-Download und Zahlungsanbieter, der Steuern und Rechnungen übernimmt | Läuft selbständig, höchste Marge |
| Reichweite | Steam nach Version 1.0 der Mac-Fassung, zusammen mit Windows | Grösste Sichtbarkeit im Genre |
| Laufende Einnahmen | Jährliche grosse Erweiterung zum reduzierten Preis für Bestandsspieler (neue Funktionen, keine Pflicht) | Wiederkehrender Umsatz ohne Abo |
| Cloud-Kosten | Im Kaufpreis enthalten; Speicherplätze und Versionen sind begrenzt (Kapitel 22) | Kosten je Konto bleiben klein und planbar |
| Nicht vorgesehen | Werbung, Kartenpakete, Spielwährung, kostenpflichtige Vorteile | Widerspricht den Nicht-Zielen |

Vor dem Verkauf zu klären: Lizenzbedingungen und Umsatzgrenzen des gewählten Unity-Plans, Rechtsform, Mehrwertsteuer, Altersfreigabe, Datenschutzerklärung und Nutzungsbedingungen.

## 27. Qualität, Tests, Balancing

Die Simulation wird laufend automatisch gegen statistische Zielkorridore geprüft; ein Build, der einen Korridor verlässt, gilt als fehlerhaft.

**Zielkorridore der Match-Engine (Durchschnitt einer obersten Liga über mindestens 10 000 simulierte Partien)**

| Kennzahl | Zielkorridor |
| --- | --- |
| Tore pro Spiel | 2,6 bis 3,0 |
| Heimsieg / Unentschieden / Auswärtssieg | 42–46 % / 23–27 % / 28–33 % |
| Schüsse pro Team | 11 bis 14 |
| Anteil Schüsse aufs Tor | 32 bis 38 % |
| Passquote | 78 bis 86 % |
| Fouls pro Team | 10 bis 13 |
| Gelbe Karten pro Spiel | 3,5 bis 4,5 |
| Rote Karten pro Spiel | 0,15 bis 0,25 |
| Ecken pro Team | 4,5 bis 5,5 |
| Strafstösse pro Spiel | 0,25 bis 0,35 |
| Abseits pro Team | 1,5 bis 2,5 |
| Abweichung Schnell- gegen Vollsimulation bei Toren pro Spiel | höchstens 0,05 |

**Zielkorridore der Langzeitsimulation (30 Saisons ohne Eingriff)**

| Kennzahl | Zielkorridor |
| --- | --- |
| Durchschnittliche Spielstärke der Welt | Abweichung höchstens 3 % vom Startwert |
| Summe aller Vereinsvermögen, inflationsbereinigt | Abweichung höchstens 15 % |
| Anteil verschiedener Meister je oberster Liga in 30 Jahren | 5 bis 12 Vereine |
| Verletzte Spieler pro Kader im Mittel | 1,5 bis 3 |
| Transfers pro Verein und Saison | 6 bis 14 Zu- und Abgänge |
| Vereine ohne spielfähigen Kader | 0 |

**Testarten**

| ID | Anforderung | Etappe |
| --- | --- | --- |
| QS-01 | Automatische Tests der Simulation ausserhalb von Unity bei jeder Änderung: Regeln, Spielplan, Tabellen, Verträge, Transfers, Speichern und Laden | E1 |
| QS-02 | Determinismus-Test: gleiche Startwerte und Eingaben ergeben auf jedem Gerät dieselbe Partie | E1 |
| QS-03 | Nächtlicher Balancing-Lauf gegen die Zielkorridore mit Bericht | E1 (Match-Engine), E2 |
| QS-04 | Spielstand-Kompatibilität: Jeder Release lädt alle Stände früherer Releases ab E2 | E2 |
| QS-05 | Leistungstest gegen die Budgets aus Kapitel 24 auf dem Referenzgerät | E1 |
| QS-06 | Prüfung der Inhalte: Ausschlussliste realer Namen, vollständige Kader, gültige Wettbewerbsformate | E1 |
| QS-07 | Oberflächentests für die Hauptwege: neue Karriere, Spieltag, Transfer, Speichern | E2 |
| QS-08 | Geschlossene Testrunde mit externen Spielern vor jeder Etappenfreigabe ab E2 | E2 |
| QS-09 | KI-Fairness: KI-Vereine erhalten keine verdeckten Vorteile; Schwierigkeit entsteht über offene Regler | E1 |

## 28. Etappen und Release-Plan

Der Gesamtumfang entsteht in fünf Etappen; jede endet mit einer spielbaren .dmg und einem messbaren Freigabekriterium. Es gibt bewusst keinen Zeitplan: Eine Etappe ist fertig, wenn ihr Freigabekriterium erfüllt ist.

*Diagram: Fünf Etappen, jede endet mit einer spielbaren .dmg (Release-Plan · fünf Etappen mit Freigabekriterien)*

Jede Raute ist ein Freigabekriterium; die nächste Etappe beginnt erst, wenn es erfüllt ist.

| Etappe | Umfang | Freigabekriterium |
| --- | --- | --- |
| E1 Spielbarer Kern | 8 Nationen (Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich, Niederlande) mit je 2 Ligastufen und Pokal; Kader, Taktik-Kern mit 16 Rollen, 2D- und Textansicht, Wechsel und Taktik im Spiel; Transfers (Kauf, ablösefrei), einfache Verträge; delegierbares Training; Finanzen-Kern; Jahrgang; Speichern, Konto, Cloud-Spielstand; Trainerstufe; unsignierte .dmg | Drei Saisons am Stück ohne Fehler spielbar; Zielkorridore der Match-Engine und Leistungsbudgets eingehalten |
| E2 Tiefe | Vollständiges Taktiksystem mit beiden Zuständen und Standards-Editor; Training, Medizin, Scouting; Vertragsklauseln und Berater; Kaderdynamik und Gespräche; Stab mit 20 Rollen; Vorstand und Finanzen; Medien; Daten-Hub; Akademie; Legacy-Kern; eigene Bilder und Bildpaket für die Startnationen | Zehn Saisons stabil; erste externe Testrunde bestanden; Spielstände bleiben ab hier kompatibel |
| E3 Weltumfang | 60 voll spielbare Nationen, 151 im Hintergrund; kontinentale und weltweite Wettbewerbe; Nationalteams; Auslosungen; Deadline Day; Finanzregeln; Herausforderungen; Wenn-dann-Regeln; Datenscouting; ein- und ausschaltbarer Editor; vollständiges Bildpaket mit Stadionbildern | Langzeitkorridore über 30 Saisons bei grosser Datenbank eingehalten |
| E4 Präsentation | 3D-Matchansicht; Stadion-Baukasten; 3D-Avatare; Atmosphäre und Musik; inszenierte Meilenstein-Momente; begehbares Museum | 60 Bilder pro Sekunde in 3D auf dem Referenzgerät; 2D und 3D zeigen nachweislich dieselbe Partie |
| E5 Version 1.0 Mac | Welt-Editor; Online-Karriere; Bestenlisten; Englisch; gesprochener Kommentar; Barrierefreiheit; Signierung, Notarisierung, Update-Funktion | Notarisierte .dmg startet auf einem frischen Mac ohne Warnung; Abgleich aus Kapitel 4 vollständig erfüllt |

Nach Version 1.0 folgen die Windows-Fassung aus derselben Codebasis, der Frauenfussball als erste Erweiterung, der asynchrone Online-Modus und das Paketverzeichnis. Die iOS-Fassung folgt ihrer eigenen PRD und nutzt dieselbe Simulation.

**Arbeitsweise je Etappe**

1. Match-Engine zuerst: Ausbau und Abnahme nach Kapitel 11.9. Danach die Simulation der übrigen Bereiche als reines C# mit Tests.
2. Balancing-Lauf gegen die Zielkorridore.
3. Oberfläche in Unity auf den fertigen Abfragen und Befehlen.
4. Leistungstest auf dem Referenzgerät.
5. .dmg bauen, eine volle Saison von Hand spielen, Freigabekriterium prüfen.

## 29. Risiken und offene Punkte

Das grösste Risiko ist der Umfang: Die Vorbilder entstehen in grossen Studios über viele Jahre, Football Legacy durch eine Einzelperson mit KI-Unterstützung. Die Etappen aus Kapitel 28 sind die Antwort darauf.

| Risiko | Wirkung | Gegenmassnahme |
| --- | --- | --- |
| Gesamtumfang für eine Einzelperson | Projekt wird nie fertig | Jede Etappe ist ein vollständiges, spielbares Produkt; E1 und E2 ergeben bereits einen verkaufbaren Manager |
| Match-Engine wirkt unglaubwürdig | Kernversprechen bricht | Simulation zuerst, automatische Zielkorridore, 2D als ehrliche Darstellung vor 3D |
| 3D-Darstellung (Animationen, Stadien) sprengt den Aufwand | E4 verzögert alles | 3D liest nur Simulationsdaten; Version mit 2D bleibt jederzeit auslieferbar |
| Langzeitbalance kippt | Karrieren werden nach 10 Saisons beliebig | Langzeitkorridore über 30 Saisons als fester Test |
| Leistung bei grosser Datenbank | Lange Wartezeiten | Leistungsbudgets, drei Simulationsstufen, Hintergrund-Threads |
| Zufällige Ähnlichkeit mit realen Namen | Rechtliche Beschwerden | Ausschlussliste im Daten-Build, Meldeweg, Umbenennung per Update |
| Spielstand-Kompatibilität | Verlorene Karrieren nach Updates | Versioniertes Format, Migrationstests ab E2 |
| Kontosicherheit und Datenschutz | Vertrauensverlust | Datensparsamkeit, bewährte Hash- und Tokenverfahren, Server in der EU |
| Abhängigkeit von Unity-Lizenzbedingungen | Kosten oder Auflagen ändern sich | Simulation bleibt engine-unabhängig |
| Texte wirken nach wenigen Wochen gleichförmig | Erzählung verliert Wirkung | Baustein-Generator mit Tonlagen, Bezug auf Karrieregedächtnis, grosse Vorlagenmenge je Ereignis |
| KI-erzeugte Bilder ähneln realen Personen, Wappen oder Marken | Rechtliche Beschwerden, Bilder müssen ersetzt werden | Prompts ohne reale Namen, Sichtprüfung vor Aufnahme, Meldeweg, Austausch einzelner Bilder per Update |

**Getroffene Entscheide**

| Thema | Entscheid |
| --- | --- |
| Zeitplan | Kein Zeitplan; Etappen enden mit ihrem Freigabekriterium |
| Geschäftsmodell | Wie in Kapitel 26 beschrieben |
| Unity-Version | Unity 6.7; Mindestversion macOS 12 Monterey |
| Startnationen in E1 | Schweiz, Deutschland, Österreich, England, Spanien, Italien, Frankreich, Niederlande |
| Voll spielbare Nationen in E3 | Liste der 60 Nationen in Kapitel 5 |
| 3D-Inhalte für E4 | Eigene Modelle aus Blender |
| Apple Developer Program | Mitgliedschaft ist vorhanden |
| Frauenfussball | Erste Erweiterung nach Version 1.0 |
| Demo | Spielbare Demo gemäss Kapitel 26 |
| Bildpaket | Umfang gemäss Kapitel 21.4 bestätigt |
| Nutzungsrechte der erzeugten Bilder | Verwendung im verkauften Spiel ist erlaubt (Angabe des Projektinhabers) |
| Audio-Paket | Umfang gemäss Kapitel 23 bestätigt |

**Offene Entscheide**

- [ ] E-Mail-Dienst für Bestätigungs- und Rücksetz-Mails wählen
- [ ] Verkaufspreis festlegen
- [ ] Nutzungsrechte der mit Higgsfield erzeugten Audiodateien für ein verkauftes Spiel prüfen

## 30. Anhang

### Attribute der Feldspieler (38)

| Gruppe | Attribute |
| --- | --- |
| Technik (14) | Ballannahme, Dribbling, Passen, Flanken, Abschluss, Weitschüsse, Kopfballspiel, Zweikampf, Deckung, Technik, Freistösse, Eckbälle, Elfmeter, Weite Einwürfe |
| Mental (14) | Antizipation, Entscheidungen, Stellungsspiel, Ohne-Ball-Bewegung, Übersicht, Konzentration, Nervenstärke, Entschlossenheit, Einsatzfreude, Teamwork, Führungsqualität, Aggressivität, Mut, Flair |
| Physis (10) | Antritt, Schnelligkeit, Ausdauer, Kraft, Sprungkraft, Beweglichkeit, Balance, Grundfitness, Robustheit, Sprint-Erholung |

### Attribute der Torhüter (13)

Fangsicherheit, Reflexe, Eins-gegen-eins, Strafraumbeherrschung, Flanken abfangen, Herauslaufen, Fausten, Abwurf, Abschlag, Mitspielen mit dem Fuss, Kommunikation, Stellungsspiel im Tor, Elfmeter halten. Torhüter tragen zusätzlich die mentalen und körperlichen Attribute der Feldspieler.

### Positionen

Torhüter sowie 14 Feldpositionen: Linksverteidiger, Innenverteidiger, Rechtsverteidiger, linker Schienenspieler, rechter Schienenspieler, defensives Mittelfeld, zentrales Mittelfeld, linkes Mittelfeld, rechtes Mittelfeld, offensives Mittelfeld, linker Flügel, rechter Flügel, hängende Spitze, Sturmspitze.

### Rollen (45)

| Zustand | Linie | Rollen |
| --- | --- | --- |
| Mit Ball (30) | Tor | Klassischer Torhüter, Mitspielender Torhüter |
|  | Innenverteidigung | Klassischer Innenverteidiger, Aufbauender Innenverteidiger, Vorstossender Innenverteidiger, Libero |
|  | Aussenverteidigung | Defensiver Aussenverteidiger, Offensiver Aussenverteidiger, Einrückender Aussenverteidiger, Schienenspieler |
|  | Defensives Mittelfeld | Abräumer, Tiefer Spielmacher, Abkippender Sechser |
|  | Zentrales Mittelfeld | Box-to-Box-Spieler, Spielmacher, Vorstossender Achter, Ballverteiler |
|  | Aussenbahn | Klassischer Flügelspieler, Inverser Flügelspieler, Breiter Spielmacher, Aussenstürmer |
|  | Offensives Mittelfeld | Zehner, Schattenstürmer, Freigeist |
|  | Sturm | Zielspieler, Strafraumstürmer, Konterstürmer, Falsche Neun, Kompletter Stürmer, Hängende Spitze |
| Gegen den Ball (15) | Tor | Linienhüter, Aufrückender Torhüter |
|  | Verteidigung | Herausrückender Verteidiger, Absichernder Verteidiger, Manndecker, Raumdecker, Tiefer Aussenverteidiger, Pressender Aussenverteidiger |
|  | Mittelfeld | Abschirmer vor der Abwehr, Pressingspieler, Raumschliesser |
|  | Aussenbahn | Mitarbeitender Flügel, Vorne bleibender Flügel |
|  | Sturm | Anlaufender Stürmer, Lauernder Stürmer |

### Glossar

| Begriff | Bedeutung |
| --- | --- |
| Erwartete Tore | Summe der Torwahrscheinlichkeiten aller Schüsse einer Mannschaft |
| Vollsimulation | Berechnung einer Partie mit allen Positionen und Ereignissen |
| Schnellsimulation | Statistische Berechnung einer Partie mit Aufstellung, Toren, Karten und Noten |
| Startwert | Zahl, aus der Welt oder Partie reproduzierbar erzeugt werden |
| Zustand «mit Ball» / «gegen den Ball» | Getrennte Formation und Rollen für eigenen und gegnerischen Ballbesitz |
| Wissensstand | Anteil der Eigenschaften eines fremden Spielers, die der eigene Stab kennt |
| Zielkorridor | Bereich, in dem eine Kennzahl der Simulation liegen muss |
| Etappe | In sich spielbarer Ausbauschritt nach Kapitel 28 |

### Quellen

- [Football Manager 27: Taktische Anpassungen und Match Engine](https://www.footballmanager.com/de/fm27/features/fm27-taktische-anpassungen-und-verbesserungen-bei-der-match-engine)
- [Football Manager 27: 2D-Match-Engine, In-Game Editor und Spielwelt](https://www.footballmanager.com/de/fm27/features/fm27-2d-match-engine-game-editor-und-verbesserungen-fuer-eine-tiefere-fussballwelt)
- [Football Manager 27: Tiefere Fussballwelt und Immersion](https://www.footballmanager.com/de/fm27/features/tiefere-fussballwelt-mehr-immersion-fm27)
- [Football Manager 27: Ankündigung und Plattformen](https://www.footballmanager.com/de/node/1106)
- [EA SPORTS FC 27: Career Deep Dive](https://www.ea.com/sports/news/pitch-notes-fc27-career-mode-deep-dive)

* [Operation Sports: Football Manager 26, Best Uses For The In-Game Editor](https://www.operationsports.com/football-manager-26-best-uses-for-the-in-game-editor)
* [Gamepressure: How to use FM26 in game editor to edit players](https://www.gamepressure.com/newsroom/how-to-use-fm26-in-game-editor-to-edit-players/z888bf)

- [Unity 6.7: macOS requirements and compatibility](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/apple-mac/macos-requirements-and-compatibility)
