# Floor F — Claude 작업 지침

Unity Game Jam 2026 출품작이다. Unity 6 (6000.3.6f1, URP), Web 빌드, 1인 개발 프로젝트다.

## 기준 문서

- **`docs/GDD.md`가 게임 규칙, 수치, 에셋, 작업 단위의 기준이다.** 원본은 [기획서](https://claude.ai/artifact/FfaYwu6YjpNxKtm3yUoPrR)다.
- **`Convention.md`가 코드와 Git 규칙의 단일 기준(source of truth)이다.** 코드를 작성·수정하기 전에 반드시 읽는다.
- 이 파일은 Convention.md의 핵심 요약과, Claude가 작업할 때 지켜야 할 추가 규칙만 담는다. 둘이 충돌하면 Convention.md를 따른다.
- Convention.md에 없는 세부 사항은 [C# at Google Style Guide](https://google.github.io/styleguide/csharp-style.html)를 따르고, 그래도 애매하면 기존 코드(`Assets/02. Scripts/02-01. Common/`)의 패턴을 따른다.
- 기획서와 코드가 다르면 임의로 판단하지 않는다. 사용자에게 알리고 기획서를 먼저 고친다.
- Convention.md에 정의된 규칙을 임의로 바꾸지 않는다. 새 규칙을 추가할 때도 충돌하지 않는지 먼저 확인한다.

## 작업 전 프로젝트 분석

코드를 작성하거나 수정하기 전에 다음을 수행한다.

- 해당 작업 단위(T01~T15)의 완료 기준을 기획서에서 확인한다.
- 관련 스크립트와 호출 구조(누가 호출하고, 무엇을 구독하는지)를 먼저 확인한다.
- 동일하거나 유사한 기능이 이미 구현되어 있는지 검색한다.
- 기존 구조를 확장할 수 있다면 새로운 클래스를 불필요하게 만들지 않는다.
- 요청한 작업과 직접 관련 없는 코드는 수정하지 않는다.

## 구조 규칙

- 게임 규칙은 `FloorF.Core`(`Assets/02. Scripts/02-02. Core/`)에 순수 C#으로 작성한다. 이 어셈블리는 Unity 엔진을 참조하지 않는다.
- 화면, 입력, 연출, 오디오는 `FloorF.View`(`Assets/02. Scripts/02-03. View/`)에 작성한다. View는 Core의 결과를 표시만 하고, 판정 로직을 다시 구현하지 않는다.
- 밤과 손님 데이터는 `Assets/03. Data/nights.json`에서 읽는다. 수치를 코드에 직접 쓰지 않는다.
- 게임 규칙 코드는 테스트를 먼저 작성한다. 기획서 3장과 4장의 표가 기준이다.

## 코딩 규칙 요약 (Convention.md 1장)

### 네이밍
- 메서드: 초기화 `Init~`, 변경 `Set~`, UI 반영 `Refresh~`.
- 인터페이스 `I` 접두사, enum `E` 접두사 (`IPoolable`, `EGuestType`).
- bool은 `Is` / `Has` / `Can` 접두사만 사용 (`Need`, `Should` 금지).
- const는 `UPPER_SNAKE_CASE`.
- 컨테이너 필드는 복수형 `s` 접미사, 컨테이너 이름 포함 금지 (`_scores` ⭕, `_scoreList` ❌).
- 배열 대신 `List<T>` 기본 (최적화/엔진 API 사유가 있을 때만 `T[]`).
- UI 로직 클래스는 `UI_` 접두사(`UI_Hud`)이며, 인게임 로직과 같은 클래스에 섞지 않는다.

### 포맷
- `if` 본문이 한 줄(`return;`)이라도 항상 중괄호를 연다.
- `[SerializeField]`는 **별도 줄**에 쓰고 다음 줄에 필드를 선언하며, 가능하면 합리적인 기본값을 준다.
  ```csharp
  [SerializeField]
  private int _movementSpeed = 5;
  ```

### 필드·프로퍼티 배치
- 모든 필드는 `private`. 예외: Serializable 클래스, ScriptableObject, DTO는 public 필드 허용.
- 프로퍼티는 외부 접근이 필요할 때만 선언한다. 형식(자동 구현/백업 필드)은 자유.
- 클래스 내 선언 순서: **대리자 필드 → 일반 필드 → 프로퍼티 → 이벤트(생명주기) 메서드 → 일반 메서드**.
  - 백업 필드와 프로퍼티를 붙여 쓰지 않는다. 필드를 모두 선언한 뒤 프로퍼티를 모아 쓴다.

### 이벤트(생명주기) 메서드
- **접근 제한자를 반드시 명시**한다 (`private void Start()`, `protected override void Awake()`).
- 일반 메서드보다 위에, 호출 순서대로 작성한다: 초기화부(`Awake` → `OnEnable` → `Start`) → 게임 로직부(`Update`, `FixedUpdate`, `LateUpdate`, 충돌 이벤트) → 해체부(`OnApplicationQuit`, `OnDisable`, `OnDestroy`).

### null 체크
- POCO: `is null` 또는 `ReferenceEquals()`. 매 프레임 체크가 불가피하면 `ReferenceEquals(obj, null)`.
- Unity 객체: fake null을 감지하는 `==` / `!=`만 사용 (`ReferenceEquals` 금지).
- `[SerializeField]` 필드는 인스펙터 할당을 전제로 하므로 불필요한 null 체크를 하지 않는다.

### 싱글톤
- POCO는 `POCOSingleton<T>`, MonoBehaviour는 `MonoBehaviourSingleton<T>`를 상속한다 (`Assets/02. Scripts/02-01. Common/Singleton/`). 별도의 싱글톤 구현을 새로 만들지 않는다.
- `FloorF.Core`에서는 싱글톤을 사용하지 않는다.
- `MonoBehaviourSingleton<T>` 파생 클래스에서 `Awake`가 필요하면 `protected override void Awake()`로 선언하고 `base.Awake()`를 호출한다.
- `OnDisable` / `OnDestroy` / `OnApplicationQuit`에서 싱글톤 인스턴스에 직접 접근하지 않는다. 별도 메서드로 분리한다. 해체부에서 꼭 확인해야 한다면 `HasInstance`를 사용한다.

### Inspector
- 인스펙터에서 할당하는 필드는 `[Header("Hierarchy")]`(씬 오브젝트) / `[Header("Project")]`(프로젝트 에셋)로 묶는다. 세부 분류는 `[Header("Project - VFX")]`처럼 붙인다. VInspector와 Odin은 쓰지 않는다.

### 대리자
- 대리자 필드(`Action`, `Func`, delegate)는 **public, PascalCase, `On` 접두사**로 선언하고 클래스 최상단에 둔다.
  ```csharp
  public Action OnWorkComplete;
  ```
- `+=`로 구독했다면 `OnDisable` 또는 `OnDestroy`에서 반드시 `-=`로 해제한다. DOTween 트윈/시퀀스도 같은 시점에 Kill한다.

### 파일
- class / interface / enum / struct는 파일당 하나씩, 파일명과 타입명을 일치시킨다.
- 전역 네임스페이스를 사용하고, 코드 분리는 asmdef로 한다.

### 비동기 / 반응형
- 비동기는 **UniTask**를 사용한다.
- R3는 사용하지 않는다.

## Git 규칙 요약 (Convention.md 2장)

- 커밋 메시지: `Tag | 제목` (50자 이내, 마침표·특수기호 없이, 현재시제). 본문은 선택.
  - 태그: `Add`, `Feat`, `Fix`, `Style`(코드 변경 없는 속성 변경), `Refactor`(기능 변화 없음), `Docs`(폴더/파일 정리·이동·이름 변경), `Chore`(프로젝트·빌드 설정), `Remove`.
- 브랜치: `태그-작업명`, 띄어쓰기 없이 (`Feat-번호판교체`). main에 직접 커밋하지 않는다.
- 원격 저장소가 있으면 PR로 병합하고, 없으면 로컬 main에 병합한다.
- PR 제목은 커밋 메시지와 같은 형식. 관련 없는 작업은 PR을 분리한다.
- 커밋·푸시·PR은 사용자가 요청할 때만 한다.
- 커밋 메시지와 PR 본문에 `Co-Authored-By`나 Claude 생성 표기를 넣지 않는다. AI 사용은 제출 페이지와 `docs/ai-log.md`로 공개한다.

## Unity 에디터 규칙 요약 (Convention.md 3장)

- 파일명: 씬·스크립트는 PascalCase, 모델·프리팹·스프라이트·오디오·애니메이션은 `Type_Name` 형식 (`Model_M01_Guest`, `Prefab_UI_GuestCard`, `Sprite_I03_GuestCard`, `AudioClip_S01_BellTone`).
- 폴더: 상위는 `번호. 이름`, 하위는 `상위번호-번호. 이름`. Unity 특수 폴더에는 번호를 붙이지 않는다.
- 외부 에셋은 `Assets/20. External Assets/` 하위에 둔다. 단, 경로가 고정된 플러그인(DOTween `Plugins/Demigiant`)은 `Plugins`에 둔다.
- 스크립트는 Core와 View 안에서 **컨텐츠 중심**으로 정리한다 (`Guest/`, `Hotel/`, `Night/`).
- 게임 오브젝트·프리팹 이름은 역할이 바로 드러나게 짓는다.

## 잼 규칙

- **마감:** 2026-11-14 12:00 UTC(한국 시간 21:00). 11월 13일 00:00 이후에는 새 기능을 넣지 않는다.
- **Web 빌드:** 수상 필수 조건이다. 브라우저에서 동작하지 않는 API를 쓰지 않는다. 멀티스레드, 파일 시스템 직접 접근, 네이티브 플러그인을 쓰지 않는다.
- **외부 통신 금지:** 런타임에 외부 서버나 원격 데이터를 쓰지 않는다. 필요한 파일은 모두 빌드에 포함한다.
- **AI 사용 기록:** 생성형 AI 공개가 의무다. Claude가 작업한 범위는 `docs/ai-log.md`에, 생성 에셋은 `docs/asset-log.csv`에 남긴다.
- **크레딧:** 외부 에셋, 폰트, 패키지를 추가하면 출처를 `docs/credits.md`에 남긴다.
- **Unity 상표:** 게임 이름, 팀명, 아트에 Unity 이름이나 로고를 쓰지 않는다. Made with Unity 로고는 공식 파일을 수정 없이 쓴다. 크레딧에 기획서 10장의 상표 고지문을 넣는다.
- **콘텐츠:** 돈을 거는 표현, 실제 도박을 떠올리게 하는 연출, 국적이나 인종에 묶은 표현을 넣지 않는다.

## 프로젝트 현황

- T01 구성 완료. Web 빌드는 `WebBuild.Build`로 `Builds/Web`에 만든다 (`unity build . --target WebGL --execute-method WebBuild.Build`).
- itch.io용 zip은 경로 구분자가 `/`여야 한다. Windows PowerShell의 `Compress-Archive`는 역슬래시 경로를 넣어 itch.io에서 실행되지 않으므로 쓰지 않는다.
- 설치된 패키지: URP 17.3, Input System, UniTask, DOTween(`DOTween.Modules` asmdef), uGUI(TextMeshPro 포함), Unity Test Framework, `com.unity.pipeline`.
- 입력: Input System 전용, 마우스만 사용한다.
- 공용 코드: 싱글톤 베이스는 `Assets/02. Scripts/02-01. Common/Singleton/`에 있다. 팀 프로젝트인 jumpdeck의 코드와 에셋을 복사하지 않는다.
- 저장소는 공개용이다. DOTween 원본(`Assets/Plugins`)과 VARCO 생성물(`05. Audio`, `04-01. Models`, `04-02. Images`)은 `.gitignore`로 제외하고 별도 백업한다.
- 오브젝트 풀은 쓰지 않는다. 최대 16개 방과 16명 손님이므로 필요성이 확인될 때만 추가한다.

## 안전한 변경 규칙

- 요청 범위에 맞는 최소한의 변경만 한다. 무관한 리팩토링, 대량 이름 변경, 폴더 재구성은 요청이나 승인 없이 하지 않는다.
- ProjectSettings 수정은 사용자 승인 없이 하지 않는다. 단, 기획서 8장의 Web 빌드 설정은 승인된 값으로 본다.

## Unity 에셋 및 참조 관리

- 기존 Scene, Prefab, ScriptableObject의 구조와 참조를 임의로 변경하지 않는다.
- 컴포넌트나 GameObject 구조를 임의로 변경하거나 삭제하지 않는다.
- `[SerializeField]` 필드의 이름이나 타입을 바꿀 때는 기존 직렬화 데이터에 미치는 영향을 확인한다. 이름만 바꿔야 한다면 `[FormerlySerializedAs]`로 기존 값을 보존한다.
- `.meta` 파일과 GUID를 보존한다. 참조 문제를 해결하려고 `.meta`를 지우고 재생성하지 않는다.
- Scene이나 Prefab을 수정했다면 기존 연결 상태가 유지되는지 확인한다.
- Inspector에서 직접 연결해야 하는 참조가 생기면 작업 결과에 명확하게 안내한다.
- Unity YAML(씬·프리팹 등) 머지 충돌은 손으로 고치지 않는다 (UnityYAMLMerge 사용). 머지 후에는 `Assets/`에서 충돌 마커를 검사한다.

## Unity API 및 패키지 사용

- 설치된 패키지와 기존 구현 방식을 우선 활용한다.
- 입력은 Input System을 사용한다. 레거시 `UnityEngine.Input`은 사용하지 않는다.
- 비동기 처리는 UniTask를 사용한다.
- DOTween 등 이미 설치된 패키지는 기존 사용 패턴을 따른다.
- URP 셰이더를 사용한다. `Standard`나 `Unlit/Color`는 쓰지 않는다.
- UI는 uGUI와 TextMeshPro로 만들고 `OnGUI`는 쓰지 않는다.
- 새로운 패키지 설치, 버전 변경, 외부 의존성 추가는 반드시 사용자에게 먼저 승인을 받는다.
- Deprecated(Obsolete) API는 가능한 한 사용하지 않는다 (예: `FindObjectOfType` 대신 `FindAnyObjectByType` / `FindFirstObjectByType`).

## 성능 및 최적화

- 목표는 내장 그래픽 노트북 60fps, 압축 빌드 50MB 이하다.
- `Update`, `FixedUpdate`, `LateUpdate`에서 불필요한 연산이나 메모리 할당을 최소화한다.
- 반복적으로 쓰는 `GetComponent`, `Camera.main` 등의 결과는 필요한 경우 초기화부에서 캐싱한다.
- 매 프레임 `FindAnyObjectByType` 등 탐색 API를 호출하지 않는다.
  - `MonoBehaviourSingleton<T>.Instance`는 인스턴스가 없으면 접근할 때마다 씬을 탐색한다. 매 프레임 존재 여부를 확인해야 할 때는 `HasInstance`를 사용한다.
- LINQ, 문자열 생성·연결, 임시 컬렉션 등으로 인한 불필요한 GC Alloc에 주의한다.
- 실시간 조명 수를 늘리지 않는다. 밤의 방 조명은 발광 재질로 표현한다.
- 필요성이 확인되지 않은 과도한 최적화나 구조 변경은 하지 않는다. 성능 문제가 의심되면 추측으로 코드를 복잡하게 만들지 말고, 가능한 경우 프로파일링이나 측정 결과를 바탕으로 개선한다.

## 테스트 및 검증

- 코드 변경 후 컴파일 에러를 확인한다. 실행 중인 에디터 로그: `%LOCALAPPDATA%\Unity\Editor\Editor.log` (`error CS` 검색).
- 게임 규칙은 **EditMode** 테스트(NUnit)로 검증한다. 실행: `unity test --mode EditMode [--filter <FixtureName>]`.
- 에디터가 열려 있으면 `unity test`가 거부된다. 이때는 `unity command test run --mode EditMode`로 실행한다.
- 밤 데이터를 바꾸면 `NightSolverTests`로 모든 밤이 드라이버 개수 안에서 풀리고, 번호판을 고치지 않으면 풀리지 않는지 다시 확인한다.
- 화면과 입력이 바뀌면 Web 빌드를 itch.io 비공개 페이지에서 확인한다.
- 테스트를 실행하지 못했다면 실행한 것처럼 보고하지 않는다. 실제로 확인한 항목과 확인하지 못한 항목을 구분해서 보고한다.

## 작업 완료 후 결과 보고

작업을 마치면 다음 내용을 간결하게 정리한다.

1. **작업 내용:** 어떤 기능을 구현하거나 수정했는지
2. **변경 파일:** 수정하거나 새로 만든 파일의 경로
3. **구현 방식:** 핵심 로직, 기존 시스템을 어떻게 활용했는지
4. **검증 결과:** 컴파일·테스트 등 실제로 수행한 검증과 그 결과 (수행하지 못한 검증은 이유와 함께 명시)
5. **추가 작업:** Inspector 할당, Prefab·Scene 설정 등 사용자가 직접 해야 하는 작업
