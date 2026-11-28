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

CHA Cursor は、画像や GIF、カーソルファイルから自分だけのマウスポインターを作るアプリです。ファイルを読み込み、ワンクリックで背景を削除し、ホットスポットを先端に合わせ、描画スタイルを選んで適用するだけです。lx3211 による [AniOnMac](https://github.com/lx3211/AniOnMac) をもとに新機能を加えて改名した新しいバージョンで、macOS と Windows の両方で使えます。

<p align="center"><img src="macos/docs/images/ja/main.jpg" width="880" alt="macOS 版 CHA Cursor"></p>

## 目次

- [仕様](#仕様)
- [macOS へのインストール](#macos-へのインストール)
- [Windows へのインストール](#windows-へのインストール)
- [使いかた](#使いかた)
- [設定、アプリのテーマ、情報、不具合の報告](#設定アプリのテーマ情報不具合の報告)
- [困ったときは](#困ったときは)
- [データの保存場所とアンインストール](#データの保存場所とアンインストール)
- [ソースからビルド](#ソースからビルド)
- [不具合の報告](#不具合の報告)
- [クレジットとライセンス](#クレジットとライセンス)

## 仕様

| | macOS | Windows |
| --- | --- | --- |
| バージョン | 2.0.0 | 2.0.0 |
| 動作環境 | macOS 14 Sonoma 以降 | Windows 10 または Windows 11 |
| プロセッサ | Apple シリコンと Intel（1 つの Universal アプリ） | x64（Intel／AMD）と ARM64（Snapdragon など） |
| ダウンロード | `CHA-Cursor-macOS-universal.dmg`（または `.zip`） | `CHA-Cursor-win-x64.zip`／`CHA-Cursor-win-arm64.zip` |
| インストール | アプリケーションにドラッグ | 展開して `CHA-Cursor.exe` を実行。インストーラーも .NET の追加インストールも不要 |
| 署名 | アドホック署名。Apple の公証は受けていません | コード署名なし |
| 管理者権限 | 不要 | 不要（現在のユーザーの設定だけを変更し、UAC は表示されません） |
| 変更できるポインター | 通常の選択、リンクの選択、テキスト選択、待ち状態 | 通常の選択、リンクの選択、テキスト選択、待ち状態に加え、*その他のポインター* の 13 種類（*バックグラウンドで作業中* を含む） |
| ポインターのサイズ | モードごとに 8〜128 pt | すべてのポインターで共通の 1 つのサイズ、32〜256 px（Windows の設定と同じ値） |
| アニメーション | 1 カーソルあたり最大 24 コマ（macOS の WindowServer の制限） | コマ数の制限なし |
| 表示言語 | 繁體中文、简体中文、English、日本語、한국어 | 繁體中文、简体中文、English、日本語、한국어 |

**対応ファイル形式**

| 種類 | macOS | Windows |
| --- | --- | --- |
| カーソルファイル | `.ani` | `.ani`、`.cur`、`.ico` |
| 静止画 | PNG、JPEG、HEIC／HEIF、AVIF、WebP、TIFF、BMP、ICO、ICNS、PSD、TGA、JPEG 2000、OpenEXR のほか、macOS で開ける画像形式 | PNG、JPEG、BMP、TIFF、GIF、JPEG XR、DDS、WebP（Windows 11 に標準搭載）。HEIC／HEIF、AVIF、JPEG XL は Microsoft Store の無料の画像拡張機能で対応 |
| アニメーション画像 | GIF、APNG、アニメーション WebP は元のコマの時間を保ちます | GIF は元のコマの時間を保ちます |
| 連番画像 | 複数の画像や番号付き画像のフォルダーを 1 つのアニメーションにします | 複数の画像や番号付き画像のフォルダーを 1 つのアニメーションにします |

読み込める画像は最大 4096 × 4096 px で、各カーソルは最大 256 px で保存されます。

## macOS へのインストール

1. [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) から **`CHA-Cursor-macOS-universal.dmg`** をダウンロードします。
2. DMG をダブルクリックし、開いたウインドウで **CHA Cursor** を **アプリケーション** フォルダにドラッグします。
3. ディスクイメージを取り出します。Finder のサイドバーで **CHA Cursor** の横の取り出しボタンをクリックします。
4. **アプリケーション** フォルダまたは Launchpad から **CHA Cursor** を開きます。

### 初回起動を許可する

CHA Cursor は Apple の公証を受けていないため、初めて開くときは macOS にブロックされます。

1. 「Apple は CHA Cursor を検証できませんでした」と表示されたら、**完了** をクリックします。ゴミ箱には入れないでください。
2. **システム設定 → プライバシーとセキュリティ** を開き、**セキュリティ** までスクロールします。
3. 「Mac を保護するために CHA Cursor がブロックされました」の横の **このまま開く** をクリックします。
4. パスワードまたは Touch ID で確認し、続いて表示されるダイアログで **このまま開く** をクリックします。

次回からは普通に開けます。Apple の説明：[開発元が不明な Mac アプリを開く](https://support.apple.com/ja-jp/102445)

**アップデート：** CHA Cursor を終了し、**アプリケーション** 内の旧版を新しい版で置き換えます。テーマはそのまま残ります。

ZIP 版（`CHA-Cursor-macOS-universal.zip`）も同じです。展開した `CHA Cursor.app` を **アプリケーション** に移動し、上の手順で開きます。

## Windows へのインストール

1. [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest) から ZIP をダウンロードします。
   - `CHA-Cursor-win-x64.zip`：ほとんどの PC（Intel または AMD）
   - `CHA-Cursor-win-arm64.zip`：ARM ノート PC（Snapdragon など）
2. ZIP を右クリックして **すべて展開** を選び、残しておくフォルダー（例：`ドキュメント\CHA Cursor`）に展開します。
3. `CHA-Cursor.exe` を実行します。
4. 「**Windows によって PC が保護されました**」と表示されたら、**詳細情報** をクリックし、**実行** をクリックします。アプリにコード署名がないために表示されます。

**アップデート：** CHA Cursor を閉じ、`CHA-Cursor.exe` を新しいものに置き換えます。テーマはそのまま残ります。

<p align="center"><img src="windows/docs/images/ja/main.png" width="880" alt="Windows 版 CHA Cursor"></p>

> [!IMPORTANT]
> Windows 11 で **スマート アプリ コントロール** がオンの場合、署名のないアプリはそのままブロックされ、「実行」も表示されません。自分でビルドする（[ソースからビルド](#ソースからビルド) を参照）か、スマート アプリ コントロールがオフの PC で使ってください。

## 使いかた

メインウインドウの左にテーマ、右に編集エリアがあります。変更はすべて自動で保存されます。

### 1. テーマ

- **テーマ** はポインター 1 式のまとまりです。一覧の上のボタンで追加、選択中のテーマの複製、削除ができます。
- 編集エリアの一番上のテーマ名をクリックすると名前を変更できます。
- システムに適用中のテーマには **使用中** と表示されます。

### 2. モードを選ぶ

上部のタブで編集するポインターを選びます：**通常の選択**、**リンクの選択**、**テキスト選択**、**待ち状態**。

- **待ち状態** はシステムやアプリが処理中のときに表示されます。いつ表示するかはシステムが決めます。
- Windows 版では、残りの 13 種類のポインター（ヘルプの選択、領域選択、利用不可、各種サイズ変更、バックグラウンドで作業中など）が **その他のポインター** にあります。*バックグラウンドで作業中* は、個別に設定するまで待ち状態のカーソルを使います。
- 設定したモードだけが適用され、ほかはそのまま残ります。

<p align="center"><img src="windows/docs/images/ja/more-pointers.png" width="680" alt="Windows 版のその他のポインター"></p>

### 3. カーソルを読み込む

**01 カーソルを読み込む** で、点線のエリアにファイルをドロップするか、**ファイルまたはフォルダを選択…** をクリックします。完全なパスを貼り付けて **読み込む** をクリックすることもできます。

- **画像 1 枚**：静止カーソルになります。
- **GIF、APNG、アニメーション WebP 1 つ**：元のコマと時間を保ちます。
- **複数の画像やフォルダー**：まず **タイムライン** が開きます。先にファイル名を順番に付けておくと便利です（`1.png`、`2.png`…`10.png`）。並び順は Finder やエクスプローラーと同じなので、`10` は `9` の後になります。タイムラインではドラッグで並べ替え、◀ ▶ で微調整、✕ で削除ができ、**ファイル名順**、**逆順にする**、**1 コマの時間** の設定のあと **アニメーションを作成** をクリックします。
- **クリア** はこのモードのカーソルを削除します。

<p align="center"><img src="windows/docs/images/ja/timeline.png" width="680" alt="タイムライン"></p>

### 4. サイズと描画スタイル

- **macOS：** **02 カーソルサイズ** でこのモードのサイズ（8〜128 pt）を決めます。**すべてのモードに適用** でほかのモードにもコピーし、**32 pt に戻す** で標準に戻します。
- **Windows：** **02 Windows のポインターサイズ** は、Windows のすべてのポインターに共通のサイズ（32〜256 px）です。**設定 → アクセシビリティ → マウス ポインター** と同じ設定です。
- **描画スタイル** はカーソルの描きかたで、モードごとに選べます。

| スタイル | 見た目 |
| --- | --- |
| 高解像度 | なめらかに拡大縮小し、輪郭も柔らかく描きます（標準） |
| ドット絵 | 粗いマス目（1 マス 2 pt／px）で描くので、ドットが見えます |
| ギザギザ | 中はなめらかですが、各ピクセルは不透明か透明のどちらかになり、昔のカーソルのような段々の輪郭になります |

プレビューには、適用後と同じスタイルで表示されます。

### 5. ホットスポット

**ホットスポット** は実際にクリックされる位置です。**03 ホットスポット** で：

- プレビュー上の十字をドラッグするか、**X** と **Y** を入力します（画像の左上からの距離）。
- **ANI の既定値を使用**（Windows：**ファイルの既定値を使用**）で、ファイルに保存されているホットスポットに戻します。
- プレビューの下の **ホットスポットを表示** で十字の表示を切り替えます。

**補正** を使うと、正しいホットスポットを自動で求めます。

1. **補正** をクリックします。開いたエリアの中では、ポインターが編集中のカーソルに変わります。大きさは適用後と同じです。
2. 見えている先端を各点の中心に合わせてクリックします。点は 5 つあり、点から離れすぎたクリックは数えません。
3. ずれの平均（最も外れた 1 回を除く）と、補正後の X／Y が表示されます。
4. **このホットスポットを使う** をクリックし、**テーマを適用** をクリックします。

<p align="center"><img src="macos/docs/images/ja/calibrate.jpg" width="760" alt="ホットスポットの補正"></p>

### 6. 背景を削除

**04 背景を削除** で：

- **自動で削除** は背景を取り除きます。macOS 版は Vision で被写体を見つけます。Windows 版と、被写体が見つからないときは、縁の単色の背景を取り除きます。
- **自動選択ツール** はプレビューを拡大し、透明部分を市松模様で表示します。色をクリックすると、その色を全コマから削除します。囲まれた部分は個別にクリックしてください。**許容値** でどこまで近い色を同じ色とみなすかを決めます。終わったらもう一度 **自動選択ツール** をクリックします。
- **元の画像に戻す** で、削除前の画像に戻します。

<p align="center"><img src="macos/docs/images/ja/wand.jpg" width="760" alt="自動選択ツール"></p>

### 7. 適用、元に戻す、標準に戻す

右下のボタン：

- **テーマを適用**（macOS は <kbd>⌘</kbd> <kbd>↩</kbd>、Windows は <kbd>Ctrl</kbd> + <kbd>Enter</kbd>）で、システムをこのテーマに切り替えます。
- **直前の変更を元に戻す** で、このテーマを最後に適用する前の状態に戻します。
- **macOS の標準カーソルに戻す**／**Windows の標準ポインターに戻す** で、すべてのポインター（Windows はポインターのサイズも）をシステムの標準に戻します。

## 設定、アプリのテーマ、情報、不具合の報告

右上の **設定**（macOS は <kbd>⌘</kbd> <kbd>,</kbd> でも可）、**アプリのテーマ**、またはサイドバー下の **情報** から設定ウインドウが開きます。タブは 4 つです。

| タブ | 内容 |
| --- | --- |
| **設定** | 外観（システムに合わせる、ライト、ダーク）と言語 |
| **アプリのテーマ** | アプリアイコンの色とアクセントカラー |
| **情報** | バージョン、オリジナル版 AniOnMac、メンテナー、プロジェクトページ、**アップデートを確認** |
| **不具合の報告** | 報告に含めてほしい情報と、GitHub Issues を開くボタン |

<p align="center">
  <img src="macos/docs/images/ja/settings.jpg" width="420" alt="設定タブ">
  <img src="macos/docs/images/ja/colors.jpg" width="420" alt="アプリのテーマタブ">
</p>

**アプリのテーマ**

- **アプリアイコンの色：** カスタード、ハニー、アプリコット、キャラメル、ストロベリー、クリーム、または **カスタム**。実行中の Dock のアイコン（macOS）や、タイトルバーとタスクバーのアイコン（Windows）が変わります。Finder やエクスプローラーのアイコンは標準のままです。
- **アクセントカラー：** **標準**（内蔵のプリン配色）、同じプリセット、または **カスタム**。ボタン、タブ、見出し、リンクに使われます。文字は自動で濃く、または明るく調整され、ライトでもダークでも読みやすく保たれます。

<p align="center"><img src="macos/docs/images/ja/main-dark.jpg" width="760" alt="ダークモード"></p>

**アップデート：** **アップデートを確認**（サイドバー、情報タブ、macOS のアプリメニュー）で、GitHub に新しいリリースがあるか確認します。

## 困ったときは

| 症状 | 対処 |
| --- | --- |
| macOS：「Apple は CHA Cursor を検証できませんでした」 | [初回起動を許可する](#初回起動を許可する) の手順に従ってください。 |
| macOS：「CHA Cursor は壊れているため開けません」 | ダウンロードしたファイルが隔離されたままです。ターミナルで `xattr -dr com.apple.quarantine "/Applications/CHA Cursor.app"` を実行してから、もう一度開いてください。 |
| macOS：Dock や Finder のアイコンが古いまま | `killall Dock Finder` を実行するか、Dock からアプリを取り除いて追加し直します。 |
| Windows：「Windows によって PC が保護されました」 | **詳細情報**、**実行** の順にクリックします。 |
| Windows：ブロックされて実行できない | スマート アプリ コントロールがオンです。[Windows へのインストール](#windows-へのインストール) の注意を参照してください。 |
| Windows：画像を「読み込めません」と表示される | その形式のデコーダーが Windows にありません。Microsoft Store から HEIF、AVIF、JPEG XL の画像拡張機能を入れるか、PNG に変換してください。 |
| 一部のアプリでカーソルが変わらない | 独自にポインターを描くアプリがあります。別のアプリに切り替えるか、そのアプリを再起動してください。 |
| 適用後に表示がおかしい | **直前の変更を元に戻す**、または **macOS／Windows の標準に戻す** を使います。 |

## データの保存場所とアンインストール

| | macOS | Windows |
| --- | --- | --- |
| フォルダー | `~/Library/Application Support/AniOnMac/` | `%LOCALAPPDATA%\PurinPointer\` |
| 内容 | `library.json`（テーマと設定）、`assets/`（読み込んだカーソル）、`previews/`、`backups/`（テーマごとのシステムのバックアップ） | `library.json`、`assets\`、`cursors\`（Windows が実際に使うファイル）、`backups\` |

フォルダー名は以前のバージョンの名前のままです。既存のテーマや適用中のカーソルをそのまま使えるようにするためです。

**アンインストール：** 先に **macOS／Windows の標準に戻す** をクリックしてから CHA Cursor を終了します。macOS はアプリをゴミ箱に入れ、Windows は `CHA-Cursor.exe` のあるフォルダーを削除します。テーマも消す場合は、上のフォルダーも削除します。

## ソースからビルド

| エディション | 必要なもの | コマンド |
| --- | --- | --- |
| macOS | Xcode または Command Line Tools | `sh macos/development/build.sh`、続けて `sh macos/development/test.sh`。`sh macos/development/package.sh` で DMG と ZIP を作成 |
| Windows | [.NET 10 SDK](https://dotnet.microsoft.com/download) | `cd windows` のあと `dotnet run --project src/ChaCursor` と `dotnet run --project tests/ChaCursor.Tests` |

**ドキュメント用スクリーンショット：** Mac 版は各言語で手動で撮影しています。Windows 版は `windows` フォルダーで `dotnet run --project src/ChaCursor -- --screenshots docs/images` を実行します。一時フォルダーにデモ用のテーマを作り、すべての画面を 5 言語で `windows/docs/images/<言語>/` に保存して自動で終了します。ポインターは変更しません。実行中（約 1 分）はマウスを動かさないでください。

詳しくは：[macOS の説明](macos/README.ja.md) · [Windows の説明](windows/README.ja.md) · [Windows 操作ガイド](windows/docs/user-guide.ja.md) · [Windows 技術ガイド](windows/docs/engineering.ja.md)

```text
CHA-Cursor/
├── macos/     # Mac 版（SwiftUI、Objective-C、シェルのビルドスクリプト）
├── windows/   # Windows 版（C#／WPF、.NET 10）
└── tools/     # 1 つのロゴから macOS と Windows のアイコンを生成
```

## 不具合の報告

不具合やご要望は [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues)、または設定ウインドウの **不具合の報告** タブからお知らせください。次の情報があると助かります。

- macOS か Windows か、そのバージョン、Mac の種類（Apple シリコンまたは Intel）または Windows 版の種類（x64 または ARM）
- 行った操作、期待した結果、実際の結果
- スクリーンショット、または問題のあるカーソルファイルや画像

## クレジットとライセンス

**lx3211** による [AniOnMac](https://github.com/lx3211/AniOnMac) がベースです。
**布丁老師(YC)** がメンテナンスを続けています · [github.com/Yucheng0208](https://github.com/Yucheng0208)

[GPL-3.0](LICENSE)
