// =============================================================================
// File: SimulateImpulseResult.cs
// Mục đích: Định nghĩa DTO kết quả mô phỏng tác động của Khiên Chặn Chốt Đơn.
// Tác dụng: Hiển thị số giờ lao động tương ứng, mức tụt Daily Safe-to-Spend và
//           số ngày bị trễ mục tiêu tiết kiệm nếu chốt đơn.
// =============================================================================
namespace SpendGuard.UseCases.Features.Shield.SimulateImpulse;

public sealed record SimulateImpulseResult(
    Guid CheckId,
    decimal Amount,
    string Currency,
    decimal WorkHoursCost,
    decimal CurrentDailySafeToSpend,
    decimal ProjectedDailySafeToSpend,
    int SavingsGoalDelayDays,
    int CoolingOffHours);
