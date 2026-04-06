using RianFriends.Domain.Learning;

namespace RianFriends.Domain.Friend.Collection;

/// <summary>
/// 해금 요구사항의 추상 기반. 각 하위 레코드는 하나의 측정 가능한 조건을 표현합니다.
/// </summary>
public abstract record UnlockRequirement
{
    /// <summary>주어진 사용자 컨텍스트가 이 요구사항을 만족하는지 검사합니다.</summary>
    public abstract bool Check(UserUnlockContext context);
}

/// <summary>누적 메시지 수가 임계값 이상인지 검사합니다.</summary>
public sealed record TotalMessagesRequirement(int Threshold) : UnlockRequirement
{
    public override bool Check(UserUnlockContext context) =>
        context.TotalMessagesSent >= Threshold;
}

/// <summary>특정 언어 레벨이 지정값 이상인지 검사합니다.</summary>
public sealed record LanguageLevelRequirement(string Language, LanguageLevel MinLevel) : UnlockRequirement
{
    public override bool Check(UserUnlockContext context) =>
        context.LanguageLevels.TryGetValue(Language, out var level) && level >= MinLevel;
}

/// <summary>공감 모드 사용 횟수가 임계값 이상인지 검사합니다.</summary>
public sealed record EmpathyModeUsedRequirement(int MinCount) : UnlockRequirement
{
    public override bool Check(UserUnlockContext context) =>
        context.EmpathyModeUsedCount >= MinCount;
}

/// <summary>온보딩 선택 단계인지 검사합니다.</summary>
public sealed record OnboardingChoiceRequirement : UnlockRequirement
{
    public override bool Check(UserUnlockContext context) =>
        context.IsOnboardingChoice;
}
