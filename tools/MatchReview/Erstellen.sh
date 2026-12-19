#!/bin/bash
set -euo pipefail
if [[ $# -lt 1 || $# -gt 2 ]];then
    echo 'Aufruf mit Messordner (enthält Assets, DLLs und Bericht) und optionaler Threadzahl.' >&2
    exit 1
fi
here=$(cd "$(dirname "$0")" && pwd)
root=$(cd "$here/../.." && pwd)
series=$(cd "$1" && pwd)
export PATH="$root/.local-tools/sdk:$PATH"
if [[ ! -f "$series/Bericht/review.json" || ! -f "$series/FootballLegacy.Simulation.dll" ]]; then
    echo 'Messordner mit Simulationsdatei und Sichtvorlage erforderlich.' >&2
    exit 1
fi
mkdir -p "$root/Build"
out=$(mktemp -d "$root/Build/Sichtung-XXXXXX")
bash "$here/Daten/Wiederholen.sh" "$series" "$series/Bericht" "$out/Daten.json" "${2:-1}"
python3 -IB "$here/Daten/Pruefen.py" "$series" "$series/Bericht" "$out/Daten.json"
python3 -IB "$here/Fenster/bauen.py" "$out/Daten.json" "$out/Sichtung.html"
echo "$out/Sichtung.html"
