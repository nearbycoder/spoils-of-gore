#!/bin/sh
# Rebuilds every model with Angelo, six at a time. Pass a folder to also render previews into it.
cd "$(dirname "$0")"; A=${ANGELO:-/Applications/Angelo.app/Contents/MacOS/Angelo}; N=6; i=0
while [ $i -lt $N ]; do "$A" --background --factory-startup --python build.py -- --shard $i/$N ${1:+--sheet "$1"} 2>&1 | grep -E "^(MODEL|FAILED|DONE|STARS|Traceback|  File|[A-Za-z]*Error)" & i=$((i+1)); done; wait
