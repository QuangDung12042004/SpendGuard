// =============================================================================
// File: DependencyInjection.cs
// Mục đích: Đăng ký các dịch vụ tầng Infrastructure (EF Core, Interceptor, Repository, UnitOfWork, Caching, External) vào DI container.
// Tác dụng: Kết nối các triển khai hạ tầng với các interface trừu tượng ở tầng UseCases khi khởi động ứng dụng.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpendGuard.Infrastructure.Caching;
using SpendGuard.Infrastructure.Data;
using SpendGuard.Infrastructure.Data.Interceptors;
using SpendGuard.Infrastructure.Events;
using SpendGuard.Infrastructure.External.Telegram;
using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddMemoryCache();

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IParserTemplateProvider, MemoryParserTemplateProvider>();
        services.AddScoped<IRoastTemplateProvider, JsonRoastTemplateProvider>();
        services.AddScoped<ITelegramNotificationService, TelegramNotificationService>();

        return services;
    }
}
