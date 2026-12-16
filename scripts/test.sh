#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
tools="$PWD/.local-tools"
export DOTNET_CLI_HOME="$tools/home" TMPDIR="$tools/tmp"
export NUGET_PACKAGES="$tools/nuget" NUGET_HTTP_CACHE_PATH="$tools/nugetCache"
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1 DOTNET_NOLOGO=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
export VSTEST_ARTIFACTS_DIRECTORY="$PWD/Build/Tests"
mkdir -p "$VSTEST_ARTIFACTS_DIRECTORY" "$DOTNET_CLI_HOME" "$TMPDIR"

if [[ -x "$tools/sdk/dotnet" ]]; then
    export DOTNET_ROOT="$tools/sdk"
    export PATH="$DOTNET_ROOT:$PATH"
elif ! command -v dotnet >/dev/null ||
     ! dotnet --list-runtimes | grep -q '^Microsoft.NETCore.App 8\.' ||
     ! dotnet --list-sdks | grep -Eq '^([89]|[1-9][0-9]+)\.'; then
    if [[ "$(uname -s)" != Darwin || "$(uname -m)" != arm64 ]]; then
        echo 'Für die Tests werden .NET SDK 8 und die .NET-8-Laufzeit benötigt.' >&2
        exit 1
    fi
    echo 'Lade das .NET SDK 8.0.428 für Apple Silicon in den Projektordner.'
    staging=$(mktemp -d "$tools/dotnet.XXXXXX")
    archive="$staging/dotnet-sdk.tar.gz"
    curl --fail --location --proto '=https' --retry 2 -o "$archive" \
        'https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.428/dotnet-sdk-8.0.428-osx-arm64.tar.gz'
    hash=c2930ce6363417165142e5610992df1430b1cf93f4b5ac31027da611a6bc089a73e7062eed0200be3e4a32db893a92c86fc27816a53521e5b041aafba0aa1215
    printf '%s  %s\n' "$hash" "$archive" | shasum -a 512 -c -
    mkdir "$staging/sdk"
    tar -xzf "$archive" -C "$staging/sdk"
    mv "$staging/sdk" "$tools/sdk"
    export DOTNET_ROOT="$tools/sdk"
    export PATH="$DOTNET_ROOT:$PATH"
fi

dotnet restore FootballLegacy.sln --locked-mode
dotnet build FootballLegacy.sln --configuration Release --no-restore
dotnet test FootballLegacy.sln --configuration Release --no-build \
    --logger 'console;verbosity=normal' --logger 'trx;LogFilePrefix=Simulation' \
    --results-directory "$VSTEST_ARTIFACTS_DIRECTORY"
