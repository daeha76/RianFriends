using RianFriends.Domain.Learning;

namespace RianFriends.Domain.Friend.Collection;

/// <summary>
/// 사용자의 해금 조건 평가에 필요한 현재 상태 스냅샷.
/// 비유: 시험 응시표 — 지금까지 쌓은 점수를 한 장에 요약한 것.
/// </summary>
/// <param name="TotalMessagesSent">누적 송신 메시지 수 (모든 친구 합산)</param>
/// <param name="EmpathyModeUsedCount">공감 모드 사용 횟수</param>
/// <param name="IsOnboardingChoice">온보딩 최초 선택 중인지 여부</param>
/// <param name="LanguageLevels">언어별 현재 레벨 (없으면 해당 언어 미추적)</param>
public sealed record UserUnlockContext(
    int TotalMessagesSent,
    int EmpathyModeUsedCount,
    bool IsOnboardingChoice,
    IReadOnlyDictionary<string, LanguageLevel> LanguageLevels);
