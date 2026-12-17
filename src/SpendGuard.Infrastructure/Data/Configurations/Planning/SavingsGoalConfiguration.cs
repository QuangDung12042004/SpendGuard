// =============================================================================
// File: SavingsGoalConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể SavingsGoal (Planning).
// Tác dụng: Định nghĩa ánh xạ bảng SavingsGoals, 2 cột Money OwnsOne (Target/Current), RowVersion và khóa ngoại Restrict.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Aggregates.Planning;

namespace SpendGuard.Infrastructure.Data.Configurations.Planning;

public sealed class SavingsGoalConfiguration : IEntityTypeConfiguration<SavingsGoal>
{
    public void Configure(EntityTypeBuilder<SavingsGoal> builder)
    {
        builder.ToTable("SavingsGoals");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);

        builder.ConfigureRequiredMoney(x => x.TargetAmount, "Target");
        builder.ConfigureRequiredMoney(x => x.CurrentAmount, "Current");

        builder.Ignore(x => x.RemainingAmount);
        builder.Ignore(x => x.ProgressRatio);

        builder.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Wallet>()
            .WithMany()
            .HasForeignKey(x => x.LinkedWalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.Status });
        builder.HasIndex(x => new { x.UserId, x.IsResistedFund })
            .HasFilter("[IsResistedFund] = 1 AND [IsDeleted] = 0");
    }
}
