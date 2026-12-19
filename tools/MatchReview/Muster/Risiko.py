"""Leseprüfung und bedingte Vergleichsrechnung zu F3. Nur Python-Standardbibliothek."""
import argparse
from base64 import b64decode, b64encode
from collections import Counter, defaultdict
from decimal import Decimal
from fractions import Fraction
from hashlib import sha256
import json
from math import comb
from pathlib import Path
import re
import struct
import sys

GAMES = 132
TEAMS = 12
PATTERN = re.compile(
    r"(None|KickOff|GoalKick|ThrowIn|Corner|DirectFreeKick|IndirectFreeKick|Penalty|DropBall)"
    r"/(direkt|kurz|lang)/[012]/(schnell|mittel|langsam)/(None|Power|Placed|Curled|Header)")


def require(test, why):
    if not test:
        raise ValueError(why)


def parse(raw):
    def unique(pairs):
        data = dict(pairs)
        require(len(data) == len(pairs), "Doppelter JSON-Schlüssel.")
        return data

    def invalid(value):
        raise ValueError("Ungültige Zahl " + value)

    data = json.loads(raw, object_pairs_hook=unique, parse_float=Decimal, parse_constant=invalid)
    require(isinstance(data, dict), "JSON-Objekt erwartet.")
    return data


def cap(n):
    return 3*n // 20


def probabilities(frequencies, draws):
    """P(mindestens ein Muster über 15 %) für jede positive Stichprobengrösse."""
    counts = list(frequencies)
    require(all(type(m) is int and m > 0 for m in counts), "Ungültige Musterhäufigkeit.")
    total = sum(counts)
    by_cap = defaultdict(set)
    for n in draws:
        require(type(n) is int and 1 <= n <= total, "Ungültige Anzahl gezogener Tore.")
        by_cap[cap(n)].add(n)
    results = {}
    for limit, sizes in by_cap.items():
        # ways[j] zählt Auswahlen von j Toren, in denen kein Muster zu häufig ist.
        # Rückwärts aktualisieren, damit jede Kategorie genau einmal eingeht.
        degree = max(sizes)
        ways = [1] + [0]*degree
        available = 0
        for m in counts:
            factors = [comb(m, j) for j in range(1, min(limit, m)+1)]
            available = min(degree, available + len(factors))
            for j in range(available, 0, -1):
                ways[j] += sum(factors[k-1] * ways[j-k] for k in range(1, min(j, len(factors))+1))
        for n in sizes:
            results[n] = 1 - Fraction(ways[n], comb(total, n))
    return results


def fixture(i):
    """Paarung nach Fixture.At, unabhängig vom Mannschaftsergebnis."""
    day, k = divmod(i % 66, 6)
    h = 12 if k == 0 else 1 + (day+k) % 11
    a = 1 + (day-k) % 11
    return (a, h) if (i % GAMES >= 66) != (day % 2 == 1) else (h, a)


def digest(value):
    return isinstance(value, str) and re.fullmatch("[A-F0-9]{64}", value)


def check_experience(blob, offset):
    """V3 enthält je Spieler drei Formationszeiten und je Paar eine gemeinsame Zeit."""
    require(offset < len(blob), "Fehlende Einsatzzeiten.")
    count = blob[offset]
    offset += 1
    require(1 <= count <= 25, "Ungültige Anzahl Spieler mit Einsätzen.")
    # Je Spieler zehn Bytes, danach zwei Bytes je ungeordnetem Paar.
    require(offset + 10*count + count*(count-1) == len(blob), "Ungültige Länge der Einsatzzeiten.")
    totals = []
    previous = 0
    for _ in range(count):
        player, *minutes = struct.unpack_from("<iHHH", blob, offset)
        offset += 10
        require(player > previous and 0 < max(minutes) <= 540, "Ungültiger Spieler oder Formationszeit.")
        previous = player
        totals.append(sum(minutes))
    for i in range(1, count):
        for j in range(i):
            shared, = struct.unpack_from("<H", blob, offset)
            offset += 2
            require(shared <= min(540, totals[i], totals[j]), "Ungültige gemeinsame Einsatzzeit.")
    return offset


