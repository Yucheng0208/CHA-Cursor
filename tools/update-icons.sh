#!/bin/sh
# Regenerates every app icon from macos/development/resources/logo.png (runs on macOS):
#   macOS:   macos/development/resources/AppIcon.icns
#   Windows: windows/src/ChaCursor/Assets/ChaCursor.ico and Logo.png
set -eu
cd "$(dirname "$0")/.."
sh macos/development/tools/update-icon.sh
iconset=macos/development/.build/AppIcon.iconset
work=macos/development/.build/ico
rm -rf "$work"; mkdir -p "$work"
for n in 16 24 32 48 64 128 256; do sips -z $n $n "$iconset/icon_512x512.png" --out "$work/$n.png" >/dev/null; done
python3 - "$work" windows/src/ChaCursor/Assets/ChaCursor.ico <<'PY'
import struct, sys, pathlib
work, out = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
images = [(n, (work / f"{n}.png").read_bytes()) for n in (16, 24, 32, 48, 64, 128, 256)]
header = struct.pack("<HHH", 0, 1, len(images))
offset, entries, body = 6 + 16 * len(images), b"", b""
for n, data in images:  # PNG-compressed entries; 256 is written as 0
    entries += struct.pack("<BBBBHHII", n % 256, n % 256, 0, 0, 1, 32, len(data), offset)
    offset += len(data); body += data
out.write_bytes(header + entries + body)
PY
cp macos/development/resources/logo.png windows/src/ChaCursor/Assets/Logo.png
cp macos/development/resources/logo.png windows/docs/images/logo.png
echo "Icons updated"
