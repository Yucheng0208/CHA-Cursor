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

CHA Cursor turns images, GIFs and cursor files into your own mouse pointers. Import a file, remove the background in one click, put the hotspot where the tip is, pick a drawing style and apply. It is a new edition of [AniOnMac](https://github.com/lx3211/AniOnMac) by lx3211, with new features and a new name, and it runs on both macOS and Windows.

<p align="center"><img src="macos/docs/images/en/main.jpg" width="880" alt="CHA Cursor on macOS"></p>

## Contents

- [Specifications](#specifications)
- [Installing on macOS](#installing-on-macos)
- [Installing on Windows](#installing-on-windows)
- [Using CHA Cursor](#using-cha-cursor)
- [Settings, app theme, About and Report](#settings-app-theme-about-and-report)
- [Troubleshooting](#troubleshooting)
- [Your data and uninstalling](#your-data-and-uninstalling)
- [Building from source](#building-from-source)
- [Reporting a problem](#reporting-a-problem)
- [Credits and license](#credits-and-license)

## Specifications

| | macOS | Windows |
| --- | --- | --- |
| Version | 2.0.0 | 2.0.0 |
| System | macOS 14 Sonoma or later | Windows 10 or Windows 11 |
| Processors | Apple Silicon and Intel (one Universal app) | x64 (Intel / AMD) and ARM64 (for example Snapdragon) |
| Download | `CHA-Cursor-macOS-universal.dmg` (or `.zip`) | `CHA-Cursor-win-x64.zip` / `CHA-Cursor-win-arm64.zip` |
| Install | Drag to Applications | Unzip and run `CHA-Cursor.exe`, no installer, no separate .NET |
| Signing | Ad-hoc signed, not notarized by Apple | Not code-signed |
| Administrator rights | Not needed | Not needed (current user only, no UAC prompt) |
| Pointers you can change | Arrow, Pointing, IBeam, Wait | Normal, Link, Text, Busy, plus 13 more under *More pointers* (including Working in Background) |
| Pointer size | Per mode, 8–128 pt | One size for all pointers, 32–256 px (the same setting as Windows Settings) |
| Animation | Up to 24 frames per cursor (a macOS WindowServer limit) | No frame limit |
| Languages | 繁體中文, 简体中文, English, 日本語, 한국어 | 繁體中文, 简体中文, English, 日本語, 한국어 |

**File formats**

| Kind | macOS | Windows |
| --- | --- | --- |
| Cursor files | `.ani` | `.ani`, `.cur`, `.ico` |
| Still images | PNG, JPEG, HEIC / HEIF, AVIF, WebP, TIFF, BMP, ICO, ICNS, PSD, TGA, JPEG 2000, OpenEXR and any other format macOS can open | PNG, JPEG, BMP, TIFF, GIF, JPEG XR, DDS, WebP (built into Windows 11); HEIC / HEIF, AVIF and JPEG XL with the free image extensions from the Microsoft Store |
| Animations | GIF, APNG and animated WebP keep their own frame timing | GIF keeps its own frame timing |
| Image sequences | Several images or a folder of numbered images become one animation | Several images or a folder of numbered images become one animation |

Images up to 4096 × 4096 px are accepted; each cursor is stored at up to 256 px.

## Installing on macOS

1. Download **`CHA-Cursor-macOS-universal.dmg`** from [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest).
2. Double-click the DMG. In the window that opens, drag **CHA Cursor** onto the **Applications** folder.
3. Eject the disk image: click the eject button next to **CHA Cursor** in the Finder sidebar.
4. Open **CHA Cursor** from **Applications** or Launchpad.

### Allowing the first launch

CHA Cursor is not notarized by Apple, so macOS blocks it the first time you open it:

1. A message says Apple could not verify CHA Cursor. Click **Done**. Do not move it to the Trash.
2. Open **System Settings → Privacy & Security** and scroll down to **Security**.
3. Next to "CHA Cursor was blocked to protect your Mac", click **Open Anyway**.
4. Confirm with your password or Touch ID, then click **Open Anyway** in the dialog that follows.

From then on CHA Cursor opens normally. Apple's guide: [Open a Mac app from an unknown developer](https://support.apple.com/en-us/102445).

**Updating:** quit CHA Cursor and replace it in **Applications** with the new version. Your themes are kept.

The ZIP (`CHA-Cursor-macOS-universal.zip`) works the same way: unzip it, move `CHA Cursor.app` to **Applications**, then follow the steps above.

## Installing on Windows

1. Download a ZIP from [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest):
   - `CHA-Cursor-win-x64.zip` for most PCs (Intel or AMD)
   - `CHA-Cursor-win-arm64.zip` for ARM laptops (for example Snapdragon)
2. Right-click the ZIP, choose **Extract All**, and pick a folder you will keep (for example `Documents\CHA Cursor`).
3. Open `CHA-Cursor.exe`.
4. If **Windows protected your PC** appears, click **More info**, then **Run anyway**. This is shown because the app is not code-signed.

**Updating:** close CHA Cursor and replace `CHA-Cursor.exe` with the new one. Your themes are kept.

<p align="center"><img src="windows/docs/images/en/main.png" width="880" alt="CHA Cursor on Windows"></p>

> [!IMPORTANT]
> With **Smart App Control** turned on, Windows 11 blocks unsigned apps outright and offers no "Run anyway". Either build CHA Cursor yourself (see [Building from source](#building-from-source)) or use a PC where Smart App Control is off.

## Using CHA Cursor

The main window has your themes on the left and the editor on the right. Every change saves automatically.

### 1. Themes

- A **theme** is one set of pointers. Add one with **+**, duplicate the selected one, or delete it with the buttons above the list.
- Click the theme name at the top of the editor to rename it.
- The theme that is applied to the system is tagged **In use**.

### 2. Pick a mode

Choose the pointer to edit with the tabs at the top: **Arrow**, **Pointing**, **IBeam** or **Wait**.

- **Wait** is shown when the system or an app is busy; the system decides when it appears.
- On Windows, the other 13 Windows pointers (Help, Precision, Unavailable, the resize arrows, Working in Background and more) are under **More pointers**. Working in Background uses the Wait cursor until you give it one of its own.
- Only the modes you fill in are applied; the rest stay as they are.

<p align="center"><img src="windows/docs/images/en/more-pointers.png" width="680" alt="More pointers on Windows"></p>

### 3. Import a cursor

In **01 Import cursor**, drop a file onto the dashed area, click **Choose file or folder…**, or paste a full path and click **Import**.

- **One image** becomes a still cursor.
- **One GIF, APNG or animated WebP** keeps its own frames and timing.
- **Several images or a folder** open on the **Timeline**. Name the files in order first (`1.png`, `2.png`, … `10.png`); they are sorted like Finder and File Explorer, so `10` comes after `9`. On the timeline you can drag frames, nudge them with ◀ ▶, remove them with ✕, **Sort by name**, **Reverse order**, set the **Frame time**, and then **Create animation**.
- **Clear** removes the cursor from this mode.

<p align="center"><img src="windows/docs/images/en/timeline.png" width="680" alt="Timeline"></p>

### 4. Size and drawing style

- **macOS:** **02 Cursor size** sets this mode's size (8–128 pt). **Use size for all modes** copies it to the other modes; **Reset to 32 pt** goes back to the default.
- **Windows:** **02 Windows pointer size** is the one size Windows uses for every pointer (32–256 px), the same as **Settings → Accessibility → Mouse pointer**.
- **Style** sets how the cursor is drawn, for each mode:

| Style | Look |
| --- | --- |
| High-res | Smooth scaling with soft edges (the default) |
| Pixel | Drawn on a coarse grid (one block is 2 pt / px), so the square pixels show |
| Jagged | Smooth inside, but every pixel is solid or clear, giving stepped edges like classic pointers |

The preview shows the style exactly as it will be applied.

### 5. Hotspot

The **hotspot** is the exact point that clicks. In **03 Hotspot**:

- Drag the cross on the preview, or type **X** and **Y** (measured from the top-left corner of the image).
- **Use ANI default** (Windows: **Use file default**) goes back to the hotspot stored in the file.
- **Show hotspot** under the preview turns the cross on or off.

**Calibrate** finds the hotspot for you:

1. Click **Calibrate**. Inside the area that opens, the pointer turns into the cursor you are editing, at its real size.
2. Put the tip you see on the centre of each dot and click. There are five dots; a click too far from the dot is ignored.
3. CHA Cursor averages the offsets (leaving out the one furthest from the rest) and shows the error and the corrected X / Y.
4. Click **Use this hotspot**, then **Apply theme**.

<p align="center"><img src="macos/docs/images/en/calibrate.jpg" width="760" alt="Hotspot calibration"></p>

### 6. Remove the background

In **04 Remove background**:

- **Auto remove** clears the background. On macOS it finds the subject with Vision; on Windows, and when no subject is found, it removes the flat colour around the edges.
- **Magic wand** enlarges the preview over a checkerboard. Click a colour to remove it from every frame; click enclosed areas separately. **Tolerance** sets how similar a colour must be. Click **Magic wand** again when you are done.
- **Restore original** brings back the image from before removal.

<p align="center"><img src="macos/docs/images/en/wand.jpg" width="760" alt="Magic wand"></p>

### 7. Apply, undo and restore

The buttons at the bottom right:

- **Apply theme** (<kbd>⌘</kbd> <kbd>↩</kbd> on macOS, <kbd>Ctrl</kbd> + <kbd>Enter</kbd> on Windows) switches the system to this theme.
- **Undo last change** puts the system back as it was before this theme was last applied.
- **Restore macOS appearance** / **Restore Windows appearance** returns every pointer (and on Windows the pointer size) to the system defaults.

## Settings, app theme, About and Report

Open the Settings window with **Settings** at the top right (macOS also <kbd>⌘</kbd> <kbd>,</kbd>), **App theme**, or **About** at the bottom of the sidebar. It has four tabs:

| Tab | What it does |
| --- | --- |
| **Settings** | Appearance (Match system, Light, Dark) and language |
| **App theme** | The app icon colour and the accent colour |
| **About** | Version, the original AniOnMac, the maintainer, the project page and **Check for updates** |
| **Report** | What to include in a problem report, and a button that opens GitHub Issues |

<p align="center">
  <img src="macos/docs/images/en/settings.jpg" width="420" alt="Settings tab">
  <img src="macos/docs/images/en/colors.jpg" width="420" alt="App theme tab">
</p>

**App theme**

- **App icon colour:** Custard, Honey, Apricot, Caramel, Strawberry, Cream or **Custom**. It changes the Dock icon (macOS) or the title bar and taskbar icon (Windows) while CHA Cursor runs; Finder and File Explorer keep the default icon.
- **Accent colour:** **Default** (the built-in pudding palette), the same presets, or **Custom**. It colours buttons, tabs, headings and links. Text is deepened or brightened automatically so it stays readable in light and dark mode.

<p align="center"><img src="macos/docs/images/en/main-dark.jpg" width="760" alt="Dark mode"></p>

**Updates:** **Check for updates** (in the sidebar, the About tab, or the macOS app menu) looks for a newer release on GitHub.

## Troubleshooting

| Problem | What to do |
| --- | --- |
| macOS: "Apple could not verify CHA Cursor" | Follow [Allowing the first launch](#allowing-the-first-launch). |
| macOS: "CHA Cursor is damaged and can't be opened" | The download is still quarantined. In Terminal run `xattr -dr com.apple.quarantine "/Applications/CHA Cursor.app"`, then open it again. |
| macOS: the Dock or Finder still shows the old icon | Run `killall Dock Finder`, or remove the app from the Dock and add it again. |
| Windows: "Windows protected your PC" | Click **More info**, then **Run anyway**. |
| Windows: the app is blocked with no way to run it | Smart App Control is on; see the note in [Installing on Windows](#installing-on-windows). |
| Windows: "Can't read" an image | Windows has no decoder for that format; install the HEIF, AVIF or JPEG XL image extension from the Microsoft Store, or convert the image to PNG. |
| The cursor did not change in one app | Some apps draw their own pointer. Move to another app or restart that app. |
| Something went wrong after applying | Use **Undo last change**, or **Restore macOS / Windows appearance**. |

## Your data and uninstalling

| | macOS | Windows |
| --- | --- | --- |
| Data folder | `~/Library/Application Support/AniOnMac/` | `%LOCALAPPDATA%\PurinPointer\` |
| Contents | `library.json` (themes and settings), `assets/` (imported cursors), `previews/`, `backups/` (one system backup per theme) | `library.json`, `assets\`, `cursors\` (the files Windows uses), `backups\` |

The folder names come from the earlier editions and are kept so existing themes and applied cursors keep working.

**Uninstalling:** first click **Restore macOS / Windows appearance**, then quit CHA Cursor. On macOS move the app to the Trash; on Windows delete the folder with `CHA-Cursor.exe`. To remove your themes too, delete the data folder above.

## Building from source

| Edition | Requirements | Commands |
| --- | --- | --- |
| macOS | Xcode or the Command Line Tools | `sh macos/development/build.sh`, then `sh macos/development/test.sh`; `sh macos/development/package.sh` makes the DMG and ZIP |
| Windows | [.NET 10 SDK](https://dotnet.microsoft.com/download) | `cd windows`, then `dotnet run --project src/ChaCursor` and `dotnet run --project tests/ChaCursor.Tests` |

**Documentation screenshots:** on a Mac they are taken by hand in each language; on Windows run `dotnet run --project src/ChaCursor -- --screenshots docs/images` in the `windows` folder. It fills a demo theme in a temporary folder, captures every screen in all five languages into `windows/docs/images/<language>/`, and exits without changing your pointers. Leave the mouse alone while it runs (about a minute).

More detail: [macOS README](macos/README.md) · [Windows README](windows/README.md) · [Windows user guide](windows/docs/user-guide.md) · [Windows engineering guide](windows/docs/engineering.md)

```text
CHA-Cursor/
├── macos/     # macOS app (SwiftUI, Objective-C, shell build scripts)
├── windows/   # Windows app (C# / WPF, .NET 10)
└── tools/     # Regenerates the macOS and Windows icons from one logo
```

## Reporting a problem

Found a bug or have an idea? Open an issue on [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues), or use the **Report** tab in Settings. Please include:

- macOS or Windows, its version, and your Mac (Apple Silicon or Intel) or Windows build (x64 or ARM)
- What you did, what you expected and what happened
- A screenshot, or the cursor file or image that has the problem

## Credits and license

Built on [AniOnMac](https://github.com/lx3211/AniOnMac) by **lx3211**.
Maintained by **布丁老師(YC)** · [github.com/Yucheng0208](https://github.com/Yucheng0208)

[GPL-3.0](LICENSE)
