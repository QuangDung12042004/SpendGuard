// =============================================================================
// File: GetTodayDashboardEndpoint.cs
// Mục đích: FastEndpoints REPR stub lấy tổng quan hạn mức chi tiêu an toàn hôm nay (GET /api/v1/dashboard/today).
// Tác dụng: Khai báo route và DTO cho màn hình Dashboard "Hôm nay tiêu được bao nhiêu".
// =============================================================================

using FastEndpoints;
using SpendGuard.Domain.Enums;
using SpendGuard.UseCases.Features.Dashboard.GetTodayDashboard;

namespace SpendGuard.Web.Endpoints.Dashboard;

public sealed record GetTodayDashboardResponse(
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

public sealed class GetTodayDashboardEndpoint : EndpointWithoutRequest<GetTodayDashboardResponse>
{
    public override void Configure()
    {
        Get("/api/v1/dashboard/today");
        AllowAnonymous();
    }

    public override Task HandleAsync(CancellationToken ct) =>
        throw new NotImplementedException();
}
