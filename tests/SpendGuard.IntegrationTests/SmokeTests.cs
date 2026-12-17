// =============================================================================
// File: SmokeTests.cs
// Mục đích: Kiểm thử tích hợp (Smoke Test) cho DI wiring và tính hợp lệ của mô hình EF Core SQL Server (15 bảng).
// Tác dụng: Xác minh IDomainEventDispatcher hoạt động đúng và AppDbContext sinh được DDL SQL Server không lỗi quan hệ/cascade.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Infrastructure;
using SpendGuard.Infrastructure.Data;
using SpendGuard.UseCases;
using SpendGuard.UseCases.Abstractions;
using Xunit;

namespace SpendGuard.IntegrationTests;

public class SmokeTests
{
    [Fact]
    public async Task DependencyInjection_ResolvesDomainEventDispatcher_AndDispatchesEvents()
    {
        var services = new ServiceCollection();
        var config = new ConfigurationBuilder().Build();

        services.AddLogging();
        services.AddUseCasesServices();
        services.AddInfrastructureServices(config);

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var dispatcher = scope.ServiceProvider.GetRequiredService<IDomainEventDispatcher>();
        var user = User.Create("smoke@example.com", "Smoke Test", "hash");

        Assert.NotEmpty(user.DomainEvents);
        await dispatcher.DispatchAndClearEventsAsync([user]);
        Assert.Empty(user.DomainEvents);
    }

    [Fact]
    public void AppDbContext_BuildsSqlServerModelAndGeneratesDdl_ForAll15Tables()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=SpendGuardModelCheck;Trusted_Connection=True;")
            .Options;

        using var dbContext = new AppDbContext(options);
        var ddl = dbContext.Database.GenerateCreateScript();

        Assert.Contains("CREATE TABLE [Users]", ddl, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE [BudgetProfiles]", ddl, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE [Wallets]", ddl, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE [Transactions]", ddl, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE [TransactionTags]", ddl, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE [UserRoastHistories]", ddl, StringComparison.Ordinal);
        Assert.Contains("decimal(18,2)", ddl, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("rowversion", ddl, StringComparison.OrdinalIgnoreCase);
    }
}
