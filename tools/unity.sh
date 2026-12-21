#!/bin/sh
# Runs one editor method headless: tools/unity.sh Setup.Run | Builder.Web | Builder.Mac …   Extra args are passed through.
set -e; cd "$(dirname "$0")/.."; V=$(sed -n 's/^m_EditorVersion: //p' game/ProjectSettings/ProjectVersion.txt)
U=${UNITY:-/Applications/Unity/Hub/Editor/$V/Unity.app/Contents/MacOS/Unity}; M=$1; shift; mkdir -p builds; L=builds/$M.log
"$U" -batchmode -quit -projectPath game -executeMethod "Spoils.$M" -logFile "$L" "$@" || { grep -E "error CS|Error|error:|Exception" "$L" | sort -u | cut -c1-300 | head -40; echo "failed, see $L"; exit 1; }
grep -E "^BUILD|Setup complete|warning CS" "$L" | sort -u | head
