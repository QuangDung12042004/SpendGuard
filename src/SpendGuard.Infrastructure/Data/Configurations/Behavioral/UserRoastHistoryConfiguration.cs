// =============================================================================
// File: UserRoastHistoryConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể UserRoastHistory (Behavioral).
// Tác dụng: Định nghĩa ánh xạ bảng UserRoastHistories kèm OpenerId/EvidenceId/CloserId phục vụ Cooldown 14 ngày và giới hạn cà khịa mỗi ngày.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Behavioral;
using SpendGuard.Domain.Aggregates.Identity;

namespace SpendGuard.Infrastructure.Data.Configurations.Behavioral;

public sealed class UserRoastHistoryConfiguration : IEntityTypeConfiguration<UserRoastHistory>
{
    public void Configure(EntityTypeBuilder<UserRoastHistory> builder)
    {
        builder.ToTable("UserRoastHistories");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Message).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.TemplateKey).HasMaxLength(100);
        builder.Property(x => x.OpenerId).HasMaxLength(64);
        builder.Property(x => x.EvidenceId).HasMaxLength(64);
        builder.Property(x => x.CloserId).HasMaxLength(64);

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.DeliveredAt });
        builder.HasIndex(x => new { x.UserId, x.TriggerType, x.DeliveredAt });
    }
}
