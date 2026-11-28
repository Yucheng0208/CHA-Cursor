<p align="center">
  <img src="docs/images/logo.png" alt="CHA Cursor" width="200">
</p>

<h1 align="center">CHA Cursor</h1>

<p align="center">
  <b>Chest Hair Apartment Cursor</b><br>
  macOS 与 Windows 的动画光标工作室
</p>

<p align="center">
  <a href="README.md">English</a> · <a href="README.tw.md">繁體中文</a> · <b>简体中文</b> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a>
</p>

---

CHA Cursor 能把图片、GIF 和光标文件变成你专属的鼠标光标：导入文件、一键去背景、把定位点放到尖端、选择绘制风格，就能应用。它以 lx3211 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 为基础，加入新功能并改名，同时支持 macOS 和 Windows。

<p align="center"><img src="macos/docs/images/zh-Hans/main.jpg" width="880" alt="CHA Cursor 的 macOS 版"></p>

## 目录

- [规格](#规格)
- [在 macOS 安装](#在-macos-安装)
- [在 Windows 安装](#在-windows-安装)
- [使用方式](#使用方式)
- [设置、布景主题、关于与问题反馈](#设置布景主题关于与问题反馈)
- [疑难排解](#疑难排解)
- [数据存放位置与卸载](#数据存放位置与卸载)
- [从源代码构建](#从源代码构建)
- [问题反馈](#问题反馈)
- [致谢与授权](#致谢与授权)

## 规格

| | macOS | Windows |
| --- | --- | --- |
| 版本 | 2.0.0 | 2.0.0 |
| 系统需求 | macOS 14 Sonoma 及以上 | Windows 10 或 Windows 11 |
| 处理器 | Apple Silicon 与 Intel（同一个 Universal App） | x64（Intel／AMD）与 ARM64（例如 Snapdragon） |
| 下载文件 | `CHA-Cursor-macOS-universal.dmg`（或 `.zip`） | `CHA-Cursor-win-x64.zip`／`CHA-Cursor-win-arm64.zip` |
| 安装方式 | 拖到“应用程序” | 解压后运行 `CHA-Cursor.exe`，免安装，也不用另外安装 .NET |
| 签名 | 本地签名（ad-hoc），未经 Apple 公证 | 没有代码签名 |
| 管理员权限 | 不需要 | 不需要（只改当前用户的设置，不会跳出 UAC） |
| 可以更换的光标 | 普通光标、链接选择、文本选择、等待状态 | 普通光标、链接选择、文本选择、等待状态，另外 13 种在“更多指针”里（包含“后台运行”） |
| 光标大小 | 每个模式各自设置，8–128 pt | 所有指针共用一个大小，32–256 px（和 Windows“设置”里的是同一个） |
| 动画 | 每个光标最多 24 帧（macOS WindowServer 的限制） | 没有帧数限制 |
| 界面语言 | 繁體中文、简体中文、English、日本語、한국어 | 繁體中文、简体中文、English、日本語、한국어 |

**支持的文件格式**

| 类型 | macOS | Windows |
| --- | --- | --- |
| 光标文件 | `.ani` | `.ani`、`.cur`、`.ico` |
| 静态图片 | PNG、JPEG、HEIC／HEIF、AVIF、WebP、TIFF、BMP、ICO、ICNS、PSD、TGA、JPEG 2000、OpenEXR，以及 macOS 能打开的其他图片格式 | PNG、JPEG、BMP、TIFF、GIF、JPEG XR、DDS、WebP（Windows 11 内置）；HEIC／HEIF、AVIF、JPEG XL 需要从 Microsoft Store 安装免费的图像扩展 |
| 动画图片 | GIF、APNG、动态 WebP 会保留原本每帧的时间 | GIF 会保留原本每帧的时间 |
| 连续图片 | 多张图片或按编号命名的图片文件夹，会合成一个动画 | 多张图片或按编号命名的图片文件夹，会合成一个动画 |

可导入最大 4096 × 4096 px 的图片，每个光标最大保存为 256 px。

## 在 macOS 安装

1. 从 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) 下载 **`CHA-Cursor-macOS-universal.dmg`**。
2. 双击 DMG，在打开的窗口里把 **CHA Cursor** 拖到“**应用程序**”文件夹。
3. 退出磁盘映像：在访达边栏点按 **CHA Cursor** 旁的退出按钮。
4. 从“**应用程序**”文件夹或启动台打开 **CHA Cursor**。

### 允许第一次打开

CHA Cursor 没有经过 Apple 公证，第一次打开时 macOS 会拦下：

1. 出现“Apple 无法验证 CHA Cursor”的消息时，点击“**完成**”，不要移到废纸篓。
2. 打开“**系统设置 → 隐私与安全性**”，向下滚动到“**安全性**”。
3. 在“已阻止 CHA Cursor 以保护你的 Mac”旁边，点击“**仍要打开**”。
4. 输入密码或使用 Touch ID 确认，再在接着出现的对话框点击“**仍要打开**”。

之后 CHA Cursor 就能正常打开。Apple 官方说明：[打开来自未识别开发者的 Mac App](https://support.apple.com/zh-cn/102445)。

**更新：** 退出 CHA Cursor，再用新版替换“应用程序”里的旧版，主题都会保留。

ZIP 版（`CHA-Cursor-macOS-universal.zip`）也一样：解压后把 `CHA Cursor.app` 移到“应用程序”，再按上面的步骤操作。

## 在 Windows 安装

1. 从 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) 下载 ZIP：
   - `CHA-Cursor-win-x64.zip`：大多数电脑（Intel 或 AMD）
   - `CHA-Cursor-win-arm64.zip`：ARM 笔记本（例如 Snapdragon）
2. 在 ZIP 上右键点击选择“**全部解压缩**”，解压到一个会保留的文件夹（例如 `文档\CHA Cursor`）。
3. 运行 `CHA-Cursor.exe`。
4. 如果出现“**Windows 已保护你的电脑**”，点击“**更多信息**”，再点击“**仍要运行**”。这是因为程序没有代码签名。

**更新：** 关闭 CHA Cursor，用新的 `CHA-Cursor.exe` 替换旧的即可，主题都会保留。

<p align="center"><img src="windows/docs/images/zh-Hans/main.png" width="880" alt="CHA Cursor 的 Windows 版"></p>

> [!IMPORTANT]
> Windows 11 打开“**智能应用控制**”时，会直接阻止没有签名的程序，也不会出现“仍要运行”。这时可以自己从源代码构建（见[从源代码构建](#从源代码构建)），或在没有打开这个功能的电脑上使用。

## 使用方式

主窗口左边是你的主题，右边是编辑区。所有变更都会自动保存。

### 1. 主题

- 一个**主题**就是一整套光标。用列表上方的按钮添加、复制当前的主题或删除。
- 点编辑区最上方的主题名称就能改名。
- 当前应用到系统的主题会标示“**使用中**”。

### 2. 选择模式

用上方的标签页选要编辑的光标：“**普通光标**”、“**链接选择**”、“**文本选择**”或“**等待状态**”。

- “等待状态”会在系统或 App 忙碌时出现，什么时候出现由系统决定。
- Windows 版的其他 13 种指针（帮助选择、精确选择、不可用、各种调整大小的箭头、后台运行等）在“**更多指针**”里。“后台运行”在你另外设置之前，会沿用“等待状态”的光标。
- 只有填入光标的模式会被应用，其他保持原样。

<p align="center"><img src="windows/docs/images/zh-Hans/more-pointers.png" width="680" alt="Windows 版的更多指针"></p>

### 3. 导入光标

在“**01 导入光标**”，把文件拖到虚线区，或点击“**选择文件或文件夹…**”，也可以粘贴完整路径再点击“**导入**”。

- **一张图片**：做成静态光标。
- **一个 GIF、APNG 或动态 WebP**：保留原本的每一帧与时间。
- **多张图片或一个文件夹**：会先打开“**时间轴**”。建议先把文件名按顺序编号（`1.png`、`2.png`…`10.png`），排序方式和 访达、文件资源管理器相同，`10` 会排在 `9` 后面。在时间轴上可以拖动排序、用 ◀ ▶ 微调、用 ✕ 移除，也能“**按文件名排序**”、“**反转顺序**”、设置“**每帧时间**”，最后点击“**创建动画**”。
- “**清除**”会移除这个模式的光标。

<p align="center"><img src="windows/docs/images/zh-Hans/timeline.png" width="680" alt="时间轴"></p>

### 4. 大小与绘制风格

- **macOS：**“**02 显示大小**”设置这个模式的大小（8–128 pt）。“**应用到所有模式的尺寸**”会把大小应用到其他模式，“**重置为 32 pt**”回到默认值。
- **Windows：**“**02 Windows 指针大小**”是 Windows 所有指针共用的大小（32–256 px），和“**设置 → 辅助功能 → 鼠标指针**”是同一个设置。
- “**绘制风格**”决定光标怎么画，每个模式各自设置：

| 风格 | 效果 |
| --- | --- |
| 高分辨率 | 平滑缩放，边缘柔和（默认） |
| 像素感 | 用较粗的格子画（一格 2 pt／px），看得到一格一格的方块 |
| 锯齿边 | 内部平滑，但每个像素不是实心就是透明，边缘像旧式光标一样呈阶梯状 |

预览会按选择的风格显示，和应用后一模一样。

### 5. 定位点

**定位点**是光标真正点击的位置。在“**03 定位点**”：

- 在预览上拖动十字，或输入 **X**、**Y**（从图片左上角算起）。
- “**使用 ANI 默认值**”（Windows：“**使用文件默认值**”）会回到文件里记录的定位点。
- 预览下方的“**显示定位点**”可以开关十字。

“**校准**”会帮你找出正确的定位点：

1. 点击“**校准**”。在打开的区域里，鼠标会换成你正在编辑的光标，大小和应用后一样。
2. 把你看到的尖端对准每个圆点的中心，然后点一下。总共 5 个点；离圆点太远的点击不会计入。
3. 程序会平均每次的误差（去掉差最多的一次），显示误差和修正后的 X／Y。
4. 点击“**使用这个定位点**”，再点击“**应用主题**”。

<p align="center"><img src="macos/docs/images/zh-Hans/calibrate.jpg" width="760" alt="定位点校准"></p>

### 6. 去背景

在“**04 去背景**”：

- “**自动去背景**”会移除背景。macOS 版用 Vision 检测主体；Windows 版以及检测不到主体时，会移除边缘的单色背景。
- “**魔棒**”会放大预览并显示透明棋盘格。点一个颜色，就会从每一帧移除这个颜色；被包住的区域请分别点一下。“**容差**”决定颜色要多接近才算同一色。完成后再点击一次“**魔棒**”。
- “**恢复原图**”会回到去背景前的样子。

<p align="center"><img src="macos/docs/images/zh-Hans/wand.jpg" width="760" alt="魔棒"></p>

### 7. 应用、撤销与恢复原生外观

右下角的按钮：

- “**应用主题**”（macOS 按 <kbd>⌘</kbd> <kbd>↩</kbd>，Windows 按 <kbd>Ctrl</kbd> + <kbd>Enter</kbd>）会把系统换成这个主题。
- “**撤销上次更改**”会让系统回到这个主题上次应用之前的样子。
- “**恢复 macOS 原生外观**”／“**恢复 Windows 原生外观**”会把所有光标（Windows 还有指针大小）改回系统默认。

## 设置、布景主题、关于与问题反馈

点击右上角的“**设置**”（macOS 也可以按 <kbd>⌘</kbd> <kbd>,</kbd>）、“**布景主题**”，或侧栏底部的“**关于**”，都会打开设置窗口。窗口里有四个标签页：

| 标签页 | 内容 |
| --- | --- |
| **设置** | 外观（跟随系统、浅色、深色）与语言 |
| **布景主题** | App 图标底色与强调色 |
| **关于** | 版本、AniOnMac 原版、维护者、项目页面与“**检查更新**” |
| **问题反馈** | 反馈问题时要附上的信息，以及打开 GitHub Issues 的按钮 |

<p align="center">
  <img src="macos/docs/images/zh-Hans/settings.jpg" width="420" alt="设置标签页">
  <img src="macos/docs/images/zh-Hans/colors.jpg" width="420" alt="布景主题标签页">
</p>

**布景主题**

- **App 图标底色：** 卡仕达、蜂蜜、杏桃、焦糖、草莓、奶油，或“**自定义**”。运行时会换掉 Dock 上的图标（macOS），或标题栏和任务栏上的图标（Windows）；访达和文件资源管理器里的图标保持默认。
- **强调色：**“**默认**”（内置的布丁配色）、同样的几种颜色，或“**自定义**”。按钮、标签页、标题和链接都会用这个颜色；文本颜色会自动调深或调浅，浅色与深色模式都清晰易读。

<p align="center"><img src="macos/docs/images/zh-Hans/main-dark.jpg" width="760" alt="深色模式"></p>

**更新：**“**检查更新**”（侧栏、“关于”标签页，或 macOS 的 App 菜单）会到 GitHub 检查有没有新版本。

## 疑难排解

| 问题 | 处理方式 |
| --- | --- |
| macOS：“Apple 无法验证 CHA Cursor” | 按照[允许第一次打开](#允许第一次打开)的步骤操作。 |
| macOS：“CHA Cursor 已损坏，无法打开” | 下载的文件还被隔离。在“终端”运行 `xattr -dr com.apple.quarantine "/Applications/CHA Cursor.app"`，再重新打开。 |
| macOS：Dock 或访达 还是旧图标 | 运行 `killall Dock Finder`，或把 App 从 Dock 移除后再放回去。 |
| Windows：“Windows 已保护你的电脑” | 点击“**更多信息**”，再点击“**仍要运行**”。 |
| Windows：程序被阻止，没有办法运行 | “智能应用控制”已打开，请看[在 Windows 安装](#在-windows-安装)的说明。 |
| Windows：显示“无法读取”某张图片 | Windows 没有这种格式的解码器。到 Microsoft Store 安装 HEIF、AVIF 或 JPEG XL 图像扩展，或先把图片转成 PNG。 |
| 某个 App 里光标没有变 | 有些 App 会自己画光标。换到别的 App，或重新打开那个 App。 |
| 应用后有问题 | 点击“**撤销上次更改**”，或“**恢复 macOS／Windows 原生外观**”。 |

## 数据存放位置与卸载

| | macOS | Windows |
| --- | --- | --- |
| 文件夹 | `~/Library/Application Support/AniOnMac/` | `%LOCALAPPDATA%\PurinPointer\` |
| 内容 | `library.json`（主题与设置）、`assets/`（导入的光标）、`previews/`、`backups/`（每个主题一份系统备份） | `library.json`、`assets\`、`cursors\`（Windows 实际使用的文件）、`backups\` |

文件夹沿用旧版的名称，这样原本的主题和已应用的光标才能继续使用。

**卸载：** 先点击“**恢复 macOS／Windows 原生外观**”，再退出 CHA Cursor。macOS 把 App 移到废纸篓；Windows 删除放 `CHA-Cursor.exe` 的文件夹。如果也要删除主题，再删掉上面的文件夹。

## 从源代码构建

| 版本 | 需要 | 命令 |
| --- | --- | --- |
| macOS | Xcode 或 Command Line Tools | `sh macos/development/build.sh`，接着 `sh macos/development/test.sh`；`sh macos/development/package.sh` 会打包 DMG 与 ZIP |
| Windows | [.NET 10 SDK](https://dotnet.microsoft.com/download) | `cd windows`，然后 `dotnet run --project src/ChaCursor` 和 `dotnet run --project tests/ChaCursor.Tests` |

**文档截图：** Mac 版的截图是在各语言下手动拍的；Windows 版在 `windows` 文件夹运行 `dotnet run --project src/ChaCursor -- --screenshots docs/images`。它会在临时文件夹创建示例主题，把每个画面用五种语言截图存到 `windows/docs/images/<语言>/`，然后自动退出，不会更改你的光标。运行时（大约一分钟）请不要动鼠标。

更多说明：[macOS 说明](macos/README.zh-Hans.md) · [Windows 说明](windows/README.zh-Hans.md) · [Windows 操作手册（繁体中文）](windows/docs/user-guide.tw.md) · [Windows 工程说明（繁体中文）](windows/docs/engineering.tw.md)

```text
CHA-Cursor/
├── macos/     # Mac 版（SwiftUI、Objective-C、shell 构建脚本）
├── windows/   # Windows 版（C#／WPF、.NET 10）
└── tools/     # 从同一张 logo 产生 macOS 和 Windows 的图标
```

## 问题反馈

遇到问题或有建议，欢迎到 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) 提交 issue，或使用设置窗口的“**问题反馈**”标签页。请附上：

- 使用的是 macOS 还是 Windows、系统版本，以及 Mac 机型（Apple Silicon 或 Intel）或 Windows 版本（x64 或 ARM）
- 做了哪些步骤、预期和实际的结果
- 截图，或有问题的光标文件、图片

## 致谢与授权

以 **lx3211** 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 为基础。
由**布丁老師(YC)**持续维护中 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

[GPL-3.0](LICENSE)
