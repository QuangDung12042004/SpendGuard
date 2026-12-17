// =============================================================================
// File: ISoftDeletable.cs
// Mục đích: Định nghĩa interface ISoftDeletable quy định hợp đồng xóa mềm (IsDeleted, DeletedAt, DeletedBy) và khôi phục dữ liệu (Restore).
// Tác dụng: Là cơ sở để AppDbContext áp dụng Global Query Filter (e => !e.IsDeleted) trên toàn hệ thống SpendGuard, đảm bảo dữ liệu giao dịch và kế hoạch tài chính không bị xóa cứng gây hỏng lịch sử sổ cái.
// =============================================================================

namespace SpendGuard.Domain.Primitives;

/// <summary>
/// Contract for entities supporting soft deletion and restoration.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; }
    DateTimeOffset? DeletedAt { get; }
    string? DeletedBy { get; }

    void SoftDelete(DateTimeOffset deletedAt, string? deletedBy = null);
    void Restore();
}
