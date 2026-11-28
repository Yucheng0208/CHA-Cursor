<p align="center">
  <img src="docs/images/logo.png" alt="CHA Cursor" width="200">
</p>

<h1 align="center">CHA Cursor</h1>

<p align="center">
  <b>Chest Hair Apartment Cursor</b><br>
  macOS と Windows のアニメーションカーソル工房
</p>

<p align="center">
  <a href="README.md">English</a> · <a href="README.tw.md">繁體中文</a> · <a href="README.zh-Hans.md">简体中文</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a>
</p>

---

画像や GIF、カーソルファイルから自分だけのマウスポインターを作れます。読み込んで、ワンクリックで背景を削除し、ホットスポットを置き、描画スタイルを選んで適用するだけです。CHA Cursor は lx3211 による [AniOnMac](https://github.com/lx3211/AniOnMac) をもとに新機能を加えて改名した新しいバージョンで、macOS と Windows の両方に対応しています。

## エディション

| エディション | ダウンロード | 動作環境 | 説明 |
| --- | --- | --- | --- |
| macOS | `CHA-Cursor-macOS-universal.dmg` | macOS 14 以降、Apple シリコンまたは Intel | [macOS の説明](macos/README.ja.md) |
| Windows | `CHA-Cursor-win-x64.zip`／`CHA-Cursor-win-arm64.zip` | Windows 10 または 11、x64 または ARM | [Windows の説明](windows/README.ja.md) |

どちらも [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases) からダウンロードできます。2 つのエディションは同じバージョン番号（現在は v2.0.0）で、同じリリースで公開されます。macOS は DMG、Windows は ZIP です。

## 機能

- テーマの自動保存、「使用中」タグ、ワンクリックで元に戻す
- さまざまな素材：`.ani`、`.cur`、PNG、JPG、アニメーション GIF、番号付き画像のフォルダー
- タイムラインでコマを並べ替え、コマの時間を設定してライブプレビュー
- 背景の削除：自動、または任意の色を消す自動選択ツール
- ドラッグや X／Y でホットスポットを調整。さらに**ホットスポットの補正**：自分のカーソルで 5 つの点をクリックすると自動で補正
- モードごとの**描画スタイル**：高解像度、ドット絵、ギザギザ
- ライトとダークのテーマ、プリンのオープニングアニメーション
- 設定ウインドウには 4 つのタブがあります：設定、カラー（アプリアイコンの色とアクセントカラーをプリンの色から選ぶか、好きな色を指定）、情報、不具合の報告

## リポジトリ構成

```text
CHA-Cursor/
├── macos/     # Mac 版（SwiftUI、Objective-C、シェルのビルドスクリプト）
├── windows/   # Windows 版（C#／WPF、.NET 10）
└── tools/     # 1 つのロゴから macOS と Windows のアイコンを生成
```

## ビルド

それぞれのフォルダーでビルドします。Mac では `sh macos/development/build.sh` を実行し、Windows 版は .NET 10 SDK をインストールしてから `dotnet run --project windows/src/ChaCursor` を実行します。詳しくは各エディションの説明をご覧ください。

## 不具合の報告

不具合やご要望は [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues) でお知らせください。macOS 版か Windows 版か、バージョンも書いていただき、スクリーンショットやカーソルファイルを添えていただけると助かります。

## クレジット

**lx3211** による [AniOnMac](https://github.com/lx3211/AniOnMac) がベースです。  
**布丁老師YC** がメンテナンスを続けています · [github.com/Yucheng0208](https://github.com/Yucheng0208)

## ライセンス

[GPL-3.0](LICENSE)
