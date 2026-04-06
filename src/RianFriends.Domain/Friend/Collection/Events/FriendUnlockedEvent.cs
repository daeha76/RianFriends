using RianFriends.Domain.Common;

namespace RianFriends.Domain.Friend.Collection.Events;

/// <summary>사용자가 새 친구를 해금했을 때 발행되는 도메인 이벤트.</summary>
public sealed record FriendUnlockedEvent(
    Guid UserId,
    string CatalogId,
    DateTimeOffset UnlockedAt) : IDomainEvent;
