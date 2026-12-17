// =============================================================================
// File: AppDbContext.cs
// Mục đích: Định nghĩa DbContext chính của EF Core ánh xạ toàn bộ 15 thực thể miền trong SpendGuard.
// Tác dụng: Cấu hình chuẩn DECIMAL(18,2) toàn cục, Global Query Filter cho Soft Delete (ISoftDeletable),
//           bỏ qua DomainEvents và nạp toàn bộ 15 file Fluent API trong assembly Infrastructure.
// =============================================================================

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SpendGuard.Domain.Aggregates.Behavioral;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Aggregates.Ingestion;
using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Aggregates.Planning;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<BudgetProfile> BudgetProfiles => Set<BudgetProfile>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<TransactionTag> TransactionTags => Set<TransactionTag>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<CategoryBudget> CategoryBudgets => Set<CategoryBudget>();
    public DbSet<SavingsGoal> SavingsGoals => Set<SavingsGoal>();
    public DbSet<RecurringRule> RecurringRules => Set<RecurringRule>();
    public DbSet<IngestionLog> IngestionLogs => Set<IngestionLog>();
    public DbSet<CategoryRule> CategoryRules => Set<CategoryRule>();
    public DbSet<ParserTemplate> ParserTemplates => Set<ParserTemplate>();
    public DbSet<ImpulseCheck> ImpulseChecks => Set<ImpulseCheck>();
    public DbSet<UserRoastHistory> UserRoastHistories => Set<UserRoastHistory>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned())
            {
                continue;
            }

            if (typeof(IHasDomainEvents).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).Ignore(nameof(IHasDomainEvents.DomainEvents));
            }

            if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
                var filter = Expression.Lambda(Expression.Equal(property, Expression.Constant(false)), parameter);
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }
    }
}
