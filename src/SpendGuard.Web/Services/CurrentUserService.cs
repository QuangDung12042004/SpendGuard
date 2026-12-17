// =============================================================================
// File: CurrentUserService.cs
// Mục đích: Triển khai ICurrentUserService để trích xuất thông tin người dùng hiện tại từ HttpContext.
// Tác dụng: Cung cấp UserId, TimeZoneId và trạng thái xác thực cho tầng UseCases mà không phụ thuộc trực tiếp vào ASP.NET Core.
// =============================================================================

using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Web.Services;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid? UserId => null;

    public string TimeZoneId => "Asia/Ho_Chi_Minh";

    public bool IsAuthenticated =>
        httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
