#!/bin/sh
# Rebuilds every model with Angelo, six at a time. PREVIEW=folder also renders previews; arguments go to build.py.
cd "$(dirname "$0")"; A=${ANGELO:-/Applications/Angelo.app/Contents/MacOS/Angelo}; N=6; i=0
while [ $i -lt $N ]; do "$A" --background --factory-startup --python build.py -- --shard $i/$N ${PREVIEW:+--sheet "$PREVIEW"} "$@" 2>&1 | grep -E "^(MODEL|FAILED|DONE|SHELLS|Traceback|  File|[A-Za-z]*Error)" & i=$((i+1)); done; wait
