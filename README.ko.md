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

이미지, GIF, 커서 파일로 나만의 마우스 포인터를 만드세요. 가져오고, 한 번에 배경을 지우고, 핫스팟을 놓고, 그리기 스타일을 고른 뒤 적용하면 됩니다. CHA Cursor는 lx3211의 [AniOnMac](https://github.com/lx3211/AniOnMac)을 바탕으로 새 기능을 더하고 이름을 바꾼 새 버전이며, macOS와 Windows를 모두 지원합니다.

## 에디션

| 에디션 | 다운로드 | 시스템 요구 사항 | 안내 |
| --- | --- | --- | --- |
| macOS | `CHA-Cursor-macOS-universal.dmg` | macOS 14 이상, Apple Silicon 또는 Intel | [macOS 안내](macos/README.ko.md) |
| Windows | `CHA-Cursor-win-x64.zip` / `CHA-Cursor-win-arm64.zip` | Windows 10 또는 11, x64 또는 ARM | [Windows 안내](windows/README.ko.md) |

두 에디션 모두 [Releases](https://github.com/Yucheng0208/CHA-Cursor/releases)에서 받을 수 있습니다. 두 에디션은 같은 버전 번호(현재 v2.0.0)를 쓰며 같은 릴리스로 함께 배포됩니다. macOS는 DMG, Windows는 ZIP입니다.

## 기능

- 테마 자동 저장, "사용 중" 표시, 클릭 한 번으로 되돌리기
- 다양한 소스: `.ani`, `.cur`, PNG, JPG, 애니메이션 GIF, 번호가 붙은 이미지 폴더
- 타임라인에서 프레임 순서와 시간을 정하고 실시간 미리보기
- 배경 제거: 자동 제거 또는 원하는 색을 지우는 마술봉
- 드래그나 X / Y로 핫스팟 조정, 그리고 **핫스팟 보정**: 내 커서로 점 5개를 클릭하면 자동으로 보정
- 모드마다 **그리기 스타일**: 고해상도, 픽셀, 계단 테두리
- 라이트와 다크 테마, 푸딩 오프닝 애니메이션
- 설정 창에는 탭 4개가 있습니다: 설정, 색상(앱 아이콘 색과 강조 색을 푸딩 색상에서 고르거나 원하는 색으로 지정), 정보, 문제 신고

## 저장소 구조

```text
CHA-Cursor/
├── macos/     # Mac 앱(SwiftUI, Objective-C, 셸 빌드 스크립트)
├── windows/   # Windows 앱(C# / WPF, .NET 10)
└── tools/     # 하나의 로고로 macOS와 Windows 아이콘 생성
```

## 빌드

각 에디션은 자기 폴더에서 빌드합니다. Mac에서는 `sh macos/development/build.sh`를 실행하고, Windows 버전은 .NET 10 SDK를 설치한 뒤 `dotnet run --project windows/src/ChaCursor`를 실행합니다. 자세한 내용은 각 에디션의 안내를 참고하세요.

## 문제 신고

문제나 제안이 있으면 [GitHub Issues](https://github.com/Yucheng0208/CHA-Cursor/issues)에 이슈를 남겨 주세요. macOS와 Windows 중 어떤 에디션인지, 버전은 무엇인지 적어 주시고 스크린샷이나 커서 파일을 함께 올려 주시면 큰 도움이 됩니다.

## 크레딧

**lx3211**의 [AniOnMac](https://github.com/lx3211/AniOnMac)을 바탕으로 합니다.  
**布丁老師YC**가 계속 유지 관리하고 있습니다 · [github.com/Yucheng0208](https://github.com/Yucheng0208)

## 라이선스

[GPL-3.0](LICENSE)
