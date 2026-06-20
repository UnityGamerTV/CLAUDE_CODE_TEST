---
description: 새 잡몹 적 추가 — EnemyData SO 생성, 스프라이트 연결, 웨이브 설정까지
argument-hint: "[enemy 이름 (예: bat, cyclops) — 생략 시 질문]"
allowed-tools: Read, Bash, Glob, Grep, Edit, Write, mcp__UnityMCP__execute_code, mcp__UnityMCP__read_console, mcp__UnityMCP__refresh_unity
---

`Docs/add-enemy.md`를 참고해 새 잡몹 적을 추가한다.
사용자 확인이 필요한 분기에서는 반드시 물어보고 멈춘다. 코드·자산 수정 전에 판단 근거를 한 줄로 먼저 말한다.

---

## 0단계 — 이름 확인

`$ARGUMENTS`가 비어 있으면 다음과 같이 질문한다:
> "추가할 적의 영문 이름을 입력해주세요. (PNG 파일명 기준, 예: bat)"

이름을 받으면 **소문자로 정규화**한다. 이하 표기:
- `{name}` = 소문자 이름 (예: `bat`)
- `{Name}` = 첫 글자 대문자 (예: `Bat`)

---

## 1단계 — PNG 존재 확인

Glob으로 `Assets/_GameKit/Sprites/{name}.png` 존재 여부를 확인한다.

### PNG가 없을 때

다음과 같이 알리고 선택을 받는다:
> "`{name}.png` 이미지를 `Assets/_GameKit/Sprites/` 에서 찾을 수 없습니다.
> 어떻게 할까요?
> 1. 다른 이름으로 재시도
> 2. 이미지 없이 계속 진행 (스프라이트 필드 비워둠)
> 3. 취소"

- 1 선택 → 0단계로 돌아간다
- 2 선택 → 스프라이트 없이 다음 단계로 진행
- 3 선택 → 작업 종료

### PNG가 있을 때

`execute_code`로 서브 스프라이트 목록을 조회해 `{name}_0`, `{name}_1` 이 존재하는지 확인한다:

```csharp
var assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/_GameKit/Sprites/{name}.png");
// Sprite 타입만 필터링해 이름 목록 반환
```

서브 스프라이트가 없으면:
> "PNG는 있지만 스프라이트 슬라이스가 안 돼 있습니다.
> Unity 에디터에서 `{name}.png`를 2프레임(128×64, PPU 64)으로 슬라이스한 뒤 계속하겠습니까?
> 1. 슬라이스 후 계속 진행 (스프라이트 연결은 직접)
> 2. 취소"

- 1 선택 → 스프라이트 연결 없이 진행 (4단계에서 안내)
- 2 선택 → 작업 종료

---

## 2단계 — 자산 중복 확인

Glob으로 `Assets/Resources/Enemies/{Name}Data.asset` 존재 여부를 확인한다.

이미 존재하면:
> "`{Name}Data.asset`이 이미 존재합니다. 덮어쓸까요?"

- 덮어쓰기 → 계속
- 취소 → 작업 종료

---

## 3단계 — EnemySpawner 코드 확장 확인

`Assets/Scripts/Core/SpawnerData.cs`를 읽어 `WaveConfig` 구조체에 `_enemyPool` 필드가 있는지 확인한다.

### 없을 때 — 코드 확장 적용

`Docs/add-enemy.md` Step 2에 따라 두 파일을 수정한다.

**SpawnerData.cs** — WaveConfig에 아래 필드와 프로퍼티 추가:
```csharp
[SerializeField] private EnemyData[] _enemyPool;
public EnemyData[] EnemyPool => _enemyPool;
```

**EnemySpawner.cs** — `_ratData` 필드 제거, `SpawnEnemy()`를 풀 랜덤 선택 방식으로 교체:
```csharp
private void SpawnEnemy()
{
    var pool  = GetCurrentWave(GameManager.Instance.ElapsedTime).EnemyPool;
    var data  = pool[Random.Range(0, pool.Length)];
    EnemyController enemy = _pool.Get();
    enemy.transform.position = GetSpawnPosition();
    enemy.Init(data, _playerTransform, _player);
    _activeEnemies.Add(enemy);
}
```

수정 후 `mcp__UnityMCP__read_console`로 컴파일 에러를 확인한다. 에러가 있으면 즉시 수정 후 계속한다.

### 이미 있을 때

다음 단계로 넘어간다.

---

## 4단계 — EnemyData 자산 생성

`execute_code`로 `Assets/Resources/Enemies/{Name}Data.asset`을 생성한다.
1단계에서 `{name}_0`, `{name}_1` 서브 스프라이트가 확인된 경우 `_sprites` 배열에 연결한다.

수치(maxHP, moveSpeed 등)는 아직 SO 기본값 상태이므로, 완료 보고(6단계)에서 인스펙터 입력을 안내한다.

---

## 5단계 — SpawnerData 웨이브 연결

다음과 같이 질문한다:
> "SpawnerData.asset의 몇 번 웨이브(0~3)부터 `{Name}`이 등장해야 하나요?
> (§4 기준: Rat=0, Bat=1, Cyclops=2)"

입력받은 시작 인덱스부터 마지막 웨이브(3)까지 각 `_enemyPool` 배열에 `{Name}Data.asset`을 추가한다.
이미 배열에 포함돼 있으면 중복 추가하지 않는다.

---

## 6단계 — 완료 보고

아래 형식으로 보고한다:

```
## /add-enemy {name} 완료

생성: Assets/Resources/Enemies/{Name}Data.asset
웨이브: {시작 인덱스}번({startTime}초)부터 등장

### 남은 에디터 작업
- [ ] {Name}Data.asset 인스펙터 → 수치 입력 (Docs/feature-spec/04-enemy.md §4 참고)
- [ ] (슬라이스 미완료인 경우) `{name}.png` → 2프레임 슬라이스 후 Sprites 필드 연결
```
