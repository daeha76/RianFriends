namespace RianFriends.Domain.Avatar;

/// <summary>
/// 아바타 얼굴 표정 상태. 각 상태는 독립 스프라이트로 렌더링됩니다.
/// 상세: docs/avatar-layer-spec.md
/// </summary>
public enum FaceState
{
    /// <summary>기본 대기 상태</summary>
    Idle,

    /// <summary>기쁜 상태 (간식 수령, 긍정 대화)</summary>
    Happy,

    /// <summary>슬픈 상태 (부정 대화, 오래 방치)</summary>
    Sad,

    /// <summary>졸린 상태 (밤 시간, 비활성)</summary>
    Sleepy,

    /// <summary>들뜬 상태 (새 친구 해금 직후)</summary>
    Excited,

    /// <summary>배고픈 상태 (HungerLevel >= 80)</summary>
    Hungry
}
