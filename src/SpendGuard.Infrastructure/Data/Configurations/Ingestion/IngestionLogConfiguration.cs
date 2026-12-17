// =============================================================================
// File: IngestionLogConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể IngestionLog (Ingestion).
// Tác dụng: Định nghĩa ánh xạ bảng IngestionLogs, chỉ mục chống trùng PayloadHash và truy vết ParseConfidence.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ingestion;

namespace SpendGuard.Infrastructure.Data.Configurations.Ingestion;

public sealed class IngestionLogConfiguration : IEntityTypeConfiguration<IngestionLog>
{
    public void Configure(EntityTypeBuilder<IngestionLog> builder)
    {
        builder.ToTable("IngestionLogs");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SourceSender).HasMaxLength(150).IsRequired();
        builder.Property(x => x.RawPayload).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.PayloadHash).HasMaxLength(128).IsUnicode(false).IsRequired();
        builder.Property(x => x.ParseConfidence).HasPrecision(5, 4);
        builder.Property(x => x.ErrorMessage).HasMaxLength(1000);

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ParserTemplate>()
            .WithMany()
            .HasForeignKey(x => x.MatchedTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.PayloadHash, x.ReceivedAt });
        builder.HasIndex(x => new { x.UserId, x.Status, x.ReceivedAt });
    }
}
