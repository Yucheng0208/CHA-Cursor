[繁體中文](#繁體中文) · [简体中文](#简体中文) · [English](#english) · [日本語](#日本語) · [한국어](#한국어)

---

## 繁體中文

### 新功能

- **定位點校正**：按「03 定位點」旁的「校正」，滑鼠會換成你正在編輯的指標（大小和套用後一樣）。依序點 5 個點點，程式會量出看到的尖端和實際點擊位置差多少，去掉偏差最大的一次後顯示誤差並修正定位點。按「使用這個定位點」，再按「套用主題」即可。
- **繪製風格**：在「02 Windows 指標大小」下方，每個模式各自選擇：
  - 高解析：平滑縮放，邊緣柔和（預設，和之前一樣）
  - 像素感：用較粗的格子畫，看得到一格一格的方塊
  - 鋸齒邊：內部平滑，邊緣是像舊式游標那樣的硬邊
  預覽和校正時的指標都會照選擇的風格顯示。像素感和鋸齒邊會依螢幕縮放剛好畫成 Windows 顯示的大小，硬邊不會被縮放柔化。
- **「在背景作業」可以單獨設定**：現在列在「更多指標」裡（共 13 種）。沒有另外設定時沿用「等待狀態」，設定後就用它自己的游標。
- **全新圖示**：程式與視窗圖示換成布丁。

### 改善與修正

- 關閉主視窗後程式會完全結束，不會留在背景執行。
- 日文與韓文介面改用各自語言的字型，不再借用中文字型。
- 較長的狀態訊息與側欄連結會自動換行，不會被截斷；時間軸的畫格列加上橫向捲軸。
- README 新增簡體中文版，並加入操作手冊與工程說明。

### 下載與執行

1. 在下方 **Assets** 下載 ZIP：
   - `PurinPointer-win-x64.zip`：大多數 Windows 電腦（Intel／AMD）
   - `PurinPointer-win-arm64.zip`：ARM 筆電（例如 Snapdragon）
2. 解壓縮後執行 `PurinPointer.exe`。免安裝，也不需要另外安裝 .NET。
3. 若出現「Windows 已保護您的電腦」，請按「其他資訊」→「仍要執行」。
4. 從 1.0.0 更新：關閉舊版，用新的 `PurinPointer.exe` 取代即可，主題與設定都會保留。

注意：此版本未經程式碼簽章。若 Windows 11 開啟了「智慧型應用程式控制」，程式會被直接封鎖，請依 README 從原始碼自行建置。

系統需求：Windows 10 或 Windows 11

---

## 简体中文

### 新功能

- **定位点校准**：点击“03 定位点”旁的“校准”，鼠标会换成你正在编辑的指针（大小和应用后一样）。依次点 5 个圆点，程序会测出看到的尖端和实际点击位置差多少，去掉偏差最大的一次后显示误差并修正定位点。点击“使用这个定位点”，再点击“应用主题”即可。
- **绘制风格**：在“02 Windows 指针大小”下方，每个模式可分别选择：
  - 高分辨率：平滑缩放，边缘柔和（默认，和之前一样）
  - 像素感：用较粗的格子绘制，看得到一格一格的方块
  - 锯齿边：内部平滑，边缘是像旧式指针那样的硬边
  预览和校准时的指针都会按选择的风格显示。像素感和锯齿边会根据屏幕缩放正好绘制成 Windows 显示的大小，硬边不会被缩放柔化。
- **“后台运行”可以单独设置**：现在列在“更多指针”里（共 13 种）。没有另外设置时沿用“等待状态”，设置后就使用它自己的光标。
- **全新图标**：程序与窗口图标换成布丁。

### 改进与修复

- 关闭主窗口后程序会完全退出，不会留在后台运行。
- 日文与韩文界面改用各自语言的字体，不再借用中文字体。
- 较长的状态信息与侧栏链接会自动换行，不会被截断；时间轴的帧列表加上横向滚动条。
- README 新增简体中文版，并加入操作手册与工程说明。

### 下载与运行

1. 在下方 **Assets** 下载 ZIP：
   - `PurinPointer-win-x64.zip`：大多数 Windows 电脑（Intel／AMD）
   - `PurinPointer-win-arm64.zip`：ARM 笔记本（例如 Snapdragon）
2. 解压后运行 `PurinPointer.exe`。免安装，也不需要另外安装 .NET。
3. 如果出现“Windows 已保护你的电脑”，请点击“更多信息”→“仍要运行”。
4. 从 1.0.0 更新：关闭旧版，用新的 `PurinPointer.exe` 替换即可，主题与设置都会保留。

注意：此版本未经代码签名。如果 Windows 11 开启了“智能应用控制”，程序会被直接阻止，请按 README 从源代码自行构建。

系统要求：Windows 10 或 Windows 11

---

## English

### What's new

- **Hotspot calibration**: press **Calibrate** next to **03 Hotspot** and the pointer becomes the cursor you are editing, at its applied size. Click five dots in turn; Purin Pointer measures how far the visible tip is from the click point, leaves out the stray click, shows the error and corrects the hotspot. Press **Use this hotspot**, then **Apply theme**.
- **Drawing style**, per mode, under **02 Windows pointer size**:
  - High-res: smooth scaling with soft edges (the default, as before)
  - Pixel: drawn on a coarse grid, so the square pixels show
  - Jagged: smooth inside, with hard stepped edges like classic pointers
  The preview and the calibration cursor show the chosen style. Pixel and Jagged are drawn at the exact size Windows shows for your display scale, so scaling cannot soften their edges.
- **Working in Background has its own slot**: it is now under **More pointers** (13 in all). It follows **Wait** until you give it a cursor of its own.
- **New icon**: the app and window icon is now the Purin face.

### Improvements and fixes

- Closing the main window now ends the app completely instead of leaving it running in the background.
- Japanese and Korean use their own fonts instead of borrowing the Chinese one.
- Long status messages and sidebar links wrap instead of being cut off, and the timeline's frame strip has a horizontal scroll bar.
- The README is now also in Simplified Chinese, with new user and engineering guides.

### Download and run

1. Download a ZIP from **Assets** below:
   - `PurinPointer-win-x64.zip`: most Windows PCs (Intel / AMD)
   - `PurinPointer-win-arm64.zip`: ARM laptops (such as Snapdragon)
2. Extract it and run `PurinPointer.exe`. No installation and no separate .NET install needed.
3. If "Windows protected your PC" appears, click "More info" → "Run anyway".
4. Updating from 1.0.0: close the old version and replace it with the new `PurinPointer.exe`. Your themes and settings are kept.

Note: this release is not code-signed. If Smart App Control is turned on in Windows 11, the app is blocked outright; build it from source as described in the README.

Requirements: Windows 10 or Windows 11

---

## 日本語

### 新機能

- **ホットスポットの補正**：「03 ホットスポット」の横の「補正」を押すと、ポインターが編集中のカーソル（適用後と同じ大きさ）に変わります。5 つの点を順にクリックすると、見えている先端とクリック位置のずれを測り、最も外れた 1 回を除いてずれを表示し、ホットスポットを補正します。「このホットスポットを使う」を押してから「テーマを適用」を押してください。
- **描画スタイル**：「02 Windows のポインターサイズ」の下で、モードごとに選べます。
  - 高解像度：なめらかに拡大縮小し、輪郭も柔らかく描きます（標準、これまでと同じ）
  - ドット絵：粗いマス目で描くので、ドットが見えます
  - ギザギザ：中はなめらかで、輪郭は昔のカーソルのような段々になります
  プレビューと補正中のカーソルは選んだスタイルで表示されます。ドット絵とギザギザは画面の拡大率に合わせて Windows が表示する大きさちょうどで描くため、縮小で輪郭がぼやけません。
- **「バックグラウンドで作業中」を個別に設定可能**：「その他のポインター」に加わりました（全 13 種類）。個別に設定するまでは「待ち状態」と同じカーソルを使います。
- **新しいアイコン**：アプリとウインドウのアイコンがプリンになりました。

### 改善と修正

- メインウインドウを閉じると、アプリがバックグラウンドに残らず完全に終了するようになりました。
- 日本語と韓国語の画面で、中国語のフォントではなくそれぞれの言語のフォントを使うようになりました。
- 長いステータスメッセージやサイドバーのリンクが途中で切れずに折り返され、タイムラインのフレーム列に横スクロールバーが付きました。
- README に簡体字中国語版を追加し、操作ガイドと技術ガイドも用意しました。

### ダウンロードと実行

1. 下の **Assets** から ZIP をダウンロードします。
   - `PurinPointer-win-x64.zip`：ほとんどの Windows PC（Intel／AMD）
   - `PurinPointer-win-arm64.zip`：ARM ノート PC（Snapdragon など）
2. 展開して `PurinPointer.exe` を実行します。インストールも .NET の追加インストールも不要です。
3. 「Windows によって PC が保護されました」と表示されたら、「詳細情報」→「実行」をクリックします。
4. 1.0.0 からのアップデート：旧版を閉じ、新しい `PurinPointer.exe` に置き換えるだけです。テーマと設定はそのまま残ります。

注意：このリリースはコード署名されていません。Windows 11 で「スマート アプリ コントロール」がオンの場合はそのままブロックされるため、README の手順に従ってソースからビルドしてください。

動作環境：Windows 10 または Windows 11

---

## 한국어

### 새로운 기능

- **핫스팟 보정**: "03 핫스팟" 옆의 "보정"을 누르면 포인터가 편집 중인 커서(적용 후와 같은 크기)로 바뀝니다. 점 5개를 차례로 클릭하면 보이는 끝부분과 실제 클릭 위치가 얼마나 어긋났는지 측정해, 가장 벗어난 1회를 빼고 오차를 보여 주며 핫스팟을 보정합니다. "이 핫스팟 사용"을 누른 뒤 "테마 적용"을 누르세요.
- **그리기 스타일**: "02 Windows 포인터 크기" 아래에서 모드마다 고를 수 있습니다.
  - 고해상도: 부드럽게 크기를 조절하고 테두리도 부드럽게 그립니다(기본값, 이전과 같음)
  - 픽셀: 굵은 격자로 그려 픽셀 하나하나가 보입니다
  - 계단 테두리: 안쪽은 부드럽고, 테두리는 옛날 커서처럼 계단 모양입니다
  미리보기와 보정 중의 커서는 선택한 스타일로 표시됩니다. 픽셀과 계단 테두리는 화면 배율에 맞춰 Windows가 표시하는 크기 그대로 그리므로, 크기 조절로 테두리가 흐려지지 않습니다.
- **"백그라운드 작업"을 따로 설정 가능**: 이제 "다른 포인터"에 있습니다(모두 13가지). 따로 설정하기 전까지는 "대기 상태" 커서를 따릅니다.
- **새 아이콘**: 앱과 창 아이콘이 푸딩으로 바뀌었습니다.

### 개선 및 수정

- 기본 창을 닫으면 백그라운드에 남지 않고 앱이 완전히 종료됩니다.
- 일본어와 한국어 화면에서 중국어 글꼴 대신 각 언어의 글꼴을 사용합니다.
- 긴 상태 메시지와 사이드바 링크가 잘리지 않고 줄 바꿈되며, 타임라인의 프레임 목록에 가로 스크롤 막대가 생겼습니다.
- README에 간체 중국어 버전이 추가되었고, 사용 안내서와 기술 안내서도 생겼습니다.

### 다운로드 및 실행

1. 아래 **Assets**에서 ZIP 파일을 다운로드합니다.
   - `PurinPointer-win-x64.zip`: 대부분의 Windows PC(Intel/AMD)
   - `PurinPointer-win-arm64.zip`: ARM 노트북(Snapdragon 등)
2. 압축을 풀고 `PurinPointer.exe`를 실행합니다. 설치가 필요 없고 .NET을 별도로 설치할 필요도 없습니다.
3. "Windows의 PC 보호" 창이 나타나면 "추가 정보" → "실행"을 클릭합니다.
4. 1.0.0에서 업데이트: 이전 버전을 닫고 새 `PurinPointer.exe`로 바꾸면 됩니다. 테마와 설정은 그대로 유지됩니다.

참고: 이 릴리스는 코드 서명이 되어 있지 않습니다. Windows 11에서 "스마트 앱 컨트롤"이 켜져 있으면 바로 차단되므로, README의 안내에 따라 소스에서 직접 빌드해 주세요.

시스템 요구 사항: Windows 10 또는 Windows 11

---

| File | SHA-256 |
| --- | --- |
| `PurinPointer-win-x64.zip` | `9fdc34c3bb43a8b04de7cd2776b32ecfeb067e8784b57a1a18ce84a7341fb199` |
| `PurinPointer-win-arm64.zip` | `58235386fd34002567f2fda877e7712273b9d3f03217f931e9ad5e66ac543fae` |
