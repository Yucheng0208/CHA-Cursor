#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
work='development/.build'
app='CHA Cursor.app'
mkdir -p "$work" "$app/Contents/MacOS" "$app/Contents/Resources"
for arch in arm64 x86_64; do
  xcrun clang -arch "$arch" -mmacosx-version-min=14.0 -fobjc-arc -Wall -Wextra -framework AppKit development/native/cursorctl.m -o "$work/cursorctl-$arch"
  xcrun clang -arch "$arch" -mmacosx-version-min=14.0 -fobjc-arc -c development/native/CursorRefresh.m -o "$work/refresh-$arch.o"
  xcrun swiftc -swift-version 5 -target "$arch-apple-macosx14.0" -module-cache-path "$work/swift-cache" development/native/ANIConverter.swift -o "$work/anicore-$arch"
  xcrun swiftc -parse-as-library -swift-version 5 -target "$arch-apple-macosx14.0" -module-cache-path "$work/swift-cache" development/app/Studio.swift development/app/Views.swift "$work/refresh-$arch.o" -o "$work/app-$arch"
done
lipo -create "$work/app-arm64" "$work/app-x86_64" -output "$app/Contents/MacOS/CHA Cursor"
for tool in anicore cursorctl; do
  lipo -create "$work/$tool-arm64" "$work/$tool-x86_64" -output "$app/Contents/Resources/$tool"
  codesign --force --sign - "$app/Contents/Resources/$tool"
done
cp development/resources/*.json "$app/Contents/Resources/"
# One .lproj per bundled language so AppKit localizes the system menus
# (Edit, View, Window, Help…) instead of falling back to English.
for json in development/resources/*.json; do
  lang=$(basename "$json" .json)
  mkdir -p "$app/Contents/Resources/$lang.lproj"
  printf '"CFBundleDisplayName" = "CHA Cursor";\n"CFBundleName" = "CHA Cursor";\n' > "$app/Contents/Resources/$lang.lproj/InfoPlist.strings"
done
# The icon file name is part of macOS's icon cache key: a new name makes Finder, the Dock and
# Launchpad drop the old icon instead of showing a cached copy.
rm -f "$app/Contents/Resources/AppIcon.icns"
cp development/resources/AppIcon.icns "$app/Contents/Resources/PurinIcon.icns"
cp development/resources/logo.png "$app/Contents/Resources/"
commit=$(git rev-parse HEAD 2>/dev/null || true)
commit_date=$(git log -1 --format=%cI 2>/dev/null || true)
export commit commit_date
python3 - <<'PY'
import plistlib, os
from pathlib import Path
p=Path('CHA Cursor.app/Contents/Info.plist')
langs=sorted(x.stem for x in Path('development/resources').glob('*.json'))
p.write_bytes(plistlib.dumps(dict(CFBundleDevelopmentRegion='en',CFBundleLocalizations=langs,CFBundleAllowMixedLocalizations=True,CFBundleExecutable='CHA Cursor',CFBundleIdentifier='io.anionmac.app',CFBundleName='CHA Cursor',CFBundleDisplayName='CHA Cursor',CFBundleIconFile='PurinIcon',CFBundlePackageType='APPL',CFBundleShortVersionString='2.0.0',CFBundleVersion='7',NSHumanReadableCopyright='© lx3211 · https://github.com/lx3211/AniOnMac',CHACursorCommit=os.environ.get('commit',''),CHACursorCommitDate=os.environ.get('commit_date',''),LSMinimumSystemVersion='14.0',NSHighResolutionCapable=True)))
PY
codesign --force --sign - "$app"
codesign --verify --deep --strict "$app"
echo "Built $app (Universal: arm64 + x86_64)"
