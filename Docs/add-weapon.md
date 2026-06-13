# 새 무기 추가 방법 (add-weapon)

> 이 문서는 단검(Knife) 구현을 기준으로 작성됨.
> 도끼(`axe`)·창(`spear`) 등 무기를 추가할 때 이 순서대로 따른다.

---

## 구조 요약

| 파일 | 역할 | 무기 추가 시 변경? |
|------|------|-----------------|
| `Scripts/Weapon/WeaponData.cs` | 스탯·스프라이트 ScriptableObject 정의 | **변경 없음** |
| `Scripts/Weapon/WeaponKind.cs` | 무기 식별 열거형 | Knife·Axe·Spear 이미 등록됨 (신규 추가 시만 멤버 추가) |
| `Scripts/Player/PlayerWeapons.cs` | 무기 팩토리 + 매 프레임 Tick | **AddWeapon switch 케이스 추가** |
| `Scripts/Weapon/{Name}Weapon.cs` | IWeapon 구현체 | **새로 생성** |
| `Scripts/Weapon/{Name}Projectile.cs` | 투사체 MonoBehaviour | 투사체형 무기만 새로 생성 |
| `Resources/Weapons/{Name}Data.asset` | 수치 SO 자산 | **새로 생성** |
| `Prefabs/{Name}Projectile.prefab` | 투사체 프리팹 | 투사체형 무기만 새로 생성 |

**핵심 원칙**: `WeaponData`·`IWeapon` 계약은 고정(§4). 무기 고유 로직은 `{Name}Weapon.cs`에만 넣는다.

---

## 무기 유형 분류

| 유형 | 해당 무기 | 핵심 패턴 |
|------|-----------|-----------|
| 직선 투사체 | 단검(Knife) | Fire() → ObjectPool.Get → Rigidbody2D.linearVelocity 직선 발사 |
| 궤도형 | 도끼(Axe) | 생성자에서 궤도 오브젝트 스폰, Tick()에서 회전 + OverlapCircleAll 데미지 |
| 유도 투사체 | 창(Spear) | Fire() → ObjectPool.Get → 매 프레임 타겟 방향 조향(homing) |

---

## §5 수치표

| 필드 | Knife | Axe | Spear |
|------|-------|-----|-------|
| displayName | "단검" | "도끼" | "창" |
| damage | 10 | 6 | 15 |
| cooldown | 0.6 | 0.5 (재타격 간격) | 1.5 |
| range | 12.5 | 2.3 (궤도 반경) | 0 (유도, 미사용) |
| projectileCount | 1 | 3 | 1 |
| projectileSpeed | 21.9 | 0 (미사용) | 15.6 |
| projectileLifetime | 2 | 0 (미사용) | 3 |
| upgradeDamageRate | 0.2 | 0.2 | 0 |
| upgradeCooldownRate | 0.15 | 0.15 | 0 |
| cooldownFloor | 0.15 | 0.15 | 0 |
| prefab | KnifeProjectile.prefab | AxeOrbit.prefab | SpearProjectile.prefab |
| stageSprites | sword1·2·3 | axe1·2·3 | spear (1장) |

---

## Step 1 — WeaponData 자산 생성 (MCP execute_code)

`Assets/Resources/Weapons/{Name}Data.asset` 생성. 위 수치표에서 해당 열 값을 입력.

```csharp
// execute_code 예시 (AxeData)
var so = ScriptableObject.CreateInstance<WeaponData>();
// ... 필드 설정 (SerializedObject + FindProperty 방식)
AssetDatabase.CreateAsset(so, "Assets/Resources/Weapons/AxeData.asset");
AssetDatabase.SaveAssets();
```

스프라이트(`axe1`~`axe3`)는 `_GameKit/Sprites/` 에서 확인 후 연결.

---

## Step 2 — {Name}Weapon.cs 작성

### 공통 뼈대 (IWeapon §4 계약)

