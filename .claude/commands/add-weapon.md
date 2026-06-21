---
description: 새 무기 추가 — WeaponData SO·무기 클래스·투사체·프리팹·PlayerWeapons 등록까지
argument-hint: "[weapon 이름 (예: axe, spear) — 생략 시 질문]"
allowed-tools: Read, Bash, Glob, Grep, Edit, Write, mcp__UnityMCP__execute_code, mcp__UnityMCP__read_console, mcp__UnityMCP__create_script, mcp__UnityMCP__script_apply_edits
---

`Docs/add-weapon.md`를 참고해 새 무기를 추가한다.
사용자 확인이 필요한 분기에서는 반드시 물어보고 멈춘다. 코드·자산 수정 전에 판단 근거를 한 줄로 먼저 말한다.

---

## 0단계 — 이름 확인

`$ARGUMENTS`가 비어 있으면 다음과 같이 질문한다:
> "추가할 무기의 영문 이름을 입력해주세요. (예: axe, spear)"

이름을 받으면 **소문자로 정규화**한다. 이하 표기:
- `{name}` = 소문자 이름 (예: `axe`)
- `{Name}` = 첫 글자 대문자 (예: `Axe`)

---

## 1단계 — 준비물 확인

`Docs/add-weapon.md`를 읽어 수치표·코드 패턴을 로드한다.

`Assets/Scripts/Weapon/WeaponKind.cs`를 읽어 `{Name}` 멤버가 있는지 확인한다.
없으면 추가한 뒤 계속한다.

무기 유형을 결정한다 (수치표 기준):
- `axe` → 궤도형
- `spear` → 유도 투사체
- 그 외 → 직선 투사체 (Knife 패턴)

유형을 확신할 수 없으면 사용자에게 질문한다.

---

## 2단계 — 중복 확인

Glob으로 `Assets/Resources/Weapons/{Name}Data.asset` 존재 여부를 확인한다.

이미 존재하면:
> "`{Name}Data.asset`이 이미 존재합니다. 덮어쓸까요?"
- 덮어쓰기 → 계속
- 취소 → 작업 종료

---

## 3단계 — WeaponData 자산 생성 (MCP)

`execute_code`로 `Assets/Resources/Weapons/{Name}Data.asset`을 생성한다.
`Docs/add-weapon.md` 수치표에서 해당 열 값을 사용한다.

스프라이트 파일(`{name}1.png` 등)을 Glob으로 확인한 뒤 연결한다.
없으면:
> "스프라이트를 찾을 수 없어 Sprites 필드를 비워둡니다. 인스펙터에서 직접 연결해주세요."

---

## 4단계 — 무기 클래스 작성

`Docs/add-weapon.md` Step 2의 해당 유형 패턴으로 `Assets/Scripts/Weapon/{Name}Weapon.cs`를 작성한다.

작성 후 `read_console`로 컴파일 에러를 확인한다. 에러가 있으면 즉시 수정 후 계속한다.

---

## 5단계 — 투사체 클래스 작성 (투사체형만)

궤도형(Axe)이면 `AxeOrbit.cs`를, 그 외 투사체형이면 `{Name}Projectile.cs`를 작성한다.
`Docs/add-weapon.md` Step 3의 해당 패턴을 따른다.

작성 후 `read_console`로 컴파일 에러를 확인한다.

---

## 6단계 — PlayerWeapons 등록

`Assets/Scripts/Player/PlayerWeapons.cs`의 `AddWeapon` switch에 케이스를 추가한다:
```csharp
WeaponKind.{Name} => new {Name}Weapon(data, transform),
```

---

## 7단계 — 프리팹 생성 (MCP, 투사체형만)

`execute_code`로 `Assets/Prefabs/{Name}Projectile.prefab`을 생성한다.
`Docs/add-weapon.md` Step 5 구조를 따른다.

생성 후 `WeaponData.asset`의 `prefab` 필드에 연결한다.

---

## 8단계 — 완료 보고

아래 형식으로 보고한다:

```
## /add-weapon {name} 완료

생성:
- Assets/Scripts/Weapon/{Name}Weapon.cs
- Assets/Scripts/Weapon/{Name}Projectile.cs  (해당 시)
- Assets/Resources/Weapons/{Name}Data.asset
- Assets/Prefabs/{Name}Projectile.prefab  (해당 시)

### 남은 에디터 작업
- [ ] {Name}Data.asset 인스펙터 → 수치 확인 (Docs/add-weapon.md §5 수치표)
- [ ] 스프라이트 미연결 시 → Sprites 배열 직접 연결
- [ ] Start() 또는 레벨업 시 AddWeapon(WeaponKind.{Name}) 호출 시점 결정
```
