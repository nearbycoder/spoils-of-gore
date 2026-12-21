#!/bin/sh
# tools/package.sh   Zips whatever is in builds/ into builds/release/, ready to attach to a GitHub release.
cd "$(dirname "$0")/../builds" || exit 1; rm -rf release; mkdir release; R=$PWD/release/SpoilsOfGore
one() { case $1 in
  windows) (cd windows && zip -qr -9 "$R-windows.zip" SpoilsOfGore -x '*DontShip*') ;;
  linux) tar --exclude '*DontShip*' -czf "$R-linux.tar.gz" -C linux SpoilsOfGore ;;
  mac) A="mac/Spoils of Gore.app"; strip -S -x "$A/Contents/PlugIns/lib_burst_generated.bundle" 2>/dev/null; codesign --force --deep -s - "$A" 2>/dev/null; codesign --verify --deep "$A" && ditto -c -k --keepParent "$A" "$R-mac.zip" ;;
  android) cp android/SpoilsOfGore.apk "$R-android.apk" ;;
  ios) (cd ios && zip -qr "$R-ios-xcode.zip" xcode) ;;
esac; }
P=; for d in windows linux mac android ios; do [ -d $d ] && { one $d & P="$P $!"; }; done; wait $P; ls -l release
