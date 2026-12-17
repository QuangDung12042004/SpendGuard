// =============================================================================
// File: ParserTemplateConfiguration.cs
// Mục đích: Cấu hình Fluent API EF Core cho thực thể ParserTemplate (Ingestion).
// Tác dụng: Định nghĩa ánh xạ bảng ParserTemplates lưu mẫu Regex bóc tách thông báo ngân hàng/ví có thể cập nhật nóng.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ingestion;

namespace SpendGuard.Infrastructure.Data.Configurations.Ingestion;

public sealed class ParserTemplateConfiguration : IEntityTypeConfiguration<ParserTemplate>
{
    public void Configure(EntityTypeBuilder<ParserTemplate> builder)
    {
        builder.ToTable("ParserTemplates");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.InstitutionName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.SenderPattern).HasMaxLength(300).IsRequired();
        builder.Property(x => x.RegexPattern).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.DefaultCurrency).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();

        builder.Property(x => x.CreatedBy).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(100);
        builder.Property(x => x.DeletedBy).HasMaxLength(100);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.IsActive, x.Channel, x.Priority });
    }
}
