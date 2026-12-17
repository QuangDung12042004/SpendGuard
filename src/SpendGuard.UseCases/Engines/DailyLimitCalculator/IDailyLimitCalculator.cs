// =============================================================================
// File: IDailyLimitCalculator.cs
// Mục đích: Định nghĩa giao diện và các DTO cho bộ máy tính toán hạn mức ngày & Khiên Chặn.
// Tác dụng: Cung cấp hợp đồng tính ngân sách biến đổi khả dụng (B_var), Daily Safe-to-Spend,
//           Burn Rate Index (BRI) và mô phỏng tác động trước khi chốt đơn (SimulateImpulse).
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Engines.DailyLimitCalculator;

public sealed record DailyLimitCalculationInput(
    decimal NetIncome,
    decimal FixedCosts,
    decimal SavingsTarget,
    decimal SpentInCycle,
    DateOnly Today,
    DateOnly CycleStartDate,
    DateOnly CycleEndDate,
    decimal WeekdayWeight = 1.00m,
    decimal WeekendWeight = 1.50m);

public sealed record DailyLimitSnapshot(
    decimal VariableBudget,
    decimal DailySafeToSpend,
    decimal BurnRateIndex,
    BudgetAlertLevel AlertLevel,
    DateOnly? ProjectedZeroDate);

public sealed record ImpulseSimulationInput(
    DailyLimitSnapshot CurrentSnapshot,
    decimal ItemPrice,
    decimal HourlyWage,
    decimal RemainingSavingsTarget,
    decimal DailySavingsRate);

public sealed record ImpulseImpactResult(
    decimal WorkHoursCost,
    decimal NewDailySafeToSpend,
    decimal DailyLimitDelta,
    int SavingsGoalDelayDays);

public interface IDailyLimitCalculator
{
    DailyLimitSnapshot CalculateToday(DailyLimitCalculationInput input);
    ImpulseImpactResult SimulateImpulse(ImpulseSimulationInput input);
}
