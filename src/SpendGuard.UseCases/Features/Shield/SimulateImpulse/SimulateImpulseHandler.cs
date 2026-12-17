// =============================================================================
// File: SimulateImpulseHandler.cs
// Mục đích: Khung Handler xử lý SimulateImpulseCommand theo mô hình Mediator.
// Tác dụng: Sẽ tạo bản ghi ImpulseCheck và gọi IDailyLimitCalculator.SimulateImpulse
//           để trả về kết quả mô phỏng cho người dùng.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Shield.SimulateImpulse;

public sealed class SimulateImpulseHandler
    : ICommandHandler<SimulateImpulseCommand, SimulateImpulseResult>
{
    public ValueTask<SimulateImpulseResult> Handle(
        SimulateImpulseCommand command,
        CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
