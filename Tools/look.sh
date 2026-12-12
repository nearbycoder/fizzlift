#!/bin/bash
# Quick visual review without running the performance tests or recording a movie.
set -eu
cd "$(dirname "$0")/.."
dir="$PWD/Local/looks/${1:-desktop}"
mkdir -p "$dir"
[[ -f Local/Peak.run ]] || Tools/test.sh > Local/playtest.txt
cp Local/*.run "$dir"
if [[ "${2:-}" != touch ]]; then
  Tools/unity.sh Proof
  args=(-screen-width 1440 -screen-height 900)
else
  args=(-touchProof -screen-width 1280 -screen-height 600)
fi
Builds/Proof/Fizzlift.app/Contents/MacOS/Fizzlift -proof "$dir" -look "${args[@]}" -screen-fullscreen 0 -logFile "$dir/render.log"
test -f "$dir/Confirm.png"
