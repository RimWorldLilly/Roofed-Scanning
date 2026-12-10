# Roofed Scanning

RimWorld 1.7 모드입니다. 스캐너 건물을 지붕 아래에서도 작동하게 합니다.

## 지원 스캐너

- 장거리 광물 스캐너 (Long Range Mineral Scanner)
- 지하 투과 스캐너 (Ground-Penetrating Scanner)
- 궤도 스캐너 (Orbital Scanner, Odyssey DLC 필요)

## 작동 방식

이 모드는 XML의 `canBeUsedUnderRoof` 설정을 변경하지 않습니다. Harmony로 `RoofUtility.IsAnyCellUnderRoof(Thing)`의 반환값을 후처리하며, 전달된 Thing에 `CompScanner` 컴포넌트가 있을 때만 결과를 `false`로 변경합니다.

따라서 스캐너의 지붕 검사만 우회하고, 다른 건물의 지붕 검사나 바닐라의 지붕 관련 경고 처리는 원래 결과를 유지합니다. 다른 모드에서 `CompScanner`를 사용하는 스캐너도 같은 대상에 포함됩니다.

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

빌드 경로는 모드 루트 기준 상대경로로 구성되어 있습니다. 개인 PC의 드라이브 문자나 절대경로를 프로젝트에 저장하지 않습니다.

공통 빌드·경로·버전 관리 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 따릅니다.
