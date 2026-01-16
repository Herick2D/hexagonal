using BookManager.Domain.Common;

namespace BookManager.Ports.Outbound.Messaging;

public interface IDomainEventDispatcher
{

    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);

    Task DispatchManyAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}
