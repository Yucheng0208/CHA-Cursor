<p align="center">
  <img src="docs/images/logo.png" alt="CHA Cursor" width="200">
</p>

<h1 align="center">CHA Cursor</h1>

<p align="center">
  <b>Chest Hair Apartment Cursor</b><br>
  macOS와 Windows를 위한 애니메이션 커서 스튜디오
</p>

<p align="center">
  <a href="README.md">English</a> · <a href="README.tw.md">繁體中文</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.ja.md">日本語</a> · <b>한국어</b>
</p>

---

CHA Cursor는 이미지, GIF, 커서 파일로 나만의 마우스 포인터를 만드는 앱입니다. 파일을 가져오고, 클릭 한 번으로 배경을 지우고, 핫스팟을 끝부분에 맞추고, 그리기 스타일을 고른 뒤 적용하면 됩니다. lx3211의 [AniOnMac](https://github.com/lx3211/AniOnMac)을 바탕으로 새 기능을 더하고 이름을 바꾼 새 버전이며, macOS와 Windows에서 모두 쓸 수 있습니다.

<p align="center"><img src="macos/docs/images/ko/main.jpg" width="880" alt="macOS용 CHA Cursor"></p>

## 목차

- [사양](#사양)
- [macOS에 설치](#macos에-설치)
- [Windows에 설치](#windows에-설치)
- [사용 방법](#사용-방법)
- [설정, 앱 테마, 정보, 문제 신고](#설정-앱-테마-정보-문제-신고)
- [문제 해결](#문제-해결)
- [데이터 위치와 제거](#데이터-위치와-제거)
- [소스에서 빌드](#소스에서-빌드)
- [문제 신고하기](#문제-신고하기)
- [크레딧과 라이선스](#크레딧과-라이선스)

## 사양

| | macOS | Windows |
| --- | --- | --- |
| 버전 | 2.0.0 | 2.0.0 |
| 시스템 요구 사항 | macOS 14 Sonoma 이상 | Windows 10 또는 Windows 11 |
| 프로세서 | Apple Silicon과 Intel(하나의 Universal 앱) | x64(Intel/AMD)와 ARM64(Snapdragon 등) |
| 다운로드 | `CHA-Cursor-macOS-universal.dmg`(또는 `.zip`) | `CHA-Cursor-win-x64.zip` / `CHA-Cursor-win-arm64.zip` |
| 설치 | 응용 프로그램으로 끌어 놓기 | 압축을 풀고 `CHA-Cursor.exe` 실행. 설치 프로그램도, .NET 별도 설치도 필요 없음 |
| 서명 | 애드혹 서명, Apple 공증 없음 | 코드 서명 없음 |
| 관리자 권한 | 필요 없음 | 필요 없음(현재 사용자 설정만 바꾸며 UAC 창이 뜨지 않음) |
| 바꿀 수 있는 포인터 | 기본 포인터, 링크 선택, 텍스트 선택, 대기 상태 | 기본 포인터, 링크 선택, 텍스트 선택, 대기 상태, 그리고 *다른 포인터*의 13가지(*백그라운드 작업* 포함) |
| 포인터 크기 | 모드마다 8–128 pt | 모든 포인터에 공통인 하나의 크기, 32–256 px(Windows 설정과 같은 값) |
| 애니메이션 | 커서당 최대 24프레임(macOS WindowServer 제한) | 프레임 수 제한 없음 |
| 표시 언어 | 繁體中文, 简体中文, English, 日本語, 한국어 | 繁體中文, 简体中文, English, 日本語, 한국어 |

**지원 파일 형식**

| 종류 | macOS | Windows |
| --- | --- | --- |
| 커서 파일 | `.ani` | `.ani`, `.cur`, `.ico` |
| 정지 이미지 | PNG, JPEG, HEIC/HEIF, AVIF, WebP, TIFF, BMP, ICO, ICNS, PSD, TGA, JPEG 2000, OpenEXR 및 macOS에서 열 수 있는 그 밖의 이미지 형식 | PNG, JPEG, BMP, TIFF, GIF, JPEG XR, DDS, WebP(Windows 11 기본 제공). HEIC/HEIF, AVIF, JPEG XL은 Microsoft Store의 무료 이미지 확장으로 지원 |
| 애니메이션 이미지 | GIF, APNG, 애니메이션 WebP는 원래 프레임 시간을 유지 | GIF는 원래 프레임 시간을 유지 |
| 연속 이미지 | 여러 이미지나 번호가 붙은 이미지 폴더를 하나의 애니메이션으로 만듦 | 여러 이미지나 번호가 붙은 이미지 폴더를 하나의 애니메이션으로 만듦 |

가져올 수 있는 이미지는 최대 4096 × 4096 px이며, 각 커서는 최대 256 px로 저장됩니다.

## macOS에 설치

1. [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest)에서 **`CHA-Cursor-macOS-universal.dmg`**를 내려받습니다.
2. DMG를 두 번 클릭하고, 열린 창에서 **CHA Cursor**를 **응용 프로그램** 폴더로 끌어 놓습니다.
3. 디스크 이미지를 꺼냅니다. Finder 사이드바에서 **CHA Cursor** 옆의 꺼내기 버튼을 클릭합니다.
4. **응용 프로그램** 폴더나 Launchpad에서 **CHA Cursor**를 엽니다.

### 처음 실행 허용하기

CHA Cursor는 Apple의 공증을 받지 않았기 때문에 처음 열 때 macOS가 차단합니다.

1. "Apple은 CHA Cursor를 확인할 수 없습니다"라는 메시지가 나오면 **완료**를 클릭합니다. 휴지통으로 옮기지 마세요.
2. **시스템 설정 → 개인정보 보호 및 보안**을 열고 **보안** 항목까지 스크롤합니다.
3. "Mac을 보호하기 위해 CHA Cursor가 차단되었습니다" 옆의 **그래도 열기**를 클릭합니다.
4. 암호나 Touch ID로 확인한 뒤, 이어서 나오는 대화상자에서 **그래도 열기**를 클릭합니다.

그다음부터는 정상적으로 열립니다. Apple 안내: [확인되지 않은 개발자의 Mac 앱 열기](https://support.apple.com/ko-kr/102445)

**업데이트:** CHA Cursor를 종료하고 **응용 프로그램**에 있는 이전 버전을 새 버전으로 바꿉니다. 테마는 그대로 유지됩니다.

ZIP 버전(`CHA-Cursor-macOS-universal.zip`)도 같습니다. 압축을 풀어 `CHA Cursor.app`을 **응용 프로그램**으로 옮긴 뒤 위 단계를 따르세요.

## Windows에 설치

1. [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases/latest)에서 ZIP을 내려받습니다.
   - `CHA-Cursor-win-x64.zip`: 대부분의 PC(Intel 또는 AMD)
   - `CHA-Cursor-win-arm64.zip`: ARM 노트북(Snapdragon 등)
2. ZIP을 마우스 오른쪽 버튼으로 클릭해 **압축 풀기**를 선택하고, 계속 둘 폴더(예: `문서\CHA Cursor`)에 풉니다.
3. `CHA-Cursor.exe`를 실행합니다.
4. "**Windows의 PC 보호**" 창이 나타나면 **추가 정보**를 클릭한 뒤 **실행**을 클릭합니다. 앱에 코드 서명이 없어서 나오는 창입니다.

**업데이트:** CHA Cursor를 닫고 `CHA-Cursor.exe`를 새 파일로 바꾸면 됩니다. 테마는 그대로 유지됩니다.

<p align="center"><img src="windows/docs/images/ko/main.png" width="880" alt="Windows용 CHA Cursor"></p>

> [!IMPORTANT]
> Windows 11에서 **스마트 앱 컨트롤**이 켜져 있으면 서명되지 않은 앱은 바로 차단되고 "실행"도 나타나지 않습니다. 직접 빌드하거나([소스에서 빌드](#소스에서-빌드) 참고), 스마트 앱 컨트롤이 꺼진 PC에서 사용하세요.

## 사용 방법

기본 창의 왼쪽에는 테마가, 오른쪽에는 편집 영역이 있습니다. 모든 변경 사항은 자동으로 저장됩니다.

### 1. 테마

- **테마**는 포인터 한 세트입니다. 목록 위의 버튼으로 추가하거나, 선택한 테마를 복제하거나, 삭제할 수 있습니다.
- 편집 영역 맨 위의 테마 이름을 클릭하면 이름을 바꿀 수 있습니다.
- 시스템에 적용된 테마에는 **사용 중** 표시가 붙습니다.

### 2. 모드 고르기

위쪽 탭에서 편집할 포인터를 고릅니다: **기본 포인터**, **링크 선택**, **텍스트 선택**, **대기 상태**.

- **대기 상태**는 시스템이나 앱이 바쁠 때 나타나며, 언제 나타날지는 시스템이 정합니다.
- Windows 버전에서는 나머지 13가지 포인터(도움말 선택, 정밀 선택, 사용할 수 없음, 각종 크기 조정 화살표, 백그라운드 작업 등)가 **다른 포인터**에 있습니다. *백그라운드 작업*은 따로 설정하기 전까지 대기 상태 커서를 씁니다.
- 커서를 넣은 모드만 적용되고, 나머지는 그대로 유지됩니다.

<p align="center"><img src="windows/docs/images/ko/more-pointers.png" width="680" alt="Windows 버전의 다른 포인터"></p>

### 3. 커서 가져오기

**01 커서 가져오기**에서 점선 영역에 파일을 끌어 놓거나 **파일 또는 폴더 선택…**을 클릭합니다. 전체 경로를 붙여 넣고 **가져오기**를 클릭할 수도 있습니다.

- **이미지 한 장**: 정지 커서가 됩니다.
- **GIF, APNG, 애니메이션 WebP 하나**: 원래 프레임과 시간을 유지합니다.
- **여러 이미지나 폴더**: 먼저 **타임라인**이 열립니다. 파일 이름을 미리 순서대로 붙여 두세요(`1.png`, `2.png`…`10.png`). Finder와 파일 탐색기와 같은 순서로 정렬되므로 `10`은 `9` 다음에 옵니다. 타임라인에서 드래그로 순서를 바꾸고, ◀ ▶로 미세 조정하고, ✕로 삭제할 수 있으며, **이름순 정렬**, **순서 뒤집기**, **프레임 시간**을 정한 뒤 **애니메이션 만들기**를 클릭합니다.
- **지우기**는 이 모드의 커서를 없앱니다.

<p align="center"><img src="windows/docs/images/ko/timeline.png" width="680" alt="타임라인"></p>

### 4. 크기와 그리기 스타일

- **macOS:** **02 커서 크기**에서 이 모드의 크기(8–128 pt)를 정합니다. **모든 모드에 적용**은 다른 모드에도 복사하고, **32 pt로 재설정**은 기본값으로 돌립니다.
- **Windows:** **02 Windows 포인터 크기**는 Windows의 모든 포인터에 공통인 크기(32–256 px)이며, **설정 → 접근성 → 마우스 포인터**와 같은 설정입니다.
- **그리기 스타일**은 커서를 그리는 방식으로, 모드마다 고를 수 있습니다.

| 스타일 | 모습 |
| --- | --- |
| 고해상도 | 부드럽게 크기를 조절하고 테두리도 부드럽게 그립니다(기본값) |
| 픽셀 | 굵은 격자(한 칸 2 pt/px)로 그려 픽셀 하나하나가 보입니다 |
| 계단 테두리 | 안쪽은 부드럽지만 각 픽셀이 불투명하거나 투명해서, 옛날 커서처럼 계단 모양 테두리가 됩니다 |

미리보기에는 적용 후와 같은 스타일로 표시됩니다.

### 5. 핫스팟

**핫스팟**은 실제로 클릭되는 지점입니다. **03 핫스팟**에서:

- 미리보기의 십자를 드래그하거나 **X**, **Y**를 입력합니다(이미지 왼쪽 위 기준).
- **ANI 기본값 사용**(Windows: **파일 기본값 사용**)은 파일에 저장된 핫스팟으로 되돌립니다.
- 미리보기 아래의 **핫스팟 표시**로 십자를 켜고 끕니다.

**보정**을 쓰면 정확한 핫스팟을 자동으로 찾습니다.

1. **보정**을 클릭합니다. 열린 영역 안에서는 포인터가 편집 중인 커서로 바뀌며, 크기는 적용 후와 같습니다.
2. 보이는 끝부분을 각 점의 가운데에 맞추고 클릭합니다. 점은 5개이며, 점에서 너무 먼 클릭은 계산하지 않습니다.
3. 오차의 평균(가장 벗어난 1회 제외)과 보정된 X / Y가 표시됩니다.
4. **이 핫스팟 사용**을 클릭한 뒤 **테마 적용**을 클릭합니다.

<p align="center"><img src="macos/docs/images/ko/calibrate.jpg" width="760" alt="핫스팟 보정"></p>

### 6. 배경 제거

**04 배경 제거**에서:

- **자동 제거**는 배경을 지웁니다. macOS 버전은 Vision으로 피사체를 찾고, Windows 버전이나 피사체를 찾지 못했을 때는 가장자리의 단색 배경을 지웁니다.
- **마술봉**은 미리보기를 확대하고 투명한 부분을 체크무늬로 보여 줍니다. 색을 클릭하면 모든 프레임에서 그 색을 지웁니다. 둘러싸인 부분은 따로 클릭하세요. **허용 범위**는 얼마나 비슷한 색까지 같은 색으로 볼지 정합니다. 다 끝나면 **마술봉**을 다시 클릭합니다.
- **원본으로 복원**은 제거 전 이미지로 되돌립니다.

<p align="center"><img src="macos/docs/images/ko/wand.jpg" width="760" alt="마술봉"></p>

### 7. 적용, 되돌리기, 기본 포인터로 복원

오른쪽 아래 버튼:

- **테마 적용**(macOS는 <kbd>⌘</kbd> <kbd>↩</kbd>, Windows는 <kbd>Ctrl</kbd> + <kbd>Enter</kbd>)은 시스템을 이 테마로 바꿉니다.
- **마지막 변경 취소**는 이 테마를 마지막으로 적용하기 전 상태로 되돌립니다.
- **macOS 기본 커서로 복원** / **Windows 기본 포인터로 복원**은 모든 포인터(Windows는 포인터 크기도)를 시스템 기본값으로 되돌립니다.

## 설정, 앱 테마, 정보, 문제 신고

오른쪽 위의 **설정**(macOS는 <kbd>⌘</kbd> <kbd>,</kbd>로도 가능), **앱 테마**, 또는 사이드바 아래의 **정보**를 누르면 설정 창이 열립니다. 탭은 4개입니다.

| 탭 | 내용 |
| --- | --- |
| **설정** | 화면 모드(시스템 설정에 맞춤, 라이트, 다크)와 언어 |
| **앱 테마** | 앱 아이콘 색과 강조 색 |
| **정보** | 버전, AniOnMac 원본, 관리자, 프로젝트 페이지, **업데이트 확인** |
| **문제 신고** | 신고할 때 넣어 줄 정보와 GitHub Issues를 여는 버튼 |

<p align="center">
  <img src="macos/docs/images/ko/settings.jpg" width="420" alt="설정 탭">
  <img src="macos/docs/images/ko/colors.jpg" width="420" alt="앱 테마 탭">
</p>

**앱 테마**

- **앱 아이콘 색:** 커스터드, 허니, 살구, 캐러멜, 딸기, 크림 또는 **사용자 지정**. 실행 중에는 Dock 아이콘(macOS)이나 제목 표시줄과 작업 표시줄 아이콘(Windows)이 바뀝니다. Finder와 파일 탐색기의 아이콘은 기본 그대로입니다.
- **강조 색:** **기본**(내장된 푸딩 색상), 같은 프리셋, 또는 **사용자 지정**. 버튼, 탭, 제목, 링크에 쓰입니다. 글자 색은 자동으로 짙게 또는 밝게 조정되어 라이트와 다크 모드 모두에서 잘 읽힙니다.

<p align="center"><img src="macos/docs/images/ko/main-dark.jpg" width="760" alt="다크 모드"></p>

**업데이트:** **업데이트 확인**(사이드바, 정보 탭, macOS 앱 메뉴)은 GitHub에 새 릴리스가 있는지 확인합니다.

## 문제 해결

| 증상 | 해결 방법 |
| --- | --- |
| macOS: "Apple은 CHA Cursor를 확인할 수 없습니다" | [처음 실행 허용하기](#처음-실행-허용하기)의 단계를 따르세요. |
| macOS: "CHA Cursor이(가) 손상되었기 때문에 열 수 없습니다" | 내려받은 파일이 아직 격리 상태입니다. 터미널에서 `xattr -dr com.apple.quarantine "/Applications/CHA Cursor.app"`을 실행한 뒤 다시 여세요. |
| macOS: Dock이나 Finder에 예전 아이콘이 보임 | `killall Dock Finder`를 실행하거나, Dock에서 앱을 뺐다가 다시 넣으세요. |
| Windows: "Windows의 PC 보호" | **추가 정보**를 클릭한 뒤 **실행**을 클릭합니다. |
| Windows: 차단되어 실행할 방법이 없음 | 스마트 앱 컨트롤이 켜져 있습니다. [Windows에 설치](#windows에-설치)의 안내를 참고하세요. |
| Windows: 이미지를 "읽을 수 없습니다"라고 나옴 | Windows에 그 형식의 디코더가 없습니다. Microsoft Store에서 HEIF, AVIF, JPEG XL 이미지 확장을 설치하거나 PNG로 변환하세요. |
| 일부 앱에서 커서가 바뀌지 않음 | 포인터를 직접 그리는 앱이 있습니다. 다른 앱으로 옮기거나 그 앱을 다시 시작하세요. |
| 적용한 뒤 이상해짐 | **마지막 변경 취소** 또는 **macOS / Windows 기본값으로 복원**을 쓰세요. |

## 데이터 위치와 제거

| | macOS | Windows |
| --- | --- | --- |
| 폴더 | `~/Library/Application Support/AniOnMac/` | `%LOCALAPPDATA%\PurinPointer\` |
| 내용 | `library.json`(테마와 설정), `assets/`(가져온 커서), `previews/`, `backups/`(테마마다 하나씩 시스템 백업) | `library.json`, `assets\`, `cursors\`(Windows가 실제로 쓰는 파일), `backups\` |

폴더 이름은 이전 버전의 이름을 그대로 씁니다. 기존 테마와 적용된 커서를 계속 쓸 수 있게 하기 위해서입니다.

**제거:** 먼저 **macOS / Windows 기본값으로 복원**을 클릭한 뒤 CHA Cursor를 종료합니다. macOS는 앱을 휴지통으로 옮기고, Windows는 `CHA-Cursor.exe`가 있는 폴더를 지웁니다. 테마까지 지우려면 위의 폴더도 지우세요.

## 소스에서 빌드

| 에디션 | 필요한 것 | 명령 |
| --- | --- | --- |
| macOS | Xcode 또는 Command Line Tools | `sh macos/development/build.sh`, 이어서 `sh macos/development/test.sh`. `sh macos/development/package.sh`는 DMG와 ZIP을 만듭니다 |
| Windows | [.NET 10 SDK](https://dotnet.microsoft.com/download) | `cd windows` 후 `dotnet run --project src/ChaCursor`와 `dotnet run --project tests/ChaCursor.Tests` |

**문서용 스크린샷:** Mac 버전은 언어마다 직접 찍었습니다. Windows 버전은 `windows` 폴더에서 `dotnet run --project src/ChaCursor -- --screenshots docs/images`를 실행합니다. 임시 폴더에 데모 테마를 만들고, 모든 화면을 5개 언어로 `windows/docs/images/<언어>/`에 저장한 뒤 자동으로 종료하며, 포인터는 바꾸지 않습니다. 실행되는 동안(약 1분) 마우스를 움직이지 마세요.

자세한 내용: [macOS 안내](macos/README.ko.md) · [Windows 안내](windows/README.ko.md) · [Windows 사용 안내서](windows/docs/user-guide.ko.md) · [Windows 기술 안내서](windows/docs/engineering.ko.md)

```text
CHA-Cursor/
├── macos/     # Mac 앱(SwiftUI, Objective-C, 셸 빌드 스크립트)
├── windows/   # Windows 앱(C# / WPF, .NET 10)
└── tools/     # 하나의 로고로 macOS와 Windows 아이콘 생성
```

## 문제 신고하기

문제나 제안이 있으면 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues)에 이슈를 남기거나 설정 창의 **문제 신고** 탭을 이용해 주세요. 다음 정보를 함께 적어 주시면 좋습니다.

- macOS인지 Windows인지, 그 버전, 그리고 Mac 종류(Apple Silicon 또는 Intel)나 Windows 빌드(x64 또는 ARM)
- 어떤 단계를 거쳤는지, 기대한 결과와 실제 결과
- 스크린샷, 또는 문제가 있는 커서 파일이나 이미지

## 크레딧과 라이선스

**lx3211**의 [AniOnMac](https://github.com/lx3211/AniOnMac)을 바탕으로 합니다.
**布丁老師(YC)**가 계속 유지 관리하고 있습니다 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

[GPL-3.0](LICENSE)
