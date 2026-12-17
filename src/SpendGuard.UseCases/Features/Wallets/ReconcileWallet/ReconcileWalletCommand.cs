// =============================================================================
// File: ReconcileWalletCommand.cs
// Mục đích: Định nghĩa Command cân đối ví 1 chạm (POST /api/v1/wallets/{walletId}/reconcile).
// Tác dụng: Nhận số dư thực tế đang có trong ví để tính chênh lệch và tự động
//           sinh giao dịch điều chỉnh trung tính, giúp chốt sổ nhanh khi lệch tiền mặt.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Wallets.ReconcileWallet;

public sealed record ReconcileWalletCommand(
    Guid WalletId,
    decimal ActualBalance,
    string? Notes = null) : ICommand<ReconcileWalletResult>;
