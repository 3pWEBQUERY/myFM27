#!/bin/bash
set -euo pipefail
if [[ $# -ne 2 ]]; then
    echo 'Aufruf mit Messordner und der vollständig ausgefüllten review.json.' >&2
    exit 1
fi
root=$(cd "$(dirname "$0")/../.." && pwd)
series=$(cd "$1" && pwd)
export PATH="$root/.local-tools/sdk:$PATH"
if [[ ! -f "$series/Bericht/run.json" || ! -f "$series/FootballLegacy.Simulation.dll" ||
      ! -f "$series/FootballLegacy.MatchLab.dll" || ! -f "$2" ]]; then
    echo 'Messordner oder Sichtprüfung unvollständig.' >&2
    exit 1
fi
mkdir -p "$root/Build"
out=$(mktemp -d "$root/Build/Urteil-XXXXXX")
cp "$series/Bericht/run.json" "$out/"
if [[ -f "$series/Bericht/evidence.json" ]]; then cp "$series/Bericht/evidence.json" "$out/"; fi
cp "$2" "$out/review.json"
# Das Labor kontrolliert Laufkennung, Build, Spieldaten und die 200 Positionen.
cd "$series"
code=0
dotnet FootballLegacy.MatchLab.dll review "$out" || code=$?
if [[ "$code" = 0 || "$code" = 2 ]];then
    echo "Sichtprüfung übernommen. Ergebnis in $out/report.md"
    if [[ "$code" = 2 ]];then echo 'Der Build bleibt gesperrt.';fi
else
    echo 'Import abgebrochen. Bitte eine vollständige Sichtprüfung mit 200 Einzelurteilen für genau diesen Lauf verwenden.' >&2
fi
exit "$code"
