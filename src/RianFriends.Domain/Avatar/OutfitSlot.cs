namespace RianFriends.Domain.Avatar;

/// <summary>
/// 아바타 장비 슬롯. 각 슬롯은 동시에 하나의 아이템만 장착 가능합니다.
/// 상세: docs/avatar-layer-spec.md
/// </summary>
public enum OutfitSlot
{
    /// <summary>의상 (몸통)</summary>
    Outfit,

    /// <summary>머리 장식 (모자, 리본)</summary>
    Headwear,

    /// <summary>손에 든 아이템 (풍선, 책)</summary>
    HandItem,

    /// <summary>배경</summary>
    Background
}
