#!/bin/bash
# Generate repeatable Unity stills at four points in each death animation.
set -eu
cd "$(dirname "$0")/.."
out="$PWD/Local/pulp/${1:-latest}"
mkdir -p "$out"
Tools/unity.sh Proof
Builds/Proof/Fizzlift.app/Contents/MacOS/Fizzlift -proof "$out" -pulp -screen-width 1152 -screen-height 720 -screen-fullscreen 0 -logFile "$out/render.log"
grep 'Pulp tests complete' "$out/render.log"
