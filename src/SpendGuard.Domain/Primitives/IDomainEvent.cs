// =============================================================================
// File: IDomainEvent.cs
// Mục đích: Định nghĩa marker interface IDomainEvent và record cơ sở DomainEventBase chứa EventId và thời điểm phát sinh UTC.
// Tác dụng: Chuẩn hóa hợp đồng cho mọi sự kiện miền trong SpendGuard, phục vụ cơ chế Domain Event Dispatcher để mở rộng tính năng phản ứng (như Roast Engine, cập nhật ngân sách) mà không sửa code lõi.
// =============================================================================

namespace SpendGuard.Domain.Primitives;

/// <summary>
/// Marker interface for domain events raised by aggregate roots.
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredOn { get; }
}

/// <summary>
/// Base record providing default event identity and UTC timestamp.
/// </summary>
public abstract record DomainEventBase : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.CreateVersion7();
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
