// =============================================================================
// File: IParserTemplateProvider.cs
// Mục đích: Định nghĩa nhà cung cấp danh sách mẫu Regex phân tích giao dịch (ParserTemplate).
// Tác dụng: Cung cấp các template đang hoạt động (có cache) cho NaturalTextParser
//           và hỗ trợ làm mới cache khi cấu hình template thay đổi.
// =============================================================================
using SpendGuard.Domain.Aggregates.Ingestion;

namespace SpendGuard.UseCases.Abstractions;

public interface IParserTemplateProvider
{
    Task<IReadOnlyList<ParserTemplate>> GetActiveTemplatesAsync(CancellationToken cancellationToken = default);
    void InvalidateCache();
}
