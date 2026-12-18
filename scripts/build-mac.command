#!/bin/bash
# Interner Apple-Silicon-Build. Unity übernimmt die lokale Signatur der App.
set -euo pipefail
cd "$(dirname "$0")/.."
root="$PWD"
fail() {
    printf 'Abbruch – %s\n' "$*" >&2
    exit 1
}
if [[ $# -gt 1 || ( $# -eq 1 && $1 != --check && $1 != --test ) ]]; then
    fail "Aufruf mit $0 [--check|--test]"
fi

[[ $(uname -s) == Darwin ]] || fail 'Für die .app und .dmg wird macOS benötigt.'
[[ $(uname -m) == arm64 ]] || fail 'Bitte nativ auf Apple Silicon ausführen.'
version=$(awk '/^m_EditorVersion: / { print $2 }' ProjectSettings/ProjectVersion.txt)
[[ "$version" == 6000.7.* ]] || fail 'Unity 6.7 LTS wird benötigt.'
editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity}"
[[ -x "$editor" ]] || fail "Unity $version fehlt. UNITY_EDITOR auf die passende ausführbare Datei setzen."
[[ ! -e Temp/UnityLockfile ]] || fail 'Das Unity-Projekt ist geöffnet. Bitte zuerst im Editor schliessen.'
installed=$("$editor" -version) || fail 'Die Version des Unity-Editors ist nicht lesbar.'
[[ "$installed" == "$version" ]] || fail "Das Projekt verlangt Unity $version. Gefunden wurde $installed."
for tool in hdiutil plutil xmllint file; do
    command -v "$tool" >/dev/null || fail "Mac-Werkzeug fehlt – $tool"
done
printf 'Mac %s · macOS %s · %s Bytes RAM\n' "$(uname -m)" "$(sw_vers -productVersion)" "$(sysctl -n hw.memsize)"
printf 'Unity %s · %s\n' "$version" "$editor"
if [[ ${1:-} == --check ]]; then
    echo 'Editorversion und Mac-Werkzeuge geprüft. Das Projekt wurde nicht geöffnet.'
    exit 0
fi

mkdir -p Build
out=$(mktemp -d "$root/Build/macOS.XXXXXX")
printf 'Build-Ordner %s\n' "$out"
./scripts/test.sh | tee "$out/dotnet.log"

unity_args=(-batchmode -nographics -projectPath "$root" -buildTarget osxuniversal)
# Der Test Runner beendet den Editor selbst, sobald der XML-Bericht vorliegt.
"$editor" "${unity_args[@]}" -runTests -testPlatform EditMode \
    -assemblyNames FootballLegacy.Tests -testResults "$out/editmode.xml" \
    -logFile "$out/editmode.log" || fail "Unity-Tests fehlgeschlagen. Siehe $out/editmode.log"
[[ -s "$out/editmode.xml" ]] || fail 'Unity hat keinen Testbericht geschrieben.'
result=$(xmllint --nonet --xpath 'string(/test-run/@result)' "$out/editmode.xml")
passed=$(xmllint --nonet --xpath 'count(//test-case[@result="Passed"])' "$out/editmode.xml")
failed=$(xmllint --nonet --xpath 'count(//test-case[@result!="Passed"])' "$out/editmode.xml")
printf 'Unity EditMode · %s · %s bestanden · %s nicht bestanden\n' "$result" "$passed" "$failed"
[[ "$result" == Passed && "$passed" -ge 11 && "$failed" -eq 0 ]] || fail 'Unity-Tests unvollständig oder fehlgeschlagen.'

grep -F 'Standardwelt Unity ·' "$out/editmode.log" || true
grep -F 'Match Unity ·' "$out/editmode.log" || true
if [[ ${1:-} == --test ]]; then
    printf 'Tests abgeschlossen · Dauer %s s · Berichte in %s\n' "$SECONDS" "$out"
    exit 0
fi

mkdir "$out/player" "$out/image"
FL_MAC_OUTPUT="$out/player" "$editor" "${unity_args[@]}" -quit \
    -executeMethod FootballLegacy.Editor.MacBuild.Build -logFile "$out/player.log" ||
    fail "Unity-Build fehlgeschlagen. Siehe $out/player.log"

app="$out/player/Football Legacy.app"
info="$app/Contents/Info.plist"
[[ -s "$info" ]] || fail 'Die gebaute App hat keine Info.plist.'
exe=$(plutil -extract CFBundleExecutable raw -o - "$info")
minimum=$(plutil -extract LSMinimumSystemVersion raw -o - "$info")
release=$(plutil -extract CFBundleShortVersionString raw -o - "$info")
[[ "$minimum" == 12.0 || "$minimum" == 12.0.0 ]] || fail "Unerwartete Mindestversion $minimum"
[[ "$release" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || fail "Ungültige Versionsnummer $release"
binary="$app/Contents/MacOS/$exe"
[[ -x "$binary" ]] || fail 'Ausführbare Datei der App fehlt.'
architecture=$(file -b "$binary")
[[ "$architecture" == "Mach-O 64-bit executable arm64"* ]] || fail "Unerwartete Architektur $architecture"

# Nur die App und die Verknüpfung einpacken, keine Logs oder Unity-Symboldateien.
mv "$app" "$out/image/"
ln -s /Applications "$out/image/Applications"
image="$out/Football-Legacy-$release-arm64.dmg"
hdiutil create -volname 'Football Legacy' -srcfolder "$out/image" -format UDZO "$image"
hdiutil verify "$image"
{
    printf 'Unity %s · macOS ab %s · %s\n' "$version" "$minimum" "$architecture"
    printf 'Unity-Tests bestanden %s · Dauer %s s\n' "$passed" "$SECONDS"
    printf 'App %s/image/Football Legacy.app\n' "$out"
    shasum -a 256 "$image"
} | tee "$out/build.txt"
