// =============================================================================
// File: NaturalTextParser.cs
// Mục đích: Lớp khung (stub) triển khai INaturalTextParser cho luồng nạp dữ liệu hợp nhất.
// Tác dụng: Sẽ áp dụng ParserTemplate và quy tắc bóc tách tiếng Việt ("com tam 45k")
//           ở giai đoạn cài đặt nghiệp vụ.
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Engines.NaturalTextParser;

public sealed class NaturalTextParser : INaturalTextParser
{
    public Task<ParsedTransactionResult> ParseAsync(
        string rawText,
        IngestionChannel channel,
        string? sender = null,
        CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
