// =============================================================================
// File: TransactionConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể Transaction (Ledger).
// Tác dụng: Định nghĩa ánh xạ bảng Transactions, Money OwnsOne DECIMAL(18,2), MetadataJson, các khóa ngoại Restrict và Filtered Index NeedsReview.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ingestion;
using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Aggregates.Planning;

namespace SpendGuard.Infrastructure.Data.Configurations.Ledger;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(x => x.Id);

        builder.ConfigureRequiredMoney(x => x.Amount, "Amount");

        builder.Property(x => x.MerchantName).HasMaxLength(150);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.Property(x => x.ExternalReference).HasMaxLength(128);
        builder.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");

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

        builder.HasOne<Wallet>()
            .WithMany()
            .HasForeignKey(x => x.DestinationWalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<IngestionLog>()
            .WithMany()
            .HasForeignKey(x => x.IngestionLogId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<RecurringRule>()
            .WithMany()
            .HasForeignKey(x => x.RecurringRuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Transaction>()
            .WithMany()
            .HasForeignKey(x => x.LinkedTransactionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.Tags)
            .WithOne()
            .HasForeignKey(x => x.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Tags).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.UserId, x.OccurredAt });
        builder.HasIndex(x => new { x.UserId, x.WalletId, x.OccurredAt });
        builder.HasIndex(x => new { x.UserId, x.ExternalReference })
            .HasFilter("[ExternalReference] IS NOT NULL AND [IsDeleted] = 0");
        builder.HasIndex(x => new { x.UserId, x.NeedsReview })
            .HasFilter("[NeedsReview] = 1 AND [IsDeleted] = 0");
    }
}
