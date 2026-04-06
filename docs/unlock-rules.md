# Unlock Rules — 캐릭터 해금 규칙 (v0.1 초안)

> 작성일: 2026-04-06
> 상태: **초안 — 수치 튜닝 필요**
> 목적: 캐릭터(Friend) 해금 조건 및 체크 로직 스펙. `FriendUnlockStatus` 도메인 구현의 단일 출처.

---

## 1. 설계 원칙

1. **과금 강제 금지** — 해금은 오직 대화량/사용 패턴으로만. 결제로 해금 시간 단축 옵션은 허용하되 **영구 결제 락 금지**
2. **점진적 성장감** — 해금 간격은 지수 곡선이 아니라 **점진적 선형** (200 → 500 → 1,000 → 2,000 → 3,500 → 5,000)
3. **학습 정합성** — 일부 캐릭터는 언어 레벨 또는 특정 사용 패턴 요구 → 앱의 학습 목적과 일치
4. **도메인 이벤트 기반** — 해금 체크는 `MessageSentEvent` 구독 → 비동기 처리, 실시간 대화에 영향 없음
5. **복수 조건 AND 지원** — 필요 시 "메시지 N개 AND 언어레벨 X" 같은 복합 조건
6. **되돌릴 수 없음** — 한번 해금된 캐릭터는 탈퇴 전까지 유지 (강등 없음)

---

## 2. 해금 조건 타입

| 조건 코드 | 설명 | 측정 방식 |
|---|---|---|
| `TotalMessagesSent` | 사용자가 보낸 누적 메시지 수 (모든 친구 합산) | `messages` 테이블 `sender = user` 카운트 |
| `LanguageLevelAtLeast` | 특정 언어의 레벨이 지정 레벨 이상 | `language_levels` 테이블 조회 |
| `EmpathyModeUsedCount` | 공감 모드 사용 횟수 | `conversation_sessions.mode = 'Empathy'` 카운트 |
| `ConsecutiveDaysActive` | 연속 접속 일수 | `user_daily_activity` (신규 테이블) |
| `OnboardingChoice` | 온보딩에서 선택 | 최초 등록 시 부여 |

복합 조건은 `AND` / `OR` 조합 가능. 기본은 `AND`.

---

## 3. 초기 로스터 해금 테이블

캐릭터 메타데이터는 `character-bible.md`와 동기화 유지.

| 순서 | CharacterId | 이름 | 해금 조건 | 예상 도달 시점 (일평균 30메시지 기준) |
|---|---|---|---|---|
| 1 | `nabi` | Nabi | `OnboardingChoice` | Day 0 |
| 2 | `dodam` | Dodam | `TotalMessagesSent >= 50` | Day 2 |
| 3 | `pangpang` | Pangpang | `TotalMessagesSent >= 200` | Day 7 |
| 4 | `saeum` | Saeum | `TotalMessagesSent >= 500 AND LanguageLevelAtLeast(Elementary)` | Day 17~20 |
| 5 | `byeolim` | Byeolim | `TotalMessagesSent >= 1,000` | Day 34 |
| 6 | `mareum` | Mareum | `TotalMessagesSent >= 2,000 AND EmpathyModeUsedCount >= 10` | Day 67~80 |
| 7 | `gomul` | Gomul | `TotalMessagesSent >= 3,500 AND LanguageLevelAtLeast(Middle)` | Day 117~150 |
| 8 | `ola` | Ola | `TotalMessagesSent >= 5,000` | Day 167 |

> **수치 튜닝 TODO**: 베타 테스트 후 이탈률 보고 조정. 초기 30일 내 최소 3명 해금 목표.

---

## 4. 플랜별 친구 보유 한도

`domain-billing-llm.md`의 플랜 정의와 연동:

| 플랜 | 동시 보유 가능 친구 수 | 행동 |
|---|---|---|
| Free | 1 | 해금 조건 충족해도 1명만 활성화 — 교체만 가능 |
| Basic | 3 | 해금 조건 충족된 캐릭터 중 3명 활성화 |
| Plus | 5 | 5명 활성화 |
| Pro | 무제한 | 해금된 모든 캐릭터 활성화 |

