// =============================================================================
// File: TransactionTagConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể liên kết TransactionTag (Ledger).
// Tác dụng: Định nghĩa khóa chính, unique index (TransactionId, TagId) và khóa ngoại Restrict tới Tag.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Ledger;

namespace SpendGuard.Infrastructure.Data.Configurations.Ledger;

public sealed class TransactionTagConfiguration : IEntityTypeConfiguration<TransactionTag>
{
    public void Configure(EntityTypeBuilder<TransactionTag> builder)
    {
        builder.ToTable("TransactionTags");
        builder.HasKey(x => x.Id);

        builder.HasOne<Tag>()
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TransactionId, x.TagId }).IsUnique();
    }
}
