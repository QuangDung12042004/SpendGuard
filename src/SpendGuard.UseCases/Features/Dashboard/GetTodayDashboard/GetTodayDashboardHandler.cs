// =============================================================================
// File: GetTodayDashboardHandler.cs
// Mục đích: Khung Handler xử lý GetTodayDashboardQuery theo mô hình Mediator.
// Tác dụng: Sẽ tổng hợp dữ liệu từ ReadRepositories và IDailyLimitCalculator
//           để trả về TodayDashboardDto cho người dùng hiện tại.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Dashboard.GetTodayDashboard;

public sealed class GetTodayDashboardHandler
    : IQueryHandler<GetTodayDashboardQuery, TodayDashboardDto>
{
    public ValueTask<TodayDashboardDto> Handle(
        GetTodayDashboardQuery query,
        CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
