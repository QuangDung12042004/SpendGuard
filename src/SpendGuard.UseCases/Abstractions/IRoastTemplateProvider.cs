// =============================================================================
// File: IRoastTemplateProvider.cs
// Mục đích: Định nghĩa nhà cung cấp kho dữ liệu câu thoại Roast dạng JSON.
// Tác dụng: Tải và cache bộ mảnh thoại [Opener] + [Data Evidence] + [Closer]
//           cho ContextualRoastEngine hoạt động hoàn toàn không tốn phí API.
// =============================================================================
namespace SpendGuard.UseCases.Abstractions;

public interface IRoastTemplateProvider
{
    Task<string> GetTemplatesJsonAsync(CancellationToken cancellationToken = default);
    void InvalidateCache();
}
