using RianFriends.Domain.Learning;

namespace RianFriends.Domain.Friend.Collection;

/// <summary>
/// 캐릭터 해금 조건. 단일 요구사항 또는 복합 조건(AND/OR)을 표현합니다.
/// 비유: 출입증 발급 체크리스트 — 모든 항목을 통과해야(AND) 또는 하나만 통과해도(OR) 입장 허용.
/// </summary>
public sealed class UnlockCondition
{
    /// <summary>조건 결합 방식</summary>
    public LogicalOperator Combinator { get; }

    /// <summary>평가할 요구사항 목록</summary>
    public IReadOnlyList<UnlockRequirement> Requirements { get; }

    private UnlockCondition(LogicalOperator combinator, IReadOnlyList<UnlockRequirement> requirements)
    {
        if (requirements.Count == 0)
        {
            throw new ArgumentException("해금 조건에는 최소 1개 요구사항이 필요합니다.", nameof(requirements));
        }

        Combinator = combinator;
        Requirements = requirements;
    }

    /// <summary>주어진 컨텍스트가 모든(AND) 또는 일부(OR) 요구사항을 만족하는지 평가합니다.</summary>
    public bool IsSatisfiedBy(UserUnlockContext context)
    {
        return Combinator switch
        {
            LogicalOperator.And => Requirements.All(r => r.Check(context)),
            LogicalOperator.Or => Requirements.Any(r => r.Check(context)),
            _ => false
        };
    }

    // ── 팩토리 메서드 (가독성 좋은 DSL) ──────────────────────────

    /// <summary>온보딩 시 사용자가 선택하면 즉시 해금되는 조건.</summary>
    public static UnlockCondition Onboarding() =>
        new(LogicalOperator.And, [new OnboardingChoiceRequirement()]);

    /// <summary>누적 메시지 수가 임계값 이상이면 해금.</summary>
    public static UnlockCondition TotalMessages(int threshold) =>
        new(LogicalOperator.And, [new TotalMessagesRequirement(threshold)]);

    /// <summary>특정 언어 레벨이 지정값 이상이면 해금.</summary>
    public static UnlockCondition LanguageLevelAtLeast(string language, LanguageLevel minLevel) =>
        new(LogicalOperator.And, [new LanguageLevelRequirement(language, minLevel)]);

    /// <summary>공감 모드 사용 횟수가 임계값 이상이면 해금.</summary>
    public static UnlockCondition EmpathyModeUsed(int minCount) =>
        new(LogicalOperator.And, [new EmpathyModeUsedRequirement(minCount)]);

    /// <summary>모든 조건을 만족해야 해금 (AND).</summary>
    public static UnlockCondition All(params UnlockCondition[] conditions)
    {
        var flattened = conditions.SelectMany(c => c.Requirements).ToList();
        return new UnlockCondition(LogicalOperator.And, flattened);
    }

    /// <summary>하나의 조건만 만족해도 해금 (OR).</summary>
    public static UnlockCondition Any(params UnlockCondition[] conditions)
    {
        var flattened = conditions.SelectMany(c => c.Requirements).ToList();
        return new UnlockCondition(LogicalOperator.Or, flattened);
    }
}

/// <summary>조건 결합 방식</summary>
public enum LogicalOperator
{
    /// <summary>모든 요구사항을 만족해야 함</summary>
    And,

    /// <summary>하나의 요구사항만 만족해도 됨</summary>
    Or
}
