using RianFriends.Domain.Common;

namespace RianFriends.Domain.Avatar.Events;

/// <summary>
/// 아바타의 얼굴 표정 상태가 변경되었을 때 발행되는 도메인 이벤트.
/// UI는 이 이벤트를 구독해 face layer를 교체합니다.
/// </summary>
public sealed record AvatarFaceChangedEvent(
    Guid AvatarId,
    FaceState NewState) : IDomainEvent;
