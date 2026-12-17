// =============================================================================
// File: DomainEventDispatcher.cs
// Mục đích: Triển khai IDomainEventDispatcher để phát tán và xóa Domain Events sau khi thực thể thay đổi trạng thái.
// Tác dụng: Đảm bảo các sự kiện miền trong SpendGuard được ghi nhận/điều phối tách biệt khỏi tầng Domain thuần.
// =============================================================================

using Microsoft.Extensions.Logging;
using SpendGuard.Domain.Primitives;
using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.Events;

public sealed class DomainEventDispatcher(ILogger<DomainEventDispatcher> logger) : IDomainEventDispatcher
{
    public Task DispatchAndClearEventsAsync(
        IEnumerable<IHasDomainEvents> entitiesWithEvents,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entitiesWithEvents);

        foreach (var entity in entitiesWithEvents)
        {
            var events = entity.DomainEvents.ToArray();
            entity.ClearDomainEvents();

            foreach (var domainEvent in events)
            {
                cancellationToken.ThrowIfCancellationRequested();
                logger.LogInformation(
                    "Dispatched domain event {EventType} ({EventId}) occurred at {OccurredOn}.",
                    domainEvent.GetType().Name,
                    domainEvent.EventId,
                    domainEvent.OccurredOn);
            }
        }

        return Task.CompletedTask;
    }
}
