"""Ausführen mit python3 -IB TestRisiko.py. Ausschliesslich synthetische Daten."""
from base64 import b64encode
from collections import Counter
import struct
from fractions import Fraction
from hashlib import sha256
from itertools import combinations
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import Risiko as risk

PAT = "None/direkt/1/schnell/Placed"


def sample():
    games = []
    for i in range(132):
        home, away = risk.fixture(i)
        side = dict(goals=1, patterns=[PAT])
        games.append(dict(input=dict(seed=42+i, home=home, away=away),
                          home=side.copy(), away=side.copy(), fastHome=1, fastAway=1,
                          traceHash="C"*64, fastTraceHash="C"*64))
    run = dict(seed=42, buildSha256="A"*64, dataSha256="B"*64, games=games)
    text = ("1 volle Saisons, 0 Restspiele. In 12 Fällen lag ein Team über 15 %, "
            "in 0 Fällen erzielte es 1–6 Tore, in 0 Fällen kein Tor. "
            f"Maximum in Saison 1 bei Team 12 (22 von 22, {PAT}).")
    report = dict(criteria=[
        dict(key="games", actual=132, min=10000, max=None, complete=True, passed=False),
        dict(key="patterns", actual=100, min=0, max=15, detail=text, complete=True, passed=False)])
    return run, report


def check(run, report):
    raw = json.dumps(run).encode()
    report.setdefault("runSha256", sha256(raw).hexdigest().upper())
    return risk.diagnose(raw, json.dumps(report).encode())


def history_text(version, players, club=4, extra=b""):
    data = bytearray(struct.pack("<BiB", version, club, len(players)))
    for player, flags, target in players:
        data.extend(struct.pack("<iB", player, flags))
        for mask in (1, 4):
            if flags & mask:
                data.extend(struct.pack("<iii", 104999, 67777, 32000))
        if target is not None:
            data.extend(struct.pack("<i", target))
    return b64encode(data + extra).decode()


def experience(roster, pairs=()):
    data = bytearray([len(roster)])
    for row in roster:
        data.extend(struct.pack("<iHHH", *row))
    for minutes in pairs:
        data.extend(struct.pack("<H", minutes))
    return data


class Memory(unittest.TestCase):
    def test_known_flags(self):
        for flag in (1, 3, 4, 5, 7):
            risk.state(history_text(1, [(3, flag, None)]), 4)
        for flag in (8, 9, 11, 12, 13, 15):
            with self.subTest(flag=flag):
                risk.state(history_text(2, [(3, flag, 900001)]), 4)

    def test_mixed_targets(self):
        risk.state(history_text(2, [(3, 4, None), (9, 8, 12), (12, 15, 9), (13, 1, None)]), 4)
        largest = history_text(2, [(i, 15, 2147483647) for i in range(1, 23)])
        risk.state(largest, 4)
        with self.assertRaises(ValueError):
            risk.state(largest + "A"*52, 4)

    def test_corner_requires_supported_version_and_valid_target(self):
        for version, entries in [(2, []), (2, [(3, 7, None)]), (3, [(3, 8, 9)]),
                                 (1, [(3, 8, 9)]), (1, [(3, 15, 9)]), (1, [(3, 1, 9)]),
                                 (2, [(3, 8, 3)]), (2, [(3, 12, 0)]), (2, [(3, 15, -1)]),
                                 (2, [(3, 8, None)]), (2, [(3, 10, 9)]), (2, [(3, 14, 9)]),
                                 (2, [(3, 24, 9)]), (2, [(3, 0, None), (9, 8, 3)])]:
            with self.subTest(version=version, entries=entries), self.assertRaises(ValueError):
                risk.state(history_text(version, entries), 4)


