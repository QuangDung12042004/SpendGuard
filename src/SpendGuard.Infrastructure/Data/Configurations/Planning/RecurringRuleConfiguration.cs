// =============================================================================
// File: RecurringRuleConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể RecurringRule (Planning).
// Tác dụng: Định nghĩa ánh xạ bảng RecurringRules, Money OwnsOne (Amount), khóa ngoại Restrict và chỉ mục NextRunAt.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Aggregates.Planning;

namespace SpendGuard.Infrastructure.Data.Configurations.Planning;

public sealed class RecurringRuleConfiguration : IEntityTypeConfiguration<RecurringRule>
{
    public void Configure(EntityTypeBuilder<RecurringRule> builder)
    {
        builder.ToTable("RecurringRules");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).HasMaxLength(150).IsRequired();
        builder.ConfigureRequiredMoney(x => x.Amount, "Amount");

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Wallet>()
            .WithMany()
            .HasForeignKey(x => x.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.IsActive, x.NextRunAt })
            .HasFilter("[IsActive] = 1 AND [IsDeleted] = 0");
    }
}
