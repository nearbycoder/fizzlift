#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
mkdir -p docs/art
for n in Hero Play Peak Shop Title Packed Night Gauntlet Popper Crowd Atlas Board Guide Settings Finale; do
  cwebp -quiet -q 91 "Local/$n.png" -o "docs/art/$n.webp"
done
for n in 0 1 2 3 4 5; do
  cwebp -quiet -q 90 -crop 0 $((n * 336)) 1024 336 Game/Assets/Resources/Stops.png -o "docs/art/stop$n.webp"
  for trait in '' 1 2 3; do
    cwebp -quiet -q 91 -resize 540 540 "Local/$n$trait.png" -o "docs/art/$n$trait.webp"
  done
  for extra in 4 5 6 7; do
    if [[ $extra == 7 && $n -lt 4 ]]; then continue; fi
    cwebp -quiet -q 92 -resize 540 540 "Local/$n$extra.png" -o "docs/art/wild$n$extra.webp"
  done
done
if [ -f Local/pulp/latest/Settings.jpg ]; then
  for n in 0 1 2 3 4 5; do
    cwebp -quiet -q 92 -crop 216 0 720 720 -resize 540 540 "Local/pulp/latest/$n-15.jpg" -o "docs/art/${n}4.webp"
  done
  for n in 0 1 2; do
    cwebp -quiet -q 91 "Local/pulp/latest/Mode$n.jpg" -o "docs/art/Mode$n.webp"
  done
fi
cp Game/Assets/Resources/Type/{Display.ttf,Heavy.ttf,Book.ttf,OFL.txt} docs/art
cp Game/Assets/Resources/Icon.png docs/art/icon.png
if [ -f Local/take/0000.jpg ];then
  test -f "Local/take/$(printf '%04d' $(( $(cat Local/Play.trace Local/Peak.trace | wc -l)*3/2-1 ))).jpg"
  ffmpeg -loglevel error -framerate 30 -i Local/take/%04d.jpg -an -pix_fmt yuv420p -vf scale=1152:720 -c:v libx264 -preset fast -crf 21 -movflags faststart -y docs/art/hunt.mp4
fi
