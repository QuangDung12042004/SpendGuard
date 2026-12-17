// =============================================================================
// File: MiddlewareConfig.cs
// Mục đích: Cấu hình HTTP request pipeline cho SpendGuard.Web.
// Tác dụng: Thiết lập ExceptionPage, ApiKeyAuthenticationMiddleware, FastEndpoints và Swagger/Scalar trong môi trường Development.
// =============================================================================

using FastEndpoints;
using FastEndpoints.Swagger;
using Scalar.AspNetCore;
using SpendGuard.Web.Middleware;

namespace SpendGuard.Web.Configurations;

public static class MiddlewareConfig
{
    public static WebApplication UseAppMiddleware(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseMiddleware<ApiKeyAuthenticationMiddleware>();
        app.UseFastEndpoints();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerGen();
            app.MapScalarApiReference(options =>
            {
                options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json");
            });
        }

        return app;
    }
}
