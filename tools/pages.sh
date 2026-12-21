#!/bin/sh
# tools/pages.sh   Publishes site/ with the web build in play/ to the gh-pages branch. Run tools/release.sh Web first.
set -e; cd "$(dirname "$0")/.."; [ -f builds/web/index.html ] || { echo "No web build. Run tools/release.sh Web first."; exit 1; }
T=$(mktemp -d); cp -R site/ "$T/"; cp -R builds/web "$T/play"; touch "$T/.nojekyll"; URL=$(git remote get-url origin); NAME=$(git log -1 --format=%an); MAIL=$(git log -1 --format=%ae)
cd "$T"; git init -q -b gh-pages; git add -A; git -c user.name="$NAME" -c user.email="$MAIL" commit -q -m "Site and web build"; git push -q -f "$URL" gh-pages; rm -rf "$T"; echo "Pushed. Pages takes a minute or two to update."