```csharp
public class {Name}Weapon : IWeapon
{
    private readonly WeaponData _data;
    private readonly Transform  _origin;
    private int   _damageStacks;
    private int   _cooldownStacks;
    private float _cooldownTimer;

    public WeaponData Data  => _data;
    public int        Level => 1 + _damageStacks + _cooldownStacks;

    public {Name}Weapon(WeaponData data, Transform origin)
    {
        _data   = data;
        _origin = origin;
    }

    public void Tick(float deltaTime) { /* 유형별 구현 */ }

    public void ApplyUpgrade(WeaponUpgradeType type)
    {
        switch (type)
        {
            case WeaponUpgradeType.Damage:   _damageStacks++;   break;
            case WeaponUpgradeType.Cooldown: _cooldownStacks++; break;
        }
    }
}
```

### 도끼(Axe) 패턴

생성자에서 `projectileCount`개 궤도 오브젝트를 스폰하고 `_origin` 자식으로 배치.
궤도 오브젝트는 Pool 미사용 — 무기 생명주기와 동일.

```csharp
private readonly List<AxeOrbit> _orbits = new();
private int _projectileStacks;
public int Level => 1 + _damageStacks + _cooldownStacks + _projectileStacks;

public AxeWeapon(WeaponData data, Transform origin)
{
    _data   = data;
    _origin = origin;
    SpawnOrbits(_data.ProjectileCount);
}

private void SpawnOrbits(int count)
{
    for (int i = 0; i < count; i++)
    {
        float angle = 360f / count * i;
        var go = Object.Instantiate(_data.Prefab, _origin);
        go.transform.localPosition = new Vector2(
            Mathf.Sin(angle * Mathf.Deg2Rad) * _data.Range,
            Mathf.Cos(angle * Mathf.Deg2Rad) * _data.Range
        );
        _orbits.Add(go.GetComponent<AxeOrbit>());
        _orbits[^1].Init(this);
    }
}

public void Tick(float deltaTime)
{
    // AxeOrbit들이 OnTriggerStay2D에서 직접 데미지 처리 — Tick은 회전만
    _origin.Rotate(Vector3.forward, 120f * deltaTime);
}

public void ApplyUpgrade(WeaponUpgradeType type)
{
    switch (type)
    {
        case WeaponUpgradeType.Damage:         _damageStacks++;     break;
        case WeaponUpgradeType.Cooldown:       _cooldownStacks++;   break;
        case WeaponUpgradeType.ExtraProjectile:
            _projectileStacks++;
            SpawnOrbits(1);  // 궤도 오브젝트 1개 추가
            break;
    }
}

// AxeOrbit에서 호출 — 현재 데미지 계산 위임
public int GetDamage() =>
    Mathf.RoundToInt(_data.Damage * (1f + _data.UpgradeDamageRate * _damageStacks));

// AxeOrbit에서 호출 — 재타격 쿨다운
public float GetHitCooldown() =>
    Mathf.Max(_data.CooldownFloor, _data.Cooldown * (1f - _data.UpgradeCooldownRate * _cooldownStacks));
```

### 창(Spear) 패턴 (강화 없음)

```csharp
private readonly ObjectPool<SpearProjectile> _pool;
private readonly int _enemyMask;

public SpearWeapon(WeaponData data, Transform origin)
{
    _data      = data;
    _origin    = origin;
    _enemyMask = LayerMask.GetMask(Layers.Enemy, Layers.Boss);
    // ObjectPool 생성 + Prewarm (KnifeWeapon 참조)
}

public void Tick(float deltaTime)
{
    _cooldownTimer -= deltaTime;
    if (_cooldownTimer > 0f) return;
    if (Fire()) _cooldownTimer = _data.Cooldown;
}

private bool Fire()
{
    var hits = Physics2D.OverlapCircleAll(_origin.position, 50f, _enemyMask);
    if (hits.Length == 0) return false;
    // 최근접 적 찾기 (KnifeWeapon 참조)
    var proj = _pool.Get();
    proj.transform.position = _origin.position;
    proj.Launch(nearest, _data.ProjectileSpeed, _data.Damage,
                _data.StageSprites[0], _data.ProjectileLifetime);
    return true;
}

public void ApplyUpgrade(WeaponUpgradeType type) { }  // 창은 강화 없음
```

---

## Step 3 — {Name}Projectile.cs 작성 (투사체형만)

### 직선 투사체 (Knife 패턴)

`KnifeProjectile.cs`를 기반으로 클래스명·컴포넌트명만 바꿔 작성.

### 유도 투사체 (Spear 패턴)

`KnifeProjectile.cs`에서 달라지는 부분만 표시:

