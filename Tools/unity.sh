#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
UNITY="${UNITY:-/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity}"
mkdir -p Local Builds
name=${1:-Prepare}
case "$name" in
 Mac|Prepare|Proof) target=StandaloneOSX ;;
 Web) target=WebGL ;;
 Linux) target=StandaloneLinux64 ;;
 Windows) target=StandaloneWindows64 ;;
 IOS) target=iOS ;;
 Android) target=Android ;;
 *) exit 2 ;;
esac
"$UNITY" -buildTarget "$target" -batchmode -quit -projectPath "$PWD/Game" -executeMethod Pack."$name" -logFile "$PWD/Local/$name.log"
