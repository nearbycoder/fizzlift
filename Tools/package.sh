#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
D="$PWD/Builds/Release"
mkdir -p "$D"
export COPYFILE_DISABLE=1
ditto -c -k --keepParent --norsrc Builds/Mac/Fizzlift.app "$D/Fizzlift-macOS-universal.zip"
ditto -c -k --keepParent --norsrc Local/iOSDerived/Build/Products/Release-iphoneos/Fizzlift.app "$D/Fizzlift-iOS-unsigned.zip"
(cd Builds/Windows && zip -q -r -X "$D/Fizzlift-Windows-x64.zip" . -x '*.DS_Store' '*_BurstDebugInformation_DoNotShip*')
tar -czf "$D/Fizzlift-Linux-x86_64.tar.gz" --exclude='.DS_Store' -C Builds/Linux .
cp Builds/Android/Fizzlift.apk "$D/Fizzlift-Android-arm64.apk"
(cd Builds/Web && zip -q -r -X "$D/Fizzlift-WebGL.zip" . -x '*.DS_Store')
cd "$D"
for f in *.zip *.apk; do unzip -tq "$f"; done
tar -tzf Fizzlift-Linux-x86_64.tar.gz >/dev/null
shasum -a 256 Fizzlift-* > SHA256SUMS.txt
shasum -a 256 -c SHA256SUMS.txt
