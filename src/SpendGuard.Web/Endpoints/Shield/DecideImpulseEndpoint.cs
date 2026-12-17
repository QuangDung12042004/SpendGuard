// =============================================================================
// File: DecideImpulseEndpoint.cs
// Mục đích: FastEndpoints REPR stub ghi nhận quyết định của người dùng sau thời gian cooling-off (POST /api/v1/shield/{checkId}/decide).
// Tác dụng: Khai báo route và DTO cho quyết định Bỏ qua / Mua / Gia hạn của ImpulseCheck.
// =============================================================================

using FastEndpoints;
using SpendGuard.Domain.Enums;

namespace SpendGuard.Web.Endpoints.Shield;

public sealed record DecideImpulseRequest(
    Guid CheckId,
    ImpulseDecision Decision,
    Guid? WalletId = null,
    int? ExtendHours = null,
    string? ReflectionNote = null);

public sealed record DecideImpulseResponse(
    Guid CheckId,
    ImpulseDecision Decision,
    Guid? CreatedTransactionId,
    decimal TotalResistedSavings,
    DateTimeOffset? CoolingOffUntil = null);

public sealed class DecideImpulseEndpoint : Endpoint<DecideImpulseRequest, DecideImpulseResponse>
{
    public override void Configure()
    {
        Post("/api/v1/shield/{checkId}/decide");
        AllowAnonymous();
    }

    public override Task HandleAsync(DecideImpulseRequest req, CancellationToken ct) =>
        throw new NotImplementedException();
}
