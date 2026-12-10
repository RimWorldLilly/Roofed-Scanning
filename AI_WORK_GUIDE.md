# AI_WORK_GUIDE.md — Roofed Scanning

> 작업 시작 전 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 처음부터 끝까지 읽는다. 공통 빌드·경로·버전·CHANGELOG 규칙은 베이스 문서를 따른다.

## 프로젝트 개요

- 모드 이름: Roofed Scanning (1.7)
- PackageId: `Kupie.IsJustDoingItLive.PlzDontHateMe.RoofedScanning`
- 저장소: https://github.com/RimWorldLilly/Roofed-Scanning
- 지원 버전: RimWorld 1.7
- 기능: 스캐너 건물이 지붕 아래에서 작동하도록 허용
- 의존성: Harmony 3.0 (RimWorld 1.7)

## 핵심 파일

| 경로 | 역할 |
|---|---|
| `Source/RoofedScanning/Entry.cs` | Harmony 초기화 및 PatchAll 호출 |
| `Source/RoofedScanning/ScannerPatch.cs` | 지붕 검사 반환값을 스캐너에 한정해 false로 변경 |
| `Source/RoofedScanning/RoofedScanning.csproj` | .NET 10 프로젝트 및 게임/Harmony DLL 참조 |
| `Build.bat` | 모드 루트 기준 경로 검사 및 Release 빌드 |
| `About/About.xml` | 모드 메타데이터 및 지원 게임 버전 |
| `README.md` | 일반 사용자 설명서 |
| `CHANGELOG.txt` | 커밋별 변경 기록 |

## 중요 구현 원칙

- XML의 `canBeUsedUnderRoof` 수정 방식은 사용하지 않는다. 사용자가 해당 방식으로는 동작하지 않음을 확인했다.
- `RoofUtility.IsAnyCellUnderRoof(Thing)` Harmony postfix 방식으로 지붕 검사를 우회한다.
- 반환값을 무조건 false로 만들면 바닐라의 다른 지붕 검사와 `Alert_CannotBeUsedRoofed`에도 영향을 줄 수 있으므로, 반드시 `thing.TryGetComp<CompScanner>() != null`인 경우에만 `__result = false`로 설정한다.
- 스캐너 이외의 Thing은 바닐라 반환값을 보존한다.
- 별도의 XML Patch로 스캐너 Def 또는 `placeWorkers` 전체를 교체하지 않는다.
- C# 변경 시 패치 대상 메서드 시그니처와 RimWorld 1.7 API를 확인한다.

## 확인된 게임 코드 연결

- `CompScanner.CanUseNow`는 `RoofUtility.IsAnyCellUnderRoof(this.parent)`를 호출하여 지붕 아래 사용을 거부한다.
- `Alert_CannotBeUsedRoofed` 역시 `RoofUtility.IsAnyCellUnderRoof`를 호출하여 지붕 아래 사용 불가 건물을 검색한다.
- 따라서 postfix는 스캐너에만 제한해야 한다. 전역 반환값을 항상 false로 덮어쓰지 않는다.

## 작업 상태 및 테스트

- 기존 구형 .NET Framework 프로젝트를 .NET 10 SDK 프로젝트로 전환한다.
- 1.7의 게임 루트 `Assembly-CSharp.dll`, `UnityStubs.dll`, Harmony 3.0 DLL 참조를 사용한다.
- 빌드 스크립트와 경로는 베이스 README 기준으로 유지한다.
- 게임 내 확인 항목: 스캐너가 지붕 아래에서 작동하는지, 일반 지붕 제한 건물의 경고가 계속 정상 표시되는지, Harmony 초기화 및 XML 로딩 오류가 없는지.
- 실제 게임 실행 검증은 별도로 수행해야 한다.
