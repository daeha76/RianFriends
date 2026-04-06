namespace RianFriends.Domain.Avatar.Composition;

/// <summary>
/// 아바타 스프라이트의 레이어 종류. 값은 z-order 우선순위이며, 낮을수록 뒤에 그려집니다.
/// 상세: docs/avatar-layer-spec.md
/// </summary>
public enum AvatarLayerKind
{
    /// <summary>배경</summary>
    Background = 0,

    /// <summary>뒤쪽 이펙트 (날개, 오라)</summary>
    BackEffect = 10,

    /// <summary>몸체 베이스</summary>
    Body = 20,

    /// <summary>뒤통수 머리카락</summary>
    BackHair = 25,

    /// <summary>의상</summary>
    Outfit = 30,

    /// <summary>얼굴 표정</summary>
    Face = 40,

    /// <summary>앞머리</summary>
    FrontHair = 50,

    /// <summary>머리 장식</summary>
    Headwear = 60,

    /// <summary>손에 든 물건</summary>
    HandItem = 70,

    /// <summary>앞쪽 이펙트 (반짝임, 하트)</summary>
    FrontEffect = 80,

    /// <summary>말풍선</summary>
    SpeechBubble = 90
}
