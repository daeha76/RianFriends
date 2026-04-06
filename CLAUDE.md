# 프로젝트 가이드라인: RianFriends

## 프로젝트 목적
외국인 AI친구앱(안드로이드, ios)을 만듭니다.
대화도 하고 친구의 아바타를 꾸밀수도 있습니다.
친구가 배고파하면 간식을 줄 수도 있습니다.
매일 아침에 친구가 깨워줄 수도 있습니다.

## 기술 스택
- Backend: .NET 10, C# 13, Clean Architecture, CQRS
- Frontend: .NET 10 MAUI + Blazor
- Data: PostgreSQL (supabase) + Redis

## 핵심 아키텍처 원칙
1. **Memory First**: 모든 대화 처리는 계층적 메모리 전략(7일/30일/3개월/6개월/1년/10년)을 준수해야 합니다.
2. **Code-Switching Support**: 사용자의 혼용 언어를 즉시 파싱하여 [원문, 병음, 뜻] 데이터 객체로 변환할 수 있는 파서 로직을 우선 설계하세요.
3. **Modularity**: 모든 기능은 '도메인' 단위로 격리하십시오. (예: `Identity`, `Memory`, `Learning`, `Avatar`)
4. **C# 13 최적화**: 성능이 중요한 구간은 C# 13의 최신 문법(params collections, ref struct 등)을 활용해 최적화하세요.

## 제약 사항
- 항상 비동기(Async) 처리를 기본으로 합니다.
- 토큰 절약을 위해 요약 로직은 배치(Batch)로 실행하며, 실시간 대화에 영향을 주지 않아야 합니다.

---

## 필수 규칙 파일 (모든 작업 전 참조)

아래 파일들은 이 프로젝트의 **법(law)** 입니다. 작업 영역에 해당하는 파일은 **반드시 읽고** 규칙을 준수하세요.

### 항상 적용 (작업 영역 무관)
- `.claude/rules/golden-principles.md` — 11개 핵심 원칙 (불변성, TDD, 시크릿, HARD-GATE, 증거 기반 완료 등)
- `.claude/rules/interaction.md` — 응답 스타일 (결론 먼저, 비유 사용, 불확실성 명시)
- `.claude/rules/date-calculation.md` — 날짜/시간 계산은 반드시 시스템 도구 사용
- `.claude/rules/git-workflow-v2.md` — 커밋/PR 워크플로우

### .NET 백엔드 작업 시
- `.claude/rules/architecture-dotnet.md` — Clean Architecture, CQRS, .slnx, Result 패턴, Problem Details
- `.claude/rules/coding-style-dotnet.md` — Nullable, Serilog, 파일 400줄/메서드 30줄 한도
- `.claude/rules/security-dotnet.md` — JWT Bearer, Rate Limiting, FluentValidation, 보안 체크리스트
- `.claude/rules/testing-dotnet.md` — TDD 워크플로우, xUnit, Testcontainers, 커버리지 기준

### 데이터 작업 시
- `.claude/rules/database-supabase.md` — text 사용, snake_case, RLS, EF Migration, Audit Trigger
- `.claude/rules/shared-redis.md` — TTL 규칙, 캐시 무효화, Graceful Degradation
- `.claude/rules/shared-file-storage.md` — Azure Blob 컨테이너 구조

### 프론트엔드 작업 시
- `.claude/rules/frontend-maui.md` — MAUI Blazor Hybrid, SecureStorage, 직접 API 접근 금지
- `.claude/rules/shared-mobile-platform.md` — IAP 의무, 콘텐츠 안전, 개인정보 보호

### 도메인 작업 시 (RianFriends 비즈니스 규칙)
- `.claude/rules/domain-rianfriends.md` — 도메인 개요 + Claude 행동 규칙 11개
- `.claude/rules/domain-memory-learning.md` — Memory 계층 전략, Code-Switching, 언어 레벨
- `.claude/rules/domain-avatar-empathy.md` — Avatar 상태, 공감 모드, Notification
- `.claude/rules/domain-billing-llm.md` — Billing/플랜, LLM 모델 선택, ILlmService

### 인프라/배포 작업 시
- `.claude/rules/azure-deployment.md` — Key Vault, Scale Out (Data Protection 키 공유)
- `.claude/rules/shared-n8n-workflow.md` — n8n Webhook 패턴
- `.claude/rules/shared-notifications.md` — 이메일/알림톡 단일 인터페이스

### 에이전트/도구 사용 시
- `.claude/rules/agents-v2.md` — 11개 서브에이전트, 병렬 실행, Agent Teams

---

## 절대 금지 (예외 없음)

1. **시크릿 하드코딩 금지** — `appsettings.json`, 코드, 모바일 번들에 API Key/Password/JWT 직접 기입 금지. User Secrets / Key Vault만 사용
2. **`Console.WriteLine` / `Debug.WriteLine` 사용 금지** — 반드시 `ILogger<T>` Structured Logging
3. **외부 PG로 디지털 재화 결제 금지** — iOS/Android 디지털 재화는 RevenueCat IAP만
4. **Blazor에서 Supabase/LLM API 직접 접근 금지** — 반드시 .NET API 경유
5. **DB Migration: `supabase db push` 금지** — EF Core Migration만 사용
6. **`varchar(n)` 컬럼 금지** — `text` + Check Constraint 사용
7. **도메인 간 직접 참조 금지** — 도메인 이벤트로만 통신
8. **메모리 요약을 실시간 대화 흐름에 삽입 금지** — 배치 잡으로만
9. **공감 모드에서 CodeSwitch/문법 교정 출력 금지**
10. **Result 패턴 사용** — 비즈니스 오류를 Exception으로 throw하지 않음

---

## 작업 완료 선언 전 필수 (Evidence-Based Completion)

`.claude/rules/golden-principles.md` 원칙 10에 따라:
- ❌ "이렇게 하면 작동할 것입니다" — 추측 금지
- ✅ `dotnet build` exit code 0 실행 결과
- ✅ `dotnet test` 통과 수치
- ✅ 보안 체크리스트 (`security-dotnet.md`) 항목별 체크