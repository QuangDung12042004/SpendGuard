// =============================================================================
// File: SimulateImpulseCommand.cs
// Mục đích: Định nghĩa Command cho API mô phỏng Khiên Chặn Chốt Đơn (POST /api/v1/shield/simulate).
// Tác dụng: Nhận tên món đồ, giá tiền và danh mục dự kiến để tính toán tác động
//           trước khi người dùng quyết định mua hay nhịn.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Shield.SimulateImpulse;

public sealed record SimulateImpulseCommand(
    string ItemName,
    decimal Amount,
    string Currency = "VND",
    Guid? CategoryId = null) : ICommand<SimulateImpulseResult>;
