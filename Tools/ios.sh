#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release -sdk iphoneos \
    -destination generic/platform=iOS -derivedDataPath "$PWD/Local/iOSDerived" CODE_SIGNING_ALLOWED=NO \
    CODE_SIGNING_REQUIRED=NO COMPILER_INDEX_STORE_ENABLE=NO -jobs 10 build > Local/xcode.log 2>&1
