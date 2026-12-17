// =============================================================================
// File: UnitOfWork.cs
// Mục đích: Triển khai IUnitOfWork bao bọc AppDbContext để điều phối lưu thay đổi, transaction tường minh và phát tán Domain Events.
// Tác dụng: Đảm bảo tính nguyên tử (Atomicity) khi ghi nhận giao dịch, cập nhật ví và ngân sách trong SpendGuard.
// =============================================================================

using Microsoft.EntityFrameworkCore.Storage;
using SpendGuard.Domain.Primitives;
using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.Data;

public sealed class UnitOfWork(
    AppDbContext dbContext,
    IDomainEventDispatcher domainEventDispatcher) : IUnitOfWork, IAsyncDisposable
{
    private IDbContextTransaction? _currentTransaction;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var result = await dbContext.SaveChangesAsync(ct);

        if (_currentTransaction is null)
        {
            await DispatchDomainEventsAsync(ct);
        }

        return result;
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_currentTransaction is not null)
        {
            return;
        }

        _currentTransaction = await dbContext.Database.BeginTransactionAsync(ct);
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_currentTransaction is null)
        {
            throw new InvalidOperationException("No active database transaction to commit.");
        }

        try
        {
            await dbContext.SaveChangesAsync(ct);
            await _currentTransaction.CommitAsync(ct);
            await DispatchDomainEventsAsync(ct);
        }
        catch
        {
            await RollbackTransactionAsync(ct);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_currentTransaction is null)
        {
            return;
        }

        try
        {
            await _currentTransaction.RollbackAsync(ct);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public ValueTask DisposeAsync() => DisposeTransactionAsync();

    private async Task DispatchDomainEventsAsync(CancellationToken ct)
    {
        var entitiesWithEvents = dbContext.ChangeTracker
            .Entries<IHasDomainEvents>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToArray();

        if (entitiesWithEvents.Length > 0)
        {
            await domainEventDispatcher.DispatchAndClearEventsAsync(entitiesWithEvents, ct);
        }
    }

    private async ValueTask DisposeTransactionAsync()
    {
        if (_currentTransaction is not null)
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }
}
