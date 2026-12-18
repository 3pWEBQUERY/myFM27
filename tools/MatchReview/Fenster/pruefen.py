#!/usr/bin/env python3
"""Optionaler lokaler Browsertest mit Playwright und installiertem Chromium.

Die echte Messung wird ausschliesslich betrachtet. Sämtliche Import- und
Bedientests mit Bewertungen verwenden ausschliesslich synthetische Daten.
"""
import argparse
from copy import deepcopy
import json
from pathlib import Path
import shutil

from playwright.sync_api import sync_playwright


def ok(condition, message):
    if not condition:
        raise RuntimeError(message)


def artificial():
    # Nur für UI-Tests. Die ungültige Laufkennung kann zu keiner Labormessung gehören.
    fixture = {'review': {'runSha256': 'NUR-UI-TEST', 'observations': []},
               'buildSha256': 'NUR-UI-TEST', 'dataSha256': 'NUR-UI-TEST', 'scenes': []}
    players = [[2000 + (i % 11) * 4000 + (i // 11) * 50000, 22000, 1+i%11, 100+i, int(i%11==0),
                22000, 36000, (i+11)%22] for i in range(22)]
    for i in range(200):
        fixture['review']['observations'].append({'match': i, 'tick': 1, 'plausible': None})
        fixture['scenes'].append({'first': 0, 'tick': 1, 'home': 1, 'away': 2, 'seed': 1+i,
                                  'traceHash': 'NUR-UI-TEST',
                                  'frames': [{'players': players, 'lines': [60000, 32000], 'owner': -1,
                                              'score': [0, 0], 'ball': [20000+t*1000, 30000, 150]}
                                             for t in range(3)]})
    # Eigene Szene mit nur einem eng gedeckten Paar. Wie im Fall 116
    # von 4CD liegt der Abstand bei weniger als einem Meter.
    for frame in fixture['scenes'][-1]['frames']:
        isolated = frame['players'] = deepcopy(players)
        for player in isolated:
            player[7] = -1
        isolated[1][:2] = [50182, 33368]
        isolated[12][:2] = [49517, 32964]
        isolated[1][7] = 12
    return fixture


def construction(html):
    script = '<script type="application/json" id="data">'
    opening = html.index(script)+len(script)
    closing = html.index('</script>', opening)
    scenes = json.loads(html[opening:closing])
    ok(len(scenes['scenes']) == len(scenes['review']['observations']) == 200, 'Stichprobe')
    ok(all(x['plausible'] is None for x in scenes['review']['observations']), 'Vorbelegte Bewertung')
    fixture = artificial()
    test = html[:opening] + json.dumps(fixture, separators=(',', ':')) + html[closing:]
    return scenes, fixture, test


def view(browser, page, html, data, image):
    page.set_content(html, timeout=90000)
    for width, height in [(390, 844), (1100, 660), (1440, 900), (1280, 800)]:
        page.set_viewport_size(dict(width=width, height=height))
        page.wait_for_function("() => document.querySelector('#pitch').width > 1")
        ok(page.evaluate('document.documentElement.scrollWidth') <= width, f'Breite {width}')
        if width >= 1100:
            ok(page.evaluate('document.documentElement.scrollHeight') <= height, f'Höhe {height}')
    if image:
        ok(not image.exists(), 'Neue Ausgabedatei für die Vorschau angeben')
        page.screenshot(path=str(image), full_page=True)
    expected = []
    for s, row in zip(data['scenes'], data['review']['observations']):
        goal = s['tick']-s['first']
        expected.append([str(row['match']), str(s['seed']), str(s['home']), str(s['away']), str(row['tick']),
                         str(row['tick']), str(goal), str(len(s['frames'])-1),
                         ' – '.join(map(str, s['frames'][goal]['score']))])
    captures = page.evaluate("""() => {
      const el = id => document.getElementById(id);
      return [...el('grid').children].map(c => {
        c.click();el('target').click();
        return [...['match','seed','home','away','goal','step'].map(k=>el(k).textContent),
          el('timeline').value, el('timeline').max, el('score').textContent]
      });
    }""")
    ok(captures == expected, 'Zielschritte oder Zuordnung fehlerhaft')
    ok(page.locator('#count').inner_text() == '0' and page.locator('#finish').is_disabled(),
       'Unerwartete Bewertungen')
    print(f'Chromium {browser.version} · 4 Fenstergrössen · 200 Zielschritte · 0 Bewertungen', flush=True)
    page.select_option('#scene', '0')
    first = data['scenes'][0]
    ok(page.locator('#step').inner_text() == str(first['first']), 'Szenenwahl')
    page.click('#target')
    page.click('#back')
    ok(page.locator('#step').inner_text() == str(first['tick']-1), 'Schritt zurück')
    page.click('#forward')
    ok(page.locator('#step').inner_text() == str(first['tick']), 'Schritt vor')
    page.click('#start')
    page.select_option('#speed', '2')
    page.click('#play')
    page.wait_for_function("() => +document.querySelector('#timeline').value>2")
    page.click('#play')
    stopped = page.locator('#step').inner_text()
    page.wait_for_timeout(150)
    ok(page.locator('#step').inner_text() == stopped, 'Pause')
    page.click('#start')
    marked = next(i for i, s in enumerate(data['scenes'])
                  if any(p[2] and p[7]>=0 and s['frames'][0]['players'][p[7]][2]
                         for p in s['frames'][0]['players']))
    page.select_option('#scene', index=marked)
    original = page.evaluate("()=>document.querySelector('#pitch').toDataURL()")
    for selector in ['#offside', '#mark', '#targets', '#zoom']:
        page.click(selector)
        new = page.evaluate("()=>document.querySelector('#pitch').toDataURL()")
        ok(new != original, 'Keine Bildänderung '+selector)
        original = new
    page.select_option('#player', index=1)
    ok('Person' in page.locator('#position').inner_text(), 'Spielerauswahl')
    page.click('#help')
    ok(page.locator('#runHash').inner_text() == data['review']['runSha256'], 'Laufkennung')
    page.click('#close')
    print('Wiedergabe · Schritte · Tempo · Linien · Nahansicht · Spielerauswahl · Prüfsummen bestätigt', flush=True)


def controls(page, fixture, html):
    page.set_content(html)
    page.click('#help')
    ok(page.locator('#runHash').inner_text() == 'NUR-UI-TEST', 'Künstliche Daten erwartet')
    page.click('#close')
    template = fixture['review']

    def count(n):
        ok(page.locator('#count').inner_text() == str(n), 'Bewertungszähler')

    def load(raw):
        page.set_input_files('#file', dict(name='Test.json', mimeType='application/json', buffer=raw.encode()))
        page.wait_for_function("() => !document.getElementById('load').disabled")

    def save(button):
        with page.expect_download(timeout=6000) as info:
            page.click(button)
        download = info.value
        result = json.loads(download.path().read_text())
        if button == '#finish':
            ok(download.suggested_filename == 'review.json', 'Dateiname')
        return result

    def pixels():
        return page.evaluate("()=>document.querySelector('#pitch').toDataURL()")

    page.select_option('#scene', index=199)
    ok(page.locator('#scene').input_value() == '199', 'Enge Deckung in Szene 200 erwartet')
    for focus, visible in [('-1', True), ('1', True), ('12', False)]:
        page.select_option('#player', focus)
        before = pixels()
        page.click('#mark')
        ok((pixels() != before) == visible, 'Enge Deckung bei Spielerauswahl '+focus)
        page.click('#mark')
        ok(pixels() == before, 'Ausschalten der engen Deckung')
    print('Enge Deckung · Gesamtbild und beide Spielerauswahlen geprüft', flush=True)
    page.select_option('#scene', '0')
    count(0)
    page.click('#yes')
    count(1)
    page.click('#open')
    ok(page.locator('#scene').input_value() == '1', 'Nächste offene Szene')
    page.click('#no')
    count(2)
    page.click('#unset')
    count(1)
    ok(page.locator('#finish').is_disabled(), 'Sperre bei offenem Fall')
    checkpoint = save('#save')
    expected = deepcopy(template)
    expected['observations'][0]['plausible'] = True
    ok(checkpoint == expected, 'Zwischenstand')
    page.click('#prev')
    page.click('#unset')
    count(0)
    page.once('dialog', lambda dlg: dlg.accept())
    load(json.dumps(checkpoint))
    count(1)
    page.once('dialog', lambda dlg: dlg.dismiss())
    load(json.dumps(template))
    count(1)
    corrupt = []
    for mutate in (
        lambda t: t.update(runSha256='ANDERER-TEST'),
        lambda t: t.update(extra=1),
        lambda t: t['observations'].pop(),
        lambda t: t['observations'].reverse(),
        lambda t: t['observations'][0].update(match=1),
        lambda t: t['observations'][0].update(tick=2),
        lambda t: t['observations'][0].pop('plausible'),
        lambda t: t['observations'][0].update(extra=0),
        lambda t: t['observations'][0].update(plausible=0),
        lambda t: t['observations'][0].update(plausible='false')
    ):
        malformed = deepcopy(template)
        mutate(malformed)
        corrupt.append(json.dumps(malformed))
    raw = json.dumps(template)
    corrupt += [raw.replace('"match": 0', '"match": 0.0', 1),
                raw.replace('"match": 0', '"match": 0, "match": 0', 1),
                '[]', '{', ' '*131073]
    for i, item in enumerate(corrupt):
        load(item)
        count(1)
        ok(page.locator('#notice').get_attribute('class') == 'error', f'Fehlerfall {i+1}')
    ok(save('#save') == checkpoint, 'Fehlerhafte Datei hat Daten verändert')
    print(f'Künstliche Daten · 2 Einzelurteile · Rücknahme · Zwischenstand · Import und Abbruch · {len(corrupt)} fehlerhafte Dateien abgelehnt', flush=True)
    completed = deepcopy(template)
    for i, obs in enumerate(completed['observations']):
        obs['plausible'] = i >= 4
    page.once('dialog', lambda dlg: dlg.accept())
    load(json.dumps(completed))
    count(200)
    ok(page.locator('#result').get_attribute('class') == 'yes', 'Grenze 4')
    ok(page.locator('#open').is_disabled(), 'Alle geprüft')
    ok(save('#finish') == completed, 'Abschlussdatei')
    page.select_option('#scene', index=199)
    page.click('#no')
    ok(page.locator('#result').get_attribute('class') == 'no', 'Grenze 5')
    page.click('#unset')
    count(199)
    ok(page.locator('#finish').is_disabled(), 'Sperre nach erneuter Öffnung')
    print('Künstliche Daten · 200/200 · Exportstruktur und Dateiname · Grenzen 4 und 5 · Sperre bei 199/200 bestätigt', flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('seite', type=Path)
    parser.add_argument('--chromium', default=shutil.which('chromium'))
    parser.add_argument('--bild', type=Path)
    args = parser.parse_args()
    html = args.seite.read_text(encoding='utf-8')
    data, sample, synthetic = construction(html)
    errors = []
    requests = []
    with sync_playwright() as pw:
        browser = pw.chromium.launch(headless=True, executable_path=args.chromium,
                                     args=['--disable-background-networking', '--disable-dev-shm-usage',
                                           '--host-resolver-rules=MAP * ~NOTFOUND', '--disable-gpu'])
        try:
            for real in (False, True):
                page = browser.new_page(offline=True, accept_downloads=True)
                page.on('pageerror', lambda error: errors.append(str(error)))
                page.on('request', lambda req: requests.append(req.url))
                if real:
                    view(browser, page, html, data, args.bild)
                else:
                    controls(page, sample, synthetic)
                page.close()
        finally:
            browser.close()
    ok(not requests, 'Unerwartete externe Anfrage')
    ok(not errors, str(errors))
    print('0 externe Anfragen · 0 JavaScript-Fehler')


if __name__ == '__main__':
    main()
