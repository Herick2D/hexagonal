namespace BookManager.Ports.Contracts.Requests;

public sealed record CheckBookAvailabilityRequest
{

    public string Isbn { get; init; } = string.Empty;
}

public sealed record CheckBooksAvailabilityRequest
{
    public IReadOnlyList<string> Isbns { get; init; } = Array.Empty<string>();
}
