// =============================================================================
// File: ICurrentUserService.cs
// Mục đích: Cung cấp thông tin ngữ cảnh của người dùng đang thực hiện request.
// Tác dụng: Trả về UserId, TimeZoneId (mặc định UTC+7 cho SpendGuard) và trạng thái
//           xác thực để phục vụ truy vấn và tính toán theo múi giờ người dùng.
// =============================================================================
namespace SpendGuard.UseCases.Abstractions;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string TimeZoneId { get; }
    bool IsAuthenticated { get; }
}
