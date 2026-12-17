// =============================================================================
// File: JsonRoastTemplateProvider.cs
// Mục đích: Bộ cung cấp dữ liệu JSON mẫu câu thoại Roast từ tệp Resources/roast-templates.json kèm cache.
// Tác dụng: Phục vụ ContextualRoastEngine ghép câu thoại 3 mảnh không tốn chi phí API LLM lúc chạy thật.
// =============================================================================

using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.Caching;

public sealed class JsonRoastTemplateProvider : IRoastTemplateProvider
{
    public Task<string> GetTemplatesJsonAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public void InvalidateCache()
        => throw new NotImplementedException();
}
