#!/usr/bin/env python3
"""Erzeugt die E1-Sperrliste aus festgelegten CC0-Daten. Siehe docs/NAMEN.md."""

import argparse
import hashlib
import re
import unicodedata
import urllib.request
from collections import defaultdict
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
CACHE = ROOT / ".local-tools" / "exclusions"
CURATED = ROOT / "docs" / "data" / "curated.sha256"
CURATED_SHA256 = "d26a41dae4037cda4d2daab040f962f01c8b72fb2bad817f6768a061d1b0313d"
OUTPUT = ROOT / "Assets" / "StreamingAssets" / "FootballLegacy" / "Excluded.txt"
REVISIONS = {
    "clubs": "ae3800227c449447b3a337fc0aac79a8f02f4c8b",
    "players": "125d20f7cc06cac7e758b40df535a7695632680a",
    "leagues": "500b3eb4958e57849f93f816261149e0286e25c4",
}
SOURCE_SHA256 = "fdef57c1b51d206f460566acf225a274b5aa83e78eb91a632a8ea3105677de47"
COUNTRIES = {
    "austria": "at", "england": "eng", "france": "fr", "germany": "de",
    "italy": "it", "netherlands": "nl", "spain": "es", "switzerland": "ch",
}


def sources():
    for country, code in COUNTRIES.items():
        for repo, kind in (("clubs", "clubs"), ("clubs", "stadiums"), ("players", "players")):
            yield repo, f"{country}/{code}.{kind}.txt"
        if code in ("at", "eng", "de"):
            yield "leagues", f"{country}/{code}.leagues.txt"
    yield "leagues", "leagues.txt"


def load(source):
    repo, path = source
    revision = REVISIONS[repo]
    target = CACHE / repo / revision / path
    if not target.exists():
        target.parent.mkdir(parents=True, exist_ok=True)
        url = f"https://raw.githubusercontent.com/openfootball/{repo}/{revision}/europe/{path}"
        with urllib.request.urlopen(url, timeout=30) as response:
            data = response.read()
        target.write_bytes(data)
    return target.read_bytes()


def fingerprint(name):
    # NameBlocklist.Fingerprint arbeitet auf einzelnen UTF-16-Zeichen.
    normalized = []
    for char in unicodedata.normalize("NFD", name):
        if ord(char) > 0xFFFF or not (char.isalpha() or char.isdecimal()):
            continue
        if char in "\u00df\u1e9e":
            normalized.append("SS")
        else:
            upper = char.upper()
            normalized.append(upper if len(upper) == 1 and char != "\u0131" else char)
    if not normalized:
        raise ValueError("Name ohne Buchstaben oder Ziffern.")
    return hashlib.sha256("".join(normalized).encode("utf-8")).hexdigest().upper()


def curated_entries():
    data = CURATED.read_bytes()
    if hashlib.sha256(data).hexdigest() != CURATED_SHA256:
        raise SystemExit("Prüfsumme der kuratierten Ergänzung weicht ab.")
    lines = data.decode("ascii").splitlines()
    if (not lines or lines != sorted(set(lines))
            or not all(re.fullmatch(r"[0-9A-F]{64}", line) for line in lines)):
        raise SystemExit("Die Ergänzung muss sortierte, eindeutige SHA-256-Einträge enthalten.")
    return set(lines)


def entries(kind, data):
    for raw in data.decode("utf-8-sig").splitlines():
        line = raw.partition("#")[0].strip()
        if line == "__END__":
            break
        if not line or line.startswith("=") or "//" in line:
            continue
        if line.startswith("|"):
            names = line[1:].split("|")
        elif kind == "leagues":
            # Wettbewerbsschlüssel, optionaler Zeitraum, Bezeichnung und Umbenennung.
            title = line.split(maxsplit=1)[1].split(",")[0]
            names = re.sub(r"^[-/0-9]{4,}\s+", "", title).split("=>")
        else:
            title, *metadata = line.split(",")
            names = re.sub(r"^ii\)\s*", "", title).split("|")
            if kind == "clubs":
                for field in metadata:
                    if field.strip().startswith("@"):
                        yield "stadiums", field.strip()[1:].strip()
        for value in names:
            # Sprachmarkierungen, Betriebsjahre und versehentlich angehängte Kapazität.
            name = re.sub(r"\s*(?:\[[a-z]{2}\]|\([0-9-]+\)|\d{1,3}_\d{3})\s*", " ", value).strip()
            if name:
                yield kind, name
                for sponsor in re.findall(r"\$+([^$]+)\$+", name):
                    yield "sponsors", sponsor


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="Ausgabe nur vergleichen")
    args = parser.parse_args()
    curated = curated_entries()
    files = sorted(sources())
    with ThreadPoolExecutor(max_workers=4) as pool:
        payloads = list(pool.map(load, files))
    digest = hashlib.sha256(b"".join(hashlib.sha256(b).digest() for b in payloads))
    if digest.hexdigest() != SOURCE_SHA256:
        raise SystemExit("Prüfsumme der Quellen weicht ab. Die Sperrliste bleibt unverändert.")

    hashes = defaultdict(set)
    for (_, path), data in zip(files, payloads):
        kind = path.split(".")[-2]
        for group, name in entries(kind, data):
            hashes[group].add(fingerprint(name))
    if any(curated.intersection(values) for values in hashes.values()):
        raise SystemExit("Die kuratierte Ergänzung überschneidet sich mit dem Grundbestand.")
    hashes["curated"] = curated
    for local in sorted((CACHE / "local").glob("*.txt")):
        for number, name in enumerate(local.read_text(encoding="utf-8-sig").splitlines(), 1):
            if name.strip() and not name.lstrip().startswith("#"):
                try:
                    hashes["local"].add(fingerprint(name))
                except ValueError as exc:
                    raise SystemExit(f"Ungültiger Eintrag in {local.name}, Zeile {number}.") from exc

    all_hashes = sorted(set().union(*hashes.values()))
    output = "".join(item + "\n" for item in all_hashes).encode("ascii")
    for group, values in sorted(hashes.items()):
        print(f"{group} {len(values)}")
    if args.check:
        if not OUTPUT.is_file() or OUTPUT.read_bytes() != output:
            raise SystemExit("Die Sperrliste fehlt oder weicht von den Quelldaten ab.")
    else:
        OUTPUT.parent.mkdir(parents=True, exist_ok=True)
        temp = OUTPUT.with_suffix(".tmp")
        temp.write_bytes(output)
        temp.replace(OUTPUT)
    print(f"{len(all_hashes)} eindeutige Einträge, SHA-256 {hashlib.sha256(output).hexdigest()}")


if __name__ == "__main__":
    main()
