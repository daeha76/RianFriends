using RianFriends.Domain.Common;
using RianFriends.Domain.Friend.Collection.Events;

namespace RianFriends.Domain.Friend.Collection;

/// <summary>
/// 사용자별 캐릭터 해금 상태. (UserId + CatalogId) 복합키로 DB에 저장됩니다.
/// 비유: 출석 도장판 — 도장이 찍히면(해금) 다시 지울 수 없다.
/// </summary>
public sealed class FriendUnlockStatus : BaseEntity
{
    /// <summary>해금 상태를 소유한 사용자 ID</summary>
    public Guid UserId { get; private set; }

    /// <summary>캐릭터 카탈로그 ID (예: "nabi", "dodam")</summary>
    public string CatalogId { get; private set; } = string.Empty;

    /// <summary>해금 여부</summary>
    public bool IsUnlocked { get; private set; }

    /// <summary>해금된 시각 (UTC)</summary>
    public DateTimeOffset? UnlockedAt { get; private set; }

    /// <summary>EF Core용 기본 생성자</summary>
    private FriendUnlockStatus() { }

    /// <summary>잠긴 상태로 새 레코드를 생성합니다. 해금 진행률 추적 시작 시점에 호출.</summary>
    public static FriendUnlockStatus Locked(Guid userId, string catalogId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("사용자 ID는 필수입니다.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(catalogId))
        {
            throw new ArgumentException("카탈로그 ID는 필수입니다.", nameof(catalogId));
        }

        return new FriendUnlockStatus
        {
            UserId = userId,
            CatalogId = catalogId,
            IsUnlocked = false,
            UnlockedAt = null
        };
    }

    /// <summary>
    /// 이 캐릭터를 해금합니다. 한번 해금된 캐릭터는 다시 해금 시도할 수 없습니다.
    /// </summary>
    public Result Unlock(DateTimeOffset now)
    {
        if (IsUnlocked)
        {
            return Result.Failure("이미 해금된 캐릭터입니다.");
        }

        IsUnlocked = true;
        UnlockedAt = now;
        AddDomainEvent(new FriendUnlockedEvent(UserId, CatalogId, now));
        return Result.Success();
    }
}
