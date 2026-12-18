"""Prüft, dass der Export beschädigte oder bereits ausgefüllte Vorlagen verwirft."""
import copy
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

app, folder, report = map(Path, sys.argv[1:])
here = app.resolve().parent
original = json.loads((report/'review.json').read_bytes())
with tempfile.TemporaryDirectory(dir=here) as work:
    test = Path(work)
    for file in ('run.json', 'report.json', 'evidence.json'):
        if (report/file).exists():
            shutil.copyfile(report/file, test/file)
    cases = [
        ('Falscher Lauf', lambda r:r.update(runSha256='0'*64), 'Fremde Vorlage'),
        ('Fehlende Szene', lambda r:r['observations'].pop(), 'Genau 200 Sichtproben'),
        ('Andere Reihenfolge',lambda r:r['observations'].reverse(), 'Abweichende oder bereits bewertete Sichtprobe'),
        ('Fremder Schritt',lambda r:r['observations'][0].update(tick=r['observations'][0]['tick']+1), 'Abweichende oder bereits bewertete Sichtprobe'),
        ('Fehlendes Bewertungsfeld',lambda r:r['observations'][0].pop('plausible'), 'Sichtung abgebrochen'),
        ('Ungültiges Bewertungsfeld',lambda r:r['observations'][0].update(plausible=1), 'Abweichende oder bereits bewertete Sichtprobe')
    ]
    for name, change, expected in cases:
        template = copy.deepcopy(original)
        change(template)
        (test/'review.json').write_text(json.dumps(template))
        out = test/'probe.json'
        p = subprocess.run(['dotnet',app,folder,test,out,'1'], capture_output=True, text=True)
        if p.returncode != 1 or expected not in p.stderr or out.exists():
            raise ValueError((name,p.returncode,p.stderr))
        print(name + ' · abgewiesen')
