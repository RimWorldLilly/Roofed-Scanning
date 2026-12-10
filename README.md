# Roofed Scanning

RimWorld 1.7 모드입니다. 스캐너를 지붕 아래에 건설하고 작동할 수 있게 합니다.

## 지원 스캐너

- 장거리 광물 스캐너 (Long Range Mineral Scanner)
- 지하 투과 스캐너 (Ground-Penetrating Scanner)
- 궤도 스캐너 (Orbital Scanner, Odyssey DLC 필요)

## 작동 방식

건설 가능 여부와 건설 후 작동 여부를 별도로 처리합니다.

### 지붕 아래 건설: XML 패치

`Patches/AllowRoofedScannerPlacement.xml`에서 아래 스캐너 Def의 `placeWorkers` 중 `PlaceWorker_NotUnderRoof` 항목만 제거합니다.

- `GroundPenetratingScanner`
- `LongRangeMineralScanner`
- `OrbitalScanner` (Odyssey DLC가 있을 때)

기존 `placeWorkers` 전체를 교체하지 않으므로 `PlaceWorker_PreventInteractionSpotOverlap` 등 다른 배치 검사는 그대로 유지됩니다.

### 지붕 아래 작동: Harmony 패치

XML의 `canBeUsedUnderRoof` 설정만으로는 스캐너의 실제 사용 검사를 우회하지 않습니다. Harmony로 `RoofUtility.IsAnyCellUnderRoof(Thing)`의 반환값을 후처리하며, 대상 Thing에 `CompScanner` 또는 Odyssey의 `CompOrbitalScanner` 컴포넌트가 있을 때만 결과를 `false`로 변경합니다.

일반 스캐너는 `CompScanner.CanUseNow`에서 지붕 검사를 수행하고, Odyssey 궤도 스캐너는 별도의 `CompOrbitalScanner` 컴포넌트를 사용합니다. 두 종류를 모두 처리하되, 스캐너가 아닌 건물과 바닐라의 다른 지붕 검사에는 원래 반환값을 유지합니다. 다른 모드에서 `CompScanner`를 상속한 스캐너도 대상에 포함됩니다.

## 설치 및 의존성

1. 모드 폴더를 RimWorld의 `Mods` 디렉터리에 둡니다.
2. 모드 목록에서 **Roofed Scanning (1.7)**을 활성화합니다.
3. Harmony가 필요합니다.

## 개발 및 빌드

- 대상 게임: RimWorld 1.7
- 대상 프레임워크: .NET 10
- Harmony 참조: Steam Workshop의 Harmony 3.0 / RimWorld 1.7 어셈블리
- 프로젝트: `Source/RoofedScanning/RoofedScanning.csproj`
- 출력: `Assemblies/RoofedScanning.dll`
- 빌드: 저장소 루트의 `Build.bat`

빌드 스크립트는 SDK 버전을 특정 숫자로 고정하지 않습니다. `net10.0`을 대상으로 빌드할 수 있는 .NET SDK가 필요합니다. 빌드 경로는 모드 루트 기준 상대경로로 구성되어 있으며 개인 PC의 드라이브 문자나 절대경로를 저장하지 않습니다.

공통 빌드·경로·버전 관리 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 따릅니다.
