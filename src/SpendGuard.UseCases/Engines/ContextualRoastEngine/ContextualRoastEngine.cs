// =============================================================================
// File: ContextualRoastEngine.cs
// Mục đích: Lớp khung (stub) triển khai IContextualRoastEngine.
// Tác dụng: Sẽ xử lý 6 tín hiệu kích hoạt, cooldown 14 ngày trên UserRoastHistory và
//           van an toàn IsSensitive / tối đa 3 lần/ngày ở giai đoạn cài đặt nghiệp vụ.
// =============================================================================
namespace SpendGuard.UseCases.Engines.ContextualRoastEngine;

public sealed class ContextualRoastEngine : IContextualRoastEngine
{
    public Task<RoastResult> GenerateRoastAsync(
        RoastContext context,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
