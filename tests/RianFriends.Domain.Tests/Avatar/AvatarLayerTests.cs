using FluentAssertions;
using RianFriends.Domain.Avatar;
using RianFriends.Domain.Avatar.Events;

namespace RianFriends.Domain.Tests.Avatar;

[Trait("Category", "Unit")]
public class AvatarLayerTests
{
    private static readonly Guid ValidFriendId = Guid.NewGuid();

    private static Domain.Avatar.Avatar CreateNabi()
    {
        var avatar = Domain.Avatar.Avatar.Create(ValidFriendId).Value;
        avatar.AssignCatalog("nabi");
        return avatar;
    }

    // ── AssignCatalog ────────────────────────────────────────

    [Fact]
    public void AssignCatalog_WhenUnassigned_ShouldSucceed()
    {
        var avatar = Domain.Avatar.Avatar.Create(ValidFriendId).Value;

        var result = avatar.AssignCatalog("nabi");

        result.IsSuccess.Should().BeTrue();
        avatar.CatalogId.Should().Be("nabi");
    }

    [Fact]
    public void AssignCatalog_WhenAlreadyAssigned_ShouldFail()
    {
        var avatar = CreateNabi();

        var result = avatar.AssignCatalog("dodam");

        result.IsFailure.Should().BeTrue();
        avatar.CatalogId.Should().Be("nabi");
    }

    [Fact]
    public void AssignCatalog_WithEmptyId_ShouldFail()
    {
        var avatar = Domain.Avatar.Avatar.Create(ValidFriendId).Value;

        var result = avatar.AssignCatalog("");

        result.IsFailure.Should().BeTrue();
    }

    // ── SetFace ──────────────────────────────────────────────

    [Fact]
    public void SetFace_WithNewState_ShouldChangeStateAndEmitEvent()
    {
        var avatar = CreateNabi();

        var result = avatar.SetFace(FaceState.Happy);

        result.IsSuccess.Should().BeTrue();
        avatar.CurrentFace.Should().Be(FaceState.Happy);
        avatar.DomainEvents.Should().ContainSingle(e => e is AvatarFaceChangedEvent);
    }

    [Fact]
    public void SetFace_WithSameState_ShouldNotEmitEvent()
    {
        var avatar = CreateNabi();
        avatar.SetFace(FaceState.Happy);
        avatar.ClearDomainEvents();

        var result = avatar.SetFace(FaceState.Happy);

        result.IsSuccess.Should().BeTrue();
        avatar.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void CurrentFace_InitialValue_ShouldBeIdle()
    {
        var avatar = Domain.Avatar.Avatar.Create(ValidFriendId).Value;

        avatar.CurrentFace.Should().Be(FaceState.Idle);
    }

    // ── EquipItem ────────────────────────────────────────────

    [Fact]
    public void EquipItem_WithValidItem_ShouldSetSlotAndEmitEvent()
    {
        var avatar = CreateNabi();

        var result = avatar.EquipItem(OutfitSlot.Outfit, "party_dress");

        result.IsSuccess.Should().BeTrue();
        avatar.EquippedOutfitId.Should().Be("party_dress");
        avatar.DomainEvents.Should().ContainSingle(e => e is AvatarOutfitEquippedEvent);
    }

    [Fact]
    public void EquipItem_WhenReplacingExisting_ShouldOverwrite()
    {
        var avatar = CreateNabi();
        avatar.EquipItem(OutfitSlot.Outfit, "default");
        avatar.ClearDomainEvents();

        avatar.EquipItem(OutfitSlot.Outfit, "party_dress");

        avatar.EquippedOutfitId.Should().Be("party_dress");
    }

    [Fact]
    public void EquipItem_WithEmptyItemId_ShouldFail()
    {
        var avatar = CreateNabi();

        var result = avatar.EquipItem(OutfitSlot.Outfit, "");

        result.IsFailure.Should().BeTrue();
    }

    [Theory]
    [InlineData(OutfitSlot.Outfit)]
    [InlineData(OutfitSlot.Headwear)]
    [InlineData(OutfitSlot.HandItem)]
    [InlineData(OutfitSlot.Background)]
    public void EquipAndUnequip_EachSlot_ShouldToggle(OutfitSlot slot)
    {
        var avatar = CreateNabi();

        avatar.EquipItem(slot, "item_a").IsSuccess.Should().BeTrue();
        avatar.UnequipItem(slot).IsSuccess.Should().BeTrue();

        (slot switch
        {
            OutfitSlot.Outfit => avatar.EquippedOutfitId,
            OutfitSlot.Headwear => avatar.EquippedHeadwearId,
            OutfitSlot.HandItem => avatar.EquippedHandItemId,
            OutfitSlot.Background => avatar.EquippedBackgroundId,
            _ => "unexpected"
        }).Should().BeNull();
    }
}