def state(text, club):
    require(isinstance(text, str) and 0 < len(text) <= 2304, "Fehlende oder zu lange Folgeerinnerung.")
    blob = b64decode(text, validate=True)
    require(len(blob) >= 6, "Unvollständige Erinnerung.")
    version, team, count = struct.unpack_from("<BiB", blob)
    require(version in (1, 2, 3) and team == club and count <= 22, "Ungültige Version oder Vereinszuordnung.")
    has_corner = False
    offset, previous = 6, 0
    for _ in range(count):
        require(offset + 5 <= len(blob), "Unvollständige Spielererinnerung.")
        player, flags = struct.unpack_from("<iB", blob, offset)
        offset += 5
        require(previous < player and 0 < flags < (8 if version == 1 else 16)
                and (flags & 3) != 2, "Ungültige Spielererinnerung.")
        previous = player
        for mask in (1, 4):
            if flags & mask:
                require(offset + 12 <= len(blob), "Unvollständige Koordinaten.")
                x, y, target = struct.unpack_from("<iii", blob, offset)
                require(0 <= x <= 105000 and 0 <= y <= 68000 and 0 <= target <= 68000,
                        "Ungültige Koordinaten.")
                offset += 12
        if flags & 8:
            require(offset + 4 <= len(blob), "Fehlender Empfänger der Ecke.")
            recipient, = struct.unpack_from("<i", blob, offset)
            require(recipient > 0 and recipient != player, "Ungültiger Empfänger der Ecke.")
            offset += 4
            has_corner = True
    if version == 2:
        require(has_corner, "Version 2 erfordert mindestens eine Ecke mit Empfänger.")
    if version == 3:
        offset = check_experience(blob, offset)
    require(offset == len(blob) and b64encode(blob).decode() == text, "Ungültige Kodierung.")


def check_history(game, previous, seed, home, away):
    memory = game["history"]
    fields = ("homeBefore", "awayBefore", "homeAfter", "awayAfter")
    require(isinstance(memory, dict) and all(isinstance(memory.get(k), str) for k in fields),
            "Unvollständige Erinnerung.")
    parts = ["series-v1", str(seed), str(home), str(away), game["traceHash"], game["fastTraceHash"]]
    parts.extend(memory[k] for k in fields)
    require(sha256("\n".join(parts).encode()).hexdigest().upper() == memory["digest"],
            "Falsche Prüfsumme der Erinnerung.")
    for side, team in (("home", home), ("away", away)):
        require(previous.get(team, "") == memory[side+"Before"], "Unterbrochene Erinnerung.")
        state(memory[side+"After"], team)
        previous[team] = memory[side+"After"]


