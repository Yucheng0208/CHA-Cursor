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

CHA Cursor 能把圖片、GIF 和游標檔變成你專屬的滑鼠游標：匯入檔案、一鍵去背、把定位點放到尖端、選擇繪製風格，就能套用。它以 lx3211 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 為基礎，加入新功能並改名，同時支援 macOS 和 Windows。

<p align="center"><img src="macos/docs/images/zh-Hant/main.jpg" width="880" alt="CHA Cursor 的 macOS 版"></p>

## 目錄

- [規格](#規格)
- [在 macOS 安裝](#在-macos-安裝)
- [在 Windows 安裝](#在-windows-安裝)
- [使用方式](#使用方式)
- [設定、佈景主題、關於與問題回報](#設定佈景主題關於與問題回報)
- [疑難排解](#疑難排解)
- [資料存放位置與移除](#資料存放位置與移除)
- [從原始碼建置](#從原始碼建置)
- [問題回報](#問題回報)
- [致謝與授權](#致謝與授權)

## 規格

| | macOS | Windows |
| --- | --- | --- |
| 版本 | 2.0.0 | 2.0.0 |
| 系統需求 | macOS 14 Sonoma 以上 | Windows 10 或 Windows 11 |
| 處理器 | Apple Silicon 與 Intel（同一個 Universal App） | x64（Intel／AMD）與 ARM64（例如 Snapdragon） |
| 下載檔 | `CHA-Cursor-macOS-universal.dmg`（或 `.zip`） | `CHA-Cursor-win-x64.zip`／`CHA-Cursor-win-arm64.zip` |
| 安裝方式 | 拖到「應用程式」 | 解壓縮後執行 `CHA-Cursor.exe`，免安裝，也不用另外裝 .NET |
| 簽章 | 本機簽章（ad-hoc），未經 Apple 公證 | 沒有程式碼簽章 |
| 系統管理員權限 | 不需要 | 不需要（只改目前使用者的設定，不會跳出 UAC） |
| 可以更換的游標 | 普通游標、連結指向、文字選取、等待狀態 | 普通游標、連結指向、文字選取、等待狀態，另外 13 種在「更多指標」裡（包含「在背景作業」） |
| 游標大小 | 每個模式各自設定，8–128 pt | 所有指標共用一個大小，32–256 px（和 Windows「設定」裡的是同一個） |
| 動畫 | 每個游標最多 24 格（macOS WindowServer 的限制） | 沒有格數限制 |
| 介面語言 | 繁體中文、简体中文、English、日本語、한국어 | 繁體中文、简体中文、English、日本語、한국어 |

**支援的檔案格式**

| 類型 | macOS | Windows |
| --- | --- | --- |
| 游標檔 | `.ani` | `.ani`、`.cur`、`.ico` |
| 靜態圖片 | PNG、JPEG、HEIC／HEIF、AVIF、WebP、TIFF、BMP、ICO、ICNS、PSD、TGA、JPEG 2000、OpenEXR，以及 macOS 能開啟的其他圖片格式 | PNG、JPEG、BMP、TIFF、GIF、JPEG XR、DDS、WebP（Windows 11 內建）；HEIC／HEIF、AVIF、JPEG XL 需要從 Microsoft Store 安裝免費的影像延伸模組 |
| 動畫圖片 | GIF、APNG、動態 WebP 會保留原本每格的時間 | GIF 會保留原本每格的時間 |
| 連續圖片 | 多張圖片或依編號命名的圖片資料夾，會合成一個動畫 | 多張圖片或依編號命名的圖片資料夾，會合成一個動畫 |

可匯入最大 4096 × 4096 px 的圖片，每個游標最大存成 256 px。

## 在 macOS 安裝

1. 從 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) 下載 **`CHA-Cursor-macOS-universal.dmg`**。
2. 按兩下 DMG，在打開的視窗裡把 **CHA Cursor** 拖到「**應用程式**」資料夾。
3. 退出磁碟映像檔：在 Finder 側欄按 **CHA Cursor** 旁的退出按鈕。
4. 從「**應用程式**」資料夾或 Launchpad 打開 **CHA Cursor**。

### 允許第一次開啟

CHA Cursor 沒有經過 Apple 公證，第一次打開時 macOS 會擋下來：

1. 出現「Apple 無法驗證 CHA Cursor」的訊息時，按「**完成**」，不要丟到垃圾桶。
2. 打開「**系統設定 → 隱私權與安全性**」，往下捲到「**安全性**」。
3. 在「已阻擋 CHA Cursor 以保護你的 Mac」旁邊，按「**強制打開**」。
4. 輸入密碼或使用 Touch ID 確認，再在接著出現的對話框按「**強制打開**」。

之後 CHA Cursor 就能正常開啟。Apple 官方說明：[打開來自未識別開發者的 Mac App](https://support.apple.com/zh-tw/102445)。

**更新：** 結束 CHA Cursor，再用新版取代「應用程式」裡的舊版，主題都會保留。

ZIP 版（`CHA-Cursor-macOS-universal.zip`）也一樣：解壓縮後把 `CHA Cursor.app` 移到「應用程式」，再照上面的步驟操作。

## 在 Windows 安裝

1. 從 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) 下載 ZIP：
   - `CHA-Cursor-win-x64.zip`：大多數電腦（Intel 或 AMD）
   - `CHA-Cursor-win-arm64.zip`：ARM 筆電（例如 Snapdragon）
2. 在 ZIP 上按右鍵選「**全部解壓縮**」，解壓到一個會保留的資料夾（例如 `文件\CHA Cursor`）。
3. 執行 `CHA-Cursor.exe`。
4. 如果出現「**Windows 已保護您的電腦**」，按「**其他資訊**」，再按「**仍要執行**」。這是因為程式沒有程式碼簽章。

**更新：** 關閉 CHA Cursor，用新的 `CHA-Cursor.exe` 取代舊的即可，主題都會保留。

<p align="center"><img src="windows/docs/images/tw/main.png" width="880" alt="CHA Cursor 的 Windows 版"></p>

> [!IMPORTANT]
> Windows 11 開啟「**智慧型應用程式控制**」時，會直接封鎖沒有簽章的程式，也不會出現「仍要執行」。這時可以自己從原始碼建置（見[從原始碼建置](#從原始碼建置)），或在沒有開啟這個功能的電腦上使用。

## 使用方式

主視窗左邊是你的主題，右邊是編輯區。所有變更都會自動儲存。

### 1. 主題

- 一個**主題**就是一整套游標。用清單上方的按鈕新增、複製目前的主題或刪除。
- 點編輯區最上方的主題名稱就能改名。
- 目前套用到系統的主題會標示「**使用中**」。

### 2. 選擇模式

用上方的分頁選要編輯的游標：「**普通游標**」、「**連結指向**」、「**文字選取**」或「**等待狀態**」。

- 「等待狀態」會在系統或 App 忙碌時出現，什麼時候出現由系統決定。
- Windows 版的其他 13 種指標（說明選取、精確選取、無法使用、各種調整大小的箭頭、在背景作業等）在「**更多指標**」裡。「在背景作業」在你另外設定之前，會沿用「等待狀態」的游標。
- 只有填入游標的模式會被套用，其他維持原樣。

<p align="center"><img src="windows/docs/images/tw/more-pointers.png" width="680" alt="Windows 版的更多指標"></p>

### 3. 匯入游標

在「**01 匯入游標**」，把檔案拖到虛線區，或按「**選擇檔案或資料夾…**」，也可以貼上完整路徑再按「**匯入**」。

- **一張圖片**：做成靜態游標。
- **一個 GIF、APNG 或動態 WebP**：保留原本的每一格與時間。
- **多張圖片或一個資料夾**：會先打開「**時間軸**」。建議先把檔名照順序編號（`1.png`、`2.png`…`10.png`），排序方式和 Finder、檔案總管相同，`10` 會排在 `9` 後面。在時間軸上可以拖曳排序、用 ◀ ▶ 微調、用 ✕ 移除，也能「**依檔名排序**」、「**反轉順序**」、設定「**每格時間**」，最後按「**建立動畫**」。
- 「**清除**」會移除這個模式的游標。

<p align="center"><img src="windows/docs/images/tw/timeline.png" width="680" alt="時間軸"></p>

### 4. 大小與繪製風格

- **macOS：**「**02 顯示大小**」設定這個模式的大小（8–128 pt）。「**套用所有模式尺寸**」會把大小套用到其他模式，「**重設為 32 pt**」回到預設值。
- **Windows：**「**02 Windows 指標大小**」是 Windows 所有指標共用的大小（32–256 px），和「**設定 → 協助工具 → 滑鼠指標**」是同一個設定。
- 「**繪製風格**」決定游標怎麼畫，每個模式各自設定：

| 風格 | 效果 |
| --- | --- |
| 高解析 | 平滑縮放，邊緣柔和（預設） |
| 像素感 | 用較粗的格子畫（一格 2 pt／px），看得到一格一格的方塊 |
| 鋸齒邊 | 內部平滑，但每個像素不是實心就是透明，邊緣像舊式游標一樣呈階梯狀 |

預覽會照選擇的風格顯示，和套用後一模一樣。

### 5. 定位點

**定位點**是游標真正點擊的位置。在「**03 定位點**」：

- 在預覽上拖曳十字，或輸入 **X**、**Y**（從圖片左上角算起）。
- 「**使用 ANI 預設**」（Windows：「**使用檔案預設**」）會回到檔案裡記錄的定位點。
- 預覽下方的「**顯示定位點**」可以開關十字。

「**校正**」會幫你找出正確的定位點：

1. 按「**校正**」。在打開的區域裡，滑鼠會換成你正在編輯的游標，大小和套用後一樣。
2. 把你看到的尖端對準每個點點的中心，然後點一下。總共 5 個點；離點點太遠的點擊不會計入。
3. 程式會平均每次的誤差（去掉差最多的一次），顯示誤差和修正後的 X／Y。
4. 按「**使用這個定位點**」，再按「**套用主題**」。

<p align="center"><img src="macos/docs/images/zh-Hant/calibrate.jpg" width="760" alt="定位點校正"></p>

### 6. 去背

在「**04 去背**」：

- 「**自動去背**」會移除背景。macOS 版用 Vision 偵測主體；Windows 版以及偵測不到主體時，會移除邊緣的單色背景。
- 「**魔術棒**」會放大預覽並顯示透明棋盤格。點一個顏色，就會從每一格移除這個顏色；被包住的區域請分別點一下。「**容許度**」決定顏色要多接近才算同一色。完成後再按一次「**魔術棒**」。
- 「**還原原圖**」會回到去背前的樣子。

<p align="center"><img src="macos/docs/images/zh-Hant/wand.jpg" width="760" alt="魔術棒"></p>

### 7. 套用、復原與恢復原生外觀

右下角的按鈕：

- 「**套用主題**」（macOS 按 <kbd>⌘</kbd> <kbd>↩</kbd>，Windows 按 <kbd>Ctrl</kbd> + <kbd>Enter</kbd>）會把系統換成這個主題。
- 「**復原上次變更**」會讓系統回到這個主題上次套用之前的樣子。
- 「**恢復 macOS 原生外觀**」／「**恢復 Windows 原生外觀**」會把所有游標（Windows 還有指標大小）改回系統預設。

## 設定、佈景主題、關於與問題回報

按右上角的「**設定**」（macOS 也可以按 <kbd>⌘</kbd> <kbd>,</kbd>）、「**佈景主題**」，或側欄底部的「**關於**」，都會打開設定視窗。視窗裡有四個分頁：

| 分頁 | 內容 |
| --- | --- |
| **設定** | 外觀（跟隨系統、淺色、深色）與語言 |
| **佈景主題** | App 圖示底色與強調色 |
| **關於** | 版本、AniOnMac 原版、維護者、專案頁面與「**檢查更新**」 |
| **問題回報** | 回報問題時要附上的資訊，以及開啟 GitHub Issues 的按鈕 |

<p align="center">
  <img src="macos/docs/images/zh-Hant/settings.jpg" width="420" alt="設定分頁">
  <img src="macos/docs/images/zh-Hant/colors.jpg" width="420" alt="佈景主題分頁">
</p>

**佈景主題**

- **App 圖示底色：** 卡士達、蜂蜜、杏桃、焦糖、草莓、奶油，或「**自訂**」。執行時會換掉 Dock 上的圖示（macOS），或標題列和工作列上的圖示（Windows）；Finder 和檔案總管裡的圖示維持預設。
- **強調色：**「**預設**」（內建的布丁配色）、同樣的幾種顏色，或「**自訂**」。按鈕、分頁、標題和連結都會用這個顏色；文字顏色會自動調深或調淺，淺色與深色模式都清楚好讀。

<p align="center"><img src="macos/docs/images/zh-Hant/main-dark.jpg" width="760" alt="深色模式"></p>

**更新：**「**檢查更新**」（側欄、「關於」分頁，或 macOS 的 App 選單）會到 GitHub 檢查有沒有新版本。

## 疑難排解

| 問題 | 處理方式 |
| --- | --- |
| macOS：「Apple 無法驗證 CHA Cursor」 | 照[允許第一次開啟](#允許第一次開啟)的步驟操作。 |
| macOS：「CHA Cursor 已損毀，無法打開」 | 下載的檔案還被隔離。在「終端機」執行 `xattr -dr com.apple.quarantine "/Applications/CHA Cursor.app"`，再重新打開。 |
| macOS：Dock 或 Finder 還是舊圖示 | 執行 `killall Dock Finder`，或把 App 從 Dock 移除後再放回去。 |
| Windows：「Windows 已保護您的電腦」 | 按「**其他資訊**」，再按「**仍要執行**」。 |
| Windows：程式被封鎖，沒有辦法執行 | 「智慧型應用程式控制」已開啟，請看[在 Windows 安裝](#在-windows-安裝)的說明。 |
| Windows：顯示「無法讀取」某張圖片 | Windows 沒有這種格式的解碼器。到 Microsoft Store 安裝 HEIF、AVIF 或 JPEG XL 影像延伸模組，或先把圖片轉成 PNG。 |
| 某個 App 裡游標沒有變 | 有些 App 會自己畫游標。換到別的 App，或重新開啟那個 App。 |
| 套用後怪怪的 | 按「**復原上次變更**」，或「**恢復 macOS／Windows 原生外觀**」。 |

## 資料存放位置與移除

| | macOS | Windows |
| --- | --- | --- |
| 資料夾 | `~/Library/Application Support/AniOnMac/` | `%LOCALAPPDATA%\PurinPointer\` |
| 內容 | `library.json`（主題與設定）、`assets/`（匯入的游標）、`previews/`、`backups/`（每個主題一份系統備份） | `library.json`、`assets\`、`cursors\`（Windows 實際使用的檔案）、`backups\` |

資料夾沿用舊版的名稱，這樣原本的主題和已套用的游標才能繼續使用。

**移除：** 先按「**恢復 macOS／Windows 原生外觀**」，再結束 CHA Cursor。macOS 把 App 丟到垃圾桶；Windows 刪除放 `CHA-Cursor.exe` 的資料夾。如果也要刪除主題，再刪掉上面的資料夾。

## 從原始碼建置

| 版本 | 需要 | 指令 |
| --- | --- | --- |
| macOS | Xcode 或 Command Line Tools | `sh macos/development/build.sh`，接著 `sh macos/development/test.sh`；`sh macos/development/package.sh` 會打包 DMG 與 ZIP |
| Windows | [.NET 10 SDK](https://dotnet.microsoft.com/download) | `cd windows`，然後 `dotnet run --project src/ChaCursor` 和 `dotnet run --project tests/ChaCursor.Tests` |

**文件截圖：** Mac 版的截圖是在各語言下手動拍的；Windows 版在 `windows` 資料夾執行 `dotnet run --project src/ChaCursor -- --screenshots docs/images`。它會在暫存資料夾建立示範主題，把每個畫面用五種語言截圖存到 `windows/docs/images/<語言>/`，然後自動結束，不會更改你的游標。執行時（大約一分鐘）請不要動滑鼠。

更多說明：[macOS 說明](macos/README.tw.md) · [Windows 說明](windows/README.tw.md) · [Windows 操作手冊](windows/docs/user-guide.tw.md) · [Windows 工程說明](windows/docs/engineering.tw.md)

```text
CHA-Cursor/
├── macos/     # Mac 版（SwiftUI、Objective-C、shell 建置腳本）
├── windows/   # Windows 版（C#／WPF、.NET 10）
└── tools/     # 從同一張 logo 產生 macOS 和 Windows 的圖示
```

## 問題回報

遇到問題或有建議，歡迎到 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) 開一則 issue，或使用設定視窗的「**問題回報**」分頁。請附上：

- 使用的是 macOS 還是 Windows、系統版本，以及 Mac 機型（Apple Silicon 或 Intel）或 Windows 版本（x64 或 ARM）
- 做了哪些步驟、預期和實際的結果
- 截圖，或有問題的游標檔、圖片

## 致謝與授權

以 **lx3211** 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 為基礎。
由**布丁老師(YC)**持續維護中 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

[GPL-3.0](LICENSE)
