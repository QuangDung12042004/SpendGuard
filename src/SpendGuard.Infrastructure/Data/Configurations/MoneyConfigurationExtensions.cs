// =============================================================================
// File: MoneyConfigurationExtensions.cs
// Mục đích: Cung cấp extension method dùng chung để ánh xạ Value Object Money qua OwnsOne trong Fluent API.
// Tác dụng: Đảm bảo mọi cột tiền tệ trong SQL Server đều thống nhất kiểu DECIMAL(18,2) và Currency CHAR(3).
// =============================================================================

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Infrastructure.Data.Configurations;

internal static class MoneyConfigurationExtensions
{
    public static void ConfigureRequiredMoney<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Money?>> navigationExpression,
        string columnPrefix)
        where TEntity : class
    {
        builder.OwnsOne(navigationExpression, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName($"{columnPrefix}Amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName($"{columnPrefix}Currency")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();
        });

        builder.Navigation(navigationExpression).IsRequired();
    }

    public static void ConfigureOptionalMoney<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Money?>> navigationExpression,
        string columnPrefix)
        where TEntity : class
    {
        builder.OwnsOne(navigationExpression, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName($"{columnPrefix}Amount")
                .HasPrecision(18, 2);

            money.Property(m => m.Currency)
                .HasColumnName($"{columnPrefix}Currency")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsUnicode(false);
        });
    }
}
