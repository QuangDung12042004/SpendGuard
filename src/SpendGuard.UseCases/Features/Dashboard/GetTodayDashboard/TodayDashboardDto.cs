// =============================================================================
// File: TodayDashboardDto.cs
// Mục đích: Định nghĩa DTO cho màn hình Dashboard "3 giây" của SpendGuard.
// Tác dụng: Đóng gói toàn bộ chỉ số sức khỏe tài chính trong ngày (DailySafeToSpend,
//           BurnRateIndex, ProjectedZeroDate, Quỹ Nhịn Thành Công, NeedsReviewCount, Wallets).
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Features.Dashboard.GetTodayDashboard;

public sealed record WalletSummaryDto(
    Guid WalletId,
    string Name,
    WalletType Type,
    decimal Balance,
    string Currency);

public sealed record TodayDashboardDto(
    decimal DailySafeToSpend,
    decimal SpentToday,
    decimal RemainingToday,
    string Currency,
    decimal BurnRateIndex,
    BudgetAlertLevel AlertLevel,
    DateOnly? ProjectedZeroDate,
    decimal TotalResistedSavings,
    int NeedsReviewCount,
    IReadOnlyList<WalletSummaryDto> Wallets);
