using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AvatarEntity = RianFriends.Domain.Avatar.Avatar;
using RianFriends.Domain.Avatar;

namespace RianFriends.Infrastructure.Persistence.Configurations;

internal sealed class AvatarConfiguration : IEntityTypeConfiguration<AvatarEntity>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<AvatarEntity> builder)
    {
        builder.ToTable("avatars");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.FriendId).IsRequired();
        builder.Property(a => a.HungerLevel).IsRequired().HasDefaultValue(0);
        builder.Property(a => a.LastFedAt).IsRequired();
        builder.Property(a => a.CreatedAt).IsRequired();
        builder.Property(a => a.UpdatedAt).IsRequired();

        // HungerStatus는 계산 프로퍼티이므로 DB 컬럼 제외
        builder.Ignore(a => a.HungerStatus);
        // DomainEvents는 DB에 저장하지 않음
        builder.Ignore(a => a.DomainEvents);

        // Phase 2.5 레이어 시스템 필드 — 정식 Migration 생성 전까지 Ignore 상태 유지.
        // TODO(Phase 2.5 구현): 아래 Ignore 제거 후 `dotnet ef migrations add AddAvatarLayerFields` 실행.
        // 상세: docs/avatar-layer-spec.md 8장
        builder.Ignore(a => a.CatalogId);
        builder.Ignore(a => a.CurrentFace);
        builder.Ignore(a => a.EquippedOutfitId);
        builder.Ignore(a => a.EquippedHeadwearId);
        builder.Ignore(a => a.EquippedHandItemId);
        builder.Ignore(a => a.EquippedBackgroundId);

        // 친구 1명당 아바타 1개 (유니크 인덱스)
        builder.HasIndex(a => a.FriendId).IsUnique();
    }
}
