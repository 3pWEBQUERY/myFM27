"""Kontrolliert die Rohdaten der technischen Wiedergabe einschliesslich der 200 offenen Beobachtungen."""
from hashlib import sha256
import json
from pathlib import Path
import sys

def check(ok, message):
    if not ok:
        raise ValueError(message)

def read(path):
    return json.loads(path.read_bytes())

folder, report, source = map(Path, sys.argv[1:])
run = read(report/'run.json')
data = read(source)
review = data['review']
check(review == read(report/'review.json'), 'Unveränderte Vorlage erforderlich')
check(review['runSha256'] == sha256((report/'run.json').read_bytes()).hexdigest().upper(), 'Falscher Lauf')
check(data['buildSha256'] == run['buildSha256'] == sha256((folder/'FootballLegacy.Simulation.dll').read_bytes()).hexdigest().upper(), 'Falscher Build')
digest = sha256()
for path in sorted((folder/'Assets/StreamingAssets/FootballLegacy').glob('*.txt')):
    if path.name not in ('MatchLab.de.txt', 'MatchReference.txt'):
        digest.update((path.name+'\n').encode())
        digest.update(sha256(path.read_bytes()).digest())
check(data['dataSha256'] == run['dataSha256'] == digest.hexdigest().upper(), 'Andere Spieldaten')
check(len(data['scenes']) == len(review['observations']) == 200, 'Anzahl Szenen')
count = 0
for row, scene in zip(review['observations'], data['scenes']):
    g = run['games'][row['match']]
    check(row['plausible'] is None and row['tick'] == scene['tick'], 'Abweichende Sichtprobe')
    check(scene['traceHash'] == g['traceHash'] == g['fastTraceHash'], 'Verlauf')
    check(all(g['input'][name] == scene[name] for name in ('seed','home','away')), 'Partie')
    check(scene['first'] == max(0, row['tick']-80), 'Fensterbeginn')
    check(len(scene['frames']) == row['tick']+81-scene['first'], 'Fensterende')
    for state in scene['frames']:
        check(len(state['ball']) == 3 and len(state['score']) == len(state['lines']) == 2, 'Spielzustand')
        check(-1 <= state['owner'] <= 21 and len(state['players']) == 22, 'Spieler')
        for p in state['players']:
            check(len(p)==8 and p[2] >= 0 and p[3] > 0 and p[4] in (0,1) and -1 <= p[7] <= 21, 'Spielerdaten')
        count += 1
print(f"Geprüft · 200 offene Beobachtungen · {count} Zustände · {22*count} Spielerpositionen")
