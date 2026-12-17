// =============================================================================
// File: ReconcileWalletHandler.cs
// Mục đích: Khung Handler xử lý ReconcileWalletCommand theo mô hình Mediator.
// Tác dụng: Sẽ cập nhật số dư Wallet và tạo Transaction điều chỉnh (IsSensitive = true)
//           trong cùng một Transaction thông qua IUnitOfWork.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Wallets.ReconcileWallet;

public sealed class ReconcileWalletHandler
    : ICommandHandler<ReconcileWalletCommand, ReconcileWalletResult>
{
    public ValueTask<ReconcileWalletResult> Handle(
        ReconcileWalletCommand command,
        CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
