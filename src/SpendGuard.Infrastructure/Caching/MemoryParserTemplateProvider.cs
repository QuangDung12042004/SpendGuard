// =============================================================================
// File: MemoryParserTemplateProvider.cs
// Mục đích: Bộ cung cấp mẫu Regex bóc tách giao dịch (ParserTemplate) có bộ nhớ đệm IMemoryCache.
// Tác dụng: Giảm truy vấn DB lặp lại khi NaturalTextParser xử lý tin nhắn ngân hàng với tốc độ cao.
// =============================================================================

using SpendGuard.Domain.Aggregates.Ingestion;
using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.Caching;

public sealed class MemoryParserTemplateProvider : IParserTemplateProvider
{
    public Task<IReadOnlyList<ParserTemplate>> GetActiveTemplatesAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public void InvalidateCache()
        => throw new NotImplementedException();
}
