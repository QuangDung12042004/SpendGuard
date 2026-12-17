// =============================================================================
// File: IUnitOfWork.cs
// Mục đích: Định nghĩa giao diện Unit of Work và quản lý Transaction tường minh.
// Tác dụng: Bọc transaction cho các luồng ghi đa Aggregate (Ingest, Reconcile, Transfer)
//           nhằm đảm bảo tính toàn vẹn dữ liệu và tránh lỗi tự SaveChanges đơn lẻ.
// =============================================================================
namespace SpendGuard.UseCases.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
