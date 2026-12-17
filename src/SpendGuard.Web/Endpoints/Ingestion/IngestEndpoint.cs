// =============================================================================
// File: IngestEndpoint.cs
// Mục đích: FastEndpoints REPR stub cho luồng nạp giao dịch thô từ SMS/Email/Webhook (POST /api/v1/ingest).
// Tác dụng: Khai báo route, Request/Response DTO cục bộ và cấu trúc endpoint cho Phase 1 Auto-Ingestion.
// =============================================================================

using FastEndpoints;
using SpendGuard.Domain.Enums;

namespace SpendGuard.Web.Endpoints.Ingestion;

public sealed record IngestRequest(
    string RawText,
    IngestionChannel Channel = IngestionChannel.ManualQuickAdd,
    Guid? WalletId = null,
    string? Sender = null,
    string? ExternalReference = null);

public sealed record IngestResponse(
    Guid TransactionId,
    Guid IngestionLogId,
    decimal Amount,
    string Currency,
    TransactionType Type,
    bool NeedsReview,
    bool IsDuplicate,
    decimal DailySafeToSpend,
    decimal BurnRateIndex,
    string? RoastMessage);

public sealed class IngestEndpoint : Endpoint<IngestRequest, IngestResponse>
{
    public override void Configure()
    {
        Post("/api/v1/ingest");
        AllowAnonymous();
    }

    public override Task HandleAsync(IngestRequest req, CancellationToken ct) =>
        throw new NotImplementedException();
}
