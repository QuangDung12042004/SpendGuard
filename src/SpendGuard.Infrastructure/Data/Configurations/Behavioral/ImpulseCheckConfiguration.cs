// =============================================================================
// File: ImpulseCheckConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể ImpulseCheck (Behavioral).
// Tác dụng: Định nghĩa ánh xạ bảng ImpulseChecks, Money OwnsOne (EstimatedCost), các chỉ số mô phỏng và bỏ qua MoneySaved tính toán.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Behavioral;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ledger;

namespace SpendGuard.Infrastructure.Data.Configurations.Behavioral;

public sealed class ImpulseCheckConfiguration : IEntityTypeConfiguration<ImpulseCheck>
{
    public void Configure(EntityTypeBuilder<ImpulseCheck> builder)
    {
        builder.ToTable("ImpulseChecks");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ItemName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.TriggerReason).HasMaxLength(300);
        builder.Property(x => x.ReflectionNote).HasMaxLength(1000);

        builder.ConfigureRequiredMoney(x => x.EstimatedCost, "EstimatedCost");
        builder.Ignore(x => x.MoneySaved);

        builder.Property(x => x.WorkHoursCost).HasPrecision(10, 2);
        builder.Property(x => x.CurrentDailySafeToSpend).HasPrecision(18, 2);
        builder.Property(x => x.ProjectedDailySafeToSpend).HasPrecision(18, 2);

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

        builder.HasIndex(x => new { x.UserId, x.Decision, x.RequestedAt });
    }
}
