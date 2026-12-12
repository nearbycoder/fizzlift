#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
mkdir -p docs/art
for n in Hero Play Peak Shop Title Packed Night Gauntlet Popper Crowd; do
  cwebp -quiet -q 91 "Local/$n.png" -o "docs/art/$n.webp"
done
for n in 0 1 2 3 4 5; do
  for trait in '' 1 2 3; do
    cwebp -quiet -q 91 -resize 540 540 "Local/$n$trait.png" -o "docs/art/$n$trait.webp"
  done
done
cp Game/Assets/Resources/Type/{Display.ttf,Heavy.ttf,Book.ttf,OFL.txt} docs/art
cp Game/Assets/Resources/Icon.png docs/art/icon.png
if [ -f Local/take/0000.jpg ];then
  test -f "Local/take/$(printf '%04d' $(( $(cat Local/Play.trace Local/Peak.trace | wc -l)*3/2-1 ))).jpg"
  ffmpeg -loglevel error -framerate 30 -i Local/take/%04d.jpg -an -pix_fmt yuv420p -vf scale=1152:720 -c:v libx264 -preset fast -crf 21 -movflags faststart -y docs/art/hunt.mp4
fi
