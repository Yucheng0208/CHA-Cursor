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

把图片、GIF 和光标文件变成你专属的鼠标指针：导入、一键去背景、放好定位点、选择绘制风格就能应用。CHA Cursor 是以 lx3211 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 为基础、加入新功能并改名的新版本，同时支持 macOS 和 Windows。

## 版本

| 版本 | 下载 | 系统要求 | 说明 |
| --- | --- | --- | --- |
| macOS | `CHA-Cursor-macOS-universal.dmg` | macOS 14 及以上，Apple Silicon 或 Intel | [macOS 说明](macos/README.zh-Hans.md) |
| Windows | `CHA-Cursor-win-x64.zip`／`CHA-Cursor-win-arm64.zip` | Windows 10 或 11，x64 或 ARM | [Windows 说明](windows/README.zh-Hans.md) |

两个版本都在 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases) 下载。两个版本共用同一个版本号（目前是 v2.0.0），在同一个 Release 一起发布：Mac 用 DMG，Windows 用 ZIP。

## 功能

- 主题自动保存、标示“使用中”，一键撤销
- 支持多种素材：`.ani`、`.cur`、PNG、JPG、动态 GIF，或按编号命名的图片文件夹
- 时间轴：调整帧顺序、设置每帧时间并实时预览
- 去背景：自动去背景，或用魔棒移除任何颜色
- 拖动或输入 X／Y 调整定位点，还有**定位点校准**：用你自己的指针点 5 个圆点，自动修正定位点
- 每个模式分别选择**绘制风格**：高分辨率、像素感或锯齿边
- 浅色与深色主题，以及布丁开场动画
- 设置窗口有四个标签页：设置、配色（App 图标底色和强调色可以从布丁色系挑选，也能自定义任何颜色）、关于，以及问题反馈

## 仓库结构

```text
CHA-Cursor/
├── macos/     # Mac 版（SwiftUI、Objective-C、shell 构建脚本）
├── windows/   # Windows 版（C#／WPF、.NET 10）
└── tools/     # 从同一张 logo 生成 macOS 和 Windows 的图标
```

## 构建

两个版本分别在各自的文件夹构建：在 Mac 上运行 `sh macos/development/build.sh`；Windows 版先安装 .NET 10 SDK，再运行 `dotnet run --project windows/src/ChaCursor`。详细步骤请看各版本的说明。

## 问题反馈

遇到问题或有建议，欢迎到 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) 提交 issue，并写明你用的是 macOS 还是 Windows 版、哪个版本；附上截图或光标文件会很有帮助。

## 致谢

以 **lx3211** 的 [AniOnMac](https://github.com/lx3211/AniOnMac) 为基础。  
由**布丁老師YC**持续维护中 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

## 许可证

[GPL-3.0](LICENSE)