**규칙**:
- 해금 자체는 **플랜과 무관** — 모든 해금 진행률은 계속 누적
- 업그레이드 시 과거 해금된 캐릭터가 즉시 활성화됨 (재해금 아님)
- 다운그레이드 시 초과 캐릭터는 "잠자는 상태" (데이터 보존, 활성 해제만)

---

## 5. 도메인 모델 스케치

```csharp
// Domain/Friend/FriendCatalog.cs
// 마스터 데이터 — 코드/시드로 고정
public sealed class FriendCatalog
{
    public string CatalogId { get; private set; }      // "nabi", "dodam" ...
    public int DisplayOrder { get; private set; }      // 해금 순서
    public string DefaultName { get; private set; }
    public PersonalityType Personality { get; private set; }
    public SpeechStyle SpeechStyle { get; private set; }
    public int DefaultEmpathyGauge { get; private set; }
    public UnlockCondition UnlockCondition { get; private set; }
}

// Domain/Friend/UnlockCondition.cs
public sealed class UnlockCondition
{
    public UnlockConditionType Type { get; }
    public IReadOnlyList<UnlockRequirement> Requirements { get; }
    public LogicalOp Combinator { get; }  // And / Or

    public bool IsSatisfiedBy(UserUnlockContext context)
    {
        return Combinator switch
        {
            LogicalOp.And => Requirements.All(r => r.Check(context)),
            LogicalOp.Or  => Requirements.Any(r => r.Check(context)),
            _             => false
        };
    }
}

public abstract record UnlockRequirement
{
    public abstract bool Check(UserUnlockContext context);
}

public sealed record TotalMessagesRequirement(int Threshold) : UnlockRequirement
{
    public override bool Check(UserUnlockContext c) => c.TotalMessagesSent >= Threshold;
}

public sealed record LanguageLevelRequirement(string Language, LanguageLevel MinLevel) : UnlockRequirement
{
    public override bool Check(UserUnlockContext c) =>
        c.LanguageLevels.TryGetValue(Language, out var lv) && lv >= MinLevel;
}

public sealed record EmpathyModeUsedRequirement(int MinCount) : UnlockRequirement
{
    public override bool Check(UserUnlockContext c) => c.EmpathyModeUsedCount >= MinCount;
}

public sealed record OnboardingChoiceRequirement : UnlockRequirement
{
    public override bool Check(UserUnlockContext c) => c.IsOnboardingChoice;
}

// Domain/Friend/FriendUnlockStatus.cs
// 사용자별 해금 진행 상태
public sealed class FriendUnlockStatus
{
    public Guid UserId { get; private set; }
    public string CatalogId { get; private set; }
    public bool IsUnlocked { get; private set; }
    public DateTimeOffset? UnlockedAt { get; private set; }

    public static FriendUnlockStatus Locked(Guid userId, string catalogId) => new()
    {
        UserId = userId, CatalogId = catalogId, IsUnlocked = false
    };

    public Result Unlock(DateTimeOffset now)
    {
        if (IsUnlocked) return Result.Failure("이미 해금된 친구입니다.");
        IsUnlocked = true;
        UnlockedAt = now;
        AddDomainEvent(new FriendUnlockedEvent(UserId, CatalogId, now));
        return Result.Success();
    }
}
```

---

## 6. 해금 체크 흐름 (비동기)

```
사용자 메시지 전송
   → Message 저장 완료
   → MessageSentEvent 발행
       ↓ (별도 핸들러, 백그라운드)
   CheckFriendUnlocksHandler
       → UserUnlockContext 조회
           - TotalMessagesSent (카운트 쿼리 또는 캐시)
           - LanguageLevels (캐시)
           - EmpathyModeUsedCount (캐시)
       → 모든 미해금 FriendCatalog 순회
       → UnlockCondition.IsSatisfiedBy(context) == true 이면
           → FriendUnlockStatus.Unlock()
           → FriendUnlockedEvent 발행
              ↓
           NotificationService → "새 친구가 깨어났어요!" 푸시
           UI 배지 카운트 증가
```

