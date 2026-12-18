#!/bin/bash
# QS-03 prüfen, ohne eine vollständige Abnahmeserie oder launchd zu starten.
set -euo pipefail
cd "$(dirname "$0")/.."

plan=$(bash scripts/nachtlauf.sh --plan)
[[ "$plan" == $'run Bericht 42 10032 100 4\nexperiments Bericht 100 4\nreport Bericht' ]]
echo 'Prüfplan · 10 032 Partien ab 42, 100 Wiederholungen, 4 Threads'

result=0
bash scripts/nachtlauf.sh --diagnose 10032 2>/dev/null || result=$?
[[ "$result" == 1 ]]

mkdir -p Build/Nachtlauf
project=$(mktemp -d "$PWD/Build/Nachtlauf/Test & Vorlage-XXXXXX")
mkdir "$project/scripts"
cp scripts/nachtlauf.sh "$project/scripts/"
plist=$(bash "$project/scripts/nachtlauf.sh" --plist)
[[ "$plist" == "$project"/Build/Nachtlauf/*.plist && -s "$plist" ]]
if [[ $(uname -s) == Darwin ]]; then
    plutil -lint "$plist"
    [[ $(plutil -extract ProgramArguments.1 raw -o - "$plist") == "$project/scripts/nachtlauf.sh" ]]
    [[ $(plutil -extract StartCalendarInterval.Hour raw -o - "$plist") == 3 ]]
    [[ $(plutil -extract StartCalendarInterval.Minute raw -o - "$plist") == 30 ]]
else
    python3 -B - "$plist" "$project" <<'PY'
import plistlib, sys
with open(sys.argv[1], 'rb') as file:
    job = plistlib.load(file)
assert job["ProgramArguments"] == ["/bin/bash", sys.argv[2] + "/scripts/nachtlauf.sh"]
assert job["StartCalendarInterval"] == {"Hour": 3, "Minute": 30}
assert not job.get("RunAtLoad") and not job.get("KeepAlive")
PY
fi
echo 'Zeitplan · gültige Vorlage für 03.30 Uhr ohne Start bei der Anmeldung'

result=0
output=$(bash "$project/scripts/nachtlauf.sh" --diagnose) || result=$?
[[ "$result" == 1 && "$output" == *abgebrochen* ]]
echo 'Fehlende Eingaben · Abbruch mit Exit 1'

result=0
output=$(bash scripts/nachtlauf.sh --diagnose) || result=$?
printf '%s\n' "$output"
[[ "$result" == 2 ]]
run=$(printf '%s\n' "$output" | head -1)
[[ "$run" == "$PWD"/Build/Nachtlauf/Diagnose-* ]]
cd "$run"
grep -q 'gesperrt' status.txt
shasum -a 256 -c eingaben.sha256 > /dev/null
shasum -a 256 -c messung.sha256 > /dev/null
grep -q '1 Ligapartien je Modus' Bericht/report.md
grep -q 'Keine Beobachtungen erfasst' Bericht/report.md
grep -q '0/27 Taktiken' Bericht/report.md
grep -q '51/51 Messreihen' Bericht/report.md
grep -q '9/9 Messreihen' Bericht/report.md
grep -q '"passed": false' Bericht/report.json
[[ $(grep -c '"plausible": null' Bericht/review.json) == 200 ]]
echo 'Diagnose · Prüfsummen gültig, Wirkungstests vorhanden, 200 Sichtproben offen, Exit 2'
