// =============================================================================
// File: BudgetProfileConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể BudgetProfile (Identity).
// Tác dụng: Định nghĩa ánh xạ bảng BudgetProfiles, 5 cột Money OwnsOne, trọng số ngày thường/cuối tuần và khóa ngoại 1-1 User.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;

namespace SpendGuard.Infrastructure.Data.Configurations.Identity;

public sealed class BudgetProfileConfiguration : IEntityTypeConfiguration<BudgetProfile>
{
    public void Configure(EntityTypeBuilder<BudgetProfile> builder)
    {
        builder.ToTable("BudgetProfiles");
        builder.HasKey(x => x.Id);

        builder.ConfigureRequiredMoney(x => x.MonthlyIncomeTarget, "MonthlyIncomeTarget");
        builder.ConfigureRequiredMoney(x => x.FixedExpensesTotal, "FixedExpensesTotal");
        builder.ConfigureRequiredMoney(x => x.HourlyWage, "HourlyWage");
        builder.ConfigureRequiredMoney(x => x.SafeDailySpendLimit, "SafeDailySpendLimit");
        builder.ConfigureRequiredMoney(x => x.ImpulseThreshold, "ImpulseThreshold");

        builder.Property(x => x.SavingsTargetRatio).HasPrecision(5, 4);
        builder.Property(x => x.WeekdayWeight).HasPrecision(5, 2);
        builder.Property(x => x.WeekendWeight).HasPrecision(5, 2);
        builder.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
