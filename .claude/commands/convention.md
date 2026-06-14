---
description: convention.md 기준 코드 위반 점검 (검토만, 자동 수정 X)
argument-hint: "[파일/폴더 경로 — 생략 시 변경된 .cs]"
allowed-tools: Read, Grep, Glob, Bash(git diff:*), Bash(git status:*)
---

`Docs/convention.md` 를 기준 삼아 코드 규약 위반을 **점검만** 한다.
**절대 코드를 수정하지 않는다** (Edit/Write 금지). 발견 → 보고 → 끝. 수정 여부는 사용자가 결정.

## 1단계 — 기준 로드
먼저 `Docs/convention.md` 를 **직접 읽는다** (기억에 의존 금지 — 계약은 거기 적힌 게 진실).

## 2단계 — 점검 대상 결정
- 인자가 있으면: `$ARGUMENTS` 경로의 `.cs` 파일.
- 인자가 없으면: `git diff --name-only HEAD` + 스테이징/미추적 중 `.cs` 만. (변경분만 집중)
- 대상이 0개면 그 사실을 알리고 멈춘다.

## 3단계 — 점검 항목 (convention.md 기준, 위반 시 file:line)
**A. 프로젝트 고유 규약 (§1)**
- [ ] 필드 노출은 `[SerializeField] private` 만 — `public` 필드 금지 (읽기 노출은 프로퍼티)
- [ ] 게임플레이 수치 매직 넘버 금지 → ScriptableObject 데이터로
- [ ] `Update()` 안에서 `GetComponent`/`FindObjectOfType` 호출 금지 (Awake/Start 캐시)
- [ ] 매니저는 `Singleton<T>` 상속 (직접 싱글톤 X), 파생 `Awake`는 `base.Awake()` 먼저
- [ ] 풀링은 `UnityEngine.Pool.ObjectPool<T>` (커스텀 풀 X)

**B. 기본 컨벤션 (§1)**
- [ ] 한 파일 한 public 타입, 파일명 = 타입명
- [ ] 접근 제한자 명시 (private 생략 금지)
- [ ] 미사용 `using` 제거
- [ ] 컴포넌트 캐시는 `TryGetComponent` + null 가드
- [ ] 이벤트 구독 `OnEnable` / 해제 `OnDisable` (누수 방지)
- [ ] 태그·레이어 문자열 하드코딩 금지 → `LayerMask`/상수
- [ ] 시간 의존 로직은 `Time.deltaTime`
- [ ] 주석은 '왜'만 (자명한 코드 주석 금지)

**C. 네이밍 (§1)**
- [ ] MonoBehaviour = 역할 명사 / ScriptableObject = `~Data` 접미사 / 인터페이스 = `I` 접두사

**D. 계약 고정값 (§3·§4) — 가장 중요**
- [ ] 인터페이스 시그니처가 §4 와 일치 (`IDamageable.TakeDamage(int)`, `IWeapon.Tick(float)`/`ApplyUpgrade(WeaponUpgradeType)`, `IPickup.OnPickup(PlayerController)`)
- [ ] 열거형 이름·멤버가 §4 와 일치 (`GameState`, `WeaponUpgradeType`, `WeaponKind`, `StatKind`, `UpgradeCategory`)
- [ ] SO 필드 **이름**이 §4 와 일치 (`WeaponData.cooldown`(≠coolTime), `EnemyData.dropExp` 등)
- [ ] `GameManager`/`PlayerController` 공개 표면이 §4 와 일치
- [ ] SO 데이터 카탈로그 경로 `Assets/Resources/{Enemies,Weapons,Upgrades}/`
- 제공 인프라(`Singleton.cs` 등) 수정 여부 — 수정됐으면 위반(§3 수정 금지)

## 4단계 — 보고 형식
```
## /convention 점검 결과
대상: <파일 목록>

위반 N건 / 통과

### 위반 상세
1. `경로:줄` — [§N 규칙명] 무엇이 어긋났는지 한 줄
   제안: 어떻게 고치면 되는지 (※ 적용하지 않음, 설명만)
```
- 위반 0건이면 "위반 없음"만 간단히.
- 확실치 않은 건 추측하지 말고 "확인 필요"로 분리.
- 끝맺음: 자동 수정 안 함을 명시하고, 고칠 항목을 골라 말해달라고 안내.
