// =============================================================================
// File: EfRepository.cs
// Mục đích: Cài đặt Repository tổng quát dùng EF Core và Ardalis.Specification cho mọi AggregateRoot.
// Tác dụng: Cung cấp truy vấn Specification và chặn Auto-SaveChanges khi đang nằm trong Transaction của UnitOfWork.
// =============================================================================

using Ardalis.Specification.EntityFrameworkCore;
using SpendGuard.Domain.Primitives;
using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.Data;

public sealed class EfRepository<T>(AppDbContext dbContext)
    : RepositoryBase<T>(dbContext), IRepository<T>, IReadRepository<T>
    where T : AggregateRoot
{
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Khi UnitOfWork đang mở transaction tường minh, trì hoãn flush về CommitTransactionAsync để bảo đảm nguyên tử.
        if (dbContext.Database.CurrentTransaction is not null)
        {
            return Task.FromResult(0);
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
