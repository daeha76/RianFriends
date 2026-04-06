namespace RianFriends.Domain.Friend.Collection;

/// <summary>
/// 캐릭터 카탈로그 마스터 데이터 1개. 모든 사용자가 공유하는 읽기 전용 원본.
/// 비유: 캐릭터 도감의 한 페이지 — 생김새/성격/해금조건이 적혀 있음.
/// </summary>
public sealed class FriendCatalogEntry
{
    /// <summary>캐릭터 카탈로그 고유 ID (예: "nabi")</summary>
    public string CatalogId { get; private set; }

    /// <summary>해금 순서 (UI 정렬 및 스토리 순서)</summary>
    public int DisplayOrder { get; private set; }

    /// <summary>기본 이름 (사용자가 변경 가능)</summary>
    public string DefaultName { get; private set; }

    /// <summary>기본 성격</summary>
    public PersonalityType Personality { get; private set; }

    /// <summary>기본 말투</summary>
    public SpeechStyle SpeechStyle { get; private set; }

    /// <summary>기본 공감 게이지 (0–100)</summary>
    public int DefaultEmpathyGauge { get; private set; }

    /// <summary>이 캐릭터를 해금하기 위해 만족해야 하는 조건</summary>
    public UnlockCondition UnlockCondition { get; private set; }

    /// <summary>
    /// 캐릭터 카탈로그 항목을 생성합니다.
    /// </summary>
    public FriendCatalogEntry(
        string catalogId,
        int displayOrder,
        string defaultName,
        PersonalityType personality,
        SpeechStyle speechStyle,
        int defaultEmpathyGauge,
        UnlockCondition unlockCondition)
    {
        if (string.IsNullOrWhiteSpace(catalogId))
        {
            throw new ArgumentException("카탈로그 ID는 필수입니다.", nameof(catalogId));
        }

        if (displayOrder < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(displayOrder), "DisplayOrder는 1 이상이어야 합니다.");
        }

        if (string.IsNullOrWhiteSpace(defaultName))
        {
            throw new ArgumentException("기본 이름은 필수입니다.", nameof(defaultName));
        }

        if (defaultEmpathyGauge is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(defaultEmpathyGauge),
                "공감 게이지는 0–100 범위여야 합니다.");
        }

        CatalogId = catalogId;
        DisplayOrder = displayOrder;
        DefaultName = defaultName;
        Personality = personality;
        SpeechStyle = speechStyle;
        DefaultEmpathyGauge = defaultEmpathyGauge;
        UnlockCondition = unlockCondition ?? throw new ArgumentNullException(nameof(unlockCondition));
    }
}
