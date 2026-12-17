// =============================================================================
// File: UserConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể User (Identity).
// Tác dụng: Định nghĩa ánh xạ bảng Users, unique index Email, TelegramChatId, WebhookApiKeyHash và MetadataJson.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;

namespace SpendGuard.Infrastructure.Data.Configurations.Identity;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
        builder.Property(x => x.DisplayName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(x => x.DefaultCurrency).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
        builder.Property(x => x.TimeZoneId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.TelegramChatId).HasMaxLength(64);
        builder.Property(x => x.WebhookApiKeyHash).HasMaxLength(128);
        builder.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.TelegramChatId)
            .IsUnique()
            .HasFilter("[TelegramChatId] IS NOT NULL AND [IsDeleted] = 0");

        builder.HasIndex(x => x.WebhookApiKeyHash)
            .HasFilter("[WebhookApiKeyHash] IS NOT NULL AND [IsDeleted] = 0");
    }
}
