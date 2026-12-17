// =============================================================================
// File: AggregateRoot.cs
// Mục đích: Định nghĩa lớp cơ sở AggregateRoot<TId>, AggregateRoot và interface IHasDomainEvents để quản lý hàng đợi Domain Events.
// Tác dụng: Làm gốc tổng hợp (Aggregate Root) chuẩn DDD cho mọi thực thể trung tâm trong SpendGuard, cho phép phát sự kiện miền (RaiseDomainEvent) sau khi lưu dữ liệu mà không làm phình code lõi.
// =============================================================================

namespace SpendGuard.Domain.Primitives;

/// <summary>
/// Exposes domain events raised by an aggregate root for post-persistence dispatch.
/// </summary>
public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}

/// <summary>
/// Base class for DDD aggregate roots with domain event buffering.
/// </summary>
public abstract class AggregateRoot<TId> : AuditableEntity<TId>, IHasDomainEvents
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected AggregateRoot()
    {
    }

    protected AggregateRoot(TId id) : base(id)
    {
    }

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}

/// <summary>
/// Convenience base class for aggregate roots using <see cref="Guid"/> as their primary key.
/// </summary>
public abstract class AggregateRoot : AggregateRoot<Guid>
{
    protected AggregateRoot()
    {
    }

    protected AggregateRoot(Guid id) : base(id)
    {
    }
}
