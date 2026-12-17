// =============================================================================
// File: Entity.cs
// Mục đích: Định nghĩa lớp cơ sở Entity<TId> và Entity với cơ chế định danh mạnh (strongly-typed Id) và so sánh bình đẳng theo khóa chính.
// Tác dụng: Cung cấp nền tảng thực thể chuẩn DDD cho toàn bộ các bảng và đối tượng miền trong SpendGuard, đảm bảo so sánh thực thể dựa trên danh tính thay vì tham chiếu bộ nhớ.
// =============================================================================

namespace SpendGuard.Domain.Primitives;

/// <summary>
/// Base class for domain entities with strongly-typed identity equality.
/// </summary>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    public TId Id { get; protected init; } = default!;

    protected Entity()
    {
    }

    protected Entity(TId id)
    {
        if (EqualityComparer<TId>.Default.Equals(id, default!))
        {
            throw new DomainException("Entity identity cannot be the default value.", "INVALID_ENTITY_ID");
        }

        Id = id;
    }

    public bool IsTransient() => EqualityComparer<TId>.Default.Equals(Id, default!);

    public bool Equals(Entity<TId>? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (GetType() != other.GetType())
        {
            return false;
        }

        if (IsTransient() || other.IsTransient())
        {
            return false;
        }

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity<TId> entity && Equals(entity);

    public override int GetHashCode() =>
        IsTransient() ? base.GetHashCode() : HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        Equals(left, right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) =>
        !Equals(left, right);
}

/// <summary>
/// Convenience base class for entities using <see cref="Guid"/> as their primary key.
/// </summary>
public abstract class Entity : Entity<Guid>
{
    protected Entity()
    {
    }

    protected Entity(Guid id) : base(id)
    {
    }
}