def collect(run):
    games, seed = run["games"], run["seed"]
    memory = run.get("tacticalMemory", False)
    require(digest(run["buildSha256"]) and digest(run["dataSha256"]), "Fehlende Build- oder Datenkennung.")
    require(isinstance(games, list) and games and len(games) % GAMES == 0,
            "Nur vollständige Saisons zu je 132 Partien sind auswertbar.")
    require(type(seed) is int and 0 <= seed <= 2**64-len(games) and type(memory) is bool,
            "Ungültige Startwerte oder Erinnerungsart.")
    groups = defaultdict(Counter)
    for i, game in enumerate(games):
        if i % GAMES == 0:
            previous = {}
        home, away = fixture(i)
        label = f"Partie {i+1}"
        expected = dict(seed=seed+i, home=home, away=away)
        require(game["input"] == expected and all(type(v) is int for v in game["input"].values()),
                label + " hat eine falsche Paarung oder Reihenfolge.")
        require(digest(game["traceHash"]) and game["traceHash"] == game["fastTraceHash"],
                label + " hat widersprüchliche Verläufe.")
        require(("history" in game) == memory, label + " hat ein widersprüchliches Erinnerungsprotokoll.")
        if memory:
            check_history(game, previous, seed+i, home, away)
        for side, team in (("home", home), ("away", away)):
            stats = game[side]
            goals, patterns = stats["goals"], stats["patterns"]
            fast = game["fast"+side.title()]
            require(type(goals) is int and type(fast) is int and fast == goals
                    and isinstance(patterns, list) and goals == len(patterns)
                    and all(isinstance(p, str) and PATTERN.fullmatch(p) for p in patterns),
                    label + " hat unvollständige Tore oder Muster.")
            groups[i//GAMES+1, team].update(patterns)
    return groups


def checked(groups, report):
    rows = report["criteria"]
    require(isinstance(rows, list), "Fehlende Kriterien.")
    checks = {row["key"]: row for row in rows}
    require(len(rows) == len(checks), "Doppeltes Kriterium.")
    require({"games", "patterns"} <= checks.keys(), "Fehlendes Kriterium.")
    seasons = len(groups)//TEAMS
    n_games = seasons*GAMES
    games = checks["games"]
    require(type(games["actual"]) is int and games["actual"] == n_games and games["min"] == 10000
            and games["max"] is None and games["complete"] is True and games["passed"] is (n_games >= 10000),
            "Widerspruch in der Partienzahl.")
    worst, worst_text = None, ""
    failed = missing = low = 0
    for (season, team), counts in groups.items():
        n = sum(counts.values())
        if not n:
            missing += 1
            continue
        pattern, top = counts.most_common(1)[0]
        failed += top > cap(n)
        low += n < 7
        share = Fraction(100*top, n)
        if worst is None or share > worst:
            worst = share
            worst_text = f" Maximum in Saison {season} bei Team {team} ({top} von {n}, {pattern})."
    detail = (f"{seasons} volle Saisons, 0 Restspiele. In {failed} Fällen lag ein Team über 15 %, "
              f"in {low} Fällen erzielte es 1–6 Tore, in {missing} Fällen kein Tor.{worst_text}")
    row = checks["patterns"]
    complete = failed > 0 or missing == 0
    require(row["min"] == 0 and type(row["min"]) is int and row["max"] == 15
            and row["complete"] is complete and row["passed"] is (complete and failed == 0)
            and row["detail"] == detail, "F3-Abweichung zwischen Laborbericht und Nachzählung.")
    actual = row["actual"]
    # .NET decimal rundet die Darstellung des Maximums. Die Entscheidung oben ist ganzzahlig.
    require((worst is None and actual is None) or
            (worst is not None and type(actual) in (int, Decimal)
             and abs(Fraction(actual)-worst) <= Fraction(1, 10**26)),
            "Falscher F3-Höchstwert.")
    return failed, missing, low, worst


def decimal(value, places=2):
    return f"{float(value):.{places}f}".replace(".", ",")


def finishing_limit(counts):
    """Rest über dem Limit bei beliebiger Verteilung der drei Fussabschlüsse."""
    if not counts:
        return None
    limit = cap(sum(counts.values()))
    feet = Counter()
    fixed = Counter()
    for pattern, number in counts.items():
        build, finish = pattern.rsplit("/", 1)
        if finish in ("Header", "None"):
            fixed[finish] += max(0, number - limit)
        else:
            feet[build] += number
    return sum(max(0, n - 3*limit) for n in feet.values()), fixed["Header"], fixed["None"]


def diagnose(raw, report_bytes):
    report = parse(report_bytes)
    key = sha256(raw).hexdigest().upper()
    require(report["runSha256"] == key, "Lauf und Bericht gehören nicht zusammen.")
    run = parse(raw)
    groups = collect(run)
    failed, missing, low, worst = checked(groups, report)
    pooled = defaultdict(Counter)
    sizes = defaultdict(Counter)
    for (_, club), counts in groups.items():
        pooled[club].update(counts)
        if counts:
            sizes[club][sum(counts.values())] += 1
    actual, means, totals = Counter(), Counter(), Counter()
    for club, amounts in sizes.items():
        estimates = probabilities(pooled[club].values(), amounts)
        for n, frequency in amounts.items():
            totals[cap(n)] += frequency
            means[cap(n)] += frequency*estimates[n]
    for counts in groups.values():
        if counts:
            limit = cap(sum(counts.values()))
            actual[limit] += max(counts.values()) > limit
    limits = [finishing_limit(g) for g in groups.values() if g]
    forced = sum(any(row) for row in limits)
    excess = sum(sum(row) for row in limits)
    sample = len(groups)-missing
    seasons = len(groups)//TEAMS
    season_label = "1 vollständige Saison" if seasons == 1 else f"{seasons} vollständige Saisons"
    top = "undefiniert" if worst is None else decimal(worst)+" %"
    lines = [
        "# F3 · Häufungen bei kleinen Torzahlen", "",
        "## Nachzählung der beobachteten Spiele", "",
        f"- Lauf `{key}`", f"- Simulation `{run['buildSha256']}`",
        f"- Spieldaten `{run['dataSha256']}`", "",
        f"Startwert {run['seed']} · {len(run['games'])} Partien · {season_label}", "",
        "| Beobachtung | Anzahl oder Anteil |", "| --- | ---: |",
        f"| Mannschaftssaisons | {len(groups)} |",
        f"| Tore | {sum(sum(t.values()) for t in pooled.values())} |",
        f"| Ohne Tore und damit undefiniert | {missing} |",
        f"| Mit 1–6 Toren | {low} |",
        f"| Über 15 % bei bestimmbarer Quote | {failed} von {sample} |",
        f"| Höchster beobachteter Anteil | {top} |", "",
        "F3 wertet jede Mannschaft pro Saison aus. Genau 15 % sind zulässig. Bei 1–6 Toren "
        "überschreitet schon ein einziges Tor je Muster die Grenze. Bei null Toren bleibt der "
        "Anteil undefiniert. Diese Fälle stehen separat und zählen nicht als bestanden.", "",
        "## Grenzen der Schusswahl", "",
        "| Bei gleicher Torzahl und gleichem Aufbau | Anzahl |", "| --- | ---: |",
        f"| Unvermeidbare Überschreitungen bei festem Aufbau | {forced} von {sample} |",
        f"| Mindestens verbleibende Tore über dem Limit | {excess} |",
        f"| Davon Fussabschlüsse | {sum(r[0] for r in limits)} |",
        f"| Davon Kopfbälle | {sum(r[1] for r in limits)} |",
        f"| Davon Tore ohne zugeordneten Schuss | {sum(r[2] for r in limits)} |", "",
        "Diese Rechnung hält Standardart, Passgruppe, Startzone, Tempo und Torzahl fest. "
        "Für jedes so bestimmte Muster bleiben bei einer Grenze von k Toren je Schussart "
        "höchstens 3k Plätze für Vollspann, Innenseite und Schlenzer zusammen. "
        "Kopfbälle und Tore ohne zugeordneten Schuss behalten ihre Zuordnung und jeweils "
        "ein eigenes Limit von k. Gezählt wird pro Mannschaft und Saison. Eine Mannschaftssaison "
        "mit mehreren Ursachen zählt einmal, die überzähligen Tore werden getrennt addiert.", "",
        "Das ist eine rechnerische Untergrenze für die vorliegenden Verläufe. "
        "Die tatsächliche Wahl ist durch Technik, Raum und Stellung beschränkt. "
        "Andere Entscheidungen können auch die Torzahl und die späteren Angriffe ändern. "
        "Die Auswertung ändert weder die Simulation noch die Wertung.", "",
        "## Bedingter Vergleich", "",
        "Für jeden Verein bleiben alle beobachteten Musterhäufigkeiten und jede Saisontorzahl fest. "
        "Das Modell verteilt die Tore desselben Vereins ohne Zurücklegen auf seine Saisons. "
        "Die letzte Spalte zeigt die erwartete Anzahl der Mannschaftssaisons über 15 %.", "",
        "| Saisontore | Höchstens je Muster | Fälle | Beobachtet über 15 % | Erwartet im Modell |",
        "| ---: | ---: | ---: | ---: | ---: |"]
    for limit in sorted(totals):
        first = max(1, (20*limit+2)//3)
        last = (20*(limit+1)-1)//3
        lines.append(f"| {first}–{last} | {limit} | {totals[limit]} | {actual[limit]} | {decimal(means[limit], 5)} |")
    lines.append(f"| Gesamt | | {sample} | {failed} | {decimal(sum(means.values()), 5)} |")
    if seasons == 1:
        lines.extend(["", "Bei nur einer Saison je Verein ist die Verteilung fest. "
                      "Der Modellvergleich erlaubt hier keine zusätzliche Aussage."])
    lines.extend(["", "## Aussagegrenzen", "",
                  "Für n Tore zählt die Rechnung alle Auswahlen, bei denen kein Muster häufiger als "
                  "⌊3n/20⌋ vorkommt. Für ein Muster mit m Toren gibt es für j gezogene Tore "
                  "genau C(m,j) Möglichkeiten. Die Summe der Produkte für insgesamt n gezogene Tore "
                  "geteilt durch C(N,n) ergibt die Wahrscheinlichkeit, die Grenze einzuhalten. "
                  "N ist die Gesamtzahl der Tore dieses Vereins. Die Gegenwahrscheinlichkeiten werden "
                  "exakt addiert. Nur die Anzeige ist gerundet.", "",
                  "Die angenommene Austauschbarkeit lässt Gegner, Heimrecht, zeitliche Reihenfolge, "
                  "gemeinsame Aktionen und taktische Erinnerung ausser Betracht. Der Abstand zum "
                  "Erwartungswert liefert weder einen Signifikanztest noch eine Prognose für andere Builds. "
                  "Die Diagnose prüft die F3-Eingaben und ihre Übereinstimmung mit dem Bericht. "
                  "Sie wiederholt keine Simulation, bestätigt keine weiteren Kriterien und erteilt keine Freigabe."])
    return "\n".join(lines)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("Laufordner", type=Path)
    folder = parser.parse_args().Laufordner
    try:
        print(diagnose((folder/"run.json").read_bytes(), (folder/"report.json").read_bytes()))
    except (OSError, ValueError, TypeError, KeyError, struct.error, ArithmeticError, RecursionError) as error:
        print(f"Keine Auswertung. {error}", file=sys.stderr)
        return 2
    return 0


if __name__ == "__main__":
    sys.exit(main())
