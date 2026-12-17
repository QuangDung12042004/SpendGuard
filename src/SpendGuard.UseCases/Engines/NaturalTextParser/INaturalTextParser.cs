// =============================================================================
// File: INaturalTextParser.cs
// Mục đích: Định nghĩa giao diện và DTO kết quả cho bộ máy phân tích văn bản giao dịch.
// Tác dụng: Chuẩn hóa đầu ra khi bóc tách tin nhắn tự nhiên (Telegram, SMS, Email)
//           thành số tiền, loại giao dịch, thương hiệu và cờ NeedsReview.
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Engines.NaturalTextParser;

public sealed record ParsedTransactionResult(
    decimal? Amount,
    string Currency,
    TransactionType Type,
    string? MerchantName,
    string? Description,
    string? MatchedTemplateName,
    bool NeedsReview,
    double ConfidenceScore);

public interface INaturalTextParser
{
    Task<ParsedTransactionResult> ParseAsync(
        string rawText,
        IngestionChannel channel,
        string? sender = null,
        CancellationToken cancellationToken = default);
}
