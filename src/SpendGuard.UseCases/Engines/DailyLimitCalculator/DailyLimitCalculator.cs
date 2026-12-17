// =============================================================================
// File: DailyLimitCalculator.cs
// Mục đích: Lớp khung (stub) triển khai IDailyLimitCalculator cho Engine cá nhân hóa 3 lớp.
// Tác dụng: Sẽ tính toán trọng số ngày thường/cuối tuần (1.0 / 1.5), BRI và số giờ
//           lao động của Khiên Chặn Chốt Đơn ở giai đoạn cài đặt nghiệp vụ.
// =============================================================================
namespace SpendGuard.UseCases.Engines.DailyLimitCalculator;

public sealed class DailyLimitCalculator : IDailyLimitCalculator
{
    public DailyLimitSnapshot CalculateToday(DailyLimitCalculationInput input)
        => throw new NotImplementedException();

    public ImpulseImpactResult SimulateImpulse(ImpulseSimulationInput input)
        => throw new NotImplementedException();
}
