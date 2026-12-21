#!/bin/sh
# tools/release.sh Web Android Mac Windows Linux IOS …   Builds several platforms at once. Unity locks a project while it
# works, so each platform gets a copy-on-write clone of the project, three running at a time (SPOILS_JOBS); results land in builds/ as usual.
cd "$(dirname "$0")/.."; ROOT=$PWD; T=${SPOILS_TMP:-${TMPDIR:-/tmp}/spoils-release}; mkdir -p builds "$T"
one() { m=$1; d="$T/$m"; rm -rf "$d"; mkdir -p "$d/tools"; cp -cR game "$d/game" 2>/dev/null || cp -R game "$d/game"; rm -rf "$d/game/Temp"; cp tools/unity.sh "$d/tools/"
  if "$d/tools/unity.sh" "Builder.$m" > "$d/out.txt" 2>&1; then for o in "$d"/builds/*/; do n=$(basename "$o"); rm -rf "$ROOT/builds/$n"; mv "$o" "$ROOT/builds/$n"; done; fi; cp "$d"/builds/*.log "$ROOT/builds/" 2>/dev/null; echo "$m: $(tail -3 "$d/out.txt")"; rm -rf "$d"; }
if [ "$1" = --one ]; then one "$2"; else printf '%s\n' "$@" | xargs -n1 -P "${SPOILS_JOBS:-3}" "$ROOT/tools/release.sh" --one; fi
