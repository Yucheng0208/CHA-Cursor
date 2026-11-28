<p align="center">
  <img src="docs/images/logo.png" alt="CHA Cursor" width="200">
</p>

<h1 align="center">CHA Cursor</h1>

<p align="center">
  <b>Chest Hair Apartment Cursor</b><br>
  macOS 與 Windows 的動畫游標工作室
</p>

<p align="center">
  <a href="README.md">English</a> · <b>繁體中文</b> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a>
</p>

---

把圖片、GIF 和游標檔變成你專屬的滑鼠游標：匯入、一鍵去背、放好定位點、選擇繪製風格就能套用。CHA Cursor 是以 lx3211 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 為基礎、加入新功能並改名的新版本，同時支援 macOS 和 Windows。

## 版本

| 版本 | 下載 | 系統需求 | 說明 |
| --- | --- | --- | --- |
| macOS | `CHA-Cursor-macOS-universal.dmg` | macOS 14 以上，Apple Silicon 或 Intel | [macOS 說明](macos/README.tw.md) |
| Windows | `CHA-Cursor-win-x64.zip`／`CHA-Cursor-win-arm64.zip` | Windows 10 或 11，x64 或 ARM | [Windows 說明](windows/README.tw.md) |

兩個版本都在 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases) 下載。兩個版本共用同一個版本號（目前是 v2.0.0），在同一個 Release 一起發佈：Mac 用 DMG，Windows 用 ZIP。

## 功能

- 主題自動儲存、標示「使用中」，一鍵復原
- 支援多種素材：`.ani`、`.cur`、PNG、JPG、動態 GIF，或依編號命名的圖片資料夾
- 時間軸：調整畫格順序、設定每格時間並即時預覽
- 去背：自動去背，或用魔術棒移除任何顏色
- 拖曳或輸入 X／Y 調整定位點，還有**定位點校正**：用你自己的游標點 5 個點點，自動修正定位點
- 每個模式各自選擇**繪製風格**：高解析、像素感或鋸齒邊
- 淺色與深色主題，以及布丁開場動畫
- 設定視窗有四個分頁：設定、配色（App 圖示底色和強調色可以從布丁色系挑，也能自訂任何顏色）、關於，以及問題回報

## Repo 結構

```text
CHA-Cursor/
├── macos/     # Mac 版（SwiftUI、Objective-C、shell 建置腳本）
├── windows/   # Windows 版（C#／WPF、.NET 10）
└── tools/     # 從同一張 logo 產生 macOS 和 Windows 的圖示
```

## 建置

兩個版本各自在自己的資料夾建置：Mac 上執行 `sh macos/development/build.sh`；Windows 版先安裝 .NET 10 SDK，再執行 `dotnet run --project windows/src/ChaCursor`。詳細步驟請看各版本的說明。

## 問題回報

遇到問題或有建議，歡迎到 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) 開一則 issue，並寫上你用的是 macOS 還是 Windows 版、哪個版本；附上截圖或游標檔會很有幫助。

## 致謝

以 **lx3211** 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 為基礎。  
由**布丁老師YC**持續維護中 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

## 授權

[GPL-3.0](LICENSE)
