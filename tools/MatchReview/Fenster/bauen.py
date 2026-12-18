#!/usr/bin/env python3
"""Erstellt eine eigenständige Sichtprüfung für genau einen Lauf."""
import argparse
from html import escape
import json
from pathlib import Path
import re


ORDNER = Path(__file__).resolve().parent


def pruefe(ok, text):
    if not ok:
        raise ValueError(text)


def eindeutig(eintraege):
    objekt = dict(eintraege)
    pruefe(len(objekt) == len(eintraege), 'Doppeltes JSON-Feld')
    return objekt


def ganzzahl(wert):
    n = int(wert)
    pruefe(abs(n) <= 9007199254740991, 'Zahl ausserhalb des exakten Bereichs')
    return n


def unzulaessig(text):
    raise ValueError('Ungültige Zahl im Export ' + text)


def kennung(wert):
    return isinstance(wert, str) and re.fullmatch('[A-F0-9]{64}', wert)


def felder(objekt, namen):
    return isinstance(objekt, dict) and set(objekt) == set(namen.split())


def zahlen(reihe, anzahl):
    return isinstance(reihe, list) and len(reihe) == anzahl and all(type(n) is int for n in reihe)


def kontrollieren(daten):
    pruefe(felder(daten, 'review buildSha256 dataSha256 scenes')
           and kennung(daten['buildSha256']) and kennung(daten['dataSha256']), 'Ungültige Messung')
    vorlage = daten['review']
    pruefe(felder(vorlage, 'runSha256 observations') and kennung(vorlage['runSha256']), 'Ungültige Vorlage')
    zeilen = vorlage['observations']
    szenen = daten['scenes']
    pruefe(isinstance(zeilen, list) and isinstance(szenen, list) and len(zeilen) == len(szenen) == 200,
           'Erwartet werden 200 unbewertete Szenen')
    belegt = set()
    partien = {}
    for i, (zeile, szene) in enumerate(zip(zeilen, szenen), 1):
        fehler = f'Fehler bei Szene {i}'
        pruefe(felder(zeile, 'match tick plausible') and zeile['plausible'] is None
               and type(zeile['match']) is int and zeile['match'] >= 0
               and type(zeile['tick']) is int and zeile['tick'] >= 0, fehler)
        index, ziel = zeile['match'], zeile['tick']
        pruefe((index, ziel) not in belegt, fehler)
        belegt.add((index, ziel))
        pruefe(felder(szene, 'seed home away tick first traceHash frames') and kennung(szene['traceHash'])
               and all(type(szene[k]) is int for k in ('home', 'away', 'seed', 'tick', 'first'))
               and szene['seed'] >= 0 and szene['home'] != szene['away']
               and 1 <= szene['home'] <= 12 and 1 <= szene['away'] <= 12
               and szene['tick'] == ziel and szene['first'] == max(0, ziel - 80), fehler)
        partie = tuple(szene[k] for k in ('home', 'away', 'seed', 'traceHash'))
        pruefe(partien.setdefault(index, partie) == partie, fehler)
        bilder = szene['frames']
        pruefe(isinstance(bilder, list) and ziel < szene['first'] + len(bilder) <= ziel + 81, fehler)
        for bild in bilder:
            pruefe(felder(bild, 'ball score owner lines players') and zahlen(bild['ball'], 3)
                   and zahlen(bild['score'], 2) and min(bild['score']) >= 0
                   and zahlen(bild['lines'], 2) and type(bild['owner']) is int and -1 <= bild['owner'] < 22
                   and isinstance(bild['players'], list) and len(bild['players']) == 22, fehler)
            for p in bild['players']:
                pruefe(zahlen(p, 8) and p[2] >= 0 and p[4] in (0, 1) and -1 <= p[7] < 22, fehler)


def lesen(name):
    return (ORDNER / name).read_text(encoding='utf-8')


def einbetten(objekt):
    return json.dumps(objekt, separators=(',', ':'), ensure_ascii=False, allow_nan=False).replace('<', r'\u003c')


def bauen(eingabe, ziel):
    daten = json.loads(eingabe.read_bytes(), object_pairs_hook=eindeutig, parse_int=ganzzahl,
                       parse_float=unzulaessig, parse_constant=unzulaessig)
    kontrollieren(daten)
    de = json.loads(lesen('Sichtung.de.json'), object_pairs_hook=eindeutig)
    vorlage = lesen('Vorlage.html')
    html = re.sub(r'\{\{(\w+)\}\}', lambda m: escape(de[m.group(1)]), vorlage)
    for schluessel, inhalt in [('STIL', lesen('Sichtung.css')), ('LOGIK', lesen('Sichtung.js')),
                               ('SPRACHE', einbetten(de)), ('DATEN', einbetten(daten))]:
        platz = f'<!--{schluessel}-->'
        pruefe(html.count(platz) == 1, 'Fehlender Platz in der Vorlage ' + platz)
        html = html.replace(platz, inhalt)
    with ziel.open('xb') as datei:
        datei.write(html.encode('utf-8'))
    print('Sichtung · 200 Szenen ·', sum(len(s['frames']) for s in daten['scenes']),
          'Schritte · 0 Bewertungen')
    print('Lauf', daten['review']['runSha256'])


if __name__ == '__main__':
    aufruf = argparse.ArgumentParser(description=__doc__)
    aufruf.add_argument('eingabe', type=Path)
    aufruf.add_argument('ausgabe', type=Path)
    args = aufruf.parse_args()
    try:
        bauen(args.eingabe, args.ausgabe)
    except (OSError, ValueError, KeyError, TypeError) as e:
        aufruf.error(str(e))
