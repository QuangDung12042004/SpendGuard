// =============================================================================
// File: ReconcileWalletEndpoint.cs
// Mục đích: FastEndpoints REPR stub đối soát số dư ví thực tế và tạo bút toán điều chỉnh (POST /api/v1/wallets/{walletId}/reconcile).
// Tác dụng: Khai báo route và DTO cho nghiệp vụ Wallet Reconciliation.
// =============================================================================

using FastEndpoints;

namespace SpendGuard.Web.Endpoints.Wallets;

public sealed record ReconcileWalletRequest(
    Guid WalletId,
    decimal ActualBalance,
    string? Notes = null);

public sealed record ReconcileWalletResponse(
    Guid WalletId,
    decimal PreviousBalance,
    decimal ActualBalance,
    decimal AdjustmentAmount,
    Guid? AdjustmentTransactionId);

public sealed class ReconcileWalletEndpoint : Endpoint<ReconcileWalletRequest, ReconcileWalletResponse>
{
    public override void Configure()
    {
        Post("/api/v1/wallets/{walletId}/reconcile");
        AllowAnonymous();
    }

    public override Task HandleAsync(ReconcileWalletRequest req, CancellationToken ct) =>
        throw new NotImplementedException();
}
