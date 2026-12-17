// =============================================================================
// File: GetTodayDashboardQuery.cs
// Mục đích: Định nghĩa Query cho màn hình tổng quan 3 giây (GET /api/v1/dashboard/today).
// Tác dụng: Yêu cầu lấy dữ liệu hạn mức hôm nay, chỉ số BRI, ngày dự kiến cháy túi,
//           Quỹ Nhịn Thành Công, số giao dịch cần duyệt và số dư các ví.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Dashboard.GetTodayDashboard;

public sealed record GetTodayDashboardQuery : IQuery<TodayDashboardDto>;
