// =============================================================================
// File: ServiceConfigs.cs
// Mục đích: Đăng ký toàn bộ dịch vụ DI cho ứng dụng SpendGuard.Web.
// Tác dụng: Kết nối tầng UseCases, Infrastructure, FastEndpoints, Swagger, Mediator và các dịch vụ Web (CurrentUserService).
// =============================================================================

using FastEndpoints;
using FastEndpoints.Swagger;
using SpendGuard.Infrastructure;
using SpendGuard.UseCases;
using SpendGuard.UseCases.Abstractions;
using SpendGuard.UseCases.Behaviors;
using SpendGuard.Web.Services;

namespace SpendGuard.Web.Configurations;

public static class ServiceConfigs
{
    public static IServiceCollection AddServiceConfigs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddUseCasesServices();
        services.AddInfrastructureServices(configuration);

        services.AddFastEndpoints();
        services.SwaggerDocument();

        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
