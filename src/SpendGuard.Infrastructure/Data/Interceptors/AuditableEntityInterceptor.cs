// =============================================================================
// File: AuditableEntityInterceptor.cs
// Mục đích: EF Core SaveChangesInterceptor tự động cập nhật CreatedAt/UpdatedAt và chuyển Delete cứng sang SoftDelete.
// Tác dụng: Bảo vệ dữ liệu sổ cái tài chính khỏi mất lịch sử khi có thao tác xóa và chuẩn hóa kiểm toán UTC.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SpendGuard.Domain.Primitives;
using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.Data.Interceptors;

public sealed class AuditableEntityInterceptor(
    ICurrentUserService? currentUserService = null) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAuditAndSoftDelete(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditAndSoftDelete(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAuditAndSoftDelete(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var actor = currentUserService?.UserId?.ToString() ?? "system";

        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity<Guid>>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAt == default)
                {
                    entry.Entity.SetCreated(now, actor);
                }
                else if (entry.Entity.CreatedBy is null)
                {
                    entry.Entity.SetCreated(entry.Entity.CreatedAt, actor);
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.SetUpdated(now, actor);
            }
            else if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable softDeletable)
            {
                entry.State = EntityState.Modified;
                softDeletable.SoftDelete(now, actor);
                entry.Entity.SetUpdated(now, actor);
            }
        }
    }
}
