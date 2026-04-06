using RianFriends.Domain.Learning;

namespace RianFriends.Domain.Friend.Collection;

/// <summary>
/// 초기 로스터 8종의 시드 데이터. 상세 메타데이터는 docs/character-bible.md 참조.
/// 이 클래스는 EF Core Migration의 HasData 및 단위 테스트의 단일 출처 역할을 합니다.
/// </summary>
public static class FriendCatalogSeed
{
    /// <summary>초기 8종 카탈로그를 display_order 순으로 반환합니다.</summary>
    public static IReadOnlyList<FriendCatalogEntry> All() =>
    [
        new FriendCatalogEntry(
            catalogId: "nabi",
            displayOrder: 1,
            defaultName: "Nabi",
            personality: PersonalityType.Playful,
            speechStyle: SpeechStyle.EmojiHeavy,
            defaultEmpathyGauge: 50,
            unlockCondition: UnlockCondition.Onboarding()),

        new FriendCatalogEntry(
            catalogId: "dodam",
            displayOrder: 2,
            defaultName: "Dodam",
            personality: PersonalityType.Quiet,
            speechStyle: SpeechStyle.Formal,
            defaultEmpathyGauge: 75,
            unlockCondition: UnlockCondition.TotalMessages(50)),

        new FriendCatalogEntry(
            catalogId: "pangpang",
            displayOrder: 3,
            defaultName: "Pangpang",
            personality: PersonalityType.Energetic,
            speechStyle: SpeechStyle.Casual,
            defaultEmpathyGauge: 40,
            unlockCondition: UnlockCondition.TotalMessages(200)),

        new FriendCatalogEntry(
            catalogId: "saeum",
            displayOrder: 4,
            defaultName: "Saeum",
            personality: PersonalityType.Serious,
            speechStyle: SpeechStyle.Mixed,
            defaultEmpathyGauge: 45,
            unlockCondition: UnlockCondition.All(
                UnlockCondition.TotalMessages(500),
                UnlockCondition.LanguageLevelAtLeast("en", LanguageLevel.Elementary))),

        new FriendCatalogEntry(
            catalogId: "byeolim",
            displayOrder: 5,
            defaultName: "Byeolim",
            personality: PersonalityType.Energetic,
            speechStyle: SpeechStyle.Casual,
            defaultEmpathyGauge: 55,
            unlockCondition: UnlockCondition.TotalMessages(1_000)),

        new FriendCatalogEntry(
            catalogId: "mareum",
            displayOrder: 6,
            defaultName: "Mareum",
            personality: PersonalityType.Playful,
            speechStyle: SpeechStyle.EmojiHeavy,
            defaultEmpathyGauge: 70,
            unlockCondition: UnlockCondition.All(
                UnlockCondition.TotalMessages(2_000),
                UnlockCondition.EmpathyModeUsed(10))),

        new FriendCatalogEntry(
            catalogId: "gomul",
            displayOrder: 7,
            defaultName: "Gomul",
            personality: PersonalityType.Serious,
            speechStyle: SpeechStyle.Formal,
            defaultEmpathyGauge: 35,
            unlockCondition: UnlockCondition.All(
                UnlockCondition.TotalMessages(3_500),
                UnlockCondition.LanguageLevelAtLeast("en", LanguageLevel.Middle))),

        new FriendCatalogEntry(
            catalogId: "ola",
            displayOrder: 8,
            defaultName: "Ola",
            personality: PersonalityType.Playful,
            speechStyle: SpeechStyle.Mixed,
            defaultEmpathyGauge: 50,
            unlockCondition: UnlockCondition.TotalMessages(5_000))
    ];
}
