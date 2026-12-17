// =============================================================================
// File: WalletConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể Wallet (Ledger).
// Tác dụng: Định nghĩa ánh xạ bảng Wallets, Money OwnsOne (Balance/CreditLimit), RowVersion chống xung đột số dư và khóa ngoại User.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ledger;

namespace SpendGuard.Infrastructure.Data.Configurations.Ledger;

public sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.InstitutionName).HasMaxLength(100);
        builder.Property(x => x.AccountMask).HasMaxLength(16);
        builder.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");

        builder.ConfigureRequiredMoney(x => x.Balance, "Balance");
        builder.ConfigureOptionalMoney(x => x.CreditLimit, "CreditLimit");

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

        builder.HasIndex(x => new { x.UserId, x.IsArchived });
    }
}
