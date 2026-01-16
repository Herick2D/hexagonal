namespace BookManager.Ports.Contracts.Events;

public sealed record BookAvailabilityChangedIntegrationEvent
{

    public Guid BookId { get; init; }

    public string Isbn { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public int AvailableCopies { get; init; }

    public bool IsAvailable => AvailableCopies > 0;

    public DateTime OccurredAt { get; init; }
}
