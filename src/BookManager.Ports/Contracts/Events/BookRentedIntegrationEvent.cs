namespace BookManager.Ports.Contracts.Events;

public sealed record BookRentedIntegrationEvent
{

    public Guid RentalId { get; init; }

    public Guid BookId { get; init; }

    public string Isbn { get; init; } = string.Empty;

    public string BookTitle { get; init; } = string.Empty;

    public Guid MemberId { get; init; }

    public string MemberEmail { get; init; } = string.Empty;

    public DateTime RentedAt { get; init; }

    public DateTime DueDate { get; init; }

    public DateTime OccurredAt { get; init; }
}
