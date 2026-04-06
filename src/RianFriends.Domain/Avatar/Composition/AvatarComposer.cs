namespace RianFriends.Domain.Avatar.Composition;

/// <summary>
/// 아바타 상태를 기반으로 렌더링할 레이어 인스턴스 목록을 계산하는 순수 함수.
/// 실제 에셋 경로 해석은 Infrastructure의 ManifestLoader에서 수행하며, 이 컴포저는
/// "무엇을 어느 순서로 그릴지"만 결정합니다.
/// 비유: 요리 플레이팅 순서 — 접시(Background) 위에 고기(Body), 그 위에 소스(Effect) 순.
/// </summary>
public static class AvatarComposer
{
    /// <summary>
    /// 아바타의 현재 상태로부터 레이어 인스턴스 목록을 z-order 오름차순으로 반환합니다.
    /// </summary>
    /// <param name="avatar">상태를 읽을 아바타 엔티티</param>
    public static IReadOnlyList<AvatarLayerInstance> Compose(Avatar avatar)
    {
        if (avatar is null)
        {
            throw new ArgumentNullException(nameof(avatar));
        }

        if (string.IsNullOrEmpty(avatar.CatalogId))
        {
            throw new InvalidOperationException(
                "아바타에 카탈로그가 지정되지 않았습니다. AssignCatalog를 먼저 호출하세요.");
        }

        var layers = new List<AvatarLayerInstance>(capacity: 10);

        // 배경 (선택)
        if (!string.IsNullOrEmpty(avatar.EquippedBackgroundId))
        {
            layers.Add(new AvatarLayerInstance(
                Kind: AvatarLayerKind.Background,
                AssetKey: $"background:{avatar.EquippedBackgroundId}",
                ZOrder: (int)AvatarLayerKind.Background));
        }

        // 뒤쪽 이펙트 (캐릭터 기본 에셋) — 예: 날개
        layers.Add(new AvatarLayerInstance(
            Kind: AvatarLayerKind.BackEffect,
            AssetKey: $"{avatar.CatalogId}:backEffect:default",
            ZOrder: (int)AvatarLayerKind.BackEffect));

        // 몸체 (필수)
        layers.Add(new AvatarLayerInstance(
            Kind: AvatarLayerKind.Body,
            AssetKey: $"{avatar.CatalogId}:body",
            ZOrder: (int)AvatarLayerKind.Body));

        // 뒤통수 머리
        layers.Add(new AvatarLayerInstance(
            Kind: AvatarLayerKind.BackHair,
            AssetKey: $"{avatar.CatalogId}:backHair",
            ZOrder: (int)AvatarLayerKind.BackHair));

        // 의상 (필수) — 장착된 아이템 또는 기본
        var outfitId = avatar.EquippedOutfitId ?? "default";
        layers.Add(new AvatarLayerInstance(
            Kind: AvatarLayerKind.Outfit,
            AssetKey: $"{avatar.CatalogId}:outfit:{outfitId}",
            ZOrder: (int)AvatarLayerKind.Outfit));

        // 얼굴 (필수) — 현재 표정 상태
        var faceKey = avatar.CurrentFace.ToString().ToLowerInvariant();
        layers.Add(new AvatarLayerInstance(
            Kind: AvatarLayerKind.Face,
            AssetKey: $"{avatar.CatalogId}:face:{faceKey}",
            ZOrder: (int)AvatarLayerKind.Face));

        // 앞머리 (필수)
        layers.Add(new AvatarLayerInstance(
            Kind: AvatarLayerKind.FrontHair,
            AssetKey: $"{avatar.CatalogId}:frontHair",
            ZOrder: (int)AvatarLayerKind.FrontHair));

        // 머리 장식 (선택)
        if (!string.IsNullOrEmpty(avatar.EquippedHeadwearId))
        {
            layers.Add(new AvatarLayerInstance(
                Kind: AvatarLayerKind.Headwear,
                AssetKey: $"{avatar.CatalogId}:headwear:{avatar.EquippedHeadwearId}",
                ZOrder: (int)AvatarLayerKind.Headwear));
        }

        // 손 아이템 (선택)
        if (!string.IsNullOrEmpty(avatar.EquippedHandItemId))
        {
            layers.Add(new AvatarLayerInstance(
                Kind: AvatarLayerKind.HandItem,
                AssetKey: $"{avatar.CatalogId}:handItem:{avatar.EquippedHandItemId}",
                ZOrder: (int)AvatarLayerKind.HandItem));
        }

        return layers;
    }
}
