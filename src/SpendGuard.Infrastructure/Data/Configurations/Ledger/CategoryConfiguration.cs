// =============================================================================
// File: CategoryConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể Category (Ledger).
// Tác dụng: Định nghĩa ánh xạ bảng Categories, cờ IsSensitive bảo vệ khỏi Roast Engine và cấu trúc phân cấp cha-con an toàn.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ledger;

namespace SpendGuard.Infrastructure.Data.Configurations.Ledger;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Icon).HasMaxLength(64);
        builder.Property(x => x.ColorHex).HasMaxLength(16);

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.ParentCategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => new { x.UserId, x.Type, x.SortOrder });
    }
}
