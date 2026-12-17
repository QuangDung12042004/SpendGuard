// =============================================================================
// File: DecideImpulseHandler.cs
// Mục đích: Khung Handler xử lý DecideImpulseCommand theo mô hình Mediator.
// Tác dụng: Sẽ cập nhật ImpulseCheck, cộng Quỹ Nhịn Thành Công hoặc tạo Transaction
//           trong một Transaction tường minh qua IUnitOfWork.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Shield.DecideImpulse;

public sealed class DecideImpulseHandler
    : ICommandHandler<DecideImpulseCommand, DecideImpulseResult>
{
    public ValueTask<DecideImpulseResult> Handle(
        DecideImpulseCommand command,
        CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
