// =============================================================================
// File: CategoryBudgetConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể CategoryBudget (Planning).
// Tác dụng: Định nghĩa ánh xạ bảng CategoryBudgets, 3 cột Money OwnsOne (Limit/Spent/EmaBaseline) và bỏ qua các thuộc tính tính toán.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Aggregates.Planning;

namespace SpendGuard.Infrastructure.Data.Configurations.Planning;

public sealed class CategoryBudgetConfiguration : IEntityTypeConfiguration<CategoryBudget>
{
    public void Configure(EntityTypeBuilder<CategoryBudget> builder)
    {
        builder.ToTable("CategoryBudgets");
        builder.HasKey(x => x.Id);

        builder.ConfigureRequiredMoney(x => x.LimitAmount, "Limit");
        builder.ConfigureRequiredMoney(x => x.SpentAmount, "Spent");
        builder.ConfigureRequiredMoney(x => x.EmaBaseline, "EmaBaseline");

        builder.Ignore(x => x.RemainingAmount);
        builder.Ignore(x => x.UtilizationRatio);
        builder.Ignore(x => x.IsExceeded);

        builder.Property(x => x.WarningThresholdRatio).HasPrecision(5, 4);
        builder.Property(x => x.EmaAlpha).HasPrecision(5, 4);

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

        builder.HasIndex(x => new { x.UserId, x.CategoryId, x.PeriodStart, x.PeriodEnd });
    }
}
