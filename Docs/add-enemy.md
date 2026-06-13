# 새 적 추가 방법 (add-enemy)

> 이 문서는 Rat(쥐) 구현을 기준으로 작성됨.
> 박쥐(`bat`)·사이클롭스(`cyclops`) 등 잡몹을 추가할 때 이 순서대로 따른다.

---

## 구조 요약

| 파일 | 역할 | 적 추가 시 변경? |
|------|------|-----------------|
| `Scripts/Enemy/EnemyData.cs` | 스탯·스프라이트 ScriptableObject 정의 | **변경 없음** |
| `Scripts/Enemy/EnemyController.cs` | 공통 이동·애니메이션·데미지·사망 로직 | **변경 없음** |
| `Scripts/Core/EnemySpawner.cs` | 풀 관리·스폰·디스폰 | **코드 변경 필요** |
| `Scripts/Core/SpawnerData.cs` | 웨이브 설정 ScriptableObject 정의 | **변경 없음** |
| `Resources/SpawnerData.asset` | 웨이브 수치 (인스펙터) | **asset 수정 필요** |
| `Resources/Enemies/RatData.asset` | Rat 스탯 (인스펙터) | **변경 없음** |
| `Resources/Enemies/BatData.asset` | **새로 생성** | — |
| `Prefabs/Enemy.prefab` | 공통 프리팹 1종 (재사용) | **변경 없음** |

**핵심 원칙**: `EnemyController`와 `Enemy.prefab`은 **공유 1종**. 적 타입은 `EnemyData` 자산으로만 구분.

---

## Step 1 — EnemyData 자산 생성

Project 창 우클릭 → `Game/EnemyData` → 이름을 `BatData`로 저장 위치: `Assets/Resources/Enemies/`

인스펙터에서 수치 입력 (§4 명세 참고):

| 필드 | Rat | Bat | Cyclops |
|------|-----|-----|---------|
| Max HP | 10 | 15 | 40 |
| Move Speed | 2.3 | 4.4 | 1.6 |
| Attack Power | 5 | 6 | 12 |
| Drop Exp | 1 | 2 | 3 |
| Sprites | rat_0, rat_1 | bat_0, bat_1 | cyclops_0, cyclops_1 |
| Anim Interval | 0.2 | 0.2 | 0.2 |
| Contact Damage Interval | 0.5 | 0.5 | 0.5 |

> 스프라이트 시트: `_GameKit/Sprites/{이름}.png` (128×64, PPU 64, 2프레임 슬라이스 → `{name}_0`, `{name}_1`)

---

## Step 2 — EnemySpawner 코드 확장

현재 `EnemySpawner`는 `_ratData` 단일 필드만 있어 한 종류만 스폰 가능.
복수 적 타입을 지원하려면 **웨이브별 스폰 풀** 방식으로 확장한다.

### 2-A. SpawnerData.WaveConfig에 적 목록 추가

`Scripts/Core/SpawnerData.cs`의 `WaveConfig` 구조체에 `_enemyPool` 필드를 추가:

```csharp
[Serializable]
public struct WaveConfig
{
    [SerializeField] private float      _startTime;
    [SerializeField] private float      _interval;
    [SerializeField] private int        _maxCount;
    [SerializeField] private EnemyData[] _enemyPool;   // ← 추가

    public float       StartTime  => _startTime;
    public float       Interval   => _interval;
    public int         MaxCount   => _maxCount;
    public EnemyData[] EnemyPool  => _enemyPool;       // ← 추가
}
```

### 2-B. EnemySpawner 정리

`EnemySpawner.cs`에서 `_ratData` 필드 제거, `SpawnEnemy()`를 풀에서 랜덤 선택으로 변경:

```csharp
// 제거
// [SerializeField] private EnemyData _ratData;

// SpawnEnemy() 변경
private void SpawnEnemy()
{
    var pool  = GetCurrentWave(GameManager.Instance.ElapsedTime).EnemyPool;
    var data  = pool[Random.Range(0, pool.Length)];   // 풀에서 랜덤 1종 선택

    EnemyController enemy = _pool.Get();
    enemy.transform.position = GetSpawnPosition();
    enemy.Init(data, _playerTransform, _player);
    _activeEnemies.Add(enemy);
}
```

---

## Step 3 — SpawnerData.asset 웨이브 설정 (인스펙터)

`Assets/Resources/SpawnerData.asset` 인스펙터에서 각 웨이브의 `Enemy Pool` 배열을 채운다:

| 웨이브 | Start Time | Interval | Max Count | Enemy Pool |
|--------|-----------|----------|-----------|------------|
| 0 | 0 | 3.0 | 6 | RatData |
| 1 | 30 | 2.5 | 10 | RatData, BatData |
| 2 | 75 | 2.0 | 15 | RatData, BatData, CyclopsData |
| 3 | 120 | 1.5 | 20 | RatData, BatData, CyclopsData |

> 위 수치는 무기(§5) 미구현 기간의 완화 값. 무기 추가 후 §8 원본 수치로 복원.

---

## Step 4 — 검증

1. Play Mode 진입 → 스페이스로 게임 시작
2. 0~30초: Rat만 스폰되는지 확인
3. 30초 이후: Bat가 섞여 나오는지 확인 (속도가 빨라야 함)
4. Console 에러 0 유지
5. 화면에서 31 units 이상 벗어난 적이 디스폰되는지 확인

---

## 참고 — 풀링 흐름

```
EnemySpawner.SpawnEnemy()
  └─ _pool.Get()                     // 비활성 EnemyController 꺼내기
       └─ enemy.Init(data, ...)       // 스탯·스프라이트 주입 (타입 결정 여기서)
            └─ _activeEnemies.Add()

적 처치 or 디스폰
  └─ EnemySpawner.Return(enemy)
       ├─ _activeEnemies.Remove()
       └─ _pool.Release()             // 비활성화 (Destroy 아님)
```

> `Enemy.prefab`은 1종 공유. `Init()`이 호출될 때 `EnemyData`가 주입되므로
> 스탯·스프라이트는 그 시점에 결정된다. 새 적을 추가해도 프리팹은 그대로.
