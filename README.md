<h1 align="center">PC Optimizer</h1>

<p align="center">
  <strong>기존 Windows · 제조사 · 패키지 도구를 한 화면에 연결하는 Windows 11 진단 · 정비 앱</strong>
</p>

<p align="center">
  <a href="https://github.com/ForUltraplayer/pc_optimizer/releases/latest"><img src="https://img.shields.io/github/v/release/ForUltraplayer/pc_optimizer?label=Release&color=22c55e" alt="Latest Release"></a>
  <img src="https://img.shields.io/badge/Platform-Windows%2011%20x64-0078D4" alt="Windows 11 x64">
  <img src="https://img.shields.io/badge/Built%20with-C%23%20%C2%B7%20.NET%2010-512BD4" alt="C# · .NET 10">
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-GPL--3.0-blue" alt="GPL-3.0 License"></a>
</p>

<p align="center">
  한국어 · <a href="README.en.md">English</a><br>
  <a href="#특징">특징</a> ·
  <a href="#설치">설치</a> ·
  <a href="#빠른-시작">빠른 시작</a> ·
  <a href="#세부-레퍼런스">세부 레퍼런스</a> ·
  <a href="#소스에서-빌드">빌드</a> ·
  <a href="#라이선스">라이선스</a>
</p>

---

LLM 없이 기존 Windows · 하드웨어 제조사 · 패키지 관리 도구를 한 화면에서 점검하고 연결하는 진단 · 정비 앱입니다.

진단은 조회 전용으로 동작하며, 파일 · 캐시 정리나 시스템 변경은 **대상 확인 → 별도 실행 확인**을 거친 뒤에만 실행합니다.

> [!WARNING]
> **실행 권한 및 안전 유의사항**:
> - **관리자 권한(UAC)**: 앱은 항상 관리자 권한으로 실행됩니다. 표준 계정에서 다른 관리자 계정으로 승격해 실행하면 시스템 범위만 검사하며, 현재 계정의 시작 프로그램 · 임시 파일 · 앱 캐시는 검사 · 정리하지 않습니다(관리자 계정으로 로그인하면 전체 검사 가능).
> - **되돌리기 불가 항목**: 파일 · 캐시 정리는 되돌릴 수 없습니다. 다음 부팅 때 실행되는 디스크 검사 예약은 앱에서 취소할 수 없으며 실제 재부팅 시 동작은 미검증입니다.
> - **GPU 직접 제어**: NVIDIA 영상 제어는 비공개 드라이버 인터페이스를 사용하며, AMD는 공식 ADLX를 사용하지만 개발 PC에 AMD 장치가 없어 실제 장치 적용은 미검증입니다. GPU 쓰기 · 복원은 대역으로 검증했으며 실제 장치 평가는 추가 진행이 필요합니다([검증 · 제한](docs/reviews/2026-09-28-gpu-beta.md)).

## 특징

- **조회 전용 통합 진단**: 하드웨어 · 설정 · 저장소 · 앱 캐시(커뮤니티 winapp2 규칙 포함)를 한 번에 점검하고, 확인 불가 이유와 관측 범위를 함께 보여 줍니다. 첫 화면 **추천 조치**와 **전체 결과**, 카드별 **자세히 보기**를 제공합니다.
- **2단계 확인 정리 & 안전 종료**: 사용자 · Windows 임시 파일, 탐색기 캐시, Adobe 기본 미디어 · 파형 캐시(90일 초과), 보호 위치에 설치된 npm · pip · NuGet HTTP 도구 캐시, 전원 계획을 대상 확인과 별도 실행 확인 후에만 조치합니다. 실행 중 창을 닫으면 중단을 요청하고 종료 · 복구 결과 확인 뒤 닫습니다.
- **카드 내 진행 표시 & 고급 설정 제어**: 카드 안에서 진행 · 확인 · 결과 표시와 스크롤 위치 유지를 지원합니다. MPO · HAGS · 게임 모드, NVIDIA 게임별 ReBAR(게임 프로필만 제어, BIOS 미변경) · RTX 영상 초고해상도, AMD 동영상 업스케일링, 주사율 NHz 15초 시험 적용, 고급 시작 화면(BIOS/UEFI · 안전 모드) 재부팅 및 확인창을 거치는 문제 해결 명령을 제공합니다.
- **공식 유틸리티 다운로드 카드 34종**: HWiNFO · CrystalDiskInfo 등을 포함해 공식 다운로드 바로가기 34개를 제공하며, 카드마다 용도 · 사용법 · 무료 범위 · 업무용 조건을 표시합니다.
- **익명화 PC 사양 공유**: CPU · 메인보드 · GPU · RAM · SSD · HDD · 모니터 사양을 기본 익명화 상태로 정리해 텍스트 복사, TXT(UTF-8, BOM 없음), PNG(96 DPI) 저장을 지원합니다(식별 정보 포함 토글 제공).
- **선택적 온라인 업데이트 확인**: 직접 선택한 검사에서만 NVIDIA · Windows Update를 조회하며 자동 설치는 하지 않습니다(생략 시 `온라인 비교 전` 표시).

