using BookManager.Domain.Common;

namespace BookManager.Ports.Outbound.Messaging;

public interface IEventPublisher
{

    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : class;

    Task PublishManyAsync(IEnumerable<object> events, CancellationToken cancellationToken = default);
}
