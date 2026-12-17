// =============================================================================
// File: ApiKeyAuthenticationMiddleware.cs
// Mục đích: Middleware xác thực X-Api-Key cho các webhook/shortcut nạp giao dịch tự động.
// Tác dụng: Bảo vệ endpoint /api/v1/ingest khỏi truy cập trái phép (hiện đang là stub pass-through cho Phase 1).
// =============================================================================

namespace SpendGuard.Web.Middleware;

public sealed class ApiKeyAuthenticationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // TODO (Phase 1+): Validate X-Api-Key header for /api/v1/ingest requests.
        await next(context);
    }
}
