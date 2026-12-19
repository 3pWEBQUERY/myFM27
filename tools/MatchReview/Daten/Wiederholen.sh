#!/bin/bash
set -euo pipefail
if [[ $# -lt 3 || $# -gt 4 ]]; then
  echo 'Aufruf mit Messordner, Berichtsordner, neuer JSON-Datei und optional der Anzahl paralleler Aufträge.' >&2
  exit 1
fi
base=$(cd "$(dirname "$0")" && pwd)
messung=$(cd "$1" && pwd)
build=$(mktemp -d "$(dirname "$3")/Lauf-XXXXXX")
cp "$base/Sichtung.csproj" "$base/Program.cs" "$build/"
dotnet build "$build/Sichtung.csproj" -p:Quelle="$messung" -c Release -p:NuGetAudit=false -o "$build/Labor"
for dll in FootballLegacy.Simulation.dll FootballLegacy.MatchLab.dll; do
  cmp "$messung/$dll" "$build/Labor/$dll"
done
dotnet "$build/Labor/FootballLegacy.MatchReview.dll" "$messung" "$2" "$3" "${4:-1}"
