#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
if ! command -v dotnet >/dev/null; then
    echo 'Das .NET SDK 8 mit der .NET-8-Laufzeit wird für die Tests benötigt.' >&2
    exit 1
fi
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
export VSTEST_ARTIFACTS_DIRECTORY="$PWD/Build/Tests"
mkdir -p "$VSTEST_ARTIFACTS_DIRECTORY"
dotnet restore FootballLegacy.sln --locked-mode
dotnet build FootballLegacy.sln --configuration Release --no-restore
dotnet test FootballLegacy.sln --configuration Release --no-build \
    --logger 'console;verbosity=normal' --logger 'trx;LogFileName=Simulation.trx' \
    --results-directory "$VSTEST_ARTIFACTS_DIRECTORY"
