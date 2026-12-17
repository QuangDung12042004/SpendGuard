// =============================================================================
// File: SimulateImpulseEndpoint.cs
// Mục đích: FastEndpoints REPR stub mô phỏng tác động của một khoản chi dự kiến (POST /api/v1/shield/simulate).
// Tác dụng: Khai báo route và DTO cho tính năng "Khiên chặn chốt đơn" (Impulse Shield Simulation).
// =============================================================================

using FastEndpoints;

namespace SpendGuard.Web.Endpoints.Shield;

public sealed record SimulateImpulseRequest(
    string ItemName,
    decimal Amount,
    string Currency = "VND",
    Guid? CategoryId = null);

public sealed record SimulateImpulseResponse(
    Guid CheckId,
    decimal Amount,
    string Currency,
    decimal WorkHoursCost,
    decimal CurrentDailySafeToSpend,
    decimal ProjectedDailySafeToSpend,
    int SavingsGoalDelayDays,
    int CoolingOffHours);

public sealed class SimulateImpulseEndpoint : Endpoint<SimulateImpulseRequest, SimulateImpulseResponse>
{
    public override void Configure()
    {
        Post("/api/v1/shield/simulate");
        AllowAnonymous();
    }

    public override Task HandleAsync(SimulateImpulseRequest req, CancellationToken ct) =>
        throw new NotImplementedException();
}
