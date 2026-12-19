#!/bin/bash
# Labor der Match-Engine (ME-80 bis ME-83). Baut das Labor und führt einen Befehl aus.
#
#   bash scripts/lab.sh hilfe                  Alle Befehle und Optionen
#   bash scripts/lab.sh pruefsummen            Gerätevergleich: 200 Partien gegen die mitgelieferte Referenz (QS-02, V33)
#   bash scripts/lab.sh masse                  Massensimulation einer Laborsaison mit Bericht gegen die Zielwerte
#   bash scripts/lab.sh szenen                 Die 30 Szenen mit je 2000 Läufen
#   bash scripts/lab.sh debugger --ziel Build/debugger.html --szene 9
#
# Verwendet dasselbe .NET SDK und denselben Paketordner wie scripts/test.sh. Lädt nichts herunter.
set -euo pipefail
cd "$(dirname "$0")/.."
tools="$PWD/.local-tools"
export DOTNET_CLI_HOME="$tools/home" TMPDIR="$tools/tmp"
export NUGET_PACKAGES="$tools/nuget" NUGET_HTTP_CACHE_PATH="$tools/nugetCache"
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1 DOTNET_NOLOGO=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
mkdir -p "$DOTNET_CLI_HOME" "$TMPDIR"

if [[ -x "$tools/sdk/dotnet" ]]; then
    export DOTNET_ROOT="$tools/sdk"
    export PATH="$DOTNET_ROOT:$PATH"
elif ! command -v dotnet >/dev/null; then
    echo 'Das Labor braucht das .NET SDK 8. Zuerst «bash scripts/test.sh» ausführen: Der Testlauf richtet es im Projektordner ein.' >&2
    exit 1
fi

project=tools/MatchLab/FootballLegacy.MatchLab.csproj
if ! log=$(dotnet restore "$project" --locked-mode 2>&1) ||
   ! log=$(dotnet build "$project" --configuration Release --no-restore 2>&1); then
    echo "$log" >&2
    exit 1
fi
exec dotnet tools/MatchLab/bin/Release/net8.0/FootballLegacy.MatchLab.dll "$@"
