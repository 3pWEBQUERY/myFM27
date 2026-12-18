#!/bin/bash
# QS-03 · Alle Ausgaben bleiben im Projekt. Kein Einrichten eines Systemdienstes.
set -euo pipefail
cd "$(dirname "$0")/.."
root="$PWD"
base="$root/Build/Nachtlauf"
mode=${1:-}
umask 077

labor() {
    local code=0
    if [[ "$mode" == --plan ]]; then
        echo "$*"
        return
    fi
    echo "MatchLab $*"
    dotnet FootballLegacy.MatchLab.dll "$@" || code=$?
    # Ein neuer Lauf hat noch keine menschlichen Sichtproben. Auch ein
    # unerwarteter Erfolg würde auf einen Fehler im Prüfverfahren hindeuten.
    if [[ "$code" != 2 ]]; then
        echo "Unerwarteter Labor-Exitcode $code bei $1." >&2
        exit 1
    fi
}

plan() {
    if [[ "$mode" == --diagnose ]]; then
        labor run Bericht 42 1 1 1
        labor effects Bericht 100
    else
        labor run Bericht 42 10032 100 4
        labor experiments Bericht 100 4
    fi
    labor report Bericht
}

vorlage() {
    local label=ch.footballlegacy.matchlab script plist
    script=$(printf '%s' "$root/scripts/nachtlauf.sh" | sed 's/&/\&amp;/g;s/</\&lt;/g;s/>/\&gt;/g')
    mkdir -p "$base"
    plist="$base/$label.plist"
    cat > "$plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>Label</key><string>$label</string>
  <key>ProgramArguments</key>
  <array><string>/bin/bash</string><string>$script</string></array>
  <key>StartCalendarInterval</key>
  <dict><key>Hour</key><integer>3</integer><key>Minute</key><integer>30</integer></dict>
</dict>
</plist>
EOF
    printf '%s\n' "$plist"
}

[[ $# -le 1 ]] || { echo 'Zu viele Argumente.' >&2; exit 1; }
case "$mode" in
    --plan) plan; exit 0 ;;
    --plist) vorlage; exit 0 ;;
    --diagnose) name=Diagnose ;;
    '') name=Nacht ;;
    *) echo 'Aufruf mit bash scripts/nachtlauf.sh [--plan|--plist|--diagnose]' >&2; exit 1 ;;
esac

mkdir -p "$base"
out=$(mktemp -d "$base/$name-$(date -u +%Y%m%dT%H%M%SZ)-XXXXXX")
echo "$out"
status='abgebrochen · siehe ablauf.log'
result=1
echo 'läuft · gesperrt' > "$out/status.txt"
trap 'echo "$name · $status · $SECONDS s" | tee "$out/status.txt"; exit "$result"' EXIT

pruefen() {
    local tools="$root/.local-tools" data=Assets/StreamingAssets/FootballLegacy
    local bin=dotnet/Simulation.Tests/bin/Release/net8.0
    export HOME="$tools/home" TMPDIR="$tools/tmp" DOTNET_CLI_HOME="$tools/home"
    export XDG_CONFIG_HOME="$HOME/.config" XDG_DATA_HOME="$HOME/.local/share" XDG_CACHE_HOME="$HOME/.cache"
    export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1
    export DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_NOLOGO=1
    mkdir -p "$HOME" "$TMPDIR" "$out/$data"
    if [[ -x "$tools/sdk/dotnet" ]]; then
        export DOTNET_ROOT="$tools/sdk"
        export PATH="$DOTNET_ROOT:$PATH"
    else
        export PATH="$PATH:/usr/local/share/dotnet:/usr/local/bin"
    fi
    if ! command -v dotnet || ! dotnet --list-runtimes | grep -q '^Microsoft.NETCore.App 8\.' ||
       ! dotnet --list-sdks | grep -Eq '^([89]|[1-9][0-9]+)\.'; then
        echo 'Bitte zuerst das .NET SDK ab 8 und die .NET-8-Laufzeit bereitstellen.' >&2
        exit 1
    fi
    dotnet --version
    shasum -a 256 "$data"/*.txt > "$out/daten.sha256"
    bash scripts/test.sh
    cp "$bin"/Data/*.txt "$out/$data/"
    cp "$bin"/FootballLegacy.{MatchLab,Simulation}.dll "$bin"/FootballLegacy.MatchLab.{deps,runtimeconfig}.json "$out/"

    # Weitere Builds im Projekt dürfen die laufende Messung nicht verändern.
    cd "$out"
    shasum -a 256 "$data"/*.txt | cmp daten.sha256 -
    shasum -a 256 ./*.dll ./*.json "$data"/*.txt > eingaben.sha256
    plan
    shasum -a 256 ./*.dll ./*.json "$data"/*.txt | cmp eingaben.sha256 -
    (cd "$root" && shasum -a 256 "$data"/*.txt) | cmp daten.sha256 -
    for file in run.json evidence.json review.json review.md report.json report.md; do
        [[ -s "Bericht/$file" ]] || { echo "Nachweis fehlt · $file" >&2; exit 1; }
    done
    shasum -a 256 Bericht/run.json Bericht/evidence.json Bericht/report.{md,json} > messung.sha256
}

pruefen > "$out/ablauf.log" 2>&1
status='gesperrt · siehe Bericht/report.md'
result=2
exit 2
