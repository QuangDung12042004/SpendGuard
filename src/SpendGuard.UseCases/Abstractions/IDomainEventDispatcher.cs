// =============================================================================
// File: IDomainEventDispatcher.cs
// Mục đích: Định nghĩa hợp đồng phát tán Domain Events sau khi lưu dữ liệu.
// Tác dụng: Tách biệt việc thu thập sự kiện trong AggregateRoot khỏi cơ chế xử lý
//           sự kiện bất đồng bộ ở tầng Infrastructure/UseCases.
// =============================================================================
using SpendGuard.Domain.Primitives;

namespace SpendGuard.UseCases.Abstractions;

public interface IDomainEventDispatcher
{
    Task DispatchAndClearEventsAsync(
        IEnumerable<IHasDomainEvents> entitiesWithEvents,
        CancellationToken cancellationToken = default);
}
