// =============================================================================
// File: IContextualRoastEngine.cs
// Mục đích: Định nghĩa giao diện và DTO cho Contextual Roast Engine (0đ phí API).
// Tác dụng: Chuẩn hóa đầu vào ngữ cảnh chi tiêu (trigger, mức độ Roast, cờ IsSensitive)
//           và đầu ra câu thoại tổ hợp 3 mảnh [Opener] + [Data Evidence] + [Closer].
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Engines.ContextualRoastEngine;

public sealed record RoastContext(
    Guid UserId,
    RoastTriggerType TriggerType,
    RoastTone Tone,
    bool IsSensitiveCategory,
    decimal? Amount,
    string? CategoryName,
    decimal? BurnRateIndex,
    decimal? WorkHoursCost);

public sealed record RoastResult(
    bool WasTriggered,
    string? Message,
    RoastTriggerType? TriggerType,
    string? TemplateKey);

public interface IContextualRoastEngine
{
    Task<RoastResult> GenerateRoastAsync(
        RoastContext context,
        CancellationToken cancellationToken = default);
}
