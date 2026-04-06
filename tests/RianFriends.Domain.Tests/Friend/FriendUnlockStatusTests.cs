using FluentAssertions;
using RianFriends.Domain.Friend.Collection;
using RianFriends.Domain.Friend.Collection.Events;

namespace RianFriends.Domain.Tests.Friend;

[Trait("Category", "Unit")]
public class FriendUnlockStatusTests
{
    private static readonly Guid ValidUserId = Guid.NewGuid();
    private const string ValidCatalogId = "nabi";

    [Fact]
    public void Locked_ShouldCreateLockedStatus()
    {
        var status = FriendUnlockStatus.Locked(ValidUserId, ValidCatalogId);

        status.UserId.Should().Be(ValidUserId);
        status.CatalogId.Should().Be(ValidCatalogId);
        status.IsUnlocked.Should().BeFalse();
        status.UnlockedAt.Should().BeNull();
    }

    [Fact]
    public void Unlock_WhenCurrentlyLocked_ShouldSucceedAndEmitEvent()
    {
        var status = FriendUnlockStatus.Locked(ValidUserId, ValidCatalogId);
        var now = DateTimeOffset.UtcNow;

        var result = status.Unlock(now);

        result.IsSuccess.Should().BeTrue();
        status.IsUnlocked.Should().BeTrue();
        status.UnlockedAt.Should().Be(now);
        status.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<FriendUnlockedEvent>()
            .Which.CatalogId.Should().Be(ValidCatalogId);
    }

    [Fact]
    public void Unlock_WhenAlreadyUnlocked_ShouldFail()
    {
        var status = FriendUnlockStatus.Locked(ValidUserId, ValidCatalogId);
        status.Unlock(DateTimeOffset.UtcNow);
        status.ClearDomainEvents();

        var result = status.Unlock(DateTimeOffset.UtcNow);

        result.IsFailure.Should().BeTrue();
        status.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Locked_WithEmptyUserId_ShouldThrow()
    {
        var act = () => FriendUnlockStatus.Locked(Guid.Empty, ValidCatalogId);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Locked_WithEmptyCatalogId_ShouldThrow()
    {
        var act = () => FriendUnlockStatus.Locked(ValidUserId, "");

        act.Should().Throw<ArgumentException>();
    }
}
