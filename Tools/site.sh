#!/bin/bash
# Produce a static site tree. This script does not push to any remote.
set -eu
cd "$(dirname "$0")/.."
test -f Builds/Web/index.html
D=$(mktemp -d "$PWD/Builds/Site.XXXXXX")
cp -R docs/. "$D/"
cp -R Builds/Web "$D/play"
touch "$D/.nojekyll"
echo "$D"
