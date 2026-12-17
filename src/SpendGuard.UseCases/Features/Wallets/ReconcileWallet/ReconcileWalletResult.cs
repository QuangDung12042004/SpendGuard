// =============================================================================
// File: ReconcileWalletResult.cs
// Mục đích: Định nghĩa DTO kết quả sau khi thực hiện cân đối ví 1 chạm.
// Tác dụng: Trả về số dư trước/sau khi cân đối, khoản tiền chênh lệch và
//           TransactionId của giao dịch điều chỉnh (nếu có phát sinh lệch sổ).
// =============================================================================
namespace SpendGuard.UseCases.Features.Wallets.ReconcileWallet;

public sealed record ReconcileWalletResult(
    Guid WalletId,
    decimal PreviousBalance,
    decimal ActualBalance,
    decimal AdjustmentAmount,
    Guid? AdjustmentTransactionId);
