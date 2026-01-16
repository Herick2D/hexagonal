namespace BookManager.Ports.Contracts.Responses;

public sealed record BookAvailabilityResponse
{
    public Guid BookId { get; init; }

    public string Isbn { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Author { get; init; } = string.Empty;

    public int TotalCopies { get; init; }

    public int AvailableCopies { get; init; }

    public bool IsAvailable => AvailableCopies > 0;

    public bool Found { get; init; } = true;
}

public sealed record BooksAvailabilityResponse
{

    public IReadOnlyList<BookAvailabilityResponse> Books { get; init; } = Array.Empty<BookAvailabilityResponse>();

    public IReadOnlyList<string> NotFoundIsbns { get; init; } = Array.Empty<string>();
}
