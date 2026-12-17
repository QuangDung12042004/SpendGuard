// =============================================================================
// File: DecideImpulseResult.cs
// Mục đích: Định nghĩa DTO kết quả sau khi chốt quyết định ImpulseCheck.
// Tác dụng: Trả về quyết định đã lưu, TransactionId (nếu chọn mua) hoặc tổng số
//           tiền tích lũy trong Quỹ Nhịn Thành Công (nếu chọn nhịn).
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Features.Shield.DecideImpulse;

public sealed record DecideImpulseResult(
    Guid CheckId,
    ImpulseDecision Decision,
    Guid? CreatedTransactionId,
    decimal TotalResistedSavings,
    DateTimeOffset? CoolingOffUntil = null);
