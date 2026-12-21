#!/bin/sh
# tools/qa.sh <script> <outdir> [extra args]   Plays a script in the test build, off screen, and writes screenshots.
cd "$(dirname "$0")/.."; s=$1; o=$2; shift 2; mkdir -p "$o"
exec 3>&1; "builds/test/Spoils.app/Contents/MacOS/Spoils of Gore" -batchmode -qa "$s" -out "$o" -logFile "$o/log.txt" "$@" >/dev/null 2>&1
grep -vE "^(\[|Loading|Unloading|Mono|GfxDevice|\s*$|- |Input)" "$o/log.txt" | grep -E "Exception|rror|QA|no sound|missing|^  at |toast|warning" | sort | uniq -c | sort -rn | head -${LINES_MAX:-25}
