namespace BookManager.Ports.Contracts.Events;

public sealed record BookReturnedIntegrationEvent
{

    public Guid RentalId { get; init; }

    public Guid BookId { get; init; }

    public string Isbn { get; init; } = string.Empty;

    public Guid MemberId { get; init; }

    public DateTime ReturnedAt { get; init; }

    public bool WasOverdue { get; init; }

    public int DaysOverdue { get; init; }

    public DateTime OccurredAt { get; init; }
}
