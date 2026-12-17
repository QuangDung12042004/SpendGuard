// =============================================================================
// File: HealthEndpoints.cs
// Mục đích: Định nghĩa minimal endpoint kiểm tra sức khỏe hệ thống (GET /health).
// Tác dụng: Phục vụ health check cho container/monitoring và kiểm thử tích hợp HealthEndpointTests.
// =============================================================================

namespace SpendGuard.Web.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new
        {
            status = "Healthy",
            service = "SpendGuard"
        }));

        return app;
    }
}
