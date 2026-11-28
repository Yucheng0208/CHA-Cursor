<p align="center">
  <img src="docs/images/logo.png" alt="CHA Cursor" width="200">
</p>

<h1 align="center">CHA Cursor</h1>

<p align="center">
  <b>Chest Hair Apartment Cursor</b><br>
  The animated cursor studio for macOS and Windows
</p>

<p align="center">
  <b>English</b> · <a href="README.tw.md">繁體中文</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a>
</p>

---

Turn images, GIFs and cursor files into your own mouse pointers: import, remove the background in one click, place the hotspot, pick a drawing style and apply. CHA Cursor is a new edition of [AniOnMac](https://github.com/lx3211/AniOnMac) by lx3211, with new features and a new name, now on both macOS and Windows.

## Editions

| Edition | Download | Requires | Guide |
| --- | --- | --- | --- |
| macOS | `CHA-Cursor-macOS-universal.dmg` | macOS 14 or later, Apple Silicon or Intel | [macOS README](macos/README.md) |
| Windows | `CHA-Cursor-win-x64.zip` / `CHA-Cursor-win-arm64.zip` | Windows 10 or 11, x64 or ARM | [Windows README](windows/README.md) |

Get both from [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases). Both editions share one version number (currently v2.0.0) and ship in the same release: the DMG for macOS and the ZIPs for Windows.

## Features

- Themes with auto-save, an *In use* tag and one-click undo
- Any source: `.ani`, `.cur`, PNG, JPG, animated GIF or a folder of numbered images
- Timeline to order frames, set the frame time and preview live
- Background removal: automatic, or a magic wand for any colour
- Hotspot by dragging or X / Y, plus **hotspot calibration**: click five dots with your own cursor and the hotspot is corrected for you
- **Drawing style** per mode: High-res, Pixel or Jagged
- Light and dark themes, and a pudding opening animation
- Settings window with four tabs: settings, colours (pick the app icon colour and the accent colour from the pudding presets or any custom colour), about, and problem reports

## Repository layout

```text
CHA-Cursor/
├── macos/     # Mac app (SwiftUI, Objective-C, shell build scripts)
├── windows/   # Windows app (C# / WPF, .NET 10)
└── tools/     # Regenerates the macOS and Windows icons from one logo
```

## Building

Build each edition from its own folder: on a Mac run `sh macos/development/build.sh`; for Windows install the .NET 10 SDK and run `dotnet run --project windows/src/ChaCursor`. Details are in each edition's README.

## Reporting a problem

Found a bug or have an idea? Open an issue on [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) and say which edition (macOS or Windows) and version you use; screenshots or the cursor file help a lot.

## Credits

Built on [AniOnMac](https://github.com/lx3211/AniOnMac) by **lx3211**.  
Maintained by **布丁老師YC** · [github.com/Yucheng0208](https://github.com/Yucheng0208)

## License

[GPL-3.0](LICENSE)
