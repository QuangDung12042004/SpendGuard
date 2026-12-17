// =============================================================================
// File: AuditableEntity.cs
// Mục đích: Định nghĩa lớp cơ sở AuditableEntity<TId> và AuditableEntity theo dõi thông tin tạo, cập nhật và xóa mềm (Soft Delete).
// Tác dụng: Triển khai ISoftDeletable giúp mọi thực thể kế thừa tự động hỗ trợ cơ chế xóa mềm (Global Query Filter e => !e.IsDeleted trong AppDbContext) và lưu vết kiểm toán, chống mất dữ liệu tài chính.
// =============================================================================

namespace SpendGuard.Domain.Primitives;

/// <summary>
/// Base class for entities tracking creation, modification, and soft-deletion metadata.
/// </summary>
public abstract class AuditableEntity<TId> : Entity<TId>, ISoftDeletable
    where TId : notnull
{
    public DateTimeOffset CreatedAt { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public DateTimeOffset? UpdatedAt { get; protected set; }
    public string? UpdatedBy { get; protected set; }

    public bool IsDeleted { get; protected set; }
    public DateTimeOffset? DeletedAt { get; protected set; }
    public string? DeletedBy { get; protected set; }

    protected AuditableEntity()
    {
    }

    protected AuditableEntity(TId id) : base(id)
    {
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void SetCreated(DateTimeOffset createdAt, string? createdBy = null)
    {
        CreatedAt = createdAt;
        CreatedBy = createdBy;
    }

    public void SetUpdated(DateTimeOffset updatedAt, string? updatedBy = null)
    {
        UpdatedAt = updatedAt;
        UpdatedBy = updatedBy;
    }

    public virtual void SoftDelete(DateTimeOffset deletedAt, string? deletedBy = null)
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedAt = deletedAt;
        DeletedBy = deletedBy;
    }

    public virtual void Restore()
    {
        if (!IsDeleted)
        {
            return;
        }

        IsDeleted = false;
        DeletedAt = null;
        DeletedBy = null;
    }
}

/// <summary>
/// Convenience base class for auditable entities using <see cref="Guid"/> as their primary key.
/// </summary>
public abstract class AuditableEntity : AuditableEntity<Guid>
{
    protected AuditableEntity()
    {
    }

    protected AuditableEntity(Guid id) : base(id)
    {
    }
}
