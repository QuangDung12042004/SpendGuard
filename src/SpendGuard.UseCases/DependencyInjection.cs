// =============================================================================
// File: DependencyInjection.cs
// Mục đích: Đăng ký các dịch vụ tầng UseCases (Application) vào IoC Container.
// Tác dụng: Khai báo extension method AddUseCasesServices để đăng ký FluentValidation
//           validators và 3 Core Engines (NaturalTextParser, DailyLimitCalculator, ContextualRoastEngine).
// =============================================================================
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SpendGuard.UseCases.Engines.ContextualRoastEngine;
using SpendGuard.UseCases.Engines.DailyLimitCalculator;
using SpendGuard.UseCases.Engines.NaturalTextParser;

namespace SpendGuard.UseCases;

public static class DependencyInjection
{
    public static IServiceCollection AddUseCasesServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<INaturalTextParser, NaturalTextParser>();
        services.AddScoped<IDailyLimitCalculator, DailyLimitCalculator>();
        services.AddScoped<IContextualRoastEngine, ContextualRoastEngine>();

        return services;
    }
}