class Partnerships(unittest.TestCase):
    def test_formation_minutes_do_not_require_a_contact_or_corner(self):
        data = experience([(1, 0, 0, 1)])
        for players in ([], [(9, 4, None)], [(9, 8, 12)], [(9, 15, 12)]):
            with self.subTest(players=players):
                risk.state(history_text(3, players, extra=data), 4)

    def test_full_roster_and_all_pairs(self):
        players = [(i, 15, 2147483647) for i in range(1, 23)]
        data = experience([(i, 540, 540, 540) for i in range(1, 26)], [540]*300)
        encoded = history_text(3, players, extra=data)
        self.assertTrue(1024 < len(encoded) <= 2304)
        risk.state(encoded, 4)

    def test_pair_minutes_have_two_individual_limits_and_one_shared_limit(self):
        # Reihenfolge der Dreiecksmatrix für vier Spieler
        # 2/1, 3/1, 3/2, 4/1, 4/2, 4/3.
        roster = [(1, 540, 3, 8), (2, 9, 20, 60), (3, 300, 340, 0), (4, 0, 1, 0)]
        limits = [89, 540, 89, 1, 1, 1]
        for values in (limits, [0]*6):
            risk.state(history_text(3, [], extra=experience(roster, values)), 4)
        for i in range(6):
            invalid = limits.copy()
            invalid[i] += 1
            with self.subTest(pair=i), self.assertRaises(ValueError):
                risk.state(history_text(3, [], extra=experience(roster, invalid)), 4)

    def test_canonical_roster(self):
        for ids in ([], [0], [-1], [7, 7], [8, 7], list(range(1, 27))):
            data = experience([(i, 1, 0, 0) for i in ids], [0]*(len(ids)*(len(ids)-1)//2))
            with self.subTest(ids=ids), self.assertRaises(ValueError):
                risk.state(history_text(3, [], extra=data), 4)

    def test_formation_bounds_are_independent(self):
        for minutes in ((0, 0, 0), (541, 1, 2), (13, 541, 0), (1, 2, 541), (65535, 0, 0)):
            with self.subTest(minutes=minutes), self.assertRaises(ValueError):
                risk.state(history_text(3, [], extra=experience([(7, *minutes)])), 4)

    def test_exact_block_size_and_version(self):
        data = experience([(2, 40, 0, 1), (3, 10, 5, 6)], [9])
        for length in range(len(data)):
            with self.subTest(length=length), self.assertRaises(ValueError):
                risk.state(history_text(3, [], extra=data[:length]), 4)
        for version in (1, 2, 3, 4):
            with self.subTest(version=version), self.assertRaises(ValueError):
                risk.state(history_text(version, [(3, 8, 9)], extra=data+b"x"), 4)
        for version in (1, 2, 4):
            with self.subTest(version=version), self.assertRaises(ValueError):
                risk.state(history_text(version, [(3, 8, 9)] if version == 2 else [], extra=data), 4)

    def test_contact_rules_remain_in_force(self):
        for contacts in ([(1, 8, 1)], [(1, 10, 2)], [(1, 16, None)],
                         [(i, 4, None) for i in range(1, 24)]):
            with self.subTest(contacts=contacts), self.assertRaises(ValueError):
                risk.state(history_text(3, contacts, extra=experience([(1, 1, 0, 0)])), 4)


class Enumeration(unittest.TestCase):
    def test_small_population(self):
        for population in ("aaabbcdefgh", "abcdefghi", "aabbbcc", "aaaaaaa"):
            sizes = range(1, len(population)+1)
            expected = risk.probabilities(Counter(population).values(), sizes)
            for n in sizes:
                # Gleichnamige Tore bleiben durch ihren Index unterscheidbar.
                outcomes = [100*max(Counter(sample).values()) > 15*n
                            for sample in combinations(population, n)]
                self.assertEqual(expected[n], Fraction(sum(outcomes), len(outcomes)))
        self.assertEqual(risk.probabilities([2]+[1]*7, [7])[7], Fraction(7, 12))

    def test_exact_threshold(self):
        self.assertEqual(risk.probabilities([3]+[1]*17, [20])[20], 0)
        self.assertEqual(risk.probabilities([4]+[1]*16, [20])[20], 1)
        self.assertEqual(risk.probabilities([1]*7, [6, 7]), {6: 1, 7: 0})

    def test_invalid_draw(self):
        for freq, n in [([4], 0), ([4], -1), ([4], 5), ([0, 4], 1), ([True], 1)]:
            with self.subTest(freq=freq, n=n), self.assertRaises(ValueError):
                risk.probabilities(freq, [n])


class Source(unittest.TestCase):
    def test_schedule(self):
        pairs = [risk.fixture(i) for i in range(132)]
        self.assertEqual(set(pairs), {(h, a) for h in range(1, 13)
                                      for a in range(1, 13) if h != a})
        self.assertEqual(pairs[:6], [(12, 1), (2, 11), (3, 10), (4, 9), (5, 8), (6, 7)])
        self.assertEqual(pairs[66:], [(a, h) for h, a in pairs[:66]])

    def test_one_season(self):
        text = check(*sample())
        self.assertIn("12 von 12", text)
        self.assertIn("keine zusätzliche Aussage", text)

    def test_undefined(self):
        run, report = sample()
        for game in run["games"]:
            game.update(home=dict(goals=0, patterns=[]), away=dict(goals=0, patterns=[]),
                        fastHome=0, fastAway=0)
        row = report["criteria"][1]
        row.update(actual=None, complete=False,
                   detail="1 volle Saisons, 0 Restspiele. In 0 Fällen lag ein Team über 15 %, "
                          "in 0 Fällen erzielte es 1–6 Tore, in 12 Fällen kein Tor.")
        self.assertIn("Ohne Tore und damit undefiniert | 12", check(run, report))

    def test_reject_broken_inputs(self):
        for change in [lambda g: g.pop(), lambda g: g.clear(),
                       lambda g: g[0]["input"].update(home=1),
                       lambda g: g[12]["input"].update(seed=13),
                       lambda g: g[1]["home"].update(goals=True),
                       lambda g: g[0]["away"].update(patterns=[]),
                       lambda g: g[2]["home"].update(patterns=[PAT+" "]),
                       lambda g: g[3].update(fastAway=0),
                       lambda g: g[4].update(fastTraceHash="D"*64),
                       lambda g: g[5].update(history={})]:
            run, report = sample()
            change(run["games"])
            with self.assertRaises(ValueError):
                check(run, report)

    def test_reject_reports(self):
        for change in [lambda r: r.update(runSha256="C"*64),
                       lambda r: r["criteria"].append(r["criteria"][1]),
                       lambda r: r["criteria"].pop(),
                       lambda r: r["criteria"][0].update(actual=133),
                       lambda r: r["criteria"][1].update(max=16),
                       lambda r: r["criteria"][1].update(passed=True),
                       lambda r: r["criteria"][1].update(actual=99),
                       lambda r: r["criteria"][1].update(detail="")]:
            run, report = sample()
            change(report)
            with self.assertRaises(ValueError):
                check(run, report)

    def test_history(self):
        def chain(broken, joint=False):
            run, report = sample()
            run["tacticalMemory"] = True
            before = {}
            for game in run["games"]:
                ip = game["input"]
                h, a = ip["home"], ip["away"]
                words = {}
                for side, club in (("home", h), ("away", a)):
                    state = (history_text(1, [], club) if (ip["seed"] // 6) % 2
                             else history_text(2, [(3, 8, 9)], club))
                    if joint:
                        state = history_text(3, [], club, experience([(1, 1, 0, 0), (2, 1, 0, 0)], [1]))
                    words[side+"Before"] = before.get(club, "")
                    words[side+"After"] = state
                    before[club] = state
                if broken and ip["seed"] == 48:
                    words["homeBefore"] = ""
                seq = ["series-v1", str(ip["seed"]), str(h), str(a), "C"*64, "C"*64,
                       words["homeBefore"], words["awayBefore"], words["homeAfter"], words["awayAfter"]]
                words["digest"] = sha256("\n".join(seq).encode()).hexdigest().upper()
                game["history"] = words
            return check(run, report)
        self.assertIn("12 von 12", chain(False, joint=True))
        self.assertIn("12 von 12", chain(False))
        with self.assertRaisesRegex(ValueError, "Unterbrochene Erinnerung"):
            chain(True)

    def test_invalid_json(self):
        for raw in [b'{"x":1,"x":2}', b'{"x":NaN}', b'{"x":Infinity}', b'[]']:
            with self.assertRaises(ValueError):
                risk.parse(raw)


class FinishingLimits(unittest.TestCase):
    def test_empty_season_is_undefined(self):
        self.assertIsNone(risk.finishing_limit(Counter()))

    def test_one_to_six_cannot_fit_even_one_kind(self):
        for n in range(1, 7):
            self.assertEqual(risk.finishing_limit(Counter({PAT:n})), (n, 0, 0))

    def test_exact_limit_and_one_more_for_shared_build_up(self):
        # Bei zwanzig Toren sind drei je Schussart und neun pro Aufbau möglich.
        counts = Counter({PAT:4, PAT.replace("Placed", "Power"):3,
                          PAT.replace("Placed", "Curled"):2, PAT.replace("/1/", "/0/"):6,
                          PAT.replace("/1/", "/2/"):5})
        self.assertEqual(risk.finishing_limit(counts), (0, 0, 0))
        counts[PAT] += 1
        self.assertEqual(risk.finishing_limit(counts), (1, 0, 0))

    def test_headers_and_other_goals_never_fill_free_foot_slots(self):
        counts = Counter({PAT:4, PAT.replace("Placed", "Header"):3,
                          PAT.replace("Placed", "None"):2})
        self.assertEqual(risk.finishing_limit(counts), (1, 2, 1))

    def test_start_zone_tempo_pass_count_and_restart_stay_separate(self):
        self.assertEqual(risk.finishing_limit(Counter({
            PAT:3, PAT.replace("/1/", "/0/"):2, PAT.replace("schnell", "mittel"):2,
            PAT.replace("direkt", "kurz"):2, PAT.replace("None", "Penalty"):2})), (0, 0, 0))

    def test_minimum_matches_every_split_of_the_three_foot_shots(self):
        for total in range(1, 41):
            allowed = 3 * total // 20
            for fixed in (0, total // 2, total):
                foot = total - fixed
                counts = Counter({PAT:foot, PAT.replace("Placed", "Header"):fixed})
                minimum = min(sum(max(0, n - allowed) for n in (i, j, foot-i-j))
                              for i in range(foot+1) for j in range(foot-i+1))
                self.assertEqual(risk.finishing_limit(counts), (minimum, max(0, fixed-allowed), 0))

    def test_summary_keeps_the_original_failing_seasons(self):
        text=check(*sample())
        self.assertIn("Über 15 % bei bestimmbarer Quote | 12 von 12", text)
        self.assertIn("Unvermeidbare Überschreitungen bei festem Aufbau | 12 von 12", text)
        self.assertIn("Mindestens verbleibende Tore über dem Limit | 156", text)


if __name__ == "__main__":
    unittest.main(verbosity=2)