```csharp
private Transform _target;
private float     _speed;

// Launch 시그니처 변경 — dir 대신 target
public void Launch(Transform target, float speed, int damage, Sprite sprite, float lifetime)
{
    _target    = target;
    _speed     = speed;
    _damage    = damage;
    _lifeTimer = lifetime;
    _sr.sprite = sprite;
    // rotation은 Update()에서 매 프레임 갱신
}

private void Update()
{
    if (_target != null && _target.TryGetComponent<IDamageable>(out var d) && d.IsAlive)
    {
        Vector2 dir        = ((Vector2)(_target.position - transform.position)).normalized;
        _rb.linearVelocity = dir * _speed;
        transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, dir));
    }
    _lifeTimer -= Time.deltaTime;
    if (_lifeTimer <= 0f) Despawn();
}
```

### 도끼 궤도 오브젝트 (AxeOrbit)

투사체가 아니라 접촉 데미지 오브젝트. `OnTriggerStay2D` 기반.

```csharp
public class AxeOrbit : MonoBehaviour
{
    private AxeWeapon _owner;
    private readonly Dictionary<Collider2D, float> _hitTimers = new();
    private int _enemyLayer;
    private int _bossLayer;

    private void Awake()
    {
        _enemyLayer = LayerMask.NameToLayer(Layers.Enemy);
        _bossLayer  = LayerMask.NameToLayer(Layers.Boss);
    }

    public void Init(AxeWeapon owner) => _owner = owner;

    private void OnTriggerStay2D(Collider2D other)
    {
        int layer = other.gameObject.layer;
        if (layer != _enemyLayer && layer != _bossLayer) return;

        if (!_hitTimers.TryGetValue(other, out float timer) || timer <= 0f)
        {
            if (other.TryGetComponent<IDamageable>(out var target))
                target.TakeDamage(_owner.GetDamage());
            _hitTimers[other] = _owner.GetHitCooldown();
        }
    }

    private void Update()
    {
        var keys = new List<Collider2D>(_hitTimers.Keys);
        foreach (var k in keys)
            _hitTimers[k] -= Time.deltaTime;
    }
}
```

---

## Step 4 — PlayerWeapons.AddWeapon() 등록

`Assets/Scripts/Player/PlayerWeapons.cs` — AddWeapon switch에 케이스 추가:

```csharp
IWeapon weapon = kind switch
{
    WeaponKind.Knife => new KnifeWeapon(data, transform),
    WeaponKind.Axe   => new AxeWeapon(data, transform),   // ← 추가
    WeaponKind.Spear => new SpearWeapon(data, transform),  // ← 추가
    _                => null
};
```

---

## Step 5 — 프리팹 생성 (MCP execute_code, 투사체형만)

`KnifeProjectile.prefab`과 동일한 구조로 생성:

| 컴포넌트 | 설정 |
|----------|------|
| Rigidbody2D | Body Type = Kinematic, Gravity Scale = 0 |
| CircleCollider2D | Is Trigger = true, Radius ≈ 0.2 |
| SpriteRenderer | 기본값 |
| {Name}Projectile | 스크립트 컴포넌트 |
| Layer | PlayerProjectile |

도끼 궤도 오브젝트 프리팹은 위와 동일하지만 `AxeOrbit` 컴포넌트 사용.

---

## Step 6 — 검증

1. `read_console` → 컴파일 에러 0
2. Play Mode → 해당 무기 발사·데미지 동작 확인
3. 도끼: 강화(`ApplyUpgrade(ExtraProjectile)`) 후 궤도 오브젝트 1개 추가되는지 확인
4. 창: 타겟이 죽은 뒤 직진하다 수명 만료로 소멸되는지 확인

---

## 참고 — 풀링 흐름 (투사체형)

```
{Name}Weapon.Fire()
  └─ _pool.Get()                         // 비활성 투사체 꺼내기
       └─ proj.Launch(target/dir, ...)    // 방향·속도·데미지 주입
            └─ Rigidbody2D.linearVelocity

명중 or 수명 만료
  └─ {Name}Projectile.Despawn()
       ├─ linearVelocity = zero
       └─ _pool.Release(this)             // 비활성화 (Destroy 아님)
```

도끼는 풀 미사용 — 궤도 오브젝트가 무기 생명주기와 함께 씬에 상주.
