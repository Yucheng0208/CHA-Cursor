<div align="center">

<img src="docs/images/icon.png" width="112" alt="CHA Cursor 图标">

# CHA Cursor

Chest Hair Apartment Cursor，以 [AniOnMac](https://github.com/lx3211/AniOnMac) 为基础

**Mac 专属的动态光标工作室**

导入 `.ani`、PNG、GIF，一键去背景、调整大小与定位点，打造独一无二的鼠标光标

[![macOS 14+](https://img.shields.io/badge/macOS-14%2B-000000?logo=apple&logoColor=white)](#compatibility)
[![Universal](https://img.shields.io/badge/Apple%20Silicon%20%2B%20Intel-Universal-F2A33A)](#compatibility)
[![Release](https://img.shields.io/github/v/release/Yucheng0208/CHA-Cursor?color=8B5A2B)](https://github.com/Yucheng0208/CHA-Cursor/releases/latest)

[English](README.md) · [繁體中文（臺灣）](README.tw.md) · **简体中文** · [日本語](README.ja.md) · [한국어](README.ko.md)

<img src="docs/images/zh-Hans/main-dark.jpg" width="880" alt="CHA Cursor 深色模式主画面">

</div>

---

## 特色

| | |
| --- | --- |
| **什么都能用** | Windows `.ani`、单张 PNG／JPG、会动的 GIF（也支持 APNG／WebP），或整个文件夹的编号图片 |
| **时间轴** | 多张图片会先打开时间轴：拖动排序、用 ◀ ▶ 微调、移除不要的格、设置每格时间，并实时预览 |
| **去背景工具** | **自动去背景**用 macOS Vision 检测主体；**魔棒**点哪个颜色就移除哪个 |
| **精准定位点** | 在 1:1 预览上拖动或输入 X／Y，动画、速度与定位点永远保持同步 |
| **定位点校准** | 用你自己的光标依次点 5 个圆点，程序会量出尖端偏了多少并自动修正定位点 |
| **绘制风格** | 每个模式各自选择：**高分辨率**（边缘平滑）、**像素感**（看得到一格一格的方块）或**锯齿边**（像旧式光标的硬边） |
| **配色** | 在设置窗口（<kbd>⌘</kbd> <kbd>,</kbd>）选择 App 图标底色和强调色，可以从布丁色系挑选，也能自定义任何颜色 |
| **主题管理** | 主题自动编号，当前应用的主题有“使用中”标签，自动保存并可撤销上一步 |
| **浅色与深色** | 跟随系统或自行选择，深色模式采用布丁风格的焦糖棕与卡士达黄 |
| **五种语言** | 繁體中文（臺灣）、简体中文、English、日本語、한국어，默认跟随系统，连菜单栏也一起切换 |
| **检查更新** | 到 GitHub 检查是否有新版本与新的推送 |

## 安装

1. 从 [**Releases**](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) 下载 **`CHA-Cursor-macOS-universal.dmg`**。
2. 双击 DMG，在打开的窗口里把 **CHA Cursor** 拖到“**应用程序**”文件夹。
3. 退出磁盘映像：在 访达边栏按 **CHA Cursor** 旁的退出按钮（或拖到垃圾桶）。
4. 从“**应用程序**”文件夹或启动台 打开 **CHA Cursor**。

### 允许第一次打开

CHA Cursor 没有经过 Apple 公证，所以第一次打开时 macOS 会挡下来：

1. 出现“Apple 无法验证 CHA Cursor”的消息时，按“**完成**”（不要丢到垃圾桶）。
2. 打开“**系统设置 → 隐私与安全性**”，向下滚动到“**安全性**”。
3. 在“已阻止 CHA Cursor 以保护你的 Mac”旁边，按“**仍要打开**”。
4. 输入密码或使用 Touch ID 确认，再在接着出现的对话框按“**仍要打开**”。

之后 CHA Cursor 就能正常打开。Apple 官方说明：[打开来自未识别开发者的 Mac App](https://support.apple.com/zh-cn/102445)。

> [!TIP]
> 如果 macOS 显示 App“**已损坏，无法打开**”，代表下载的文件还被隔离。在“终端”运行下面这行，再重新打开 App：
> `xattr -dr com.apple.quarantine "/Applications/CHA Cursor.app"`

更新时，先退出 CHA Cursor，再用新版替换“应用程序”里的旧版即可，主题设置都会保留。另外也有 ZIP 版（`CHA-Cursor-macOS-universal.zip`）：解压后把 `CHA Cursor.app` 移到“应用程序”，其余步骤相同。

## 快速开始

1. 在上方选择模式：**普通光标**、**链接选择**、**文本选择**或**等待状态**。
2. 拖入 `.ani`、PNG、GIF 或一整个图片文件夹。
3. 调整大小、绘制风格、定位点与去背景，按下“**应用主题**”（<kbd>⌘</kbd> <kbd>↩</kbd>）。

## 制作光标

### 用图片制作

- **一张图片**：做成静态光标
- **一个 GIF**：保留原本的每一格与速度；超过 24 格会平均采样成 24 格，总长度不变
- **多张图片或文件夹**：会先打开时间轴。建议先把文件名照顺序编好号码（`1.png`、`2.png`…`10.png`），排序方式和 Finder 相同，`10` 会排在 `9` 后面；在时间轴上也能随时调整顺序

<div align="center"><img src="docs/images/timeline.jpg" width="680" alt="时间轴：调整图片顺序"></div>

### 去背景

在定位点设置下方的“**04 去背景**”：

- **自动去背景**：用 macOS Vision 检测主体；检测不到时（例如扁平图标、像素画）改为移除边缘底色
- **魔棒**：预览会放大并显示透明棋盘格，点要移除的颜色，相连的相近颜色就会被移除；被包住的区域请分别点一下。**容差**决定颜色要多接近才算同一色
- **还原原图**：回到去背景前的样子

所有来源都会保留动画顺序、速度与定位点

<div align="center"><img src="docs/images/zh-Hans/wand.jpg" width="760" alt="魔棒去背景"></div>

### 定位点校准

定位点是光标真正点击的位置。如果点下去的位置和你看到的尖端有点偏差，按“**03 定位点**”旁的“**校准**”：

1. 在校准区域里，鼠标会换成你正在编辑的光标，大小和应用后一样。
2. 把你看到的尖端对准每个圆点的中心后点一下，总共 5 个点；离圆点太远的点击不会计入。
3. 程序会平均每次的误差（去掉差最多的一次），显示误差与修正后的 X／Y。
4. 按“**使用这个定位点**”，再按“**应用主题**”。

### 绘制风格

在“**02 显示大小**”下方，每个模式可以各自选择：

| 风格 | 效果 |
| --- | --- |
| 高分辨率 | 平滑缩放，边缘柔和（默认） |
| 像素感 | 用较粗的格子画（一格 2 pt），看得到一格一格的方块 |
| 锯齿边 | 内部平滑，但每个像素不是实心就是透明，边缘呈阶梯状 |

预览和校准时的光标都会照选择的风格显示，和应用后一模一样。

### 光标模式

| 模式 | 什么时候出现 |
| --- | --- |
| 普通光标 | 一般的鼠标指针 |
| 链接选择 | 移到链接或可交互的控件上（不是按下鼠标的状态） |
| 文本选择 | 选择文本时 |
| 等待状态 | macOS 或 App 忙碌时，由系统决定何时出现 |

只会应用你有设置的模式，其他维持原样；随时可以按“**恢复 macOS 原生外观**”把四种光标换回 Apple 原本的样子

## 从源代码构建

```sh
xcode-select --install          # 尚未安装 Command Line Tools 时
sh development/build.sh         # 构建 CHA Cursor.app（arm64 + x86_64）
sh development/test.sh          # 转换、光标与 App 状态测试
sh development/package.sh       # 打包成发布用的 ZIP
```

> [!TIP]
> 如果构建时出现 `external macro implementation type 'SwiftUIMacros.StateMacro' could not be found`，代表 Command Line Tools 的 SDK 缺少 SwiftUI 插件。安装 Xcode，或改用较旧的 SDK 构建：
> `SDKROOT=/Library/Developer/CommandLineTools/SDKs/MacOSX26.5.sdk sh development/build.sh`

## <a id="compatibility"></a>兼容性

| 项目 | 状态 |
| --- | --- |
| 最低系统 | macOS 14 Sonoma |
| Apple Silicon | 已在 macOS 26 测试 |
| Intel | 包含原生 x86_64 版本，尚未在真机测试 |
| macOS 14／15 | 支持旧版光标名称，尚未在真机测试 |
| macOS 26 以后 | 使用 ArrowS／IBeamS 光标名称 |
| 动画 | 每个光标最多 24 格（WindowServer 限制） |

## 数据存放位置

全部存放在 `~/Library/Application Support/AniOnMac/`：

| 路径 | 内容 |
| --- | --- |
| `library.json` | 主题、语言、外观与当前使用中的主题 |
| `assets/` | 导入的光标副本，源文件可以移动或删除 |
| `previews/` | 动画预览帧 |
| `backups/` | 每个主题一份系统光标备份，供“**撤销上次更改**”使用 |
| `native-reset-recovery.cape` | 上次“**恢复 macOS 原生外观**”之前的光标状态 |

## 项目结构

```text
macos/
├── README.md / README.tw.md / README.zh-Hans.md / README.ja.md / README.ko.md
├── docs/images/               # README 使用的图片
└── development/
    ├── app/
    │   ├── Studio.swift       # 主题、保存、应用、撤销、更新与去背景
    │   └── Views.swift        # 界面、时间轴与动画预览
    ├── native/
    │   ├── ANIConverter.swift # ANI／图片／GIF 解码、组成动画与去背景
    │   ├── cursorctl.m        # 注册系统光标、备份与验证
    │   ├── native_defaults.h  # 读取 Apple 原生光标图
    │   └── CursorRefresh.m    # 实时刷新与按钮光标
    ├── resources/             # en／zh-Hant／zh-Hans／ja／ko 翻译与 App 图标
    ├── tests/                 # 转换、光标与 App 状态测试
    ├── build.sh · test.sh · package.sh
    └── tools/                 # 图标生成工具
```

要添加语言，只要在 `development/resources/` 加一个含 `languageName` 的 `<语言代码>.json`，App 就会自动列出

## 问题反馈

遇到问题或有建议，欢迎到 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) 提交 issue。附上 macOS 版本、Mac 机型（Apple Silicon 或 Intel）、操作步骤，能的话再加上截图或光标文件，会更快找到原因。也可以从菜单栏的“**帮助 → 问题反馈**”或“**关于**”窗口前往。

---

<div align="center">

作者 **[lx3211](https://github.com/lx3211)** · [github.com/lx3211/AniOnMac](https://github.com/lx3211/AniOnMac)

由**布丁老師(YC)**持续维护中 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

</div>
