// =============================================================================
// File: DecideImpulseCommand.cs
// Mục đích: Định nghĩa Command chốt quyết định sau khi dùng Khiên Chặn (POST /api/v1/shield/{checkId}/decide).
// Tác dụng: Ghi nhận lựa chọn của người dùng (Resisted, Purchased, Expired/CoolingOff)
//           và ví thanh toán nếu quyết định mua.
// =============================================================================
using Mediator;
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Features.Shield.DecideImpulse;

public sealed record DecideImpulseCommand(
    Guid CheckId,
    ImpulseDecision Decision,
    Guid? WalletId = null,
    int? ExtendHours = null,
    string? ReflectionNote = null) : ICommand<DecideImpulseResult>;
