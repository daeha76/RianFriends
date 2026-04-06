using FluentAssertions;
using RianFriends.Domain.Avatar;
using RianFriends.Domain.Avatar.Composition;

namespace RianFriends.Domain.Tests.Avatar;

[Trait("Category", "Unit")]
public class AvatarComposerTests
{
    private static readonly Guid ValidFriendId = Guid.NewGuid();

    private static Domain.Avatar.Avatar CreateNabi()
    {
        var avatar = Domain.Avatar.Avatar.Create(ValidFriendId).Value;
        avatar.AssignCatalog("nabi");
        return avatar;
    }

    [Fact]
    public void Compose_WithoutCatalog_ShouldThrow()
    {
        var avatar = Domain.Avatar.Avatar.Create(ValidFriendId).Value;

        var act = () => AvatarComposer.Compose(avatar);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Compose_MinimalAvatar_ShouldReturnRequiredLayers()
    {
        var avatar = CreateNabi();

        var layers = AvatarComposer.Compose(avatar);

        layers.Select(l => l.Kind).Should().Contain(new[]
        {
            AvatarLayerKind.Body,
            AvatarLayerKind.Outfit,
            AvatarLayerKind.Face,
            AvatarLayerKind.FrontHair
        });
    }

    [Fact]
    public void Compose_WithoutBackground_ShouldNotIncludeBackgroundLayer()
    {
        var avatar = CreateNabi();

        var layers = AvatarComposer.Compose(avatar);

        layers.Should().NotContain(l => l.Kind == AvatarLayerKind.Background);
    }

    [Fact]
    public void Compose_WithBackground_ShouldIncludeBackgroundLayer()
    {
        var avatar = CreateNabi();
        avatar.EquipItem(OutfitSlot.Background, "garden_day");

        var layers = AvatarComposer.Compose(avatar);

        layers.Should().Contain(l =>
            l.Kind == AvatarLayerKind.Background &&
            l.AssetKey == "background:garden_day");
    }

    [Fact]
    public void Compose_FaceLayer_ShouldUseCurrentFaceState()
    {
        var avatar = CreateNabi();
        avatar.SetFace(FaceState.Hungry);

        var layers = AvatarComposer.Compose(avatar);

        layers.Should().Contain(l =>
            l.Kind == AvatarLayerKind.Face &&
            l.AssetKey == "nabi:face:hungry");
    }

    [Fact]
    public void Compose_DefaultOutfit_ShouldUseDefaultAssetKey()
    {
        var avatar = CreateNabi();

        var layers = AvatarComposer.Compose(avatar);

        layers.Should().Contain(l =>
            l.Kind == AvatarLayerKind.Outfit &&
            l.AssetKey == "nabi:outfit:default");
    }

    [Fact]
    public void Compose_EquippedOutfit_ShouldUseEquippedAssetKey()
    {
        var avatar = CreateNabi();
        avatar.EquipItem(OutfitSlot.Outfit, "party_dress");

        var layers = AvatarComposer.Compose(avatar);

        layers.Should().Contain(l =>
            l.Kind == AvatarLayerKind.Outfit &&
            l.AssetKey == "nabi:outfit:party_dress");
    }

    [Fact]
    public void Compose_LayersAreReturnedInAscendingZOrder()
    {
        var avatar = CreateNabi();
        avatar.EquipItem(OutfitSlot.Background, "garden_day");
        avatar.EquipItem(OutfitSlot.Headwear, "dandelion");
        avatar.EquipItem(OutfitSlot.HandItem, "balloon");

        var layers = AvatarComposer.Compose(avatar);

        var zOrders = layers.Select(l => l.ZOrder).ToList();
        zOrders.Should().BeInAscendingOrder();
    }

    [Fact]
    public void Compose_AllLayerKinds_ShouldMatchTheirEnumValue()
    {
        var avatar = CreateNabi();
        avatar.EquipItem(OutfitSlot.Background, "garden_day");
        avatar.EquipItem(OutfitSlot.Headwear, "dandelion");
        avatar.EquipItem(OutfitSlot.HandItem, "balloon");

        var layers = AvatarComposer.Compose(avatar);

        foreach (var layer in layers)
        {
            layer.ZOrder.Should().Be((int)layer.Kind);
        }
    }
}
