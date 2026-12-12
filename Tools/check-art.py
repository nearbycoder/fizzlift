"""Check the exported Unity meshes and optionally compare them with an earlier tag."""
import argparse
import hashlib
import math
from pathlib import Path
import struct
import subprocess


ROOT = Path(__file__).resolve().parents[1]
ARCHIVE = "Game/Assets/Resources/Fizz.bytes"


def inspect(data):
    meshes = {}
    offset = 0
    while offset < len(data):
        size = data[offset]
        name = data[offset + 1:offset + 1 + size].decode("ascii")
        offset += size + 1
        count, length = struct.unpack_from("<ii", data, offset)
        offset += 8
        if not name or name in meshes or not 0 < count < 65536 or length < 3 or length % 3:
            raise ValueError(f"Invalid mesh header for {name!r}")
        end = offset + count * 28
        next_offset = end + length * 4
        if next_offset > len(data):
            raise ValueError(f"Truncated mesh {name}")
        # World.LoadArt reads six floats, then the pigment and animation bytes.
        for vertex in struct.iter_unpack("<6f4x", data[offset:end]):
            if not all(map(math.isfinite, vertex)):
                raise ValueError(f"Non-finite position or normal in {name}")
        for (index,) in struct.iter_unpack("<i", data[end:next_offset]):
            if not 0 <= index < count:
                raise ValueError(f"Out-of-range triangle index in {name}")
        meshes[name] = count, length // 3, hashlib.sha256(data[offset:next_offset]).digest()
        offset = next_offset
    return meshes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare", metavar="REV", help="Git revision to compare")
    args = parser.parse_args()
    current = inspect((ROOT / ARCHIVE).read_bytes())
    forms = {f"{kind}{i}" for i in range(6) for kind in ("mob", "boss")}
    forms.update(f"trait{i}{n}" for i in range(6) for n in (1, 2))
    forms.update(f"mobWild{i}" for i in range(1, 21))
    required = forms | {f"{kind}{i}" for i in range(6)
                        for kind in ("distant", "husk", "rind", "remnant", "core")}
    required.update(f"{kind}Wild{i}" for i in range(1, 21)
                    for kind in ("far", "husk", "remnant"))
    if missing := required.difference(current):
        raise ValueError(f"Missing creature meshes {sorted(missing)}")
    print(f"Validated {len(current)} meshes including all {len(forms)} forms.")
    if args.compare:
        previous = inspect(subprocess.check_output(
            ["git", "show", f"{args.compare}:{ARCHIVE}"], cwd=ROOT))
        shared = current.keys() & previous.keys()
        changed = {k for k in shared if current[k] != previous[k]}
        resized = {k for k in changed if current[k][:2] != previous[k][:2]}
        print(f"{len(changed)} of {len(shared)} shared meshes changed.")
        print(f"Vertex or triangle counts changed in {len(resized)} meshes "
              f"including {len(forms & resized)} form meshes.")


if __name__ == "__main__":
    main()
