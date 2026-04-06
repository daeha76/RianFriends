using RianFriends.Domain.Common;

namespace RianFriends.Domain.Avatar.Events;

/// <summary>
/// 아바타에 의상/액세서리 아이템이 장착되었을 때 발행되는 이벤트.
/// </summary>
public sealed record AvatarOutfitEquippedEvent(
    Guid AvatarId,
    OutfitSlot Slot,
    string ItemId) : IDomainEvent;