## 설치

[0.2.3 릴리스 페이지](https://github.com/ForUltraplayer/pc_optimizer/releases/tag/v0.2.3) 또는 [최신 릴리스](https://github.com/ForUltraplayer/pc_optimizer/releases/latest)에서 `PcOptimizer-v0.2.3-win-x64.zip`([직접 다운로드](https://github.com/ForUltraplayer/pc_optimizer/releases/download/v0.2.3/PcOptimizer-v0.2.3-win-x64.zip))과 `PcOptimizer-v0.2.3-win-x64.zip.sha256`을 내려받습니다([이전 베타](https://github.com/ForUltraplayer/pc_optimizer/releases/tag/v0.0.2-beta.1)).

1. ZIP 압축을 풀고 **`PcOptimizer.exe`** 하나만 실행합니다(.NET 런타임 포함 단일 실행 파일, 별도 설치 없음).
2. 관리자 권한 확인창(UAC)에서 **예**를 누릅니다.
3. 제거하려면 압축을 푼 폴더를 삭제하세요(설정 · 로그는 `%LocalAppData%\PcOptimizer`에 저장).

ZIP 최상위에는 `PcOptimizer.exe`, `실행방법.txt`, `LICENSES/`(라이선스 고지), `rules/`(규칙 원문 `winapp2.ini` · `supplement.ini` · `rule-metadata.json`과 출처 `sources.json`, 실행 시 읽지 않음)만 포함됩니다.

## 빠른 시작

1. **검사 시작**: 하드웨어 · 설정 · 저장소 · 앱 캐시를 조회합니다. **설정 후보 보기 / 드라이버 결과 보기**로 해당 항목에 바로 이동할 수 있으며, 내보내기는 창 하단 **검사 옵션**에 있습니다.
2. **온라인 업데이트 확인(선택)**: NVIDIA · Windows Update 버전을 조회만 합니다(설치 없음).
3. **개선할 작업 선택 · 결과 · 되돌리기**: 대상 확인 → 별도 실행 확인 후에만 조치합니다. 캐시 정리 전후 논리 크기를 비교하며 최근 결과는 재검사 후에도 메인 화면에 남습니다(실제 디스크 확보 용량 측정값은 아님). 원래 값은 완료 카드나 조치 기록에서 되돌립니다.
4. **주사율 개선 후보 NHz 시험 적용**: 대상과 주사율을 재확인한 뒤 시험합니다. 15초 안에 유지하지 않으면 원복을 시도하며, 앱 · 드라이버가 멈추면 직접 복구가 필요할 수 있습니다.
5. **내 PC 사양 공유**: 필요할 때만 식별 정보 포함 토글을 켜고 텍스트 복사 · TXT 저장 · PNG 저장을 사용합니다.

## 세부 레퍼런스

<details>
<summary><strong>릴리스 주요 변경 (0.2.1 ~ 0.2.3)</strong></summary>

- **0.2.3**: 조치 실행 중 창 닫기, 다음 부팅 때 디스크 검사, 파일 정리 미리보기의 결함을 수정했습니다. 시스템을 바꾸거나 재부팅이 필요한 문제 해결 명령은 실행 전에 확인 창을 표시합니다.
- **0.2.2**: 유틸리티 공식 다운로드 바로가기 19개를 추가했습니다(글 본문 15개 + 대안 6개 반영, 기존 HWiNFO · CrystalDiskInfo 재사용으로 총 34개).
- **0.2.1**: 조치 카드 안의 진행 · 실행 확인 · 결과 표시를 개선하고 MPO · HAGS · 게임 모드, NVIDIA 게임별 ReBAR · RTX 영상 초고해상도, AMD 동영상 업스케일링, 고급 시작 화면 재부팅 기능을 포함했습니다.

</details>

<details>
<summary><strong>자동 정리 경계 · 제외 대상 · Adobe 캐시 규칙</strong></summary>

- **보호 위치 도구만 자동 실행**: `%ProgramFiles%`, `%ProgramFiles(x86)%`, `%ProgramW6432%` 등 보호 위치에 설치된 도구만 자동 정리합니다. 사용자 폴더(nvm · 사용자별 Python 등)에 설치된 도구는 관리자 앱이 실행하지 않고 터미널에서 직접 실행할 공식 명령을 안내합니다.
- **pip 조건**: PATH에서 찾은 보호 위치 Python의 격리 모드에서 `pip` 모듈을 사용할 수 있어야 합니다.
- **제외 범위**: 다른 관리자 계정 승격 실행 시 캐시 정리 미개방, 현재 사용자 프로필 밖으로 옮긴 캐시, 보호/동기화 경로, 링크/placeholder, 불완전 판독 대상은 자동 정리하지 않습니다. 패키지 설치 · 빌드 중에는 실행하지 마세요(재다운로드 필요).
- **자동 조치 비대상**: Squirrel 버전 폴더, NuGet 전역 패키지, 드라이버 설치, 보안 설정 변경.
- **관측 크기 집계 원칙**: 캐시 관측 크기를 확보 용량이나 개선 후보 수에 합산하지 않습니다.
- **Adobe 기본 캐시 정리(`preview.4`)**: 현재 사용자 기본 `Roaming\Adobe\Common\Media Cache Files`의 `.cfa` · `.pek` 및 `Peak Files`의 `.pek` 중 **생성과 수정 후 모두 90일이 지난 파일**만 대상입니다(Adobe 결과 카드에서도 열기 가능). 앱 실행 중 또는 조회 실패 시 거절하며, 미리보기 이후 생성 파일 · 사용 중 파일 · 보호 대상 · 캐시 DB · 원본 미디어 · 프로젝트 · 렌더 결과물 · 옮긴 캐시 위치는 제외합니다. 이후 오디오 변환 · 파형 재생성 시간이 걸릴 수 있으며, 90일 기준은 미사용을 입증하지 않으므로 정리 중에는 관련 앱을 열지 마세요.

</details>

<details>
<summary><strong>고급 GPU 제어 · 검증 상태 및 미검증 항목</strong></summary>

- **GPU 제어 범위**: ReBAR는 지원 설정이 관측되는 **게임 프로필**만 제어하며 BIOS 설정은 변경하지 않습니다. 모르는 형식 · 조회 실패 · 다른 사용자로 승격한 `SystemOnly` 범위에서는 실행하지 않습니다. 상세 내용은 [검증 · 제한](docs/reviews/2026-09-28-gpu-beta.md)을 참고하세요.
- **개발 · 리뷰 참고 문서**: [공유 리뷰 원장](docs/reviews/REVIEW_LEDGER.md), [현재 검증 · 제한](docs/reviews/2026-09-27-validation.md), [자동 조치 계약과 공식 명령 근거](docs/superpowers/specs/2026-09-27-first-release-actions.md).
- **남은 미검증 항목**: 실제 일반 권한 UI/UAC 흐름, 모니터 DPI 전환, 별도 .NET 미설치 PC, 모든 도구 버전 조합, 실제 재부팅 시 디스크 검사.

</details>

<details>
<summary><strong>테스트 카테고리 · 패키징 세부</strong></summary>

- `Category=Smoke`: 실제 PC 조회 및 소유한 임시 캐시/링크 fixture 검사(WMI · 링크 생성 권한과 npm/dotnet 설치 필요).
- `Category=Online`: 실제 NVIDIA · WUA 검색(설치 없음).
- `Category=Flaky`: 원인을 확정하지 못한 간헐 실패 테스트. 로컬 기본 명령에서는 실행하고 CI에서만 제외합니다([목록 · 이유](docs/ci-test-exclusions.md)).
- `Category=ToolSmoke`: `PCOPTIMIZER_TEST_PYTHON`에 Python 실행 파일을 명시한 pip fixture 정리 검증(제품 기본 검사 미사용).
- `PCOPTIMIZER_UI_ARTIFACTS`: 선택적으로 렌더링 테스트 PNG 저장 폴더 지정.
- **배포 세부**: `tools/package.ps1`은 `src/PcOptimizer.App/PcOptimizer.App.csproj`의 `<Version>`을 읽어 단일 파일 · self-contained(`win-x64`) 중간 publish 폴더(`dist/publish`, git 미추적)를 거쳐 `dist/PcOptimizer-v<Version>-win-x64.zip`을 생성합니다.
- **아이콘 재생성**: `powershell -NoProfile -ExecutionPolicy Bypass -File tools/make-icon.ps1 -Output src/PcOptimizer.App/Assets/app.ico` (외부 자산 없음, 교체 시 해당 파일만 변경).

</details>

## 소스에서 빌드

.NET SDK 10.0.404(`global.json` 고정)가 필요합니다. SDK를 올릴 때는 `dotnet restore --force-evaluate`로 잠금 파일도 함께 갱신하세요.

```powershell
# Release 빌드
dotnet build -c Release

# 기본 테스트 실행
dotnet test tests/PcOptimizer.Tests -c Release --no-build --filter "Category!=Smoke&Category!=Online&Category!=ToolSmoke"

# 배포 ZIP 패키징 (결과물: dist/PcOptimizer-v<Version>-win-x64.zip)
powershell -NoProfile -ExecutionPolicy Bypass -File tools/package.ps1
```

## 라이선스

- **라이선스**: [GNU GPL-3.0](LICENSE)
- **서드파티 고지**: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) (.NET 10 런타임 · WPF, `System.Management` · `System.CodeDom`, CommunityToolkit.Mvvm, WPF-UI, NVIDIA NVAPI · DLSSTweaks 선언, AMD ADLX 공개 API 자체 동적 바인딩 — 드라이버 · SDK 바이너리 미동봉)
- **규칙 데이터 (`winapp2.ini`)**: CC-BY-SA-4.0 — 저작자 표시와 변경 사항은 [`rules/LICENSE-winapp2.md`](rules/LICENSE-winapp2.md)(배포 ZIP의 `LICENSES/winapp2-CC-BY-SA-4.0.md`)를 따릅니다. `rules/`의 사본은 출처 확인용이며 앱은 어셈블리에 포함된 정책만 사용합니다.
