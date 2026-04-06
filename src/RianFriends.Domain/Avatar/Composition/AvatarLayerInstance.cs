namespace RianFriends.Domain.Avatar.Composition;

/// <summary>
/// 렌더링할 단일 레이어 인스턴스. AvatarComposer의 출력.
/// </summary>
/// <param name="Kind">레이어 종류 (z-order 결정)</param>
/// <param name="AssetKey">에셋 키 (ManifestLoader가 실제 경로로 해석)</param>
/// <param name="ZOrder">z-order 값 (낮을수록 뒤)</param>
public sealed record AvatarLayerInstance(
    AvatarLayerKind Kind,
    string AssetKey,
    int ZOrder);
