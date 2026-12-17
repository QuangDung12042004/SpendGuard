// =============================================================================
// File: CategoryRuleConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể CategoryRule (Ingestion).
// Tác dụng: Định nghĩa ánh xạ bảng CategoryRules, thứ tự ưu tiên (Priority) và khóa ngoại Restrict tới User/Category.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ingestion;
using SpendGuard.Domain.Aggregates.Ledger;

namespace SpendGuard.Infrastructure.Data.Configurations.Ingestion;

public sealed class CategoryRuleConfiguration : IEntityTypeConfiguration<CategoryRule>
{
    public void Configure(EntityTypeBuilder<CategoryRule> builder)
    {
        builder.ToTable("CategoryRules");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Pattern).HasMaxLength(300).IsRequired();

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.IsActive, x.Priority });
    }
}