**중요 규칙**:
- 실시간 응답 경로(`SendMessageCommand`)에 **절대 삽입 금지** — 응답 지연 유발
- `MessageSentEvent` 핸들러는 **별도 IHostedService 큐** 또는 **MediatR Notification의 Fire-and-Forget**
- `UserUnlockContext` 조회는 Redis 캐싱 (TTL 5분) — 매번 DB 카운트 금지
- `TotalMessagesSent`는 **User 엔티티에 집계 컬럼**으로 유지하고 메시지 저장 시 증가 (카운트 쿼리 회피)

---

## 7. DB 스키마 변경

### 기존 테이블 변경
```sql
-- users 테이블에 집계 컬럼 추가
ALTER TABLE users
  ADD COLUMN total_messages_sent INTEGER NOT NULL DEFAULT 0,
  ADD COLUMN empathy_mode_used_count INTEGER NOT NULL DEFAULT 0;
```

### 신규 테이블
```sql
CREATE TABLE friend_catalog (
  catalog_id         TEXT PRIMARY KEY,
  display_order      INTEGER NOT NULL,
  default_name       TEXT NOT NULL,
  personality_type   TEXT NOT NULL,
  speech_style       TEXT NOT NULL,
  default_empathy    INTEGER NOT NULL,
  unlock_condition   JSONB NOT NULL,
  created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE friend_unlock_status (
  user_id       UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  catalog_id    TEXT NOT NULL REFERENCES friend_catalog(catalog_id),
  is_unlocked   BOOLEAN NOT NULL DEFAULT false,
  unlocked_at   TIMESTAMPTZ,
  PRIMARY KEY (user_id, catalog_id)
);

CREATE INDEX idx_friend_unlock_status_user ON friend_unlock_status(user_id) WHERE is_unlocked = true;

-- RLS 활성화
ALTER TABLE friend_unlock_status ENABLE ROW LEVEL SECURITY;
ALTER TABLE friend_catalog ENABLE ROW LEVEL SECURITY;
-- friend_catalog은 읽기만 허용 (모든 인증 사용자)
CREATE POLICY "Catalog is readable by all authenticated users"
  ON friend_catalog FOR SELECT USING (auth.role() = 'authenticated');
```

`friend_catalog` 시드 데이터는 EF Core Migration의 `HasData`로 고정.

---

## 8. API 엔드포인트

```
GET  /api/v1/catalog/friends           → 전체 캐릭터 목록 + 현재 사용자의 해금 여부
GET  /api/v1/catalog/friends/{id}      → 상세 (해금 조건, 진행률)
POST /api/v1/users/me/friends/activate → 활성 친구 선택 (플랜 한도 체크)
```

**주의**: 직접 해금 강제 API는 **관리자 권한**에서만 제공 (디버깅/고객지원용).

---

## 9. 테스트 케이스 (TDD용)

### Unit — `FriendUnlockTests.cs`
- [ ] `OnboardingChoiceRequirement` — 최초 선택 시 즉시 해금
- [ ] `TotalMessagesRequirement` — 임계값 미만 → 잠김, 임계값 도달 → 해금
- [ ] `LanguageLevelRequirement` — 언어별 독립 평가
- [ ] 복합 조건 AND — 하나라도 미충족 시 잠김
- [ ] 이미 해금된 상태에서 재해금 시도 → `Result.Failure`
- [ ] `Unlock()` 호출 시 `FriendUnlockedEvent` 발행 확인

### Integration — `CheckFriendUnlocksHandlerTests.cs`
- [ ] 메시지 전송 후 `TotalMessagesSent` 증가 확인
- [ ] 임계값 넘는 메시지 전송 시 해금 이벤트 발행
- [ ] 배치 처리 중 실시간 응답 경로에 영향 없음 (지연 < 10ms)

### Property-based — 유저가 10,000개 메시지 전송 → 해금 순서가 `DisplayOrder` 역순으로 누적되지 않음

---

## 10. 변경 이력

| 버전 | 날짜 | 변경 |
|---|---|---|
| v0.1 | 2026-04-06 | 초안: 8종 캐릭터 해금 조건, 도메인 모델, DB 스키마, 테스트 케이스 |
