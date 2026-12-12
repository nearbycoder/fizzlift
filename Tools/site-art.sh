#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
mkdir -p docs/art
for n in Hero Play Peak Shop Title; do
  cwebp -quiet -q 92 "Local/$n.png" -o "docs/art/$n.webp"
done
for n in 0 1 2 3 4 5; do
  cwebp -quiet -q 92 -resize 420 420 "Local/$n.png" -o "docs/art/$n.webp"
done
cp Game/Assets/Resources/Type/{Lilita.ttf,Heavy.ttf,*OFL.txt} docs/art
cp Game/Assets/Resources/Icon.png docs/art/icon.png
if [ -f Local/take/0479.jpg ];then
  ffmpeg -loglevel error -framerate 30 -i Local/take/%04d.jpg -an -pix_fmt yuv420p -vf scale=1152:720 -c:v libx264 -preset fast -crf 21 -movflags faststart -y docs/art/hunt.mp4
fi
