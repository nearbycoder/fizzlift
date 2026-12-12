#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
mkdir -p Local/bench
Tools/test.sh > Local/playtest.txt
Tools/unity.sh Proof
Builds/Proof/Fizzlift.app/Contents/MacOS/Fizzlift -proof "$PWD/Local" -screen-width 1440 -screen-height 900 -screen-fullscreen 0 -logFile "$PWD/Local/game.log"
