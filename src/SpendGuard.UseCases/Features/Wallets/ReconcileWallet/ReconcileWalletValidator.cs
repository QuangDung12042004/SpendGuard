// =============================================================================
// File: ReconcileWalletValidator.cs
// Mục đích: Khung Validator FluentValidation cho ReconcileWalletCommand.
// Tác dụng: Sẽ kiểm tra WalletId hợp lệ trước khi thực hiện cân đối số dư ví.
// =============================================================================
using FluentValidation;

namespace SpendGuard.UseCases.Features.Wallets.ReconcileWallet;

public sealed class ReconcileWalletValidator : AbstractValidator<ReconcileWalletCommand>
{
    public ReconcileWalletValidator()
    {
    }
}
